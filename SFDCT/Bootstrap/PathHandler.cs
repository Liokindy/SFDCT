using HarmonyLib;
using SFD;
using System.Reflection.Emit;

namespace SFDCT.Bootstrap;

/// <summary>
/// Since the executable is not in SFD's root directory, SFD's code tries to use invalid paths
/// like "Superfighters Deluxe/*/Content/Data/", crashing the game when it tries to load assets
/// or verify some directories exist
/// </summary>
[HarmonyPatch]
internal static class PathHandler
{
    [HarmonyTranspiler]
    [HarmonyPatch(typeof(Constants.Paths), nameof(Constants.Paths.SetupPaths))]
    private static IEnumerable<CodeInstruction> FixConstantPaths(IEnumerable<CodeInstruction> instructions)
    {
        var code = new List<CodeInstruction>(instructions);


        var pathChangeInstructions = new CodeInstruction[]
        {
            new (OpCodes.Ldstr, Path.Combine(Globals.Paths.SFD, "Superfighters Deluxe.exe")),
            new (OpCodes.Stsfld, AccessTools.Field(typeof(Constants), nameof(Constants.ExecutableFile)))
        };

        code.RemoveRange(0, 7);
        code.InsertRange(0, pathChangeInstructions);

        return code;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Constants), nameof(Constants.GetFullContentPath))]
    private static void FixGetFullContentPath(ref string __result, string path)
    {
        __result = Path.Combine(Globals.Paths.SFD, "Content", path);
    }

    [HarmonyTranspiler]
    [HarmonyPatch(typeof(GameSFD), MethodType.Constructor)]
    private static IEnumerable<CodeInstruction> FixGameSFDContentPath(IEnumerable<CodeInstruction> instructions)
    {
        var code = new List<CodeInstruction>(instructions);

        foreach (var instruction in code)
        {
            if (instruction.operand != null && instruction.operand.Equals("Content"))
            {
                // change 'ContentManager.RootDirectory' to point to 'Superfighters Deluxe/Content'
                // instead of 'Superfighters Deluxe/*/Content', this solves the loading of certain
                // assets like effects and fonts that are loaded using regular 'Content.Load'

                instruction.operand = Path.Combine(Globals.Paths.SFD, "Content");
            }
        }

        return code;
    }
}

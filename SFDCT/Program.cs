using HarmonyLib;
using SFDCT.Bootstrap;
using SFDCT.Configuration;
using SFDCT.Helper;
using Steamworks.ServerList;
using System.Buffers.Text;
using System.Diagnostics;
using System.Text;

namespace SFDCT;

internal static class Program
{
    internal static readonly Harmony Harmony = new("https://github.com/Liokindy/SFDCT");
    internal static string GameDirectory = Directory.GetCurrentDirectory();
    internal static bool Debug = false;

    static void Main(string[] args)
    {
        bool skipUpdateCheck = false;
        string setGameDirectory = null;
        int? programChoice = null;

        // TODO:
        // rework this and add a lot more stuff to control from start/cli

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];

            if (arg.Equals("--help", StringComparison.OrdinalIgnoreCase))
            {
                Logger.LogInfo("--help");
                Logger.LogInfo("--verbose");
                Logger.LogInfo("--version");
                Logger.LogInfo("--skip-update-check");
                Logger.LogInfo("--launch-sfd");
                Logger.LogInfo("--launch-patch");
                Logger.LogInfo("--set-game-directory");
                Logger.LogInfo("--start-map-editor");
                Logger.LogInfo("--start-dedicated-server");
                return;
            }
            else if (arg.Equals("--verbose", StringComparison.OrdinalIgnoreCase))
            {
                Program.Debug = true;
            }
            else if (arg.Equals("--version", StringComparison.OrdinalIgnoreCase))
            {
                LogVersion();
                return;
            }
            else if (arg.Equals("--launch-sfd", StringComparison.OrdinalIgnoreCase))
            {
                programChoice = 0;
            }
            else if (arg.Equals("--skip-update-check", StringComparison.OrdinalIgnoreCase))
            {
                skipUpdateCheck = true;
            }
            else if (arg.Equals("--start-dedicated-server", StringComparison.OrdinalIgnoreCase))
            {
                programChoice = 3;
            }
            else if (arg.Equals("--launch-patch", StringComparison.OrdinalIgnoreCase))
            {
                programChoice = 0;
            }
            else if (arg.Equals("--start-map-editor", StringComparison.OrdinalIgnoreCase))
            {
                programChoice = 2;
            }
            else if (arg.Equals("--set-game-directory", StringComparison.OrdinalIgnoreCase) && args.Length >= i)
            {
                i++;
                setGameDirectory = args[i];
            }
        }

#if DEBUG
        Program.Debug = true;
#endif

        Greet();

        // TODO: there's probably a better fix for this

        if (setGameDirectory == null)
        {
            // both Steam and debugging in VS launch our executable at
            // "Superfighters Deluxe", but if it gets ran manually then
            // Directory.GetCurrentDirectory() points at our actual folder,
            // causing a lot of issues
            if (GameDirectory.EndsWith("Superfighters Deluxe") && File.Exists(Path.Combine(GameDirectory, "Superfighters Deluxe.exe")) && File.Exists(Path.Combine(GameDirectory, "Superfighters Deluxe Language Tool.exe")))
            {
                GameDirectory = Path.Combine(GameDirectory, Globals.Identity);
            }
        }
        else
        {
            GameDirectory = setGameDirectory;
        }

        // IMPORTANT TODO:
        // There has to be a better way to solve this at a project-level,
        // instead of copying and using every single assembly SFD uses.
        CheckDependency();

        LogVersion();
        Logger.LogDebug($"Harmony.Id: {Harmony.Id}");
        Logger.LogDebug($"GameDirectory: {GameDirectory}");

        Logger.LogDebug("Cleaning update files...");
        Update.CleanOldFiles();

        Logger.LogInfo("Checking core directories...");
        Directory.CreateDirectory(Globals.Paths.SubContent);
        Directory.CreateDirectory(Globals.Paths.Content);
        Directory.CreateDirectory(Globals.Paths.Data);
        Directory.CreateDirectory(Globals.Paths.Commands);
        Directory.CreateDirectory(Globals.Paths.Language);

        if (programChoice == null)
        {
            Logger.LogWarn($"0. {Globals.Identity}; 1. SFD; E. Map Editor; S. Dedicated Server");
            Logger.LogWarn("Start option: ", false);

            var k = new ConsoleKeyInfo();
            for (int cnt = 0; cnt < 6; cnt++)
            {
                if (Console.KeyAvailable)
                {
                    k = Console.ReadKey();
                    break;
                }
                else
                {
                    Thread.Sleep(500);
                }
            }

            if (k.Key == default) Console.Write("0");
            Console.WriteLine();

            switch (k.Key)
            {
                default:
                    programChoice = 0;
                    break;
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                    programChoice = 1;
                    break;
                case ConsoleKey.E:
                    programChoice = 2;
                    break;
                case ConsoleKey.S:
                    programChoice = 3;

                    // "-server" is not in args
                    string[] newArgs = new string[args.Length + 1];

                    for (int i = 0; i < args.Length + 1; i++)
                    {
                        if (i == args.Length) newArgs[i] = "-server";
                        else newArgs[i] = args[i];
                    }

                    args = newArgs;
                    break;
            }
        }

        switch (programChoice)
        {
            case 1:
                Logger.LogInfo("Starting SFD");
                Process.Start(Path.Combine(Globals.Paths.SFD, "Superfighters Deluxe.exe"), string.Join(" ", args));
                return;
            case 2:
                CoreHandler.SkipToEditor = true;
                break;
        }

        if (!skipUpdateCheck)
        {
            if (Update.CheckUpdate())
            {
                return;
            }
        }

        ExConfig.Load();

        var patchStopWatch = new Stopwatch();

        Logger.LogInfo("Patching");
        patchStopWatch.Start();
        Harmony.PatchAll();
        patchStopWatch.Stop();

        Logger.LogInfo($"Starting ({patchStopWatch.ElapsedMilliseconds}ms)");

        SFD.Program.Main(args);
        return;
    }

    static void LogVersion()
    {
        Logger.LogInfo($"{Globals.Identity} {Globals.Version.Mod}. Core {Globals.Version.SFD}");
    }

    static void Greet()
    {
        var random = new Random();

        // do not decypher!!!
        var greets = new string[]
        {
            "aGkuIGhlbGxvLiBncmVldGluZ3Mu",
            "d2VsY29tZSBhYm9hcmQsIGNhcHRhaW4uIGFsbCBzeXN0ZW1zIG9ubGluZQ==",
            "ZGlkIHlvdSBrbm93IHRoZSBsZW5ndGggb2YgbGFzZXJzIGlzIGVxdWFsIHRvIHRoZSBkaXN0YW5jZSB0b3dhcmRzIGVkZ2Ugb2YgdGhlIHNjcmVlbiwgcGx1cyAxNj8=",
            "ZGlkIHlvdSBrbm93IGxhc2VycyB3b2JibGUgcmFuZG9tbHkgZWFjaCBmcmFtZSBieSAwLjExNDUgZGVncmVlcz8=",
            "ZGlkIHlvdSBrbm93IHRoZXJlIGFyZSBhIGxvdCBvZiB1bnVzZWQgY29sb3JzIGluIHRoZSBnYW1lPyBtb3N0IGFyZSB2YXJpYXRpb25zIG9mIHVzZWQgY29sb3Jz",
            "ZGlkIHlvdSBrbm93IGZpc3RzIGFuZCBmZWV0IGFyZSB0ZWNobmljYWxseSBkaXN0aW5jdCAnd2VhcG9ucycgaW4gdGhlIGNvZGU/",
            "ZGlkIHlvdSBrbm93IHRoZXJlIGFyZSByZW1uYW50cyBvZiBhIHZvdGUta2lja2luZyBzeXN0ZW0gaW4gdGhlIGNvZGU/",
            "ZGlkIHlvdSBrbm93IGFuaW1hdGlvbnMgc3VwcG9ydCBoYXZpbmcgMyBkaXN0aW5jdCAnY29sbGlzaW9ucyc/IHRoZXlyZSBuZXZlciB1c2Vk",
            "ZGlkIHlvdSBrbm93IHRoZSBnYW1lIHVzZXMgYm90aCAnbGF6ZXInIGFuZCAnbGFzZXInIGluIHRoZSBjb2RlIGFuZCBhc3NldHM/",
            "ZGlkIHlvdSBrbm93IHRoZSAndXNlci5zZmRkJyBmaWxlIGlzIG5vdCBlbmNyeXB0ZWQgaW4gYW55IHdheT8uLi4gaXRzIGp1c3Qgc2NyYW1ibGVkIGJlZm9yZSBiZWluZyBzYXZlZA==",
            "ZGlkIHlvdSBrbm93IG5lb24gdGlsZXMgYWN0dWFsbHkgcHVsc2Ugc2xpZ2h0bHk/",
            "ZGlkIHlvdSBrbm93IHRoZSBoYW5kIG9uIGdhdWdlIHRpbGVzIGFsd2F5cyBvc2NpbGxhdGVzIGV2ZXJ5IDQgZnJhbWVzPyBvciB3ZWxsLCBldmVyeSA1MCBtaWxsaXNlY29uZHM=",
            "ZGlkIHlvdSBrbm93IHBsYXllciBib2RpZXMgYXJlIGp1c3Qgc2xpZGluZyBjaXJjbGVzIG1hZGUgb3V0IG9mICdGTEVTSCc/",
            "ZGlkIHlvdSBrbm93IHRoZSBiYXNlIGRhbWFnZSBvZiB0aGUgc2F3YmxhZGUgdGlsZSBpcyBhY3R1YWxseSA4NT8gaXQgZ2V0cyBjaG9wcGVkIHRvIDE1JQ==",
            "ZGlkIHlvdSBrbm93IHRoZSBtb3N0IGNvbW1vbiBidWxsZXQgc3BlZWQgaXMgMTIwMCB1bml0cz8uLi4gdGhlIGF2ZXJhZ2UgaXMgMTI2MyB1bml0cy4gYSBsb3QgdXNlIDEyMDA=",
            "ZGlkIHlvdSBrbm93IHRoZXJlIGlzIGNvZGUgZm9yIG1hbnkgb2JqZWN0cyB0aGF0IGNhbm5vdCBiZSBzcGF3bmVkPw==",
            "ZGlkIHlvdSBrbm93IHRoZSBvYmplY3QgIzIxNDc0ODM2NDYgaXMgcmVzcG9uc2libGUgZm9yIHJlcHJlc2VudGluZyB0aGUgd29ybGQ/",
            "ZGlkIHlvdSBrbm93IHBsYXllciBzdGF0aXN0aWNzIGFyZSBwYXJ0aWFsbHkgcmVzcG9uc2libGUgZm9yIGhhbmRsaW5nIGJvdHMgQUk/",
            "ZGlkIHlvdSBrbm93IHRoZSBjYW1lcmEgaXMgc2xpZ2h0bHkgYmlnZ2VyIGFuZCBudWRnZWQgdG8gdGhlIHJpZ2h0IHdoaWxlIGluIHRoZSBtYWluIG1lbnU/",
            "ZGlkIHlvdSBrbm93IHRoZSBmYXIgYmFja2dyb3VuZCBibGltcCB0aWxlIGhhcyByZW1uYW50IGNvZGUgdG8gYm9iIHVwIGFuZCBkb3duIHNsb3dseT8=",
            "ZGlkIHlvdSBrbm93IHRoZSB0aW1lIG9uIGNsb2NrIHRpbGVzIGlzIHN5bmNlZCB0byB5b3VyIGN1cnJlbnQgdGltZQ==",
            "ZGlkIHlvdSBrbm93IGVhY2ggZmlyZSBiaXQgaGFzIGEgcmFkaXVzIG9mIDUgcGl4ZWxzPw==",
            "ZGlkIHlvdSBrbm93IHRoZSBmaWxtZ3JhaW4gdGV4dHVyZSBuZWVkcyB0byBiZSBhdGxlYXN0IDE5MiBwaXhlbHMgd2lkZSBhbmQgdGFsbD8=",
        };

        var choosenGreet = "dGhhbmsgZm9yIHBsYXlpbmcgbXkgbW9k";
        if (random.NextDouble() < 0.25) choosenGreet = greets[random.Next(greets.Length)];

        Logger.LogInfo($"\"{Encoding.UTF8.GetString(Convert.FromBase64String(choosenGreet))}\"");
        Logger.LogInfo("- Liokindy");
    }

    private static void CheckDependency()
    {
        string[] dependencyArray = [
            // steam
            "steam_api64.dll",
            "steam_api64.lib",
            "steam_appid.txt",

            // sfd
            //"Microsoft.CodeAnalysis.dll",
            //"Microsoft.CodeAnalysis.CSharp.dll",
            //"Microsoft.CodeAnalysis.CSharp.Workspaces.dll",
            //"Microsoft.CodeAnalysis.Workspaces.dll",
            "Box2D.XNA.dll",
            "Facepunch.Steamworks.Win64.dll",
            "SFD.Core.dll",
            "SFD.GameScriptInterface.dll",
            "SFD.Input.dll",
            "SFD.MP.dll",
            "SFD.PlayNAudioTest.dll",
            "SFD.ScriptEngine.dll",
            "SFD.WindowsFormsControlLibrary.dll",
            "SteamLayer.dll",
            "DiscordRPC.dll",
            "DiscordRPC.xml",
            "SDL3.dll",
            "NAudio.Asio.dll",
            "NAudio.Core.dll",
            "NAudio.dll",
            "NAudio.Midi.dll",
            "NAudio.Wasapi.dll",
            "NAudio.WinForms.dll",
            "NAudio.WinMM.dll",

            // fna
            "FAudio.dll",
            "FNA.dll",
            "FNA.dll.config",
            "FNA3D.dll",
        ];

        Logger.LogInfo($"Getting SFD dependencies...");

        foreach (var name in dependencyArray)
        {
            var sfdPath = Path.Combine(Globals.Paths.SFD, name);
            var path = Path.Combine(GameDirectory, name);

            if (File.Exists(path))
            {
                var currentModifyDate = File.GetLastWriteTime(path);
                var sfdModifyDate = File.GetLastWriteTime(sfdPath);

                if (sfdModifyDate <= currentModifyDate)
                {
                    Logger.LogDebug($"Ignoring: '{name}'...");
                    continue;
                }

                File.Delete(path);
            }

            Logger.LogInfo($"Copying: '{name}'...");
            File.Copy(sfdPath, path);
        }
    }
}

namespace SFDCT;

internal static class Globals
{
    internal const string Identity = "SFDCT";
    internal static string WindowTitle { get { return $"Superfighters Deluxe {Version.SFD} ({Version.Mod})"; } }
    internal static string VersionLabel { get { return $"{Version.SFD} - {Version.Mod}"; } }
    internal static Microsoft.Xna.Framework.Color SFRServerColor { get { return new Microsoft.Xna.Framework.Color(222, 66, 165); } }

    internal static class Paths
    {
        internal static string SFD { get { return Directory.GetParent(Program.GameDirectory).FullName; } }
        internal static string Content { get { return Path.Combine(Program.GameDirectory, "Content"); } }
        internal static string SubContent { get { return Path.Combine(Program.GameDirectory, "SubContent"); } }
        internal static string Data { get { return Path.Combine(Content, "Data"); } }
        internal static string ConfigurationIni { get { return Path.Combine(Data, "config.ini"); } }
        internal static string Language { get { return Path.Combine(Data, "Misc", "Language"); } }
        internal static string Commands { get { return Path.Combine(Data, "Misc", "Commands"); } }
    }

    internal static class Version
    {
        internal const string Mod = "v.3.0.0";
        internal const string SFD = "v.1.5.0l"; // dont use Constants.VERSION. update this manually
    }
}

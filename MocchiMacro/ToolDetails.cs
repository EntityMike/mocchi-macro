// The tool's name, version, description, and copyright, read from the .exe's file details in
// Properties/AssemblyInfo.cs, and where its repo lives. Whatever shows them reads them here, so
// each is written once.

using System;
using System.Reflection;

namespace MocchiMacro
{
    public static class ToolDetails
    {
        // The repo on GitHub, as owner/name. Its addresses build on this, so moving or renaming
        // the repo changes one line.
        public const string Repo = "EntityMike/mocchi-macro";
        public const string RepoPageUrl = "https://github.com/" + Repo;

        // The tool's own assembly, not the entry assembly, which is the test project when the
        // tests run.
        static readonly Assembly Exe = typeof(ToolDetails).Assembly;

        public static readonly string Name = Exe.GetCustomAttribute<AssemblyProductAttribute>().Product;

        // AssemblyVersion, with all four parts, for comparing with a release's tag.
        public static readonly Version Version = Exe.GetName().Version;

        // "Mocchi Macro 1.0.0", so an organizer asking for help can say which version they're on.
        // Three parts, since the fourth is always 0.
        public static readonly string NameAndVersion = Name + " " + Version.ToString(3);

        public static readonly string Description = Exe.GetCustomAttribute<AssemblyDescriptionAttribute>().Description;

        public static readonly string Copyright = Exe.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;
    }
}

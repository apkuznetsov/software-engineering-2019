using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GasStation.Core.Topology;

namespace GasStation.Demo
{
    // The committed sample stations, read from the resources this assembly carries. They are embedded
    // rather than copied, so the tree keeps one copy of every document and the browser never reaches
    // for a file system it does not have.
    public static class Samples
    {
        private const string Prefix = "sample.";

        public static List<string> Names()
        {
            var names = new List<string>();

            foreach (var full in typeof(Samples).Assembly.GetManifestResourceNames())
            {
                if (full.StartsWith(Prefix, StringComparison.Ordinal) && full.EndsWith(".json", StringComparison.Ordinal))
                {
                    names.Add(full.Substring(Prefix.Length, full.Length - Prefix.Length - ".json".Length));
                }
            }

            names.Sort(StringComparer.Ordinal);
            return names;
        }

        public static string Text(string name)
        {
            var stream = typeof(Samples).Assembly.GetManifestResourceStream(Prefix + name + ".json");
            if (stream == null) return null;

            using (stream)
            using (var reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }

        public static Topology Load(string name)
        {
            var text = Text(name);
            if (text == null) throw new InvalidOperationException("the sample " + name + " is not in the assembly");

            return TopologySaverAndLoader.LoadFromJson(text, name + TopologySaverAndLoader.DotExt);
        }
    }
}

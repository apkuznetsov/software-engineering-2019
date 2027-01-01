using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GasStation.Data
{
    // Decides which SQLite file the context opens. Before this class existed the answer was a
    // literal inside OnConfiguring pointing at a SQL Server Express instance on one machine.
    //
    // "Data:Path" is read from appsettings.json, looked for in the current directory, at the
    // repository root and next to the loaded assemblies. A relative value is resolved against the
    // repository root (the directory holding software-engineering.slnx) when one is found and
    // against the current directory otherwise, so a development run and an installed run agree on
    // data/local/gas-station.db while neither depends on a hard-coded absolute path.
    public static class DatabaseLocation
    {
        public const string SettingsFileName = "appsettings.json";
        public const string SettingsKey = "Data:Path";
        public const string DefaultRelativePath = "data/local/gas-station.db";

        private const string RepositoryMarker = "software-engineering.slnx";

        public static string DatabaseFile()
        {
            return DatabaseFile(FindSettingsFile());
        }

        public static string DatabaseFile(string settingsFile)
        {
            var configured = ReadConfiguredPath(settingsFile);
            var path = string.IsNullOrWhiteSpace(configured) ? DefaultRelativePath : configured.Trim();

            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(RelativeBase(settingsFile), path);
            }

            path = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                // SQLite creates the database file but not the folder that is supposed to hold it.
                Directory.CreateDirectory(directory);
            }

            return path;
        }

        public static string ConnectionString(string databaseFile)
        {
            return "Data Source=" + databaseFile;
        }

        public static string ConnectionString()
        {
            return ConnectionString(DatabaseFile());
        }

        // For a host that already knows where its database lives: the application through its
        // composition root, a test through a file it deletes afterwards.
        public static DbContextOptions<GasStationContext> CreateOptions(string databaseFile)
        {
            return new DbContextOptionsBuilder<GasStationContext>()
                .UseSqlite(ConnectionString(databaseFile))
                .Options;
        }

        private static string ReadConfiguredPath(string settingsFile)
        {
            if (string.IsNullOrEmpty(settingsFile) || !File.Exists(settingsFile))
            {
                return null;
            }

            var full = Path.GetFullPath(settingsFile);
            return new ConfigurationBuilder()
                .SetBasePath(Path.GetDirectoryName(full))
                .AddJsonFile(Path.GetFileName(full), optional: true)
                .Build()[SettingsKey];
        }

        private static string FindSettingsFile()
        {
            foreach (var directory in SearchDirectories())
            {
                if (string.IsNullOrEmpty(directory))
                {
                    continue;
                }

                var candidate = Path.Combine(directory, SettingsFileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        private static IEnumerable<string> SearchDirectories()
        {
            yield return Directory.GetCurrentDirectory();
            yield return RepositoryRoot();
            yield return AppContext.BaseDirectory;
        }

        private static string RelativeBase(string settingsFile)
        {
            var root = RepositoryRoot();
            if (root != null)
            {
                return root;
            }

            if (!string.IsNullOrEmpty(settingsFile) && File.Exists(settingsFile))
            {
                return Path.GetDirectoryName(Path.GetFullPath(settingsFile));
            }

            return Directory.GetCurrentDirectory();
        }

        private static string RepositoryRoot()
        {
            return FindUpToMarker(Directory.GetCurrentDirectory()) ?? FindUpToMarker(AppContext.BaseDirectory);
        }

        private static string FindUpToMarker(string start)
        {
            for (var directory = start; !string.IsNullOrEmpty(directory); directory = Path.GetDirectoryName(directory))
            {
                if (File.Exists(Path.Combine(directory, RepositoryMarker)))
                {
                    return directory;
                }
            }

            return null;
        }
    }
}

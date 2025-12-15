using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace MealTracker.Core.Data;

public static class DatabaseConfig
{
    private const string DatabaseFileName = "mealtracker.db";
    private const string AppFolderName = "MealTracker";

    public static string GetDatabasePath()
    {
        var appDataPath = GetAppDataPath();
        var dbDirectory = Path.Combine(appDataPath, AppFolderName);
        Directory.CreateDirectory(dbDirectory);
        return Path.Combine(dbDirectory, DatabaseFileName);
    }

    public static string GetConnectionString()
    {
        var dbPath = GetDatabasePath();
        return new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    private static string GetAppDataPath()
    {
        if (OperatingSystem.IsWindows())
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        }
        else if (OperatingSystem.IsMacOS())
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(home, "Library", "Application Support");
        }
        else
        {
            // Linux and other Unix-like systems
            var xdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (!string.IsNullOrEmpty(xdgDataHome))
            {
                return xdgDataHome;
            }
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(home, ".local", "share");
        }
    }
}

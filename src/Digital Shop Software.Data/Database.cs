using System.Data.SQLite;

namespace Digital_Shop_Software.Data
{
    internal class Database
    {
        private Database() { }

        private static string? configuredConnectionString;

        private const string ApplicationFolderName = "DigitalShopSoftware";
        private const string DatabaseFileName = "Digital Shop Database.db";

        private static readonly object databaseLock = new();

        public static void Configure(string connectionString)
        {
            configuredConnectionString = connectionString;
        }

        public static void ResetConfiguration()
        {
            configuredConnectionString = null;
        }

        public static SQLiteConnection CreateConnection()
        {
            // Allow tests or other callers to provide a custom connection string.
            if (configuredConnectionString != null)
            {
                return new SQLiteConnection(configuredConnectionString);
            }

            string applicationDataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                ApplicationFolderName);

            Directory.CreateDirectory(applicationDataDirectory);

            string databasePath = Path.Combine(
                applicationDataDirectory,
                DatabaseFileName);

            // Initialise the local database only if it does not already exist.
            lock (databaseLock)
            {
                if (!File.Exists(databasePath))
                {
                    string seedDatabasePath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "SeedData",
                        DatabaseFileName);

                    if (!File.Exists(seedDatabasePath))
                    {
                        throw new FileNotFoundException(
                            "The initial database file could not be found.",
                            seedDatabasePath);
                    }

                    File.Copy(seedDatabasePath, databasePath);
                }
            }

            string connectionString =
                "Data Source=" + databasePath + ";Version=3;";

            return new SQLiteConnection(connectionString);
        }
    }
}

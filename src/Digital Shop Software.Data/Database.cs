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
            string connectionString;

            // Allow tests or other callers to provide a custom connection string.
            if (configuredConnectionString != null)
            {
                connectionString = configuredConnectionString;
            }
            else
            {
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

                connectionString =
                    "Data Source=" + databasePath + ";Version=3;";
            }

            // Enable foreign-key enforcement on every connection.
            SQLiteConnectionStringBuilder builder =
                new SQLiteConnectionStringBuilder(connectionString)
                {
                    ForeignKeys = true
                };

            return new SQLiteConnection(builder.ToString());
        }

        public static void InitializeDatabase()
        {
            using SQLiteConnection connection = CreateConnection();
            connection.Open();

            int currentVersion;

            using (SQLiteCommand command =
                new SQLiteCommand("PRAGMA user_version;", connection))
            {
                currentVersion = Convert.ToInt32(command.ExecuteScalar());
            }

            const int latestVersion = 1;

            if (currentVersion > latestVersion)
            {
                throw new InvalidOperationException(
                    $"Database version {currentVersion} is newer than the " +
                    $"supported version {latestVersion}.");
            }

            if (currentVersion == latestVersion)
            {
                return;
            }

            using SQLiteTransaction transaction = connection.BeginTransaction();

            try
            {
                // Migration 1: Create database indexes.
                if (currentVersion < 1)
                {
                    string[] indexCommands =
                    {
                        "CREATE INDEX IF NOT EXISTS idx_users_username ON Users(Username);",
                        "CREATE INDEX IF NOT EXISTS idx_client_userid ON Client(UserId);",
                        "CREATE INDEX IF NOT EXISTS idx_product_supplierid ON Product(fk_SupplierId);",
                        "CREATE INDEX IF NOT EXISTS idx_product_userid ON Product(fk_UserId);",
                        "CREATE INDEX IF NOT EXISTS idx_client_orders_clientid ON \"Client Orders\"(fk_ClientId);",
                        "CREATE INDEX IF NOT EXISTS idx_client_orders_productid ON \"Client Orders\"(fk_ProductId);",
                        "CREATE INDEX IF NOT EXISTS idx_purchase_orders_productid ON \"Purchase Orders\"(fk_ProductId);",
                        "CREATE INDEX IF NOT EXISTS idx_purchase_orders_ponumber ON \"Purchase Orders\"(PONumber);",
                        "CREATE INDEX IF NOT EXISTS idx_supplier_name ON Supplier(SupplierName);"
                    };

                    foreach (string sql in indexCommands)
                    {
                        using SQLiteCommand command =
                            new SQLiteCommand(sql, connection, transaction);

                        command.ExecuteNonQuery();
                    }

                    using SQLiteCommand versionCommand =
                        new SQLiteCommand("PRAGMA user_version = 1;", connection, transaction);

                    versionCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}

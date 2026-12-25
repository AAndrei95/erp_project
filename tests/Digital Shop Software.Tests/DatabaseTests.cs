using Digital_Shop_Software.Data;
using System.Data.SQLite;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class DatabaseTests
    {
        [Fact]
        public void InitializeDatabase_ShouldSetVersionToOne()
        {
            TestDatabase.Initialize();

            try
            {
                using var connection = Database.CreateConnection();
                connection.Open();

                using var command = new SQLiteCommand(
                    "PRAGMA user_version;",
                    connection);

                int version = Convert.ToInt32(command.ExecuteScalar());

                Assert.Equal(1, version);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void InitializeDatabase_ShouldNotReapplyMigration()
        {
            TestDatabase.Initialize();

            try
            {
                Database.InitializeDatabase();

                using var connection = Database.CreateConnection();
                connection.Open();

                using var command = new SQLiteCommand(
                    "SELECT COUNT(*) FROM sqlite_master " +
                    "WHERE type = 'index' AND name NOT LIKE 'sqlite_%';",
                    connection);

                int indexCount = Convert.ToInt32(command.ExecuteScalar());

                Assert.Equal(9, indexCount);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void InitializeDatabase_ShouldRejectNewerDatabaseVersion()
        {
            TestDatabase.Initialize();

            try
            {
                using (var connection = Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new SQLiteCommand(
                        "PRAGMA user_version = 2;",
                        connection);

                    command.ExecuteNonQuery();
                }

                Assert.Throws<InvalidOperationException>(
                    () => Database.InitializeDatabase());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void InitializeDatabase_ShouldRollbackWhenMigrationFails()
        {
            TestDatabase.Initialize();

            try
            {
                using (var connection = Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new SQLiteCommand(
                        """
                        DROP INDEX idx_users_username;
                        DROP INDEX idx_client_userid;
                        DROP INDEX idx_product_supplierid;
                        DROP INDEX idx_product_userid;
                        DROP INDEX idx_client_orders_clientid;
                        DROP INDEX idx_client_orders_productid;
                        DROP INDEX idx_purchase_orders_productid;
                        DROP INDEX idx_purchase_orders_ponumber;
                        DROP INDEX idx_supplier_name;

                        DROP TABLE Supplier;

                        PRAGMA user_version = 0;
                        """,
                        connection);

                    command.ExecuteNonQuery();
                }

                Assert.Throws<SQLiteException>(
                    () => Database.InitializeDatabase());

                using var verificationConnection = Database.CreateConnection();
                verificationConnection.Open();

                using var versionCommand = new SQLiteCommand(
                    "PRAGMA user_version;",
                    verificationConnection);

                int version = Convert.ToInt32(versionCommand.ExecuteScalar());

                Assert.Equal(0, version);

                using var indexCommand = new SQLiteCommand(
                    "SELECT COUNT(*) FROM sqlite_master " +
                    "WHERE type = 'index' AND name NOT LIKE 'sqlite_%';",
                    verificationConnection);

                int indexCount = Convert.ToInt32(indexCommand.ExecuteScalar());

                Assert.Equal(0, indexCount);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
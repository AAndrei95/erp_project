using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Services;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public void AddUser_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();

                TestLogger<UserService> logger =
                    new TestLogger<UserService>();

                UserService userService = new UserService(
                    userRepository,
                    logger);

                userService.AddUser(
                    "Admin",
                    "testuser",
                    "TestPasswordHash",
                    "20000101",
                    "M",
                    "test@example.com",
                    "01234567890",
                    "What is your favourite colour?",
                    "Blue");

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("testuser") &&
                    entry.Message.Contains("added successfully"));

                // Verify sensitive information is not logged.
                Assert.DoesNotContain(logger.Entries, entry =>
                    entry.Message.Contains("TestPasswordHash") ||
                    entry.Message.Contains("Blue"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddUser_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Digital_Shop_Software.Data.Database.Configure(
                    $"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<UserService> logger =
                    new TestLogger<UserService>();

                UserService userService = new UserService(
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    userService.AddUser(
                        "Admin",
                        "testuser",
                        "TestPasswordHash",
                        "20000101",
                        "M",
                        "test@example.com",
                        "01234567890",
                        "What is your favourite colour?",
                        "Blue"));

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to add user") &&
                    entry.Exception == exception);

                Assert.DoesNotContain(logger.Entries, entry =>
                    entry.Message.Contains("TestPasswordHash") ||
                    entry.Message.Contains("Blue"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
        [Fact]
        public void GetUsers_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Digital_Shop_Software.Data.Database.Configure(
                    $"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<UserService> logger =
                    new TestLogger<UserService>();

                UserService userService = new UserService(
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    userService.GetUsers());

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to retrieve users") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}

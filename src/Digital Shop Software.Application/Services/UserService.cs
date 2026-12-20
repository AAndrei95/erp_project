using Digital_Shop_Software.Data.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Digital_Shop_Software.Services
{
    public class UserService
    {
        private readonly UserRepository userRepository;
        private readonly ILogger<UserService> logger;

        public UserService()
            : this(
                new UserRepository(),
                NullLogger<UserService>.Instance)
        {
        }

        internal UserService(
            UserRepository userRepository,
            ILogger<UserService> logger)
        {
            this.userRepository = userRepository;
            this.logger = logger;
        }
        public (string Username, string Password)? GetUserByUsername(string username)
        {
            try
            {
                return userRepository.GetUserByUsername(username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve user account");
                throw;
            }
        }

        public int GetUserId(string username)
        {
            try
            {
                return userRepository.GetUserId(username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve user ID");
                throw;
            }
        }

        public void UpdatePassword(string username, string passwordHash)
        {
            try
            {
                userRepository.UpdatePassword(username, passwordHash);

                logger.LogInformation(
                    "Password updated successfully for user {Username}",
                    username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update password");
                throw;
            }
        }

        public string? GetSecurityQuestionAnswer(string username)
        {
            try
            {
                return userRepository.GetSecurityQuestionAnswer(username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve security question answer");
                throw;
            }
        }

        public string? GetSecurityQuestion(string username)
        {
            try
            {
                return userRepository.GetSecurityQuestion(username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve security question");
                throw;
            }
        }

        public string? GetPosition(string username)
        {
            try
            {
                return userRepository.GetPosition(username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve user position");
                throw;
            }
        }

        public List<Dictionary<string, object>> GetUsers()
        {
            try
            {
                return userRepository.GetUsers();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve users");
                throw;
            }
        }

        public void AddUser(
            string position,
            string username,
            string passwordHash,
            string dob,
            string sex,
            string email,
            string phoneNumber,
            string securityQuestion,
            string securityAnswer)
        {
            try
            {
                userRepository.AddUser(
                    position,
                    username,
                    passwordHash,
                    dob,
                    sex,
                    email,
                    phoneNumber,
                    securityQuestion,
                    securityAnswer);

                logger.LogInformation(
                    "User {Username} added successfully",
                    username);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to add user");
                throw;
            }
        }

        public void RemoveUser(int userId)
        {
            try
            {
                userRepository.RemoveUser(userId);

                logger.LogInformation(
                    "User with ID {UserId} removed successfully",
                    userId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to remove user with ID {UserId}",
                    userId);
                throw;
            }
        }

        public void ModifyUser(
            int userId,
            string position,
            string username,
            string passwordHash,
            object dob,
            string sex,
            string email,
            string phoneNumber,
            string securityQuestion,
            string securityAnswer)
        {
            try
            {
                userRepository.ModifyUser(
                    userId,
                    position,
                    username,
                    passwordHash,
                    dob,
                    sex,
                    email,
                    phoneNumber,
                    securityQuestion,
                    securityAnswer);

                logger.LogInformation(
                    "User with ID {UserId} modified successfully",
                    userId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to modify user with ID {UserId}",
                    userId);
                throw;
            }
        }
    }
}

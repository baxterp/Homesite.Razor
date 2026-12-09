using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Services
{
    public class JsonAdminAuthenticationProvider
    {
        private const string DataFilePath = "Auth/AdminUsers.json";
        private static readonly object DataLock = new();
        private readonly string _dataFilePath;
        private readonly PasswordHasher<AdminUser> _passwordHasher = new();

        public JsonAdminAuthenticationProvider(IWebHostEnvironment environment)
        {
            _dataFilePath = Path.Combine(environment.ContentRootPath, DataFilePath);
        }

        public bool HasUsers()
        {
            lock (DataLock)
            {
                return LoadUsers().Count > 0;
            }
        }

        public bool CreateUser(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            lock (DataLock)
            {
                var users = LoadUsers();
                if (users.Any(user => string.Equals(user.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    return false;
                }

                var user = new AdminUser { UserName = userName.Trim() };
                user.PasswordHash = _passwordHasher.HashPassword(user, password);
                users.Add(user);
                return SaveUsers(users);
            }
        }

        public AdminUser? ValidateCredentials(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            lock (DataLock)
            {
                var user = LoadUsers().FirstOrDefault(candidate =>
                    string.Equals(candidate.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (user is null)
                {
                    return null;
                }

                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
                return result == PasswordVerificationResult.Failed ? null : user;
            }
        }

        private List<AdminUser> LoadUsers()
        {
            if (!File.Exists(_dataFilePath))
            {
                return new List<AdminUser>();
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? new List<AdminUser>()
                    : JsonSerializer.Deserialize<List<AdminUser>>(json) ?? new List<AdminUser>();
            }
            catch (IOException)
            {
                return new List<AdminUser>();
            }
            catch (JsonException)
            {
                return new List<AdminUser>();
            }
        }

        private bool SaveUsers(List<AdminUser> users)
        {
            try
            {
                var directory = Path.GetDirectoryName(_dataFilePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_dataFilePath, json);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}

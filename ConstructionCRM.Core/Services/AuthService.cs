using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Models;

namespace ConstructionCRM.Services
{
    public class AuthService
    {
        private PasswordService _passwordService;
        
        public User? CurrentUser { get; private set; }

        public AuthService()
        {
            _passwordService = new PasswordService();
            InitializeDefaultUsers();
        }

        private void InitializeDefaultUsers()
        {
            using (var context = new Data.ConstructionContext())
            {
                if (context.Users.Any()) return; // Users already exist

                // Domyślny admin
                context.Users.Add(new User
                {
                    Username = "admin",
                    PasswordHash = _passwordService.HashPassword("admin123"), 
                    Role = "Admin",
                    Email = "admin@firma.pl",
                    FirstName = "Administrator",
                    LastName = "Systemu",
                    Phone = "123-456-789",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });

                // Domyślny manager
                context.Users.Add(new User
                {
                    Username = "manager",
                    PasswordHash = _passwordService.HashPassword("manager123"),
                    Role = "Manager",
                    Email = "manager@firma.pl",
                    FirstName = "Jan",
                    LastName = "Kowalski",
                    Phone = "987-654-321",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });

                // Domyślny pomiarowiec
                context.Users.Add(new User
                {
                    Username = "pomiarowiec",
                    PasswordHash = _passwordService.HashPassword("pomiar123"),
                    Role = "Measurer",
                    Email = "pomiar@firma.pl",
                    FirstName = "Robert",
                    LastName = "Kowalczyk",
                    Phone = "444-555-666",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });

                // Domyślny montażysta
                context.Users.Add(new User
                {
                    Username = "montazysta",
                    PasswordHash = _passwordService.HashPassword("montaz123"),
                    Role = "Installer",
                    Email = "montaz@firma.pl",
                    FirstName = "Adam",
                    LastName = "Nowak",
                    Phone = "555-444-333",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });

                // Domyślny magazynier
                context.Users.Add(new User
                {
                    Username = "magazyn",
                    PasswordHash = _passwordService.HashPassword("magazyn123"),
                    Role = "Warehouse",
                    Email = "magazyn@firma.pl",
                    FirstName = "Tomasz",
                    LastName = "Wiśniewski",
                    Phone = "111-222-333",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });

                context.SaveChanges();
            }
        }

        public User Login(string username, string password)
        {
            using (var context = new Data.ConstructionContext())
            {
                var user = context.Users.FirstOrDefault(u =>
                    u.Username.ToLower() == username.ToLower() &&
                    u.IsActive);

                if (user == null || !_passwordService.VerifyPassword(password, user.PasswordHash))
                    return null;

                // Automatyczna migracja starych haseł Base64 do BCrypt
                if (_passwordService.IsLegacyHash(user.PasswordHash))
                {
                    user.PasswordHash = _passwordService.MigrateLegacyPassword(password);
                    context.SaveChanges();
                }

                CurrentUser = user;
                return user;
            }
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool CreateUser(User newUser, string password, string createdBy)
        {
            using (var context = new Data.ConstructionContext())
            {
                if (context.Users.Any(u => u.Username.ToLower() == newUser.Username.ToLower()))
                    return false;

                newUser.PasswordHash = _passwordService.HashPassword(password);
                newUser.IsActive = true;
                newUser.CreatedDate = DateTime.Now;

                context.Users.Add(newUser);
                context.SaveChanges();
                return true;
            }
        }

        public List<User> GetAllUsers()
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Users.Where(u => u.IsActive).ToList();
            }
        }

        public List<User> GetUsersByRole(string role)
        {
             using (var context = new Data.ConstructionContext())
            {
                return context.Users.Where(u => u.Role == role && u.IsActive).ToList();
            }
        }

        public User GetUserById(int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Users.FirstOrDefault(u => u.Id == userId && u.IsActive);
            }
        }

        public User GetUserByUsername(string username)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Users.FirstOrDefault(u => u.Username.ToLower() == username.ToLower() && u.IsActive);
            }
        }

        public bool UpdateUser(User updatedUser)
        {
            using (var context = new Data.ConstructionContext())
            {
                var existingUser = context.Users.FirstOrDefault(u => u.Id == updatedUser.Id);
                if (existingUser == null) return false;

                existingUser.Username = updatedUser.Username;
                existingUser.FirstName = updatedUser.FirstName;
                existingUser.LastName = updatedUser.LastName;
                existingUser.Email = updatedUser.Email;
                existingUser.Phone = updatedUser.Phone;
                existingUser.Role = updatedUser.Role;
                existingUser.HourlyRate = updatedUser.HourlyRate; // Fix: Save HourlyRate
                existingUser.IsActive = updatedUser.IsActive;

                context.SaveChanges();
                return true;
            }
        }

        public bool ChangePassword(int userId, string newPassword)
        {
            using (var context = new Data.ConstructionContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == userId);
                if (user == null) return false;

                user.PasswordHash = _passwordService.HashPassword(newPassword);
                context.SaveChanges();
                return true;
            }
        }

        public bool DeactivateUser(int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == userId);
                if (user == null) return false;

                user.IsActive = false;
                context.SaveChanges();
                return true;
            }
        }

        public bool ActivateUser(int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == userId);
                if (user == null) return false;

                user.IsActive = true;
                context.SaveChanges();
                return true;
            }
        }

        public bool DeleteUser(int userId)
        {
            using (var context = new Data.ConstructionContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == userId);
                if (user == null) return false;

                context.Users.Remove(user);
                context.SaveChanges();
                return true;
            }
        }

        public bool VerifyUserPassword(string username, string password)
        {
            var user = GetUserByUsername(username);
            if (user == null) return false;

            return _passwordService.VerifyPassword(password, user.PasswordHash);
        }

        public int GetUserCountByRole(string role)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Users.Count(u => u.Role == role && u.IsActive);
            }
        }

        public bool UserExists(string username)
        {
            using (var context = new Data.ConstructionContext())
            {
                return context.Users.Any(u => u.Username.ToLower() == username.ToLower());
            }
        }

        public List<User> GetActiveUsersByRole(string role)
        {
            return GetUsersByRole(role);
        }

        public List<User> GetInstallers()
        {
             using (var context = new Data.ConstructionContext())
            {
                return context.Users
                    .Where(u => (u.Role == "Installer" || u.Role == "Montażysta") && u.IsActive)
                    .ToList();
            }
        }

        public List<User> GetFieldStaff()
        {
             using (var context = new Data.ConstructionContext())
            {
                // Returns Installers, Montażysta, Measurer, Pomiarowiec
                return context.Users
                    .Where(u => (u.Role == "Installer" || u.Role == "Montażysta" || 
                                 u.Role == "Measurer" || u.Role == "Pomiarowiec") && u.IsActive)
                    .ToList();
            }
        }

        public List<User> GetMeasurers()
        {
             using (var context = new Data.ConstructionContext())
            {
                return context.Users
                    .Where(u => (u.Role == "Measurer" || u.Role == "Pomiarowiec") && u.IsActive)
                    .ToList();
            }
        }

        public List<User> GetManagers()
        {
            return GetActiveUsersByRole("Manager");
        }
    }
}
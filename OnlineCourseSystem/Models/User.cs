using System;

namespace OnlineCourseSystem.Models
{
    public abstract class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";

        public bool Login(string password)
        {
            return string.Equals(PasswordHash, PasswordHelper.Hash(password),
                                 StringComparison.OrdinalIgnoreCase);
        }

        public abstract string GetRole();
    }
}
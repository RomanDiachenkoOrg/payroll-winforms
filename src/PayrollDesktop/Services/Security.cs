using System;
using System.Security.Cryptography;
using PayrollDesktop.Data;
using PayrollDesktop.Models;

namespace PayrollDesktop.Services
{
    /// <summary>PBKDF2-SHA256 password hashes in the form <c>v1.iterations.salt.hash</c>.</summary>
    public class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            var key = Derive(password, salt, Iterations, KeySize);
            return string.Format("v1.{0}.{1}.{2}", Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(key));
        }

        public bool Verify(string password, string hash)
        {
            if (string.IsNullOrEmpty(hash) || password == null) return false;
            var parts = hash.Split('.');
            int iterations;
            if (parts.Length != 4 || parts[0] != "v1" || !int.TryParse(parts[1], out iterations)) return false;

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                var actual = Derive(password, salt, iterations, expected.Length);
                var diff = 0;
                for (var i = 0; i < expected.Length; i++) diff |= expected[i] ^ actual[i];
                return diff == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int size)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(size);
            }
        }
    }

    /// <summary>The signed-in user for the lifetime of the application.</summary>
    public static class Session
    {
        public static AppUser CurrentUser { get; private set; }

        public static string Email
        {
            get { return CurrentUser == null ? "system" : CurrentUser.Email; }
        }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role == UserRole.Admin; }
        }

        public static bool IsManager
        {
            get { return CurrentUser != null && CurrentUser.Role == UserRole.Manager; }
        }

        public static bool CanReviewTimesheets
        {
            get { return IsAdmin || IsManager; }
        }

        public static void Start(AppUser user)
        {
            CurrentUser = user;
        }

        public static void End()
        {
            if (CurrentUser != null) new AuditRepository().Write(CurrentUser.Email, "Logout", "User", CurrentUser.Id, null);
            CurrentUser = null;
        }
    }

    public class AuthService
    {
        public const string InvalidCredentials = "Invalid email or password.";

        private readonly UserRepository _users = new UserRepository();
        private readonly AuditRepository _audit = new AuditRepository();
        private readonly PasswordHasher _hasher = new PasswordHasher();

        /// <summary>Returns null on success, otherwise the message to show.</summary>
        public string SignIn(string email, string password)
        {
            var user = _users.GetByEmail(email);
            if (user == null || !_hasher.Verify(password, user.PasswordHash))
            {
                _audit.Write(string.IsNullOrWhiteSpace(email) ? "(blank)" : email.Trim(), "LoginFailed", "User", user == null ? (object)null : user.Id, null);
                return InvalidCredentials;
            }

            if (!user.IsActive)
            {
                _audit.Write(user.Email, "LoginFailed", "User", user.Id, "Account disabled");
                return "Your account has been disabled. Contact an administrator.";
            }

            _users.RecordLogin(user.Id);
            _audit.Write(user.Email, "Login", "User", user.Id, null);
            Session.Start(user);
            return null;
        }
    }
}

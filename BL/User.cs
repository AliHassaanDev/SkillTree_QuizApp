using System;
using System.Text;
using System.Security.Cryptography;
using SkillTreeProject.DL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.BL
{
    public class User : IComparable<User>
    {
        public static User currentUser;
        public static int currentUserId;

        public int Id;
        public string Name;
        public string Email;
        public string PasswordHash;
        public int XP;
        public int Points;
        public int Streak;
        public DateTime? LastLogin;

        public User(string name, string email, string password)
        {
            Name = name;
            Email = email;
            PasswordHash = HashPass(password);
            XP = 0;
            Points = 10;
            Streak = 0;
            LastLogin = DateTime.Now;
        }

        public User(int id, string name, string email, string pass, int xp, int points, int streak, DateTime? lastLogin)
        {
            Id = id;
            Name = name;
            Email = email;
            PasswordHash = pass;
            XP = xp;
            Points = points;
            Streak = streak;
            LastLogin = lastLogin;
        }

        public int CompareTo(User other)
        {
            if (other == null) return 1;
            return this.XP.CompareTo(other.XP);
        }


        public static void InitializeSystem()
        {
            if (UserDL.users.IsEmpty())
            {
                UserDL.loadUsers();
            }
        }

        public static string Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email)) return "Please enter email.";
            if (string.IsNullOrWhiteSpace(password)) return "Please enter password.";

            InitializeSystem();

            string cleanEmail = email.Trim();

            if (UserDL.users.ContainsKey(cleanEmail))
            {
                User storedUser = UserDL.users.Get(cleanEmail);
                string inputHash = HashPass(password);

                if (storedUser.PasswordHash == inputHash)
                {
                    currentUser = storedUser;
                    currentUserId = storedUser.Id;
                    return null;
                }
            }

            return "Invalid Email or Password.";
        }

        public static string RegisterUser(string fullName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return "All fields are required.";

            if (!email.Contains("@") || !email.Contains("."))
                return "Invalid email format.";

            if (password.Length < 6)
                return "Password must be at least 6 characters.";

            InitializeSystem();

            string cleanEmail = email.Trim();

            if (UserDL.users.ContainsKey(cleanEmail))
            {
                return "Email already exists.";
            }

            try
            {
                User newUser = new User(fullName, cleanEmail, password);
                UserDL.Register(newUser);

                int newId = UserDL.getUserId(cleanEmail);
                newUser.Id = newId;

                UserDL.users.Add(cleanEmail, newUser);

                currentUser = newUser;
                currentUserId = newId;
                return "Success";
            }
            catch (Exception ex)
            {
                return "Database Error: " + ex.Message;
            }
        }

        public static string UpdateProfile(string newName, string newPass, string confirmPass)
        {
            if (currentUser == null) return "No user logged in.";
            if (string.IsNullOrWhiteSpace(newName)) return "Name cannot be empty.";

            string newHash = null;

            if (!string.IsNullOrEmpty(newPass))
            {
                if (newPass.Length < 6) return "Password must be at least 6 characters.";
                if (newPass != confirmPass) return "Passwords do not match.";
                newHash = HashPass(newPass);
                currentUser.PasswordHash = newHash;
            }

            currentUser.Name = newName;

            try
            {
                UserDL.UpdateUserProfile(currentUser.Id, newName, newHash);
                return "Success";
            }
            catch (Exception ex)
            {
                return "Update Error: " + ex.Message;
            }
        }

        public static bool ClaimDailyStreak()
        {
            if (currentUser == null) return false;

            DateTime today = DateTime.Now.Date;
            DateTime lastLogin = DateTime.MinValue;

            if (currentUser.LastLogin.HasValue)
            {
                lastLogin = currentUser.LastLogin.Value.Date;
            }

            if (lastLogin < today)
            {
                if (lastLogin == DateTime.MinValue || lastLogin < today.AddDays(-1))
                {
                    currentUser.Streak = 1;
                }
                else if (lastLogin == today.AddDays(-1))
                {
                    currentUser.Streak++;
                }

                int reward = (currentUser.Streak >= 7) ? 15 : (currentUser.Streak * 2);
                currentUser.Points += reward;
                currentUser.LastLogin = DateTime.Now;

                UserDL.UpdateUserStats(currentUser);
                return true;
            }
            return false;
        }

        public static void DeductPoints(int amount)
        {
            if (currentUser != null && currentUser.Points >= amount)
            {
                currentUser.Points -= amount;
                UserDL.UpdateUserStats(currentUser);
            }
        }

        public static CustomHeap<User> GetLeaderboard()
        {
            return UserDL.GetLeaderboardHeap();
        }

        public static string HashPass(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
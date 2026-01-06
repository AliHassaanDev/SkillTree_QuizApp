using System;
using SkillTreeProject.BL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.DL
{
    public class UserDL
    {
        public static CustomHashTable<string, User> users = new CustomHashTable<string, User>();

        //--------------------------------------------------------------Load Users
        public static void loadUsers()
        {
            users = new CustomHashTable<string, User>();

            string quer = "SELECT * FROM users";
            var reader = DatabaseHelper.Instance.getData(quer);

            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["UserId"]);
                        string name = Convert.ToString(reader["FullName"]);
                        string email = Convert.ToString(reader["Email"]);
                        string pass = Convert.ToString(reader["PasswordHash"]);
                        int xp = Convert.ToInt32(reader["TotalXP"]);
                        int points = Convert.ToInt32(reader["HintPoints"]);
                        int streak = Convert.ToInt32(reader["CurrentStreak"]);

                        DateTime? lastLogin = null;
                        if (reader["LastLoginDate"] != DBNull.Value)
                        {
                            lastLogin = Convert.ToDateTime(reader["LastLoginDate"]);
                        }

                        User u = new User(id, name, email, pass, xp, points, streak, lastLogin);

                        users.Add(email, u);
                    }
                }
                finally
                {
                    if (!reader.IsClosed) reader.Close();
                }
            }
        }

        //--------------------------------------------------------------Get Leaderboard Heap
        public static CustomHeap<User> GetLeaderboardHeap()
        {
            CustomHeap<User> maxHeap = new CustomHeap<User>(100);

            if (users.IsEmpty())
            {
                loadUsers();
            }

            var userList = users.toLinkedList();
            var node = userList.head;
            while (node != null)
            {
                maxHeap.Insert(node.Data);
                node = node.Next;
            }

            return maxHeap;
        }

        //--------------------------------------------------------------Register User
        public static void Register(User user)
        {
            string dateStr = "NULL";
            if (user.LastLogin.HasValue)
            {
                dateStr = $"'{user.LastLogin.Value.ToString("yyyy-MM-dd HH:mm:ss")}'";
            }

            string query = $"INSERT INTO users (FullName, Email, PasswordHash, TotalXP, HintPoints, CurrentStreak, LastLoginDate) " +
                           $"VALUES ('{user.Name}', '{user.Email}', '{user.PasswordHash}', {user.XP}, {user.Points}, {user.Streak}, {dateStr})";

            DatabaseHelper.Instance.Update(query);
        }

        //--------------------------------------------------------------Get New User ID
        public static int getUserId(string email)
        {
            int id = -1;
            string quer = $"SELECT UserId FROM users WHERE Email = '{email}'";
            var reader = DatabaseHelper.Instance.getData(quer);

            if (reader != null)
            {
                try
                {
                    if (reader.Read())
                    {
                        id = Convert.ToInt32(reader["UserId"]);
                    }
                }
                finally
                {
                    if (!reader.IsClosed) reader.Close();
                }
            }

            return id;
        }

        //--------------------------------------------------------------Update Stats
        public static void UpdateUserStats(User user)
        {
            string dateStr = "NULL";
            if (user.LastLogin.HasValue)
            {
                dateStr = $"'{user.LastLogin.Value.ToString("yyyy-MM-dd HH:mm:ss")}'";
            }

            string query = $"UPDATE users SET " +
                           $"TotalXP = {user.XP}, " +
                           $"HintPoints = {user.Points}, " +
                           $"CurrentStreak = {user.Streak}, " +
                           $"LastLoginDate = {dateStr} " +
                           $"WHERE UserId = {user.Id}";

            DatabaseHelper.Instance.Update(query);
        }

        public static void UpdateUserProfile(int userId, string name, string passHash)
        {
            string query = $"UPDATE users SET FullName = '{name}'";
            if (!string.IsNullOrEmpty(passHash))
            {
                query += $", PasswordHash = '{passHash}'";
            }
            query += $" WHERE UserId = {userId}";

            DatabaseHelper.Instance.Update(query);
        }
    }
}
using System;
using MySql.Data.MySqlClient;
using SkillTreeProject.BL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.DL
{
    public class TopicDL
    {
        //--------------------------------------------------load all topic
        public static CustomHashTable<int, Topic> LoadAllTopics()
        {
            CustomHashTable<int, Topic> map = new CustomHashTable<int, Topic>(200);
            string query = "SELECT * FROM topics";

            var reader = DatabaseHelper.Instance.getData(query);
            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["TopicId"]);
                        string name = reader["Name"].ToString();
                        string cat = reader["Category"].ToString();

                        int? pId = null;
                        if (reader["ParentTopicId"] != DBNull.Value)
                        {
                            pId = Convert.ToInt32(reader["ParentTopicId"]);
                        }

                        map.Add(id, new Topic(id, name, cat, pId));
                    }
                }
                finally { if (!reader.IsClosed) reader.Close(); }
            }
            return map;
        }

        //--------------------------------------------------load all topic of user
        public static CustomHashTable<int, Topic> LoadTopics(int userId)
        {
            CustomHashTable<int, Topic> map = new CustomHashTable<int, Topic>(200);
            string query = $@"
                SELECT t.TopicId, t.Name, t.Category, t.ParentTopicId, sp.Status 
                FROM topics t
                INNER JOIN studentprogress sp ON t.TopicId = sp.TopicId
                WHERE sp.UserId = {userId}";

            var reader = DatabaseHelper.Instance.getData(query);
            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["TopicId"]);
                        string name = reader["Name"].ToString();
                        string cat = reader["Category"].ToString();
                        string status = reader["Status"].ToString();

                        int? pId = null;
                        if (reader["ParentTopicId"] != DBNull.Value)
                        {
                            pId = Convert.ToInt32(reader["ParentTopicId"]);
                        }

                        map.Add(id, new Topic(id, name, cat, status, pId));
                    }
                }
                finally { if (!reader.IsClosed) reader.Close(); }
            }
            return map;
        }

        //--------------------------------------------------load graph edges
        public static void LoadEdges(CustomGraph graph)
        {
            string query = "SELECT PrerequisiteTopicId, TopicId FROM topic_dependencies";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        graph.AddEdge(Convert.ToInt32(reader["PrerequisiteTopicId"]), Convert.ToInt32(reader["TopicId"]));
                    }
                }
                finally { if (!reader.IsClosed) reader.Close(); }
            }
        }

        //--------------------------------------------------set status
        public static void SetStatus(int userId, int topicId, string status)
        {
            string query = $@"
                INSERT INTO studentprogress (UserId, TopicId, Status) 
                VALUES ({userId}, {topicId}, '{status}')
                ON DUPLICATE KEY UPDATE Status = '{status}'";

            DatabaseHelper.Instance.Update(query);
        }

        //--------------------------------------------------Delete User Progress (Unenroll)
        public static void DeleteUserProgress(int userId, string topicIds)
        {
            string query = $"DELETE FROM studentprogress WHERE UserId = {userId} AND TopicId IN ({topicIds})";
            DatabaseHelper.Instance.Update(query);
        }

        //--------------------------------------------------get max id
        public static int GetMaxTopicId()
        {
            string query = "SELECT MAX(TopicId) FROM topics";
            var reader = DatabaseHelper.Instance.getData(query);
            int max = 0;

            if (reader != null)
            {
                try
                {
                    if (reader.Read() && !reader.IsDBNull(0))
                        max = Convert.ToInt32(reader[0]);
                }
                finally { if (!reader.IsClosed) reader.Close(); }
            }
            return max;
        }

        //--------------------------------------------------Get Enrollment Catalog
        public static CustomLinkedList<Topic> GetSubjectCatalog()
        {
            CustomLinkedList<Topic> subjects = new CustomLinkedList<Topic>();
            string query = "SELECT Name, TopicId FROM topics WHERE Category = 'Subject'";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        string name = reader["Name"].ToString();
                        int id = Convert.ToInt32(reader["TopicId"]);
                        subjects.Add(new Topic(id, name, "Subject", null));
                    }
                }
                finally { if (!reader.IsClosed) reader.Close(); }
            }
            return subjects;
        }
    }
}
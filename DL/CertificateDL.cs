using System;
using SkillTreeProject.BL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.DL
{
    public class CertificateDL
    {
        public static string IssueCertificate(int userId, int topicId, string type)
        {
            string checkQuery = $"SELECT UniqueCode FROM certificates WHERE UserId={userId} AND TopicId={topicId} AND CertificateType='{type}'";
            var reader = DatabaseHelper.Instance.getData(checkQuery);
            string existingCode = null;

            if (reader != null)
            {
                if (reader.Read())
                {
                    existingCode = reader["UniqueCode"].ToString();
                }
                if (!reader.IsClosed) reader.Close();
            }

            if (existingCode != null)
            {
                return existingCode;
            }

            string newCode = Certificate.GenerateCode(userId, topicId);
            string insertQuery = $"INSERT INTO certificates (UserId, TopicId, UniqueCode, CertificateType) VALUES ({userId}, {topicId}, '{newCode}', '{type}')";
            DatabaseHelper.Instance.Update(insertQuery);

            return newCode;
        }

        public static CustomLinkedList<Certificate> GetUserCertificates(int userId)
        {
            CustomLinkedList<Certificate> list = new CustomLinkedList<Certificate>();

            string query = $@"
                SELECT c.CertificateId, c.UserId, c.TopicId, t.Name as TopicName, c.IssueDate, c.UniqueCode, c.CertificateType 
                FROM certificates c
                JOIN topics t ON c.TopicId = t.TopicId
                WHERE c.UserId = {userId}
                ORDER BY c.IssueDate DESC";

            var reader = DatabaseHelper.Instance.getData(query);
            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        int certId = Convert.ToInt32(reader["CertificateId"]);
                        int tId = Convert.ToInt32(reader["TopicId"]);
                        string tName = reader["TopicName"].ToString();
                        DateTime date = Convert.ToDateTime(reader["IssueDate"]);
                        string code = reader["UniqueCode"].ToString();
                        string type = reader["CertificateType"].ToString();

                        list.Add(new Certificate(certId, userId, tId, tName, date, code, type));
                    }
                }
                finally
                {
                    if (!reader.IsClosed) reader.Close();
                }
            }
            return list;
        }
    }
}
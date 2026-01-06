using System;

namespace SkillTreeProject.BL
{
    public class Certificate
    {
        public int CertificateId;
        public int UserId;
        public int TopicId;
        public string TopicName;
        public DateTime IssueDate;
        public string UniqueCode;
        public string Type;

        public Certificate(int id, int userId, int topicId, string topicName, DateTime date, string code, string type)
        {
            CertificateId = id;
            UserId = userId;
            TopicId = topicId;
            TopicName = topicName;
            IssueDate = date;
            UniqueCode = code;
            Type = type;
        }

        public static string GenerateCode(int userId, int topicId)
        {
            return $"CERT-{userId}-{topicId}-{DateTime.Now.Ticks.ToString().Substring(10)}";
        }
    }
}
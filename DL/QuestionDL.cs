using System;
using MySql.Data.MySqlClient;
using SkillTreeProject.BL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.DL
{
    public class QuestionDL
    {
        public static CustomLinkedList<Question> LoadQuestionsForTopic(int topicId)
        {
            CustomLinkedList<Question> questions = new CustomLinkedList<Question>();

            string query = $"SELECT * FROM questions WHERE TopicId = {topicId}";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader != null)
            {
                try
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["QuestionId"]);
                        int tId = Convert.ToInt32(reader["TopicId"]);
                        string text = reader["Statement"].ToString();
                        string opA = reader["OptionA"].ToString();
                        string opB = reader["OptionB"].ToString();
                        string opC = reader["OptionC"].ToString();
                        string opD = reader["OptionD"].ToString();

                        string correct = reader["CorrectAnswer"].ToString().Trim().ToUpper();
                        int diff = Convert.ToInt32(reader["Difficulty"]);

                        string hint = reader["Hint"] != DBNull.Value ? reader["Hint"].ToString() : "No hint available.";
                        string exp = reader["Explanation"] != DBNull.Value ? reader["Explanation"].ToString() : "No explanation available.";

                        Question q = new Question(id, tId, text, opA, opB, opC, opD, correct, diff, exp, hint);
                        questions.Add(q);
                    }
                }
                finally
                {
                    if (!reader.IsClosed) reader.Close();
                }
            }
            return questions;
        }
    }
}
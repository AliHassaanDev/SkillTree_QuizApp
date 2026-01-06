using System;
using SkillTreeProject.DL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.BL
{
    public class Question : IComparable<Question>
    {
        public int Id;
        public int TopicId;
        public string Text;
        public string OptionA;
        public string OptionB;
        public string OptionC;
        public string OptionD;
        public string CorrectAnswer;
        public int Difficulty;
        public string Explanation;
        public string Hint;

        public static CustomHashTable<int, CustomLinkedList<Question>> QuestionBank;

        public Question(int id, int topicId, string text, string opA, string opB, string opC, string opD, string correct, int diff, string exp, string hint)
        {
            Id = id;
            TopicId = topicId;
            Text = text;
            OptionA = opA;
            OptionB = opB;
            OptionC = opC;
            OptionD = opD;
            CorrectAnswer = correct;
            Difficulty = diff;
            Explanation = exp;
            Hint = hint;
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return this.Difficulty.CompareTo(other.Difficulty);
        }


        public static CustomLinkedList<Question> GenerateQuiz(int topicId)
        {
            if (QuestionBank == null)
            {
                QuestionBank = new CustomHashTable<int, CustomLinkedList<Question>>();
            }

            if (!QuestionBank.ContainsKey(topicId))
            {
                CustomLinkedList<Question> loadedQuestions = QuestionDL.LoadQuestionsForTopic(topicId);
                QuestionBank.Add(topicId, loadedQuestions);
            }

            CustomLinkedList<Question> allQuestions = QuestionBank.Get(topicId);

            if (allQuestions == null || allQuestions.count == 0) return new CustomLinkedList<Question>();

            CustomLinkedList<Question> easyList = new CustomLinkedList<Question>();
            CustomLinkedList<Question> mediumList = new CustomLinkedList<Question>();
            CustomLinkedList<Question> hardList = new CustomLinkedList<Question>();

            Node<Question> current = allQuestions.head;
            while (current != null)
            {
                if (current.Data.Difficulty == 1) easyList.Add(current.Data);
                else if (current.Data.Difficulty == 2) mediumList.Add(current.Data);
                else if (current.Data.Difficulty == 3) hardList.Add(current.Data);

                current = current.Next;
            }

            CustomLinkedList<Question> quizList = new CustomLinkedList<Question>();
            AddRandom(quizList, easyList, 4);
            AddRandom(quizList, mediumList, 4);
            AddRandom(quizList, hardList, 2);

            Sorter.MergeSort(quizList);

            return quizList;
        }

        private static void AddRandom(CustomLinkedList<Question> target, CustomLinkedList<Question> source, int needed)
        {
            if (source.count == 0) return;

            Question[] pool = new Question[source.count];
            Node<Question> temp = source.head;
            int index = 0;
            while (temp != null)
            {
                pool[index] = temp.Data;
                index++;
                temp = temp.Next;
            }

            Random rand = new Random();
            int takeCount = Math.Min(needed, source.count);

            for (int i = 0; i < takeCount; i++)
            {
                int r = rand.Next(i, pool.Length);
                Question swap = pool[r];
                pool[r] = pool[i];
                pool[i] = swap;
                target.Add(pool[i]);
            }
        }


        public static void ProcessQuizResult(int userId, int topicId, int score, int total, out int percentage, out bool passed, out string certParentName, out string certCode)
        {
            percentage = (int)((double)score / total * 100);
            passed = percentage >= 70;
            certParentName = "";
            certCode = "";

            if (passed)
            {
                User.currentUser.XP += 100;
                TopicDL.SetStatus(userId, topicId, "Completed");

                if (Topic.AllUserTopics.ContainsKey(topicId))
                    Topic.AllUserTopics.Get(topicId).Status = "Completed";

                bool parentCompleted = Topic.CheckPrerequisitesAndUnlock(userId, topicId);

                if (parentCompleted)
                {
                    Topic subTopic = Topic.AllSystemTopics.Get(topicId);
                    if (subTopic.ParentId != null)
                    {
                        Topic parentTopic = Topic.AllSystemTopics.Get(subTopic.ParentId.Value);
                        certParentName = parentTopic.Name;
                        certCode = Certificate.GenerateCode(userId, parentTopic.Id);
                    }
                }
            }
            else
            {
                User.currentUser.XP += 10;
            }

            UserDL.UpdateUserStats(User.currentUser);
        }
    }
}
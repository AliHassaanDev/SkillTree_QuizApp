using System;
using SkillTreeProject.DL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.BL
{
    public class Topic
    {
        public int Id;
        public string Name;
        public string Category;
        public string Status;
        public int? ParentId;

        public static CustomHashTable<int, Topic> AllSystemTopics;
        public static CustomHashTable<int, Topic> AllUserTopics;
        public static CustomGraph SkillGraph;

        public Topic(int id, string name, string category, string status, int? parentId)
        {
            Id = id;
            Name = name;
            Category = category;
            Status = status;
            ParentId = parentId;
        }
        public Topic(int id, string name, string category, int? parentId)
        {
            Id = id;
            Name = name;
            Category = category;
            ParentId = parentId;
        }


        public static void InitializeAllData(int userId)
        {
            int size = TopicDL.GetMaxTopicId();
            SkillGraph = new CustomGraph(size + 1);
            TopicDL.LoadEdges(SkillGraph);
            AllUserTopics = TopicDL.LoadTopics(userId);
            AllSystemTopics = TopicDL.LoadAllTopics();
        }

        public static CustomLinkedList<Topic> GetAvailableSubjects()
        {
            return TopicDL.GetSubjectCatalog();
        }



        public static CustomLinkedList<Topic> GetUserSubjects()
        {
            CustomLinkedList<Topic> list = new CustomLinkedList<Topic>();
            if (AllUserTopics == null) return list;

            var allNodes = AllUserTopics.toLinkedList();
            var node = allNodes.head;
            while (node != null)
            {
                if (node.Data.Category == "Subject")
                {
                    list.Add(node.Data);
                }
                node = node.Next;
            }
            return list;
        }

        public static CustomLinkedList<Topic> GetChildrenForDisplay(int parentId, string layer)
        {
            CustomLinkedList<Topic> children = new CustomLinkedList<Topic>();
            if (AllSystemTopics == null) return children;

            var allSysNodes = AllSystemTopics.toLinkedList();
            var node = allSysNodes.head;
            while (node != null)
            {
                var sysT = node.Data;
                if (sysT.ParentId == parentId && string.Equals(sysT.Category, layer, StringComparison.OrdinalIgnoreCase))
                {
                    if (AllUserTopics.ContainsKey(sysT.Id))
                    {
                        children.Add(AllUserTopics.Get(sysT.Id));
                    }
                    else
                    {
                        Topic lockedView = new Topic(sysT.Id, sysT.Name, sysT.Category, "Locked", sysT.ParentId);
                        children.Add(lockedView);
                    }
                }
                node = node.Next;
            }
            return children;
        }

        public static int GetChildrenCount(int parentId)
        {
            return GetChildrenForDisplay(parentId, "Subtopic").count;
        }

        public static CustomLinkedList<Topic> GetCompletedCertificates()
        {
            CustomLinkedList<Topic> completed = new CustomLinkedList<Topic>();
            if (AllUserTopics == null) return completed;

            var allList = AllUserTopics.toLinkedList();
            var current = allList.head;
            while (current != null)
            {
                Topic t = current.Data;
                if (t.Category == "Topic" && t.Status == "Completed")
                {
                    completed.Add(t);
                }
                current = current.Next;
            }
            return completed;
        }

        public static CustomLinkedList<Topic> SearchSystemCatalog(string query)
        {
            CustomLinkedList<Topic> results = new CustomLinkedList<Topic>();

            if (string.IsNullOrEmpty(query) || AllSystemTopics == null) return results;

            var allNodes = AllSystemTopics.toLinkedList();
            var node = allNodes.head;
            while (node != null)
            {
                if (node.Data.Category == "Subject" && node.Data.Name.ToLower().Contains(query.ToLower()))
                {
                    results.Add(node.Data);
                }
                node = node.Next;
            }
            return results;
        }


        public static int GetTotalUnlockedCount()
        {
            if (AllUserTopics == null) return 0;
            int count = 0;
            var list = AllUserTopics.toLinkedList();
            var node = list.head;
            while (node != null)
            {
                if (node.Data.Status == "Unlocked" || node.Data.Status == "Completed") count++;
                node = node.Next;
            }
            return count;
        }

        public static int GetTotalCompletedCount()
        {
            if (AllUserTopics == null) return 0;
            int count = 0;
            var list = AllUserTopics.toLinkedList();
            var node = list.head;
            while (node != null)
            {
                if (node.Data.Status == "Completed") count++;
                node = node.Next;
            }
            return count;
        }

        public static int GetCompletionRate()
        {
            int total = GetTotalUnlockedCount();
            int comp = GetTotalCompletedCount();
            return total > 0 ? (int)((double)comp / total * 100) : 0;
        }

        public static void GetSubjectProgress(int subjectId, out int total, out int done)
        {
            total = 0;
            done = 0;
            if (AllSystemTopics == null) return;

            var list = AllSystemTopics.toLinkedList();
            var node = list.head;
            while (node != null)
            {
                if (node.Data.ParentId == subjectId)
                {
                    total++;
                    if (AllUserTopics.ContainsKey(node.Data.Id))
                    {
                        if (AllUserTopics.Get(node.Data.Id).Status == "Completed") done++;
                    }
                }
                node = node.Next;
            }
        }


        public static void EnrollInNewSubject(int userId, int subjectId)
        {
            TopicDL.SetStatus(userId, subjectId, "Unlocked");
            if (AllSystemTopics == null) InitializeAllData(userId);

            DiscoverAndEnrollHierarchy(userId, subjectId);
            InitializeAllData(userId);
        }

        public static void UnenrollSubject(int userId, int subjectId)
        {
            CustomLinkedList<int> idsToDelete = new CustomLinkedList<int>();
            CollectHierarchyIds(subjectId, idsToDelete);

            string idList = "";
            var node = idsToDelete.head;
            while (node != null)
            {
                idList += node.Data + (node.Next != null ? "," : "");
                node = node.Next;
            }

            if (!string.IsNullOrEmpty(idList))
            {
                TopicDL.DeleteUserProgress(userId, idList);
                InitializeAllData(userId);
            }
        }

        private static void CollectHierarchyIds(int parentId, CustomLinkedList<int> list)
        {
            list.Add(parentId);
            CustomLinkedList<int> children = GetVisualChildrenIds(parentId, AllSystemTopics);
            var node = children.head;
            while (node != null)
            {
                CollectHierarchyIds(node.Data, list);
                node = node.Next;
            }
        }

        private static void DiscoverAndEnrollHierarchy(int userId, int parentId)
        {
            CustomLinkedList<int> children = GetVisualChildrenIds(parentId, AllSystemTopics);
            Node<int> currentChild = children.head;

            while (currentChild != null)
            {
                int childId = currentChild.Data;
                bool unlockable = true;

                CustomLinkedList<int> prerequisites = SkillGraph.GetPrerequisites(childId);

                if (prerequisites != null && prerequisites.count > 0)
                {
                    Node<int> prereqNode = prerequisites.head;
                    while (prereqNode != null)
                    {
                        int prereqId = prereqNode.Data;
                        if (AllUserTopics != null && AllUserTopics.ContainsKey(prereqId))
                        {
                            if (AllUserTopics.Get(prereqId).Status != "Completed")
                            {
                                unlockable = false;
                                break;
                            }
                        }
                        else
                        {
                            unlockable = false;
                            break;
                        }
                        prereqNode = prereqNode.Next;
                    }
                }

                string newStatus = unlockable ? "Unlocked" : "Locked";
                TopicDL.SetStatus(userId, childId, newStatus);

                if (unlockable)
                {
                    if (AllUserTopics == null) AllUserTopics = new CustomHashTable<int, Topic>();
                    if (!AllUserTopics.ContainsKey(childId))
                    {
                        Topic t = AllSystemTopics.Get(childId);
                        AllUserTopics.Add(childId, new Topic(t.Id, t.Name, t.Category, "Unlocked", t.ParentId));
                    }
                }

                DiscoverAndEnrollHierarchy(userId, childId);
                currentChild = currentChild.Next;
            }
        }

        public static bool CanUnlock(int topicId)
        {
            if (AllUserTopics != null && AllUserTopics.ContainsKey(topicId))
            {
                string status = AllUserTopics.Get(topicId).Status;
                if (status == "Unlocked" || status == "Completed") return true;
            }

            if (SkillGraph == null) return false;

            CustomLinkedList<int> prerequisites = SkillGraph.GetPrerequisites(topicId);
            if (prerequisites == null || prerequisites.count == 0) return true;

            Node<int> prereqNode = prerequisites.head;
            while (prereqNode != null)
            {
                int prereqId = prereqNode.Data;
                if (AllUserTopics == null || !AllUserTopics.ContainsKey(prereqId) || AllUserTopics.Get(prereqId).Status != "Completed")
                {
                    return false;
                }
                prereqNode = prereqNode.Next;
            }
            return true;
        }

        private static CustomLinkedList<int> GetVisualChildrenIds(int parentId, CustomHashTable<int, Topic> map)
        {
            CustomLinkedList<int> children = new CustomLinkedList<int>();
            if (map == null) return children;

            var allTopics = map.toLinkedList();
            var current = allTopics.head;
            while (current != null)
            {
                if (current.Data != null && current.Data.ParentId == parentId)
                {
                    children.Add(current.Data.Id);
                }
                current = current.Next;
            }
            return children;
        }

        public static bool CheckPrerequisitesAndUnlock(int userId, int completedTopicId)
        {
            if (SkillGraph == null) return false;

            bool isParentTopicComplete = CheckAndMarkTopicCompletion(userId, completedTopicId);
            UnlockNeighbors(userId, completedTopicId);
            return isParentTopicComplete;
        }

        private static void UnlockNeighbors(int userId, int completedTopicId)
        {
            CustomLinkedList<int> dependents = SkillGraph.GetNeighbors(completedTopicId);
            Node<int> depNode = dependents.head;

            while (depNode != null)
            {
                int dependentId = depNode.Data;
                bool isAlreadyUnlocked = false;

                if (AllUserTopics.ContainsKey(dependentId))
                {
                    string s = AllUserTopics.Get(dependentId).Status;
                    if (s == "Unlocked" || s == "Completed") isAlreadyUnlocked = true;
                }

                if (!isAlreadyUnlocked && CanUnlock(dependentId))
                {
                    TopicDL.SetStatus(userId, dependentId, "Unlocked");
                    if (AllUserTopics.ContainsKey(dependentId))
                    {
                        AllUserTopics.Get(dependentId).Status = "Unlocked";
                    }
                    else if (AllSystemTopics.ContainsKey(dependentId))
                    {
                        Topic t = AllSystemTopics.Get(dependentId);
                        AllUserTopics.Add(dependentId, new Topic(t.Id, t.Name, t.Category, "Unlocked", t.ParentId));
                    }
                }
                depNode = depNode.Next;
            }
        }

        private static bool CheckAndMarkTopicCompletion(int userId, int subTopicId)
        {
            if (!AllSystemTopics.ContainsKey(subTopicId)) return false;
            Topic subTopic = AllSystemTopics.Get(subTopicId);
            if (subTopic.ParentId == null) return false;

            int parentId = subTopic.ParentId.Value;
            CustomLinkedList<int> siblings = GetVisualChildrenIds(parentId, AllSystemTopics);
            Node<int> current = siblings.head;

            while (current != null)
            {
                int siblingId = current.Data;
                if (!AllUserTopics.ContainsKey(siblingId) || AllUserTopics.Get(siblingId).Status != "Completed")
                {
                    return false;
                }
                current = current.Next;
            }

            TopicDL.SetStatus(userId, parentId, "Completed");
            if (AllUserTopics.ContainsKey(parentId))
            {
                AllUserTopics.Get(parentId).Status = "Completed";
            }
            else if (AllSystemTopics.ContainsKey(parentId))
            {
                Topic t = AllSystemTopics.Get(parentId);
                AllUserTopics.Add(parentId, new Topic(t.Id, t.Name, t.Category, "Completed", t.ParentId));
            }

            Topic parentTopic = AllSystemTopics.Get(parentId);
            string certType = parentTopic.Category == "Subject" ? "Subject" : "Topic";
            CertificateDL.IssueCertificate(userId, parentId, certType);

            CheckPrerequisitesAndUnlock(userId, parentId);
            return true;
        }
    }
}
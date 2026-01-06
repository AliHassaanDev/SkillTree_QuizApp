using SkillTreeProject.DL;

namespace SkillTreeProject.BL
{
    public class UserAction
    {
        public string ActionType;
        public string View;
        public int TopicId;
        public string TopicName;
        public int ExpandedId;
        public int ParentId;
        public string Description;
        public object Data;

        public UserAction(string view, int topicId, string topicName, int expandedId, int parentId = 0)
        {
            ActionType = "Navigation";
            View = view;
            TopicId = topicId;
            TopicName = topicName;
            ExpandedId = expandedId;
            ParentId = parentId;
            Description = $"Navigated to {view}";
            Data = view;
        }

        public UserAction(string type, string desc, object data)
        {
            ActionType = type;
            Description = desc;
            Data = data;
            if (data is string viewStr) View = viewStr;
            TopicId = 0;
            TopicName = "";
            ExpandedId = 0;
            ParentId = 0;
        }

        public UserAction() { }

        public static void RecordNavigation(string view, int topicId, string topicName, int expandedId, int parentId = 0)
        {
            var currentTop = ActionDL.PeekAction();
            if (currentTop != null &&
                currentTop.ActionType == "Navigation" &&
                currentTop.View == view &&
                currentTop.TopicId == topicId &&
                currentTop.ExpandedId == expandedId)
            {
                return;
            }

            UserAction action = new UserAction(view, topicId, topicName, expandedId, parentId);
            ActionDL.PushAction(action);
        }

        public static void RecordAction(string type, string description, object data)
        {
            UserAction action = new UserAction(type, description, data);
            ActionDL.PushAction(action);
        }

        public static UserAction Undo()
        {
            return ActionDL.PopAction();
        }

        public static UserAction Peek()
        {
            return ActionDL.PeekAction();
        }

        public static bool CanUndo()
        {
            return ActionDL.CanUndo();
        }

        public static void ResetHistory()
        {
            ActionDL.ClearStack();
        }
    }
}
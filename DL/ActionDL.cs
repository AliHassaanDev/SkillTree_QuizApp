using System;
using SkillTreeProject.BL;
using SkillTreeProject.CoreDSA;

namespace SkillTreeProject.DL
{
    public class ActionDL
    {
        public static CustomStack<UserAction> ActionStack = new CustomStack<UserAction>();

        public static void PushAction(UserAction action)
        {
            ActionStack.Push(action);
        }

        public static UserAction PopAction()
        {
            if (ActionStack.IsEmpty()) return null;
            return ActionStack.Pop();
        }

        public static UserAction PeekAction()
        {
            if (ActionStack.IsEmpty()) return null;
            return ActionStack.Peek();
        }

        public static bool CanUndo()
        {
            return !ActionStack.IsEmpty();
        }

        public static void ClearStack()
        {
            ActionStack = new CustomStack<UserAction>();
        }
    }
}
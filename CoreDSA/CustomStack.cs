using System;

namespace SkillTreeProject.CoreDSA
{
    public class CustomStack<T>
    {
        public Node<T> Top;
        public int Count;

        public CustomStack()
        {
            Top = null;
            Count = 0;
        }

        public void Push(T item)
        {
            Node<T> newNode = new Node<T>(item);
            newNode.Next = Top;
            Top = newNode;
            Count++;
        }

        public T Pop()
        {
            if (Top == null)
            {
                return default(T);
            }

            T data = Top.Data;
            Top = Top.Next;
            Count--;
            return data;
        }

        public T Peek()
        {
            if (Top == null)
            {
                return default(T);
            }
            return Top.Data;
        }

        public bool IsEmpty()
        {
            return Top == null;
        }
    }
}
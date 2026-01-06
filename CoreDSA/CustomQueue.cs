using System;

namespace SkillTreeProject.CoreDSA
{
    public class CustomQueue<T>
    {
        private Node<T> Front;
        private Node<T> Rear;
        public int Count;

        public CustomQueue()
        {
            Front = null;
            Rear = null;
            Count = 0;
        }

        public void Enqueue(T item)
        {
            Node<T> newNode = new Node<T>(item);

            if (Rear == null)
            {
                Front = Rear = newNode;
            }
            else
            {
                Rear.Next = newNode;
                Rear = newNode;
            }
            Count++;
        }

        public T Dequeue()
        {
            if (Front == null)
            {
                return default(T);
            }

            T data = Front.Data;
            Front = Front.Next;

            if (Front == null)
            {
                Rear = null;
            }

            Count--;
            return data;
        }

        public T Peek()
        {
            if (Front == null)
            {
                return default(T);
            }
            return Front.Data;
        }

        public bool IsEmpty()
        {
            return Front == null;
        }

    }
}
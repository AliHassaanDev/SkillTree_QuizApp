namespace SkillTreeProject.CoreDSA
{
    public class Node<T>
    {
        public T Data;
        public Node<T> Next;
        public Node<T> Previous;

        public Node(T data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }

    public class CustomLinkedList<T>
    {
        public Node<T> head;
        public Node<T> tail;
        public Node<T> current;
        public int count;

        public CustomLinkedList()
        {
            head = null;
            tail = null;
            current = null;
            count = 0;
        }

        public void Add(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
                current = head;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
        }

        public bool Contains(T data)
        {
            var temp = head;
            while (temp != null)
            {
                if (object.Equals(temp.Data, data)) return true;
                temp = temp.Next;
            }
            return false;
        }

        public void Remove(T data)
        {
            var temp = head;
            while (temp != null)
            {
                if (object.Equals(temp.Data, data))
                {
                    if (temp == head)
                    {
                        head = temp.Next;
                        if (head != null)
                        {
                            head.Previous = null;
                        }
                        else
                        {
                            tail = null;
                        }
                    }
                    else if (temp == tail)
                    {
                        tail = temp.Previous;
                        if (tail != null)
                        {
                            tail.Next = null;
                        }
                    }
                    else
                    {
                        temp.Previous.Next = temp.Next;
                        temp.Next.Previous = temp.Previous;
                    }

                    count--;
                    break;
                }
                temp = temp.Next;
            }
        }

        public T GetCurrent()
        {
            if (current == null) return default;
            return current.Data;
        }

        public bool GoNext()
        {
            if (current != null && current.Next != null)
            {
                current = current.Next;
                return true;
            }
            return false;
        }

        public bool GoBack()
        {
            if (current != null && current.Previous != null)
            {
                current = current.Previous;
                return true;
            }
            return false;
        }
    }
}
namespace SkillTreeProject.CoreDSA
{
    public static class Sorter
    {
        public static void MergeSort<T>(CustomLinkedList<T> list) where T : IComparable<T>
        {
            if (list.head == null || list.head.Next == null)
                return;

            list.head = MergeSortRec(list.head);

            Node<T> temp = list.head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            list.tail = temp;
            list.current = list.head;
        }

        private static Node<T> MergeSortRec<T>(Node<T> head) where T : IComparable<T>
        {
            if (head == null || head.Next == null)
                return head;

            Node<T> middle = GetMiddle(head);
            Node<T> nextToMiddle = middle.Next;

            middle.Next = null;
            if (nextToMiddle != null) nextToMiddle.Previous = null;

            Node<T> left = MergeSortRec(head);
            Node<T> right = MergeSortRec(nextToMiddle);

            return SortedMerge(left, right);
        }

        private static Node<T> SortedMerge<T>(Node<T> a, Node<T> b) where T : IComparable<T>
        {
            Node<T> dummy = new Node<T>(default(T));
            Node<T> tail = dummy;

            while (a != null && b != null)
            {
                if (a.Data.CompareTo(b.Data) <= 0)
                {
                    tail.Next = a;
                    a.Previous = tail;
                    a = a.Next;
                }
                else
                {
                    tail.Next = b;
                    b.Previous = tail;
                    b = b.Next;
                }
                tail = tail.Next;
            }

            if (a != null)
            {
                tail.Next = a;
                a.Previous = tail;
            }
            else if (b != null)
            {
                tail.Next = b;
                b.Previous = tail;
            }

            return dummy.Next;
        }

        private static Node<T> GetMiddle<T>(Node<T> head)
        {
            if (head == null) return head;

            Node<T> slow = head;
            Node<T> fast = head;

            while (fast.Next != null && fast.Next.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }

            return slow;
        }
    }
}
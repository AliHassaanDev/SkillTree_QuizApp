namespace SkillTreeProject.CoreDSA
{
    public class CustomHeap<T> where T : IComparable<T>
    {
        public T[] items;
        public int count;

        public CustomHeap(int capacity = 10)
        {
            items = new T[capacity];
            count = 0;
        }

        public void Insert(T data)
        {
            if (count == items.Length)
            {
                Resize();
            }

            items[count] = data;
            HeapifyUp(count);
            count++;
        }

        public T ExtractMax()
        {
            if (count == 0) return default(T);

            T max = items[0];

            items[0] = items[count - 1];
            count--;

            HeapifyDown(0);

            return max;
        }

        public T Peek()
        {
            if (count == 0) return default(T);
            return items[0];
        }

        public void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                if (items[index].CompareTo(items[parentIndex]) > 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        public void HeapifyDown(int index)
        {
            while (true)
            {
                int leftChild = (2 * index) + 1;
                int rightChild = (2 * index) + 2;
                int largest = index;

                if (leftChild < count && items[leftChild].CompareTo(items[largest]) > 0)
                {
                    largest = leftChild;
                }

                if (rightChild < count && items[rightChild].CompareTo(items[largest]) > 0)
                {
                    largest = rightChild;
                }

                if (largest != index)
                {
                    Swap(index, largest);
                    index = largest;
                }
                else
                {
                    break;
                }
            }
        }

        public void Swap(int a, int b)
        {
            T temp = items[a];
            items[a] = items[b];
            items[b] = temp;
        }

        public void Resize()
        {
            T[] newArray = new T[items.Length * 2];
            for (int i = 0; i < count; i++)
            {
                newArray[i] = items[i];
            }
            items = newArray;
        }
    }
}
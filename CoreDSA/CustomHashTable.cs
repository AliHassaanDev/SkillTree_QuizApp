using System;

namespace SkillTreeProject.CoreDSA
{
    public class CustomHashTable<K, V>
    {
        public CustomLinkedList<Entry>[] buckets;

        public int size;
        public int Count;

        public class Entry
        {
            public K Key;
            public V Value;

            public Entry(K key, V value)
            {
                Key = key;
                Value = value;
            }
        }

        public CustomHashTable(int tableSize = 100)
        {
            size = tableSize;
            buckets = new CustomLinkedList<Entry>[size];
            Count = 0;

            for (int i = 0; i < size; i++)
            {
                buckets[i] = new CustomLinkedList<Entry>();
            }
        }

        private int GetHashIndex(K key)
        {
            int index = 0;

            if (key is string s)
            {
                int sum = 0;
                foreach (char c in s)
                {
                    sum += (int)c;
                }
                index = sum;
            }
            else if (key is int i)
            {
                index = i;
            }
            else
            {
                index = key.GetHashCode();
            }

            if (index < 0)
            {
                index = -index;
            }

            return index % size;
        }

        public void Add(K key, V value)
        {
            int index = GetHashIndex(key);
            CustomLinkedList<Entry> list = buckets[index];

            Node<Entry> current = list.head;
            while (current != null)
            {
                if (current.Data.Key.Equals(key))
                {
                    current.Data.Value = value;
                    return;
                }
                current = current.Next;
            }

            list.Add(new Entry(key, value));
            Count++;
        }

        public V Get(K key)
        {
            int index = GetHashIndex(key);
            Node<Entry> current = buckets[index].head;

            while (current != null)
            {
                if (current.Data.Key.Equals(key))
                {
                    return current.Data.Value;
                }
                current = current.Next;
            }

            return default(V);
        }

        public bool ContainsKey(K key)
        {
            int index = GetHashIndex(key);
            Node<Entry> current = buckets[index].head;

            while (current != null)
            {
                if (current.Data.Key.Equals(key))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }
        public CustomLinkedList<V> toLinkedList()
        {
            CustomLinkedList<V> allItems = new CustomLinkedList<V>();

            for (int i = 0; i < this.buckets.Length; i++)
            {
                if (buckets[i] != null)
                {
                    var currentNode = buckets[i].head;

                    while (currentNode != null)
                    {
                        allItems.Add(currentNode.Data.Value);
                        currentNode = currentNode.Next;
                    }
                }
            }
            return allItems;
        }
    }
}
using System;

namespace SkillTreeProject.CoreDSA
{
    public class CustomGraph
    {
        public int V;
        public CustomLinkedList<int>[] adj;


        public CustomGraph(int v)
        {
            V = v;
            adj = new CustomLinkedList<int>[v];

            for (int i = 0; i < v; i++)
            {
                adj[i] = new CustomLinkedList<int>();
            }
        }

        public void AddEdge(int v, int w)
        {
            if (v < V && w < V)
            {
                adj[v].Add(w);
            }
        }


        public CustomLinkedList<int> GetPrerequisites(int targetNode)
        {
            CustomLinkedList<int> prereqs = new CustomLinkedList<int>();

            for (int i = 0; i < V; i++)
            {
                if (adj[i] == null) continue;

                Node<int> temp = adj[i].head;
                while (temp != null)
                {
                    if (temp.Data == targetNode)
                    {
                        prereqs.Add(i);
                        break;
                    }
                    temp = temp.Next;
                }
            }
            return prereqs;
        }

        public CustomLinkedList<int> GetNeighbors(int node)
        {
            if (node < V && adj[node] != null)
            {
                return adj[node];
            }
            return new CustomLinkedList<int>();
        }

        public void BFS(int startNode)
        {
            if (startNode >= V) return;

            bool[] visited = new bool[V];
            CustomQueue<int> queue = new CustomQueue<int>();

            visited[startNode] = true;
            queue.Enqueue(startNode);

            while (!queue.IsEmpty())
            {
                int current = queue.Dequeue();
                Console.Write(current + " ");

                Node<int> temp = adj[current].head;
                while (temp != null)
                {
                    int neighbor = temp.Data;

                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        queue.Enqueue(neighbor);
                    }
                    temp = temp.Next;
                }
            }
        }
    }
}
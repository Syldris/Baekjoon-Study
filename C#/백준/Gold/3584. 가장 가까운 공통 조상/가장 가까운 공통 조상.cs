#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int testcase = int.Parse(sr.ReadLine());

        for (int t = 0; t < testcase; t++)
        {
            int n = int.Parse(sr.ReadLine());

            List<int>[] graph = new List<int>[n + 1];
            for (int i = 1; i <= n; i++)
                graph[i] = new();

            int[] indegree = new int[n + 1];

            for (int i = 1; i < n; i++)
            {
                string[] line = sr.ReadLine().Split();
                int a = int.Parse(line[0]);
                int b = int.Parse(line[1]);

                graph[a].Add(b);

                indegree[b]++; // 진입차수 증가.
            }

            int rootNode = -1;

            for (int i = 1; i <= n; i++) // 진입차수 0인 노드가 루트노드.
            {
                if (indegree[i] == 0)
                {
                    rootNode = i;
                    break;
                }
            }

            int[] parent = new int[n + 1];
            int[] depth = new int[n + 1];

            // 부모노드 저장, 깊이 저장. DFS탐색.
            DFS(rootNode);

            string[] input = sr.ReadLine().Split();

            int x = int.Parse(input[0]);
            int y = int.Parse(input[1]);

            // 공통 조상 찾기.

            while (depth[x] != depth[y]) // 높이가 다르면 높이를 맞춘다.
            {
                if (depth[x] > depth[y]) // 깊이가 깊은쪽이 부모쪽으로 이동.
                    x = parent[x];
                else
                    y = parent[y];
            }

            while (x != y) // 높이가 같을때 같은 노드가 아니라면 아직 떨어져있으므로, 서로 높이를 올려 맞춘다.
            {
                x = parent[x];
                y = parent[y];
            }

            sw.WriteLine(x);

            void DFS(int node)
            {
                foreach (var next in graph[node])
                {
                    depth[next] = depth[node] + 1; // 자식 깊이 저장.
                    parent[next] = node; // 부모 노드 저장.
                    DFS(next);
                }
            }
        }
    }
}
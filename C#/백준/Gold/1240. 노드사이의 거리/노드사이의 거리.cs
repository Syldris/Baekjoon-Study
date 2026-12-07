#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int m = int.Parse(input[1]);

        List<(int node, int cost)>[] graph = new List<(int node, int cost)>[n + 1];
        for (int i = 1; i <= n; i++)
            graph[i] = new();

        // 트리에서 n-1개 간선 기록.
        for (int i = 0; i < n - 1; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            int a = line[0];
            int b = line[1];
            int cost = line[2];

            graph[a].Add((b, cost));
            graph[b].Add((a, cost));
        }

        int[] dist = new int[n + 1];

        for (int i = 0; i < m; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            int start = line[0];
            int end = line[1];

            Array.Fill(dist, int.MaxValue / 2);
            dist[start] = 0; // 시작지점만 0.

            // start지점에서 시작해서 end까지 거리가 얼마나 되는지 체크.
            DFS(start);
            sw.WriteLine(dist[end]);

        }

        void DFS(int node)
        {
            foreach (var next in graph[node])
            {
                // 부모로 되돌아 가는거 막는겸 거리도 체크.
                if (dist[node] + next.cost < dist[next.node])
                {
                    dist[next.node] = dist[node] + next.cost;
                    DFS(next.node);
                }
            }
        }
    }
}
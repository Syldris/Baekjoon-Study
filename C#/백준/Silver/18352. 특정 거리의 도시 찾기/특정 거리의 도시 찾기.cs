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
        int k = int.Parse(input[2]);
        int x = int.Parse(input[3]);

        List<int>[] graph = new List<int>[n + 1];

        for (int i = 1; i <= n; i++)
            graph[i] = new();

        for (int i = 0; i < m; i++)
        {
            string[] line = sr.ReadLine().Split();
            int a = int.Parse(line[0]);
            int b = int.Parse(line[1]);

            graph[a].Add(b);
        }

        int[] visited = new int[n + 1];
        Array.Fill(visited, int.MaxValue);
        Queue<int> queue = new();

        queue.Enqueue(x);
        visited[x] = 0;
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();

            foreach (var next in graph[node])
            {
                if (visited[node] + 1 < visited[next])
                {
                    queue.Enqueue(next);
                    visited[next] = visited[node] + 1;
                }
            }
        }

        bool pass = false;

        for (int i = 1; i <= n; i++)
        {
            if (visited[i] == k)
            {
                sw.WriteLine(i);
                pass = true;
            }
        }

        if (!pass)
            sw.WriteLine(-1);
    }
}
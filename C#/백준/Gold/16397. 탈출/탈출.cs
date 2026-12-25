#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int t = int.Parse(input[1]);
        int g = int.Parse(input[2]);

        const int MAX = 100000;

        int[] visited = new int[MAX];
        Array.Fill(visited, int.MaxValue);

        int[] arr = { 1, 10, 100, 1000, 10000 };

        Queue<int> queue = new Queue<int>();
        queue.Enqueue(n);
        visited[n] = 0;

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();

            if (node == g)
            {
                sw.Write(visited[node]);
                return;
            }

            if (visited[node] >= t) // t번을 초과해서 버튼을 누를순 없음.
                continue;

            // 1증가.
            int aNode = node + 1;

            if (aNode < MAX && visited[node] + 1 < visited[aNode])
            {
                queue.Enqueue(aNode);
                visited[aNode] = visited[node] + 1;
            }

            // 2를 곱하고 높은 자리수 1낮추기.
            int bNode = node * 2;

            if (bNode < MAX)
            {
                // 가장 높은 자릿수 1낮추기
                for (int i = arr.Length - 1; i >= 0; i--)
                {
                    if (bNode >= arr[i]) 
                    {
                        bNode -= arr[i];
                        break;
                    }
                }

                if (visited[node] + 1 < visited[bNode])
                {
                    queue.Enqueue(bNode);
                    visited[bNode] = visited[node] + 1;
                }
            }
        }

        sw.Write("ANG");
    }
}
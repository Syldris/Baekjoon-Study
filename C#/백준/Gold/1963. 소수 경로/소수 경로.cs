#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        const int RANGE = 10000;

        bool[] isPrime = new bool[RANGE];
        Array.Fill(isPrime, true);
        isPrime[1] = false;

        for (int i = 2; i * i < RANGE; i++)
        {
            if (!isPrime[i]) continue; // 이미 합성수면 스킵.

            for (int j = i * i; j < RANGE; j += i)
            {
                isPrime[j] = false;
            }
        }

        int[] visited = new int[RANGE];

        for (int i = 0; i < n; i++)
        {
            string[] input = sr.ReadLine().Split();
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);

            int answer = BFS(a, b);

            sw.WriteLine(answer == -1 ? "Impossible" : answer);
        }

        int BFS(int start, int end)
        {
            Queue<int> queue = new Queue<int>();

            Array.Fill(visited, int.MaxValue / 2);

            queue.Enqueue(start);
            visited[start] = 0;

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();

                if (node == end)
                    return visited[node];

                for (int mul = 1; mul <= 1000; mul *= 10)
                {
                    int digit = (node / mul) % 10; // 1, 10, 100, 1000의 자릿수 꺼내옴.

                    for (int i = 0; i <= 9; i++)
                    {
                        int next = node - (digit * mul) + i * mul; // 자릿수 변경. 자릿수빼고 i*mul을 새로 더함.

                        if (next < 1000 || next >= RANGE || !isPrime[next]) continue; // 1000 ~ 10000 사이의 소수로만 이동가능.

                        if (visited[node] + 1 < visited[next])
                        {
                            queue.Enqueue(next);
                            visited[next] = visited[node] + 1;
                        }
                    }
                }
            }

            return -1;
        }
    }
}
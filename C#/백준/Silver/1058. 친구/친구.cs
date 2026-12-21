#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        const int MAX = int.MaxValue / 2;

        int[,] dist = new int[n, n]; // from => to 길이.

        for (int i = 0; i < n; i++)
        {
            string line = sr.ReadLine();
            for (int j = 0; j < n; j++)
            {
                if (line[j] == 'Y')
                    dist[i, j] = 1;
                else
                    dist[i, j] = MAX;
            }
        }

        for (int k = 0; k < n; k++)
        {
            for (int from = 0; from < n; from++)
            {
                for (int to = 0; to < n; to++)
                {
                    // from => to에서 k 경유
                    if (dist[from,k] + dist[k,to]< dist[from,to])
                    {
                        dist[from, to] = dist[from, k] + dist[k, to]; 
                    }
                }
            }
        }

        int answer = 0;

        for (int i = 0; i < n; i++)
        {
            int value = 0;
            for (int j = 0; j < n; j++)
            {
                if (i == j) continue;
                if (dist[i, j] <= 2) // 거리 2 미만 친구만 친구.
                    value++;
            }
            answer = Math.Max(answer, value);
        }

        sw.Write(answer);
    }
}
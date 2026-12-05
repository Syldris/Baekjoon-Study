#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] split = sr.ReadLine().Split();

        int f = int.Parse(split[0]);
        int s = int.Parse(split[1]);
        int g = int.Parse(split[2]);
        int u = int.Parse(split[3]);
        int d = int.Parse(split[4]);

        int[] visited = new int[f + 1];
        Array.Fill(visited, int.MaxValue);

        Queue<int> queue = new();

        queue.Enqueue(s);
        visited[s] = 0;


        while (queue.Count > 0)
        {
            int floor = queue.Dequeue();

            if (floor == g) // 도착.
            {
                sw.Write(visited[floor]);
                return;
            }

            int upFloor = floor + u;
            int downFloor = floor - d;

            // 위층으로 올라가기
            if (upFloor <= f && visited[floor] + 1 < visited[upFloor])
            {
                visited[upFloor] = visited[floor] + 1;
                queue.Enqueue(upFloor);
            }

            // 아래층으로 내려가기
            if (downFloor > 0 && visited[floor] + 1 < visited[downFloor])
            {
                visited[downFloor] = visited[floor] + 1;
                queue.Enqueue(downFloor);
            }
        }

        // 도착 불가.
        sw.Write("use the stairs");
    }
}
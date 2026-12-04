#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        while (true)
        {
            string[] split = sr.ReadLine().Split();

            int w = int.Parse(split[0]);
            int h = int.Parse(split[1]);

            if (w == 0 && h == 0) break;

            int[,] board = new int[h, w];
            bool[,] visited = new bool[h, w];

            for (int r = 0; r < h; r++)
            {
                int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

                for (int c = 0; c < w; c++)
                {
                    board[r, c] = line[c];
                }
            }

            int answer = 0;

            for (int r = 0; r < h; r++)
            {
                for (int c = 0; c < w; c++)
                {
                    if (board[r, c] == 1 && !visited[r, c]) // 아직 미방문한 섬.
                    {
                        BFS(r, c);
                        answer++;
                    }
                }
            }

            sw.WriteLine(answer);

            void BFS(int startR, int startC)
            {
                Queue<(int r, int c)> queue = new();

                queue.Enqueue((startR, startC));
                visited[startR, startC] = true;

                while (queue.Count > 0)
                {
                    (int r, int c) = queue.Dequeue();

                    // 8방향 이동.
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            if (dr == 0 && dc == 0) continue;

                            int pr = r + dr;
                            int pc = c + dc;

                            if (pr < 0 || pc < 0 || pr >= h || pc >= w) continue; // 범위 밖.

                            if (board[pr, pc] == 1 && !visited[pr, pc])
                            {
                                queue.Enqueue((pr, pc));
                                visited[pr, pc] = true;
                            }
                        }
                    }
                }
            }

        }
    }
}
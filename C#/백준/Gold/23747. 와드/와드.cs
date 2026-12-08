#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();
        int rSize = int.Parse(input[0]);
        int cSize = int.Parse(input[1]);

        char[,] board = new char[rSize, cSize];
        for (int r = 0; r < rSize; r++)
        {
            string line = sr.ReadLine();
            for (int c = 0; c < cSize; c++)
                board[r, c] = line[c];
        }


        string[] input2 = sr.ReadLine().Split();

        // 1-index => 0-index
        int curR = int.Parse(input2[0]) - 1;
        int curC = int.Parse(input2[1]) - 1;

        string command = sr.ReadLine();

        List<(int r, int c)> ward = new(); // 와드들 위치 기록.

        foreach (char x in command)
        {
            switch (x)
            {
                case 'W': ward.Add((curR, curC)); break;
                case 'U': curR--; break;
                case 'D': curR++; break;
                case 'L': curC--; break;
                case 'R': curC++; break;
            }
        }

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        bool[,] view = new bool[rSize, cSize];

        // 마지막 위치에서 자기위치 + 상하좌우 위치는 시야 확보.
        view[curR, curC] = true;
        for (int i = 0; i < 4; i++)
        {
            int pr = curR + dr[i];
            int pc = curC + dc[i];

            // 범위 밖인지 체크.
            if (pr < 0 || pr >= rSize || pc < 0 || pc >= cSize)
                continue;

            view[pr, pc] = true;
        }

        bool[,] visited = new bool[rSize, cSize];

        Queue<(int r, int c, char x)> queue = new();

        foreach ((int r, int c) in ward)
        {
            queue.Enqueue((r, c, board[r, c]));
            visited[r, c] = true;
        }

        while (queue.Count > 0)
        {
            (int r, int c, char x) = queue.Dequeue();

            view[r, c] = true; // 시야 확보.

            for (int i = 0; i < 4; i++)
            {
                int pr = r + dr[i];
                int pc = c + dc[i];

                // 범위 밖인지 체크.
                if (pr < 0 || pr >= rSize || pc < 0 || pc >= cSize)
                    continue;

                if (!visited[pr, pc] && board[pr, pc] == x) // 미방문 & 같은 영역일때만.
                {
                    queue.Enqueue((pr, pc, x));
                    visited[pr, pc] = true;
                }
            }
        }

        for (int r = 0; r < rSize; r++)
        {
            for (int c = 0; c < cSize; c++)
            {
                sw.Write(view[r, c] ? '.' : "#");
            }
            sw.WriteLine();
        }
    }
}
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
        int k = int.Parse(input[2]);

        char[,] board = new char[rSize, cSize];
        for (int r = 0; r < rSize; r++)
        {
            string line = sr.ReadLine();
            for (int c = 0; c < cSize; c++)
            {
                board[r, c] = line[c];
            }
        }

        int answer = 0;

        bool[,] visited = new bool[rSize, cSize];
        visited[rSize - 1, 0] = true; // 시작지점 방문체크.

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        DFS(1, rSize - 1, 0); // 시작지점은 왼쪽 아래.

        sw.Write(answer);

        void DFS(int dist, int r, int c)
        {
            if (dist > k) return; // k 넘으면 가지치기. 

            if (dist == k && r == 0 && c == cSize - 1) // 도착지점은 오른쪽 위
            {
                answer++;
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                int pr = r + dr[i];
                int pc = c + dc[i];

                // 범위밖이면 넘기기.
                if (pr < 0 || pc < 0 || pr >= rSize || pc >= cSize) continue;

                // 이미 방문했거나 길이 아닌경우 넘기기.
                if (visited[pr, pc] || board[pr, pc] == 'T') continue;

                visited[pr, pc] = true; // 방문처리

                DFS(dist + 1, pr, pc);

                visited[pr, pc] = false; // 백트래킹 회수.
            }
        }
    }
}
#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        int[,] board = new int[n, n];
        int[,] visited = new int[n, n];
        for (int i = 0; i < n; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);
            for (int j = 0; j < n; j++)
            {
                board[i, j] = line[j];
                visited[i, j] = int.MaxValue / 2;
            }
        }

        // 0,0 좌표에서 0비용으로 시작.
        PriorityQueue<(int r, int c, int totalCost), int> queue = new();
        queue.Enqueue((0, 0, 0), 0);
        visited[0, 0] = 0;

        int[] dr = { 1, 0 };
        int[] dc = { 0, 1 };

        while (queue.Count > 0)
        {
            (int r, int c, int totalCost) = queue.Dequeue();

            if (r == n - 1 && c == n - 1) // 도착.
            {
                sw.Write(totalCost);
                return;
            }

            for (int i = 0; i < 2; i++)
            {
                if (i == 0 && r == n - 1) continue; // r == n-1 이라면 c가 증가하는쪽으로만 이동.
                if (i == 1 && c == n - 1) continue; // c == n-1 이라면 r이 증가하는쪽으로만 이동.

                int moveR = r + dr[i];
                int moveC = c + dc[i];

                int moveCost = totalCost; // 현재까지의 비용.

                if (board[moveR, moveC] >= board[r, c]) // 도착지점 >= 시작지점 이라면 비용발생.
                {
                    moveCost += board[moveR, moveC] - board[r, c] + 1; // 시작지점 > 도착지점이 되게끔 비용지불.
                }

                if (moveCost < visited[moveR, moveC])
                {
                    queue.Enqueue((moveR, moveC, moveCost), moveCost);
                    visited[moveR, moveC] = moveCost;
                }
            }
        }
    }
}
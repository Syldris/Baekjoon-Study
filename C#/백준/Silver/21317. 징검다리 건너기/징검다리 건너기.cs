#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());


        (int smallJump, int bigJump)[] cost = new (int, int)[n - 1];

        for (int i = 0; i < n - 1; i++)
        {
            string[] line = sr.ReadLine().Split();

            int small = int.Parse(line[0]);
            int big = int.Parse(line[1]);

            cost[i] = (small, big);
        }

        int k = int.Parse(sr.ReadLine());


        int[,] dp = new int[n, 2]; // 돌 번호, 슈퍼점프 사용여부.
        for (int i = 0; i < n; i++)
            for (int j = 0; j < 2; j++)
                dp[i, j] = int.MaxValue / 2;

        dp[0, 0] = 0; // 1번돌 노점프 상태에서 시작.

        for (int i = 0; i < n - 1; i++)
        {
            (int smallJumpCost, int bigJumpCost) = cost[i];

            // 작은 점프. (1칸 이동)
            dp[i + 1, 0] = Math.Min(dp[i, 0] + smallJumpCost, dp[i + 1, 0]);
            dp[i + 1, 1] = Math.Min(dp[i, 1] + smallJumpCost, dp[i + 1, 1]);

            // 큰 점프. (2칸 이동)
            if (i + 2 < n)
            {
                dp[i + 2, 0] = Math.Min(dp[i, 0] + bigJumpCost, dp[i + 2, 0]);
                dp[i + 2, 1] = Math.Min(dp[i, 1] + bigJumpCost, dp[i + 2, 1]);
            }

            // 매우 큰 점프 (3칸 이동) 1번만 사용가능.
            if (i + 3 < n)
            {
                dp[i + 3, 1] = Math.Min(dp[i, 0] + k, dp[i + 3, 1]);
            }
        }

        sw.Write(Math.Min(dp[n - 1, 0], dp[n - 1, 1]));
    }
}
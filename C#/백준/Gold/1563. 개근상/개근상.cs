#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        const int MOD = 1000000;

        int[,,] dp = new int[n + 1, 2, 3]; // 지각횟수(최대 1회), 연속 결석횟수(최대 2회)

        dp[0, 0, 0] = 1;

        for (int i = 1; i <= n; i++)
        {
            // 출석하는 경우.
            for (int j = 0; j < 2; j++) // 지각 횟수
                for (int k = 0; k < 3; k++) // 연속 결석 횟수는 0으로 초기화됨.
                    dp[i, j, 0] = (dp[i, j, 0] + dp[i - 1, j, k]) % MOD;

            // 지각하는 경우.(지각은 1번까지만 가능)
            for (int k = 0; k < 3; k++) // 연속 결석 횟수는 0으로 초기화됨.
                dp[i, 1, 0] = (dp[i, 1, 0] + dp[i - 1, 0, k]) % MOD;

            // 결석하는 경우.
            for (int j = 0; j < 2; j++) // 지각 횟수
                for (int k = 1; k < 3; k++) // 연속 결석 횟수는 최대 2회
                    dp[i, j, k] = (dp[i, j, k] + dp[i - 1, j, k - 1]) % MOD;
        }

        int answer = 0;

        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 3; j++)
                answer = (answer + dp[n, i, j]) % MOD;

        sw.Write(answer);
    }
}
#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(sr.ReadLine());
            arr[i] = value;
        }

        int[,] dp = new int[n, 3]; // [포도잔 위치, 연속으로 마신횟수]

        dp[0, 1] = arr[0];

        for (int i = 1; i < n; i++)
        {
            // 안마시는 경우.
            dp[i, 0] = Math.Max(Math.Max(dp[i - 1, 0], dp[i - 1, 1]), dp[i - 1, 2]);

            // 마시는 경우.
            dp[i, 1] = dp[i - 1, 0] + arr[i];
            dp[i, 2] = dp[i - 1, 1] + arr[i];
        }

        sw.Write(Math.Max(Math.Max(dp[n - 1, 0], dp[n - 1, 1]), dp[n - 1, 2]));
    }
}
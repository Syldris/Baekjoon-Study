#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int k = int.Parse(input[1]);

        int[] arr = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

        int answer = 0;

        int start = 0, end = -1; // 0,0 시작을 위해 보정 처리.
        int odd = 0;

        // 연속한 수열안에서 홀수가 k개 이하이면 된다.

        while (end != n - 1)
        {
            if (odd <= k) // 홀수가 k개 이하면 end쪽으로 범위증가.
            {
                end++;
                if (arr[end] % 2 == 1) // 홀수인지 판정.
                    odd++;
            }

            while (odd > k) // k개 초과하면 start쪽 늘려서 범위줄임.
            {
                if (arr[start] % 2 == 1) odd--;
                start++;
            }

            int range = end - start + 1;

            answer = Math.Max(answer, range - odd); // 범위 - 홀수갯수 = 범위내 짝수갯수.
        }

        sw.Write(answer);
    }
}
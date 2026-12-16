#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int l = int.Parse(input[1]);

        // 연속된 수열로 n을 만든다면
        // x, x + 1, x + 2 형식이고. 뒤에 상수(1 ~ (len-1) 합)를 제거한뒤
        // 값이 x * len 이라면 연속된 수열로 만들수있음을 알 수 있다.

        int c = (l - 1) * l / 2; // 1~ l - 1 까지 더한 상수

        for (int len = l; len <= 100; len++)
        {
            int value = n - c;

            if (value < 0) break; // 값이 0이하면 음수가 들어가니 중단.

            if (value % len == 0)
            {
                int[] result = new int[len];

                int x = value / len;

                for (int i = 0; i < len; i++)
                    result[i] = x + i;

                sw.Write(String.Join(' ', result));
                return;
            }

            c += len; // 다음 계산을 위해 상수를 더함.
        }

        sw.Write(-1);
    }
}
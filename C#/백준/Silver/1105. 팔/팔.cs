#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        if (input[0].Length != input[1].Length) // 자릿수가 다르면 무조건 8이 안들어가게 만들수있음.
        {
            sw.Write(0);
            return;
        }

        int n = input[0].Length;
        int answer = 0;
        for (int i = 0; i < n; i++)
        {
            if (input[0][i] != input[1][i]) // 자릿수 숫자가 다르면 바로 머뭄
                break;

            if (input[0][i] == '8' && input[1][i] == '8')
                answer++;
        }

        sw.Write(answer);
    }
}
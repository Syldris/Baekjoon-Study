#nullable disable
using System.Text;

class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string input = sr.ReadLine();

        const int SIZE = 26;

        int[] alphaBet = new int[SIZE]; // a ~ z알파벳 갯수.

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            alphaBet[c - 'A']++;
        }

        int oddIndex = -1;

        for (int i = 0; i < alphaBet.Length; i++)
        {
            if (alphaBet[i] % 2 == 1) // 홀수개있는 알파벳 판별
            {
                if (input.Length % 2 == 0 || oddIndex != -1) // 짝수길이 팰린드롬이거나 홀수알파벳이 여러종류면 불가능.
                {
                    sw.Write("I'm Sorry Hansoo");
                    return;
                }
                oddIndex = i;
            }
        }

        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < SIZE; i++)
        {
            int value = alphaBet[i] / 2; // 팰린드롬 맞추기 위해 절반만큼 사용. (홀수는 자동버림)

            for (int j = 0; j < value; j++)
                sb.Append((char)('A' + i));
        }

        if (oddIndex != -1) // 홀수 알파벳 1종류 있으면 중간에 넣기.
            sb.Append((char)('A' + oddIndex));

        for (int i = SIZE - 1; i >= 0; i--) // 역순으로 팰린드롬 맞추기.
        {
            int value = alphaBet[i] / 2;

            for (int j = 0; j < value; j++)
                sb.Append((char)('A' + i));
        }

        sw.Write(sb);
    }
}
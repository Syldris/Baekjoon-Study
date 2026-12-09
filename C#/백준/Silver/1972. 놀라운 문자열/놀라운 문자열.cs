#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        while (true)
        {
            string line = sr.ReadLine();

            if (line == "*")
                break;

            HashSet<(char a, char b)> hash = new();

            bool surprising = true;

            int n = line.Length;

            for (int i = 1; i < n - 1; i++) // 거리가 i만큼 벌어져있는 문자열 2개 쌍
            {
                hash.Clear(); // 거리가 달라질때마다 초기화.(거리가 같은 쌍 끼리만 중복 체크)
                if(!surprising) break;

                for (int j = 0; j < n - i; j++) // start 지점 j. end지점 j+i.
                {
                    if (!hash.Contains((line[j], line[j + i])))
                    {
                        hash.Add((line[j], line[j + i]));
                    }
                    else
                    {
                        surprising = false; 
                        break;
                    }

                }
            }

            sw.WriteLine(surprising ? $"{line} is surprising." : $"{line} is NOT surprising.");
        }
    }
}
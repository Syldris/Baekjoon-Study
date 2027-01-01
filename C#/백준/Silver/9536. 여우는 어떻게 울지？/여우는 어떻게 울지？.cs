#nullable disable
using System.Text;

class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int testcase = int.Parse(sr.ReadLine());

        for (int t = 0; t < testcase; t++)
        {
            HashSet<string> hash = new();
            StringBuilder sb = new();

            string[] input = sr.ReadLine().Split(); 

            while (true)
            {
                string line = sr.ReadLine();
                if (line == "what does the fox say?")
                    break;

                string[] split = line.Split();

                hash.Add(split[2]);
            }

            foreach (var item in input)
            {
                if(!hash.Contains(item))
                    sb.Append($"{item} ");
            }

            sw.WriteLine(sb);
        }
    }
}
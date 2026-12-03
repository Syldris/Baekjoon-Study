#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        Dictionary<string, bool> dict = new();

        for (int i = 0; i < n; i++)
        {
            string[] input = sr.ReadLine().Split();

            string a = input[0];
            string b = input[1];

            if (!dict.ContainsKey(a))
                dict.Add(a, false);

            if (!dict.ContainsKey(b))
                dict.Add(b, false);

            if(a == "ChongChong")
                dict[a] = true;

            if(b == "ChongChong")
                dict[b] = true;

            if (dict[a] || dict[b])
            {
                dict[a] = true;
                dict[b] = true;
            }
        }

        int answer = 0;

        foreach (var item in dict)
        {
            if(item.Value)
                answer++;
        }

        sw.Write(answer);
    }
}
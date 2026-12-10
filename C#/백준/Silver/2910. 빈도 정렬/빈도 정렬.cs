#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int c = int.Parse(input[1]);

        int[] arr = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

        Dictionary<int, (int number, int order)> dict = new(); // [숫자] = (등장 횟수, 첫 등장 위치)

        for (int i = 0; i < n; i++)
        {
            int x = arr[i];
            if (dict.ContainsKey(x))
                dict[x] = (dict[x].number + 1, dict[x].order);
            else
                dict.Add(x, (1, i));
        }

        List<(int value, int number, int order)> list = new();

        foreach (var item in dict)
        {
            list.Add((item.Key, item.Value.number, item.Value.order));
        }

        list.Sort((a, b) => 
        {
            if (a.number != b.number)
                return b.number.CompareTo(a.number);
            else if (a.order != b.order)
                return a.order.CompareTo(b.order);

            return 0;
        });

        List<int> answer = new();

        foreach ((int value, int number, int order) in list)
        {
            for (int i = 0; i < number; i++)
            {
                answer.Add(value);
            }
        }

        sw.Write(string.Join(' ', answer));
    }
}
#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();
        int n = int.Parse(input[0]);
        int x = int.Parse(input[1]);

        int[] arr = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

        int value = 0;
        for (int i = 0; i < x; i++)
            value += arr[i];

        int maxPeople = value; // 최대 방문자 수
        int period = 1; // 최대 방문자 수 기간.


        for (int i = x; i < n; i++)
        {
            value -= arr[i - x];
            value += arr[i];

            if(value > maxPeople)
            {
                maxPeople = value;
                period = 1;
            }
            else if (value == maxPeople)
            {
                period++;
            }
        }

        if (maxPeople == 0)
        {
            sw.Write("SAD");
        }
        else
        {
            sw.WriteLine(maxPeople);
            sw.WriteLine(period);
        }
    }
}
#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        long n = long.Parse(input[0]);
        long m = long.Parse(input[1]);

        sw.Write(n % (m + 1) == 1 ? "Can't win" : "Can win");
    }
}
#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int testcase = int.Parse(sr.ReadLine());
        HashSet<int> hash = new HashSet<int>();

        for (int i = 0; i < testcase; i++)
        {
            int n = int.Parse(sr.ReadLine());
            int[] arr = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            hash.Clear();
            foreach (var item in arr)
                hash.Add(item);

            int m = int.Parse(sr.ReadLine());
            int[] arr2 = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            foreach (var item in arr2)
                sw.WriteLine(hash.Contains(item) ? 1 : 0);
        }        
    }
}
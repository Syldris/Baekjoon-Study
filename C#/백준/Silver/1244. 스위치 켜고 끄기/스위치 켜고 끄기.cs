#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        int[] arr = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

        int m = int.Parse(sr.ReadLine());

        for (int i = 0; i < m; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            int type = line[0];
            int number = line[1];

            if (type == 1)
            {
                for (int k = number - 1; k < n; k += number)
                    arr[k] = arr[k] ^ 1; // 0 <=> 1 변환
            }
            else
            {
                int left = number - 1;
                int right = number - 1;
                for (int k = 1; k < n; k++)
                {
                    if (left - 1 >= 0 && right + 1 < n && arr[left - 1] == arr[right + 1])
                    {
                        left--;
                        right++;
                    }
                    else break;
                }

                for (int k = left; k <= right; k++)
                {
                    arr[k] = arr[k] ^ 1; // 0 <=> 1 변환
                }
            }
        }

        for (int i = 0; i < arr.Length; i++)
        {
            if (i != 0 && i % 20 == 0) sw.WriteLine();
            sw.Write($"{arr[i]} ");
        }
    }
}
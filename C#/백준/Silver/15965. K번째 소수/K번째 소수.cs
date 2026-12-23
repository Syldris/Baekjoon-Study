#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int k = int.Parse(sr.ReadLine());

        const int SIZE = 30000000; // 소수 50만개 대략 소수비율 고려해서 ~3천만까지.

        bool[] isPrime = new bool[SIZE];

        Array.Fill(isPrime, true);
        // 0과 1 예외 처리.
        isPrime[0] = false;
        isPrime[1] = false;

        for (int i = 2; i * i < SIZE; i++) // i * i 까지만 확인해도 됨. i = n * m 일때  n > sqrt(SIZE) 이라도 m < sqrt(SIZE) 이니 m * n 으로 제거 됨.
        {
            if (!isPrime[i]) continue; // i가 소수가 아니면 i배수는 이미 전부 소수판정 했으니 스킵.
            for (int j = i * i; j < SIZE; j += i) // 2 4 6 8.. 2x1,2x2,2x3,2x4 순으로 제거하니 3x2..는 스킵하고 i*i부터 제거해도 됨. 
            {
                isPrime[j] = false;
            }
        }

        int order = 0;

        for (int i = 0; i < SIZE; i++)
        {
            if (isPrime[i])
                order++;

            if (order == k)
            {
                sw.Write(i);
                return;
            }
        }
    }
}
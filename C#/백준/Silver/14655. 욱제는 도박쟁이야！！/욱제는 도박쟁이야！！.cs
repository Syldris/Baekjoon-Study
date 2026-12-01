#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());
        int[] arr1 = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);
        int[] arr2 = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

        // answer = arr1 - arr2 이고 
        // 동전을 뒤집어서 부호를 바꿀수있음.
        // 3개를 연달아서 뒤집어야하지만 범위를 벗어나서 양끝만 뒤집거나 2개만 뒤집는것도 가능하며, 횟수도 무제한이므로
        // 항상 arr1은 모두 양수. arr2은 모두 음수로 만들수 있다.

        int answer = 0;

        for (int i = 0; i < n; i++)
        {
            answer += Math.Abs(arr1[i]);
            answer += Math.Abs(arr2[i]);
        }

        sw.Write(answer);
    }
}
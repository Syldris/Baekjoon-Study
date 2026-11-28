#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();
        int n = int.Parse(input[0]);
        int k = int.Parse(input[1]);

        int answer = -1;

        int[] arrA = Array.ConvertAll(sr.ReadLine().Split(), int.Parse); // 단맛
        int[] arrB = Array.ConvertAll(sr.ReadLine().Split(), int.Parse); // 짠맛
        int[] arrC = Array.ConvertAll(sr.ReadLine().Split(), int.Parse); // 눈치

        bool[] isEat = new bool[n];

        DFS(-1, 0, 0);

        sw.Write(answer);

        // 이전에 먹은 음식, 먹은갯수, 점수, 긴장감.
        void DFS(int prev, int depth, int score)
        {

            if (depth == n) // 육회 비빔밥을 다먹으면 갱신.
            {
                answer = Math.Max(answer, score);
                return;
            }

            for (int i = 0; i < n; i++)
            {
                if (!isEat[i])
                {
                    int nextScore = score;

                    if (prev != -1) // 2번째부터 기록.
                    {
                        nextScore += arrA[prev] * arrB[i]; // A(i-1) * Bi 만큼 맛있다.
                        int nextPressure = arrC[prev] * arrC[i]; // C(i-1) * Ci 만큼 눈치받음.

                        if (nextPressure > k) continue; // 눈칫밥이 k초과하면 밥을 못먹는다..
                    }

                    isEat[i] = true;
                    DFS(i, depth + 1, nextScore);
                    isEat[i] = false;
                }
            }
        }
    }
}
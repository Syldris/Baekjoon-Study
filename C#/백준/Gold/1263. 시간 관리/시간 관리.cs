#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());


        (int t, int s)[] work = new (int t, int s)[n];

        for (int i = 0; i < n; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            work[i] = (line[0], line[1]);
        }

        Array.Sort(work, (a, b) => a.s.CompareTo(b.s)); // 마감시간 기준으로 정렬.

        int maxLateTime = int.MaxValue; // 최대로 늦잠잘수있는 시간

        int time = 0; // 현재 시간.

        for (int i = 0; i < n; i++)
        {
            time += work[i].t;
            if (time > work[i].s) // 어떻게 해도 마감시간을 못지키는 경우.
            {
                sw.Write(-1);
                return;
            }

            int latetime = work[i].s - time; // 미룰수있는 최대시간.

            maxLateTime = Math.Min(maxLateTime, latetime); // 하나라도 늦으면 안되니 미룰수있는 최대시간 중 min.
        }

        sw.WriteLine(maxLateTime);
    }
}
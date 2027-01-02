#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        string[] input = sr.ReadLine().Split();

        int n = int.Parse(input[0]);
        int m = int.Parse(input[1]);
        int k = int.Parse(input[2]);

        PriorityQueue<int, int> queue = new();


        for (int i = 0; i < n; i++)
        {
            int x = int.Parse(sr.ReadLine());
            queue.Enqueue(x, -x); // 큰거부터 처리하게끔 maxHeap
        }

        int score = 0;

        List<int> list = new List<int>();

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();

            score = (score / 2) + node; // 이전날/2 + 현재일 중요도
            list.Add(score);

            node -= m; // 일을 처리하면 m만큼 중요도 감소.

            if (node > k) // k이하가 될때까지 다시 일해야함.
                queue.Enqueue(node, -node);
        }

        sw.WriteLine(list.Count);
        foreach (var item in list)
        {
            sw.WriteLine(item);
        }
    }
}
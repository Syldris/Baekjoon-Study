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

        int[] trains = new int[n];

        for (int i = 0; i < m; i++)
        {
            int[] line = Array.ConvertAll(sr.ReadLine().Split(), int.Parse);

            int command = line[0];
            int trainNumber = line[1] - 1; // 1-index => 0-index

            if (command == 1) // x번 착석
            {
                int x = line[2] - 1;
                trains[trainNumber] |= 1 << x;
            }
            else if (command == 2) // x번 하차
            {
                int x = line[2] - 1;

                if ((trains[trainNumber] & (1 << x)) != 0) // x번 착석되어 있다면.
                    trains[trainNumber] -= 1 << x; // 빼서 하차시키기. 
            }
            else if (command == 3) // 뒤로 한칸 밀기
            {
                trains[trainNumber] = (trains[trainNumber] << 1) % (1 << 20); // 20번 초과부턴 하차.
            }
            else // 앞쪽으로 한칸밀기
            {
                trains[trainNumber] = trains[trainNumber] >> 1; 
            }
        }

        HashSet<int> hash = new();

        for (int i = 0; i < n; i++)
            hash.Add(trains[i]);

        sw.Write(hash.Count);
    }
}
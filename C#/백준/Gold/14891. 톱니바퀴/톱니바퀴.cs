#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        bool[,] gear = new bool[4, 8]; // [톱니바퀴 번호, 톱니 방향] N극은 false, S극은 true

        for (int i = 0; i < 4; i++)
        {
            string line = sr.ReadLine();
            for (int j = 0; j < 8; j++)
            {
                gear[i, j] = line[j] - '0' == 1;
            }
        }

        int k = int.Parse(sr.ReadLine());

        for (int i = 0; i < k; i++)
        {
            string[] input = sr.ReadLine().Split();

            int order = int.Parse(input[0]) - 1; // 1-index => 0-index
            int dir = int.Parse(input[1]);
            int curDir = dir;

            List<(int order, int dir)> list = new();

            list.Add((order, dir));

            for (int j = order - 1; j >= 0; j--) // 왼쪽 톱니바퀴
            {
                if (gear[j, 2] == gear[j + 1, 6]) break; // 서로 같은극이면 회전 종료.

                curDir *= -1; // 시계 => 반시계 => 시계 방향 회전.
                list.Add((j, curDir));
            }

            curDir = dir; // 원래 상태 복구.

            for (int j = order + 1; j < 4; j++) // 오른쪽 톱니바퀴
            {
                if (gear[j - 1, 2] == gear[j, 6]) break; // 서로 같은극이면 회전 종료.

                curDir *= -1;
                list.Add((j, curDir));
            }

            foreach (var item in list)  // n,s극 판정후에 기어 돌리기.   
                Rotation(item.order, item.dir);
        }

        void Rotation(int number, int dir)
        {
            bool[] arr = new bool[8];
            if (dir == 1) // 시계방향
            {
                arr[0] = gear[number, 7];
                for (int i = 1; i < 8; i++)
                    arr[i] = gear[number, i - 1];
            }
            else // 반시계방향
            {
                arr[7] = gear[number, 0];

                for (int i = 0; i < 7; i++)
                    arr[i] = gear[number, i + 1];
            }

            for (int i = 0; i < 8; i++)
                gear[number, i] = arr[i];
        }

        int score = 0;
        for (int i = 0; i < 4; i++)
        {
            if (gear[i, 0])
                score += (int)Math.Pow(2, i); // 12시가 S극일때, 1,2,4,8점
        }

        sw.Write(score);
    }
}
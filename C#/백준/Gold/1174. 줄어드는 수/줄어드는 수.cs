#nullable disable
class Program
{
    static void Main()
    {
        using StreamReader sr = new StreamReader(Console.OpenStandardInput(), bufferSize: 1 << 16);
        using StreamWriter sw = new StreamWriter(Console.OpenStandardOutput(), bufferSize: 1 << 16);

        int n = int.Parse(sr.ReadLine());

        long answer = -1;
        long value = 0; // 현재 값.

        int number = 0; // 만든 줄어드는수 갯수

        for (int i = 1; i <= 10; i++) // 자릿수 별로 10자릿수까지 시도. ( 숫자가 11개 이상이면 0~9 는 10개니까 줄어드는수 불가.)
        {
            BackTrack(10, 0, i);
        }

        // n번째 만들었으면 value. 없다면 -1.
        sw.Write(answer);

        void BackTrack(int prev, int curLen, int targetLen) // 이전숫자, 현재 길이, 목표 길이.
        {
            if (number == n) return; // n개 만들었으면 종료.

            if (curLen == targetLen)
            {
                number++;

                if (number == n) answer = value; 
                return;
            }

            for (int i = 0; i < prev; i++) // 작은수부터 시도.
            {
                value = value * 10 + i;
                BackTrack(i, curLen + 1, targetLen);

                value /= 10; // 복원
            }
        }
    }
}
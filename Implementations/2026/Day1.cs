namespace Implementations._2026
{
    internal class Day1 : Day
    {
        public override void Run(string puzzleData)
        {
            Dictionary<int, int> numbers = [];
            foreach (var number in puzzleData.Split("\n"))
            {
                if (string.IsNullOrEmpty(number))
                    continue;

                if (int.TryParse(number, out int num))
                {
                    numbers[num] = numbers.ContainsKey(num) ? numbers[num] + 1 : 1;
                }
            }

            var sortedDict = _secondStar ? from entry in numbers orderby entry.Value ascending select entry :
                from entry in numbers orderby entry.Value descending select entry;
            long result = 1;

            for (int i = 0; i < 3; i++)
            {
                if (sortedDict.Skip(i).FirstOrDefault() is var (key, value))
                {
                    result *= key;
                }
            }

            _result = result.ToString();
        }

        public override void TestRun()
        {
            string input = "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76";
            Run(input);
        }

    }
}

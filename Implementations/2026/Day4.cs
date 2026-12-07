namespace Implementations._2026
{
    internal class Day4 : Day
    {

        private const int RED = 1;
        private const int ORANGE = 2;
        private const int YELLOW = 3;
        private const int GREEN = 4;
        private const int BLUE = 5;
        private const int VIOLET = 6;

        private string getNextPattern(int i)
        {
            List<int> senaryBase = [];

            while (i > 0)
            {
                senaryBase.Add(i % 7);
                i = i / 7;
            }

            senaryBase.Reverse();
            string pattern = "";
            foreach (var remainder in senaryBase)
            {
                switch (remainder)
                {
                    case RED:
                        pattern += "r";
                        break;
                    case ORANGE:
                        pattern += "o";
                        break;
                    case YELLOW:
                        pattern += "y";
                        break;
                    case GREEN:
                        pattern += "g";
                        break;
                    case BLUE:
                        pattern += "b";
                        break;
                    case VIOLET:
                        pattern += "v";
                        break;
                }
            }
            return pattern;

        }

        public List<string> veryHigh = [];

        public List<string> seven = [];
        public List<string> six = [];
        public List<string> five = [];
        public List<string> four = [];
        public List<string> three = [];
        public List<string> two = [];

        public void logBarcode(int instructionCount, string barcode)
        {
            if (instructionCount == 2)
                two.Add(barcode);
            if (instructionCount == 3)
                three.Add(barcode);
            if (instructionCount == 4)
                four.Add(barcode);
            if (instructionCount == 5)
                five.Add(barcode);
            if (instructionCount == 6)
                six.Add(barcode);
            if (instructionCount == 7)
                seven.Add(barcode);
            if (instructionCount > 7)
                veryHigh.Add(barcode);
        }


        public override void Run(string puzzleData)
        {
            long instructionCount = _secondStar ? 0 : -1;
            var lines = puzzleData.Split('\n').ToList();
            if (_secondStar)
                lines = new List<string> { string.Join("", lines) };
            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];

                if (onlyOneInstruction(line))
                {
                    instructionCount += 1;
                    continue;
                }

                var count = findPattern(line);
                //logBarcode(count, line);
                instructionCount += count;
            }

            _result = instructionCount.ToString();
        }

        private long findPattern(string barcode)
        {
            long instructionCount = 2;
            while (instructionCount < barcode.Count())
            {
                bool found = true;
                char[] pattern = barcode.ToArray();
                for (int i = 0; i < barcode.Count(); i++)
                {
                    var ch = barcode[i];
                    if (ch == '?')
                        continue;
                    var mustFit = i % instructionCount;
                    if (pattern[mustFit] == ch)
                        continue;
                    else if (pattern[mustFit] == '?')
                        pattern[mustFit] = ch;
                    else
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                    return instructionCount;
                instructionCount++;
            }
            return barcode.Count();
        }

        private bool onlyOneInstruction(string barcode)
        {
            char oneFound = '-';
            foreach (var ch in barcode)
            {
                if (ch != '?')
                {
                    if (oneFound == '-' || oneFound == ch)
                        oneFound = ch;
                    else
                        return false;
                }
            }
            return true;
        }


        public override void TestRun()
        {
            string input = _secondStar ? "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r" : "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???";
            Run(input);
        }
    }
}

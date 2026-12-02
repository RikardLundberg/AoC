namespace Implementations._2026
{
    internal class Day2 : Day
    {
        private const int RED_POS = 0;
        private const int ORANGE_POS = 1;
        private const int YELLOW_POS = 2;
        private const int GREEN_POS = 3;
        private const int BLUE_POS = 4;
        private const int VIOLET_POS = 5;

        public override void Run(string puzzleData)
        {
            var steps = _secondStar ? secondStarSteps(puzzleData.ToCharArray()) : firstStarSteps(puzzleData.ToCharArray());
            _result = steps.ToString();
        }

        private int secondStarSteps(char[] instructions)
        {
            int steps = 0, length = 0;
            var containsColor = new bool[6] { true, false, false, false, false, false };
            foreach (var instruction in instructions)
            {
                var targetPosition = getPosition(instruction);
                if (targetPosition < 0) continue;

                length++;
                containsColor[targetPosition] = true;
            }
            for (int i = 1; i < containsColor.Length; i++)
                if (containsColor[i])
                    length--;

            var input = "";
            input += containsColor[5] ? "v" : "";
            input += containsColor[4] ? "b" : "";
            input += containsColor[3] ? "g" : "";
            input += containsColor[2] ? "y" : "";
            input += containsColor[1] ? "o" : "";
            steps += firstStarSteps(input.ToCharArray());

            return steps + length * 6;
        }

        private int firstStarSteps(char[] instructions)
        {
            var currentPosition = RED_POS;
            var steps = 0;
            foreach (var instruction in instructions)
            {
                var targetPosition = getPosition(instruction);
                if (targetPosition < 0) continue;
                var distance = (targetPosition - currentPosition) % 6;
                while (distance <= 0) distance += 6;
                steps += distance;
                currentPosition = targetPosition;
            }
            return steps;
        }

        private int getPosition(char color)
        {
            return color switch
            {
                'r' => RED_POS,
                'o' => ORANGE_POS,
                'y' => YELLOW_POS,
                'g' => GREEN_POS,
                'b' => BLUE_POS,
                'v' => VIOLET_POS,
                _ => -1
            };
        }

        public override void TestRun()
        {
            string input = _secondStar ? "roygbvroygbvroygbv" : "obbvb";
            Run(input);
        }

    }
}

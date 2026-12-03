using Common.Graphs;

namespace Implementations._2026
{
    internal class Day3 : Day
    {
        public override void Run(string puzzleData)
        {
            string[] lines = puzzleData.Split('\n');
            List<GridVertex> vertices = GridVertex.ParseGridVertices(lines, '#');
            var squareCount = 0;

            while (vertices.Count > 3)
            {
                var currentVertex = vertices[0];
                vertices.RemoveAt(0);

                for (int i = 0; i < vertices.Count; i++)
                {
                    if (!_secondStar)
                    {
                        var rightTopVertex = vertices[i];
                        if (rightTopVertex.Y != currentVertex.Y)
                            continue;

                        var squareSide = rightTopVertex.X - currentVertex.X;

                        if (!vertices.Where(v => v.X == currentVertex.X && v.Y == currentVertex.Y + squareSide).Any())
                            continue;
                        if (vertices.Where(v => v.X == currentVertex.X + squareSide && v.Y == currentVertex.Y + squareSide).Any())
                            squareCount++;
                    }
                    else
                    {
                        var rightTopVertex = vertices[i];

                        var squareXDiff = rightTopVertex.X - currentVertex.X;
                        var squareYDiff = rightTopVertex.Y - currentVertex.Y;

                        if (squareXDiff < 0 || squareYDiff < 0)
                            continue;

                        if (!vertices.Where(v => v.X == currentVertex.X - squareYDiff && v.Y == currentVertex.Y + squareXDiff).Any())
                            continue;
                        if (vertices.Where(v => v.X == rightTopVertex.X - squareYDiff && v.Y == rightTopVertex.Y + squareXDiff).Any())
                            squareCount++;
                    }
                }
            }

            _result = squareCount.ToString();

        }

        public override void TestRun()
        {
            if (_secondStar)
            {
                assertRun("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", 1);
                assertRun(".#...\r\n....#\r\n.....\r\n#....\r\n...#.", 1);
                assertRun("..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", 1);
                assertRun("....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....", 1);
                assertRun("#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", 6);
                assertRun("..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", 6);
                assertRun("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 5);
                assertRun("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", 196);
            }
            else
            {
                assertRun("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", 1);
                assertRun(".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", 1);
                assertRun(".....\r\n.....\r\n.##..\r\n.##..\r\n.....", 1);
                assertRun("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 1);
                assertRun("#..#\r\n.##.\r\n.##.\r\n#..#", 2);
                assertRun("#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", 2);
                assertRun("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", 2);
                assertRun(".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", 2);
                assertRun("#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", 5);
                assertRun("#####\r\n#####\r\n#####\r\n#####\r\n#####", 30);
            }
            _result = "Passed!";
        }

        private void assertRun(string puzzleData, int expected)
        {
            Run(puzzleData);
            if (!_result.Equals(expected.ToString()))
            {
                throw new InvalidOperationException($"Expected {expected}, but got {_result}");
            }
        }
    }
}

namespace Implementations._2026
{
    internal class Day6 : Day
    {
        public override void Run(string puzzleData)
        {
            List<Vertex> vertices = [];
            foreach (var line in puzzleData.Split('\n'))
            {
                if (string.IsNullOrEmpty(line))
                    continue;

                var parts = line.Split('-');
                if (!vertices.Any(v => v.Index == int.Parse(parts[0])))
                    vertices.Add(new Vertex(int.Parse(parts[0])));
                var mainVertex = vertices.First(v => v.Index == int.Parse(parts[0]));
                var semiParts = parts[1].Split(',');
                foreach (var semiPart in semiParts)
                {
                    if (!vertices.Any(v => v.Index == int.Parse(semiPart)))
                        vertices.Add(new Vertex(int.Parse(semiPart)));

                    var neighbourVertex = vertices.First(v => v.Index == int.Parse(semiPart));
                    mainVertex.Neighbours.Add(neighbourVertex);
                    neighbourVertex.Neighbours.Add(mainVertex);
                }
            }



            var frame = vertices.Where(x => x.Neighbours.Count == 2 || x.Neighbours.Count == 3).ToList();

            var puzzle = new Puzzle();
            puzzle.AddFrame(frame);

            var remainingVertices = vertices.Except(frame).ToList();

            var frameCount = 1;

            while (remainingVertices.Count > 1)
            {
                var newFrame = new List<Vertex>();
                foreach (var vertex in remainingVertices.ToList())
                {
                    foreach (var frameVertex in frame)
                    {
                        if (vertex.Neighbours.Contains(frameVertex))
                        {
                            newFrame.Add(vertex);
                            remainingVertices.Remove(vertex);
                        }
                    }
                }

                var tmpFrame = new List<Vertex>();
                foreach (var vertex in newFrame)
                {
                    tmpFrame.Add(vertex);
                }

                puzzle.AddInnerFrame(tmpFrame);
                puzzle.Print();

                frame = newFrame;
                frameCount++;
            }

            puzzle.Print();
            _result = remainingVertices[0].Index.ToString();
        }

        public override void TestRun()
        {
            string puzzleData = "7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3";
            Run(puzzleData);
        }
    }

    internal class Puzzle
    {
        private List<List<Vertex>> puzzlePieces { get; set; } = new List<List<Vertex>>();
        private int currentFrame { get; set; } = 0;
        private Vertex currentPiece { get; set; } = null;


        public void AddInnerFrame(List<Vertex> wholeFrame)
        {
            var rowAbove = puzzlePieces[currentFrame - 1];
            var newRow = puzzlePieces[currentFrame];
            for (int i = currentFrame; i < newRow.Count - currentFrame; i++)
            {
                foreach (var piece in wholeFrame)
                {
                    if (newRow[i - 1].Neighbours.Select(x => x.Index).ToList().Contains(piece.Index) && rowAbove[i].Neighbours.Select(x => x.Index).ToList().Contains(piece.Index))
                    {
                        currentPiece = piece;
                        break;
                    }
                }
                newRow[i] = currentPiece;
                wholeFrame.Remove(currentPiece);
            }

            for (int i = currentFrame; i < puzzlePieces.Count - currentFrame; i++)
            {
                foreach (var piece in wholeFrame)
                {
                    if (puzzlePieces[i][newRow.Count - currentFrame].Neighbours.Select(x => x.Index).ToList().Contains(piece.Index) && currentPiece.Neighbours.Select(x => x.Index).ToList().Contains(piece.Index))
                    {
                        currentPiece = piece;
                        break;
                    }
                }
                puzzlePieces[i][newRow.Count - currentFrame - 1] = currentPiece;
                wholeFrame.Remove(currentPiece);
            }


            // Fill bottom row
            for (int i = puzzlePieces.Count - currentFrame - 1; i >= currentFrame; i--)
            {
                foreach (var piece in wholeFrame)
                {
                    if (puzzlePieces[puzzlePieces.Count - currentFrame][i].Neighbours.Select(x => x.Index).ToList().Contains(piece.Index) && currentPiece.Neighbours.Select(x => x.Index).ToList().Contains(piece.Index))
                    {
                        currentPiece = piece;
                        break;
                    }
                }
                puzzlePieces[puzzlePieces.Count - currentFrame - 1][i] = currentPiece;
                wholeFrame.Remove(currentPiece);
            }

            for (int i = puzzlePieces.Count - currentFrame - 1; i > currentFrame; i--)
            {
                foreach (var piece in wholeFrame)
                {
                    if (puzzlePieces[i][currentFrame - 1].Neighbours.Select(x => x.Index).ToList().Contains(piece.Index) && currentPiece.Neighbours.Select(x => x.Index).ToList().Contains(piece.Index))
                    {
                        currentPiece = piece;
                        break;
                    }
                }
                puzzlePieces[i][currentFrame] = currentPiece;
                wholeFrame.Remove(currentPiece);
            }

            currentFrame++;
        }

        public void Print()
        {
            var file = "C:\\TEMP\\output.txt";
            if (File.Exists(file))
                File.Delete(file);

            using StreamWriter writer = new StreamWriter("C:\\TEMP\\output.txt");
            foreach (var row in puzzlePieces)
            {
                var str = "";
                foreach (var piece in row)
                {
                    var pieceStr = piece == null ? "null" : piece.ToString();
                    str += pieceStr + " - ";
                }
                writer.WriteLine(str);
            }
        }

        public void AddFrame(List<Vertex> wholeFrame)
        {
            var corners = wholeFrame.Where(x => x.Neighbours.Count == 2).ToList();
            var frame = wholeFrame.Where(x => x.Neighbours.Count == 3).ToList();
            var topRow = new List<Vertex>();
            currentPiece = corners[0];
            corners.Remove(currentPiece);
            topRow.Add(currentPiece);

            while (fitPiece(frame))
                topRow.Add(currentPiece);
            if (fitPiece(corners))
                topRow.Add(currentPiece);

            puzzlePieces.Add(topRow);

            while (fitPiece(frame))
            {
                var newRow = new List<Vertex>();
                for (int i = 0; i < topRow.Count; i++)
                    newRow.Add(null);
                newRow[newRow.Count - 1] = currentPiece;
                puzzlePieces.Add(newRow);
            }
            if (fitPiece(corners))
            {
                var newRow = new List<Vertex>();
                for (int i = 0; i < topRow.Count; i++)
                    newRow.Add(null);
                newRow[newRow.Count - 1] = currentPiece;
                puzzlePieces.Add(newRow);
            }

            var lastRow = puzzlePieces[puzzlePieces.Count - 1];
            int index = lastRow.Count - 2;
            while (fitPiece(frame))
            {
                lastRow[index] = currentPiece;
                index--;
            }
            if (fitPiece(corners))
            {
                lastRow[0] = currentPiece;
            }

            index = puzzlePieces.Count - 2;
            while (fitPiece(frame))
            {
                puzzlePieces[index][0] = currentPiece;
                index--;
            }
            currentFrame++;
        }


        private bool fitPiece(List<Vertex> vertices)
        {
            Vertex found = null;
            foreach (var vertex in vertices)
            {
                var indeces = vertices.Select(x => x.Index).ToList();
                indeces.Sort();
                foreach (var neighBour in currentPiece.Neighbours)
                    if (neighBour.Index == vertex.Index)
                    {
                        currentPiece = vertex;
                        found = vertex;
                        break;
                    }
                if (found != null)
                {
                    vertices.Remove(found);
                    return true;
                }
            }


            return false;
        }
    }

    internal class Vertex
    {
        public int Index { get; set; }
        public List<Vertex> Neighbours { get; set; } = new List<Vertex>();
        public override string ToString()
        {
            var str = Index.ToString();
            while (str.Count() < 4)
                str = "0" + str;
            return str;
        }

        public Vertex(int index)
        {
            Index = index;
        }
    }
}

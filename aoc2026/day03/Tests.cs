namespace aoc2026.day03;

public class Tests
{
    [Test]
    public async Task ReadDaysFile()
    {
        var list = await Utilities.ReadInputByDay("day03");
        list.ShouldNotBeEmpty();
    }
    
    private static List<Point> ConvertToPoints(List<string> input)
    {
        var points = new List<Point>();
        for (var y = 0; y < input.Count; y++)
        {
            for (var x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                {
                    points.Add(new Point(x, y));
                }
            }
        }

        return points;
    }
    
    private static int FindSquares(List<Point> points)
    {
        var count = 0;
        foreach (var p1 in points)
        {
            var pointsInXOfP1 = points.Where(p => p.X == p1.X && p.Y > p1.Y).ToList();
            
            foreach (var p2 in pointsInXOfP1)
            {
                var sideLength = p2.Y - p1.Y;
                var p3 = new Point(p1.X + sideLength, p1.Y);
                var p4 = new Point(p2.X + sideLength, p2.Y);
                
                if (points.Contains(p3) && points.Contains(p4))
                {
                    count++;
                }
            }
        }

        return count;
    }
    
    [Test]
    [TestCase(new []{"#...#",".....",".....",".....","#...#"}, 1)]
    [TestCase(new []{".#..#",".....",".....",".#..#","....."}, 1)]
    [TestCase(new []{".....",".....",".##..",".##..","....."}, 1)]
    [TestCase(new []{"#.###",".##.#","##.##",".#.#.",".##.#"}, 1)]
    [TestCase(new []{"#..#",".##.",".##.","#..#"}, 2)]
    [TestCase(new []{"#...#",".....","..#.#",".....","#.#.#"}, 2)]
    [TestCase(new []{"#...#..",".......","..#...#",".......","#...#..",".......","..#...#"}, 2)]
    [TestCase(new []{".##..",".##.#",".....","#.##.","..##."}, 2)]
    [TestCase(new []{"#.#.#",".....","#.#.#",".....","#.#.#"}, 5)]
    [TestCase(new []{"#####","#####","#####","#####","#####"}, 30)]
    public void Part1Example(string[] input, int count)
    {
        var list = input.ToList();
        var points = ConvertToPoints(list);
        var output = FindSquares(points);
        
        output.ShouldBe(count);
    }

    [Test]
    public async Task Part1Actual()
    {
        var list = await Utilities.ReadInputByDay("day03");
        var points = ConvertToPoints(list);
        var output = FindSquares(points);
        
        output.ShouldBe(331);
    }
    
    private static int FindSquaresPart2(List<Point> points)
    {
        var count = 0;
        foreach (var p1 in points)
        {
            var pointsOffOfP1 = points.Where(p => p.X >= p1.X && p.Y > p1.Y).ToList();
            
            foreach (var p2 in pointsOffOfP1)
            {
                var ydiff = p2.Y - p1.Y;
                var xdiff = p2.X - p1.X;
                var p3 = new Point(p1.X + ydiff, p1.Y - xdiff);
                var p4 = new Point(p2.X + ydiff, p2.Y - xdiff);
                
                if (points.Contains(p3) && points.Contains(p4))
                {
                    count++;
                }
            }
        }

        return count;
    }
    
    [Test]
    [TestCase(new []{"#...#",".....",".....",".....","#...#"}, 1)]
    [TestCase(new []{".#...","....#",".....","#....","...#."}, 1)]
    [TestCase(new []{"..#..",".....","#...#",".....","..#.."}, 1)]
    [TestCase(new []{"....#..",".......","#......",".......","......#",".......","..#...."}, 1)]
    [TestCase(new []{"#..#..#",".......",".......","#..#..#",".......",".......","#..#..#"}, 6)]
    [TestCase(new []{"..#....","....#..",".#....#","...#...","#....#.","..#....","....#.."}, 6)]
    [TestCase(new []{"#.###",".##.#","##.##",".#.#.",".##.#"}, 5)]
    [TestCase(new []{"#######","#######","#######","#######","#######","#######","#######"}, 196)]
    public void Part2Example(string[] input, int count)
    {
        var list = input.ToList();
        var points = ConvertToPoints(list);
        var output = FindSquaresPart2(points);
        
        output.ShouldBe(count);
    }
    
    [Test]
    public async Task Part2Actual()
    {
        var list = await Utilities.ReadInputByDay("day03");
        var points = ConvertToPoints(list);
        var output = FindSquaresPart2(points);
        
        output.ShouldBe(1369);
    }
}
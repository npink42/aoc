namespace aoc2026.day02;

public class Tests
{
    [Test]
    public async Task ReadDaysFile()
    {
        var list = await Utilities.ReadInputByDay("day02");
        list.ShouldNotBeEmpty();
    }

    private static readonly string WaypointPattern = "roygbv";
    private static int Part1(string stops)
    {
        var distance = 0;
        var currentIndex = 0;
        
        foreach (var stop in stops)
        {
            var nextIndex = FindDistance(currentIndex, stop);
            distance += nextIndex;
            currentIndex = (currentIndex + nextIndex) % WaypointPattern.Length;
        }
        
        return distance;
    }

    private static int FindDistance(int start, char stop)
    {
        var workingWindow = WaypointPattern[start..] + WaypointPattern[..(start+1)];
        var distance = workingWindow.IndexOf(stop, 1);
        return distance;
    }

    [Test]
    [TestCase(0, "roygbvr")]
    [TestCase(1, "oygbvro")]
    [TestCase(2, "ygbvroy")]
    [TestCase(3, "gbvroyg")]
    [TestCase(4, "bvroygb")]
    [TestCase(5, "vroygbv")]
    public void SubstringTest(int currentIndex, string expected)
    {
        var workingWindow = WaypointPattern[currentIndex..] + WaypointPattern[..(currentIndex+1)];
        workingWindow.ShouldBe(expected);
    }
    
    [Test]
    public void Part1Example()
    {
        var list = new List<string> { "obbvb"};
        var output = Part1(list[0]);
        output.ShouldBe(16);
    }

    [Test]
    public async Task Part1Actual()
    {
        var list = await Utilities.ReadInputByDay("day02");
        var output = Part1(list[0]);
        output.ShouldBe(3546);
    }

    private static int Part2(string stops)
    {
        var distance = 0;
        var currentIndex = 0;
        
        var remainingStops = stops;
        while (remainingStops.Length > 0)
        {
            var distances = new Dictionary<char, int>();
            foreach (var stop in remainingStops.Distinct())
            {
                var stopDistance = FindDistance(currentIndex, stop);
                distances[stop] = stopDistance;
            }
            var furthestStop = distances.OrderByDescending(x => x.Value).First();
            var nextIndex = furthestStop.Value;
            distance += nextIndex;
            currentIndex = (currentIndex + nextIndex) % WaypointPattern.Length;
            remainingStops = remainingStops.Remove(remainingStops.IndexOf(furthestStop.Key), 1);
        }
        
        return distance;
    }
    
    private static int Part2Caching(string stops)
    {
        var cachedDistances = new Dictionary<(int, char), int>();
        var distance = 0;
        var currentIndex = 0;
        
        var remainingStops = stops;
        while (remainingStops.Length > 0)
        {
            var distances = new Dictionary<char, int>();
            foreach (var stop in remainingStops.Distinct())
            {
                if (cachedDistances.TryGetValue((currentIndex, stop), out var cachedDistance))
                {
                    distances[stop] = cachedDistance;
                    continue;
                }
                
                var stopDistance = FindDistance(currentIndex, stop);
                cachedDistances[(currentIndex, stop)] = stopDistance;
                
                distances[stop] = stopDistance;
            }
            var furthestStop = distances.OrderByDescending(x => x.Value).First();
            var nextIndex = furthestStop.Value;
            distance += nextIndex;
            currentIndex = (currentIndex + nextIndex) % WaypointPattern.Length;
            remainingStops = remainingStops.Remove(remainingStops.IndexOf(furthestStop.Key), 1);
        }
        
        return distance;
    }
    
    private static Dictionary<(int, char), int> precalculatedDistances = new Dictionary<(int, char), int>
    {
        {(0,'r'),6},
        {(1,'r'),5},
        {(2,'r'),4},
        {(3,'r'),3},
        {(4,'r'),2},
        {(5,'r'),1},
        {(0,'o'),1},
        {(1,'o'),6},
        {(2,'o'),5},
        {(3,'o'),4},
        {(4,'o'),3},
        {(5,'o'),2},
        {(0,'y'),2},
        {(1,'y'),1},
        {(2,'y'),6},
        {(3,'y'),5},
        {(4,'y'),4},
        {(5,'y'),3},
        {(0,'g'),3},
        {(1,'g'),2},
        {(2,'g'),1},
        {(3,'g'),6},
        {(4,'g'),5},
        {(5,'g'),4},
        {(0,'b'),4},
        {(1,'b'),3},
        {(2,'b'),2},
        {(3,'b'),1},
        {(4,'b'),6},
        {(5,'b'),5},
        {(0,'v'),5},
        {(1,'v'),4},
        {(2,'v'),3},
        {(3,'v'),2},
        {(4,'v'),1},
        {(5,'v'),6}
    };
    private static int Part2Precalculated(string stops)
    {
        var cachedDistances = new Dictionary<(int, char), int>(precalculatedDistances);
        
        var distance = 0;
        var currentIndex = 0;
        
        var remainingStops = stops;
        while (remainingStops.Length > 0)
        {
            var distances = new Dictionary<char, int>();
            foreach (var stop in remainingStops.Distinct())
            {
                var cachedDistance = cachedDistances[(currentIndex, stop)];
                distances[stop] = cachedDistance;
            }
            var furthestStop = distances.OrderByDescending(x => x.Value).First();
            var nextIndex = furthestStop.Value;
            distance += nextIndex;
            currentIndex = (currentIndex + nextIndex) % WaypointPattern.Length;
            remainingStops = remainingStops.Remove(remainingStops.IndexOf(furthestStop.Key), 1);
        }
        
        return distance;
    }
    
    [Test]
    public void Part2Example1()
    {
        var list = new List<string> { "rybryb"};
        var output = Part2(list[0]);
        output.ShouldBe(32);
    }
    
    [Test]
    public void Part2Example2()
    {
        var list = new List<string> { "vrvbvg"};
        var output = Part2(list[0]);
        output.ShouldBe(33);
    }
    
    [Test]
    public void Part2Example3()
    {
        var list = new List<string> { "groovyyoyo"};
        var output = Part2(list[0]);
        output.ShouldBe(55);
    }
    
    [Test]
    public void Part2Example4()
    {
        var list = new List<string> { "roygbvroygbvroygbv"};
        var output = Part2(list[0]);
        output.ShouldBe(103);
    }
    
    [Test]
    public async Task Part2Actual()
    {
        var list = await Utilities.ReadInputByDay("day02");
        
        var stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();
        var output = Part2(list[0]);
        stopwatch.Stop();
        Console.WriteLine($"Part2 took {stopwatch.ElapsedMilliseconds} ms");
        
        output.ShouldBe(5761);
    }
    
    [Test]
    public async Task Part2ActualCached()
    {
        var list = await Utilities.ReadInputByDay("day02");
        
        var stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();
        var output = Part2Caching(list[0]);
        stopwatch.Stop();
        Console.WriteLine($"Part2Caching took {stopwatch.ElapsedMilliseconds} ms");
        //haha... this is slower!
        
        output.ShouldBe(5761);
    }
    
    [Test]
    public async Task Part2ActualPrecalculated()
    {
        var list = await Utilities.ReadInputByDay("day02");
        
        var stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();
        var output = Part2Precalculated(list[0]);
        stopwatch.Stop();
        Console.WriteLine($"Part2Precalculated took {stopwatch.ElapsedMilliseconds} ms");
        //haha... this is slowest!
        
        output.ShouldBe(5761);
    }
    
    [Test]
    public async Task BuildPrecalculatedCache()
    {
        var stops = WaypointPattern;
        var cachedDistances = new Dictionary<(int, char), int>();
        foreach (var stop in stops)
        {
            foreach (var stop2 in stops)
            {
                var i = WaypointPattern.IndexOf(stop2);
                var stopDistance = FindDistance(i, stop);
                cachedDistances[(i, stop)] = stopDistance;
            }
        }
        
        foreach (var kvp in cachedDistances)
        {
            Console.WriteLine($"{{({kvp.Key.Item1},'{kvp.Key.Item2}'),{kvp.Value}}},");
        }
    }
}
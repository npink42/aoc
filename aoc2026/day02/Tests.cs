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
    
    private static int Part2Precalculated(string stops)
    {
        var cachedDistances = new Dictionary<(int, char), int>();
        foreach (var stop in stops.Distinct())
        {
            foreach (var stop2 in stops.Distinct())
            {
                var i = WaypointPattern.IndexOf(stop2);
                var stopDistance = FindDistance(i, stop);
                cachedDistances[(i, stop)] = stopDistance;
            }
        }
        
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
}
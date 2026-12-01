namespace aoc2026.day01;

public class Tests
{
    [Test]
    public async Task ReadDaysFile()
    {
        var list = await Utilities.ReadInputByDay("day01");
        list.ShouldNotBeEmpty();
    }
    
    [Test]
    public void Part1Example()
    {
        var list = new List<string>
        {
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76"
        };
        
        var output = Process(list);
        output.ShouldBe(186276);
    }
    
    [Test]
    public async Task Part1Actual()
    {
        var list = await Utilities.ReadInputByDay("day01");
        var output = Process(list);
        output.ShouldBe(369234600);
    }

    private static int Process(List<string> list, bool descending = true)
    {
        var output = list
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderByDirection(x => x.Value, descending)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
        return output;
    }

    [Test]
    public void Part2Example()
    {
        var list = new List<string>
        {
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76"
        };
        
        var output = Process(list, false);
        output.ShouldBe(193050);
    }
    
    [Test]
    public async Task Part2Actual()
    {
        var list = await Utilities.ReadInputByDay("day01");
        var output = Process(list, false);
        output.ShouldBe(449414595);
    }
}

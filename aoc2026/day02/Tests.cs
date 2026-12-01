namespace aoc2026.day02;

public class Tests
{
    [Test]
    public async Task ReadDaysFile()
    {
        var list = await Utilities.ReadInputByDay("day02");
        list.ShouldNotBeEmpty();
    }
    
    [Test]
    public void Part1Example()
    {
        var list = new List<string>
        {
        };
        
        var output = 0;
        output.ShouldBe(0);
    }

    [Test]
    public async Task Part1Actual()
    {
        var list = await Utilities.ReadInputByDay("day02");
        var output = 0;
        output.ShouldBe(0);
    }
    
    [Test]
    public void Part2Example()
    {
        var list = new List<string>
        {
            
        };
        
        var output = 0;
        output.ShouldBe(0);
    }
    
    [Test]
    public async Task Part2Actual()
    {
        var list = await Utilities.ReadInputByDay("day02");
        var output = 0;
        output.ShouldBe(0);
    }
}
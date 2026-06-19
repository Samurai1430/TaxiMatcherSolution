using NUnit.Framework;
using TaxiMatcher.Core;

namespace TaxiMatcher.Tests;

[TestFixture]
public class MatcherTests
{
    private List<Driver> _drivers = null!;
    private Point _orderLocation = null!;

    [SetUp]
    public void Setup()
    {
        _orderLocation = new Point(10, 10);


        _drivers = new List<Driver>
        {
            new("D1", new Point(10, 11)), 
            new("D2", new Point(12, 10)), 
            new("D3", new Point(10, 7)), 
            new("D4", new Point(14, 14)), 
            new("D5", new Point(5, 5)),   
            new("D6", new Point(20, 20)) 
        };
    }

    [Test]
    [TestCase(typeof(LinearSearchMatcher))]
    [TestCase(typeof(PriorityQueueMatcher))]
    [TestCase(typeof(GridSearchMatcher))]
    public void Matcher_ShouldReturn_FiveClosestDriversInCorrectOrder(Type matcherType)
    {
        
        var matcher = (IDriverMatcher)Activator.CreateInstance(matcherType)!;

        
        var result = matcher.FindClosestDrivers(_orderLocation, _drivers, 5).ToList();

        
        Assert.That(result, Has.Count.EqualTo(5));
        Assert.That(result[0].Id, Is.EqualTo("D1"));
        Assert.That(result[1].Id, Is.EqualTo("D2"));
        Assert.That(result[2].Id, Is.EqualTo("D3"));
        Assert.That(result[3].Id, Is.EqualTo("D4"));
        Assert.That(result[4].Id, Is.EqualTo("D5"));
    }
}

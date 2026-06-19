using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using TaxiMatcher.Core;

namespace TaxiMatcher.Benchmark;

public class Program
{
    public static void Main(string[] args)
    {

        BenchmarkRunner.Run<MatcherBenchmark>();
    }
}

[MemoryDiagnoser] 
public class MatcherBenchmark
{
    private List<Driver> _allDrivers = null!;
    private Point _orderLocation = null!;

    private readonly IDriverMatcher _linear = new LinearSearchMatcher();
    private readonly IDriverMatcher _priorityQueue = new PriorityQueueMatcher();
    private readonly IDriverMatcher _grid = new GridSearchMatcher();

    [Params(1000, 10000)] 
    public int DriverCount;

    [GlobalSetup]
    public void Setup()
    {
        _orderLocation = new Point(500, 500);
        _allDrivers = new List<Driver>();

        var random = new Random(42); 
        var usedPoints = new HashSet<Point>();

        while (_allDrivers.Count < DriverCount)
        {
       
            var p = new Point(random.Next(0, 1000), random.Next(0, 1000));
            if (usedPoints.Add(p))
            {
                _allDrivers.Add(new Driver($"D_{_allDrivers.Count}", p));
            }
        }
    }

    [Benchmark]
    public void LinearSearch()
    {
        _linear.FindClosestDrivers(_orderLocation, _allDrivers);
    }

    [Benchmark]
    public void PriorityQueueSearch()
    {
        _priorityQueue.FindClosestDrivers(_orderLocation, _allDrivers);
    }

    [Benchmark]
    public void GridSearch()
    {
        _grid.FindClosestDrivers(_orderLocation, _allDrivers);
    }
}

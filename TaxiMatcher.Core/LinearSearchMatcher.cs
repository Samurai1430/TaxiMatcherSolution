namespace TaxiMatcher.Core;

public class LinearSearchMatcher : IDriverMatcher
{
    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> allDrivers, int count = 5)
    {
        return allDrivers
            .Select(driver => new { Driver = driver, Distance = DistanceCalculator.GetDistanceSquared(orderLocation, driver.Location) })
            .OrderBy(x => x.Distance)
            .Take(count)
            .Select(x => x.Driver);
    }
}

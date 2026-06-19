namespace TaxiMatcher.Core;

public interface IDriverMatcher
{
    IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> allDrivers, int count = 5);
}

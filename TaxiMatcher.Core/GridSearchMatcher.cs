namespace TaxiMatcher.Core;

public class GridSearchMatcher : IDriverMatcher
{

    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> allDrivers, int count = 5)
    {

        var grid = allDrivers.ToDictionary(d => d.Location);
        var result = new List<(Driver Driver, double Distance)>();

        int maxRadius = 1000;

        for (int radius = 0; radius <= maxRadius; radius++)
        {

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {

                    if (Math.Abs(dx) == radius || Math.Abs(dy) == radius)
                    {
                        var checkPoint = new Point(orderLocation.X + dx, orderLocation.Y + dy);
                        if (grid.TryGetValue(checkPoint, out var driver))
                        {
                            double dist = DistanceCalculator.GetDistanceSquared(orderLocation, checkPoint);
                            result.Add((driver, dist));
                        }
                    }
                }
            }


            if (result.Count >= count)
            {
                break;
            }
        }

        return result
            .OrderBy(x => x.Distance)
            .Take(count)
            .Select(x => x.Driver);
    }
}

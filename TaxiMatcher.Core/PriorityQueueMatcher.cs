namespace TaxiMatcher.Core;

public class PriorityQueueMatcher : IDriverMatcher
{
    public IEnumerable<Driver> FindClosestDrivers(Point orderLocation, IEnumerable<Driver> allDrivers, int count = 5)
    {
        
        var pq = new PriorityQueue<Driver, double>();

        foreach (var driver in allDrivers)
        {
            double dist = DistanceCalculator.GetDistanceSquared(orderLocation, driver.Location);

            if (pq.Count < count)
            {
                pq.Enqueue(driver, -dist);
            }
            else
            {
 
                if (dist < -pq.PeekPriority())
                {
                    pq.Dequeue();
                    pq.Enqueue(driver, -dist);
                }
            }
        }

        var result = new List<Driver>();
        while (pq.Count > 0)
        {
            result.Add(pq.Dequeue());
        }


        result.Reverse();
        return result;
    }
}


public static class PriorityQueueExtensions
{
    public static TPriority PeekPriority<TElement, TPriority>(this PriorityQueue<TElement, TPriority> queue)
    {
        queue.TryPeek(out _, out TPriority priority);
        return priority;
    }
}

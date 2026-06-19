namespace TaxiMatcher.Core;

public static class DistanceCalculator
{
    // Используем Евклидово расстояние (квадрат расстояния, чтобы избежать тяжелой операции Math.Sqrt)
    public static double GetDistanceSquared(Point p1, Point p2)
    {
        double dx = p1.X - p2.X;
        double dy = p1.Y - p2.Y;
        return dx * dx + dy * dy;
    }
}

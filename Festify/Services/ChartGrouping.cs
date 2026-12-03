using Festify.Models;

namespace Festify.Services;

public static class ChartGrouping
{
    //break ties by label so refreshing
    //the chart preserves its order
    public static IReadOnlyList<ChartPoint> TopNWithOther(IEnumerable<ChartPoint> points, int maxItems)
    {
        ArgumentNullException.ThrowIfNull(points);
        //a chart needs at least one slot,
        //which can hold the entire total when the limit is one
        ArgumentOutOfRangeException.ThrowIfLessThan(maxItems, 1); //a visible series needs at least one slot
        var sorted = points.OrderByDescending(point => point.Value)
            .ThenBy(point => point.Label, StringComparer.Ordinal).ToArray();
        //reserve the last slice for the combined
        //value of the remaining categories
        //with five available slots and six categories the top four
        //keep their labels and the last two share the fifth slice
        if (sorted.Length <= maxItems) return sorted;
        //sum the hidden values so the grouped chart
        //represents the same total as the full series
        //when the limit is one, the visible prefix is empty and a
        //single combined slice accounts for every input point
        return sorted.Take(maxItems - 1)
            .Append(new ChartPoint("Other", sorted.Skip(maxItems - 1).Sum(point => point.Value)))
            .ToArray();
    }
}

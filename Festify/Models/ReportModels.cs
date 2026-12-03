namespace Festify.Models;

//the selector passes a report kind to the service
//so user-facing labels can change independently
public enum ReportKind
{
    BudgetOverview, PayVsHours
}

//a chart point pairs a display label with
//a numeric value used for sorting and grouping
public sealed record ChartPoint(string Label, decimal Value);

//the dashboard reads totals and chart series from the same snapshot
public sealed record DashboardSnapshot(int Performers, int Crew, int Vendors)
{
    public int TotalPeople { get; init; }
    //performer fees and weekly crew costs cover different periods
    public decimal TotalPerformerFees { get; init; }
    public decimal WeeklyCrewCost { get; init; }
    public int DistinctCategoryCount { get; init; }
    //the displayed genres are capped while the overflow
    //count records how many names did not fit
    public IReadOnlyList<ChartPoint> DisplayGenres { get; init; } = Array.Empty<ChartPoint>();
    public int AdditionalGenreCount { get; init; } //counts omitted genre names, regardless of their popularity
    //values are vendor links per slice
    public IReadOnlyList<ChartPoint> VendorCategories { get; init; } = Array.Empty<ChartPoint>();
    //each category linked to a vendor contributes one to this total
    public decimal VendorCategoryLinks { get; init; }
    //this series keeps the department
    //order supplied by the repository
    //each point is a weekly payroll subtotal
    public IReadOnlyList<ChartPoint> CrewCostByDepartment { get; init; } = Array.Empty<ChartPoint>();
}

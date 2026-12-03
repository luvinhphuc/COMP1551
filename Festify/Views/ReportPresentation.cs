using System.Globalization;
using Festify.Models;
using Festify.Services;

namespace Festify.Views;

//turn calculated report data into one set of metrics, chart series
//and rows that the view can display together
internal static class ReportPresentation
{
    public static ReportSnapshot Build(ReportData report) => report switch
    {
        BudgetData budget => Budget(budget),
        PayData pay => Pay(pay),
        _ => throw new ArgumentOutOfRangeException(nameof(report))
    };

    private static string Number(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    //include the id so people with
    //the same name have distinct labels
    private static string Identity(string name, int id) => $"{name} (#{id})";
    private static CategorySeries Series(string name, ChartColorKey color, IEnumerable<ChartPoint> points) =>
        new(name, color, points.ToArray());
    //when leaders tie, show one name and the number of others
    //while retaining their full rows in the table
    //the short takeaway gives the first ranked name and a tie count
    //so the full list of people can remain in the table
    private static string TiedNames(IReadOnlyList<string> names) => names.Count == 0 ? "None"
        : names[0] + (names.Count > 1 ? $" (+{names.Count - 1} tied)" : "");

    private static ReportSnapshot Budget(BudgetData data)
    {
        var ranked = data.Performers; //already ordered by booking fee in the service
        var departments = data.Departments;
        //keep each performer's identity on their fee bar
        //so people with the same name remain distinguishable
        var feePoints = ranked.Select(r => new ChartPoint(Identity(r.FullName, r.PersonID), r.Fee)).ToArray();

        //carry the payment period into each table row
        //so the difference between a fee
        //and a weekly cost survives csv export
        var rows = ranked.Select(r => (IReadOnlyList<object>)new object[] { "Performer", Identity(r.FullName, r.PersonID), r.Fee, "One-off" })
            .Concat(departments.Select(r => (IReadOnlyList<object>)new object[] { "Crew department", r.Label, r.Value, "Per week" })).ToArray();
        var leaders = data.Leaders;

        //an empty budget and a budget with performers but
        //no weekly crew cost need different explanations
        string takeaway = !data.HasPeople ? "No data yet"
            : data.WeeklyCost > 0 ? $"{TiedNames(leaders)} has the largest weekly crew cost ({Number(data.HighestDepartmentCost)}/week). Performer fees are a separate one-off expense."
            : "No weekly crew cost recorded. Performer fees are a separate one-off expense.";

        return new(ReportKind.BudgetOverview, new[] { "Type", "Item", "Amount", "Period" }, rows,
            "One-off performer fees and recurring weekly crew costs have different periods; no combined total.")
        {
            Question = "Where does the money go?", Takeaway = takeaway,
            Metrics = new[] {
                new ReportMetric("Performer fees (one-off)", data.FeeTotal, "Saved booking fees"),
                new ReportMetric("Crew cost per week", data.WeeklyCost, "Hourly rate × weekly hours") },
            //the department chart compares weekly costs while
            //the performer chart compares individual booking fees
            Charts = new[] {
                new ChartSpec(ChartKind.Doughnut, "Crew cost / week by department", new[] { Series("Weekly crew cost", ChartColorKey.Crew, departments) }),
                new ChartSpec(ChartKind.HorizontalBar, "Fee per performer", new[] { Series("One-off fee", ChartColorKey.Performer, feePoints) }, "One-off fee", "Performer") }
        };
    }

    //the plotted coordinates describe time worked
    //and unit pay, while the table ranks
    //people by the product of those two values
    private static ReportSnapshot Pay(PayData data)
    {
        var ranked = data.Crew; //already ordered by weekly cost in the service
        //include the saved id in the takeaway so a tie between
        //two crew members with the same name stays meaningful
        var leaders = data.Leaders.Select(r => Identity(r.FullName, r.PersonID)).ToArray();
        return new(ReportKind.PayVsHours, new[] { "ID", "Crew member", "Department", "Employment type", "Weekly hours", "Hourly rate", "Weekly cost" },
            ranked.Select(r => (IReadOnlyList<object>)new object[] { r.PersonID, r.FullName, r.Department, r.EmploymentType, r.WeeklyHours, r.HourlyRate, r.WeeklyCost }).ToArray(),
            "Each point is one crew member; overlapping points are retained. Weekly cost = hourly rate × weekly hours.")
        {
            Question = "Does pay match hours?",
            Takeaway = ranked.Count == 0 ? "No data yet" : $"{TiedNames(leaders)} has the highest weekly cost: {Number(data.Highest)} per week.",
            Metrics = new[] {
                new ReportMetric("Average hourly rate", data.AverageRate, "Unweighted mean per crew member"),
                new ReportMetric("Highest weekly cost", data.Highest, "One crew member · per week") },
            //separate full-time and part-time series
            //while keeping one point per crew member
            //people with the same hours and rate still
            //have separate entries in the detail table
            Charts = new[] { new ChartSpec(ChartKind.Scatter, "Hourly rate against weekly hours", Crew.EmploymentTypes.Select(t =>
                new ScatterSeries(t, t == "FullTime" ? ChartColorKey.Crew : ChartColorKey.PartTime,
                    ranked.Where(r => r.EmploymentType == t).Select(r => new ScatterValue(Identity(r.FullName, r.PersonID), r.WeeklyHours, r.HourlyRate)).ToArray())).ToArray(), "Weekly hours", "Hourly rate") }
        };
    }

}

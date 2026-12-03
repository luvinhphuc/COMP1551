using Festify.Models;
using Festify.Repositories;

namespace Festify.Services;

//each report returns the figures it
//needs in their original numeric types
//formatting the amounts and building
//chart labels are presentation decisions
public abstract record ReportData;
public sealed record BudgetData(IReadOnlyList<Performer> Performers, IReadOnlyList<ChartPoint> Departments,
    decimal FeeTotal, decimal WeeklyCost, decimal HighestDepartmentCost, string[] Leaders, bool HasPeople) : ReportData;
//retain the complete list of leaders so equal weekly costs
//can be reported even when the rates and hours differ
public sealed record PayData(IReadOnlyList<Crew> Crew, decimal AverageRate, decimal Highest,
    IReadOnlyList<Crew> Leaders) : ReportData;

public sealed class ReportService(IPersonRepository repository)
{
    public ReportData Get(ReportKind kind)
    {
        switch (kind)
        {
            //the budget report needs every configured department,
            //including departments with no paid hours yet
            //a vendor-only festival can have people on its
            //dashboard and no performer fees or crew wages to
            //report in its budget
            case ReportKind.BudgetOverview:
                var (people, departments) = repository.GetAllWithDepartments();
                var crew = people.OfType<Crew>().ToArray();
                //rank individual bookings by fee and use name
                //then id to give tied fees a consistent order
                var performers = people.OfType<Performer>().OrderByDescending(p => p.Fee)
                    .ThenBy(p => p.FullName, StringComparer.Ordinal).ThenBy(p => p.PersonID).ToArray();
                var costs = DepartmentCosts(crew, departments);
                //the leader here is a department
                decimal highest = costs.Count == 0 ? 0 : costs.Max(c => c.Value);
                //retain separate totals because a booking fee
                //is charged once and crew wages recur each week
                return new BudgetData(performers, costs, performers.Sum(p => p.Fee), costs.Sum(c => c.Value),
                    highest, costs.Where(c => c.Value == highest).Select(c => c.Label).ToArray(),
                    performers.Length > 0 || crew.Length > 0);
            //for example, 20 hours at 30
            //and 30 hours at 20 produce the same weekly
            //cost but different points on the scatter plot
            case ReportKind.PayVsHours:
                //rank crew by weekly cost so hours
                //and hourly rate both affect the result
                var ranked = repository.GetAll().OfType<Crew>().OrderByDescending(c => c.WeeklyCost)
                    .ThenBy(c => c.FullName, StringComparer.Ordinal).ThenBy(c => c.PersonID).ToArray();
                //with no crew, the report can still show zero for
                //its numeric metrics and an empty list of leaders
                //the leader here is an individual crew member
                decimal max = ranked.FirstOrDefault()?.WeeklyCost ?? 0;
                //each crew member counts once in the average
                //hourly rate regardless of their weekly hours
                //the leading run contains every crew
                //member tied for the highest weekly cost
                return new PayData(ranked, ranked.Length == 0 ? 0 : ranked.Average(c => c.HourlyRate), max,
                    ranked.TakeWhile(c => c.WeeklyCost == max).ToArray());
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    //start from the department list so departments
    //without crew still appear with zero cost
    internal static IReadOnlyList<ChartPoint> DepartmentCosts(IEnumerable<Crew> crew, IReadOnlyList<string> departments)
    {
        //group the crew once so each department
        //total can be looked up in display order
        //the department list sets the output order
        //independently of which crew member was returned first
        var groups = crew.ToLookup(c => c.Department);
        return departments.Select(d => new ChartPoint(d, groups[d].Sum(c => c.WeeklyCost))).ToArray();
    }
}

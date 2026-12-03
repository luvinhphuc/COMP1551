using Festify.Models;
using Festify.Services;
using Festify.Views;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Festify.Tests;

[TestClass]
public sealed class ReportTests
{
    private static ReportSnapshot Get(FixtureRepository repo, ReportKind kind) =>
        ReportPresentation.Build(new ReportService(repo).Get(kind));

    [TestMethod]
    [DataRow(ReportKind.BudgetOverview)]
    [DataRow(ReportKind.PayVsHours)]
    public void Normal(ReportKind kind)
    {
        var snapshot = Get(new FixtureRepository(), kind);
        Assert.IsTrue(snapshot.Kind == kind && snapshot.Question.EndsWith('?'), "Missing report identity.");
        Assert.IsTrue(snapshot.Metrics.Count is >= 2 and <= 3 && snapshot.Charts.Count is >= 1 and <= 2, "Unexpected card counts.");
        Assert.IsTrue(snapshot.Rows.All(r => r.Count == snapshot.Columns.Count), "Table columns differ from rows.");
        Assert.IsTrue(snapshot.Takeaway != "No data yet" && snapshot.Summary.Length > 0, "Normal data lost its analysis.");
        switch (kind)
        {
            case ReportKind.BudgetOverview:
                //check that one-time fees and weekly costs stay distinct in the charts and exported rows
                Assert.IsTrue(snapshot.Metrics.Select(m => m.Value).SequenceEqual(new[] { 1000m, 1600m }), "Budget periods were combined or costs changed.");
                Assert.IsTrue(snapshot.Charts.Select(c => c.Kind).SequenceEqual(new[] { ChartKind.Doughnut, ChartKind.HorizontalBar }), "Wrong budget charts.");
                Assert.IsTrue(snapshot.Rows.Count == 11 && snapshot.Rows.Count(r => (string)r[3] == "Per week") == 6, "Missing period-qualified details.");
                Assert.IsTrue(((CategorySeries)snapshot.Charts[0].Series[0]).Points.Single(p => p.Label == "Stage").Value == 1000m, "Department weekly cost mismatch.");
                break;
            case ReportKind.PayVsHours:
                //overlapping points still represent two crew members
                var scatter = snapshot.Charts.Single();
                Assert.IsTrue(scatter.Kind == ChartKind.Scatter && scatter.Series.Count == 2, "Pay requires two scatter series.");
                Assert.IsTrue(scatter.Series.Cast<ScatterSeries>().Sum(s => s.Points.Count) == 4, "Duplicate coordinates removed a crew member.");
                Assert.IsTrue(((ScatterSeries)scatter.Series[0]).Points.Count(p => p.X == 35 && p.Y == 10) == 2, "Weekly hours/rate coordinates changed.");
                Assert.IsTrue(snapshot.Rows[0][6] is decimal cost && cost == 600 && snapshot.Takeaway.Contains("Dan (#14)"), "Highest weekly cost identity or value missing.");
                break;
        }
    }

    [TestMethod]
    [DataRow(ReportKind.BudgetOverview)]
    [DataRow(ReportKind.PayVsHours)]
    public void Empty(ReportKind kind)
    {
        var snapshot = Get(new FixtureRepository { People = [] }, kind);
        Assert.IsTrue(snapshot.Takeaway == "No data yet", "Empty reports need a friendly takeaway.");
        Assert.IsTrue(snapshot.Metrics.All(m => m.Value == 0), "Empty KPIs must be zero.");
        Assert.IsTrue(snapshot.Charts.SelectMany(c => c.Series).All(s => s is ScatterSeries scatter ? scatter.Points.Count == 0 : ((CategorySeries)s).Points.All(p => p.Value == 0)), "Empty series must be empty or zero-filled.");
        Assert.IsTrue(snapshot.Rows.All(r => r.Count == snapshot.Columns.Count), "Empty table schema is inconsistent.");
    }

    [TestMethod]
    [DataRow(ReportKind.BudgetOverview)]
    [DataRow(ReportKind.PayVsHours)]
    public void Ties(ReportKind kind)
    {
        var repo = new FixtureRepository
        {
            People = [new Performer("Beta", "0", "b@example.com", 100, 2),
                new Performer("Alpha", "0", "a@example.com", 100, 3), new Performer("Alpha", "0", "c@example.com", 100, 1),
                new Crew("Same", "0", "d@example.com", "Sound", 10, "FullTime", 40, 5),
                new Crew("Same", "0", "e@example.com", "Stage", 20, "PartTime", 20, 4)]
        };
        var snapshot = Get(repo, kind);
        switch (kind)
        {
            case ReportKind.BudgetOverview:
                //tied leaders exercise the ordering of departments and performers
                Assert.IsTrue(snapshot.Takeaway.StartsWith("Stage (+1 tied)"), "Budget ties should follow department order.");
                Assert.IsTrue(((CategorySeries)snapshot.Charts[1].Series[0]).Points[0].Label == "Alpha (#1)", "Fee tie order is unstable.");
                break;
            case ReportKind.PayVsHours:
                //use ids to tell apart crew members with the same name and weekly cost
                Assert.IsTrue(snapshot.Takeaway.StartsWith("Same (#4) (+1 tied)") && (int)snapshot.Rows[0][0] == 4, "Crew identity ties are unstable.");
                break;
        }
    }

    [TestMethod]
    public void ZeroHourlyRate()
    {
        var repo = new FixtureRepository { People = [new Crew("Volunteer", "0", "v@example.com", "Volunteer", 0, "PartTime", 10, 1)] };
        Assert.IsTrue(Get(repo, ReportKind.PayVsHours).Rows[0][6] is decimal cost && cost == 0, "Zero-rate crew must retain their point and table row.");
    }

    [TestMethod]
    public void CsvTables()
    {
        var repo = new FixtureRepository();
        var service = new ReportService(repo);
        string path = Path.Combine(Path.GetTempPath(), "festify-reports-" + Guid.NewGuid() + ".csv");
        try
        {
            //include the rows shown when the database is empty
            foreach (bool empty in new[] { false, true })
            {
                if (empty) repo.People = [];
                foreach (ReportKind kind in Enum.GetValues<ReportKind>())
                {
                    //compare the export with the displayed snapshot and check for extra reads
                    var snapshot = ReportPresentation.Build(service.Get(kind));
                    int calls = repo.Reads;
                    snapshot.ExportCsv(path);
                    Assert.IsTrue(repo.Reads == calls, "Export queried a different dataset.");
                    var expected = new[] { string.Join(",", snapshot.Columns) }
                        .Concat(snapshot.Rows.Select(r => string.Join(",", r.Select(ReportSnapshot.CellText))));
                    Assert.IsTrue(File.ReadAllLines(path).SequenceEqual(expected), $"{kind} CSV does not match its table.");
                }
            }
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void Failures()
    {
        var repo = new FixtureRepository { FailOnRead = true };
        foreach (var kind in Enum.GetValues<ReportKind>())
            Assert.ThrowsException<IOException>(() => Get(repo, kind));
        repo.FailOnRead = false;
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Get(repo, (ReportKind)999));
    }
}

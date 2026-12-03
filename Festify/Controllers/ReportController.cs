using System.Diagnostics;
using Festify.Models;
using Festify.Services;
using Festify.Views;

namespace Festify.Controllers;

//connect report selection and csv export
//to the report currently visible in the window
public sealed class ReportController : IDisposable
{
    private readonly ReportView view;
    private readonly ReportService service;
    private readonly MainController owner;
    //keep the displayed snapshot so export uses the same rows
    private ReportSnapshot? current;
    private bool disposed;

    public ReportController(ReportView view, ReportService service, MainController owner)
    {
        this.view = view;
        this.service = service;
        this.owner = owner;
        view.ReportSelected += OnReportSelected; //run a new query when the report choice changes
        view.ExportRequested += OnExportRequested; //use the last completed snapshot
    }

    public void Load()
    {
        if (disposed)
            return;
        //discard the previous snapshot before loading
        //so a failed switch cannot export the previous report
        current = null;
        view.DisableExport();
        ReportData data;
        //the service calculates the figures while
        //the presentation layer builds the table and chart series
        try { data = service.Get(view.SelectedKind); }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            //clear the old figures when a database read fails
            //so they cannot be mistaken for current data
            view.ClearReport();
            view.ShowStatus("Unable to load the report. Check the database and try again.", true);
            return;
        }
        try
        {
            var snapshot = ReportPresentation.Build(data);
            view.ShowReport(snapshot);
            //publish the export snapshot only
            //after the view has rendered it successfully
            current = snapshot;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            //a rendering failure can happen after a successful read
            //and needs its own status message
            view.ClearReport();
            view.ShowStatus("Unable to display the report. Refresh and try again.", true);
        }
    }

    //changing the selector goes through the owner's
    //action handler so the chosen report follows
    //the same error handling as other navigation
    private void OnReportSelected(object? sender, EventArgs e) =>
        owner.Run(Load); //navigation errors are reported by the main window

    private void OnExportRequested(object? sender, EventArgs e)
    {
        //a report can be selected before its first load succeeds,
        //leaving a title in the selector but no snapshot to export
        if (current == null)
            return;
        //cancelling the save dialog leaves the current
        //report available for another attempt
        string? path = view.ChooseCsvPath();
        if (path == null)
            return;
        try
        {
            //export from the displayed rows so a later database
            //edit cannot change the contents of this file
            //if a later database refresh would yield different
            //totals, the exported file still reflects the figures
            //the user saw when they chose export
            current.ExportCsv(path);
            view.ShowStatus("CSV exported.", false);
            owner.ShowToast("Report exported to CSV.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            view.ShowStatus("Unable to export CSV. Choose a writable location and try again.", true);
        }
    }

    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        view.ReportSelected -= OnReportSelected;
        view.ExportRequested -= OnExportRequested;
    }
}

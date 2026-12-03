using System.Diagnostics;
using Festify.Data;
using Festify.Models;
using Festify.Repositories;
using Festify.Services;
using Festify.Views;

namespace Festify.Controllers
{
    //the main controller owns navigation
    //and connects the three views to their services
    //each view raises events for user actions
    //and receives the data it needs to render
    public sealed class MainController : IDisposable
    {
        private readonly MainForm mainForm;
        private readonly DashboardView dashboardView;
        private readonly PeopleView peopleView;
        private readonly ReportView reportView;
        private readonly PersonService service;
        private readonly ReportController reportController;
        private readonly PersonController personController;
        private bool isDisposed;
        //keep the last loaded people list so switching filters
        //and typing in search can reuse it
        private IReadOnlyList<Person> people = [];
        private UserControl visibleView;
        private bool peopleAvailable; //a successful empty result still allows new entries
        private int dashboardLoadVersion; //identifies the newest dashboard request

        internal MainController(MainForm mainForm, IPersonRepository? repository = null)
        {
            this.mainForm = mainForm;
            //keep one instance of each page
            //so switching pages can reuse its controls
            dashboardView = new DashboardView();
            peopleView = new PeopleView();
            reportView = new ReportView();
            //a normal run uses the mysql repository while tests
            //can supply the same interface with fixture data
            repository ??= new PersonRepository(new DatabaseConnection());
            service = new PersonService(repository);
            //delegate editing and reporting to their controllers
            //and keep page selection and refresh here
            personController = new PersonController(this, mainForm, peopleView, service);
            reportController = new ReportController(reportView,
                new ReportService(repository), this);
            visibleView = dashboardView;
            mainForm.ShowView(dashboardView, "Dashboard"); //this selects the page before its first load

            //connect sidebar navigation and dashboard
            //shortcuts to the same page instances
            mainForm.DashboardRequested += OnDashboardRequested;
            mainForm.PeopleRequested += OnPeopleRequested;
            mainForm.ReportsRequested += OnReportsRequested;
            mainForm.Shown += OnShown;
            mainForm.FormClosed += OnFormClosed;
            dashboardView.RefreshRequested += OnRefreshRequested;
            dashboardView.ViewRoleRequested += OnViewRoleRequested;
            dashboardView.AddRoleRequested += OnAddRoleRequested;
            peopleView.ExportRequested += OnPeopleExportRequested;
            peopleView.FilterRequested += OnPeopleFilterRequested;
        }

        public void ShowDashboard() => ShowView(dashboardView, "Dashboard");

        private void ShowView(UserControl view, string title)
        {
            //leaving the dashboard invalidates any read in progress
            //so returning later cannot show old figures
            if (view != dashboardView) dashboardLoadVersion++;
            if (view != peopleView) people = [];
            visibleView = view;
            mainForm.ShowView(view, title);
            Refresh();
        }

        private void OnShown(object? sender, EventArgs e)
        {
            mainForm.Shown -= OnShown; //only queue the initial refresh once
            //let the window paint
            //before starting the first database read
            mainForm.BeginInvoke(new Action(() =>
            {
                if (!isDisposed) Refresh();
            }));
        }

        private void OnRefreshRequested(object? sender, EventArgs e) => Refresh();

        //only refresh the visible page because its data
        //needs differ from those of the other two pages
        internal void Refresh(string? completedAction = null)
        {
            if (isDisposed || mainForm.IsDisposed) return;
            if (completedAction != null) mainForm.ShowToast(completedAction);
            if (visibleView == reportView)
            {
                reportController.Load();
                return;
            }
            if (visibleView == dashboardView)
            {
                _ = LoadDashboardAsync(completedAction);
                return;
            }
            try
            {
                //load the full list once, then reapply
                //the active role and search to the new records
                people = service.GetAll();
                peopleAvailable = true;
                OnPeopleFilterRequested(peopleView.Role, peopleView.Query);
                peopleView.SetState(true, completedAction ?? "Records loaded. Select a row to edit or delete.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                //discard failed results and disable record actions
                //until the next successful load
                people = [];
                peopleAvailable = false; //the empty list now represents a failed read
                peopleView.ShowPeople([], []);
                //a completed save and a failed reload are separate
                //outcomes that can both appear in this message
                ShowInlineMessage((completedAction == null ? "" : completedAction + " ") +
                    "Unable to load records. Check the database and try again.");
            }
        }

        private async Task LoadDashboardAsync(string? completedAction)
        {
            //each refresh receives a new version
            //so the most recent request owns the dashboard
            int version = ++dashboardLoadVersion;
            dashboardView.SetLoading(true);
            dashboardView.ShowStatus("Loading records...");
            try
            {
                //run the synchronous database work off the ui
                //thread so the loading state can still paint
                DashboardSnapshot snapshot = await Task.Run(service.GetDashboard);
                //a slow response may arrive after a newer
                //refresh, a page change or a window close
                if (isDisposed || mainForm.IsDisposed || visibleView != dashboardView ||
                    version != dashboardLoadVersion) return;
                dashboardView.ShowDashboard(snapshot);
                dashboardView.SetLoading(false);
                dashboardView.ShowStatus(completedAction ?? "Records loaded.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                //ignore errors from outdated requests
                //for the same reason as outdated results
                if (isDisposed || mainForm.IsDisposed || visibleView != dashboardView ||
                    version != dashboardLoadVersion) return;
                dashboardView.ShowLoadFailure();
                dashboardView.SetLoading(false);
                dashboardView.ShowStatus("Unable to load records. Check the database and try again.", true);
            }
        }

        //route unexpected action failures to the visible page
        //so the user has a place to retry
        internal void Run(Action action)
        {
            if (isDisposed || mainForm.IsDisposed) return;
            try { action(); }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowInlineMessage("Unable to complete the operation. Check the database and try again.");
            }
        }

        internal void ShowInlineMessage(string message)
        {
            if (visibleView == peopleView) peopleView.SetState(peopleAvailable, message);
            else if (visibleView == reportView) reportView.ShowStatus(message, true);
            else dashboardView.ShowStatus(message, true);
        }

        internal void ShowToast(string message) => mainForm.ShowToast(message);

        //form closure can occur while a dashboard read is running,
        //so cleanup also invalidates that outstanding result
        private void OnFormClosed(object? sender, FormClosedEventArgs e)
        {
            Dispose();
        }

        private void OnDashboardRequested(object? sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void OnPeopleRequested(object? sender, EventArgs e) => ShowView(peopleView, "People");

        private void OnViewRoleRequested(string role) => ShowPeople(role, "");

        private void OnAddRoleRequested(string role)
        {
            //open the chosen role first so the list shows
            //the relevant records when the add dialog closes
            ShowPeople(role, "");
            personController.Add(role);
        }

        private void ShowPeople(string role, string query)
        {
            peopleView.SetFilter(role, query);
            ShowView(peopleView, "People");
        }

        private void OnPeopleFilterRequested(string role, string query)
        {
            //the grid needs filtered rows for display and the full
            //list for role totals and empty-state messages
            if (visibleView == peopleView)
                peopleView.ShowPeople(PersonService.Filter(people, role, query), people);
        }

        private void OnPeopleExportRequested(object? sender, EventArgs e)
        {
            if (!peopleAvailable) return;
            string role = peopleView.Role;
            //apply the current search text immediately
            //in case the search timer has not fired yet
            //render and export the same
            //filtered result so the rows match
            var filtered = PersonService.Filter(people, role, peopleView.Query);
            peopleView.ShowPeople(filtered, people);
            string? path = peopleView.ChooseCsvPath();
            if (path == null) return;
            try
            {
                PeopleTable.ExportCsv(path, role, filtered);
                string message = $"Exported {filtered.Count:N0} people to CSV.";
                peopleView.SetState(true, message);
                ShowToast(message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowInlineMessage("Unable to export people. Choose a writable location and try again.");
            }
        }

        private void OnReportsRequested(object? sender, EventArgs e) => ShowView(reportView, "Reports");

        public void Dispose()
        {
            if (isDisposed)
                return;
            //mark the controller closed before releasing views
            //so pending dashboard reads cannot update them
            isDisposed = true;
            dashboardLoadVersion++;
            personController.Dispose(); //release subscriptions owned by the person editor controller
            reportController.Dispose();
            mainForm.Shown -= OnShown;
            mainForm.FormClosed -= OnFormClosed;
            mainForm.DashboardRequested -= OnDashboardRequested;
            mainForm.PeopleRequested -= OnPeopleRequested;
            mainForm.ReportsRequested -= OnReportsRequested;
            dashboardView.RefreshRequested -= OnRefreshRequested;
            dashboardView.ViewRoleRequested -= OnViewRoleRequested;
            dashboardView.AddRoleRequested -= OnAddRoleRequested;
            peopleView.ExportRequested -= OnPeopleExportRequested;
            peopleView.FilterRequested -= OnPeopleFilterRequested;
            //the main form hosts only the visible page, but
            //this controller owns all three page instances
            dashboardView.Dispose();
            peopleView.Dispose();
            reportView.Dispose();
        }
    }
}

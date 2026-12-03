using System.Diagnostics;
using Festify.Repositories;
using Festify.Models;
using Festify.Services;
using Festify.Views;

namespace Festify.Controllers
{
    //translate requests from the people page into reads,
    //validation and writes through the person service
    public sealed class PersonController : IDisposable
    {
        private readonly MainController owner;
        private readonly MainForm mainForm; //owns modal edit and confirmation dialogs
        private readonly PeopleView view; //supplies the selected role and saved id
        private readonly PersonService service;
        private bool isDisposed;

        public PersonController(MainController owner, MainForm mainForm, PeopleView view,
            PersonService service)
        {
            this.owner = owner;
            this.mainForm = mainForm;
            this.view = view;
            this.service = service;
            view.AddRequested += OnAddRequested;
            view.EditRequested += OnEditRequested;
            view.DeleteRequested += OnDeleteRequested;
        }

        private void OnAddRequested(string role) => Add(role);

        public void Add(string role)
        {
            //a missing id opens a blank role form
            //and a saved id opens an existing person
            owner.Run(() => OpenDialog(role, null));
        }

        private void OnEditRequested(object? sender, EventArgs e)
        {
            //capture the id from the selection so an edit
            //stays attached to the same person after filtering
            if (view.SelectedPersonID is not int id || view.SelectedRole is not string role) return;
            owner.Run(() => OpenDialog(role, id));
        }

        private void OnDeleteRequested(object? sender, EventArgs e)
        {
            if (view.SelectedPersonID is not int id) return;
            owner.Run(() => Delete(id));
        }

        //adding and editing share this dialog and its save handler
        private void OpenDialog(string role, int? personID)
        {
            Person? person = null;
            if (personID.HasValue)
            {
                //reread the saved row because the list
                //may be older than the database
                person = service.GetById(personID.Value);
                if (person == null)
                {
                    owner.ShowInlineMessage("This person no longer exists. Refresh the list.");
                    return;
                }
                //if the saved role differs from the selected row,
                //the current form would edit the wrong fields
                if (person.Role != role)
                {
                    owner.ShowInlineMessage("The person's role has changed. Refresh the list.");
                    return;
                }
            }

            //both new and existing records use current
            //departments, genres and categories from the repository
            var lookups = service.GetLookups();
            DialogResult dialogResult;
            using (PersonDialog dialog = new PersonDialog())
            {
                dialog.Configure(role, person, lookups);

                //the dialog raises a save request and stays open
                //until the controller confirms success
                dialog.SaveRequested += (_, _) => SavePerson(dialog, personID);
                dialogResult = dialog.ShowDialog(mainForm); //resume after save or cancellation
            }
            //a cancelled dialog leaves the list alone
            //and a successful write reloads it from storage
            if (dialogResult == DialogResult.OK)
                owner.Refresh("The record was saved successfully.");
        }

        //adding uses zero as the new id while editing carries
        //the existing id from the selected row through to the write
        private void SavePerson(PersonDialog dialog, int? personID)
        {
            try
            {
                dialog.ShowError(string.Empty);
                //collect a typed person before asking the service
                //to validate lookup choices and persist it
                var error = service.Save(dialog.CollectPerson(personID ?? 0));
                if (error == null) dialog.Complete();
                else dialog.ShowError(error);
            }
            //input and model validation errors can be corrected
            //in the same dialog without retyping the other fields
            //decimal parsing, invalid schedules
            //and invalid lookup selections all report errors
            //without closing the modal editor
            catch (Exception ex) when (ex is ArgumentException or FormatException or InvalidOperationException)
            {
                Debug.WriteLine(ex);
                dialog.ShowError(ex.Message); //leave entered values available for correction
            }
            //another save may claim the email
            //after the service's initial check
            //the unique database constraint settles
            //that race and the dialog explains how to recover
            catch (MySqlConnector.MySqlException ex) when (ex.Number == 1062)
            {
                Debug.WriteLine(ex);
                dialog.ShowError("This email is already used by another person.");
            }
            //a selected lookup can disappear
            //between validation and insertion
            //the foreign key catches the stale
            //selection inside the write transaction
            catch (MySqlConnector.MySqlException ex) when (ex.Number == 1452)
            {
                Debug.WriteLine(ex);
                dialog.ShowError("A selected item no longer exists. Reopen the form.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                if (!dialog.IsDisposed)
                    dialog.ShowError("Unable to save. Refresh to check the current data before trying again.");
            }
        }

        private void Delete(int personID)
        {
            //look up the current contact name by id so
            //the confirmation identifies the record being removed
            var person = service.GetById(personID);
            if (person == null)
            {
                owner.ShowInlineMessage("This person no longer exists. Refresh the list.");
                return;
            }
            //show both name and id because names can repeat,
            //and default to keeping the record
            DialogResult answer = MessageBox.Show(mainForm,
                $"Delete {person.FullName} (PersonID {personID})? This will also remove their role details and links.",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
                return;

            //the row may disappear while the confirmation
            //dialog is open, so check the deletion result too
            if (!service.Delete(personID))
            {
                owner.ShowInlineMessage("This person no longer exists. Refresh the list.");
                return;
            }
            owner.Refresh("The record was deleted successfully.");
        }

        public void Dispose()
        {
            if (isDisposed)
                return;
            isDisposed = true;
            view.AddRequested -= OnAddRequested;
            view.EditRequested -= OnEditRequested;
            view.DeleteRequested -= OnDeleteRequested;
        }
    }
}

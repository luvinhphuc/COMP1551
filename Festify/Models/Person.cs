namespace Festify.Models
{
    //every festival record has contact details
    //and belongs to one of the three roles
    //the abstract base lets the people list hold
    //all three types without copying these fields
    public abstract class Person
    {
        //private fields make the validated properties the only
        //way to edit contact details after construction
        private string fullName;
        private string phoneNumber;
        private string email;

        //the same constructor builds new entries from the dialog
        //and restores saved entries from the database
        //constructing a new performer or reloading one
        //from storage calls this same base constructor
        //before its booking fee and genres are populated
        protected Person(string fullName, string phoneNumber, string email, int personID = 0)
        {
            PersonID = ModelValidation.Identity(personID, nameof(personID));
            this.fullName = ModelValidation.Text(fullName, 120, nameof(fullName));
            this.phoneNumber = ModelValidation.Text(phoneNumber, 20, nameof(phoneNumber));
            this.email = ModelValidation.Text(email, 255, nameof(email));
        }

        //pass the saved id when loading a person
        //and leave it at zero for a new record
        public int PersonID
        {
            get;
        }

        //editing a name applies the same
        //storage limit as creating the record
        public string FullName
        {
            get => fullName;
            set => fullName = ModelValidation.Text(value, 120, nameof(FullName));
        }

        //keep telephone numbers as text so a leading
        //zero or an international prefix survives a save
        public string PhoneNumber
        {
            get => phoneNumber;
            set => phoneNumber = ModelValidation.Text(value, 20, nameof(PhoneNumber));
        }

        //the model enforces storage length while the service
        //checks address format and uniqueness before saving
        public string Email
        {
            get => email;
            set => email = ModelValidation.Text(value, 255, nameof(Email));
        }

        //the concrete type determines the role
        //throughout the lifetime of a person
        //when the grid reads the role through a person
        //reference, the override for that actual performer,
        //crew member or vendor supplies the label
        public abstract string Role
        {
            get;
        }
    }
}

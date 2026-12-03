namespace Festify.Models
{
    //the business name and the contact
    //person's name are stored separately
    public sealed class Vendor : Person
    {
        public const int MinimumCategoryCount = 1;
        public const int MaximumCategoryCount = 3;

        private string vendorName;
        private readonly List<ProductCategory> categories = new List<ProductCategory>();

        //the editor supplies a complete selection
        //and reports can enumerate the saved links
        public IReadOnlyList<ProductCategory> Categories => categories.AsReadOnly();

        public void SetCategories(IEnumerable<ProductCategory> values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            //materialize the selection before changing the list
            //so a rejected edit leaves the old links intact
            var replacement = values.ToList();
            //a category needs a saved id for the link table
            //two objects with that id still represent one category
            if (replacement.Any(c => c == null || c.CategoryID <= 0) ||
                replacement.Select(c => c.CategoryID).Distinct().Count() != replacement.Count)
            {
                throw new ArgumentException("Select different saved product categories.");
            }
            //the service requires between one and three selections on save
            //while the repository can load older incomplete records
            categories.Clear();
            categories.AddRange(replacement);
        }

        public Vendor(string fullName, string phoneNumber, string email, string vendorName, int personID = 0)
            : base(fullName, phoneNumber, email, personID)
        {
            this.vendorName = ModelValidation.Text(vendorName, 150, nameof(vendorName));
        }

        public override string Role => "Vendor";

        //editing the stall name leaves the inherited
        //contact name available for the people list
        //the all-roles search uses the contact's full name while
        //the vendor table shows the business name in its own column
        public string VendorName
        {
            get => vendorName;
            set => vendorName = ModelValidation.Text(value, 150, nameof(VendorName));
        }
    }
}

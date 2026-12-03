namespace Festify.Models
{
    //vendors link to entries in a shared catalogue
    //so the dashboard can count how often each category occurs
    public sealed class ProductCategory
    {
        private string categoryName;

        public ProductCategory(string categoryName, int categoryID = 0)
        {
            CategoryID = ModelValidation.Identity(categoryID, nameof(categoryID));
            this.categoryName = ModelValidation.Text(categoryName, 100, nameof(categoryName));
        }

        //zero marks a category
        //that has yet to receive a database id
        public int CategoryID
        {
            get;
        }

        //the category label is for display
        //and its id identifies it across vendor records
        //the category chart takes its slice label from this name
        public string CategoryName
        {
            get => categoryName;
            set => categoryName = ModelValidation.Text(value, 100, nameof(CategoryName));
        }
    }
}

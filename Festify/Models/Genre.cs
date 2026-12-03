namespace Festify.Models
{
    //performers can share a genre
    //and each performer can link to several genres
    public sealed class Genre
    {
        private string genreName;

        public Genre(string genreName, int genreID = 0)
        {
            GenreID = ModelValidation.Identity(genreID, nameof(genreID));
            this.genreName = ModelValidation.Text(genreName, 100, nameof(genreName));
        }

        //zero marks a genre that has yet to receive a database id
        public int GenreID
        {
            get;
        }

        //the editor displays the name while the link
        //table keeps the id when a label changes
        //the genre chart groups performer links by this name
        public string GenreName
        {
            get => genreName;
            set => genreName = ModelValidation.Text(value, 100, nameof(GenreName));
        }
    }
}

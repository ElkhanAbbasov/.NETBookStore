using CORE.Domain;
using System.ComponentModel;


namespace APP.Models
{
    public class AuthorResponse : Record
    {
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Surname")]
        public string LastName { get; set; }

        [DisplayName("Book names")]
        public string BookNamesR { get; set; }

        [DisplayName("Book Count")]
        public int BookCountR { get; set; }

        [DisplayName("Books")]
        public List<BookResponse> BooksR { get; set; }



    }
}

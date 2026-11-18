using APP.Domain;
using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    // Response properties are created according to the data to be
    // presented in API responses or UIs (Views).
    public class BookResponse : Record
    {
        // Copy all the non navigation properties from Book entity.
        // DisplayName attribute is used to write the title
        // for the property in the view instead of the property
        // name, so "User Name" will be written in the view instead
        // of "UserName". If no DisplayName attribute is defined,
        // the property name will be written in the view.
        // Therefore, DisplayName attribute can be used to show user
        // friendly names in both validation error messages and views
        // using DisplayNameFor HTML Helper.

        [DisplayName("Book Name")]
        public string Name { get; set; }
        public short? NumberOfPages { get; set; }
        [DisplayName("Publish Date")]
        public DateTime PublishDate { get; set; }
        public decimal Price { get; set; }
        public bool IsTopSeller { get; set; }
        public int AuthorId { get; set; }



        // Add the new properties ending with R declaring Response
        // for custom properties or formatted string value properties.

        [DisplayName("Publish Date")]
        public string PublishDateR { get; set; }
        [DisplayName("Price")]
        public string PriceR { get; set; }

        [DisplayName("Top Seller?")]
        public string IsTopSellerR { get; set; }

        [DisplayName("Author")]
        public string AuthorFullNameR { get; set; }

        [DisplayName("Genres")]
        public string GenreNamesR { get; set; }


    }
}

using CORE.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class GenreRequest : Record
    {
        // Copy the editable non-navigation properties from Genre.
        // Name can't be null and can be maximum 25 characters.
        [Required, StringLength(25)]
        public string Name { get; set; }

        // Book assignments are managed through BookRequest.GenreIds.
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CORE.Domain;

namespace APP.Domain
{
    public class Genre : Record
    {
        // Reference Type: string, array, class and interface
        // are reference types (can be null).
        // Required and StringLength are called attributes
        // (or data annotations when used in an entity or a request).
        // Name can't be null and must contain maximum 25 characters.
        [Required, StringLength(25)]
        public string Name { get; set; } // = "Admin";
                                         // Initial assignments may also
                                         // be done to the properties.
                                         // No need to assign "Admin" here.

        public List<BookGenre> BookGenres { get; set; } = new();
    }
}

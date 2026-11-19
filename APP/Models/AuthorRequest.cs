using CORE.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Models
{
    public class AuthorRequest : Record
    {
        [Required, DisplayName("Author's Name"), StringLength(25, MinimumLength = 3)]
        public string FirstName { get; set; }

        [Required, DisplayName("Author's Surname"), StringLength(25, MinimumLength = 3)]
        public string LastName { get; set; }

    }
}

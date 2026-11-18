using CORE.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Models
{
    // Response properties are created according to the data to be
    // presented in API responses or UIs (Views).
    public class GenreResponse : Record
    {
        // Copy all the non navigation properties from Genre entity.
        public string Name { get; set; }
    }
}

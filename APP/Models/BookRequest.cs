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
    public class BookRequest : Record
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        public short? NumberOfPages { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [DisplayName("Publish Date")]
        public DateTime? PublishDate { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [Range(typeof(decimal), "0", "100", ErrorMessage = "{0} must be between {1} and {2}!")]
        public decimal? Price { get; set; }
        public bool IsTopSeller { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [DisplayName("Author")]
        public int? AuthorId { get; set; }

        [Required(ErrorMessage = "At least one genre is required!")]
        [MinLength(1, ErrorMessage = "At least one genre is required!")]
        [DisplayName("Genres")]
        public List<int> GenreIds { get; set; }


    }
}

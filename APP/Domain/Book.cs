
using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP.Domain
{
    public class Book : Record
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public short? NumberOfPages { get; set; }

        public DateTime PublishDate { get; set; }

        public decimal Price { get; set; }

        public bool IsTopSeller { get; set; }

        // One-to-many relationship: Author -> Books
        public int AuthorId { get; set; }

        // TODO: Implement Author : Record with FirstName, LastName, and Books.
        // This navigation property requires the Author class before the build can pass.
        public Author Author { get; set; }

        // Many-to-many relationship: Books <-> Genres
        public List<BookGenre> BookGenres { get; set; } = new();

        [NotMapped]
        public List<int> GenreIds
        {
            get => BookGenres.Select(bg => bg.GenreId).ToList();

            set => BookGenres = value.Select(genreId =>
                new BookGenre
                {
                    GenreId = genreId
                }).ToList();
        }
    }
}

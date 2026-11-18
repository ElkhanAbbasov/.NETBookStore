
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Data;
using System.Globalization;

namespace APP.Domain
{
    // Provides a factory for creating Db instances at design time.
    // This is used by Entity Framework (EF) tools such as
    // migrations to construct the database context when the
    // application is not running.
    // This class may need to be created if there are any exceptions
    // during Scaffolding.
    public class DbFactory : IDesignTimeDbContextFactory<Db>
    {
        // The connection string in the configuration file
        // (appsettings.json).
        const string CONNECTIONSTRING = "data source=DB.db";

        // Creates a new instance of the Db type using the connection
        // string. This method is called by EF tooling at design time.
        public Db CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Db>();
            optionsBuilder.UseSqlite(CONNECTIONSTRING);
            return new Db(optionsBuilder.Options);
        }

        // Seeds the database tables with initial data (Optional).
        public void SeedDb()
        {
            // Create a new instance of the Db type:
            var db = CreateDbContext(null);

            // Delete existing data:
            var bookGenres = db.BookGenres.ToList();
            db.BookGenres.RemoveRange(bookGenres);

            var authors = db.Authors.ToList();
            db.Authors.RemoveRange(authors);

            var books = db.Books.ToList();
            db.Books.RemoveRange(books);

            var genres = db.Genres.ToList();
            db.Genres.RemoveRange(genres);
            db.SaveChanges();

            // Reset identity columns (for SQLite):
            // IDs will start from 1
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='BookGenres'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Authors'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Books'");
            db.Database.ExecuteSqlRaw("UPDATE SQLITE_SEQUENCE " +
                "SET SEQ=0 WHERE NAME='Genres'");

            /////// Insert new data:///////
            // Insert Genres:
            var genre = new Genre { Name = "Fiction" };
            db.Genres.Add(genre);

            genre = new Genre { Name = "Science" };
            db.Genres.Add(genre); // commit changes to the database
            db.SaveChanges();


            db.Authors.Add(new Author
            {
                FirstName = "Elkhan",
                LastName = "Abbasov",
                Books = new List<Book>
                {
                    new Book
                    {
                        Name = "Introduction to JAVA",
                        NumberOfPages = 250,
                        PublishDate = new DateTime(2026, 11, 18),
                        Price = 20,
                        IsTopSeller = true,

                        BookGenres = new List<BookGenre>
                        {
                            new BookGenre
                            {
                                GenreId = db.Genres.Single(
                                    g => g.Name == "Fiction").Id
                            }
                        }
                    }
                }
            });
            db.SaveChanges();
        }
    }
}

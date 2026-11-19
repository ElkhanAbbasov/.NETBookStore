using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class BookService : DbService<Book>,
        IService<BookRequest, BookResponse>
    {
        // Constructor with Dependency Injection.
        public BookService(DbContext db) : base(db)
        {
        }

        // Include related Author and Genre entities.
        protected override IQueryable<Book> DbQuery()
        {
            return base.DbQuery()
                .Include(b => b.Author)
                .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
                .OrderBy(b => b.Name);
        }

        // Map Book entities to BookResponse objects.
        public IQueryable<BookResponse> Query()
        {
            return DbQuery().Select(b => new BookResponse
            {
                Id = b.Id,
                Name = b.Name,
                NumberOfPages = b.NumberOfPages,
                PublishDate = b.PublishDate,
                Price = b.Price,
                IsTopSeller = b.IsTopSeller,
                AuthorId = b.AuthorId,

                // Author information.
                AuthorFullNameR =
                    b.Author.FirstName + " " + b.Author.LastName,

                // Genre information.
                GenreNamesR = string.Join(", ",
                    b.BookGenres
                        .OrderBy(bg => bg.Genre.Name)
                        .Select(bg => bg.Genre.Name)),

                // Formatted response properties.
                PublishDateR = b.PublishDate.ToString("MM/dd/yyyy"),

                PriceR = b.Price.ToString("N2"),

                IsTopSellerR = b.IsTopSeller ? "Yes" : "No"
            });
        }

        // Get a Book by ID for editing.
        public BookRequest Edit(int id)
        {
            var bookEntity = DbSingle(id);

            if (bookEntity is null)
                return null;

            return new BookRequest
            {
                Id = bookEntity.Id,
                Name = bookEntity.Name,
                NumberOfPages = bookEntity.NumberOfPages,
                PublishDate = bookEntity.PublishDate,
                Price = bookEntity.Price,
                IsTopSeller = bookEntity.IsTopSeller,
                AuthorId = bookEntity.AuthorId,
                GenreIds = bookEntity.GenreIds
            };
        }

        // Create a new Book.
        public CommandResponse Add(BookRequest request)
        {
            // Check if a Book with the same name exists.
            if (DbQuery().Any(b =>
                b.Name == request.Name.Trim()))
                return Error("Book with the same name exists!");

            // Map BookRequest to Book entity.
            var bookEntity = new Book
            {
                Name = request.Name.Trim(),
                NumberOfPages = request.NumberOfPages,
                PublishDate = request.PublishDate ?? DateTime.Now,
                Price = request.Price ?? 0,
                IsTopSeller = request.IsTopSeller,
                AuthorId = request.AuthorId ?? 0,
                GenreIds = request.GenreIds
            };

            // Insert Book into database.
            DbAdd(bookEntity);

            return Success(bookEntity.Id,
                "Book created successfully.");
        }

        // Update an existing Book.
        public CommandResponse Update(BookRequest request)
        {
            // Check duplicate Book name except current Book.
            if (DbQuery().Any(b =>
                b.Id != request.Id &&
                b.Name == request.Name.Trim()))
                return Error("Book with the same name exists!");

            // Get Book by ID.
            var bookEntity = DbSingle(request.Id);

            if (bookEntity is null)
                return Error("Book not found!");

            // Delete existing BookGenre relationships.
            if (request.GenreIds is not null)
                DbRemove(bookEntity.BookGenres);

            // Update Book properties.
            bookEntity.Name = request.Name.Trim();
            bookEntity.NumberOfPages = request.NumberOfPages;

            if (request.PublishDate.HasValue)
                bookEntity.PublishDate = request.PublishDate.Value;

            if (request.Price.HasValue)
                bookEntity.Price = request.Price.Value;

            bookEntity.IsTopSeller = request.IsTopSeller;

            if (request.AuthorId.HasValue)
                bookEntity.AuthorId = request.AuthorId.Value;

            // Assign new Genres.
            if (request.GenreIds is not null)
                bookEntity.GenreIds = request.GenreIds;

            // Save changes.
            DbUpdate(bookEntity);

            return Success(bookEntity.Id,
                "Book updated successfully.");
        }

        // Delete an existing Book.
        public CommandResponse Remove(int id)
        {
            // Get Book by ID.
            var bookEntity = DbSingle(id);

            if (bookEntity is null)
                return Error("Book not found!");

            // Delete BookGenre relationships first.
            DbRemove(bookEntity.BookGenres);

            // Delete Book.
            DbRemove(bookEntity);

            return Success(bookEntity.Id,
                "Book deleted successfully.");
        }
    }
}


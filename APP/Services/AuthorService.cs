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
    public class AuthorService : DbService<Author>,
        IService<AuthorRequest, AuthorResponse>
    {
        // Constructor with Dependency Injection.
        public AuthorService(DbContext db) : base(db)
        {
        }

        // Include related Books and order authors by name.
        protected override IQueryable<Author> DbQuery()
        {
            return base.DbQuery()
                .Include(a => a.Books)
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName);
        }

        // Map Author entities to AuthorResponse.
        public IQueryable<AuthorResponse> Query()
        {
            return DbQuery()
                .Select(a => new AuthorResponse
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,

                    // Way 1: Primitive response properties.
                    BookNamesR = string.Join(", ",
                        a.Books.Select(b => b.Name)),

                    BookCountR = a.Books.Count,

                    // Way 2: Complex response property.
                    BooksR = a.Books.Select(b => new BookResponse
                    {
                        Id = b.Id,
                        Name = b.Name,
                        NumberOfPages = b.NumberOfPages,
                        PublishDate = b.PublishDate,
                        Price = b.Price,
                        IsTopSeller = b.IsTopSeller,
                        AuthorId = b.AuthorId
                    }).ToList()
                });
        }

        // Find an Author by ID for editing.
        public AuthorRequest Edit(int id)
        {
            var authorEntity = DbSingle(id);

            if (authorEntity is null)
                return null;

            return new AuthorRequest
            {
                Id = authorEntity.Id,
                FirstName = authorEntity.FirstName,
                LastName = authorEntity.LastName
            };
        }

        // Create a new Author.
        public CommandResponse Add(AuthorRequest request)
        {
            if (DbQuery().Any(a =>
                a.FirstName == request.FirstName.Trim() &&
                a.LastName == request.LastName.Trim()))
                return Error("Author with the same name exists!");

            var authorEntity = new Author
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim()
            };

            DbAdd(authorEntity);

            return Success(authorEntity.Id,
                "Author created successfully.");
        }

        // Update an existing Author.
        public CommandResponse Update(AuthorRequest request)
        {
            if (DbQuery().Any(a =>
                a.Id != request.Id &&
                a.FirstName == request.FirstName.Trim() &&
                a.LastName == request.LastName.Trim()))
                return Error("Author with the same name exists!");

            var authorEntity = DbSingle(request.Id);

            if (authorEntity is null)
                return Error("Author not found!");

            authorEntity.FirstName = request.FirstName.Trim();
            authorEntity.LastName = request.LastName.Trim();

            DbUpdate(authorEntity);

            return Success(authorEntity.Id,
                "Author updated successfully.");
        }

        // Delete an Author if they have no Books.
        public CommandResponse Remove(int id)
        {
            var authorEntity = DbSingle(id);

            if (authorEntity is null)
                return Error("Author not found!");

            // Prevent deleting an Author with related Books.
            if (authorEntity.Books.Any())
                return Error("Author has relational books!");

            DbRemove(authorEntity);

            return Success(authorEntity.Id,
                "Author deleted successfully.");
        }
    }
}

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
    public class GenreService : DbService<Genre>, IService<GenreRequest, GenreResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public GenreService(DbContext db) : base(db)
        {
        }

        public CommandResponse Add(GenreRequest request)
        {
            if (DbQuery()
                .Any(genreEntity =>
                genreEntity.Name == request.Name.Trim()))
                                return Error("\"" + request.Name + "\"" + " genre exists!");
                            // Trim method removes white space characters in the
                            // beginning and at the end.
                            // Create a new Genre entity instance from the
                            // GenreRequest instance then insert the entity in the Genres
                            // database table (second save default parameter of the
                            // DbAdd method is true therefore changes of the DbSets
                            // are commited to the related database tables).
                            var genreEntity = new Genre
                            {
                                Name = request.Name.Trim()
                            };
                            DbAdd(genreEntity);
                            // Entity's Id value will be updated by the database
                            // after the insert operation.
                            return Success(genreEntity.Id, "\"" + genreEntity.Name + "\"" +
                " genre created successfully.");

        }

        public GenreRequest Edit(int id)
        {
            var genreEntity = DbSingle(id);
            // Example SQL: "select * from Genres where Id = 3".
            // roleEntity may be null since the OrDefault version
            // of the Single method is used. If Single method
            // was used, an exception would be thrown.
            if (genreEntity is null) // if (genreEntity == null) can
                                     // also be written.
                return null;
            // Map each Role entity property to RoleRequest property
            // and return the RoleRequest instance.
            return new GenreRequest
            {
                Id = genreEntity.Id,
                Name = genreEntity.Name
            };
        }

        public IQueryable<GenreResponse> Query()
        {
            return DbQuery() // "select * from Genres" entity query.
                .Select(genreEntity => new GenreResponse()
                // () after the class name may not be written.
                {
                    Id = genreEntity.Id,
                    Name = genreEntity.Name
                }); // Map each Genre entity property
                    // to GenreResponse property.
        }

        public CommandResponse Remove(int id)
        {
            // Get the Genre entity by ID from the Genre database table
            // and check whether it is null or not.
            var genreEntity = DbSingle(id);
            if (genreEntity is null)
                return Error("Genre not found!");
            // Delete the Genre entity from the Genre database table
            // (second save default parameter of the DbRemove method is
            // true therefore changes of the DbSets are commited to
            // the related database tables).
            // Since the delete rule of the Roles and UserRoles relation
            // in the database is Cascade, the relational UserRole entities
            // will be deleted automatically (not recommended).
            DbRemove(genreEntity);
            return Success(genreEntity.Id,
            $"\"{genreEntity.Name}\" genre deleted successfully.");
        }

        public CommandResponse Update(GenreRequest request)
        {
            if (DbQuery()
                .Any(genreEntity => genreEntity.Id != request.Id &&
                    genreEntity.Name == request.Name.Trim()))
                return Error($"\"{request.Name}\" genre exists!");
            // $ with strings can be used for concatenation with { and }.
            // Get the Role entity by ID from the Roles database table
            // and check whether it is null or not.
            var genreEntity = DbSingle(request.Id);
            if (genreEntity is null)
                return Error("Genre not found!");
            // Update Role entity properties from role request properties.
            // Then update the entity in the Genres database table (second save
            // default parameter of the DbUpdate method is true
            // therefore changes of the DbSets are commited to the related
            // database tables).
            genreEntity.Name = request.Name.Trim();
            DbUpdate(genreEntity);
            return Success(genreEntity.Id,
            $"\"{genreEntity.Name}\" genre updated successfully.");
        }
    }
}

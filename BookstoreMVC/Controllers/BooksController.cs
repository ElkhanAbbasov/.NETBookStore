using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CORE.Services;
using APP.Models;

namespace BookstoreMVC.Controllers
{
    [Authorize]
    // Only authenticated users can execute the actions of this controller
    // unless another attribute is defined for the action.
    public class BooksController : Controller
    {
        // Service injections:
        private readonly IService<BookRequest, BookResponse> _bookService;
        private readonly IService<AuthorRequest, AuthorResponse> _authorService;
        private readonly IService<GenreRequest, GenreResponse> _genreService;

        // Constructor with Dependency Injection.
        public BooksController(
            IService<BookRequest, BookResponse> bookService,
            IService<AuthorRequest, AuthorResponse> authorService,
            IService<GenreRequest, GenreResponse> genreService)
        {
            _bookService = bookService;
            _authorService = authorService;
            _genreService = genreService;
        }

        // Set dropdown and multiple-selection data.
        private void SetViewData(BookRequest? book = null)
        {
            // Author dropdown: One-to-many relationship.
            ViewData["AuthorId"] = new SelectList(
                _authorService.Query().Select(a => new
                {
                    a.Id,
                    Name = a.FirstName + " " + a.LastName
                }),
                "Id",
                "Name",
                book?.AuthorId
            );

            // Genre multiselect: Many-to-many relationship.
            ViewBag.GenreIds = new MultiSelectList(
                _genreService.List(),
                "Id",
                "Name",
                book?.GenreIds
            );
        }

        // Carry messages between actions.
        private void SetTempData(
            string message,
            string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Books
        [AllowAnonymous] // Everyone can execute this action.
        public IActionResult Index()
        {
            var list = _bookService.List();

            return View(list);
        }

        // GET: Books/Details/5
        public IActionResult Details(int id)
        {
            var item = _bookService.Single(id);

            if (item is null)
                return NotFound();

            return View(item);
        }

        // GET: Books/Create
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        public IActionResult Create()
        {
            SetViewData();

            return View();
        }

        // POST: Books/Create
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(BookRequest book)
        {
            if (ModelState.IsValid)
            {
                // Insert Book.
                var response = _bookService.Add(book);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError(
                    "",
                    response.Message);
            }

            // Restore dropdown selections if validation fails.
            SetViewData(book);

            return View(book);
        }

        // GET: Books/Edit/5
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        public IActionResult Edit(int id)
        {
            var item = _bookService.Edit(id);

            if (item is null)
                return NotFound();

            // Load selected Author and Genres.
            SetViewData(item);

            return View(item);
        }

        // POST: Books/Edit
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(BookRequest book)
        {
            if (ModelState.IsValid)
            {
                // Update Book.
                var response = _bookService.Update(book);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError(
                    "",
                    response.Message);
            }

            // Restore dropdown selections if validation fails.
            SetViewData(book);

            return View(book);
        }

        // GET: Books/Delete/5
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        public IActionResult Delete(int id)
        {
            var item = _bookService.Single(id);

            if (item is null)
                return NotFound();

            return View(item);
        }

        // POST: Books/Delete
        [Authorize(Roles = "Admin")] // Only users with role Admin can execute this action.
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Delete Book.
            var response = _bookService.Remove(id);

            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}

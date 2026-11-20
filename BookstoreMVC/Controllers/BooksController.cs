using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CORE.Services;
using APP.Models;

namespace BookstoreMVC.Controllers
{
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
        private void ValidateSelections(BookRequest book)
        {
            if (book.AuthorId.HasValue &&
                !_authorService.Query().Any(a => a.Id == book.AuthorId.Value))
                ModelState.AddModelError(nameof(book.AuthorId), "Select an existing author.");

            if (book.GenreIds is { Count: > 0 })
            {
                var genreIds = book.GenreIds.Distinct().ToList();
                if (_genreService.Query().Count(g => genreIds.Contains(g.Id)) != genreIds.Count)
                    ModelState.AddModelError(nameof(book.GenreIds), "Select existing genres.");
                book.GenreIds = genreIds;
            }
        }

        private void SetTempData(
            string message,
            string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Books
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
        public IActionResult Create()
        {
            SetViewData();

            return View();
        }

        // POST: Books/Create
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(BookRequest book)
        {
            ValidateSelections(book);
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
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(BookRequest book)
        {
            ValidateSelections(book);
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
        public IActionResult Delete(int id)
        {
            var item = _bookService.Single(id);

            if (item is null)
                return NotFound();

            return View(item);
        }

        // POST: Books/Delete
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

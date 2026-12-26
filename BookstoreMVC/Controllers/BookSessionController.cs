using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreMVC.Controllers
{
    /// <summary>
    /// Controller for managing favorite books session data 
    /// for authenticated users.
    /// Provides actions to view, add, remove and clear favorite
    /// books session data.
    /// </summary>
    [Authorize] 
    // Only authenticated users can execute this controller's actions.
    public class BookSessionController : Controller
    {
        // Constructor injection of the concrete BookSessionService instance.
        private readonly BookSessionService _bookSessionService;

        public BookSessionController(BookSessionService bookSessionService)
        {
            _bookSessionService = bookSessionService;
        }

        /// <summary>
        /// Displays the favorite books for the current authenticated user.
        /// </summary>
        /// <returns>Index view using the favorite book list model.</returns>
        public IActionResult Index() => View(_bookSessionService.Get());

        /// <summary>
        /// Clears all favorite books for the current authenticated user.
        /// Sets a message and redirects to the Index action.
        /// </summary>
        /// <returns>Redirection to the Index action.</returns>
        public IActionResult Clear()
        {
            _bookSessionService.Clear();
            TempData["Message"] = "All favorite books cleared.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Removes a specific book from the favorite books for the
        /// authenticated user.
        /// Sets a message and redirects to the Index action.
        /// </summary>
        /// <param name="bookId">The book ID of the book to remove.</param>
        /// <returns>Redirection to the Index action.</returns>
        public IActionResult Remove(int bookId)
        {
            _bookSessionService.Remove(bookId);
            TempData["Message"] = "Book removed from favorite books.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Adds a specific book to the favorite books for the authenticated user.
        /// Sets a message and redirects to the Index action
        /// of the Books controller.
        /// </summary>
        /// <param name="bookId">The book ID of the book to add.</param>
        /// <returns>Redirection to the Books controller Index action.</returns>
        public IActionResult Add(int bookId)
        {
            _bookSessionService.Add(bookId);
            TempData["Message"] = "Book added to favorite books.";
            return RedirectToAction("Index", "Books");
        }
    }
}

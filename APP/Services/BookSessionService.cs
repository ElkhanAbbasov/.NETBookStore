using APP.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    /// <summary>
    /// Concrete class for managing book session data.
    /// Provides methods to add, remove, retrieve, and 
    /// clear book session data.
    /// Implemented as a concrete class because the behaviors
    /// of this class are standard and are not expected to change.
    /// </summary>
    public class BookSessionService
    {
        // Constant key value to store and retrieve book session
        // data in the session.
        // Default private if no accessibility modifier is specified.
        const string KEY = "BookSession";

        // Services to be injected for book session data management.
        private readonly SessionService _sessionService;
        private readonly IService<BookRequest, BookResponse> _bookService;

        public BookSessionService(SessionService sessionService,
            IService<BookRequest, BookResponse> bookService)
        {
            _sessionService = sessionService;
            _bookService = bookService;
        }

        /// <summary>
        /// Retrieves the list of book session data for the specified 
        /// authenticated user. Then calculates the minimum, maximum 
        /// and average prices of the books if there is at least one
        /// book. Finally adds a calculation summary item to the list 
        /// before returning it.
        /// </summary>
        /// <returns>List of book session response items including 
        /// a summary item. If no books data is found in the session,
        /// returns an empty list.</returns>
        public List<BookSessionResponse> Get()
        {
            var sessionBooks = _sessionService
                .Get<List<BookSessionResponse>>(KEY);
            if (sessionBooks is not null)
            {
                sessionBooks = sessionBooks.Where(
                    sb => sb.AuthenticatedUserId 
                        == _sessionService.AuthenticatedUserId)
                            .ToList();
                if (sessionBooks.Count > 0)
                {
                    var minimumPriceText = sessionBooks
                        .Min(sb => sb.Price).ToString("N2");
                    var maximumPriceText = sessionBooks
                        .Max(sb => sb.Price).ToString("N2");
                    var averagePriceText = sessionBooks
                        .Average(sb => sb.Price).ToString("N2");
                    sessionBooks.Add(new BookSessionResponse
                    {
                        PriceText = $"<b>Minimum Price:</b> {minimumPriceText}, " +
                                    $"<b>Maximum Price:</b> {maximumPriceText}, " +
                                    $"<b>Average Price:</b> {averagePriceText}"
                    });
                }
                return sessionBooks;
            }
            return new List<BookSessionResponse>();
        }

        /// <summary>
        /// Adds the book retrieved from the Books database table by
        /// the specified book ID parameter value if found and haven't been
        /// added to books session before. Then sets the updated book list 
        /// in the authenticated user's session.
        /// </summary>
        /// <param name="bookId">Book ID to get the book from the 
        /// Books database table.</param>
        public void Add(int bookId)
        {
            var book = _bookService.Single(bookId);
            if (book is not null)
            {
                var sessionBooks = Get();
                if (!sessionBooks.Any(sb => sb.BookId == book.Id 
                    && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    sessionBooks.Add(new BookSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        BookId = book.Id,
                        Name = book.Name,
                        Price = book.Price,
                        PriceText = book.Price.ToString("N2")
                    });
                    _sessionService.Set(KEY, sessionBooks);
                }
            }
        }

        /// <summary>
        /// Removes the book from the authenticated user's session
        /// then updates the book list in the session.
        /// </summary>
        /// <param name="bookId">Book ID to remove from the session.</param>
        public void Remove(int bookId)
        {
            var sessionBooks = Get();
            var sessionBook = sessionBooks
                .FirstOrDefault(sb => sb.BookId == bookId
                    && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            if (sessionBook is not null)
            {
                sessionBooks.Remove(sessionBook);
                _sessionService.Set(KEY, sessionBooks);
            }
        }

        /// <summary>
        /// Removes all books from the authenticated user's session
        /// then updates the book list in the session.
        /// </summary>
        public void Clear()
        {
            var sessionBooks = Get();
            sessionBooks.RemoveAll(
                sb => sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionBooks);
        }
    }
}

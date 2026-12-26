using System.ComponentModel;

namespace APP.Models
{
    /// <summary>
    /// The model to be used with BookSessionService to
    /// represent book session data with minimum, maximum
    /// and average price calculations.
    /// </summary>
    public class BookSessionResponse
    {
        /// <summary>
        /// The user ID of the authenticated user.
        /// </summary>  
        public int AuthenticatedUserId { get; set; }

        /// <summary>
        /// The book ID of the book whose data is being retrieved.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// The name of the book whose data is being retrieved.
        /// </summary>
        [DisplayName("Book Name")]
        public string Name { get; set; }

        /// <summary>
        /// The price of the book whose data is being retrieved.
        /// Will be used to calculate minimum, maximum and average
        /// prices.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// The price text of the book whose data is being retrieved.
        /// Also will be used to display minimum, maximum and average
        /// price calculations.
        /// </summary>
        [DisplayName("Price")]
        public string PriceText { get; set; }
    }
}

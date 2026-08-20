namespace MonolithAPI.Helpers.Responses
{
    /// <summary>
    /// Extends ApiResponse with pagination metadata.
    /// Used when returning large lists that need to be split across pages.
    /// Pagination is scaffolded here for future use — not yet applied to any endpoint.
    /// </summary>
    /// <typeparam name="T">The type of the paginated data.</typeparam>
    public class PagedResponse<T> : ApiResponse<T>
    {
        /// <summary>The current page number (1-based).</summary>
        public int CurrentPage { get; set; }

        /// <summary>How many records per page.</summary>
        public int PageSize { get; set; }

        /// <summary>Total records across all pages.</summary>
        public int TotalRecords { get; set; }

        /// <summary>Total number of pages = TotalRecords / PageSize (rounded up).</summary>
        public int TotalPages { get; set; }
    }
}

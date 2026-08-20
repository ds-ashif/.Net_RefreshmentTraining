namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Contract for HTTP communication from MonolithAPI to WorkflowService.
    /// Keeps the HTTP implementation detail hidden from ProductService.
    /// </summary>
    public interface IWorkflowServiceClient
    {
        /// <summary>
        /// Tells WorkflowService to create a Draft workflow record for the given product.
        /// Called immediately after a product is saved in ECommerceDB.
        /// The bearerToken is the original caller's JWT — forwarded so WorkflowService
        /// can authorise the request without a separate login mechanism.
        /// Returns true on success, false if WorkflowService was unreachable.
        /// </summary>
        Task<bool> InitialiseWorkflowAsync(
            int productId,
            string createdBy,
            string bearerToken);
    }
}

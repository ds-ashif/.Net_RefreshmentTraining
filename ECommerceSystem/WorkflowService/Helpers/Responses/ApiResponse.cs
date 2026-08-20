namespace WorkflowService.Helpers.Responses
{
    /// <summary>
    /// Standard response envelope for every WorkflowService API endpoint.
    /// Mirrors MonolithAPI's ApiResponse so both services have a consistent response shape.
    /// </summary>
    /// <typeparam name="T">The type of the payload returned in the Data field.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>True if the operation succeeded, false if it failed.</summary>
        public bool Success { get; set; }

        /// <summary>Human-readable description of the outcome.</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>The actual response payload. Null on failure.</summary>
        public T? Data { get; set; }
    }
}

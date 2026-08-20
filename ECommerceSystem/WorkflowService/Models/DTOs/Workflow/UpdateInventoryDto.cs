namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Request DTO for PUT /api/workflow/products/{productId}/inventory.
    /// StockStatus is calculated by the service — clients only send the quantity.
    /// </summary>
    public class UpdateInventoryDto
    {
        /// <summary>Current stock quantity. Must be ≥ 0 (zero means out of stock).</summary>
        public int StockQuantity { get; set; }
    }
}

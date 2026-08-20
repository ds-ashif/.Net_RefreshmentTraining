namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Response DTO for pricing and stock data.
    /// Returned standalone from the /pricing and /inventory endpoints,
    /// and nested inside WorkflowDto for the full workflow response.
    /// </summary>
    public class PricingInventoryDto
    {
        public int Id { get; set; }
        public decimal MRP { get; set; }
        public decimal SalePrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string StockStatus { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
    }
}

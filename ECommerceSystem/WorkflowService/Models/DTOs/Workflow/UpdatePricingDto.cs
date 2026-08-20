namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Request DTO for PUT /api/workflow/products/{productId}/pricing.
    /// Validated by UpdatePricingValidator — SalePrice must not exceed MRP.
    /// </summary>
    public class UpdatePricingDto
    {
        /// <summary>Maximum Retail Price. Must be greater than zero.</summary>
        public decimal MRP { get; set; }

        /// <summary>Sale price shown to customers. Must be &gt; 0 and ≤ MRP.</summary>
        public decimal SalePrice { get; set; }

        /// <summary>ISO currency code. Defaults to "INR" if not supplied.</summary>
        public string Currency { get; set; } = "INR";
    }
}

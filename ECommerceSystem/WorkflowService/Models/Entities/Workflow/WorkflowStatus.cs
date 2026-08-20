namespace WorkflowService.Models.Entities.Workflow
{
    /// <summary>
    /// All possible states in the product publish lifecycle.
    /// Stored as a string in the database for human readability.
    /// Used as an enum in C# for compile-time safety.
    ///
    /// Legal transitions (enforced in ProductWorkflowService):
    ///   Draft → InEnrichment (auto, on first pricing/inventory save)
    ///   InEnrichment → ReadyForReview (ProductManager submits)
    ///   ReadyForReview → Approved | Rejected (Admin)
    ///   Approved → Published (Admin)
    ///   Rejected | Published → Archived (Admin)
    /// </summary>
    public enum WorkflowStatus
    {
        Draft,
        InEnrichment,
        ReadyForReview,
        Approved,
        Published,
        Rejected,
        Archived
    }
}

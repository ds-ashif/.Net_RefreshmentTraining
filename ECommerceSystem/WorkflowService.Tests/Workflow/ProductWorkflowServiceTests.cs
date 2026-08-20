using FluentAssertions;
using Moq;
using WorkflowService.Models.DTOs.Workflow;
using WorkflowService.Models.Entities.Workflow;
using WorkflowService.Repositories.Interfaces;
using WorkflowService.Services.Implementations;
using NUnit.Framework;

namespace WorkflowService.Tests.Workflow;

/// <summary>
/// Tests for ProductWorkflowService — the most critical service in the system.
/// Covers: workflow creation, pricing rules, inventory rules,
///         submit readiness, status transitions, and audit writing.
/// Mocks: IProductWorkflowRepository, IProductPricingInventoryRepository, IWorkflowAuditRepository
/// </summary>
[TestFixture]
public class ProductWorkflowServiceTests
{
    private Mock<IProductWorkflowRepository> _mockWorkflowRepo;
    private Mock<IProductPricingInventoryRepository> _mockPricingRepo;
    private Mock<IWorkflowAuditRepository> _mockAuditRepo;
    private ProductWorkflowService _service;

    [SetUp]
    public void SetUp()
    {
        _mockWorkflowRepo = new Mock<IProductWorkflowRepository>();
        _mockPricingRepo = new Mock<IProductPricingInventoryRepository>();
        _mockAuditRepo = new Mock<IWorkflowAuditRepository>();

        _service = new ProductWorkflowService(
            _mockWorkflowRepo.Object,
            _mockPricingRepo.Object,
            _mockAuditRepo.Object);

        // Default: audit write always succeeds — most tests don't care about this
        _mockAuditRepo
            .Setup(r => r.CreateAsync(It.IsAny<WorkflowAudit>()))
            .ReturnsAsync(new WorkflowAudit());
    }

    // ── Shared Helper ─────────────────────────────────────────────────────────
    // Creates a ProductWorkflow object for use in tests.
    // Defined once here instead of repeating the same code in every test.
    private static ProductWorkflow MakeWorkflow(int productId, string status) => new()
    {
        Id = 1,
        ProductId = productId,
        Status = status,
        CreatedBy = "alice@test.com",
        AuditHistory = new List<WorkflowAudit>(),
        PricingInventory = null
    };

    // ── CreateWorkflow ────────────────────────────────────────────────────────

    [Test]
    public async Task CreateWorkflow_WhenRecordAlreadyExists_ThrowsInvalidOperationException()
    {
        // Arrange
        _mockWorkflowRepo
            .Setup(r => r.ExistsByProductIdAsync(1))
            .ReturnsAsync(true);   // ← already exists

        var dto = new CreateWorkflowDto { ProductId = 1, CreatedBy = "alice@test.com" };

        // Act
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _service.CreateWorkflowAsync(dto));

        // Assert
        Assert.That(ex!.Message, Does.Contain("already exists"));
    }

    [Test]
    public async Task CreateWorkflow_WhenNew_CreatesDraftRecordAndWritesAudit()
    {
        // Arrange
        _mockWorkflowRepo
            .Setup(r => r.ExistsByProductIdAsync(1))
            .ReturnsAsync(false);

        // When CreateAsync is called, return the same workflow back
        _mockWorkflowRepo
            .Setup(r => r.CreateAsync(It.IsAny<ProductWorkflow>()))
            .ReturnsAsync((ProductWorkflow w) => w);

        var dto = new CreateWorkflowDto { ProductId = 1, CreatedBy = "alice@test.com" };

        // Act
        var result = await _service.CreateWorkflowAsync(dto);

        // Assert
        result.Status.Should().Be("Draft");
        result.ProductId.Should().Be(1);

        // Verify workflow was saved
        _mockWorkflowRepo.Verify(r => r.CreateAsync(It.IsAny<ProductWorkflow>()), Times.Once());

        // Verify audit row was written
        _mockAuditRepo.Verify(r => r.CreateAsync(It.IsAny<WorkflowAudit>()), Times.Once());
    }

    // ── GetWorkflowByProductId ────────────────────────────────────────────────

    [Test]
    public async Task GetWorkflow_WhenNotFound_ThrowsArgumentException()
    {
        // Arrange
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(99))
            .ReturnsAsync((ProductWorkflow?)null);

        // Act
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.GetWorkflowByProductIdAsync(99));

        // Assert
        Assert.That(ex!.Message, Does.Contain("No workflow record found"));
    }

    [Test]
    public async Task GetWorkflow_WhenFound_ReturnsWorkflowDto()
    {
        // Arrange
        var workflow = MakeWorkflow(1, "Draft");
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        // Act
        var result = await _service.GetWorkflowByProductIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.ProductId.Should().Be(1);
        result.Status.Should().Be("Draft");
    }

    // ── UpdatePricing ─────────────────────────────────────────────────────────

    [Test]
    public async Task UpdatePricing_WhenWorkflowNotFound_ThrowsArgumentException()
    {
        // Arrange
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(99))
            .ReturnsAsync((ProductWorkflow?)null);

        var dto = new UpdatePricingDto { MRP = 1000, SalePrice = 800, Currency = "INR" };

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.UpdatePricingAsync(99, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("No workflow record found"));
    }

    [Test]
    public async Task UpdatePricing_WhenProductIsApproved_ThrowsArgumentException()
    {
        // Arrange — Approved products are locked, cannot be edited
        var workflow = MakeWorkflow(1, WorkflowStatus.Approved.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var dto = new UpdatePricingDto { MRP = 1000, SalePrice = 800, Currency = "INR" };

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.UpdatePricingAsync(1, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("Cannot update pricing for"));
    }

    [Test]
    public async Task UpdatePricing_WhenDraft_AutoAdvancesToInEnrichment()
    {
        // Arrange
        var workflow = MakeWorkflow(1, WorkflowStatus.Draft.ToString());
        _mockWorkflowRepo.Setup(r => r.GetByProductIdAsync(1)).ReturnsAsync(workflow);
        _mockPricingRepo.Setup(r => r.GetByProductWorkflowIdAsync(1))
                        .ReturnsAsync((ProductPricingInventory?)null);
        _mockPricingRepo.Setup(r => r.CreateAsync(It.IsAny<ProductPricingInventory>()))
                        .ReturnsAsync((ProductPricingInventory p) => p);
        _mockWorkflowRepo.Setup(r => r.UpdateAsync(It.IsAny<ProductWorkflow>()))
                         .ReturnsAsync((ProductWorkflow w) => w);

        var dto = new UpdatePricingDto { MRP = 1000, SalePrice = 800, Currency = "INR" };

        // Act
        await _service.UpdatePricingAsync(1, dto, "alice@test.com");

        // Assert — UpdateAsync should have been called (once for status advance)
        _mockWorkflowRepo.Verify(
            r => r.UpdateAsync(It.IsAny<ProductWorkflow>()),
            Times.AtLeastOnce());
    }

    // ── UpdateInventory ───────────────────────────────────────────────────────

    [Test]
    public async Task UpdateInventory_WhenPublished_ThrowsArgumentException()
    {
        // Arrange — Published products cannot be edited
        var workflow = MakeWorkflow(1, WorkflowStatus.Published.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var dto = new UpdateInventoryDto { StockQuantity = 50 };

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.UpdateInventoryAsync(1, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("Cannot update inventory for"));
    }

    // ── SubmitForReview ───────────────────────────────────────────────────────

    [Test]
    public async Task SubmitForReview_WhenStatusIsNotInEnrichment_ThrowsArgumentException()
    {
        // Arrange — product is still Draft, has not been enriched
        var workflow = MakeWorkflow(1, WorkflowStatus.Draft.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var dto = new SubmitForReviewDto { Note = "Ready" };

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.SubmitForReviewAsync(1, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("InEnrichment"));
    }

    [Test]
    public async Task SubmitForReview_WhenPricingNotSaved_ThrowsArgumentException()
    {
        // Arrange — status is correct but pricing was never saved
        var workflow = MakeWorkflow(1, WorkflowStatus.InEnrichment.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);
        _mockPricingRepo
            .Setup(r => r.GetByProductWorkflowIdAsync(1))
            .ReturnsAsync((ProductPricingInventory?)null);  // ← no pricing

        var dto = new SubmitForReviewDto();

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.SubmitForReviewAsync(1, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("Pricing must be saved"));
    }

    [Test]
    public async Task SubmitForReview_WhenStockIsZero_ThrowsArgumentException()
    {
        // Arrange — pricing exists but stock is zero
        var workflow = MakeWorkflow(1, WorkflowStatus.InEnrichment.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var pricing = new ProductPricingInventory
        {
            MRP = 1000,
            SalePrice = 800,
            StockQuantity = 0  // ← zero stock
        };
        _mockPricingRepo
            .Setup(r => r.GetByProductWorkflowIdAsync(1))
            .ReturnsAsync(pricing);

        var dto = new SubmitForReviewDto();

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.SubmitForReviewAsync(1, dto, "alice@test.com"));

        Assert.That(ex!.Message, Does.Contain("Stock quantity must be greater than zero"));
    }

    [Test]
    public async Task SubmitForReview_WhenReadinessCheckPasses_ChangesStatusAndWritesAudit()
    {
        // Arrange — all readiness conditions met
        var workflow = MakeWorkflow(1, WorkflowStatus.InEnrichment.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var pricing = new ProductPricingInventory
        {
            MRP = 1000,
            SalePrice = 800,
            StockQuantity = 50
        };
        _mockPricingRepo
            .Setup(r => r.GetByProductWorkflowIdAsync(1))
            .ReturnsAsync(pricing);

        _mockWorkflowRepo
            .Setup(r => r.UpdateAsync(It.IsAny<ProductWorkflow>()))
            .ReturnsAsync((ProductWorkflow w) => w);

        var dto = new SubmitForReviewDto { Note = "Product ready" };

        // Act
        await _service.SubmitForReviewAsync(1, dto, "bob@test.com");

        // Assert — workflow was updated, audit was written
        _mockWorkflowRepo.Verify(r => r.UpdateAsync(It.IsAny<ProductWorkflow>()), Times.Once());
        _mockAuditRepo.Verify(r => r.CreateAsync(It.IsAny<WorkflowAudit>()), Times.Once());
    }

    // ── UpdateStatus ──────────────────────────────────────────────────────────

    [Test]
    public async Task UpdateStatus_WhenTransitionIsIllegal_ThrowsArgumentException()
    {
        // Arrange — trying to jump Draft → Published (not allowed)
        var workflow = MakeWorkflow(1, WorkflowStatus.Draft.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var dto = new UpdateWorkflowStatusDto { NewStatus = "Published" };

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.UpdateStatusAsync(1, dto, "admin@test.com"));

        Assert.That(ex!.Message, Does.Contain("transition"));
    }

    [Test]
    public async Task UpdateStatus_WhenInvalidStatusValue_ThrowsArgumentException()
    {
        // Arrange
        var workflow = MakeWorkflow(1, WorkflowStatus.ReadyForReview.ToString());
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);

        var dto = new UpdateWorkflowStatusDto { NewStatus = "Banana" };  // ← not a real status

        // Act + Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.UpdateStatusAsync(1, dto, "admin@test.com"));

        Assert.That(ex!.Message, Does.Contain("Invalid status value"));
    }

    [Test]
    [TestCase("ReadyForReview", "Approved")]   // legal
    [TestCase("ReadyForReview", "Rejected")]   // legal
    [TestCase("Approved", "Published")]  // legal
    public async Task UpdateStatus_WhenTransitionIsLegal_UpdatesStatusAndWritesAudit(
        string fromStatus, string toStatus)
    {
        // Arrange
        // [TestCase] runs this same test three times with different inputs
        var workflow = MakeWorkflow(1, fromStatus);
        _mockWorkflowRepo
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(workflow);
        _mockWorkflowRepo
            .Setup(r => r.UpdateAsync(It.IsAny<ProductWorkflow>()))
            .ReturnsAsync((ProductWorkflow w) => w);

        var dto = new UpdateWorkflowStatusDto
        {
            NewStatus = toStatus,
            Remark = toStatus == "Rejected" ? "Not ready" : null
        };

        // Act
        await _service.UpdateStatusAsync(1, dto, "admin@test.com");

        // Assert
        _mockWorkflowRepo.Verify(r => r.UpdateAsync(It.IsAny<ProductWorkflow>()), Times.Once());
        _mockAuditRepo.Verify(r => r.CreateAsync(It.IsAny<WorkflowAudit>()), Times.Once());
    }
}

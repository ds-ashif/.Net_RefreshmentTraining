using FluentAssertions;
using Moq;
using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Implementations;
using MonolithAPI.Services.Interfaces;
using NUnit.Framework;

namespace MonolithAPI.Tests.Catalog;

/// <summary>
/// Tests for ProductService — CRUD + duplicate SKU + workflow integration.
/// Mocks: IProductRepository, ICategoryRepository, IWorkflowServiceClient
/// </summary>
[TestFixture]
public class ProductServiceTests
{
    private Mock<IProductRepository> _mockProductRepo;
    private Mock<ICategoryRepository> _mockCategoryRepo;
    private Mock<IWorkflowServiceClient> _mockWorkflowClient;
    private ProductService _service;

    [SetUp]
    public void SetUp()
    {
        _mockProductRepo = new Mock<IProductRepository>();
        _mockCategoryRepo = new Mock<ICategoryRepository>();
        _mockWorkflowClient = new Mock<IWorkflowServiceClient>();

        _service = new ProductService(
            _mockProductRepo.Object,
            _mockCategoryRepo.Object,
            _mockWorkflowClient.Object);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Test]
    public async Task Create_WhenCategoryDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        _mockCategoryRepo.Setup(r => r.GetByIdAsync(99))
                         .ReturnsAsync((Category?)null);

        var dto = new CreateProductDto
        {
            Name = "Galaxy S24",
            SKU = "SAM-001",
            CategoryId = 99   // ← doesn't exist
        };

        // Act + Assert
        // Assert.ThrowsAsync is the NUnit way to check that an exception is thrown
        var ex = Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.CreateAsync(dto, "alice@test.com", "token"));

        Assert.That(ex!.Message, Is.EqualTo("Category not found."));
    }

    [Test]
    public async Task Create_WhenSkuAlreadyExists_ThrowsInvalidOperationException()
    {
        // Arrange
        var category = new Category { CategoryId = 1, Name = "Electronics" };
        _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);

        // A product with this SKU already exists
        var existingProduct = new Product { ProductId = 5, SKU = "SAM-001" };
        _mockProductRepo.Setup(r => r.GetBySkuAsync("SAM-001"))
                        .ReturnsAsync(existingProduct);

        var dto = new CreateProductDto
        {
            Name = "Another Phone",
            SKU = "SAM-001",   // ← duplicate
            CategoryId = 1
        };

        // Act + Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _service.CreateAsync(dto, "alice@test.com", "token"));

        Assert.That(ex!.Message, Is.EqualTo("A product with this SKU already exists."));
    }

    [Test]
    public async Task Create_WhenValid_SavesProductAndNotifiesWorkflowService()
    {
        // Arrange
        var category = new Category { CategoryId = 1, Name = "Electronics" };
        _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
        _mockProductRepo.Setup(r => r.GetBySkuAsync("SAM-001"))
                        .ReturnsAsync((Product?)null);   // no duplicate
        _mockProductRepo.Setup(r => r.AddAsync(It.IsAny<Product>()))
                        .Returns(Task.CompletedTask);
        _mockProductRepo.Setup(r => r.SaveChangesAsync())
                        .Returns(Task.CompletedTask);
        _mockWorkflowClient
            .Setup(w => w.InitialiseWorkflowAsync(
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(true);

        var dto = new CreateProductDto
        {
            Name = "Galaxy S24",
            SKU = "SAM-001",
            Description = "Flagship phone",
            CategoryId = 1
        };

        // Act
        var result = await _service.CreateAsync(dto, "alice@test.com", "fake-token");

        // Assert — product returned correctly
        result.Name.Should().Be("Galaxy S24");
        result.SKU.Should().Be("SAM-001");
        result.CategoryName.Should().Be("Electronics");
        result.IsActive.Should().BeTrue();

        // Assert — WorkflowService was notified
        _mockWorkflowClient.Verify(
            w => w.InitialiseWorkflowAsync(
                It.IsAny<int>(), "alice@test.com", "fake-token"),
            Times.Once());
    }

    [Test]
    public async Task Create_WhenWorkflowServiceFails_ProductIsStillSaved()
    {
        // Arrange — workflow client returns false (unreachable)
        var category = new Category { CategoryId = 1, Name = "Electronics" };
        _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
        _mockProductRepo.Setup(r => r.GetBySkuAsync(It.IsAny<string>()))
                        .ReturnsAsync((Product?)null);
        _mockProductRepo.Setup(r => r.AddAsync(It.IsAny<Product>()))
                        .Returns(Task.CompletedTask);
        _mockProductRepo.Setup(r => r.SaveChangesAsync())
                        .Returns(Task.CompletedTask);
        _mockWorkflowClient
            .Setup(w => w.InitialiseWorkflowAsync(
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(false);   // ← workflow unreachable

        var dto = new CreateProductDto
        {
            Name = "Phone",
            SKU = "PH-001",
            CategoryId = 1
        };

        // Act — should NOT throw even though workflow returned false
        Func<Task> act = async () => await _service.CreateAsync(dto, "alice@test.com", "token");

        // Assert — product creation succeeds
        await act.Should().NotThrowAsync();
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Test]
    public async Task GetById_WhenProductExists_ReturnsDto()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            Name = "Galaxy S24",
            SKU = "SAM-001",
            IsActive = true,
            Category = new Category { Name = "Electronics" }
        };
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.ProductId.Should().Be(1);
        result.CategoryName.Should().Be("Electronics");
    }

    [Test]
    public async Task GetById_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        _mockProductRepo.Setup(r => r.GetByIdAsync(99))
                        .ReturnsAsync((Product?)null);

        // Act
        var result = await _service.GetByIdAsync(99);

        // Assert
        result.Should().BeNull();
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Test]
    public async Task Delete_WhenProductExists_ReturnsTrueAndRemovesProduct()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            Name = "Phone",
            SKU = "PH-001",
            Category = new Category { Name = "Electronics" }
        };
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _mockProductRepo.Setup(r => r.DeleteAsync(It.IsAny<Product>()))
                        .Returns(Task.CompletedTask);
        _mockProductRepo.Setup(r => r.SaveChangesAsync())
                        .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        result.Should().BeTrue();
        _mockProductRepo.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Once());
    }

    [Test]
    public async Task Delete_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _mockProductRepo.Setup(r => r.GetByIdAsync(99))
                        .ReturnsAsync((Product?)null);

        // Act
        var result = await _service.DeleteAsync(99);

        // Assert
        result.Should().BeFalse();
        _mockProductRepo.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Never());
    }
}

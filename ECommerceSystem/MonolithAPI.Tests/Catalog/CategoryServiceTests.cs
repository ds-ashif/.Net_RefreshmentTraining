using FluentAssertions;
using Moq;
using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Implementations;
using NUnit.Framework;

namespace MonolithAPI.Tests.Catalog;

/// <summary>
/// Tests for CategoryService — CRUD business logic.
/// Mock: ICategoryRepository
/// </summary>
[TestFixture]
public class CategoryServiceTests
{
    private Mock<ICategoryRepository> _mockRepo;
    private CategoryService _service;

    [SetUp]
    public void SetUp()
    {
        _mockRepo = new Mock<ICategoryRepository>();
        _service = new CategoryService(_mockRepo.Object);
    }

    // ── GetAll ────────────────────────────────────────────────────────────────

    [Test]
    public async Task GetAll_ReturnsAllCategoriesMappedToDtos()
    {
        // Arrange
        var categories = new List<Category>
        {
            new() { CategoryId = 1, Name = "Electronics", IsActive = true },
            new() { CategoryId = 2, Name = "Clothing",    IsActive = true }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().Name.Should().Be("Electronics");
    }

    [Test]
    public async Task GetAll_WhenNoCategoriesExist_ReturnsEmptyList()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync())
                 .ReturnsAsync(new List<Category>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Test]
    public async Task GetById_WhenCategoryExists_ReturnsDto()
    {
        // Arrange
        var category = new Category { CategoryId = 1, Name = "Electronics", IsActive = true };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.CategoryId.Should().Be(1);
        result.Name.Should().Be("Electronics");
        result.IsActive.Should().BeTrue();
    }

    [Test]
    public async Task GetById_WhenCategoryDoesNotExist_ReturnsNull()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(99))
                 .ReturnsAsync((Category?)null);

        // Act
        var result = await _service.GetByIdAsync(99);

        // Assert
        result.Should().BeNull();
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Test]
    public async Task Create_CallsRepositoryAndReturnsMappedDto()
    {
        // Arrange
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Category>()))
                 .Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync())
                 .Returns(Task.CompletedTask);

        var dto = new CreateCategoryDto
        {
            Name = "Electronics",
            Description = "Gadgets and devices"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        result.Name.Should().Be("Electronics");
        result.IsActive.Should().BeTrue();  // new categories default to active

        // Verify the repo was actually called
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once());
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once());
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Test]
    public async Task Update_WhenCategoryExists_UpdatesAndReturnsDto()
    {
        // Arrange
        var existing = new Category { CategoryId = 1, Name = "Old Name", IsActive = true };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Category>()))
                 .Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync())
                 .Returns(Task.CompletedTask);

        var dto = new UpdateCategoryDto
        {
            Name = "New Name",
            Description = "Updated",
            IsActive = false
        };

        // Act
        var result = await _service.UpdateAsync(1, dto);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("New Name");
        result.IsActive.Should().BeFalse();
    }

    [Test]
    public async Task Update_WhenCategoryDoesNotExist_ReturnsNull()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(99))
                 .ReturnsAsync((Category?)null);

        var dto = new UpdateCategoryDto { Name = "X", IsActive = true };

        // Act
        var result = await _service.UpdateAsync(99, dto);

        // Assert
        result.Should().BeNull();
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Test]
    public async Task Delete_WhenCategoryExists_ReturnsTrueAndCallsRepo()
    {
        // Arrange
        var category = new Category { CategoryId = 1, Name = "Electronics" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
        _mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Category>()))
                 .Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync())
                 .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        result.Should().BeTrue();
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Once());
    }

    [Test]
    public async Task Delete_WhenCategoryDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(99))
                 .ReturnsAsync((Category?)null);

        // Act
        var result = await _service.DeleteAsync(99);

        // Assert
        result.Should().BeFalse();

        // Verify DeleteAsync was never called
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Never());
    }
}

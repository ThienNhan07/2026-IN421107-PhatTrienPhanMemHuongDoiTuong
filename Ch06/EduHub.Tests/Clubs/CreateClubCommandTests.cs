using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;
 
namespace EduHub.Tests.Clubs;
 
public class CreateClubCommandTests
{
    private readonly Mock<IClubRepository> _repo = new();
 
    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        // Arrange
        var handler = new CreateClubCommandHandler(_repo.Object);
 
        // Act
        var club = await handler.HandleAsync(new CreateClubCommand("  CLB Lập trình  ", "mô tả"));
 
        // Assert: tên đã cắt khoảng trắng thừa, kho giả được gọi AddAsync đúng 1 lần
        club.Name.Should().Be("CLB Lập trình");
        club.Description.Should().Be("mô tả");
        _repo.Verify(r => r.AddAsync(club, default), Times.Once);
    }
 
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string name)
    {
        // Arrange
        var handler = new CreateClubCommandHandler(_repo.Object);
 
        // Act
        var act = () => handler.HandleAsync(new CreateClubCommand(name, null));
 
        // Assert: báo lỗi và KHÔNG được lưu gì
        await act.Should().ThrowAsync<ValidationException>();
        _repo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
 
    [Fact]
    public async Task CreateClub_WhenDescriptionNull_UsesEmptyDescription()
    {
        var handler = new CreateClubCommandHandler(_repo.Object);
 
        var club = await handler.HandleAsync(new CreateClubCommand("CLB AI", null));
 
        club.Description.Should().BeEmpty();
        _repo.Verify(r => r.AddAsync(club, default), Times.Once);
    }
}

using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;
 
namespace EduHub.Tests.Events;
 
public class CreateEventCommandTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IClubRepository> _clubs = new();
 
    private CreateEventCommandHandler Handler() => new(_events.Object, _clubs.Object);
 
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        // Arrange: kho CLB giả trả về đúng CLB này
        var club = Club.Create("A");
        _clubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
 
        // Act
        var ev = await Handler().HandleAsync(new CreateEventCommand(club.Id, "Workshop", 50, DateTime.UtcNow));
 
        // Assert
        ev.Name.Should().Be("Workshop");
        ev.Capacity.Should().Be(50);
        ev.ClubId.Should().Be(club.Id);
        _events.Verify(e => e.AddAsync(ev, default), Times.Once);
    }
 
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException(int capacity)
    {
        var club = Club.Create("A");
        _clubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
 
        var act = () => Handler().HandleAsync(new CreateEventCommand(club.Id, "Workshop", capacity, DateTime.UtcNow));
 
        await act.Should().ThrowAsync<ArgumentException>();
        _events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
 
    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        _clubs.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Club?)null);
 
        var act = () => Handler().HandleAsync(new CreateEventCommand(Guid.NewGuid(), "X", 10, DateTime.UtcNow));
 
        await act.Should().ThrowAsync<KeyNotFoundException>();
        _events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
 
    [Fact]
    public async Task CreateEvent_WhenNameEmpty_ThrowsArgumentException()
    {
        var club = Club.Create("A");
        _clubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
 
        var act = () => Handler().HandleAsync(new CreateEventCommand(club.Id, "  ", 10, DateTime.UtcNow));
 
        await act.Should().ThrowAsync<ArgumentException>();
    }
}

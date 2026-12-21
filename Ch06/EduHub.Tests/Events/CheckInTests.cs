using EduHub.Domain.Entities;
using FluentAssertions;
 
namespace EduHub.Tests.Events;
 
public class CheckInTests
{
    // Đồng hồ cố định để kết quả luôn giống nhau, không phụ thuộc giờ máy
    private static readonly DateTime Now = new(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc);
 
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
 
        // Act
        checkIn.Verify(Now);
 
        // Assert
        checkIn.IsVerified.Should().BeTrue();
        checkIn.CheckedInAt.Should().Be(Now);
    }
 
    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        checkIn.Verify(Now);
 
        var act = () => checkIn.Verify(Now.AddMinutes(1));
 
        act.Should().Throw<InvalidOperationException>();
        checkIn.CheckedInAt.Should().Be(Now);   // thời điểm điểm danh đầu tiên không bị ghi đè
    }
 
    [Fact]
    public void CreateForRegistration_NewCheckIn_IsNotVerified()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
 
        checkIn.IsVerified.Should().BeFalse();
        checkIn.CheckedInAt.Should().BeNull();
    }
}

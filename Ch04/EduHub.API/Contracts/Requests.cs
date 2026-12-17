using System.ComponentModel.DataAnnotations;
using EduHub.API.Validation;

namespace EduHub.API.Contracts;

// Request DTO. [ApiController] tự trả 400 (ValidationProblemDetails) khi dữ liệu không hợp lệ.
public class CreateEventRequest
{
    // CreateEventRequest
[Required(ErrorMessage = "Tên sự kiện không được để trống.")]
[StringLength(200)]

    public string Name { get; init; } = string.Empty;
    [FutureDate]
    [StringLength(2000)]
    public string? Description { get; init; }

    [Required]
    public Guid ClubId { get; init; }

    [StringLength(200)]
    public string? Location { get; init; }

    // TODO [Nhiệm vụ 3] Thêm [FutureDate] (đã có sẵn trong EduHub.API/Validation)
    public DateTime StartTime { get; init; }

    [Range(1, 10000, ErrorMessage = "Capacity phải lớn hơn 0.")]
    public int Capacity { get; init; }
}

public class UpdateEventRequest
{
    // CreateEventRequest
[Required(ErrorMessage = "Tên sự kiện không được để trống.")]
[StringLength(200)]

    public string Name { get; init; } = string.Empty;
    [FutureDate]
    [StringLength(2000)]
    public string? Description { get; init; }

    [StringLength(200)]
    public string? Location { get; init; }

    public DateTime StartTime { get; init; }
    [Range(1, 10000, ErrorMessage = "Capacity phải lớn hơn 0.")]
    public int Capacity { get; init; }
}

public class SaveClubRequest
{
    [Required(ErrorMessage = "Tên câu lạc bộ không được để trống.")]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; init; }
}

public class RegisterRequest
{
    [Required]
    public Guid MemberId { get; init; }
}

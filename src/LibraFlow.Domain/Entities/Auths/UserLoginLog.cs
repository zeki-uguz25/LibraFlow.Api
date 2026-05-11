using LibraFlow.Domain.Entities.Users;

namespace LibraFlow.Domain.Entities.Auths;

public class UserLoginLog
{
    public Guid Id { get; set; }
    public int? UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? FailureReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime LoginAtUtc { get; set; }

    public User? User { get; set; }
}

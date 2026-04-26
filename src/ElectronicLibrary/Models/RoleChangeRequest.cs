namespace ElectronicLibrary.Models;

public sealed class RoleChangeRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public UserRole RequestedRole { get; set; } = UserRole.Writer;
    public RoleChangeRequestStatus Status { get; set; } = RoleChangeRequestStatus.Pending;
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAtUtc { get; set; }
    public int? ReviewedByUserId { get; set; }
    public User? ReviewedByUser { get; set; }
}

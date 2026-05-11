namespace LibraFlow.Domain.Entities.Auths;

public class GroupPermission
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;

    public Group Group { get; set; } = null!;
}

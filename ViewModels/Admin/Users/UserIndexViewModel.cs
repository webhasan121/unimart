namespace Unimart.ViewModels.Admin.Users;

public class UserIndexViewModel
{
    public IReadOnlyList<UserListItemViewModel> Users { get; set; } = [];
    public int TotalUsers => Users.Count;
    public int ActiveUsers => Users.Count(user => user.IsActive);
    public int SuspendedUsers => Users.Count(user => !user.IsActive);
    public int NewUsers => Users.Count(user => user.CreatedAtUtc >= DateTime.UtcNow.AddDays(-30));
    public int ActiveRate => TotalUsers == 0 ? 0 : (int)Math.Round(ActiveUsers * 100m / TotalUsers);
}

public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string RoleSummary { get; set; } = "No role";

    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

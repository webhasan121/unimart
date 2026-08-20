namespace Unimart.Security;

public static class PermissionConstants
{
    public const string ClaimType = "Permission";

    public const string ManageProducts = "ManageProducts";
    public const string ManageOrders = "ManageOrders";
    public const string ManageUsers = "ManageUsers";
    public const string ManageCoupons = "ManageCoupons";
    public const string ViewReports = "ViewReports";
    public const string ManageSettings = "ManageSettings";

    public static readonly IReadOnlyList<PermissionDefinition> All =
    [
        new(ManageProducts, "Manage products"),
        new(ManageOrders, "Manage orders"),
        new(ManageUsers, "Manage users"),
        new(ManageCoupons, "Manage coupons"),
        new(ViewReports, "View reports"),
        new(ManageSettings, "Manage settings")
    ];
}

public sealed record PermissionDefinition(string Value, string Label);

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Unimart.Security;

namespace Unimart.Infrastructure;

public class AdminAuthorizeConvention : IControllerModelConvention
{
    private static readonly Dictionary<string, string> ControllerPolicies = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Attributes"] = PermissionConstants.ManageProducts,
        ["Brands"] = PermissionConstants.ManageProducts,
        ["Categories"] = PermissionConstants.ManageProducts,
        ["Products"] = PermissionConstants.ManageProducts,
        ["Media"] = PermissionConstants.ManageProducts,
        ["Reviews"] = PermissionConstants.ManageProducts,
        ["Coupons"] = PermissionConstants.ManageCoupons,
        ["Orders"] = PermissionConstants.ManageOrders,
        ["Support"] = PermissionConstants.ManageOrders,
        ["Customers"] = PermissionConstants.ManageUsers,
        ["Roles"] = PermissionConstants.ManageUsers,
        ["Users"] = PermissionConstants.ManageUsers,
        ["Permissions"] = PermissionConstants.ManageSettings,
        ["Payments"] = PermissionConstants.ManageSettings,
        ["Settings"] = PermissionConstants.ManageSettings,
        ["Shipping"] = PermissionConstants.ManageSettings,
        ["Tax"] = PermissionConstants.ManageSettings,
        ["Translation"] = PermissionConstants.ManageSettings,
        ["Currency"] = PermissionConstants.ManageSettings,
        ["Notifications"] = PermissionConstants.ManageSettings,
        ["Reports"] = PermissionConstants.ViewReports
    };

    public void Apply(ControllerModel controller)
    {
        if (controller.ControllerType.Namespace?.StartsWith("Unimart.Controllers.Admin", StringComparison.Ordinal) != true)
        {
            return;
        }

        var policyBuilder = new AuthorizationPolicyBuilder().RequireAuthenticatedUser();
        if (ControllerPolicies.TryGetValue(controller.ControllerName, out var permission))
        {
            policyBuilder.RequireClaim(PermissionConstants.ClaimType, permission);
        }

        controller.Filters.Add(new AuthorizeFilter(policyBuilder.Build()));
    }
}

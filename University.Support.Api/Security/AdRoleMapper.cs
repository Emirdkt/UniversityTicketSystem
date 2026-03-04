using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace University.Support.Api.Security;

public class AdGroupOptions
{
    public string Admin { get; set; } = "UNIVERSITY_IT_ADMIN";
    public string Staff { get; set; } = "UNIVERSITY_IT_STAFF";
    public string Academic { get; set; } = "UNIVERSITY_ACADEMIC";
}

public interface IAdRoleMapper
{
    string ResolveRole(ClaimsPrincipal user);
}

public class AdRoleMapper : IAdRoleMapper
{
    private readonly AdGroupOptions _opts;

    public AdRoleMapper(IOptions<AdGroupOptions> options)
    {
        _opts = options.Value;
    }

    public string ResolveRole(ClaimsPrincipal user)
    {
        if (user.IsInRole(_opts.Admin)) return AppRoles.Admin;
        if (user.IsInRole(_opts.Staff)) return AppRoles.Staff;
        return AppRoles.Academic;
    }
}

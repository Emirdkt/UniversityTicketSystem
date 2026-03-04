namespace University.Support.Api.Security;

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string StaffOrAdmin = "StaffOrAdmin";
    public const string AcademicOrAbove = "AcademicOrAbove";
}

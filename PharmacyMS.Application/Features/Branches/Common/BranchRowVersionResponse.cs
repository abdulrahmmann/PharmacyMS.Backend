namespace PharmacyMS.Application.Features.Branches.Common
{
    public sealed record BranchRowVersionResponse(int Id, byte[]? RowVersion);
}

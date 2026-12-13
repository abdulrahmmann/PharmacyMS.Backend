using MessagePack;

namespace PharmacyMS.Application.Features.Medicines.Common
{
    [MessagePackObject]
    public sealed record MedicineLookupCacheDto(
        [property: Key(0)] int Id,
        [property: Key(1)] string Name,
        [property: Key(2)] string Sku,
        [property: Key(3)] bool IsActive
    );
}

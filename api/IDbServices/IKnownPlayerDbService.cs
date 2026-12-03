using api.DbModels;

namespace api.IDbServices;

public interface IKnownPlayerDbService
{
    Task<KnownPlayer?> GetRandomKnownPlayerAsync(CancellationToken cancellationToken);
}

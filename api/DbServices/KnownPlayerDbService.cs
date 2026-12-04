using api.Data;
using api.DbModels;
using api.IDbServices;
using Microsoft.EntityFrameworkCore;

namespace api.DbServices;

public class KnownPlayerDbService : IKnownPlayerDbService
{
    private readonly AppDbContext _dbContext;

    public KnownPlayerDbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<KnownPlayer?> GetRandomKnownPlayerAsync(CancellationToken cancellationToken) =>
        _dbContext.knownPlayers
            .AsNoTracking()
            .OrderBy(_ => EF.Functions.Random())
            .FirstOrDefaultAsync(cancellationToken);
}

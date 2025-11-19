using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Attributes;
using Bernhoeft.GRT.Core.EntityFramework.Infra;
using Bernhoeft.GRT.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bernhoeft.GRT.ContractWeb.Infra.Persistence.SqlServer.ContractStore.Repositories
{
    [InjectService(Interface: typeof(IAvisoRepository))]
    public class AvisoRepository : Repository<AvisoEntity>, IAvisoRepository
    {
        public AvisoRepository(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        public Task<List<AvisoEntity>> ObterTodosAvisosAsync(TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking ? Set.AsNoTrackingWithIdentityResolution() : Set;
            return query.Where(x => x.Ativo).ToListAsync(cancellationToken);
        }

        public Task<AvisoEntity> ObterAvisoPorIdAsync(int id, TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking ? Set.AsNoTrackingWithIdentityResolution() : Set;

            return query.Where(x => x.Id == id && x.Ativo).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> DesativarPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await Set.Where(x => x.Id == id)
                                  .ExecuteUpdateAsync(s => s.SetProperty(x => x.Ativo, false), cancellationToken);
            if (result > 0)
                return true;

            return false;
        }

        public Task CriarAviso(AvisoEntity entity, CancellationToken cancellationToken = default)
        {
            Set.Add(entity);

            return Db.SaveChangesAsync(cancellationToken);
        }

        public Task SalvarModificacoesAsync(CancellationToken cancellationToken = default)
        {
            return Db.SaveChangesAsync(cancellationToken);
        }
    }
}
using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;

namespace Products.APP.Features.Stores
{
    public class StoreRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class StoreRemoveHandler : DbService<Store>,
        IRequestHandler<StoreRemoveRequest, CommandResponse>
    {
        public StoreRemoveHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(StoreRemoveRequest request,
            CancellationToken cancellationToken)
        {
            var storeEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (storeEntity is null)
                return Error("Store not found!");

            await DbRemoveAsync(storeEntity, cancellationToken);

            return Success(storeEntity.Id,
                $"{storeEntity.Name} store deleted successfully.");
        }
    }
}

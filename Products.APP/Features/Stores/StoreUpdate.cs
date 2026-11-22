using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Products.APP.Domain;

namespace Products.APP.Features.Stores
{
    public class StoreUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(200)]
        public string Name { get; set; }

        public bool IsVirtual { get; set; }
    }

    public class StoreUpdateHandler : DbService<Store>,
        IRequestHandler<StoreUpdateRequest, CommandResponse>
    {
        public StoreUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(StoreUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(storeEntity => storeEntity.Id != request.Id &&
                    storeEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error($"{request.Name} store exists!");

            var storeEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (storeEntity is null)
                return Error("Store not found!");

            storeEntity.Name = request.Name.Trim();
            storeEntity.IsVirtual = request.IsVirtual;
            await DbUpdateAsync(storeEntity, cancellationToken);

            return Success(storeEntity.Id,
                $"{storeEntity.Name} store updated successfully.");
        }
    }
}

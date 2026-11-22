using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Products.APP.Domain;

namespace Products.APP.Features.Stores
{
    public class StoreAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(200)]
        public string Name { get; set; }

        public bool IsVirtual { get; set; }
    }

    public class StoreAddHandler : DbService<Store>,
        IRequestHandler<StoreAddRequest, CommandResponse>
    {
        public StoreAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(StoreAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(storeEntity =>
                    storeEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error(request.Name + " store exists!");

            var storeEntity = new Store
            {
                Name = request.Name.Trim(),
                IsVirtual = request.IsVirtual
            };
            await DbAddAsync(storeEntity, cancellationToken);

            return Success(storeEntity.Id, storeEntity.Name +
                " store created successfully.");
        }
    }
}

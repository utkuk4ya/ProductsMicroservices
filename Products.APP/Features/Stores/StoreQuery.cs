using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;

namespace Products.APP.Features.Stores
{
    public class StoreQueryRequest : Record,
        IRequest<IQueryable<StoreQueryResponse>>
    {
    }

    public class StoreQueryResponse : Record
    {
        public string Name { get; set; }

        public bool IsVirtual { get; set; }

        public string IsVirtualR { get; set; }
    }

    public class StoreQueryHandler : DbService<Store>,
        IRequestHandler<StoreQueryRequest, IQueryable<StoreQueryResponse>>
    {
        public StoreQueryHandler(DbContext db) : base(db)
        {
        }

        public Task<IQueryable<StoreQueryResponse>> Handle(
            StoreQueryRequest request, CancellationToken cancellationToken)
        {
            var query =
                DbQuery()
                .Select(storeEntity => new StoreQueryResponse()
                {
                    Id = storeEntity.Id,
                    Name = storeEntity.Name,
                    IsVirtual = storeEntity.IsVirtual,
                    IsVirtualR = storeEntity.IsVirtual ? "Yes" : "No"
                });

            return Task.FromResult(query);
        }
    }
}

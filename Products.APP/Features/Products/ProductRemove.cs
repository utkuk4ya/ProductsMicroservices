using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;

namespace Products.APP.Features.Products
{
    public class ProductRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class ProductRemoveHandler : DbService<Product>,
        IRequestHandler<ProductRemoveRequest, CommandResponse>
    {
        public ProductRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Product> DbQuery()
        {
            return base.DbQuery().Include(p => p.ProductStores);
        }

        public async Task<CommandResponse> Handle(ProductRemoveRequest request,
            CancellationToken cancellationToken)
        {
            var productEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (productEntity is null)
                return Error("Product not found!");

            DbRemove(productEntity.ProductStores);

            await DbRemoveAsync(productEntity, cancellationToken);

            return Success(productEntity.Id, "Product deleted successfully.");
        }
    }
}

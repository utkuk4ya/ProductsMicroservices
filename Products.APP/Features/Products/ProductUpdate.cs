using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Products.APP.Features.Products
{
    public class ProductUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(150)]
        public string Name { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal? UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int? StockAmount { get; set; }

        public DateTime? ExpirationDate { get; set; }

        [Required]
        public int? CategoryId { get; set; }

        [Required]
        public List<int> StoreIds { get; set; }
    }

    public class ProductUpdateHandler : DbService<Product>,
        IRequestHandler<ProductUpdateRequest, CommandResponse>
    {
        public ProductUpdateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Product> DbQuery()
        {
            return base.DbQuery().Include(p => p.ProductStores);
        }

        public async Task<CommandResponse> Handle(ProductUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(p => p.Id != request.Id &&
                p.Name == request.Name.Trim(), cancellationToken))
                return Error("Product with the same name exists!");

            var productEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (productEntity is null)
                return Error("Product not found!");

            if (request.StoreIds is not null)
                DbRemove(productEntity.ProductStores);

            productEntity.Name = request.Name.Trim();
            productEntity.UnitPrice = request.UnitPrice ?? 0;
            productEntity.StockAmount = request.StockAmount;
            productEntity.ExpirationDate = request.ExpirationDate;
            productEntity.CategoryId = request.CategoryId ?? 0;
            productEntity.StoreIds = request.StoreIds;
            await DbUpdateAsync(productEntity, cancellationToken);

            return Success(productEntity.Id, "Product updated successfully!");
        }
    }
}

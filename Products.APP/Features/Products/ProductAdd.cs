using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Products.APP.Features.Products
{
    public class ProductAddRequest : Record, IRequest<CommandResponse>
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(150, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [Range(0, double.MaxValue, ErrorMessage = "{0} must be between {1} and {2}!")]
        public decimal? UnitPrice { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "{0} must be between {1} and {2}!")]
        public int? StockAmount { get; set; }

        public DateTime? ExpirationDate { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "At least one store is required!")]
        public List<int> StoreIds { get; set; }
    }

    public class ProductAddHandler : DbService<Product>,
        IRequestHandler<ProductAddRequest, CommandResponse>
    {
        public ProductAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(
            ProductAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(p =>
                p.Name == request.Name.Trim(), cancellationToken
            ))
                return Error("Product with the same name exists!");

            var productEntity = new Product
            {
                Name = request.Name.Trim(),
                UnitPrice = request.UnitPrice ?? 0,
                StockAmount = request.StockAmount,
                ExpirationDate = request.ExpirationDate,
                CategoryId = request.CategoryId ?? 0,
                StoreIds = request.StoreIds
            };
            await DbAddAsync(productEntity, cancellationToken);

            return Success(productEntity.Id, "Product created successfully.");
        }
    }
}

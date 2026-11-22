using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;
using Products.APP.Features.Categories;
using Products.APP.Features.Stores;

namespace Products.APP.Features.Products
{
    public class ProductQueryRequest : Record,
        IRequest<IQueryable<ProductQueryResponse>>
    {
    }

    public class ProductQueryResponse : Record
    {
        public string Name { get; set; }

        public decimal UnitPrice { get; set; }

        public int? StockAmount { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public int CategoryId { get; set; }

        public string UnitPriceR { get; set; }

        public string StockAmountR { get; set; }

        public string ExpirationDateR { get; set; }

        public string CategoryTitleR { get; set; }

        public CategoryQueryResponse CategoryR { get; set; }

        public string StoreNamesR { get; set; }

        public List<StoreQueryResponse> StoresR { get; set; }
    }

    public class ProductQueryHandler : DbService<Product>,
        IRequestHandler<ProductQueryRequest,
            IQueryable<ProductQueryResponse>>
    {
        public ProductQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Product> DbQuery()
        {
            return base.DbQuery()
                .Include(p => p.Category)
                .Include(p => p.ProductStores)
                .ThenInclude(ps => ps.Store)
                .OrderBy(p => p.Name);
        }

        public Task<IQueryable<ProductQueryResponse>> Handle(
            ProductQueryRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(
                DbQuery().Select(p => new ProductQueryResponse
            {
                Id = p.Id,
                Name = p.Name,
                UnitPrice = p.UnitPrice,
                StockAmount = p.StockAmount,
                ExpirationDate = p.ExpirationDate,
                CategoryId = p.CategoryId,
                CategoryTitleR = p.Category.Title,
                CategoryR = new CategoryQueryResponse
                {
                    Id = p.Category.Id,
                    Title = p.Category.Title,
                    Description = p.Category.Description
                },
                StoreNamesR = string.Join(", ", p.ProductStores
                     .OrderBy(ps => ps.Store.Name)
                     .Select(ps => ps.Store.Name)),
                StoresR = p.ProductStores.OrderBy(ps => ps.Store.Name)
                     .Select(ps => new StoreQueryResponse
                     {
                         Id = ps.Store.Id,
                         Name = ps.Store.Name,
                         IsVirtual = ps.Store.IsVirtual,
                         IsVirtualR = ps.Store.IsVirtual ? "Yes" : "No"
                     }).ToList(),
                UnitPriceR = p.UnitPrice.ToString("C2"),
                StockAmountR = p.StockAmount.HasValue ?
                     p.StockAmount.Value.ToString() :
                     string.Empty,
                ExpirationDateR = p.ExpirationDate.HasValue ?
                     p.ExpirationDate.Value.ToShortDateString() :
                     string.Empty
            }));
        }
    }
}

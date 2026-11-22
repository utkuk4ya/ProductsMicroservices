using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Products.APP.Domain;
using Products.APP.Features.Products;

namespace Products.APP.Features.Categories
{
    public class CategoryQueryRequest : Record,
        IRequest<IQueryable<CategoryQueryResponse>>
    {
    }

    public class CategoryQueryResponse : Record
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string ProductNamesR { get; set; }

        public int ProductCountR { get; set; }

        public List<ProductQueryResponse> ProductsR { get; set; }
    }

    public class CategoryQueryHandler : DbService<Category>,
        IRequestHandler<CategoryQueryRequest, IQueryable<CategoryQueryResponse>>
    {
        public CategoryQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Category> DbQuery()
        {
            return base.DbQuery()
                .Include(c => c.Products)
                .OrderBy(c => c.Title);
        }

        public Task<IQueryable<CategoryQueryResponse>> Handle(
            CategoryQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(c => new CategoryQueryResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                ProductNamesR = string.Join(", ", c.Products.Select(p => p.Name)),
                ProductCountR = c.Products.Count,
                ProductsR = c.Products.Select(p => new ProductQueryResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    UnitPrice = p.UnitPrice,
                    StockAmount = p.StockAmount,
                    ExpirationDate = p.ExpirationDate,
                    CategoryId = p.CategoryId
                }).ToList()
            });

            return Task.FromResult(query);
        }
    }
}

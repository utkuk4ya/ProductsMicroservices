using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Products.APP.Domain;

namespace Products.APP.Features.Categories
{
    public class CategoryAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }
    }

    public class CategoryAddHandler : DbService<Category>,
        IRequestHandler<CategoryAddRequest, CommandResponse>
    {
        public CategoryAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(CategoryAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(categoryEntity =>
                    categoryEntity.Title == request.Title.Trim(),
                        cancellationToken))
                return Error("Category with the same title exists!");

            var categoryEntity = new Category
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim()
            };
            await DbAddAsync(categoryEntity, cancellationToken);

            return Success(categoryEntity.Id, "Category created successfully.");
        }
    }
}

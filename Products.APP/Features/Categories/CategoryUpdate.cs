using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Products.APP.Domain;

namespace Products.APP.Features.Categories
{
    public class CategoryUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }
    }

    public class CategoryUpdateHandler : DbService<Category>,
        IRequestHandler<CategoryUpdateRequest, CommandResponse>
    {
        public CategoryUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(CategoryUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(categoryEntity => categoryEntity.Id != request.Id &&
                    categoryEntity.Title == request.Title.Trim(),
                        cancellationToken))
                return Error("Category with the same title exists!");

            var categoryEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (categoryEntity is null)
                return Error("Category not found!");

            categoryEntity.Title = request.Title.Trim();
            categoryEntity.Description = request.Description?.Trim();
            await DbUpdateAsync(categoryEntity, cancellationToken);

            return Success(categoryEntity.Id, "Category updated successfully.");
        }
    }
}

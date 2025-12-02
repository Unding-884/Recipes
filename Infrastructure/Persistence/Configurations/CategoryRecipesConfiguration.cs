using Domain.Entities;
using Domain.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CategoryRecipesConfiguration : IEntityTypeConfiguration<CategoryRecipe>
{
    public void Configure(EntityTypeBuilder<CategoryRecipe> builder)
    {
        builder.HasKey(cr => new { cr.CategoryId, cr.RecipeId });

        builder.Property(x => x.CategoryId)
            .HasConversion(x => x.Value, x => new CategoryId(x));
        
        builder.HasOne(x => x.Category)
            .WithMany(x => x.Recipes)
            .HasForeignKey(x => x.CategoryId)
            .HasConstraintName("fk_category_recipes_categories_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.RecipeId)
            .HasConversion(x => x.Value, x => new RecipeId(x));
        
        builder.HasOne(x => x.Recipe)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.RecipeId)
            .HasConstraintName("fk_category_recipes_recipes_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
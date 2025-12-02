using Domain.Entities;
using Domain.Ids;
using Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configurations;

public class RecipeCommentsConfiguration : IEntityTypeConfiguration<RecipeComment>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<RecipeComment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new RecipeCommentId(x));

        builder.Property(x => x.RecipeId)
            .HasConversion(x => x.Value, x => new RecipeId(x))
            .IsRequired();

        builder.Property(x => x.Content)
            .HasColumnType("varchar(1000)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter());

        //builder.HasOne(x => x.Recipe)
        //    .WithMany(x => x.Comments)
        //    .HasForeignKey(x => x.RecipeId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}

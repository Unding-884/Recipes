using System.Reflection;
using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{


        public DbSet<Category> Categories { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Step> Steps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
            //base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Category>(entity =>
            //{
            //    entity.HasKey(e => e.Id);
            //    entity.Property(e => e.Name).IsRequired();
            //    entity.HasMany(e => e.Recipes)
            //          .WithOne(e => e.Category)
            //          .HasForeignKey(e => e.CategoryId);
            //});

            //modelBuilder.Entity<Recipe>(entity =>
            //{
            //    entity.HasKey(e => e.Id);
            //    entity.Property(e => e.Title).IsRequired();
            //    entity.Property(e => e.Description).IsRequired();
            //    entity.HasMany(e => e.Ingredients)
            //          .WithOne(e => e.Recipe)
            //          .HasForeignKey(e => e.RecipeId);
            //    entity.HasMany(e => e.Steps)
            //          .WithOne(e => e.Recipe)
            //          .HasForeignKey(e => e.RecipeId);
            //});

            //modelBuilder.Entity<Ingredient>(entity =>
            //{
            //    entity.HasKey(e => e.Id);
            //    entity.Property(e => e.Name).IsRequired();
            //    entity.Property(e => e.Quantity).IsRequired();
            //});

            //modelBuilder.Entity<Step>(entity =>
            //{
            //    entity.HasKey(e => e.Id);
            //    entity.Property(e => e.Instruction).IsRequired();
            //});
        }
}

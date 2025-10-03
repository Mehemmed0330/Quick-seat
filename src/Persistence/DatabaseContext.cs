using System.Reflection;
using System.Text.Json;
using AtomCore.EnumToSeeder;
using AutoMapper.Execution;
using Domain;
using Domain.Auth.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class DatabaseContext : DbContext
{

    public DbSet<User> Users { get; set; }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ApplyFilters(modelBuilder);
    }

    void ApplyFilters(ModelBuilder modelBuilder)
    {

    }

    public override int SaveChanges()
    {
        ModifyEntries();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ModifyEntries();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ModifyEntries()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            BaseEntity entity = entry.Entity as BaseEntity;

            if (entry.State == EntityState.Added)
            {
                if (entity is ICreateable createableEntity)
                    createableEntity.CreateDate = DateTime.UtcNow;

                entity.IsDeleted = false;
            }

            if (entry.State == EntityState.Modified)
                if (entry is IUpdateable updateableEntity)
                    updateableEntity.UpdateDate = DateTime.UtcNow;
        }
    }
}
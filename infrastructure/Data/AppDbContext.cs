using Application.Common.Interfaces;
using Data.Configurations;
using Domain.Todos;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
 : DbContext(options) , IAppDbContext
{
    public DbSet<Todo> Todos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoConfiguration).Assembly);
    }

}
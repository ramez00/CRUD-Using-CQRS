using System.Security.Cryptography.X509Certificates;
using Domain.Todos;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace Data.Configurations;

public class TodoConfiguration : IEntityTypeConfiguration<Todo>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Todo> builder)
    {
        builder
            .ToTable("Todos")
            .Property(p => p.Title).IsRequired();
        
       builder.HasKey(x => x.Id);
        
    }
}
using AIEngineeringMentor.Domain.Entities;
using AIEngineeringMentor.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIEngineeringMentor.Infrastructure.Persistence.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects");

            builder
                .HasKey(p => p.Id);

            builder
                .Property(p => p.Id)
                .ValueGeneratedNever();

            builder
                .HasIndex(p => p.OwnerId)
                .IsUnique(false);

            builder
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder
                .Property(p => p.Description)
                .IsRequired();

            builder
                .Property(p => p.Status)
                .HasConversion<int>();

            builder
                .Property(p => p.CreatedAt)
                .IsRequired();

            builder
                .Property(p => p.UpdatedAt)
                .IsRequired();
        }

    }
}

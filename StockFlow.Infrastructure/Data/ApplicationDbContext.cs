using Microsoft.EntityFrameworkCore;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<StockMovement> StockMovements => Set<StockMovement>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CONFIGURACION DE USERS
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).UseIdentityColumn();

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(e => e.UserName).IsUnique();

                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(e => e.Email).IsUnique();

                entity.Property(e => e.PasswordHash)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Role)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // CONFIGURACION DE PRODUCTS
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).UseIdentityColumn();

                entity.Property(e => e.Code)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasIndex(e => e.Code).IsUnique();

                entity.Property(e => e.Name)
                    .HasMaxLength(120)
                    .IsRequired();

                entity.Property(e => e.Description)
                    .HasMaxLength(250);

                entity.Property(e => e.UnitOfMeasure)
                    .HasMaxLength(15)
                    .IsRequired();

                entity.Property(e => e.CurrentStock)
                    .HasPrecision(18, 3)
                    .HasDefaultValue(0m);

                entity.Property(e => e.MinimumStock)
                    .HasPrecision(18, 3)
                    .HasDefaultValue(0m);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime2");
            });

            // CONFIGURACION DE STOCK MOVEMENTS
            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.ToTable("StockMovements");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).UseIdentityColumn();

                entity.Property(e => e.MovementType)
                    .HasConversion(
                        value => value == MovementType.Entry ? "ENTRY" : "EXIT",
                        value => value == "ENTRY"
                            ? MovementType.Entry
                            : MovementType.Exit)
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.Quantity)
                    .HasPrecision(18, 3);

                entity.Property(e => e.StockBefore)
                    .HasPrecision(18, 3);

                entity.Property(e => e.StockAfter)
                    .HasPrecision(18, 3);

                entity.Property(e => e.Description)
                    .HasMaxLength(250);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(e => e.Product)
                    .WithMany()
                    .HasForeignKey(e => e.ProductId)
                    .HasConstraintName("FK_StockMovements_Products")
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.StockMovements)
                    .HasForeignKey(e => e.UserId)
                    .HasConstraintName("FK_StockMovements_Users")
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.ProductId, e.CreatedAt })
                    .HasDatabaseName("IX_StockMovements_Product_Date");

                entity.HasIndex(e => new { e.UserId, e.CreatedAt })
                    .HasDatabaseName("IX_StockMovements_User_Date");
            });
        }
    }
}

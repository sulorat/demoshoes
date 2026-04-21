using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demoShoes.Models;

public partial class DemoShoesContext : DbContext
{
    public DemoShoesContext()
    {
    }

    public DemoShoesContext(DbContextOptions<DemoShoesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Database = demoShoes; Username = postgres; Host = localhost; Password = 12312311Da; Port = 5432");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders", "demoShoes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ArticulId).HasColumnName("articul_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Customer).HasColumnName("customer");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.PlaceId).HasColumnName("place_id");
            entity.Property(e => e.Status)
                .HasMaxLength(32)
                .HasColumnName("status");

            entity.HasOne(d => d.Articul).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ArticulId)
                .HasConstraintName("orders_articul_id_fkey");

            entity.HasOne(d => d.CustomerNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Customer)
                .HasConstraintName("orders_customer_fkey");

            entity.HasOne(d => d.Place).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PlaceId)
                .HasConstraintName("orders_place_id_fkey");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("places_pkey");

            entity.ToTable("places", "demoShoes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coty)
                .HasMaxLength(64)
                .HasColumnName("coty");
            entity.Property(e => e.House).HasColumnName("house");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Street)
                .HasMaxLength(64)
                .HasColumnName("street");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles", "demoShoes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovar_pkey");

            entity.ToTable("tovar", "demoShoes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articul)
                .HasMaxLength(64)
                .HasColumnName("articul");
            entity.Property(e => e.Category)
                .HasMaxLength(64)
                .HasColumnName("category");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Description)
                .HasMaxLength(256)
                .HasColumnName("description");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(64)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .HasColumnName("name");
            entity.Property(e => e.Photopath).HasColumnName("photopath");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Provider)
                .HasMaxLength(64)
                .HasColumnName("provider");
            entity.Property(e => e.Unit)
                .HasMaxLength(32)
                .HasColumnName("unit");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users", "demoShoes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(128)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(64)
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

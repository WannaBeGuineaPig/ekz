using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WpfApp1.Models;

public partial class EkzContext : DbContext
{
    public EkzContext()
    {
    }

    public EkzContext(DbContextOptions<EkzContext> options)
        : base(options)
    {
    }

    public static EkzContext _context { get; set; }
    public static EkzContext Context
    {
        get
        {
            if (_context == null)
                _context = new EkzContext();
            return _context;
        }
    }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<ItemCategory> ItemCategories { get; set; }

    public virtual DbSet<ItemManafacture> ItemManafactures { get; set; }

    public virtual DbSet<ItemSupplier> ItemSuppliers { get; set; }

    public virtual DbSet<ItemType> ItemTypes { get; set; }

    public virtual DbSet<PickUpPoint> PickUpPoints { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=ekz", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.44-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("item");

            entity.HasIndex(e => e.IdCategory, "id_category_idx");

            entity.HasIndex(e => e.IdManafacturer, "id_manafacturer_idx");

            entity.HasIndex(e => e.IdSupplier, "id_supplier_idx");

            entity.HasIndex(e => e.IdTypeItem, "id_type_idx");

            entity.HasIndex(e => e.IdUnitOfMeasuremnt, "id_unit_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountInStorage)
                .HasPrecision(6)
                .HasColumnName("amount_in_storage");
            entity.Property(e => e.Articul)
                .HasMaxLength(6)
                .HasColumnName("articul");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Discount)
                .HasPrecision(2)
                .HasColumnName("discount");
            entity.Property(e => e.IdCategory).HasColumnName("id_category");
            entity.Property(e => e.IdManafacturer).HasColumnName("id_manafacturer");
            entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
            entity.Property(e => e.IdTypeItem).HasColumnName("id_type_item");
            entity.Property(e => e.IdUnitOfMeasuremnt).HasColumnName("id_unit_of_measuremnt");
            entity.Property(e => e.Image)
                .HasColumnType("text")
                .HasColumnName("image");
            entity.Property(e => e.Price)
                .HasPrecision(8, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_category_fk");

            entity.HasOne(d => d.IdManafacturerNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.IdManafacturer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_manafacturer_fk");

            entity.HasOne(d => d.IdSupplierNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.IdSupplier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_supplier_fk");

            entity.HasOne(d => d.IdTypeItemNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.IdTypeItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_type_fk");

            entity.HasOne(d => d.IdUnitOfMeasuremntNavigation).WithMany(p => p.Items)
                .HasForeignKey(d => d.IdUnitOfMeasuremnt)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_unit_fk");
        });

        modelBuilder.Entity<ItemCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("item_categories");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(90)
                .HasColumnName("category");
        });

        modelBuilder.Entity<ItemManafacture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("item_manafactures");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Manafacturer)
                .HasMaxLength(90)
                .HasColumnName("manafacturer");
        });

        modelBuilder.Entity<ItemSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("item_suppliers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Supplier)
                .HasMaxLength(90)
                .HasColumnName("supplier");
        });

        modelBuilder.Entity<ItemType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("item_types");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Type)
                .HasMaxLength(90)
                .HasColumnName("type");
        });

        modelBuilder.Entity<PickUpPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("pick_up_point");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.City)
                .HasMaxLength(90)
                .HasColumnName("city");
            entity.Property(e => e.Index)
                .HasPrecision(6)
                .HasColumnName("index");
            entity.Property(e => e.NumberStreet)
                .HasPrecision(2)
                .HasColumnName("number_street");
            entity.Property(e => e.Street)
                .HasMaxLength(90)
                .HasColumnName("street");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("role");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Role1)
                .HasMaxLength(90)
                .HasColumnName("role");
        });

        modelBuilder.Entity<UnitOfMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("unit_of_measurement");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UnitOfMeasure)
                .HasMaxLength(90)
                .HasColumnName("unit_of_measure");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.IdRole, "id_role_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FirstName)
                .HasMaxLength(90)
                .HasColumnName("first_name");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.LastName)
                .HasMaxLength(90)
                .HasColumnName("last_name");
            entity.Property(e => e.Mail)
                .HasMaxLength(200)
                .HasColumnName("mail");
            entity.Property(e => e.MidleName)
                .HasMaxLength(90)
                .HasColumnName("midle_name");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

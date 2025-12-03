using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VeryPrettie.Models.Entities;

public partial class VeryPrettieContext : DbContext
{
    public VeryPrettieContext()
    {
    }

    public VeryPrettieContext(DbContextOptions<VeryPrettieContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Parameter> Parameters { get; set; }

    public virtual DbSet<ParameterGroup> ParameterGroups { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<SlideCarousel> SlideCarousels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=NGUYENDTT-AGG\\SQLEXPRESS;Initial Catalog=VeryPrettie;User ID=sa; Password=123456; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.ToTable("MENU");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CanDelete).HasColumnName("CAN_DELETE");
            entity.Property(e => e.Icon)
                .HasMaxLength(150)
                .HasColumnName("ICON");
            entity.Property(e => e.IsVisible).HasColumnName("IS_VISIBLE");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME");
            entity.Property(e => e.ParentId).HasColumnName("PARENT_ID");
            entity.Property(e => e.Sorting).HasColumnName("SORTING");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("STATUS");
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<Parameter>(entity =>
        {
            entity.ToTable("PARAMETER");

            entity.HasIndex(e => e.Code, "UK_CODE_PARAMETER").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.Content)
                .HasColumnType("ntext")
                .HasColumnName("CONTENT");
            entity.Property(e => e.IsVisible).HasColumnName("IS_VISIBLE");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("NAME");
            entity.Property(e => e.ParamGroupId).HasColumnName("PARAM_GROUP_ID");
            entity.Property(e => e.Sorting).HasColumnName("SORTING");

            entity.HasOne(d => d.ParamGroup).WithMany(p => p.Parameters)
                .HasForeignKey(d => d.ParamGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PARAMETER_GROUP_PARAMETER");
        });

        modelBuilder.Entity<ParameterGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GROUP_PARAMETER");

            entity.ToTable("PARAMETER_GROUP");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.IsVisible).HasColumnName("IS_VISIBLE");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("PRODUCT");

            entity.HasIndex(e => e.Code, "UK_PRODUCT_CODE").IsUnique();

            entity.HasIndex(e => e.Slug, "UK_PRODUCT_SLUG").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.Content)
                .HasColumnType("ntext")
                .HasColumnName("CONTENT");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("date")
                .HasColumnName("CREATED_DATE");
            entity.Property(e => e.Discount).HasColumnName("DISCOUNT");
            entity.Property(e => e.Introduce)
                .HasMaxLength(500)
                .HasColumnName("INTRODUCE");
            entity.Property(e => e.IsVisible).HasColumnName("IS_VISIBLE");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME");
            entity.Property(e => e.Price).HasColumnName("PRICE");
            entity.Property(e => e.PromotionEnd)
                .HasColumnType("date")
                .HasColumnName("PROMOTION_END");
            entity.Property(e => e.Quantity).HasColumnName("QUANTITY");
            entity.Property(e => e.Slug)
                .HasMaxLength(255)
                .HasColumnName("SLUG");
            entity.Property(e => e.ViewCount).HasColumnName("VIEW_COUNT");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRODUCT_PRODUCT_CATEGORY");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ProductCategory");

            entity.ToTable("PRODUCT_CATEGORY");

            entity.HasIndex(e => e.Code, "UK_PRODUCT_CATEGORY_CODE").IsUnique();

            entity.HasIndex(e => e.Slug, "UK_PRODUCT_CATEGORY_SLUG").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.IsVisible).HasColumnName("IS_VISIBLE");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME");
            entity.Property(e => e.Slug)
                .HasMaxLength(255)
                .HasColumnName("SLUG");
            entity.Property(e => e.Sorting).HasColumnName("SORTING");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.ToTable("PRODUCT_IMAGE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Sorting).HasColumnName("SORTING");
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .HasColumnName("URL");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRODUCT_IMAGE_PRODUCT");
        });

        modelBuilder.Entity<SlideCarousel>(entity =>
        {
            entity.ToTable("SLIDE_CAROUSEL");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Content)
                .HasMaxLength(500)
                .HasColumnName("CONTENT");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("FILE_PATH");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME");
            entity.Property(e => e.Sorting).HasColumnName("SORTING");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("STATUS");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("TITLE");
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .HasColumnName("URL");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

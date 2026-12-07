using AppBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace AppBackend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options) { }
    
    public DbSet<ArticleEntity> AricleEntities => Set<ArticleEntity>();
    public DbSet<InputDetail> InputDetails => Set<InputDetail>();
    public DbSet<BudgetLine> BudgetLines => Set<BudgetLine>();
    public DbSet<OutputDetail> OutputDetails => Set<OutputDetail>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Balance> Balances => Set<Balance>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Entity> Entities => Set<Entity>();
    public DbSet<Input> Inputs => Set<Input>();
    public DbSet<Output> Outputs => Set<Output>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ArticleEntity>().ToTable("article_entity");
        modelBuilder.Entity<InputDetail>().ToTable("input_details");
        modelBuilder.Entity<BudgetLine>().ToTable("budget_lines");
        modelBuilder.Entity<OutputDetail>().ToTable("output_details");
        modelBuilder.Entity<Article>().ToTable("articles");
        modelBuilder.Entity<Balance>().ToTable("balances");
        modelBuilder.Entity<Customer>().ToTable("customers");
        modelBuilder.Entity<Entity>().ToTable("entitys");
        modelBuilder.Entity<Input>().ToTable("inputs");
        modelBuilder.Entity<Output>().ToTable("outputs");
        modelBuilder.Entity<Person>().ToTable("people");
        modelBuilder.Entity<Supplier>().ToTable("suppliers");
        modelBuilder.Entity<User>().ToTable("users");

        modelBuilder.Entity<BudgetLine>(entity =>
        {
            entity.Property(p => p.DependsOf).HasColumnName("depends_of");
            
            // Relacion recursiva
            entity.HasOne(e => e.ParentBudgetLine)
                  .WithMany(e => e.SubBudgetLines)
                  .HasForeignKey(e => e.DependsOf)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ArticleEntity>(entity =>
        {
           entity.Property(e => e.ArticleId).HasColumnName("article_id"); 
           entity.Property(e => e.EntityId).HasColumnName("entity_id");
           
           // Restriccion de combinacion
           entity.HasIndex(e => new { e.ArticleId, e.EntityId }).IsUnique();

           // Relacion con Article
           entity.HasOne(e => e.Article)
                 .WithMany(e => e.ArticleEntities)
                 .HasForeignKey(e => e.ArticleId)
                 .OnDelete(DeleteBehavior.Restrict);

            // Relacion con Entity
            entity.HasOne(e => e.Entity)
                  .WithMany(e => e.ArticleEntities)
                  .HasForeignKey(e => e.EntityId)
                  .OnDelete(DeleteBehavior.Restrict); 
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.PersonId).HasColumnName("person_id");

            // Relacion con la tabla Entity
            entity.HasOne(e => e.Entity)
                  .WithMany(e => e.Users)
                  .HasForeignKey(e => e.EntityId)
                  .OnDelete(DeleteBehavior.Restrict);
            
            // Relacion conla tabla People
            entity.HasOne(e => e.Person)
                  .WithOne(e => e.User)
                  .HasForeignKey<User>(u => u.PersonId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.PersonId).HasColumnName("person_id"); 
            entity.Property(e => e.CompanyName).HasColumnName("company_name");

            // Relacion con la tabla People
            entity.HasOne(e => e.Person)
                  .WithOne(e => e.Customer)
                  .HasForeignKey<Customer>(e => e.PersonId)
                  .OnDelete(DeleteBehavior.Restrict); 
        });

        modelBuilder.Entity<Balance>(entity =>
        {
            entity.Property(e => e.InputDetailId).HasColumnName("input_detail_id");

            // Relacion con la tabla Balance
            entity.HasOne(e => e.InputDetail)
                  .WithOne(e => e.Balance)
                  .HasForeignKey<Balance>(e => e.InputDetailId)
                  .OnDelete(DeleteBehavior.Restrict); 
        });

        modelBuilder.Entity<Input>(entity =>
        {
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price")
                                              .HasColumnType("decimal(18,2)");

            // Relacion con la tabla Supplier
            entity.HasOne(e => e.Supplier)
                  .WithMany(e => e.Inputs)
                  .HasForeignKey(e => e.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relacion con la tabla Entity
            entity.HasOne(e => e.Entity)
                  .WithMany(e => e.Inputs)
                  .HasForeignKey(e => e.EntityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InputDetail>(entity =>
        {
            entity.Property(e => e.InputId).HasColumnName("input_id");
            entity.Property(e => e.ArticleEntityId).HasColumnName("article_entity_id");
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price")
                                             .HasColumnType("decimal(18,2)");

            // Relacion con la tabla input
            entity.HasOne(d => d.Input)
                  .WithMany(i => i.InputDetails)
                  .HasForeignKey(d => d.InputId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Relacion con la tabla ArticleEntity
            entity.HasOne(e => e.ArticleEntity)
                  .WithMany(e => e.InputDetails)
                  .HasForeignKey(e => e.ArticleEntityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Output>(entity =>
        {
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price")
                                              .HasColumnType("decimal(18,2)");

            // Relacion con la tabla Customer
            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.Outputs)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relacion con la tabla Entity
            entity.HasOne(e => e.Entity)
                  .WithMany(e => e.Outputs)
                  .HasForeignKey(e => e.EntityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OutputDetail>(entity =>
        {
            entity.Property(e => e.OutputId).HasColumnName("output_id");
            entity.Property(e => e.BalanceId).HasColumnName("balance_id");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");

            // Relacion con la tabla Output
            entity.HasOne(e => e.Output)
                  .WithMany(e => e.OutputDetails)
                  .HasForeignKey(e => e.OutputId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Relacion con la tabla Balance
            entity.HasOne(e => e.Balance)
                  .WithMany(e => e.OutputDetails)
                  .HasForeignKey(e => e.BalanceId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Renombramiento de todas las clases que heredan de BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).Property("Id").HasColumnName("id");
                modelBuilder.Entity(entityType.ClrType).Property("State").HasColumnName("state");
                modelBuilder.Entity(entityType.ClrType).Property("Slug").HasColumnName("slug");
                modelBuilder.Entity(entityType.ClrType).Property("CreatedAt").HasColumnName("created_at");
                modelBuilder.Entity(entityType.ClrType).Property("UpdatedAt").HasColumnName("updated_at");
                modelBuilder.Entity(entityType.ClrType).Property("DeletedAt").HasColumnName("deleted_at");
            }
        }
    }
}
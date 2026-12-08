using Microsoft.EntityFrameworkCore;

namespace SiteBlaz;

public class AppContextCoffe : DbContext
{
    public AppContextCoffe(DbContextOptions<AppContextCoffe> options) : base(options) { }

    public DbSet<Users> Users => Set<Users>();
    public DbSet<Coffees> Coffees => Set<Coffees>();
    public DbSet<Purchases> Purchase => Set<Purchases>();
    public DbSet<PurContents> PurContent => Set<PurContents>();
    public DbSet<Additives> Additives => Set<Additives>();
    public DbSet<AdditiveTypes> AdditiveTypes => Set<AdditiveTypes>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Users>(e =>
        {
            e.ToTable("Users");
            e.Property(x => x.Login).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(254);
            e.Property(x => x.Pass).IsRequired().HasMaxLength(512);
            e.HasIndex(x => x.Login).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<Coffees>(e =>
        {
            e.ToTable("Coffees");
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Price).HasPrecision(12, 2);
            e.Property(x => x.Image).IsRequired().HasMaxLength(300);
            e.HasData(
                new { ID = 1, Name = "Эспрессо", Price = 100m, Image = "images/Espresso.jpg" },
                new { ID = 2, Name = "Американо", Price = 130m, Image = "images/Americano.jpg" },
                new { ID = 3, Name = "Капучино", Price = 180m, Image = "images/Cappuchino.jpg" },
                new { ID = 4, Name = "Латте", Price = 200m, Image = "images/Latte.jpg" });
        });
        modelBuilder.Entity<Purchases>(e =>
        {
            e.ToTable("Purchases");
            e.Property(x => x.Status).IsRequired().HasMaxLength(50);
            e.Property(x => x.QR).IsRequired(false);
            e.HasOne(x => x.User).WithMany(x => x.Purchases)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<PurContents>(e =>
        {
            e.ToTable("PurContents");
            e.Property(x => x.Price).HasPrecision(12, 2);
            e.HasOne(x => x.Purchase).WithMany(x => x.PurContents)
                .HasForeignKey(x => x.PurchaseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Coffee).WithMany(x => x.PurContents)
                .HasForeignKey(x => x.CoffeeId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<AdditiveTypes>(e =>
        {
            e.ToTable("AdditiveTypes");
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Price).HasPrecision(12, 2);
            e.HasData(
                new { ID = 1, Name = "Ванильный сироп", Price = 30m },
                new { ID = 2, Name = "Карамельный сироп", Price = 30m },
                new { ID = 3, Name = "Дополнительный эспрессо", Price = 50m });
        });
        modelBuilder.Entity<Additives>(e =>
        {
            e.ToTable("Additives");
            e.Property(x => x.Price).HasPrecision(12, 2);
            e.HasOne(x => x.PurContent).WithMany(x => x.Additives)
                .HasForeignKey(x => x.PurContentsId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.AdditiveType).WithMany(x => x.Additives)
                .HasForeignKey(x => x.AdditiveTypeId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

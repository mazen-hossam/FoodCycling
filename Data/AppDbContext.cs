using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Food_Cycling.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantDocument> RestaurantDocuments => Set<RestaurantDocument>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<OfferMeal> OfferMeals => Set<OfferMeal>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<Charity> Charities => Set<Charity>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationItem> DonationItems => Set<DonationItem>();
    public DbSet<RecyclingCompany> RecyclingCompanies => Set<RecyclingCompany>();
    public DbSet<RecyclingRequest> RecyclingRequests => Set<RecyclingRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

using Microsoft.EntityFrameworkCore;
using BE;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DAL
{
    public class db : IdentityDbContext<UserApp>
    {
        public db():base(){}
        public db(DbContextOptions<db>options):base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data Source=DESKTOP-KEUBUSS;initial catalog = dbshoping; integrated security = true;");

            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
        public DbSet<Product> Products { set; get; }
        public DbSet<compani> companis { set; get; }
        public DbSet<category> Categories { set; get; }
        public DbSet<Order> Orders { set; get; }
        public DbSet<OrderItem> OrderItems { set; get; }
        public DbSet<product_compani> product_Companis { set; get; }
        public DbSet<Order_Product> Order_Products { set; get; }
    }
}

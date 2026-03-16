//using Microsoft.EntityFrameworkCore;
//using TranspoLink.Modules.Notification.Domain.Entities;

//namespace TranspoLink.Modules.Notification.Infrastructure.EF
//{
//    public class NotificationDbContext : DbContext
//    {
//        public NotificationDbContext(DbContextOptions<NotificationDbContext> options)
//            : base(options) { }

//        public DbSet<NotificationAlert> Notifications { get; set; }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {

//            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationDbContext).Assembly);
//            base.OnModelCreating(modelBuilder);
//        }
//    }
//}


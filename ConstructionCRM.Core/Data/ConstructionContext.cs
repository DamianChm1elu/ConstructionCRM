using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Models;
using System.IO;

namespace ConstructionCRM.Data
{
    public class ConstructionContext : DbContext
    {
        public ConstructionContext() { }

        public ConstructionContext(DbContextOptions<ConstructionContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        
        public DbSet<InstallationTask> InstallationTasks { get; set; }
        public DbSet<WindowItem> WindowItems { get; set; }
        // public DbSet<TaskAttachment> TaskAttachments { get; set; }
        // public DbSet<TaskComment> TaskComments { get; set; }
        
        public DbSet<Schedule> Schedules { get; set; }
        
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ConstructionProject> ConstructionProjects { get; set; }
        
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderWindow> OrderWindows { get; set; }
        public DbSet<OrderDocument> OrderDocuments { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleGPSData> VehicleGPSData { get; set; }
        public DbSet<VehicleMaintenance> VehicleMaintenances { get; set; }
        public DbSet<VehicleUsage> VehicleUsages { get; set; }
        
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportSchedule> ReportSchedules { get; set; }
        public DbSet<DashboardWidget> DashboardWidgets { get; set; }
        
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatParticipant> ChatParticipants { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public DbSet<WorkLog> WorkLogs { get; set; }
        public DbSet<PayrollSettlement> PayrollSettlements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Wspólna baza danych w AppData dla wszystkich aplikacji
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string dbFolder = Path.Combine(appDataPath, "ConstructionCRM");
                string dbPath = Path.Combine(dbFolder, "construction_crm_new.db");
                
                // Utwórz folder jeśli nie istnieje
                if (!Directory.Exists(dbFolder))
                {
                    Directory.CreateDirectory(dbFolder);
                }
                
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
        
        public static void EnableWalMode()
        {
            using (var context = new ConstructionContext())
            {
                context.Database.OpenConnection();
                using (var command = context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "PRAGMA journal_mode=WAL;";
                    command.ExecuteNonQuery();
                }
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Konfiguracja nazw tabel (opcjonalnie)
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Team>().ToTable("Teams");
            
            // Unikalność
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<InventoryItem>().HasIndex(i => i.SKU).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
            
            // Customer - Portal access fields
            modelBuilder.Entity<Customer>()
                .Property(c => c.ClientKey)
                .HasDefaultValue("")
                .IsRequired();
            
            modelBuilder.Entity<Customer>()
                .Property(c => c.PortalAccessEnabled)
                .HasDefaultValue(false);
            
            // Relacje
            // TeamMember
            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(tm => tm.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.User)
                .WithMany(u => u.TeamMemberships)
                .HasForeignKey(tm => tm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // InstallationTask - Order relationship
            modelBuilder.Entity<InstallationTask>()
                .HasOne(t => t.Order)
                .WithMany()
                .HasForeignKey(t => t.OrderId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // InstallationTask - Team relationship (bidirectional)
            modelBuilder.Entity<InstallationTask>()
                .HasOne(t => t.AssignedTeam)
                .WithMany(team => team.AssignedTasks)
                .HasForeignKey(t => t.TeamId)
                .OnDelete(DeleteBehavior.SetNull);



            // Order - Customer relationship
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        }

    }
}

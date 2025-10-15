using Microsoft.EntityFrameworkCore;
using RepairWPF.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairWPF
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UsersType> UsersTypes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<RequestsStatus> RequestsStatuses { get; set; }
        public DbSet<RepairPart> RepairParts { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-NL9UL70\\SQLEXPRESS;Database=RepairService;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}

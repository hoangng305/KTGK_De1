using KTGK_De1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KTGK_De1
{
    public class QLTKContext : DbContext
    {
        private const string DatabaseName = "TestQLTK";
        private static readonly string[] CandidateServers =
        {
            @"(localdb)\SteelConnections2025",
            @".\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB",
            ".",
            @"localhost\SQLEXPRESS",
            "localhost"
        };

        private static string? _resolvedConnectionString;

        public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public DbSet<GiaoDich> GiaoDiches { get; set; } = null!;

        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(_resolvedConnectionString))
            {
                return _resolvedConnectionString;
            }

            string? firstReachable = null;

            foreach (var server in CandidateServers)
            {
                var probeConnStr =
                    $"Server={server};Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=2;";
                try
                {
                    using var conn = new SqlConnection(probeConnStr);
                    conn.Open();

                    firstReachable ??=
                        $"Server={server};Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";

                    using var cmd = new SqlCommand(
                        "SELECT COUNT(1) FROM sys.databases WHERE name = @dbName", conn);
                    cmd.Parameters.AddWithValue("@dbName", DatabaseName);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        _resolvedConnectionString =
                            $"Server={server};Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";
                        return _resolvedConnectionString;
                    }
                }
                catch
                {
                    // Server không khả dụng, thử server tiếp theo
                }
            }

            _resolvedConnectionString = firstReachable
                ?? $"Server={CandidateServers[0]};Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";
            return _resolvedConnectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan");
                entity.HasKey(e => e.STK);
                entity.Property(e => e.STK).HasMaxLength(10).IsRequired();
                entity.Property(e => e.TenNH).HasMaxLength(150).IsRequired();
                entity.Property(e => e.SoDuDauKy).HasColumnType("decimal(18,0)").IsRequired();

                entity.HasData(
                    new TaiKhoan
                    {
                        STK = "1111111746",
                        TenNH = "VCB - Ngân hàng TMCP Ngoại thương Việt Nam",
                        SoDuDauKy = 200
                    },
                    new TaiKhoan
                    {
                        STK = "1111111812",
                        TenNH = "VietinBank-Ngân hàng TMCP Công Thương Việt Nam",
                        SoDuDauKy = 100
                    }
                );
            });

            modelBuilder.Entity<GiaoDich>(entity =>
            {
                entity.ToTable("GiaoDich");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.SoTien).IsRequired();
                entity.Property(e => e.NoiDung).HasMaxLength(255);
                entity.Property(e => e.STK).HasMaxLength(10).IsRequired();

                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(t => t.GiaoDiches)
                    .HasForeignKey(e => e.STK)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new GiaoDich { Id = 1, SoTien = 100, NoiDung = "Ủng hộ miền trung", STK = "1111111746" },
                    new GiaoDich { Id = 2, SoTien = -50, NoiDung = "Rút chi tiền đợt 1", STK = "1111111746" },
                    new GiaoDich { Id = 3, SoTien = 120, NoiDung = "ủng hộ miền trung", STK = "1111111746" },
                    new GiaoDich { Id = 4, SoTien = 80, NoiDung = "ủng hộ miền trung 812", STK = "1111111812" },
                    new GiaoDich { Id = 5, SoTien = 180, NoiDung = "ủng hộ miền trung tk812", STK = "1111111812" }
                );
            });
        }
    }
}

using Microsoft.EntityFrameworkCore;
using CargoSystem.Models;

namespace CargoSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("CargoSystem.Models.Cargo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<int>("Quantity")
                        .HasColumnType("INTEGER");

                    b.Property<int?>("RouteId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("Status")
                        .HasColumnType("INTEGER");

                    b.Property<int>("StationId")
                        .HasColumnType("INTEGER");

                    b.Property<string>("UserId")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<int>("Weight")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("RouteId");

                    b.HasIndex("StationId");

                    b.ToTable("Cargos");
                });

            modelBuilder.Entity("CargoSystem.Models.Route", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<decimal>("FuelCost")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.Property<DateTime>("PlannedDate")
                        .HasColumnType("TEXT");

                    b.Property<decimal>("RentalCost")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.Property<int>("Status")
                        .HasColumnType("INTEGER");

                    b.Property<decimal>("TotalCost")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.Property<decimal>("TotalDistance")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.Property<int>("TotalWeight")
                        .HasColumnType("INTEGER");

                    b.Property<int>("VehicleId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("VehicleId");

                    b.ToTable("Routes");
                });

            modelBuilder.Entity("CargoSystem.Models.RouteStop", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<decimal>("DistanceFromPrevious")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.Property<int>("RouteId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("Sequence")
                        .HasColumnType("INTEGER");

                    b.Property<int>("StationId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("RouteId");

                    b.HasIndex("StationId");

                    b.ToTable("RouteStops");
                });

            modelBuilder.Entity("CargoSystem.Models.Station", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<double>("Latitude")
                        .HasColumnType("REAL");

                    b.Property<double>("Longitude")
                        .HasColumnType("REAL");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasAlternateKey("Name");

                    b.ToTable("Stations");

                    b.HasData(
                        new { Id = 1, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.7732, Longitude = 29.6833, Name = "Başiskele" },
                        new { Id = 2, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.8245, Longitude = 29.7567, Name = "Çayırova" },
                        new { Id = 3, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.7833, Longitude = 29.8667, Name = "Darıca" },
                        new { Id = 4, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.7342, Longitude = 29.7667, Name = "Derince" },
                        new { Id = 5, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.9167, Longitude = 29.95, Name = "Dilovası" },
                        new { Id = 6, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.895, Longitude = 29.45, Name = "Gebze" },
                        new { Id = 7, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.6667, Longitude = 29.6333, Name = "Gölcük" },
                        new { Id = 8, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 41.2833, Longitude = 29.5833, Name = "Kandıra" },
                        new { Id = 9, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.95, Longitude = 29.55, Name = "Karamürsel" },
                        new { Id = 10, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.75, Longitude = 29.4333, Name = "Kartepe" },
                        new { Id = 11, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.65, Longitude = 29.8333, Name = "Körfez" },
                        new { Id = 12, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), Latitude = 40.7667, Longitude = 29.9333, Name = "İzmit" });
                });

            modelBuilder.Entity("CargoSystem.Models.Vehicle", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("Capacity")
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<bool>("IsRented")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<decimal>("RentalCost")
                        .HasPrecision(10, 2)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Vehicles");

                    b.HasData(
                        new { Id = 1, Capacity = 500, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), IsRented = false, Name = "Vehicle 1", RentalCost = 0m },
                        new { Id = 2, Capacity = 750, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), IsRented = false, Name = "Vehicle 2", RentalCost = 0m },
                        new { Id = 3, Capacity = 1000, CreatedAt = new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), IsRented = false, Name = "Vehicle 3", RentalCost = 0m });
                });

            modelBuilder.Entity("CargoSystem.Models.Cargo", b =>
                {
                    b.HasOne("CargoSystem.Models.Route", "Route")
                        .WithMany("Cargos")
                        .HasForeignKey("RouteId");

                    b.HasOne("CargoSystem.Models.Station", "Station")
                        .WithMany("Cargos")
                        .HasForeignKey("StationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Route");

                    b.Navigation("Station");
                });

            modelBuilder.Entity("CargoSystem.Models.Route", b =>
                {
                    b.HasOne("CargoSystem.Models.Vehicle", "Vehicle")
                        .WithMany("Routes")
                        .HasForeignKey("VehicleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Vehicle");
                });

            modelBuilder.Entity("CargoSystem.Models.RouteStop", b =>
                {
                    b.HasOne("CargoSystem.Models.Route", "Route")
                        .WithMany("Stops")
                        .HasForeignKey("RouteId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("CargoSystem.Models.Station", "Station")
                        .WithMany("Routes")
                        .HasForeignKey("StationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Route");

                    b.Navigation("Station");
                });

            modelBuilder.Entity("CargoSystem.Models.Route", b =>
                {
                    b.Navigation("Cargos");

                    b.Navigation("Stops");
                });

            modelBuilder.Entity("CargoSystem.Models.Station", b =>
                {
                    b.Navigation("Cargos");

                    b.Navigation("Routes");
                });

            modelBuilder.Entity("CargoSystem.Models.Vehicle", b =>
                {
                    b.Navigation("Routes");
                });
#pragma warning restore 612, 618
        }
    }
}

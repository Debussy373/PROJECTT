using Microsoft.EntityFrameworkCore;
using PROJECTT.Models;

namespace PROJECTT.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Airport> Airports { get; set; }
    public DbSet<Aircraft> Aircraft { get; set; }
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingTicket> BookingTickets { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.DepartureAirport)
            .WithMany(a => a.DepartureFlights)
            .HasForeignKey(f => f.DepartureAirportId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Flight>()
            .HasOne(f => f.ArrivalAirport)
            .WithMany(a => a.ArrivalFlights)
            .HasForeignKey(f => f.ArrivalAirportId)
            .OnDelete(DeleteBehavior.Restrict);

            // Роли пользователей
modelBuilder.Entity<Role>().HasData(
    new Role { Id = 1, Name = "Admin" },
    new Role { Id = 2, Name = "Manager" },
    new Role { Id = 3, Name = "User" }
);

// Аэропорты
modelBuilder.Entity<Airport>().HasData(
    new Airport { Id = 1, Name = "Аэропорт Сочи", City = "Сочи", Country = "Россия" },
    new Airport { Id = 2, Name = "Шереметьево", City = "Москва", Country = "Россия" },
    new Airport { Id = 3, Name = "Пулково", City = "Санкт-Петербург", Country = "Россия" },
    new Airport { Id = 4, Name = "Казань", City = "Казань", Country = "Россия" }
);

// Самолёты
modelBuilder.Entity<Aircraft>().HasData(
    new Aircraft { Id = 1, Model = "Airbus A320", RegistrationNumber = "RA-32001", SeatCapacity = 180 },
    new Aircraft { Id = 2, Model = "Boeing 737", RegistrationNumber = "RA-73701", SeatCapacity = 189 },
    new Aircraft { Id = 3, Model = "Sukhoi Superjet 100", RegistrationNumber = "RA-89001", SeatCapacity = 100 }
);

// Рейсы
modelBuilder.Entity<Flight>().HasData(
    new Flight
    {
        Id = 1,
        FlightNumber = "SW101",
        DepartureAirportId = 1,
        ArrivalAirportId = 2,
        AircraftId = 1,
        DepartureTime = new DateTime(2027, 1, 10, 8, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 10, 10, 30, 0),
        Price = 7500,
        AvailableSeats = 180
    },
    new Flight
    {
        Id = 2,
        FlightNumber = "SW102",
        DepartureAirportId = 2,
        ArrivalAirportId = 1,
        AircraftId = 2,
        DepartureTime = new DateTime(2027, 1, 10, 12, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 10, 14, 30, 0),
        Price = 8200,
        AvailableSeats = 189
    },
    new Flight
    {
        Id = 3,
        FlightNumber = "SW103",
        DepartureAirportId = 1,
        ArrivalAirportId = 3,
        AircraftId = 3,
        DepartureTime = new DateTime(2027, 1, 11, 9, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 11, 12, 0, 0),
        Price = 6800,
        AvailableSeats = 100
    },
    new Flight
    {
        Id = 4,
        FlightNumber = "SW104",
        DepartureAirportId = 3,
        ArrivalAirportId = 1,
        AircraftId = 1,
        DepartureTime = new DateTime(2027, 1, 11, 15, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 11, 18, 0, 0),
        Price = 7100,
        AvailableSeats = 180
    },
    new Flight
    {
        Id = 5,
        FlightNumber = "SW105",
        DepartureAirportId = 2,
        ArrivalAirportId = 4,
        AircraftId = 2,
        DepartureTime = new DateTime(2027, 1, 12, 11, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 12, 13, 0, 0),
        Price = 5200,
        AvailableSeats = 189
    },
    new Flight
    {
        Id = 6,
        FlightNumber = "SW106",
        DepartureAirportId = 4,
        ArrivalAirportId = 2,
        AircraftId = 3,
        DepartureTime = new DateTime(2027, 1, 12, 16, 0, 0),
        ArrivalTime = new DateTime(2027, 1, 12, 18, 0, 0),
        Price = 5500,
        AvailableSeats = 100
    }
);

    }
}
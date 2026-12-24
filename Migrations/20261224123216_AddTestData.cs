using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PROJECTT.Migrations
{
    /// <inheritdoc />
    public partial class AddTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Aircraft",
                columns: new[] { "Id", "Model", "RegistrationNumber", "SeatCapacity" },
                values: new object[,]
                {
                    { 1, "Airbus A320", "RA-32001", 180 },
                    { 2, "Boeing 737", "RA-73701", 189 },
                    { 3, "Sukhoi Superjet 100", "RA-89001", 100 }
                });

            migrationBuilder.InsertData(
                table: "Airports",
                columns: new[] { "Id", "City", "Country", "Name" },
                values: new object[,]
                {
                    { 1, "Сочи", "Россия", "Аэропорт Сочи" },
                    { 2, "Москва", "Россия", "Шереметьево" },
                    { 3, "Санкт-Петербург", "Россия", "Пулково" },
                    { 4, "Казань", "Россия", "Казань" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Manager" },
                    { 3, "User" }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "AircraftId", "ArrivalAirportId", "ArrivalTime", "AvailableSeats", "DepartureAirportId", "DepartureTime", "FlightNumber", "Price" },
                values: new object[,]
                {
                    { 1, 1, 2, new DateTime(2027, 1, 10, 10, 30, 0, 0, DateTimeKind.Unspecified), 180, 1, new DateTime(2027, 1, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "SW101", 7500m },
                    { 2, 2, 1, new DateTime(2027, 1, 10, 14, 30, 0, 0, DateTimeKind.Unspecified), 189, 2, new DateTime(2027, 1, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), "SW102", 8200m },
                    { 3, 3, 3, new DateTime(2027, 1, 11, 12, 0, 0, 0, DateTimeKind.Unspecified), 100, 1, new DateTime(2027, 1, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), "SW103", 6800m },
                    { 4, 1, 1, new DateTime(2027, 1, 11, 18, 0, 0, 0, DateTimeKind.Unspecified), 180, 3, new DateTime(2027, 1, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), "SW104", 7100m },
                    { 5, 2, 4, new DateTime(2027, 1, 12, 13, 0, 0, 0, DateTimeKind.Unspecified), 189, 2, new DateTime(2027, 1, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), "SW105", 5200m },
                    { 6, 3, 2, new DateTime(2027, 1, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), 100, 4, new DateTime(2027, 1, 12, 16, 0, 0, 0, DateTimeKind.Unspecified), "SW106", 5500m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Aircraft",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Aircraft",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Aircraft",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}

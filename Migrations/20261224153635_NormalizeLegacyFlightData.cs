using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROJECTT.Migrations
{
    public partial class NormalizeLegacyFlightData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE LegacyFlights (
                    FlightNumber TEXT,
                    DepartureAirport TEXT,
                    DepartureCity TEXT,
                    DepartureCountry TEXT,
                    ArrivalAirport TEXT,
                    ArrivalCity TEXT,
                    ArrivalCountry TEXT,
                    AircraftModel TEXT,
                    RegistrationNumber TEXT,
                    SeatCapacity INTEGER,
                    DepartureTime TEXT,
                    ArrivalTime TEXT,
                    Price TEXT,
                    AvailableSeats INTEGER
                );

                INSERT INTO LegacyFlights VALUES
                ('LEG001', 'Аэропорт Сочи', 'Сочи', 'Россия',
                 'Толмачёво', 'Новосибирск', 'Россия',
                 'Airbus A321', 'RA-32199', 200,
                 '2027-01-13 08:00:00', '2027-01-13 12:00:00', '8500', 200),

                ('LEG002', 'Аэропорт Сочи', 'Сочи', 'Россия',
                 'Казань', 'Казань', 'Россия',
                 'Airbus A321', 'RA-32199', 200,
                 '2027-01-14 09:00:00', '2027-01-14 11:00:00', '6200', 200),

                ('LEG003', 'Казань', 'Казань', 'Россия',
                 'Толмачёво', 'Новосибирск', 'Россия',
                 'Airbus A321', 'RA-32199', 200,
                 '2027-01-15 10:00:00', '2027-01-15 13:00:00', '7300', 200);

                INSERT INTO Airports (Name, City, Country)
                SELECT Source.Name, Source.City, Source.Country
                FROM (
                    SELECT DepartureAirport AS Name,
                           DepartureCity AS City,
                           DepartureCountry AS Country
                    FROM LegacyFlights

                    UNION

                    SELECT ArrivalAirport, ArrivalCity, ArrivalCountry
                    FROM LegacyFlights
                ) AS Source
                WHERE NOT EXISTS (
                    SELECT 1 FROM Airports A
                    WHERE A.Name = Source.Name
                      AND A.City = Source.City
                      AND A.Country = Source.Country
                );

                INSERT INTO Aircraft (Model, RegistrationNumber, SeatCapacity)
                SELECT DISTINCT AircraftModel, RegistrationNumber, SeatCapacity
                FROM LegacyFlights L
                WHERE NOT EXISTS (
                    SELECT 1 FROM Aircraft A
                    WHERE A.RegistrationNumber = L.RegistrationNumber
                );

                INSERT INTO Flights (
                    FlightNumber,
                    DepartureAirportId,
                    ArrivalAirportId,
                    AircraftId,
                    DepartureTime,
                    ArrivalTime,
                    Price,
                    AvailableSeats
                )
                SELECT
                    L.FlightNumber,
                    D.Id,
                    A.Id,
                    AC.Id,
                    L.DepartureTime,
                    L.ArrivalTime,
                    L.Price,
                    L.AvailableSeats
                FROM LegacyFlights L
                JOIN Airports D
                    ON D.Name = L.DepartureAirport
                    AND D.City = L.DepartureCity
                    AND D.Country = L.DepartureCountry
                JOIN Airports A
                    ON A.Name = L.ArrivalAirport
                    AND A.City = L.ArrivalCity
                    AND A.Country = L.ArrivalCountry
                JOIN Aircraft AC
                    ON AC.RegistrationNumber = L.RegistrationNumber
                WHERE NOT EXISTS (
                    SELECT 1 FROM Flights F
                    WHERE F.FlightNumber = L.FlightNumber
                );

                DROP TABLE LegacyFlights;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM Flights
                WHERE FlightNumber IN ('LEG001', 'LEG002', 'LEG003');

                DELETE FROM Aircraft
                WHERE RegistrationNumber = 'RA-32199'
                  AND NOT EXISTS (
                      SELECT 1 FROM Flights
                      WHERE Flights.AircraftId = Aircraft.Id
                  );

                DELETE FROM Airports
                WHERE Name = 'Толмачёво'
                  AND City = 'Новосибирск'
                  AND Country = 'Россия'
                  AND NOT EXISTS (
                      SELECT 1 FROM Flights
                      WHERE Flights.DepartureAirportId = Airports.Id
                         OR Flights.ArrivalAirportId = Airports.Id
                  );
                """);
        }
    }
}
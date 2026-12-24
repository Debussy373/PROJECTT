using System.ComponentModel.DataAnnotations;

namespace PROJECTT.ViewModels;

public class CreateFlightViewModel
{
    [Required(ErrorMessage = "Введите номер рейса")]
    public string FlightNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите аэропорт")]
    public int DepartureAirportId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите аэропорт")]
    public int ArrivalAirportId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите самолёт")]
    public int AircraftId { get; set; }

    [Required(ErrorMessage = "Укажите время вылета")]
    public DateTime DepartureTime { get; set; }

    [Required(ErrorMessage = "Укажите время прилёта")]
    public DateTime ArrivalTime { get; set; }

    [Range(typeof(decimal), "1", "10000000",
        ErrorMessage = "Цена должна быть больше нуля")]
    public decimal Price { get; set; }

    [Range(1, 1000, ErrorMessage = "Укажите количество мест")]
    public int AvailableSeats { get; set; }
}
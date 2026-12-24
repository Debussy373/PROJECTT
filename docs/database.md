
# Структура базы данных SkyWay Airlines

## ER-диаграмма

```mermaid
erDiagram
    Roles ||--o{ Users : "имеет"
    Users ||--o{ Bookings : "оформляет"
    Users ||--o{ CartItems : "добавляет"
    Airports ||--o{ Flights : "отправление"
    Airports ||--o{ Flights : "прибытие"
    Aircraft ||--o{ Flights : "выполняет"
    Flights ||--o{ BookingTickets : "входит в"
    Bookings ||--o{ BookingTickets : "содержит"
    Flights ||--o{ CartItems : "добавлен в"

    Roles {
        int Id PK
        string Name
    }
    Users {
        int Id PK
        string FullName
        string Email
        string PasswordHash
        int RoleId FK
    }
    Airports {
        int Id PK
        string Name
        string City
        string Country
    }
    Aircraft {
        int Id PK
        string Model
        string RegistrationNumber
        int SeatCapacity
    }
    Flights {
        int Id PK
        string FlightNumber
        int DepartureAirportId FK
        int ArrivalAirportId FK
        int AircraftId FK
        datetime DepartureTime
        datetime ArrivalTime
        decimal Price
        int AvailableSeats
    }
    Bookings {
        int Id PK
        int UserId FK
        datetime BookingDate
        decimal TotalPrice
        string Status
    }
    BookingTickets {
        int Id PK
        int BookingId FK
        int FlightId FK
        decimal Price
        string PassengerName
    }
    CartItems {
        int Id PK
        int UserId FK
        int FlightId FK
        int Quantity
    }
```

## Описание таблиц

| Таблица | Назначение |
|---|---|
| Roles | Роли пользователей |
| Users | Учётные записи пользователей |
| Airports | Аэропорты и города |
| Aircraft | Самолёты |
| Flights | Информация о рейсах |
| Bookings | Заказы пользователей |
| BookingTickets | Билеты внутри заказов |
| CartItems | Корзина пользователя |

## Основные связи

- Одна роль может принадлежать нескольким пользователям.
- Один пользователь может оформить несколько заказов.
- Один пользователь может иметь несколько позиций в корзине.
- Один аэропорт может использоваться во многих рейсах.
- Один самолёт может выполнять несколько рейсов.
- Один заказ может содержать несколько билетов.
- Один рейс может присутствовать в нескольких билетах и корзинах.

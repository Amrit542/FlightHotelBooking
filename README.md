# Flight Hotel Booking API

.NET 9 backend for flight and hotel booking using Clean Architecture, EF Core SQL Server, MediatR, FluentValidation, AutoMapper, Swagger/OpenAPI, and xUnit.

## Features

- Flight search and booking
- Hotel search and reservation
- User management
- Booking management

## Projects

- `src/FlightHotelBooking.Domain` - entities, enums, and repository abstractions
- `src/FlightHotelBooking.Application` - CQRS commands/queries, validators, DTOs, mapping, and pipeline behavior
- `src/FlightHotelBooking.Infrastructure` - EF Core DbContext, configurations, repositories, unit of work, and SQL Server DI
- `src/FlightHotelBooking.Api` - controllers, Swagger/OpenAPI, dependency wiring, and global exception handling
- `tests/FlightHotelBooking.Tests` - xUnit tests for application behavior

## Run

```powershell
dotnet restore FlightHotelBooking.sln
dotnet build FlightHotelBooking.sln
dotnet test FlightHotelBooking.sln
dotnet run --project src/FlightHotelBooking.Api
```

Swagger UI is available in Development at `/swagger`.

The API creates and seeds `FlightHotelBookingDb` on startup using the `BookingDatabase` connection string. The default server is `(localdb)\MSSQLLocalDB`, so connect SSMS to that exact server name to see the database. You can also run [database/seed-flight-hotel-booking.sql](database/seed-flight-hotel-booking.sql) manually in SSMS.

Serilog writes API logs to the console and rolling files under `src/FlightHotelBooking.Api/logs` when running from the API project. Flight and hotel search queries are cached in memory for five minutes.

## Deleting Entities And Relationships

`Flights.Id`, `Hotels.Id`, and `Users.Id` are primary keys. `FlightBookings.FlightId`, `FlightBookings.UserId`, `HotelReservations.HotelId`, and `HotelReservations.UserId` are foreign keys configured with `DeleteBehavior.Restrict`.

Use soft delete to hide rows while keeping booking history:

```http
DELETE /api/Flights/{flightId}
DELETE /api/Hotels/{hotelId}
DELETE /api/Users/{userId}
```

Use hard delete to physically remove rows only when no child rows reference them:

```http
DELETE /api/Flights/{flightId}?hardDelete=true
DELETE /api/Hotels/{hotelId}?hardDelete=true
DELETE /api/Users/{userId}?hardDelete=true
```

To see the FK restriction in action, create a flight booking, then try to hard delete that flight. The API returns `409 Conflict` because `FlightBookings.FlightId` references `Flights.Id`.

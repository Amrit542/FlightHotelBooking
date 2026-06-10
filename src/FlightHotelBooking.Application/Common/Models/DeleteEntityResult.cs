namespace FlightHotelBooking.Application.Common.Models;

public sealed record DeleteEntityResult(Guid Id, string EntityName, string DeleteMode, string RelationshipRule);

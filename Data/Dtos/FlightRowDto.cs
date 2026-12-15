using System;

public record FlightRowDto(
    int Id,
    string FlightCode,
    string DepartureAirportIATACode,
    string ArrivalAirportIATACode,
    DateTime DepartureDateTime,
    DateTime ArrivalDateTime,
    string AirlineName,
    string PlaneManufacturerCountry,
    string PlaneManufaturerName,
    string PlaneModelName
);
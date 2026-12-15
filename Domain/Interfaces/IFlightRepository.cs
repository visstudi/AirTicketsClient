using System;

public interface IFlightRepository
{
	Task<List<FlightRowDto>> GetAllAsync();
}

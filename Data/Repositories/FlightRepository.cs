using Npgsql;
using System;

public class FlightRepository(NpgsqlDataSource dataSource) : IFlightRepository
{
	public async Task<List<FlightRowDto>> GetAllAsync()
	{
		const string sql = """
			SELECT
				f.id,
				f.flight_code,
				da.iata_code,
				aa.iata_code,
				f.departure_time,
				f.arrival_time,
				al.name,
				pma.country,
				pma.name,
				pmo.name
			FROM flights f
			JOIN routes r ON f.route_id = r.id
			JOIN airports da ON r.department_airport_id = da.id
			JOIN airports aa ON r.arrival_airport_id = aa.id
			JOIN airlines al ON f.airline_id = al.id
			JOIN planes p ON f.plane_id = p.id
			JOIN plane_manufacturers pma ON p.manufacturer_id = pma.id
			JOIN plane_models pmo ON p.model_id = pmo.id
			""";

		var result = new List<FlightRowDto>();

		await using var cmd = dataSource.CreateCommand(sql);
		await using var reader = await cmd.ExecuteReaderAsync();

		while (await reader.ReadAsync())
		{
			result.Add(new FlightRowDto(
				reader.GetInt32(0),
				reader.GetString(1),
				reader.GetString(2),
				reader.GetString(3),
				reader.GetDateTime(4),
				reader.GetDateTime(5),
				reader.GetString(6),
				reader.GetString(7),
				reader.GetString(8),
				reader.GetString(9)
			));
		}

		return result;
	}
}

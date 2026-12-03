# MoviesMVC_MIST450 (WeatherFlix Starter)

An ASP.NET Core MVC (`net10.0`) web application refactored from `BooksMVC_MIST450` that recommends movies based on live NOAA weather forecasts.

## Features
- **Live Weather Integration (`NOAAWeatherService`)**: Uses Open-Meteo Geocoding + `api.weather.gov` (NOAA) to fetch temperature, condition, wind speed, and precipitation probability for U.S. cities.
- **Weather-to-Movie Genre Mapping (`MovieRecommendationService`)**: Maps weather conditions (Rain, Snow, Storm, Sunny/Clear, Cloudy) and temperature thresholds to movie genres.
- **Movie Catalog CRUD & Search (`MovieController`)**: Full Create, Read, Update, Delete, plus title/director/platform search and genre filtering backed by SQL Server LocalDB and Entity Framework Core.
- **Pre-seeded Movie Dataset (`MoviesDBContext`)**: The EF Core migration seeds 12 movies across Comedy, Action, Animation, Horror, Thriller, Sports, Romance, Science Fiction, Drama, and Family.

## Running Locally in VS Code
```bash
cd MoviesMVC_MIST450
dotnet restore
dotnet ef database update
dotnet run
```

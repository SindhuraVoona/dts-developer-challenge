# AI Coding Agent Instructions for DTS Developer Challenge

## Project Overview
This is a minimal **ASP.NET Core 6.0 Web API** starter project with a single weather forecast endpoint. The architecture is intentionally simple, designed for learning or as a foundation for expansion.

**Key Tech Stack:**
- ASP.NET Core 6.0 (net6.0)
- Swagger/Swashbuckle for API documentation
- Nullable reference types enabled
- Implicit using statements enabled

## Architecture & Key Components

### Project Structure
- **[Controllers/WeatherForecastController.cs](Controllers/WeatherForecastController.cs)** - Single API controller that generates mock weather forecast data
- **[WeatherForecast.cs](WeatherForecast.cs)** - Domain model with Date, TemperatureC, TemperatureF (computed), and Summary
- **[Program.cs](Program.cs)** - ASP.NET Core bootstrap configuration with Swagger setup
- **[Properties/launchSettings.json](Properties/launchSettings.json)** - Launch profiles: default runs at `https://localhost:7105` with Swagger UI at `/swagger`

### Data Flow
1. HTTP GET request → WeatherForecastController.Get()
2. Controller generates 5 random WeatherForecast objects
3. Response serialized to JSON (Swagger auto-configured)
4. Swagger UI available at `/swagger` in Development

### Service Configuration Patterns
- Dependency injection: Logger injected into controller constructor
- Environment-based configuration: Swagger UI only in Development
- No additional services/repositories currently; endpoint logic is inline

## Essential Workflows

### Build & Run
```bash
# Run with hot reload in Development
dotnet run

# Build release
dotnet build -c Release

# Run tests (if added)
dotnet test
```

**Debugging:**
- Primary launch profile: "DtsDeveloperChallenge" → `https://localhost:7105/swagger`
- Swagger automatically opens browser to API documentation in Development mode

### Code Generation & Conventions
- **Namespace pattern:** Root namespace is `DtsDeveloperChallenge`; file-scoped namespaces used (implicit)
- **Naming:** Controllers use `[ApiController]` + `[Route("[controller]")]` for auto-routing
- **Logging:** Injected via constructor, accessed via `_logger` field
- **Models:** Public properties with auto-properties (e.g., `public DateTime Date { get; set; }`)
- **Computed properties:** Use expression-bodied members (e.g., `TemperatureF => 32 + (int)(TemperatureC / 0.5556)`)

## Project-Specific Patterns

### Controller Design
- Controllers inherit `ControllerBase` (not `Controller` - this is API-only, no views)
- HTTP methods use attributes: `[HttpGet(Name = "...")]`, etc.
- No explicit routing; `[Route("[controller]")]` auto-maps to `/WeatherForecast`
- Return types are enumerables or action results; serialization automatic

### Model Considerations
- `Summary` is nullable (`string?`) due to enabled nullable reference types
- Computed properties preferred over setters for derived values
- No validation attributes currently; add `[Required]`, `[Range]` if constraints needed

### Testing & Extension Points
- Currently no test project; add xUnit/NUnit project at solution level if needed
- Future services should follow constructor injection pattern (ILogger example)
- Consider adding IWeatherService interface for separating forecast logic from controller

## Common Development Tasks

| Task | Command |
|------|---------|
| Start dev server | `dotnet run` |
| Build solution | `dotnet build` |
| Clean build artifacts | `dotnet clean` |
| Add NuGet package | `dotnet add package <name>` |
| View Swagger docs | Navigate to `https://localhost:7105/swagger` |

## Critical Files for Understanding
- [appsettings.json](appsettings.json) - Logging configuration
- [DtsDeveloperChallenge.csproj](DtsDeveloperChallenge.csproj) - Dependencies (only Swashbuckle.AspNetCore 6.5.0)
- [launchSettings.json](Properties/launchSettings.json) - Development ports and environment setup

## When Adding Features
1. **New endpoint:** Create controller method with `[HttpGet/Post/etc]`, return enumerable or ActionResult
2. **New model:** Add class to root namespace with public auto-properties
3. **New service:** Create interface + implementation, register in Program.cs with `builder.Services.Add*()`, inject via constructor
4. **Configuration:** Add to `appsettings.json`, access via `IConfiguration` injected into services
5. **Dependencies:** Use `dotnet add package` then update Program.cs service registration

# Configuration API - Request Transformer

This .NET 8 Web API transforms Request-2 JSON format into Request-1 JSON format using AutoMapper.

## Project Structure

```
headless-api/
├── Controllers/
│   └── ConfigurationController.cs    # API endpoint for transformation
├── Models/
│   ├── Request1/
│   │   └── Request1Models.cs         # POCOs for Request-1 structure
│   └── Request2/
│       └── Request2Models.cs         # POCOs for Request-2 structure
├── Mappers/
│   └── ConfigurationMappingProfile.cs # AutoMapper profile for transformations
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── ConfigurationApi.csproj
```

## Features

- ✅ Accepts Request-2 JSON as raw request body
- ✅ Programmatically maps all values from Request-2 to Request-1
- ✅ No hard-coded values - everything extracted from source
- ✅ Full POCO models for both request formats
- ✅ AutoMapper for clean, maintainable transformations
- ✅ Returns valid Request-1 JSON
- ✅ Swagger UI for testing

## Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or VS Code

## Installation

1. Restore NuGet packages:
```bash
dotnet restore
```

2. Build the project:
```bash
dotnet build
```

## Running the API

Start the API:
```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## API Endpoints

### POST /api/configuration/transform

Transforms Request-2 format to Request-1 format.

**Request:**
- Method: `POST`
- Content-Type: `application/json`
- Body: Request-2 JSON structure

**Response:**
- Status: `200 OK`
- Content-Type: `application/json`
- Body: Request-1 JSON structure

**Example using cURL:**
```bash
curl -X POST "https://localhost:5001/api/configuration/transform" \
  -H "Content-Type: application/json" \
  -d @Request-2.json
```

**Example using PowerShell:**
```powershell
$request2 = Get-Content "Request-2.json" -Raw
Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
  -Method Post `
  -ContentType "application/json" `
  -Body $request2
```

### GET /api/configuration/health

Health check endpoint.

**Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2025-11-18T12:00:00Z"
}
```

## Mapping Details

The transformation maps the following key fields:

### Context Mapping
- `Request2.snapshotRequest.commerceContext` → `Request1.context`
- Includes: market, segment, region, language, currency, country, storeId, sourceApplicationName

### Items Mapping
- `Request2.configuredItem.id` → `Request1.items[0].offerId`
- `Request2.snapshotRequest.configuredSelections` → `Request1.items[0].configuredSelections`
- Selection groups and selections are mapped with their IDs and selected states

### Metadata Mapping
- `Request2.configuredItem.authoring.createdBy` → `Request1.metadata.createdBy.name.first`

## Testing with Swagger

1. Navigate to `https://localhost:5001/swagger`
2. Expand the `POST /api/configuration/transform` endpoint
3. Click "Try it out"
4. Paste your Request-2 JSON into the request body
5. Click "Execute"
6. View the transformed Request-1 JSON in the response

## Error Handling

The API includes comprehensive error handling:
- Returns `400 Bad Request` for null or invalid input
- Returns `500 Internal Server Error` for transformation failures
- Logs all errors with detailed messages

## Extending the Mapping

To add or modify mappings, edit `Mappers/ConfigurationMappingProfile.cs`:

```csharp
CreateMap<SourceType, DestinationType>()
    .ForMember(dest => dest.PropertyName, opt => opt.MapFrom(src => src.SourceProperty));
```

## Dependencies

- **AutoMapper** (13.0.1) - Object-to-object mapping
- **AutoMapper.Extensions.Microsoft.DependencyInjection** (13.0.1) - DI integration
- **Swashbuckle.AspNetCore** (6.5.0) - Swagger/OpenAPI support

## Notes

- All mappings are dynamic and extract values from Request-2
- Optional fields in Request-1 (billTo, shipTo, soldTo, etc.) are set to null if not present in Request-2
- The API can be extended to include additional mapping logic as needed
- Selection groups only include selected items (where `selected: true`)

## License

This project is for internal use.

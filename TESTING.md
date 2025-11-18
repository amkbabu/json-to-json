# Testing the API

## Prerequisites
- .NET 8 SDK installed
- PowerShell or Command Prompt

## Step 1: Restore and Build

```powershell
cd d:\Practices\Office-Work\headless-api
dotnet restore
dotnet build
```

## Step 2: Run the API

```powershell
dotnet run
```

The API will start on:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: https://localhost:5001/swagger

## Step 3: Test with PowerShell

### Option A: Using the sample test data
```powershell
$json = Get-Content "TestData\sample-request-2.json" -Raw
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
    -Method Post `
    -ContentType "application/json" `
    -Body $json `
    -SkipCertificateCheck

# View the response
$response | ConvertTo-Json -Depth 10
```

### Option B: Using your original Request-2.json
```powershell
$json = Get-Content "C:\Users\risha\OneDrive\Desktop\Request-2.json" -Raw
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
    -Method Post `
    -ContentType "application/json" `
    -Body $json `
    -SkipCertificateCheck

# Save the result to a file
$response | ConvertTo-Json -Depth 10 | Out-File "output-request-1.json"
```

## Step 4: Test with cURL (if available)

```bash
curl -X POST "https://localhost:5001/api/configuration/transform" \
  -H "Content-Type: application/json" \
  -d @TestData/sample-request-2.json \
  -k
```

## Step 5: Test with Swagger UI

1. Navigate to https://localhost:5001/swagger
2. Click on the POST /api/configuration/transform endpoint
3. Click "Try it out"
4. Paste the JSON from Request-2.json
5. Click "Execute"
6. View the transformed response

## Expected Response Structure

The API will return a JSON object matching the Request-1 format:

```json
{
  "context": {
    "currency": "USD",
    "language": "en",
    "storeId": "",
    "sourceAppName": "offer_preview_tool",
    "originalSourceAppName": "offer_preview_tool",
    "region": "AMER",
    "country": "US",
    "market": "USA_INT_Market",
    "segment": "NGOV"
  },
  "items": [
    {
      "offerId": "83",
      "scope": "ConfigurableOffer",
      "configuredSelections": [...],
      "quantity": 1
    }
  ],
  "metadata": {
    "createdBy": {
      "name": {
        "first": "E940575"
      }
    }
  }
}
```

## Troubleshooting

### Issue: Certificate errors
Add `-SkipCertificateCheck` to PowerShell commands or `-k` to cURL commands.

### Issue: Port already in use
Edit `Properties/launchSettings.json` to use different ports.

### Issue: .NET SDK not found
Download and install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0

## Health Check

Test if the API is running:

```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/health" -SkipCertificateCheck
```

Expected response:
```json
{
  "status": "Healthy",
  "timestamp": "2025-11-18T12:00:00Z"
}
```

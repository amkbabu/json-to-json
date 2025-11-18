# Quick Start Guide

## 🚀 Get Started in 3 Steps

### Step 1: Install .NET 8 SDK (if not already installed)

Download from: https://dotnet.microsoft.com/download/dotnet/8.0

Verify installation:
```powershell
dotnet --version
```

### Step 2: Build and Run

```powershell
cd d:\Practices\Office-Work\headless-api
dotnet build
dotnet run
```

### Step 3: Test the API

Open a new PowerShell window:

```powershell
cd d:\Practices\Office-Work\headless-api

# Test with sample data
$json = Get-Content "TestData\sample-request-2.json" -Raw
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
    -Method Post `
    -ContentType "application/json" `
    -Body $json `
    -SkipCertificateCheck

# Display the result
$response | ConvertTo-Json -Depth 10
```

**OR** 

Visit Swagger UI in your browser:
```
https://localhost:5001/swagger
```

---

## 📁 Project Structure Overview

```
headless-api/
├── Controllers/
│   └── ConfigurationController.cs     # POST /api/configuration/transform
├── Models/
│   ├── Request1/                      # Output format (POCOs)
│   └── Request2/                      # Input format (POCOs)
├── Mappers/
│   └── ConfigurationMappingProfile.cs # AutoMapper mappings
├── TestData/
│   ├── sample-request-2.json          # Sample input
│   └── expected-request-1.json        # Expected output
└── README.md                          # Full documentation
```

---

## 🎯 What This API Does

1. **Accepts** Request-2 JSON (Dell configuration snapshot format)
2. **Transforms** it using AutoMapper
3. **Returns** Request-1 JSON (order/quote format)

### Key Transformations:
- ✅ Commerce context → Context (market, segment, language, etc.)
- ✅ Configured selections → Items with selections
- ✅ Component details → Metadata
- ✅ All values dynamically extracted (no hard-coding)

---

## 🧪 Quick Test Commands

### Health Check
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/health" -SkipCertificateCheck
```

### Transform Your Own JSON
```powershell
$json = Get-Content "C:\path\to\your\Request-2.json" -Raw
Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
    -Method Post `
    -ContentType "application/json" `
    -Body $json `
    -SkipCertificateCheck | ConvertTo-Json -Depth 10 | Out-File "output.json"
```

---

## 📚 More Information

- Full documentation: See `README.md`
- Testing guide: See `TESTING.md`
- API endpoint: `POST /api/configuration/transform`

---

## ⚙️ Configuration

Default ports (change in `Properties/launchSettings.json`):
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

---

## 🔧 Troubleshooting

| Issue | Solution |
|-------|----------|
| "No .NET SDKs were found" | Install .NET 8 SDK |
| Certificate errors | Add `-SkipCertificateCheck` flag |
| Port already in use | Change ports in `launchSettings.json` |
| Swagger not loading | Ensure running in Development mode |

---

## 📝 Example Request/Response

**Input (Request-2):**
```json
{
  "snapshotRequest": {
    "commerceContext": {
      "market": "USA_INT_Market",
      "segment": "NGOV",
      "currency": "USD"
    }
  },
  "configuredItem": {
    "id": "83",
    "name": "Dell Pro Tower Desktop"
  }
}
```

**Output (Request-1):**
```json
{
  "context": {
    "market": "USA_INT_Market",
    "segment": "NGOV",
    "currency": "USD"
  },
  "items": [
    {
      "offerId": "83",
      "quantity": 1
    }
  ]
}
```

---

## 🤝 Need Help?

- Check `README.md` for detailed documentation
- Check `TESTING.md` for testing scenarios
- Review sample files in `TestData/` folder

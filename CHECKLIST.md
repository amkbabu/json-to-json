# ✅ Installation & Verification Checklist

Use this checklist to ensure everything is set up correctly.

---

## 📋 Pre-Installation Checklist

### 1. .NET 8 SDK
- [ ] Download from: https://dotnet.microsoft.com/download/dotnet/8.0
- [ ] Install .NET 8 SDK
- [ ] Verify: `dotnet --version` (should show 8.x.x)

### 2. IDE/Editor (Optional but Recommended)
- [ ] Visual Studio 2022 (Community, Professional, or Enterprise)
  - OR -
- [ ] Visual Studio Code with C# extension

---

## 📦 Project Setup Checklist

### 1. Project Files Verification
Verify all files exist:

**Core Files:**
- [ ] `ConfigurationApi.csproj` - Project file
- [ ] `Program.cs` - Application startup
- [ ] `appsettings.json` - Configuration
- [ ] `appsettings.Development.json` - Dev config
- [ ] `.gitignore` - Git ignore rules

**Models:**
- [ ] `Models/Request1/Request1Models.cs` - Output POCOs
- [ ] `Models/Request2/Request2Models.cs` - Input POCOs

**Mappers:**
- [ ] `Mappers/ConfigurationMappingProfile.cs` - AutoMapper profile

**Controllers:**
- [ ] `Controllers/ConfigurationController.cs` - API endpoints

**Test Data:**
- [ ] `TestData/sample-request-2.json` - Sample input
- [ ] `TestData/expected-request-1.json` - Expected output

**Documentation:**
- [ ] `README.md` - Full documentation
- [ ] `QUICKSTART.md` - Quick start guide
- [ ] `TESTING.md` - Testing guide
- [ ] `ARCHITECTURE.md` - Architecture details
- [ ] `PROJECT_SUMMARY.md` - Project summary

**Scripts:**
- [ ] `test-api.ps1` - Test automation script

**Properties:**
- [ ] `Properties/launchSettings.json` - Launch configuration

---

## 🔧 Build & Run Checklist

### 1. Restore Packages
```powershell
cd d:\Practices\Office-Work\headless-api
dotnet restore
```
- [ ] Command runs without errors
- [ ] All packages restored successfully

### 2. Build Project
```powershell
dotnet build
```
- [ ] Build succeeds
- [ ] No compilation errors
- [ ] 0 Warnings (ideally)

### 3. Run Application
```powershell
dotnet run
```
- [ ] Application starts
- [ ] Displays listening URLs
- [ ] No startup errors
- [ ] Shows: `http://localhost:5000` and `https://localhost:5001`

---

## 🧪 Testing Checklist

### 1. Health Check
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/health" -SkipCertificateCheck
```
**Expected Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2025-11-18T..."
}
```
- [ ] Health endpoint responds
- [ ] Status is "Healthy"

### 2. Swagger UI
Navigate to: `https://localhost:5001/swagger`

- [ ] Swagger page loads
- [ ] Shows "ConfigurationApi" title
- [ ] Shows `/api/configuration/transform` endpoint
- [ ] Shows `/api/configuration/health` endpoint

### 3. Test with Sample Data
```powershell
.\test-api.ps1
```
- [ ] Script runs successfully
- [ ] Health check passes
- [ ] Transformation succeeds
- [ ] Output file created: `output-request-1.json`

### 4. Validate Sample Output
```powershell
$output = Get-Content "output-request-1.json" -Raw | ConvertFrom-Json
$output.context.market
```
**Expected:** `USA_INT_Market`

- [ ] Output file contains valid JSON
- [ ] Contains `context` object
- [ ] Contains `items` array
- [ ] Contains `metadata` object

---

## 🎯 Transformation Testing

### 1. Test with Provided Sample
- [ ] Open Swagger UI: `https://localhost:5001/swagger`
- [ ] Click on POST `/api/configuration/transform`
- [ ] Click "Try it out"
- [ ] Paste content from `TestData/sample-request-2.json`
- [ ] Click "Execute"
- [ ] Verify Response Code: 200
- [ ] Verify response contains transformed data

### 2. Test with Your Request-2.json
```powershell
$json = Get-Content "C:\Users\risha\OneDrive\Desktop\Request-2.json" -Raw
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/configuration/transform" `
    -Method Post `
    -ContentType "application/json" `
    -Body $json `
    -SkipCertificateCheck
```
- [ ] Command executes successfully
- [ ] Response received
- [ ] Response has expected structure

### 3. Verify Transformation
Check key fields in response:
- [ ] `context.market` has value from input
- [ ] `context.segment` has value from input
- [ ] `context.currency` has value from input
- [ ] `items` array has at least one item
- [ ] `items[0].offerId` matches configured item ID
- [ ] `metadata.createdBy` has creator info

---

## 🐛 Troubleshooting Checklist

### If Build Fails:
- [ ] Verify .NET 8 SDK is installed: `dotnet --version`
- [ ] Check all `.cs` files are present
- [ ] Try: `dotnet clean` then `dotnet build`

### If Run Fails:
- [ ] Check if port 5000/5001 is already in use
- [ ] Try different ports in `Properties/launchSettings.json`
- [ ] Check Windows Firewall settings

### If Test Fails:
- [ ] Verify API is running: `dotnet run`
- [ ] Check URL in test command
- [ ] Verify input JSON is valid
- [ ] Check API logs for error details

### If Transformation is Wrong:
- [ ] Verify input JSON structure matches Request-2 format
- [ ] Check `Mappers/ConfigurationMappingProfile.cs` for mappings
- [ ] Review API logs for transformation errors
- [ ] Compare with expected output in `TestData/`

---

## 📊 Verification Tests

### Test 1: Context Mapping
**Input:** Request-2 with commerceContext
**Expected Output:** Request-1 with context containing same values

- [ ] Market value matches
- [ ] Segment value matches
- [ ] Currency value matches
- [ ] Language value matches
- [ ] Region value matches
- [ ] Country value matches

### Test 2: Items Mapping
**Input:** Request-2 with configuredItem and selections
**Expected Output:** Request-1 with items array

- [ ] Items array exists
- [ ] offerId matches configuredItem.id
- [ ] scope matches
- [ ] configuredSelections exist

### Test 3: Selection Groups
**Input:** Request-2 with selectionGroups
**Expected Output:** Request-1 with selectionGroups in items

- [ ] Selection groups mapped
- [ ] Only selected items included
- [ ] IDs match

### Test 4: Metadata
**Input:** Request-2 with authoring.createdBy
**Expected Output:** Request-1 with metadata.createdBy

- [ ] Metadata object exists
- [ ] createdBy has name
- [ ] Name has first property with value

---

## ✨ Success Criteria

All items below should be true:
- [ ] All files present and correct
- [ ] Project builds without errors
- [ ] Application runs successfully
- [ ] Health check endpoint works
- [ ] Swagger UI is accessible
- [ ] Test script runs successfully
- [ ] Sample transformation works correctly
- [ ] Your Request-2.json transforms successfully
- [ ] Output matches expected Request-1 format
- [ ] All key fields are properly mapped

---

## 📝 Final Steps

Once all checks pass:
1. [ ] Save the output for reference
2. [ ] Document any custom changes needed
3. [ ] Consider version control (git init)
4. [ ] Review documentation for deployment options
5. [ ] Plan for production deployment (if needed)

---

## 🎉 Completion

If all items are checked, your Configuration API is:
- ✅ Fully installed
- ✅ Properly configured
- ✅ Successfully tested
- ✅ Ready for use

**Next Steps:**
- Integrate with your application
- Add custom mappings as needed
- Deploy to production environment
- Monitor and maintain

---

## 📞 Support Resources

- **README.md** - Complete documentation
- **QUICKSTART.md** - Fast setup guide
- **TESTING.md** - Detailed testing
- **ARCHITECTURE.md** - Technical details
- **PROJECT_SUMMARY.md** - Overview

For issues, review the documentation files or check the code comments.

---

**Last Updated:** November 18, 2025
**Version:** 1.0.0
**Status:** Production Ready

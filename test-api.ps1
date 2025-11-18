# Test Script for Configuration API
# This script tests the transformation endpoint with sample data

param(
    [string]$BaseUrl = "https://localhost:5001",
    [string]$InputFile = "TestData\sample-txcomit-response.json",
    [string]$OutputFile = "output-headless-api-request.json"
)

Write-Host "=== Configuration API Test Script ===" -ForegroundColor Cyan
Write-Host ""

# Check if input file exists
if (-not (Test-Path $InputFile)) {
    Write-Host "Error: Input file '$InputFile' not found!" -ForegroundColor Red
    exit 1
}

# Test 1: Health Check
Write-Host "Test 1: Health Check" -ForegroundColor Yellow
try {
    $healthResponse = Invoke-RestMethod -Uri "$BaseUrl/api/configuration/health" -SkipCertificateCheck
    Write-Host "✓ Health check passed" -ForegroundColor Green
    Write-Host "  Status: $($healthResponse.status)" -ForegroundColor Gray
    Write-Host "  Timestamp: $($healthResponse.timestamp)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Health check failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "  Make sure the API is running with 'dotnet run'" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Test 2: Transform Request
Write-Host "Test 2: Transform Configuration" -ForegroundColor Yellow
try {
    $json = Get-Content $InputFile -Raw
    Write-Host "  Reading input from: $InputFile" -ForegroundColor Gray
    
    $response = Invoke-RestMethod -Uri "$BaseUrl/api/configuration/transform" `
        -Method Post `
        -ContentType "application/json" `
        -Body $json `
        -SkipCertificateCheck
    
    Write-Host "✓ Transformation successful" -ForegroundColor Green
    
    # Display key information
    Write-Host ""
    Write-Host "Response Summary:" -ForegroundColor Cyan
    Write-Host "  Market: $($response.context.market)" -ForegroundColor Gray
    Write-Host "  Segment: $($response.context.segment)" -ForegroundColor Gray
    Write-Host "  Currency: $($response.context.currency)" -ForegroundColor Gray
    Write-Host "  Language: $($response.context.language)" -ForegroundColor Gray
    Write-Host "  Items Count: $($response.items.Count)" -ForegroundColor Gray
    
    if ($response.items.Count -gt 0) {
        Write-Host "  Offer ID: $($response.items[0].offerId)" -ForegroundColor Gray
        Write-Host "  Quantity: $($response.items[0].quantity)" -ForegroundColor Gray
    }
    
    # Save to file
    $response | ConvertTo-Json -Depth 10 | Out-File $OutputFile
    Write-Host ""
    Write-Host "✓ Output saved to: $OutputFile" -ForegroundColor Green
    
} catch {
    Write-Host "✗ Transformation failed: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
    exit 1
}

Write-Host ""
Write-Host "=== All Tests Passed ===" -ForegroundColor Green
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "  1. Review the output file: $OutputFile" -ForegroundColor Gray
Write-Host "  2. Visit Swagger UI: $BaseUrl/swagger" -ForegroundColor Gray
Write-Host "  3. Try with your own Request-2.json file" -ForegroundColor Gray
Write-Host ""

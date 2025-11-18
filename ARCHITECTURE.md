# Architecture and Data Flow

## 🏗️ Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                         Client Request                          │
│                    (Request-2 JSON Format)                      │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                    ConfigurationController                      │
│                 POST /api/configuration/transform               │
│                                                                 │
│  • Receives Request2Root object                                │
│  • Validates input                                             │
│  • Calls AutoMapper                                            │
│  • Returns Request1Root object                                 │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                      ConfigurationMappingProfile                │
│                         (AutoMapper)                            │
│                                                                 │
│  Maps:                                                          │
│  • CommerceContext → Context                                    │
│  • ConfiguredItem → Items                                       │
│  • SelectionGroups → SelectionGroups                           │
│  • Authoring → Metadata                                        │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                         Client Response                         │
│                    (Request-1 JSON Format)                      │
└─────────────────────────────────────────────────────────────────┘
```

---

## 📊 Data Transformation Flow

### Input: Request-2 Structure
```
Request2Root
├── snapshotRequest
│   ├── commerceContext
│   │   ├── market: "USA_INT_Market"
│   │   ├── segment: "NGOV"
│   │   ├── currency: "USD"
│   │   ├── language: "en"
│   │   ├── region: "AMER"
│   │   └── country: "US"
│   │
│   └── configuredSelections
│       ├── id: "83"
│       ├── scope: "ConfigurableOffer"
│       ├── requestType: "Full"
│       └── selectionGroups[]
│           ├── id: "KJ8139"
│           └── selections[]
│               ├── id: "HDH3FN"
│               └── selected: true
│
└── configuredItem
    ├── id: "83"
    ├── name: "Dell Pro Tower Desktop"
    └── authoring
        └── createdBy: "E940575"
```

### Output: Request-1 Structure
```
Request1Root
├── context
│   ├── market: "USA_INT_Market"
│   ├── segment: "NGOV"
│   ├── currency: "USD"
│   ├── language: "en"
│   ├── region: "AMER"
│   ├── country: "US"
│   └── sourceAppName: "offer_preview_tool"
│
├── items[]
│   └── [0]
│       ├── offerId: "83"
│       ├── scope: "ConfigurableOffer"
│       ├── quantity: 1
│       └── configuredSelections[]
│           └── [0]
│               ├── id: "83"
│               ├── requestType: "Full"
│               ├── scope: "ConfigurableOffer"
│               └── selectionGroups[]
│                   └── [0]
│                       ├── id: "KJ8139"
│                       └── selections[]
│                           └── [0]
│                               ├── id: "HDH3FN"
│                               ├── selected: true
│                               └── dimensions
│                                   └── quantity: { value: 1 }
│
└── metadata
    └── createdBy
        └── name
            └── first: "E940575"
```

---

## 🔄 Mapping Rules

### 1. Context Mapping
```
Request-2                           →  Request-1
─────────────────────────────────────────────────────────────
commerceContext.market              →  context.market
commerceContext.segment             →  context.segment
commerceContext.currency            →  context.currency
commerceContext.language            →  context.language
commerceContext.region              →  context.region
commerceContext.country             →  context.country
commerceContext.storeId             →  context.storeId
commerceContext.sourceApplicationName → context.sourceAppName
```

### 2. Items Mapping
```
Request-2                           →  Request-1
─────────────────────────────────────────────────────────────
configuredItem.id                   →  items[0].offerId
configuredSelections.scope          →  items[0].scope
[Default: 1]                        →  items[0].quantity
configuredSelections                →  items[0].configuredSelections[0]
```

### 3. Selection Groups Mapping
```
Request-2                           →  Request-1
─────────────────────────────────────────────────────────────
selectionGroups[].id                →  selectionGroups[].id
selections[].id                     →  selections[].id
selections[].selected               →  selections[].selected
[Default: 1]                        →  selections[].dimensions.quantity.value
```

### 4. Metadata Mapping
```
Request-2                           →  Request-1
─────────────────────────────────────────────────────────────
authoring.createdBy                 →  metadata.createdBy.name.first
```

---

## 🎯 Class Hierarchy

### Request-2 Models
```
Request2Models.cs (220+ lines)
├── Request2Root
├── SnapshotRequest
├── CommerceContext
├── ConfiguredSelections
├── SelectionGroup
├── Selection
├── ConfiguredItem
├── Authoring
├── ItemType
├── ComponentSelection
├── Component
├── ComponentDetail
├── Property
├── Dimensions
└── ... (15+ more classes)
```

### Request-1 Models
```
Request1Models.cs (280+ lines)
├── Request1Root
├── Context
├── Item
├── ConfiguredSelection
├── SelectionGroup
├── Selection
├── Dimensions
├── Customer
├── Address
├── Shipment
├── Payment
├── Metadata
└── ... (20+ more classes)
```

---

## 🔍 Key Design Decisions

### 1. **Model Separation**
- Request-1 and Request-2 models in separate namespaces
- Prevents naming conflicts
- Clear separation of concerns

### 2. **AutoMapper Usage**
- Declarative mapping configuration
- Easy to maintain and extend
- Reduces boilerplate code

### 3. **Nullable Properties**
- All reference types nullable (`string?`)
- Handles missing data gracefully
- Follows .NET 8 nullable reference types

### 4. **Default Values**
- Quantity defaults to 1
- Null for optional customer/shipping data
- Empty lists vs null for collections

### 5. **Selection Filtering**
- Only includes items where `selected = true`
- Reduces output size
- Matches expected behavior

---

## 📈 Processing Steps

```
Step 1: Receive Request
   ↓
   └─→ Deserialize JSON to Request2Root
   
Step 2: Validate Input
   ↓
   └─→ Check for null values
   
Step 3: Map Context
   ↓
   └─→ CommerceContext → Context
   
Step 4: Map Items
   ↓
   ├─→ Extract configuredItem.id
   ├─→ Extract configuredSelections
   └─→ Filter selected items
   
Step 5: Map Metadata
   ↓
   └─→ Extract authoring info
   
Step 6: Build Response
   ↓
   └─→ Construct Request1Root
   
Step 7: Serialize & Return
   ↓
   └─→ Return JSON response
```

---

## 🛠️ Extension Points

### Add Customer Mapping
```csharp
private Customer? MapCustomer(Request2Root src)
{
    // Extract customer info from Request-2
    // Map to Customer object
    return new Customer { ... };
}
```

### Add Shipment Mapping
```csharp
private Shipment? MapShipment(Request2Root src)
{
    // Extract shipping info from Request-2
    // Map to Shipment object
    return new Shipment { ... };
}
```

### Custom Value Transformations
```csharp
CreateMap<Request2.Property, Request1.Property>()
    .ForMember(dest => dest.Value, 
        opt => opt.MapFrom(src => TransformValue(src.Value)));
```

---

## 🔐 Security Considerations

1. **Input Validation**
   - Model validation attributes can be added
   - Null checks in controller

2. **HTTPS Enforced**
   - Default in development
   - Configure for production

3. **Error Handling**
   - No sensitive data in error messages
   - Detailed logging for debugging

4. **CORS** (if needed)
   - Configure in Program.cs
   - Restrict to specific origins

---

## 📦 Deployment Options

### Option 1: Local IIS
```bash
dotnet publish -c Release
# Deploy to IIS with .NET 8 runtime
```

### Option 2: Azure App Service
```bash
dotnet publish -c Release
# Deploy to Azure using VS or CLI
```

### Option 3: Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
COPY published/ /app
ENTRYPOINT ["dotnet", "ConfigurationApi.dll"]
```

### Option 4: Self-Hosted
```bash
dotnet run --urls="http://0.0.0.0:5000"
```

---

## 📊 Performance Considerations

- **AutoMapper** - Compiled mappings for performance
- **Memory** - Streams for large JSON (if needed)
- **Caching** - Can cache mapping configurations
- **Async** - Controller methods are async-ready

---

## 🧪 Testing Strategy

1. **Unit Tests** - Test individual mappers
2. **Integration Tests** - Test full transformation
3. **Sample Data** - Provided in TestData/
4. **Swagger** - Interactive testing
5. **PowerShell Script** - Automated testing

---

This architecture provides a clean, maintainable solution for transforming
between the two JSON formats with room for growth and customization.

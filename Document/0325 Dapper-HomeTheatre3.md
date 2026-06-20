## Enterprise ASP.NET Core .NET 10 + Dapper + SQL Server API

**Folder Name :** HomeTheatre3
**Solution Name:**  `HomeTheatre3`

### Project Names
```
HomeTheatre3.API

HomeTheatre3.Application

HomeTheatre3.Domain

HomeTheatre3.Infrastructure
```
### Step 1: Create Main Folder
```bash
mkdir HomeTheatre3

cd HomeTheatre3
```
Verify : 
```
C:\Anand\project\HomeTheatre3
```

### Step 2: Create Solution
```bash
dotnet new sln -n HomeTheatre3
```
This creates:
```
HomeTheatre3.sln
```
### Step 3: Create Projects

#### API Project
```bash
dotnet new webapi -n HomeTheatre3.API
```
#### Domain Project
```
dotnet new classlib -n HomeTheatre3.Domain
```

#### Application Project
```bash
dotnet new classlib -n HomeTheatre3.Application
```
#### Infrastructure Project
```
dotnet new classlib -n HomeTheatre3.Infrastructure
```

### Step 4: Folder Structure

You should now have:
```
HomeTheatre3

│   HomeTheatre3.sln

├── HomeTheatre3.API

│   └── HomeTheatre3.API.csproj

├── HomeTheatre3.Application

│   └── HomeTheatre3.Application.csproj

├── HomeTheatre3.Domain

│   └── HomeTheatre3.Domain.csproj

└── HomeTheatre3.Infrastructure

    └── HomeTheatre3.Infrastructure.csproj
```

### Step 5: Add Projects to Solution
```bash
dotnet sln add HomeTheatre3.API

dotnet sln add HomeTheatre3.Application

dotnet sln add HomeTheatre3.Domain

dotnet sln add HomeTheatre3.Infrastructure
```
Verify : 
```
`dotnet sln list`
```

Expected:
```
HomeTheatre3.API

HomeTheatre3.Application

HomeTheatre3.Domain

HomeTheatre3.Infrastructure
```

### Step 6: Add Project References

####  API
```bash
dotnet add HomeTheatre3.API reference HomeTheatre3.Application

dotnet add HomeTheatre3.API reference HomeTheatre3.Infrastructure
```
Application
```bash
dotnet add HomeTheatre3.Application reference HomeTheatre3.Domain
```

Infrastructure
```bash
dotnet add HomeTheatre3.Infrastructure reference HomeTheatre3.Domain

dotnet add HomeTheatre3.Infrastructure reference HomeTheatre3.Application
```
### Step 7: Verify References
```bash
dotnet list HomeTheatre3.API reference
```
Expected : 
```bash
..\HomeTheatre3.Application\HomeTheatre3.Application.csproj

..\HomeTheatre3.Infrastructure\HomeTheatre3.Infrastructure.csproj
```

### Step 8: Install Packages

#### API
```bash
cd HomeTheatre3.API

dotnet add package Swashbuckle.AspNetCore
```

#### Infrastructure
```
cd ..  
  
cd HomeTheatre3.Infrastructure
```

Install:

```
dotnet add package Dapper

dotnet add package Microsoft.Data.SqlClient

dotnet add package Microsoft.Extensions.Configuration

dotnet add package Microsoft.Extensions.Configuration.Abstractions
```

###  Step 9: Verify API csproj

Open:
```
HomeTheatre3.API.csproj
```
It must be:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>

    <TargetFramework>net10.0</TargetFramework>

    <Nullable>enable</Nullable>

    <ImplicitUsings>enable</ImplicitUsings>

  </PropertyGroup>

  <ItemGroup>

    <ProjectReference Include="..\HomeTheatre3.Application\HomeTheatre3.Application.csproj" />

    <ProjectReference Include="..\HomeTheatre3.Infrastructure\HomeTheatre3.Infrastructure.csproj" />

  </ItemGroup>

</Project>
```

**Important**

Use
```
Microsoft.NET.Sdk.Web
```
Not 
```
Microsoft.NET.Sdk
```

Otherwise
```
ControllerBase not found

ApiController not found

Route not found

IActionResult not found
```

#### Step 10: Program.cs

```
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

### Step 11: Controller
```
using Microsoft.AspNetCore.Mvc;

namespace HomeTheatre3.API.Controllers;

[ApiController]

[Route("api/[controller]")]

public class HomeTheatreController
    : ControllerBase
{
    [HttpGet]

    public IActionResult Get()
    {
        return Ok("Home Theatre API Working");
    }
}
```
### Step 11: Controller

```
using Microsoft.AspNetCore.Mvc;

namespace HomeTheatre3.API.Controllers;

[ApiController]

[Route("api/[controller]")]

public class HomeTheatreController
    : ControllerBase
{
    [HttpGet]

    public IActionResult Get()
    {
        return Ok("Home Theatre API Working");
    }
}
```
### Step 12: Build

Go to solution folder:
```
`cd C:\Anand\project\HomeTheatre3`
```
Run :
```
dotnet clean

dotnet restore

dotnet build
```
Expected :
```
HomeTheatre3.Domain succeeded

HomeTheatre3.Application succeeded

HomeTheatre3.Infrastructure succeeded

HomeTheatre3.API succeeded

Build succeeded.
```

### Final Recommended Structure
```
HomeTheatre3

├── HomeTheatre3.API
│
│   ├── Controllers
│   ├── Middleware
│   ├── Program.cs
│   └── appsettings.json
│
├── HomeTheatre3.Application
│
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── HomeTheatre3.Domain
│
│   └── Entities
│
└── HomeTheatre3.Infrastructure
│
│   ├── Data
│   └── Repositories
```



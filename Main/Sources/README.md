# Audio-Philosophie — Web Application

A multi-language Hi-Fi product catalog built with ASP.NET Core 10.0 (MVC + Razor).

## Technology Stack

| Component | Details |
|-----------|---------|
| Framework | ASP.NET Core 10.0 (MVC) |
| Database | MySQL 8+ |
| ORM | Entity Framework Core 10.0.1 |
| MySQL Driver | MySql.EntityFrameworkCore 10.0.1 |
| Logging | log4net 2.0.15 |
| Authentication | Cookie-based sessions |
| Architecture | 3-layer: `SoundSystem` / `Model` / `Persistent` |

## Project Structure

```
Sources/
├── SoundSystem/          # Web application (MVC + API)
├── Model/                # Domain entities & EF Core models
├── Persistent/           # Repositories & DbContext
├── Dockerfile            # Multi-stage Docker build
└── SoundSystem.sln
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL 8.0+ server running on `localhost:3306`
- Database `sound_system` created

## Configuration

Edit `SoundSystem/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=sound_system;Uid=root;Pwd=<password>;SslMode=Disabled;"
  },
  "AppSettings": {
    "PageSize": "10",
    "FileUploadPath": "~/Content/Uploads/",
    "FileUploadPhisicalPath": "",
    "HostName": "localhost"
  }
}
```

## Running Locally

```bash
cd Sources
dotnet run --project SoundSystem/SoundSystem.csproj
```

App starts at `http://localhost:5000`.

## Running with Docker

```bash
# Build
docker build -t soundsystem .

# Run (replace password)
docker run -d -p 8080:8080 --name soundsystem \
  -e "ConnectionStrings__DefaultConnection=Server=host.docker.internal;Port=3306;Database=sound_system;Uid=root;Pwd=<password>;SslMode=Disabled;" \
  soundsystem
```

App available at `http://localhost:8080`.

## Public Routes

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/` | Home / landing page |
| GET | `/products` | All product categories |
| GET | `/products/{id}/{slug}` | Products in a category |
| GET | `/product/{id}/{slug}` | Product detail page |
| GET | `/contacts` | Contact page |
| GET | `/home/htmlpage?codeName=X` | Dynamic HTML content page |

## REST API Endpoints

Base path: `/api/v1/`

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/v1/category/get` | All categories |
| GET | `/api/v1/category/{id}` | Single category |
| GET | `/api/v1/items/getitemsbycategory/{id}` | Items in a category |
| GET | `/api/v1/items/getitems/{id}` | Single product |

JSON responses use **PascalCase** property names.

## Database Entities

| Entity | Description |
|--------|-------------|
| `Items` | Products with name, description, tech specs |
| `Category` | Product categories with multi-language translations |
| `Photos` | Product images (supports multiple per product, main flag) |
| `Features` | Product specification key-value pairs |
| `Series` | Product series grouping |
| `Version` | Product version tracking |
| `Videos` | Video attachments |
| `HtmlContents` | Editable HTML content blocks |
| `Navigations` | Navigation menu items |
| `SocialButtons` | Social media link buttons |
| `Language` | Supported interface languages |

## Multi-Language Support

Categories and HTML content blocks support translations in:
- German (`de`)
- Russian (`ru`)
- Ukrainian (`uk`)

## Static File Uploads

Product and category images are stored under:
```
Content/Uploads/Sites/images/items/booster/
Content/Uploads/Sites/images/categories/
```

## Building & Testing

```bash
# Restore & build
dotnet build SoundSystem.sln

# Publish for production
dotnet publish SoundSystem/SoundSystem.csproj -c Release -o ./publish
```

## Linux / Docker Notes

The Linux filesystem is **case-sensitive**. All image file references and upload paths must use the exact casing: `Content/Uploads/Sites/...`.

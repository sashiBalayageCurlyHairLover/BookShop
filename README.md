# BookShop Application

## Project Description
BookShop is a comprehensive web application designed for managing an online bookstore. It allows users to browse, buy, and sell books, pens, and papers. The application features a dedicated Administration area for managing contact messages and a Shop area for commerce.

### Key Features:
- **User Authentication**: Secure login and registration for customers and administrators.
- **Product Management**: Add, edit, and delete books, pens, and papers.
- **Commerce**: Buy and sell items, with tracking of user-specific purchases.
- **Search & Filtering**: Quickly find products by title, description, color, or manufacturer.
- **Pagination**: Efficiently browse large catalogs of items.
- **Contact System**: Users can send messages to the store administration.
- **Admin Area**: Specialized interface for administrators to manage contact messages.

## Architecture
The application follows a **Clean Architecture** pattern, separated into three main layers:

- **Back-end**: Built with **ASP.NET Core 6.0 MVC**.
  - **BookShop.Core**: Contains business logic, service interfaces, and view models.
  - **BookShop.Infrastructure**: Handles data access, database models, and Entity Framework Core configuration.
- **Front-end**: Server-side rendering using **Razor Pages**, styled with **Bootstrap 5**.
- **Database**: **Microsoft SQL Server** (configured via Entity Framework Core).
- **Testing**: Unit tests implemented with **NUnit** in the `BookShop.Tests` project.

## Database Schema Design
The database consists of the following main tables:

- **AspNetUsers**: Identity table for user management.
- **Books**: Stores book details (Title, Description, PublishDate, AuthorId).
- **Pens**: Stores pen details (PenColor, Manufacturer, InkCapacity, OwnerId).
- **Papers**: Stores paper details (Size, Color, Manufacturer, OwnerId).
- **BookBuyers, PenBuyers, PaperBuyers**: Join tables for tracking purchases (User-Product relationship).
- **ContactMessages**: Stores messages from users to the admin.

### Relationships:
- `Books`, `Pens`, and `Papers` have a Many-to-One relationship with `AspNetUsers` (Owner/Author).
- `BookBuyers`, `PenBuyers`, and `PaperBuyers` facilitate a Many-to-Many relationship between `AspNetUsers` and products.
- `ContactMessages` have a Many-to-One relationship with `AspNetUsers` (Sender).

## Local Development Setup Guide
1. **Prerequisites**:
   - .NET 6.0 SDK or later.
   - SQL Server (LocalDB or Express).
2. **Clone the repository**.
3. **Database Configuration**:
   - Update the connection string in `BookShop/appsettings.json` if necessary.
4. **Initialize Database**:
   - Run `dotnet ef database update` from the `BookShop` directory to apply migrations and seed data.
5. **Run the Application**:
   - Execute `dotnet run --project BookShop/BookShop.csproj`.
   - Access the app at `https://localhost:7219` or `http://localhost:5288`.

## Key Folders and Files
- `/BookShop/Areas/Admin`: Controllers and Views for administrative tasks.
- `/BookShop/Areas/Shop`: Main commerce logic (Books, Pens, Papers).
- `/BookShop.Core/Services`: Business logic implementations.
- `/BookShop.Infrastructure/Data`: DbContext, Database Models, and Data Constants.
- `/BookShop.Infrastructure/Data/DataConstants.cs`: Centralized configuration and role names.
- `/BookShop.Tests`: NUnit test suites for core services.
- `Program.cs`: Application entry point and service/middleware configuration.

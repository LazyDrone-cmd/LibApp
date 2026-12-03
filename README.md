# LibApp — setup instructions

## Requirements
- Visual Studio 2022 with the ".NET desktop development" workload
- .NET 8 SDK
- MySQL Server 8.0 (running locally)
- Optional: MySQL Workbench

## 1. Configure MySQL
Create the database in MySQL Workbench:

```sql
CREATE DATABASE libapp_db;
```

Open `Data/ApplicationDbContext.cs` and replace `YOUR_PASSWORD` in the connection string with your local MySQL password.

## 2. Open and build
Open `LibApp.csproj` in Visual Studio. Wait for NuGet restore, then Build > Build Solution.

## 3. Create the first migration (tables only)
Keep the `SeedData` block commented in `ApplicationDbContext.OnModelCreating`.

Open Tools > NuGet Package Manager > Package Manager Console.
Set Default project to `LibApp`, then run:

```powershell
Add-Migration CreateBaseTables
Update-Database
```

## 4. Create the second migration (seed records)
In `Data/ApplicationDbContext.cs`, uncomment the entire `SeedData` block.
Then run:

```powershell
Add-Migration SeedData
Update-Database
```

The database should now contain 3 authors, 3 genres and 6 books.

## 5. Run
Press F5. The app opens with Genres, Authors and Books tabs.

## Notes
- The app uses local MySQL only. No AWS, LocalStack, Docker or KillerCoda is required.
- ISBN is included because the assignment requires duplicate ISBN validation, even though it was omitted from the initial Book field list.
- Do not delete the generated Migrations folder after applying migrations.
- This is a simple educational app; the connection string is intentionally kept in the context to make local setup straightforward. Do not publish a real password to a public repository.

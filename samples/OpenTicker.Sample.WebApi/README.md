### To have in consideration if something goes wrong with this sample project

- One problem you might have is related to EF migrations missing/out of date.
Fixing instructions:
1. Make sure your terminal is located in the `OpenTicker.Sample.WebApi` folder.
2. `dotnet ef migrations add <migration-name>`. This makes sure that you have the latest version.
3. `dotnet ef database update`. This makes sure that the latest migration you've added is applied.
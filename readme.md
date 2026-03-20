# Time Tracker

A single-user Blazor time tracking application.

## Installing to a local folder

### Prerequisites

- [.NET 10 SDK or Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)

### Steps

1. **Publish the app to a folder**

   ```powershell
   dotnet publish src/TimeTracker.Web/TimeTracker.Web.csproj -c Release -o C:\Apps\TimeTracker
   ```

   Replace `C:\Apps\TimeTracker` with any folder you prefer.

2. **Run the app**

   ```powershell
   cd C:\Apps\TimeTracker
   dotnet TimeTracker.Web.dll
   ```

   The app will start and create a `data/` subfolder containing `timetracker.db` automatically on first run.

3. **Open in your browser**

   Navigate to `http://localhost:5000` (or the URL shown in the terminal).

### Running on a custom port

Set the `ASPNETCORE_URLS` environment variable before starting:

```powershell
$env:ASPNETCORE_URLS = "http://localhost:8080"
dotnet TimeTracker.Web.dll
```

### Updating

To update to a newer version, publish again to the same folder:

```powershell
dotnet publish src/TimeTracker.Web/TimeTracker.Web.csproj -c Release -o C:\Apps\TimeTracker
```

The existing `timetracker.db` file will not be overwritten. Any new migrations are applied automatically on startup.

---

icons - [bootstrap icons](https://icons.getbootstrap.com/)

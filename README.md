# PH Autoparts Inventory (MVP)

A simple autoparts inventory app built with Blazor (C#) and local SQLite.
It includes a public catalog, a part detail page with images, and an admin
panel protected by a basic password. Designed as a fast, easy-to-maintain MVP.

## Requirements

- .NET 9 SDK
- SQLite (not required to run the app)

## Configuration

This app reads settings from environment variables. You can export them in
your terminal or use a `.env` file as reference.

Required variables:

- `ConnectionStrings__Inventory` (example: `Data Source=inventory.db`)
- `Admin__Password` (admin panel password)

Quick example:

```bash
export ConnectionStrings__Inventory="Data Source=inventory.db"
export Admin__Password="your-password"
```

## Run locally

```bash
dotnet restore
dotnet run
```

The app will be available at:

- http://localhost:5000 or http://localhost:5001 (depends on your settings)

## Main routes

- `/` or `/inventario` : public inventory list
- `/inventario/{id}` : part detail with image
- `/inventario/admin` : admin panel (requires password)

## Images

Images are stored in `wwwroot/uploads/` and only the path is saved in the DB.

## Docker

Build the image:

```bash
docker build -t ph-autoparts .
```

Run:

```bash
docker run -p 8080:8080 \
  -e ConnectionStrings__Inventory="Data Source=inventory.db" \
  -e Admin__Password="your-password" \
  ph-autoparts
```

Then open:

- http://localhost:8080

## Notes

- Single-user MVP with room to grow into multi-user.
- Security is intentionally minimal and can be expanded later.

## License

Free to use under the MIT license.

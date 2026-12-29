# PatientCare

A small ASP.NET Core MVC app for keeping patient records, their medical tests and fees.

## Features

- Add, edit and delete patients, with a picture and admission status
- Link several tests to a patient
- Add, view, edit and delete tests (new tests are saved through a stored procedure)
- Fee summary: patient count, highest, lowest, total and average fee
- Picture upload limited to JPG, PNG or GIF up to 2 MB
- Anti-forgery protection on every form post

## Tech stack

- ASP.NET Core MVC on .NET 9
- Entity Framework Core 9 (Code First migrations)
- SQL Server
- Bootstrap 5, Font Awesome 4.7, jQuery

## How to run

Requirements: the .NET 9 SDK and SQL Server Express (or any other SQL Server).

```bash
git clone https://github.com/habibnstu/PatientCare-Management-App.git
cd PatientCare-Management-App
dotnet run --project PatientCare.csproj
```

Open http://localhost:5200. In Visual Studio, open `PatientCare.sln` and press `F5`.

## Database

The connection string is `ConnectionStrings:Default` in `appsettings.json`. It points to `.\SQLEXPRESS`.
Change it to match your server, for example `.` for a default instance.

On first run the app creates the `PatientCareDB` database, applies the migrations and adds a few sample
tests. No manual `dotnet ef` step is needed.

## Limitations

This is a learning demo. It has no login, so anyone who can reach the site can read and change the data.
Do not use it for real patient information. It has no automated tests.

## Author

Md. Habibur Rahman: [GitHub](https://github.com/habibnstu), [LinkedIn](https://www.linkedin.com/in/habibnstu/)

## License

MIT. See [LICENSE](LICENSE).

# GiveAid

## SQL Server

The app uses Entity Framework Core with SQL Server. By default, it connects to `JUNAID\SQLEXPRESS` using Windows authentication and creates the `GiveAid` database and its tables on first startup. Startup also applies an idempotent additive schema update for supporter professional details, donation transaction metadata, friend invitations and programme interests.

To use another SQL Server, set the `ConnectionStrings__GiveAidDb` environment variable to a connection string for that server. For example:

```powershell
$env:ConnectionStrings__GiveAidDb = "Server=localhost;Database=GiveAid;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run
```

The SQL Server instance must be running and the Windows account running the app must have permission to create the database. For future production schema changes, introduce and apply EF Core migrations rather than relying on `EnsureCreated` and the current additive startup update.

## Donations

The donation form is a demonstration flow. It validates the selected credit/debit type, supported card brand, Luhn checksum, expiry and security-code length on the server, then records a simulated approval, transaction reference, card type/brand and last four digits. It never saves the card number or security code and does not charge a card. Use a PCI-compliant payment provider and tokenized checkout before accepting real payments; do not treat this simulation as payment processing.

## Friend invitations

Invitation emails are delivered through SMTP. Configure the following environment variables before using the invite form:

```powershell
$env:Mail__Smtp__Host = "smtp.example.org"
$env:Mail__Smtp__Port = "587"
$env:Mail__Smtp__EnableSsl = "true"
$env:Mail__Smtp__Username = "smtp-user"
$env:Mail__Smtp__Password = "smtp-password"
$env:Mail__FromAddress = "hello@example.org"
$env:Mail__FromName = "GiveAid"
$env:Mail__SiteUrl = "https://giveaid.org"
dotnet run
```

Keep SMTP credentials in environment variables or a secret store, not in source control. Invitation attempts and their delivery status are retained in the database; a failed delivery is reported to the user.

Supporter registration stores personal and professional contact details as a profile. It does not create login credentials or provide account authentication.

using GiveAid.Data;
using GiveAid.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<InvitationEmailSender>();
builder.Services.AddDbContext<GiveAidDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GiveAidDb")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GiveAidDbContext>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync("""
        IF COL_LENGTH('dbo.Supporters', 'Profession') IS NULL
            ALTER TABLE dbo.Supporters ADD Profession nvarchar(120) NOT NULL CONSTRAINT DF_Supporters_Profession DEFAULT N'';
        IF COL_LENGTH('dbo.Supporters', 'Organization') IS NULL
            ALTER TABLE dbo.Supporters ADD Organization nvarchar(120) NULL;
        IF COL_LENGTH('dbo.DonationPledges', 'PaymentStatus') IS NULL
            ALTER TABLE dbo.DonationPledges ADD PaymentStatus nvarchar(30) NOT NULL CONSTRAINT DF_DonationPledges_PaymentStatus DEFAULT N'PledgeRecorded';
        IF COL_LENGTH('dbo.DonationPledges', 'TransactionReference') IS NULL
            ALTER TABLE dbo.DonationPledges ADD TransactionReference nvarchar(36) NULL;
        IF COL_LENGTH('dbo.DonationPledges', 'CardBrand') IS NULL
            ALTER TABLE dbo.DonationPledges ADD CardBrand nvarchar(20) NULL;
        IF COL_LENGTH('dbo.DonationPledges', 'CardType') IS NULL
            ALTER TABLE dbo.DonationPledges ADD CardType nvarchar(20) NULL;
        IF COL_LENGTH('dbo.DonationPledges', 'CardLastFour') IS NULL
            ALTER TABLE dbo.DonationPledges ADD CardLastFour nvarchar(4) NULL;
        IF COL_LENGTH('dbo.DonationPledges', 'ProcessedAtUtc') IS NULL
            ALTER TABLE dbo.DonationPledges ADD ProcessedAtUtc datetime2 NULL;
        IF OBJECT_ID('dbo.FriendInvitations', 'U') IS NULL
            CREATE TABLE dbo.FriendInvitations (
                Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_FriendInvitations PRIMARY KEY,
                InviterName nvarchar(160) NOT NULL,
                InviterEmail nvarchar(254) NOT NULL,
                RecipientEmail nvarchar(254) NOT NULL,
                DeliveryStatus nvarchar(30) NOT NULL,
                CreatedAtUtc datetime2 NOT NULL
            );
        IF OBJECT_ID('dbo.ProgrammeInterests', 'U') IS NULL
            CREATE TABLE dbo.ProgrammeInterests (
                Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProgrammeInterests PRIMARY KEY,
                FullName nvarchar(120) NOT NULL,
                Email nvarchar(254) NOT NULL,
                Phone nvarchar(30) NULL,
                Programme nvarchar(120) NOT NULL,
                Availability nvarchar(100) NOT NULL,
                Message nvarchar(1000) NULL,
                CreatedAtUtc datetime2 NOT NULL
            );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DonationPledges_TransactionReference' AND object_id = OBJECT_ID('dbo.DonationPledges'))
            EXEC(N'CREATE UNIQUE INDEX IX_DonationPledges_TransactionReference ON dbo.DonationPledges(TransactionReference) WHERE TransactionReference IS NOT NULL');
        """);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

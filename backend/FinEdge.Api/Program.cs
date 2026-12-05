using System.Text;
using FinEdge.Api.Application;
using FinEdge.Api.Domain;
using FinEdge.Api.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var sqlConnection = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(sqlConnection))
{
    builder.Services.AddDbContext<FinEdgeDbContext>(opt => opt.UseSqlServer(sqlConnection));
}
else
{
    builder.Services.AddDbContext<FinEdgeDbContext>(opt => opt.UseInMemoryDatabase("FinEdgePortalDb"));
}

builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILoanPricingService, LoanPricingService>();
builder.Services.AddScoped<ILoanApplicationService, LoanApplicationService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "FinEdge-Dev-Signing-Key-Change-In-Production-32Chars!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "FinEdge.Api",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "FinEdge.Angular",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FinEdgeDbContext>();
    db.Database.EnsureCreated();
    if (!db.LoanApplications.Any())
    {
        db.LoanApplications.AddRange(
            new LoanApplication
            {
                ApplicantName = "Aarav Mehta",
                ApplicantEmail = "aarav.mehta@example.com",
                LoanType = "Home",
                PrincipalAmount = 2500000m,
                TenureMonths = 240,
                AnnualInterestRate = 8.25m,
                MonthlyEmi = 21301.64m,
                CreditScore = 765,
                Status = LoanStatus.Approved,
                ReviewerNotes = "Verified income and credit history."
            },
            new LoanApplication
            {
                ApplicantName = "Priya Nair",
                ApplicantEmail = "priya.nair@example.com",
                LoanType = "Personal",
                PrincipalAmount = 450000m,
                TenureMonths = 36,
                AnnualInterestRate = 11.50m,
                MonthlyEmi = 14839.20m,
                CreditScore = 735,
                Status = LoanStatus.Submitted
            }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AngularClient");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "FinEdge.Api" }));
app.MapControllers();

app.Run();

public partial class Program { }

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using VegetableStore.Api.Data;
using VegetableStore.Api.Models;
using VegetableStore.Api.Services;
using VegetableStore.Api.Settings;


var builder = WebApplication.CreateBuilder(args);

// Configure Gmail settings from configuration
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// Register email service
builder.Services.AddTransient<IEmailService, EmailService>();

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<VegetableStoreDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<AdminSeeder>();


// Add Identity services to the container that will use
// the custom Customer class and IdentityRole for role management.
// Configure password requirements and unique email enforcement.
builder.Services
    .AddIdentity<Customer, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<VegetableStoreDbContext>()
    .AddDefaultTokenProviders();


// Configure JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
})
    .AddJwtBearer("JwtBearer", options =>
{
    //Here we configure the JWT Bearer authentication
 options.TokenValidationParameters = new TokenValidationParameters
 {

     //Check who issued the teoken
     ValidateIssuer = true,

     //checks who tehe token is intended for
     ValidateAudience = true,

     //Reject Expire teokens
     ValidateLifetime = true,

     //verify the signature of the token
     ValidateIssuerSigningKey = true,

     // Set the valid issuer and audience from configuration
     ValidIssuer = builder.Configuration["jwt:issuer"],
     ValidAudience = builder.Configuration["jwt:audience"],
     // Set the security key for token validation
     IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes
            (builder.Configuration["jwt:key"] ?? throw new InvalidOperationException
                 ("JWT key is not configured."))),
     ClockSkew = TimeSpan.Zero // Optional: Set clock skew to zero for immediate expiration
 };
});


var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync();
}




//app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;
using University.Support.Api.Data;
using University.Support.Api.Security;

var builder = WebApplication.CreateBuilder(args);

// ✅ Controllers + JSON cycle fix
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// ✅ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ DB
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

// ✅ Auth (AD / Windows Integrated) – şimdilik localde sorun değil
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    // Development bypass for testing
    options.AddPolicy("AllowAnonymousInDevelopment", policy =>
    {
        policy.RequireAssertion(context => true); // Allow all in development
    });
});

builder.Services.Configure<AdGroupOptions>(builder.Configuration.GetSection("AdGroups"));
builder.Services.AddScoped<IAdRoleMapper, AdRoleMapper>();

var app = builder.Build();

// ✅ Swagger always on
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "University Support API v1");
    c.RoutePrefix = "swagger";
});

app.UseRouting();
app.UseDefaultFiles();
app.UseStaticFiles();

// HTTPS redirect kapalı (uyarı istemiyoruz)
// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ✅ Ensure database is created and migrations applied
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();

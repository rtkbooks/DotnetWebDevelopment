using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

builder.Services.AddSingleton<ApplicationDbContext>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

// ANCHOR: pipeline
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
// ANCHOR_END: pipeline

app.MapPost("/sign-up", (
    SignUpDto request,
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) ||
        string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("Username, name, and password are required.");
    }

    var username = request.Username.Trim();

    lock (dbContext.Users)
    {
        if (dbContext.Users.ContainsKey(username))
        {
            return Results.Conflict("An account with this username already exists.");
        }

        var user = new User(Guid.NewGuid(), username, request.Name.Trim(), "User");
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        dbContext.Users.Add(username, user);
    }

    return Results.Ok();
});

app.MapPost("/sign-in", async (
    SignInDto request,
    HttpContext context,
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("Username and password are required.");
    }

    User? user;
    lock (dbContext.Users)
    {
        dbContext.Users.TryGetValue(request.Username.Trim(), out user);
    }

    if (user is null || passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var identity = new ClaimsIdentity(claims, "Cookies");
    await context.SignInAsync("Cookies", new ClaimsPrincipal(identity));

    return Results.Ok("Signed in");
});

app.MapPost("/sign-out", async (HttpContext context) =>
{
    if (!context.Request.HasJsonContentType())
    {
        return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
    }

    await context.SignOutAsync("Cookies");
    return Results.Ok("Signed out");
});

app.MapGet("/public", () => Results.Ok(new
{
    message = "This endpoint is accessible without signing in."
}));

app.MapGet("/profile", (HttpContext context, ApplicationDbContext dbContext) =>
{
    context.Response.Headers.CacheControl = "no-store";

    var id = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!Guid.TryParse(id, out var userId))
    {
        return Results.Unauthorized();
    }

    User? user;
    lock (dbContext.Users)
    {
        user = dbContext.Users.Values.FirstOrDefault(candidate => candidate.Id == userId);
    }

    return user is null
        ? Results.NotFound(new { message = "User account not found." })
        : Results.Ok(new { user.Id, user.Username, user.Name, user.Role });
}).RequireAuthorization();

app.MapGet("/admin", (HttpContext context) => Results.Ok(new
{
    message = "Access granted to the admin panel.",
    name = context.User.Identity?.Name,
    requiredRole = "Admin"
})).RequireAuthorization("AdminOnly");

app.Run();

record SignUpDto(string? Username, string? Name, string? Password);
record SignInDto(string? Username, string? Password);

sealed class ApplicationDbContext
{
    public Dictionary<string, User> Users { get; } = new(StringComparer.OrdinalIgnoreCase);
}

sealed record User(Guid Id, string Username, string Name, string Role)
{
    public string PasswordHash { get; set; } = string.Empty;
}

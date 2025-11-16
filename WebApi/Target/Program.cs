using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Target.Secrets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 20,
                QueueLimit = 0,
                Window = TimeSpan.FromSeconds(1),
                //QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            }));
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.Headers["Retry-After"] = "60";
        
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            Code = 429,
            Success = false,
            Message = "Limite de requisições atingidas por segundo"
        });
    };
});

var key = builder.Configuration.GetSection("Secrets:Key").Value;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "Target",
        ValidAudience = "Client",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.Zero,
    };

    // Aqui adicionamos customização do response
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            // impede o comportamento padrão
            context.HandleResponse();

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var result = new
                {
                    Code = 401,
                    Success = false,
                    Message = "Token inválido ou não fornecido."
                };

                await context.Response.WriteAsJsonAsync(result);
            }
        },

        OnAuthenticationFailed = async context =>
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var result = new
                {
                    Code = 401,
                    Success = false,
                    Message = context.Exception is SecurityTokenExpiredException
                        ? "Token expirado."
                        : "Falha na autenticação."
                };

                await context.Response.WriteAsJsonAsync(result);
            }
        },

        OnForbidden = async context =>
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                var result = new
                {
                    Code = 403,
                    Success = false,
                    Message = "Você não tem permissão para acessar este recurso."
                };

                await context.Response.WriteAsJsonAsync(result);
            }
        }
    };

});


builder.Services.AddScoped<ISecretService, SecretService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// #########

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
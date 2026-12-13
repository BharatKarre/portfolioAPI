using Portfolio.Application;
using Portfolio.Infrastructure;
using Portfolio.Infrastructure.Health;
using System.Threading.RateLimiting; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();  // Add controllers for handling API requests
builder.Services.AddEndpointsApiExplorer();  // Add API explorer for endpoint discovery
builder.Services.AddSwaggerGen();  // Add Swagger for API documentation
builder.Services.AddApplication();  //Services from Application layer
builder.Services.AddInfrastructure(builder.Configuration);  //Services from Infrastructure layer
builder.Services.AddHealthChecks().AddCheck<MongoDbHealthCheck>("mongodb");  // Add health check for MongoDB
// Add CORS policy for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://portfolio.bharatkarre.workers.dev")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});  
builder.Services.AddProblemDetails();  // Add ProblemDetails middleware for better error handling
// Add rate limiting policy for contact endpoint
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("ContactPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString()
                         ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});  

var app = builder.Build();

app.UseExceptionHandler();  // Use exception handling middleware

// Configure the HTTP request pipeline.
//if (app.Environment.IsProduction())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();  // Redirect HTTP requests to HTTPS

app.UseCors("ReactFrontend");  // Use the defined CORS policy

app.UseRateLimiter();  // Use rate limiting middleware

app.UseAuthorization();  // Use authorization middleware

app.MapControllers();  // Map controller endpoints

app.MapHealthChecks("/health"); // Map health check endpoint

app.MapGet("/", () => Results.Ok(new
{
    message = "Portfolio API is running successfully",
    status = "Healthy"
}));

app.Run(); // Run the application

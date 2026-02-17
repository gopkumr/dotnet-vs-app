using Slice1.Onion;
using Slice2.Services;
using Slice3.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Add Slice 1
builder.Services.AddSlice1(builder.Configuration.GetConnectionString("Slice1Db") ?? "Data Source=(localdb)\\F;Initial Catalog=DotnetVS_Slice1;Integrated Security=True");

// Add Slice 2
builder.Services.AddSlice2(builder.Configuration["Slice2:BaseAddress"] ?? "https://jsonplaceholder.typicode.com/");

// Add Slice 3
builder.Services.AddSlice3(builder.Configuration.GetConnectionString("Slice3Db") ?? "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=DotnetVS_Slice3;Integrated Security=True");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.MapHealthChecks("/health");

// Map Slice 1
app.MapSlice1Endpoints();

// Map Slice 2
app.MapSlice2Endpoints();

// Map Slice 3
app.MapSlice3Endpoints();

app.Run();

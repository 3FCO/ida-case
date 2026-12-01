using Ida_case.Repository;
using Ida_case.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Dependency
builder.Services.AddHttpClient<
    IUiDataRepository,
    UiDataRepository>(client =>
{
    client.BaseAddress = new Uri("https://ui-data.ida.dk/");

    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IEducationService, EducationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
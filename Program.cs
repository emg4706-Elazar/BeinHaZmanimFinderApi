using BeinHazmanimFinderAPI.Repositories;
using BeinHazmanimFinderAPI.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Repositories as singleton
builder.Services.AddSingleton<IAccommodationRepository, AccomodationRepository>();
builder.Services.AddSingleton<IActivityPlaceRepository, ActivityPlaceRepository>();

// Add services as Scoped
builder.Services.AddScoped<IAccommodationService, AccommodationService>();
builder.Services.AddScoped<IActivityPlaceService, ActivityPlaceService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

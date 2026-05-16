using RickAndMortyBackend.Models;
using RickAndMortyBackend.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller desteğini projeye dahil et
builder.Services.AddControllers();

// 2. appsettings.json dosyasındaki ayarları modele bağla
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 3. MongoDB Client'ını projeye tanıt
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
    return new MongoClient(settings!.ConnectionString);
});

// 4. Yazdığımız servisi sisteme kaydet
builder.Services.AddSingleton<FavoritesService>();

builder.Services.AddOpenApi();

// 5. Web (Chrome) testlerinde CORS hatası almamak için izin politikası ekle
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 6. Yukarıda tanımladığımız CORS iznini boru hattında (middleware) aktif et
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 7. Gelen HTTP isteklerini controller'lara yönlendir
app.MapControllers();

app.Run();
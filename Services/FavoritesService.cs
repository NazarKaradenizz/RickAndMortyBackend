using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RickAndMortyBackend.Models;

namespace RickAndMortyBackend.Services;

public class FavoritesService
{
    private readonly IMongoCollection<FavoriteCharacter> _favoritesCollection;

    public FavoritesService(IMongoClient mongoClient, IOptions<MongoDbSettings> mongoDbSettings)
    {
        var database = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
        _favoritesCollection = database.GetCollection<FavoriteCharacter>("Favorites");
    }

    // Belli bir kullanıcının tüm favorilerini getirir
    public async Task<List<FavoriteCharacter>> GetAsync(string userId) =>
        await _favoritesCollection.Find(x => x.UserId == userId).ToListAsync();

    // Favorilere yeni karakter ekler
    public async Task CreateAsync(FavoriteCharacter newFavorite) =>
        await _favoritesCollection.InsertOneAsync(newFavorite);

    // Favorilerden karakter siler
    public async Task RemoveAsync(string userId, int characterId) =>
        await _favoritesCollection.DeleteOneAsync(x => x.UserId == userId && x.CharacterId == characterId);
}
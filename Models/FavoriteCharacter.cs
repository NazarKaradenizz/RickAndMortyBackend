using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RickAndMortyBackend.Models;

public class FavoriteCharacter
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    public string UserId { get; set; } = null!; 

    [BsonElement("characterId")]
    public int CharacterId { get; set; } // Orijinal Rick and Morty API'deki ID

    [BsonElement("characterName")]
    public string CharacterName { get; set; } = null!;

    [BsonElement("imageUrl")]
    public string ImageUrl { get; set; } = null!;
}
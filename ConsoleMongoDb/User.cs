// See https://aka.ms/new-console-template for more information
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class User
{
    public User(string login, string password)
    {
        Login = login;
        Password = password;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } 
    public string Login { get; set; }
    public string Password { get; set; }

    [BsonRepresentation(BsonType.DateTime)]
    public DateTime CreatedAt { get; set;}
    public bool IsActive { get; set;}

    public override string ToString()
    {
        return $"Id: {Id} \nLogin: {Login} \nCreatedAt: {CreatedAt}  \nIsActive: {IsActive}.";
    }

}
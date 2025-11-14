using MongoDB.Driver;


var client = new MongoClient("mongodb://localhost:27017");

var database = client.GetDatabase("InterAcaoMongoDb");

var collection = database.GetCollection<User>("Usuarios");

//var usuario = new User("Ana", "123@mudar");

//collection.InsertOne(usuario);

//var usuariosNovos = new List<User>();

//usuariosNovos.Add(new User("Rafael", "123@mudar"));
//usuariosNovos.Add(new User("Eliza", "123@mudar"));
//usuariosNovos.Add(new User("Lily", "123@mudar"));
//usuariosNovos.Add(new User("Daniel", "123@mudar"));

//collection.InsertMany(usuariosNovos);

var usuarios = collection.Find(_ => true).ToList();


foreach (var user in usuarios)
{
   Console.WriteLine(user);
   Console.WriteLine("---");
}

//var usuario = collection.Find(x => x.Id == "6917305a5d7798b06cad1f5c").FirstOrDefault();

//usuario.Password = "123@nova";

//collection.ReplaceOne(x => x.Id == usuario.Id, usuario);

//Console.WriteLine(usuario);

//Console.WriteLine(collection.Find(x => x.Id == "6917305a5d7798b06cad1f5c").FirstOrDefault());



collection.UpdateOne(x => x.Login == "Rafael", Builders<User>.Update.Set(x => x.Login, "João"));

collection.UpdateMany(x => x.Login == "Lily", Builders<User>.Update 
    .Set(x => x.Login, "Amanda") 
    .Set(x => x.Password,"123@Nova"));

collection.DeleteOne(x => x.Login == "Eliza");


var usuarioasync = await collection.FindAsync(x => x.Id == "6917305a5d7798b06cad1f5c").Result.ToListAsync();
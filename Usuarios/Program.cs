using System.Text.Json;
using System.IO;
using EspacioUsuario;

HttpClient clienteHttp = new HttpClient();

const string urlApi = "https://jsonplaceholder.typicode.com/users/";

HttpResponseMessage respuesta = await clienteHttp.GetAsync(urlApi);

string cuerpoJson = await respuesta.Content.ReadAsStringAsync();

JsonSerializerOptions deserealizar = new JsonSerializerOptions()
{
    PropertyNameCaseInsensitive = true
};

List<Usuario> listaJson = JsonSerializer.Deserialize<List<Usuario>>(textoJson, deserealizar);

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($" ==============Usuario {i+1}=============== ");
    Console.WriteLine($"Nombre: {listaJson[i].Nombre}");
    Console.WriteLine("=============================");
}
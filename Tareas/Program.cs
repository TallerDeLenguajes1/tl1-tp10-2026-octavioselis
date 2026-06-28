using System.Text.Json;
using System.IO;
using EspacioTarea;

HttpClient clienteHttp = new HttpClient();

const string urlApi = "https://jsonplaceholder.typicode.com/todos/";
const string archivoSalida = "tareas.json";

HttpResponseMessage respuesta = await clienteHttp.GetAsync(urlApi);

string textoJson = await respuesta.Content.ReadAsStringAsync();

JsonSerializerOptions deserealizar = new JsonSerializerOptions()
{
    PropertyNameCaseInsensitive = true
};
List<Tarea> listaJson = JsonSerializer.Deserialize<List<Tarea>>(textoJson, deserealizar);

foreach (Tarea T in listaJson)
{
    Console.WriteLine("==================\n");

    Console.WriteLine($"UserId: {T.UserId}");
    Console.WriteLine($"Id: {T.Id}");
    Console.WriteLine($"Title: {T.Title}");
    if (T.Completed == true)
    {
        Console.WriteLine("Estado: Completada");
    }
    else
    {
        Console.WriteLine("Estado: Pendiente");
    }

}

JsonSerializerOptions serealizar = new JsonSerializerOptions()
{
    WriteIndented = true
};

string salidaJson = JsonSerializer.Serialize(listaJson, serealizar);
if (!File.Exists(archivoSalida))
{
    File.Create(archivoSalida);
}

File.WriteAllText(archivoSalida, salidaJson);


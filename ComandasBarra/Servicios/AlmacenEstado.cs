using System.IO;
using System.Text.Json;

namespace ComandasBarra.Servicios
{
    // Lo que se guarda en el JSON: comensales, cantidades y registro
    public record EstadoComanda(int Comensales, Dictionary<string, int>? Cantidades, List<string>? Registro);

    // Guarda y lee la comanda en un archivo JSON
    public static class AlmacenEstado
    {
        // Carpeta AppData\Roaming\ComandasBarra\estado.json
        private static readonly string Ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ComandasBarra", "estado.json");

        // Se llama al cerrar la ventana
        public static void Guardar(EstadoComanda estado)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);   // crea la carpeta si no existe
                File.WriteAllText(Ruta, JsonSerializer.Serialize(estado)); // objeto a JSON
            }
            catch
            {
                // Si falla al guardar, no pasa nada
            }
        }

        // Se llama al abrir la ventana
        public static EstadoComanda? Cargar()
        {
            try
            {
                if (!File.Exists(Ruta)) return null;   // primera vez: no hay archivo
                return JsonSerializer.Deserialize<EstadoComanda>(File.ReadAllText(Ruta));   // JSON a objeto
            }
            catch
            {
                // Si el archivo está dañado, se ignora y se empieza con la comanda vacía
                return null;
            }
        }
    }
}
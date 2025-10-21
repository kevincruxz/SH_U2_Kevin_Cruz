using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BurrosAPI.Services
{
    public class PowerBIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _pushUrl;

        public PowerBIService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _pushUrl = "https://api.powerbi.com/beta/505cca53-5750-4134-9501-8d52d5df3cd1/datasets/1963d653-fb7b-45bd-84b5-2e2eb727b841/rows?experience=power-bi&key=CaHBK%2FXu7jyOgIbgNuLiitFuK8JZuFu5nAzTTd0gT1l%2FYxoplIU6UE7mAGNjoDydtEE0FVSY%2B7Q%2FutvQr2DFHw%3D%3D";
        }

        public async Task SendProductoAsync(string nombre, string imagen, string descripcion, int precio)
        {
            var payload = new[]
            {
                new
                {
                    nombre,
                    imagen,
                    descripcion,
                    precio,
                    fecha = DateTime.UtcNow.ToString("o")
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_pushUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Power BI Push error: {response.StatusCode} - {error}");
            }
        }

        public async Task SendMetricasAsync(int cuenta, decimal suma, decimal promedio)
        {
            var kpiRows = new[] {
                new {
                    Cuenta_Burros = cuenta,
                    Suma_Precios = suma,
                    Promedio_Precios = promedio,
                    fecha = DateTime.UtcNow.ToString("o")
                }
            };

            var json = JsonSerializer.Serialize(kpiRows);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await _httpClient.PostAsync(
                "https://api.powerbi.com/beta/505cca53-5750-4134-9501-8d52d5df3cd1/datasets/8bfb4260-3ba2-4bbe-9844-64f034e8560d/rows?experience=power-bi&key=Jignc8xEKIInFIADP2NimB52uZbJLdPa0ENjxLhIzXE8dRdakBZYBkMviA7o8h9jFGmaLek%2B9ndCaO7gM9YIUA%3D%3D",
                content);

            res.EnsureSuccessStatusCode();
        }

    }
}

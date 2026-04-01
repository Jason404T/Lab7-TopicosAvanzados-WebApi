using GestionDePersonas.Model;
using Newtonsoft.Json;

namespace GestionDePersonas.UI
{
    public class ServicioApi
    {
        private readonly IHttpClientFactory _httpClientFactory;
       
        public ServicioApi(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Persona>> ObtenerPersonasAsync()
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var response = await client.GetAsync("api/ServicioDePersonas/ObtengaLaLista");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Persona>>(result) ?? [];
            return lista;
        }

        public async Task<List<Persona>> ObtenerPersonasActivasAsync()
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var response = await client.GetAsync("api/ServicioDePersonas/ObtengaLaListaDeActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Persona>>(result) ?? [];
            return lista;
        }

        internal async Task<List<Persona>> ObtenerPersonasInActivasAsync()
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var response = await client.GetAsync("api/ServicioDePersonas/ObtengaLaListaDeInActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Persona>>(result) ?? [];
            return lista;
        }

        public async Task<Persona?> ObtenerPersonaPorIdAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var response = await client.GetAsync($"api/ServicioDePersonas/ObtengaLaPersona?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                var persona = JsonConvert.DeserializeObject<Persona>(result);
                return persona;
            }
            return null;
        }

        public async Task AgregarPersonaAsync(Persona persona)
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var json = JsonConvert.SerializeObject(persona);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/ServicioDePersonas/Agregue", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task EditarPersonaAsync(Persona persona)
        {
            var client = _httpClientFactory.CreateClient("PersonasApi");
            var json = JsonConvert.SerializeObject(persona);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync("api/ServicioDePersonas/EditeLaPersona", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
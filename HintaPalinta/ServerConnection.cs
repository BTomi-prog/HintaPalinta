using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace HintaPalinta
{
    public class ServerConnection
    {
        HttpClient client = new HttpClient();

        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }

        public async Task<Gekko> GetGekko()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/geckos");
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                response.EnsureSuccessStatusCode();
                Gekko lista = JsonSerializer.Deserialize<Gekko>(result);
                return lista;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }

        public async Task<bool> DeleteGecko()
        {
            try
            {
                HttpResponseMessage response = await client.DeleteAsync("/gecko");
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return false;
            }
        }

        public async Task<bool> CreateGecko(string newGekko)
        {
            try
            {
                var jsonData = new { gecko = newGekko };
                string  jsonString = JsonSerializer.Serialize(jsonData);
                StringContent sendThis = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");
                HttpResponseMessage response = await client.PostAsync("/gecko", sendThis);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return false;
            }
        }
        public async Task<Gekkos> GetLeopardGekko()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/leopardgecko");
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                response.EnsureSuccessStatusCode();
                Gekkos gekko = JsonSerializer.Deserialize<Gekkos>(result);
                return gekko;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }

        public async Task<AdvanceGekkos> GetAdvanceGekko()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/advancedgeckos");
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                response.EnsureSuccessStatusCode();
                AdvanceGekkos gekko = JsonSerializer.Deserialize<AdvanceGekkos>(result);
                return gekko;
            }   
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }
    }
}

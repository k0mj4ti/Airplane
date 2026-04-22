using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Airplane
{
    public class ServerConnection
    {

        HttpClient client = new HttpClient();

        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }
        public async Task<List<Airplanes>> getairplanes()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/api/planes");
                response.EnsureSuccessStatusCode();

                string responseString = await response.Content.ReadAsStringAsync();
                List<Airplanes> result = JsonSerializer.Deserialize<List<Airplanes>>(responseString);
                return result;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }



        public async Task<bool> login(string username, string password)
        {
            try
            {
                User user = new User(username, password);

                string json = JsonSerializer.Serialize(user);
                StringContent stringcontent = new StringContent(json, Encoding.UTF8, "Application/JSON");

                HttpResponseMessage response = await client.PostAsync("/api/login", stringcontent);
                response.EnsureSuccessStatusCode();

                string responseString = await response.Content.ReadAsStringAsync();
                Token result = JsonSerializer.Deserialize<Token>(responseString);

                client.DefaultRequestHeaders.Add("authorization", result.token);
                Console.WriteLine(result.message);
                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return false;
            }
        }


        public async Task<List<Airplanes>> getmyairplanes()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/api/myplanes");
                response.EnsureSuccessStatusCode();

                string responseString = await response.Content.ReadAsStringAsync();

                List<Airplanes> result = JsonSerializer.Deserialize<List<Airplanes>>(responseString);
                return result;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }

        public async Task<bool> createairplane(string name, string type, int seats, int range)
        {
            return false;
        }
        public void logout()
        {
            Console.WriteLine("Logout");
        }
    }
}

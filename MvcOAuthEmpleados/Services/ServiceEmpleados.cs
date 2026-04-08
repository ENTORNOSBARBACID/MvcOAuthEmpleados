using MvcOAuthEmpleados.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;

namespace MvcOAuthEmpleados.Services
{
    public class ServiceEmpleados
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;
        private IHttpContextAccessor context;
        public ServiceEmpleados(IConfiguration config, IHttpContextAccessor context)
        {
            this.ApiUrl = config.GetValue<string>("ApiUrls:ApiEmpleados");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
            this.context = context;
        }
        public async Task<string> GetTokenAsync(string user, string password)
        {
            using(HttpClient client = new HttpClient())
            {
                string request = "auth/login";
                client.BaseAddress = new Uri(ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                LoginModel login = new LoginModel
                {
                    UserName = user,
                    Password = password
                };
                string json = JsonConvert.SerializeObject(login);
                StringContent content = new StringContent(json, Encoding.UTF8, this.header);
                HttpResponseMessage response = await client.PostAsync(request, content);
                if(response.IsSuccessStatusCode == true)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    JObject keys = JObject.Parse(data);
                    string token = keys.GetValue("token").ToString();
                    return token;
                }
                else
                {
                    return "Creedenciales incorrectas";
                }
            }
        }
        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        // REALIZAMOS UNA SOBRECARGA
        private async Task<T> CallApiAsync<T>(string request, string token)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                client.DefaultRequestHeaders.Add("Authorization", "bearer " + token);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public async Task<List<Empleados>> GetEmpleadosAsync()
        {
            string request = "empleados";
            List<Empleados> emp = await this.CallApiAsync<List<Empleados>>(request);
            return emp;
        }
        public async Task<List<Empleados>> GetEmpleadosDepartamentosAsync()
        {
            string token = this.context.HttpContext.User.FindFirst(x => x.Type == "TOKEN").Value;
            string request = "empleados/getcompañeros";
            List<Empleados> emp = await this.CallApiAsync<List<Empleados>>(request, token);
            return emp;
        }
        public async Task<Empleados> FindEmpleadosAsync(int idEmpleado)
        {
            string token = this.context.HttpContext.User.FindFirst(x => x.Type == "TOKEN").Value;
            string request = "empleados/"+idEmpleado;
            Empleados emp = await this.CallApiAsync<Empleados>(request, token);
            return emp;
        }
        public async Task<Empleados> VerPerfil()
        {
            string token = this.context.HttpContext.User.FindFirst(x => x.Type == "TOKEN").Value;
            string request = "empleados/Perfil";
            Empleados emp = await this.CallApiAsync<Empleados>(request, token);
            return emp;
        }
    }
}

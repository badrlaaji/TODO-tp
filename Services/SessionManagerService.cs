using System.Text.Json;
using TODO_tp.Models;

namespace TODO_tp.Services
{
    public class SessionManagerService : ISessionManagerService
    {

        public void Add(String key,object obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);

        }

        public T Get <T>(String key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");

        }
    }
}

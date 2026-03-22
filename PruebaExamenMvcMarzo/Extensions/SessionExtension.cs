using Newtonsoft.Json;

namespace PruebaExamenMvcMarzo.Extensions
{
        public static class SessionExtension
        {
            public static void Set(this ISession session, string key, object value)
            {
                string json = JsonConvert.SerializeObject(value);
                session.SetString(key, json);
            }

            public static T Get<T>(this ISession session, string key)
            {
                string data = session.GetString(key);
                if (data == null)
                {
                    return default(T);
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(data);
                }
            }
        }
}

using Newtonsoft.Json;

namespace Catalog.Api;

public static class ProductJson
{
    public static string Write(object product) => JsonConvert.SerializeObject(product);

    public static T? Read<T>(string json) => JsonConvert.DeserializeObject<T>(json);
}

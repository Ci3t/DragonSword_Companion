using System.Text.Json;
using System.Text.Json.Serialization;

namespace DragonSword.Companion.Core.Serialization;

public static class CompanionJson
{
    public static JsonSerializerOptions StrictOptions { get; } = CreateStrictOptions();

    private static JsonSerializerOptions CreateStrictOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = false,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            WriteIndented = true,
        };

        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}

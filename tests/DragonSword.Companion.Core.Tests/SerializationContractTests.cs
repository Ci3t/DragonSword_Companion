using System.Text.Json;
using System.Text.Json.Nodes;
using DragonSword.Companion.Core.Accounts;
using DragonSword.Companion.Core.Serialization;

namespace DragonSword.Companion.Core.Tests;

public sealed class SerializationContractTests
{
    [Fact]
    public void Snapshot_round_trip_is_deterministic()
    {
        var originalJson = JsonSerializer.Serialize(TestData.ValidSnapshot(), CompanionJson.StrictOptions);
        var roundTripped = JsonSerializer.Deserialize<AccountSnapshotV1>(originalJson, CompanionJson.StrictOptions);
        var roundTrippedJson = JsonSerializer.Serialize(roundTripped, CompanionJson.StrictOptions);

        Assert.NotNull(roundTripped);
        Assert.Equal(originalJson, roundTrippedJson);
    }

    [Fact]
    public void Unknown_fields_are_rejected()
    {
        var json = JsonSerializer.Serialize(TestData.ValidSnapshot(), CompanionJson.StrictOptions);
        var root = JsonNode.Parse(json)!.AsObject();
        root["unexpectedField"] = true;

        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<AccountSnapshotV1>(root.ToJsonString(), CompanionJson.StrictOptions));
    }
}

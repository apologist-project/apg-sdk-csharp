using Apologist.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace Apologist;

[Serializable]
public record ChatCompletionRequestMetadata : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("anonymous")]
    public bool? Anonymous { get; set; }

    [JsonPropertyName("conversation")]
    public string? Conversation { get; set; }

    /// <summary>
    /// A 2-letter code, a 3-letter code, a locale, `auto`, or a language id. A numeric string is a code. The response language is the 3-letter code.
    /// </summary>
    [JsonPropertyName("language")]
    public OneOf<string, int>? Language { get; set; }

    [JsonPropertyName("max_memories")]
    public int? MaxMemories { get; set; }

    [JsonPropertyName("parent_url")]
    public string? ParentUrl { get; set; }

    [JsonPropertyName("parent_host")]
    public string? ParentHost { get; set; }

    [JsonPropertyName("session")]
    public string? Session { get; set; }

    [JsonPropertyName("device")]
    public string? Device { get; set; }

    /// <summary>
    /// Acquisition / campaign referral code stored on the user first-write-wins. Empty values are ignored; an existing user referral_code is never overwritten. The Agent UI maps ?ref=, then ?referral_code=, then ?utm_campaign= into this field.
    /// </summary>
    [JsonPropertyName("referral_code")]
    public string? ReferralCode { get; set; }

    [JsonPropertyName("shared_prompt")]
    public int? SharedPrompt { get; set; }

    /// <summary>
    /// Optional visitor-selected responder. Null and omitted values leave routing unchanged. Any other value is used only when that responder has an active, user-selectable routing rule on this agent. Otherwise the request is rejected with "The supplied metadata.responder_id is invalid."
    /// </summary>
    [JsonPropertyName("responder_id")]
    public int? ResponderId { get; set; }

    [JsonPropertyName("translation")]
    public string? Translation { get; set; }

    /// <summary>
    /// String key/value pairs substituted into `{key}` placeholders in the assembled system prompt. Never persisted; omitted from response metadata. Reserved system keys (language, bible, translation, passages, date/geo tokens) cannot be overridden.
    /// </summary>
    [JsonPropertyName("variables")]
    public Dictionary<string, string?>? Variables { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

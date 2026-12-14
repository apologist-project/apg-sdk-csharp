using Apologist.Core;
using global::System.Text.Json.Serialization;
using OneOf;

namespace Apologist;

[Serializable]
public record ManychatWebhookPayload
{
    /// <summary>
    /// The channel id
    /// </summary>
    [JsonIgnore]
    public required string ChannelId { get; set; }

    /// <summary>
    /// Shared secret from the channel's Webhook Secret field. Required whenever that field is set, including when the URL already has an api_key.
    /// </summary>
    [JsonIgnore]
    public string? ManychatWebhookSecret { get; set; }

    /// <summary>
    /// Manychat subscriber id. The Agent stores this as the contact.
    /// </summary>
    [JsonPropertyName("subscriber_id")]
    public OneOf<int, string>? SubscriberId { get; set; }

    /// <summary>
    /// The contact's latest message. Empty text is ignored.
    /// </summary>
    [JsonPropertyName("last_input_text")]
    public string? LastInputText { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

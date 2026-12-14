namespace Apologist;

public partial interface IChannelsClient
{
    /// <summary>
    /// Returns the status of the Chatwoot channel. Used as a lightweight health/verification endpoint.
    /// </summary>
    WithRawResponseTask<GetChatwootChannelStatusResponse> GetChatwootChannelStatusAsync(
        GetChatwootChannelStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives Chatwoot Agent Bot webhook events for the channel. Chatwoot owns the messaging inbox (Facebook, website widget, and others). This Agent replies through the Chatwoot API and maps native bot handoff to conversation pause/resume. Requests are verified via the `X-Chatwoot-Signature` HMAC-SHA256 header using the configured webhook secret unless an `api_key` is present and no secret is set. The route acknowledges immediately (Chatwoot times out in about 5 seconds) and processes events asynchronously.
    /// </summary>
    WithRawResponseTask ReceiveChatwootWebhookAsync(
        ChatwootWebhookPayload request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the status of the Manychat channel. Used as a lightweight health/verification endpoint.
    /// </summary>
    WithRawResponseTask<GetManychatChannelStatusResponse> GetManychatChannelStatusAsync(
        GetManychatChannelStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives a Manychat External Request for the channel. Manychat owns the contact on Instagram, Messenger, WhatsApp, or Telegram. This Agent replies with Manychat sendContent. Requests are verified with `X-Manychat-Webhook-Secret` when a webhook secret is configured. Otherwise the webhook URL must include an `api_key`. The route acknowledges immediately and processes the message asynchronously. Empty text is ignored.
    /// </summary>
    WithRawResponseTask ReceiveManychatWebhookAsync(
        ManychatWebhookPayload request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the status of the Discord channel. Used as a lightweight health/verification endpoint.
    /// </summary>
    WithRawResponseTask<GetDiscordChannelStatusResponse> GetDiscordChannelStatusAsync(
        GetDiscordChannelStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives Discord interaction callbacks for the channel. Requests are verified via Ed25519 signature headers; unsigned or invalid requests are rejected. Payload shape is defined by Discord.
    /// </summary>
    WithRawResponseTask ReceiveDiscordInteractionAsync(
        ReceiveDiscordInteractionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the status of the LINE channel. Used as a lightweight health/verification endpoint.
    /// </summary>
    WithRawResponseTask<GetLineChannelStatusResponse> GetLineChannelStatusAsync(
        GetLineChannelStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives LINE Messaging API webhook events for the channel. Requests are verified via the `x-line-signature` HMAC-SHA256 (Base64) header using the channel secret unless an `api_key` is present. Payload shape is defined by LINE. The route acknowledges quickly and processes text `message` and `follow` events asynchronously.
    /// </summary>
    WithRawResponseTask ReceiveLineWebhookAsync(
        ReceiveLineWebhookRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Handles the Meta webhook verification handshake, echoing `hub.challenge` when `hub.verify_token` matches the channel's configured token.
    /// </summary>
    WithRawResponseTask<string> VerifyFacebookWebhookAsync(
        VerifyFacebookWebhookRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives Facebook/Messenger (and Instagram-style) message events for the channel. Payload shape is defined by Meta.
    /// </summary>
    WithRawResponseTask ReceiveFacebookMessageAsync(
        ReceiveFacebookMessageRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a static HTML privacy policy page for the Instagram integration.
    /// </summary>
    WithRawResponseTask<string> GetInstagramPrivacyPolicyAsync(
        GetInstagramPrivacyPolicyRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives Telegram bot update events for the channel. Non-message updates are acknowledged and ignored. Payload shape is defined by Telegram.
    /// </summary>
    WithRawResponseTask ReceiveTelegramUpdateAsync(
        ReceiveTelegramUpdateRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives inbound Twilio messages for the channel as form-encoded data. Payload fields are defined by Twilio.
    /// </summary>
    WithRawResponseTask ReceiveTwilioMessageAsync(
        ReceiveTwilioMessageRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Handles the Meta WhatsApp Cloud API webhook verification handshake. Requires an `api_key` query parameter or `x-api-key` header, then echoes `hub.challenge` when `hub.verify_token` matches the channel's configured token.
    /// </summary>
    WithRawResponseTask<string> VerifyWhatsAppWebhookAsync(
        VerifyWhatsAppWebhookRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Receives WhatsApp Cloud API message events for the channel. Payload shape is defined by Meta. An `api_key` query parameter or `x-api-key` header is required. Signature verification via `x-hub-signature-256` is also required when the channel has an App Secret configured.
    /// </summary>
    WithRawResponseTask ReceiveWhatsAppMessageAsync(
        ReceiveWhatsAppMessageRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

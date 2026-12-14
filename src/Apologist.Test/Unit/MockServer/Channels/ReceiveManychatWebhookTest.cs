using Apologist;
using Apologist.Test.Unit.MockServer;
using NUnit.Framework;

namespace Apologist.Test.Unit.MockServer.Channels;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ReceiveManychatWebhookTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public void MockServerTest()
    {
        const string requestJson = """
            {
              "subscriber_id": 123456789,
              "last_input_text": "Hello from Manychat"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/channels/91/manychat")
                    .WithHeader("X-Manychat-Webhook-Secret", "manychat-webhook-secret")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(WireMock.ResponseBuilders.Response.Create().WithStatusCode(200));

        Assert.DoesNotThrowAsync(async () =>
            await Client.Channels.ReceiveManychatWebhookAsync(
                new ManychatWebhookPayload
                {
                    ChannelId = "91",
                    ManychatWebhookSecret = "manychat-webhook-secret",
                    SubscriberId = 123456789,
                    LastInputText = "Hello from Manychat",
                }
            )
        );
    }
}

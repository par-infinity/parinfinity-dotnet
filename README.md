# PAR Infinity .NET SDK

For .NET 8 or newer.

[SDK page](https://par-infinity.com/developers/sdks/) | [API reference](https://par-infinity.com/developers/api/)

## Install

```bash
dotnet add package ParInfinity
```

## Use

```csharp
using ParInfinity.Sdk;

var client = new ParInfinityClient(Environment.GetEnvironmentVariable("PARINFINITY_API_KEY")); // portal: System > API Keys

var sent = await client.SendSmsAsync("12025550123", "Hello", "my-sms-account");
Console.WriteLine(sent.OriginationMessageId); // a list for messages over 159 characters

var orders = (await client.Numbers.InboundOrdersAsync(1, 50)).Data;
```

Make one client and keep it. Areas: `Sms`, `Account`, `Numbers`, `Voice`, `Email`, `WhatsApp`, `Media`, `Flow`, `AI`.

Errors: `ApiException` (`ErrorCode`, `ParInfinityClient.Reason(e)`), `ConnectionFailedException`, `ResultUnknownException`, `InvalidSignatureException`.

Webhooks: `Webhooks.Verify(secret, timestampHeader, signatureHeader, rawBody)` with the raw body, before parsing JSON.

## Good to know

- **Errors after a timeout:** "result unknown" means the request was sent but no answer came. It may have been processed: check before repeating a send, a call or an order, or you can be charged twice. "Connection failed" means it was never sent, so trying again is safe.
- **Rate limit:** on 429 the SDK waits as long as the API says and tries again, up to 3 times. It repeats nothing else that was sent.
- **Unknown IDs** give a 404 error.
- **Response signatures** are checked automatically.
- **Webhooks** can arrive more than once: ignore an `event_id` you already processed.
- Keep the API key on your server, never in an app or web page.

`bind_name` / `bindName` is the name of your SMS account in the portal. Every method is described in [docs](docs).

## License

MIT, see [LICENSE](LICENSE).

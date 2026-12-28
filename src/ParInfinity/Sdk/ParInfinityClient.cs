// Handwritten client on top of the generated code; not changed by regenerating.
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ParInfinity.Api;
using ParInfinity.Client;
using ParInfinity.Model;

namespace ParInfinity.Sdk
{
    /// <summary>The API could not be reached. The request was not sent, so it is safe to try again.</summary>
    public class ConnectionFailedException : Exception
    {
        public ConnectionFailedException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>
    /// The connection broke or timed out after the request was sent: the API may have processed it. Check before
    /// repeating a send, a call or an order, or you can be charged twice.
    /// </summary>
    public class ResultUnknownException : Exception
    {
        public ResultUnknownException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>X-Signature-SHA256 does not match the response.</summary>
    public class InvalidSignatureException : Exception
    {
        public InvalidSignatureException(string message) : base(message) { }
    }

    /// <summary>Settings of a <see cref="ParInfinityClient"/>.</summary>
    public class ClientOptions
    {
        public string Host { get; set; } = ParInfinityClient.DefaultHost;
        /// <summary>Per request. Default 30 seconds.</summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
        /// <summary>Retries after 429 only.</summary>
        public int MaxRetries { get; set; } = 3;
        /// <summary>Longest wait for the rate limit; a longer one is raised as the 429.</summary>
        public TimeSpan MaxWait { get; set; } = TimeSpan.FromSeconds(60);
    }

    /// <summary>All API areas with one API key (portal: System > API Keys). Make one and keep it.</summary>
    public sealed class ParInfinityClient : IDisposable
    {
        public const string DefaultHost = "https://api.par-infinity.com/api/v1";
        private readonly HttpClient _http;

        public SMSApi Sms { get; }
        public AccountApi Account { get; }
        public NumbersApi Numbers { get; }
        public VoiceApi Voice { get; }
        public EmailApi Email { get; }
        public WhatsAppApi WhatsApp { get; }
        public RCSApi Rcs { get; }
        public MediaApi Media { get; }
        public FlowApi Flow { get; }
        public AIApi AI { get; }

        public ParInfinityClient(string apiKey, ClientOptions options = null)
        {
            options ??= new ClientOptions();
            var key = (apiKey ?? "").Trim();
            if (key.Length == 0) throw new ArgumentException("apiKey is required", nameof(apiKey));
            var uri = new Uri(options.Host);
            if (uri.Scheme != "https" && !uri.IsLoopback)
                throw new ArgumentException("Host must start with https://, or the API key would be sent unencrypted");

            var network = new HttpClientHandler { AllowAutoRedirect = false };
            _http = new HttpClient(new Transport(network, key, options)) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
            var configuration = new Configuration { BasePath = options.Host.TrimEnd('/'), UserAgent = "parinfinity-dotnet/0.2.1", Timeout = TimeSpan.Zero };
            configuration.ApiKey["Authorization"] = key;
            Sms = new SMSApi(_http, configuration);
            Account = new AccountApi(_http, configuration);
            Numbers = new NumbersApi(_http, configuration);
            Voice = new VoiceApi(_http, configuration);
            Email = new EmailApi(_http, configuration);
            WhatsApp = new WhatsAppApi(_http, configuration);
            Rcs = new RCSApi(_http, configuration);
            Media = new MediaApi(_http, configuration);
            Flow = new FlowApi(_http, configuration);
            AI = new AIApi(_http, configuration);
            // A setting sent as null is reset by the API: leave out what was not set.
            foreach (var client in new[] { Sms.ApiClient, Account.ApiClient, Numbers.ApiClient, Voice.ApiClient, Email.ApiClient,
                         WhatsApp.ApiClient, Rcs.ApiClient, Media.ApiClient, Flow.ApiClient, AI.ApiClient })
                client.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
        }

        /// <summary>Send one SMS. bindName is your SMS account; without from the saved sender ID is used.</summary>
        public Task<SmsSendResponse> SendSmsAsync(string to, string message, string bindName, string from = null, CancellationToken cancellationToken = default)
            => Sms.SendSMSAsync(new SmsSend(from: from, to: to, message: message, bindName: bindName), cancellationToken);

        /// <summary>Balance, overdraft and currency of the account.</summary>
        public Task<Balance> BalanceAsync(CancellationToken cancellationToken = default) => Account.ClientBalanceAsync(cancellationToken);

        /// <summary>Why the API refused the request, or null. The HTTP status is e.ErrorCode; 404: no item has this ID.</summary>
        public static string Reason(ApiException e)
        {
            try
            {
                var answer = JObject.Parse(e.ErrorContent?.ToString() ?? "");
                return (string)(answer.SelectToken("error.reason") ?? answer.SelectToken("error.message")); // AI errors have only a message
            }
            catch (JsonException) { return null; }
        }

        public void Dispose() => _http.Dispose();
    }

    /// <summary>Check that a webhook request really comes from PAR Infinity.</summary>
    public static class Webhooks
    {
        /// <summary>
        /// True when the signature is right and the request is at most toleranceSeconds old. timestamp and signature are
        /// the headers X-Webhook-Timestamp and X-Webhook-Signature; rawBody is the body as received, before parsing JSON.
        /// Events can arrive more than once: ignore an event_id you already processed.
        /// </summary>
        public static bool Verify(string secret, string timestamp, string signature, byte[] rawBody, int toleranceSeconds = 300)
        {
            if (string.IsNullOrEmpty(secret)) throw new ArgumentException("secret is required", nameof(secret));
            if (timestamp == null || signature == null || !Regex.IsMatch(timestamp, @"\A[0-9]{1,12}\z")) return false;
            if (Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - long.Parse(timestamp)) > toleranceSeconds) return false;
            return Same("sha256=" + Hmac(secret, Encoding.UTF8.GetBytes(timestamp + ".").Concat(rawBody).ToArray()), signature);
        }

        internal static string Hmac(string key, byte[] content) => Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), content)).ToLowerInvariant();

        internal static bool Same(string a, string b) => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
    }

    /// <summary>Adds the timeout, 429 retries, signature checks and "not found" errors to every generated method.</summary>
    internal sealed class Transport : DelegatingHandler
    {
        /// <summary>GET paths for one item. The API answers an unknown ID with 200 and empty data.</summary>
        private static readonly Regex SingleItem = new(
            @"/(?:kyc/(?!types/|documents/)[^/]+|inbound/(?:countries|destinations|packages|orders|numbers|trunks)/[^/]+|whatsapp/(?:business|number|template|interactive)/[^/]+)/\z",
            RegexOptions.Compiled);

        private readonly string _key;
        private readonly ClientOptions _options;

        public Transport(HttpMessageHandler inner, string key, ClientOptions options) : base(inner)
        {
            _key = key;
            _options = options;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken caller)
        {
            if (request.Content != null) await request.Content.LoadIntoBufferAsync().ConfigureAwait(false); // uploads can be repeated after 429
            for (var attempt = 0; ; attempt++)
            {
                var (response, content) = await Once(request, caller).ConfigureAwait(false);
                // The API sends 429 before it processes anything, so a retry never repeats a send.
                if ((int)response.StatusCode == 429 && attempt < _options.MaxRetries)
                {
                    var seconds = int.TryParse(Header(response, "X-RateLimit-Reset"), out var reset) && reset > 0 ? reset : 1 << Math.Min(attempt, 10);
                    if (TimeSpan.FromSeconds(seconds) <= _options.MaxWait)
                    {
                        response.Dispose();
                        await Task.Delay(TimeSpan.FromSeconds(seconds), caller).ConfigureAwait(false);
                        continue;
                    }
                }
                // Not every answer is signed: refused keys and streamed recordings are not.
                var signature = Header(response, "X-Signature-SHA256");
                if (!string.IsNullOrEmpty(signature) && !Webhooks.Same(Webhooks.Hmac(_key, content), signature.Trim().ToLowerInvariant()))
                    throw new InvalidSignatureException("The response signature is wrong: the response was changed on the way.");
                if (request.Method == HttpMethod.Get && response.StatusCode == HttpStatusCode.OK && IsEmptyItem(request.RequestUri, content))
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Content = new StringContent("{\"error\":{\"code\":404,\"message\":\"Not Found\",\"reason\":\"No item has this ID\"}}", Encoding.UTF8, "application/json");
                }
                if ((int)response.StatusCode is >= 300 and < 400)
                    throw new ApiException((int)response.StatusCode, "The API answered with a redirect");
                return response;
            }
        }

        private async Task<(HttpResponseMessage, byte[])> Once(HttpRequestMessage request, CancellationToken caller)
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(caller);
            limit.CancelAfter(_options.Timeout);
            try
            {
                var response = await base.SendAsync(request, limit.Token).ConfigureAwait(false);
                await response.Content.LoadIntoBufferAsync().WaitAsync(limit.Token).ConfigureAwait(false);
                return (response, await response.Content.ReadAsByteArrayAsync(limit.Token).ConfigureAwait(false));
            }
            catch (OperationCanceledException e) when (!caller.IsCancellationRequested)
            {
                throw new ResultUnknownException("No answer from the API in time; the request may have been processed.", e);
            }
            catch (HttpRequestException e) when (e.HttpRequestError is HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError
                or HttpRequestError.SecureConnectionError or HttpRequestError.ProxyTunnelError)
            {
                throw new ConnectionFailedException("Could not connect to the API: " + e.Message, e);
            }
            catch (Exception e) when (e is HttpRequestException or System.IO.IOException)
            {
                throw new ResultUnknownException("No complete answer from the API; the request may have been processed: " + e.Message, e);
            }
        }

        private static string Header(HttpResponseMessage response, string name) => response.Headers.TryGetValues(name, out var values) ? values.First() : null;

        private static bool IsEmptyItem(Uri uri, byte[] content)
        {
            if (!SingleItem.IsMatch(uri.AbsolutePath)) return false;
            try
            {
                var data = (JToken.Parse(Encoding.UTF8.GetString(content)) as JObject)?["data"];
                return data != null && (data.Type == JTokenType.Null || (data is JContainer c && c.Count == 0));
            }
            catch (JsonException) { return false; }
        }
    }
}

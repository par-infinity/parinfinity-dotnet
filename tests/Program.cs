using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ParInfinity.Client;
using ParInfinity.Model;
using ParInfinity.Sdk;

var api = Environment.GetEnvironmentVariable("FAKE_API") ?? "http://127.0.0.1:8099";
var run = "cs" + DateTime.UtcNow.Ticks;
var http = new HttpClient();
int passed = 0, failed = 0;
async Task Test(string name, Func<Task> f)
{
    try { await f(); passed++; }
    catch (Exception e) { failed++; if (e is TargetInvocationException t) e = t.InnerException; var s = e.ToString(); Console.WriteLine($"FAIL {name}: {s[..Math.Min(700, s.Length)]}"); }
}
void Same(object want, object got) { if (!Equals(want, got)) throw new Exception($"want {want} got {got}"); }
void SameJson(string want, string got) { if (!JToken.DeepEquals(JToken.Parse(want), JToken.Parse(got))) throw new Exception($"want {want} got {got}"); }
async Task<T> Fails<T>(Func<Task> f, int? code = null) where T : Exception
{
    try { await f(); } catch (T e) { if (code != null) Same(code, (e as ApiException)?.ErrorCode); return e; }
    throw new Exception("no " + typeof(T).Name);
}
ClientOptions At(string s) => new() { Host = $"{api}/{run}/{s}/api/v1" };
ParInfinityClient Make(string s) => new("test-key", At(s));
async Task<JArray> Calls(string s) => JArray.Parse(await http.GetStringAsync($"{api}/{run}/{s}/_calls"));
Task<SmsSendResponse> Send(ParInfinityClient c) => c.SendSmsAsync("12025550123", "Hi", "b", "12345");
FileParameter Upload() => new("a.mp3", new MemoryStream(Encoding.UTF8.GetBytes("file-content")));

await Test("send, then a dead reused connection", async () =>
{
    var c = Make("reused-drop");
    Same("acba1293an", (await Send(c)).OriginationMessageId);
    await Fails<ResultUnknownException>(() => Send(c));
    var got = await Calls("reused-drop"); Same(2, got.Count);
    Same("POST /api/v1/sms/send/ test-key parinfinity-dotnet/0.2.1", $"{got[0]["method"]} {got[0]["path"]} {got[0]["auth"]} {got[0]["agent"]}");
    SameJson("""{"from":"12345","to":"12025550123","message":"Hi","bind_name":"b"}""", (string)got[0]["body"]);
});
var ops = JArray.Parse(await http.GetStringAsync(api + "/_ops")); Same(61, ops.Count);
var ok = Make("ok");
var areas = new object[] { ok.Sms, ok.Account, ok.Numbers, ok.Voice, ok.Email, ok.WhatsApp, ok.Rcs, ok.Media, ok.Flow, ok.AI };
string Low(string s) => s.ToLowerInvariant().Replace("_", "").Replace("-", "");
foreach (var op in ops) await Test((string)op["id"], () =>
{
    var (area, m) = areas.SelectMany(a => a.GetType().GetMethods().Select(x => (a, x))).FirstOrDefault(x => Low(x.x.Name) == Low((string)op["id"]));
    if (m == null) throw new Exception("no SDK method");
    var values = op["params"].ToDictionary(p => Low((string)p["name"]), p => (object)p["value"].ToString());
    foreach (var f in op["form"]) values[Low((string)f["name"])] = (bool)f["file"] ? Upload() : f["value"];
    var args = m.GetParameters().Select(p =>
    {
        if (values.TryGetValue(Low(p.Name), out var v)) return v is JToken t ? t.ToObject(p.ParameterType) : v;
        return p.HasDefaultValue ? p.DefaultValue : JsonConvert.DeserializeObject(op["body"].ToString(), p.ParameterType);
    }).ToArray();
    if (m.Invoke(area, args) == null) throw new Exception("no result");
    return Task.CompletedTask;
});
await Test("429", async () =>
{
    await Send(Make("limited")); Same(2, (await Calls("limited")).Count);
    var o = At("limited-always"); o.MaxRetries = 1;
    await Fails<ApiException>(() => Send(new("test-key", o)), 429); Same(2, (await Calls("limited-always")).Count);
    await Fails<ApiException>(() => Send(Make("limited-long")), 429); Same(1, (await Calls("limited-long")).Count);
    await new ParInfinityClient("test-key", new() { Host = $"{api}/{run}u/limited/api/v1" }).AI.CreateTranscriptionAsync(Upload(), "your-model", "order-1042-summary");
});
foreach (var s in new[] { "slow", "drop" }) await Test("never repeats: " + s, async () =>
{
    var o = At(s); o.Timeout = TimeSpan.FromMilliseconds(700);
    await Fails<ResultUnknownException>(() => Send(new("test-key", o))); Same(1, (await Calls(s)).Count);
});
await Test("errors", async () =>
{
    await Fails<ApiException>(() => Send(Make("e500")), 500); Same(1, (await Calls("e500")).Count);
    var e = await Fails<ApiException>(() => Make("e401").BalanceAsync(), 401);
    Same("Invalid token", ParInfinityClient.Reason(e)); Same(false, e.ToString().Contains("test-key"));
    await Fails<InvalidSignatureException>(() => Make("bad-signature").BalanceAsync());
    await Fails<ApiException>(() => Make("redirect").BalanceAsync(), 302); Same(0, (await Calls("stolen")).Count);
    await Fails<ConnectionFailedException>(() => new ParInfinityClient("k", new() { Host = "http://127.0.0.1:1" }).BalanceAsync());
    await Fails<ArgumentException>(() => { new ParInfinityClient(" "); return Task.CompletedTask; });
    await Fails<ArgumentException>(() => { new ParInfinityClient("k", new() { Host = "http://api.par-infinity.com/api/v1" }); return Task.CompletedTask; });
});
await Test("not found", async () =>
{
    var c = Make("empty");
    await Fails<ApiException>(() => c.Numbers.InboundOrderAsync("x"), 404); await Fails<ApiException>(() => c.WhatsApp.WhatsappTemplateAsync("x"), 404);
    Same(0, c.Numbers.InboundOrders().Data.Count); Same(0, c.Account.KycTypes().Data.Count);
});
await Test("trunk update", async () =>
{
    var n = Make("update").Numbers;
    n.InboundTrunkUpdate("t", new UpdateInboundTrunkRequest(label: "New"));
    n.InboundTrunkUpdate("t", new UpdateInboundTrunkRequest(strip: 0, prefix: ""));
    var got = await Calls("update"); SameJson("""{"label":"New"}""", (string)got[0]["body"]); SameJson("""{"strip":0,"prefix":""}""", (string)got[1]["body"]);
});
await Test("chat: text, images and AI errors", async () =>
{
    OpenAIChatRequest Chat(object content, bool? stream = null) => new(model: "m", messages: new() { new(role: ChatMessage.RoleEnum.User, content: content) }, stream: stream);
    var ai = Make("chat").AI;
    await ai.CreateOpenAIChatCompletionAsync(Chat("Hello"));
    await ai.CreateOpenAIChatCompletionAsync(Chat(new List<ChatContentPart> { new(type: ChatContentPart.TypeEnum.Text, text: "What is this?"), new(type: ChatContentPart.TypeEnum.ImageUrl, imageUrl: new(url: "https://example.com/a.png")) }));
    var got = await Calls("chat");
    Same("Hello", (string)JObject.Parse((string)got[0]["body"]).SelectToken("messages[0].content"));
    SameJson("""[{"type": "text", "text": "What is this?"}, {"type": "image_url", "image_url": {"url": "https://example.com/a.png"}}]""", JObject.Parse((string)got[1]["body"]).SelectToken("messages[0].content").ToString());
    Same("This model does not exist", ParInfinityClient.Reason(await Fails<ApiException>(() => Make("ai-error").AI.CreateOpenAIChatCompletionAsync(Chat("Hello")), 404)));
    // The README says that these do not work. When this fails, they do: change the README.
    await Fails<ApiException>(() => Make("stream").AI.CreateOpenAIChatCompletionAsync(Chat("Hello", true)));
    await Fails<ApiException>(() => Make("stream").AI.CreateChatCompletionAsync(new(model: "m", stream: true, messages: Chat("Hello").Messages)));
    await Fails<ApiException>(() => Make("text").AI.CreateOpenAITranscriptionAsync(Upload(), "m", responseFormat: "text"));
});
await Test("recording", async () =>
{
    var f = await Make("recording").Voice.GetCallRecordingAsync("call-123");
    var m = new MemoryStream(); await f.Content.CopyToAsync(m); Same("49443300FF0D0A", Convert.ToHexString(m.ToArray()));
});
await Test("webhook", () =>
{
    var body = Encoding.UTF8.GetBytes("""{"event_id":"1"}"""); var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    string Sign(long ts) => "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes("s"), Encoding.UTF8.GetBytes(ts + ".").Concat(body).ToArray())).ToLower();
    Same("True False False False False", string.Join(" ", Webhooks.Verify("s", $"{now}", Sign(now), body), Webhooks.Verify("x", $"{now}", Sign(now), body), Webhooks.Verify("s", $"{now}", Sign(now), new byte[1]), Webhooks.Verify("s", $"{now - 400}", Sign(now - 400), body), Webhooks.Verify("s", null, null, body)));
    return Task.CompletedTask;
});
Console.WriteLine($"{passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;

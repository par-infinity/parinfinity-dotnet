# ParInfinity.Api.SMSApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**Send3CX**](SMSApi.md#send3cx) | **POST** /sms/3cx/ | 3CX SMS provider |
| [**SendSMS**](SMSApi.md#sendsms) | **POST** /sms/send/ | Send a SMS |
| [**SendSMSBatch**](SMSApi.md#sendsmsbatch) | **POST** /sms/send/batch/ | Send Bulk SMS |
| [**SmsStatus**](SMSApi.md#smsstatus) | **GET** /sms/status/ | SMS Status |

<a id="send3cx"></a>
# **Send3CX**
> Send3CXResponse Send3CX (Send3CXRequest send3CXRequest)

3CX SMS provider

The SMS provider URL for 3CX. In 3CX add an SMS provider of type \"generic\" with the URL `https://api.par-infinity.com/api/v1/sms/3cx/` and your API key as the Bearer token. 3CX then sends your users' outgoing SMS here. To send SMS from your own systems, use **Send a SMS** (`/sms/send`).  - `from` must be one of your numbers whose SMS forwarding is **Webhook → 3CX webhook URL**. That number's   incoming SMS go to the same 3CX URL. - The message goes out through your account's **2-way SMS account**; billing is that SMS account's. - Long text is sent as one concatenated SMS with one `id`: up to 765 GSM characters, or 335 when any character   is Unicode (UCS-2). Longer text is refused. MMS (`media_urls`, `subject`) is not supported. - Delivery reports (`message.sent`, `message.finalized`) are sent to the number's 3CX webhook URL.  **Setup** 1. In 3CX add an SMS provider of type \"generic\": URL `https://api.par-infinity.com/api/v1/sms/3cx/`, your API    key (with the `sms` scope) as the Bearer token. Copy the **webhook URL** 3CX shows for it. 2. In the portal open **Numbers**, edit the number's settings: **Send SMS to** = Webhook, target **3CX webhook    URL**, and paste that 3CX webhook URL (https). 3. In 3CX assign the number (E.164 with `+`, e.g. `+12025550100`) to the users or queues that send and receive SMS.  Numbers are always sent to 3CX as E.164 with `+`. 3CX keeps a separate chat per number format, so type destinations in 3CX with `+` (e.g. `+12025550123`) to keep replies in the same chat.  **Events POSTed to the 3CX webhook URL** (JSON, `User-Agent: telcos-webhook-sender/1`). `data.id` is stable, so a retried event has the same id. - `message.received`: an SMS received on the number (long SMS joined; `payload.parts` = number of parts). - `message.sent`: the operator accepted your message (`payload.to[0].status` = `sent`). - `message.finalized`: the final result, `payload.to[0].status` = `delivered`, `delivery_failed` (receipt   UNDELIV, EXPIRED, REJECTD, DELETED or UNKNOWN) or `sending_failed` (refused when it was submitted).   Intermediate receipts (ENROUTE, ACCEPTD) are not sent.  ```json {\"data\": {\"event_type\": \"message.received\", \"id\": \"5f0c…\", \"occurred_at\": \"2026-12-18T10:15:02.000Z\",   \"record_type\": \"event\",   \"payload\": {\"id\": \"0dedc2c0-…\", \"direction\": \"inbound\", \"type\": \"SMS\",     \"from\": {\"phone_number\": \"+12025550123\"}, \"to\": [{\"phone_number\": \"+12025550100\"}],     \"text\": \"Hello\", \"received_at\": \"2026-12-18T10:15:01.000Z\", \"parts\": 1}},  \"meta\": {}} ``` 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ParInfinity.Api;
using ParInfinity.Client;
using ParInfinity.Model;

namespace Example
{
    public class Send3CXExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.par-infinity.com/api/v1";
            // Configure API key authorization: ApiKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new SMSApi(httpClient, config, httpClientHandler);
            var send3CXRequest = new Send3CXRequest(); // Send3CXRequest | 

            try
            {
                // 3CX SMS provider
                Send3CXResponse result = apiInstance.Send3CX(send3CXRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SMSApi.Send3CX: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the Send3CXWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // 3CX SMS provider
    ApiResponse<Send3CXResponse> response = apiInstance.Send3CXWithHttpInfo(send3CXRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SMSApi.Send3CXWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **send3CXRequest** | [**Send3CXRequest**](Send3CXRequest.md) |  |  |

### Return type

[**Send3CXResponse**](Send3CXResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Accepted. &#x60;id&#x60; is the message ID used in the delivery reports. |  -  |
| **400** | Invalid &#x60;from&#x60; / &#x60;to&#x60; (E.164 expected), empty or too long text, or MMS fields. |  -  |
| **401** | Unauthorized |  -  |
| **403** | Scope not allowed, the number is not forwarded to 3CX, or the destination opted out. |  -  |
| **429** | Too many messages per second for your SMS account; try again. |  -  |
| **404** | The account has no 2-way SMS account. |  -  |
| **405** | Method Not Allowed |  -  |
| **415** | Unsupported Media Type |  -  |
| **422** | Not sent: &#x60;Could Not send the Message&#x60; when there is no route for the destination on your SMS account, or &#x60;Could not process your request&#x60;. Details are in the SMS report.  |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="sendsms"></a>
# **SendSMS**
> SmsSendResponse SendSMS (SmsSend smsSend)

Send a SMS

Send an SMS to any number in the world.  **Encoding:** GSM 03.38 text is sent as is. Any other character (for example Arabic, Hindi or emoji) sends the whole message as Unicode (UCS-2), so a part holds fewer characters.  **Sender ID by country:** you can save a sender ID per country in the portal (**SMS → Sender IDs**). It is used when `from` is left out; if none is saved for the country of the number, the answer is `422`.  **Long messages:** a long message is delivered as one joined SMS and charged per part: over 160 GSM characters, each part holds 153; over 70 Unicode characters, each part holds 67. For a message longer than 159 characters `origination_message_id` is a list with one ID per joined SMS (each has up to 5 parts). If only some of them could be sent, the answer is an error with the IDs already sent in `origination_message_id`.  `pe_id` and `template_id` are optional. Send them together; they are passed to the operator with the message. PAR Infinity does not offer domestic SMS service in India.  **Delivery reports:** if the SMS account (`bind_name`) has an **HTTP DLR URL**, an `sms_status` event is POSTed there for this message: `sent` when the operator accepts it, then `delivered` or `failed`. `message_id` in the event is the `origination_message_id` of this response. Set the URL and its auth token on the SMS account (**HTTP DLR URL**, **HTTP DLR auth**). See **Webhooks → sms_status**. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ParInfinity.Api;
using ParInfinity.Client;
using ParInfinity.Model;

namespace Example
{
    public class SendSMSExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.par-infinity.com/api/v1";
            // Configure API key authorization: ApiKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new SMSApi(httpClient, config, httpClientHandler);
            var smsSend = new SmsSend(); // SmsSend | 

            try
            {
                // Send a SMS
                SmsSendResponse result = apiInstance.SendSMS(smsSend);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SMSApi.SendSMS: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendSMSWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send a SMS
    ApiResponse<SmsSendResponse> response = apiInstance.SendSMSWithHttpInfo(smsSend);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SMSApi.SendSMSWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **smsSend** | [**SmsSend**](SmsSend.md) |  |  |

### Return type

[**SmsSendResponse**](SmsSendResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Success |  -  |
| **400** | Bad Request |  -  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **404** | Not Found |  -  |
| **405** | Method Not Allowed |  -  |
| **415** | Unsupported Media Type |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="sendsmsbatch"></a>
# **SendSMSBatch**
> SmsSendResponseBatch SendSMSBatch (SmsSendBatch smsSendBatch)

Send Bulk SMS

Send an SMS to multiple numbers. The messages are queued and sent at the SMS account's throughput; the response returns a `batch_id`.  **Sender ID by country:** you can save a sender ID per country in the portal (**SMS → Sender IDs**). Send `sender_by_country: true` to use them, with `from` for the other countries. Without `from`, every number needs a saved sender ID, else the answer is `422` and nothing is sent.  `pe_id` and `template_id` are optional. Send them together; they are sent with every message. PAR Infinity does not offer domestic SMS service in India.  **Delivery reports:** if the SMS account (`bind_name`) has an **HTTP DLR URL**, `sms_status` events are POSTed there with this `batch_id`, `campaign_name` and the number (`to`): one `sent` or `failed` per number when it is submitted, then `delivered` or `failed` for each message part (`part` of `parts`; a long message has one event per part). See **Webhooks → sms_status**. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ParInfinity.Api;
using ParInfinity.Client;
using ParInfinity.Model;

namespace Example
{
    public class SendSMSBatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.par-infinity.com/api/v1";
            // Configure API key authorization: ApiKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new SMSApi(httpClient, config, httpClientHandler);
            var smsSendBatch = new SmsSendBatch(); // SmsSendBatch | 

            try
            {
                // Send Bulk SMS
                SmsSendResponseBatch result = apiInstance.SendSMSBatch(smsSendBatch);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SMSApi.SendSMSBatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendSMSBatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send Bulk SMS
    ApiResponse<SmsSendResponseBatch> response = apiInstance.SendSMSBatchWithHttpInfo(smsSendBatch);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SMSApi.SendSMSBatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **smsSendBatch** | [**SmsSendBatch**](SmsSendBatch.md) |  |  |

### Return type

[**SmsSendResponseBatch**](SmsSendResponseBatch.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Success |  -  |
| **400** | Bad Request |  -  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **404** | Not Found |  -  |
| **405** | Method Not Allowed |  -  |
| **415** | Unsupported Media Type |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="smsstatus"></a>
# **SmsStatus**
> SmsStatusResponse SmsStatus (string messageId, string date)

SMS Status

The delivery status of messages you sent, by the `origination_message_id` that `POST /sms/send` returned (a long message returns a list, one ID per joined SMS of up to 5 parts). Up to 10 IDs per request, all sent on the same UTC day given in `date`. IDs not found for your account on that day are listed in `not_found` (a message can take a few seconds to appear). 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ParInfinity.Api;
using ParInfinity.Client;
using ParInfinity.Model;

namespace Example
{
    public class SmsStatusExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.par-infinity.com/api/v1";
            // Configure API key authorization: ApiKeyAuth
            config.AddApiKey("Authorization", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("Authorization", "Bearer");

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new SMSApi(httpClient, config, httpClientHandler);
            var messageId = a1b2c3d4-e5f6-7890-abcd-ef1234567890;  // string | One message ID, or up to 10 separated by commas.
            var date = 06-12-2026;  // string | The UTC day the message was sent, DD-MM-YYYY.

            try
            {
                // SMS Status
                SmsStatusResponse result = apiInstance.SmsStatus(messageId, date);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SMSApi.SmsStatus: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SmsStatusWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // SMS Status
    ApiResponse<SmsStatusResponse> response = apiInstance.SmsStatusWithHttpInfo(messageId, date);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SMSApi.SmsStatusWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | One message ID, or up to 10 separated by commas. |  |
| **date** | **string** | The UTC day the message was sent, DD-MM-YYYY. |  |

### Return type

[**SmsStatusResponse**](SmsStatusResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Success |  -  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **405** | Method Not Allowed |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


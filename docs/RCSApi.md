# ParInfinity.Api.RCSApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ListRcsAgents**](RCSApi.md#listrcsagents) | **GET** /rcs/agents/ | List your RCS agents |
| [**ListRcsTemplates**](RCSApi.md#listrcstemplates) | **GET** /rcs/templates/ | List your RCS templates |
| [**RcsCapabilities**](RCSApi.md#rcscapabilities) | **GET** /rcs/capabilities/ | Check if a number can receive RCS |
| [**RcsMessageStatus**](RCSApi.md#rcsmessagestatus) | **GET** /rcs/status/ | Get the status of an RCS message |
| [**RevokeRcsMessage**](RCSApi.md#revokercsmessage) | **POST** /rcs/revoke/ | Take back an RCS message |
| [**SendRcsMessage**](RCSApi.md#sendrcsmessage) | **POST** /rcs/send/ | Send an RCS message |

<a id="listrcsagents"></a>
# **ListRcsAgents**
> ListRcsAgentsResponse ListRcsAgents ()

List your RCS agents

The API key needs the **rcs** scope and RCS must be active on your account. 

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
    public class ListRcsAgentsExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);

            try
            {
                // List your RCS agents
                ListRcsAgentsResponse result = apiInstance.ListRcsAgents();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.ListRcsAgents: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListRcsAgentsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List your RCS agents
    ApiResponse<ListRcsAgentsResponse> response = apiInstance.ListRcsAgentsWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.ListRcsAgentsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListRcsAgentsResponse**](ListRcsAgentsResponse.md)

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
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listrcstemplates"></a>
# **ListRcsTemplates**
> ListRcsTemplatesResponse ListRcsTemplates ()

List your RCS templates

The API key needs the **rcs** scope and RCS must be active on your account. 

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
    public class ListRcsTemplatesExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);

            try
            {
                // List your RCS templates
                ListRcsTemplatesResponse result = apiInstance.ListRcsTemplates();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.ListRcsTemplates: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListRcsTemplatesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List your RCS templates
    ApiResponse<ListRcsTemplatesResponse> response = apiInstance.ListRcsTemplatesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.ListRcsTemplatesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListRcsTemplatesResponse**](ListRcsTemplatesResponse.md)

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
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="rcscapabilities"></a>
# **RcsCapabilities**
> RcsCapabilitiesResponse RcsCapabilities (string from, string to)

Check if a number can receive RCS

The API key needs the **rcs** scope and RCS must be active on your account.  `reachable` is `false` when the phone has no RCS, or when your agent is not launched on its network. `features` lists what the phone supports. 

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
    public class RcsCapabilitiesExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);
            var from = my-agent;  // string | Agent ID
            var to = 12025550123;  // string | Number in international format

            try
            {
                // Check if a number can receive RCS
                RcsCapabilitiesResponse result = apiInstance.RcsCapabilities(from, to);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.RcsCapabilities: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RcsCapabilitiesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check if a number can receive RCS
    ApiResponse<RcsCapabilitiesResponse> response = apiInstance.RcsCapabilitiesWithHttpInfo(from, to);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.RcsCapabilitiesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **from** | **string** | Agent ID |  |
| **to** | **string** | Number in international format |  |

### Return type

[**RcsCapabilitiesResponse**](RcsCapabilitiesResponse.md)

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
| **502** | Bad Gateway |  -  |
| **503** | Service Unavailable |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="rcsmessagestatus"></a>
# **RcsMessageStatus**
> RcsMessageStatusResponse RcsMessageStatus (string messageId)

Get the status of an RCS message

The API key needs the **rcs** scope and RCS must be active on your account.  `status` is `queued`, `sent`, `delivered`, `read`, `failed`, `revoked`, or `expired` (its `ttl` ended before it was delivered). 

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
    public class RcsMessageStatusExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);
            var messageId = 0b7f2c3e-6a41-4c2d-9d55-2f1e8a7b9c10;  // string | `id` from **Send an RCS message**

            try
            {
                // Get the status of an RCS message
                RcsMessageStatusResponse result = apiInstance.RcsMessageStatus(messageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.RcsMessageStatus: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RcsMessageStatusWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the status of an RCS message
    ApiResponse<RcsMessageStatusResponse> response = apiInstance.RcsMessageStatusWithHttpInfo(messageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.RcsMessageStatusWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | &#x60;id&#x60; from **Send an RCS message** |  |

### Return type

[**RcsMessageStatusResponse**](RcsMessageStatusResponse.md)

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
| **404** | Not Found |  -  |
| **405** | Method Not Allowed |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="revokercsmessage"></a>
# **RevokeRcsMessage**
> RevokeRcsMessageResponse RevokeRcsMessage (RevokeRcsMessageRequest revokeRcsMessageRequest)

Take back an RCS message

The API key needs the **rcs** scope and RCS must be active on your account.  Works while the message is `sent` and not delivered yet. `revoked` is `false` when it was too late. 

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
    public class RevokeRcsMessageExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);
            var revokeRcsMessageRequest = new RevokeRcsMessageRequest(); // RevokeRcsMessageRequest | 

            try
            {
                // Take back an RCS message
                RevokeRcsMessageResponse result = apiInstance.RevokeRcsMessage(revokeRcsMessageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.RevokeRcsMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RevokeRcsMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Take back an RCS message
    ApiResponse<RevokeRcsMessageResponse> response = apiInstance.RevokeRcsMessageWithHttpInfo(revokeRcsMessageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.RevokeRcsMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **revokeRcsMessageRequest** | [**RevokeRcsMessageRequest**](RevokeRcsMessageRequest.md) |  |  |

### Return type

[**RevokeRcsMessageResponse**](RevokeRcsMessageResponse.md)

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
| **502** | Bad Gateway |  -  |
| **503** | Service Unavailable |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="sendrcsmessage"></a>
# **SendRcsMessage**
> SendRcsMessageResponse SendRcsMessage (SendRcsMessageRequest sendRcsMessageRequest)

Send an RCS message

The API key needs the **rcs** scope and RCS must be active on your account. Your main KYC must be completed.  What to send depends on `message_type`:  - `text`: `message` (up to 3072 characters). - `file`: `media_id` (from **Media**) or `link`, and optionally `thumbnail`. Links must be public and must not redirect. - `card`: `card`, one rich card. - `carousel`: `cards`, 2 to 10 rich cards, and optionally `card_width`. - `template`: `template_id` and its `variables`. Templates are made on **RCS → Templates**.  `suggestions` adds up to 11 buttons below the message (reply, open a link, call, show or share a location, calendar event, copy text). A card has up to 4 of its own.  The answer is `200` also when Google refused the message: check `status` (`sent` or `failed`). `error_code` `404` means that the number cannot be reached by RCS with this agent: send it another way, for example by SMS. `503` in `error_code` means Google was busy and did not take the message.  A message is charged when it is delivered: the text rate of your RCS rate plan for `text`, the rich rate for everything else. If RCS is blocked in your rate plan, the answer is `403`.  A number on your opt-out list for RCS answers `403`. After a user taps **Unsubscribe** in Google Messages, only messages with `traffic_type` `authentication`, `service_request` or `acknowledgement` can be sent to them. 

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
    public class SendRcsMessageExample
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
            var apiInstance = new RCSApi(httpClient, config, httpClientHandler);
            var sendRcsMessageRequest = new SendRcsMessageRequest(); // SendRcsMessageRequest | 

            try
            {
                // Send an RCS message
                SendRcsMessageResponse result = apiInstance.SendRcsMessage(sendRcsMessageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling RCSApi.SendRcsMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendRcsMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send an RCS message
    ApiResponse<SendRcsMessageResponse> response = apiInstance.SendRcsMessageWithHttpInfo(sendRcsMessageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling RCSApi.SendRcsMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **sendRcsMessageRequest** | [**SendRcsMessageRequest**](SendRcsMessageRequest.md) |  |  |

### Return type

[**SendRcsMessageResponse**](SendRcsMessageResponse.md)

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
| **405** | Method Not Allowed |  -  |
| **415** | Unsupported Media Type |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


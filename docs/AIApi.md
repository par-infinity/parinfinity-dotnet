# ParInfinity.Api.AIApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateChatCompletion**](AIApi.md#createchatcompletion) | **POST** /ai/chat/completions/ | Chat completion |
| [**CreateTranscription**](AIApi.md#createtranscription) | **POST** /ai/audio/transcriptions/ | Transcribe audio |
| [**GetAIRequest**](AIApi.md#getairequest) | **GET** /ai/requests/{request_id}/ | Get an AI request |

<a id="createchatcompletion"></a>
# **CreateChatCompletion**
> AIRequest CreateChatCompletion (string idempotencyKey, ChatCompletionRequest chatCompletionRequest)

Chat completion

Send a conversation to a model and get its answer. The answer is in `result`.  Tools are never run by us: when the model wants one, `result` has the tool call for you to run. Streaming is not available: leave `stream` out. 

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
    public class CreateChatCompletionExample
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
            var apiInstance = new AIApi(httpClient, config, httpClientHandler);
            var idempotencyKey = order-1042-summary;  // string | 8 to 128 characters, different for each new request.
            var chatCompletionRequest = new ChatCompletionRequest(); // ChatCompletionRequest | 

            try
            {
                // Chat completion
                AIRequest result = apiInstance.CreateChatCompletion(idempotencyKey, chatCompletionRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.CreateChatCompletion: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateChatCompletionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Chat completion
    ApiResponse<AIRequest> response = apiInstance.CreateChatCompletionWithHttpInfo(idempotencyKey, chatCompletionRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.CreateChatCompletionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **idempotencyKey** | **string** | 8 to 128 characters, different for each new request. |  |
| **chatCompletionRequest** | [**ChatCompletionRequest**](ChatCompletionRequest.md) |  |  |

### Return type

[**AIRequest**](AIRequest.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Completed |  -  |
| **202** | Not finished yet, or the charge is still being settled; ask again with **Get an AI request** |  -  |
| **400** | The request is not valid |  -  |
| **401** | Missing or invalid API key |  -  |
| **402** | Balance not available |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **405** | Method Not Allowed |  -  |
| **409** | The Idempotency-Key was used for a different request, or the account changed meanwhile; try again |  -  |
| **413** | The request is too large |  -  |
| **415** | Unsupported Media Type |  -  |
| **429** | A limit of your account or API key was reached |  -  |
| **501** | Streaming is not available |  -  |
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createtranscription"></a>
# **CreateTranscription**
> AIRequest CreateTranscription (string idempotencyKey, FileParameter file, string model, string? extraArgs = null, string? async = null)

Transcribe audio

Turn an audio file into text. By default the file is queued and the answer is `202`: ask for the result with **Get an AI request**. With `async` = `false` the answer has the result. 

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
    public class CreateTranscriptionExample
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
            var apiInstance = new AIApi(httpClient, config, httpClientHandler);
            var idempotencyKey = order-1042-summary;  // string | 8 to 128 characters, different for each new request.
            var file = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // FileParameter | The audio file. Size and length are limited by your account.
            var model = "model_example";  // string | A model enabled for your account.
            var extraArgs = "extraArgs_example";  // string? | Optional JSON text with `language`, `prompt` or `temperature`. (optional) 
            var async = "true";  // string? | `false`: wait for the result. (optional)  (default to true)

            try
            {
                // Transcribe audio
                AIRequest result = apiInstance.CreateTranscription(idempotencyKey, file, model, extraArgs, async);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.CreateTranscription: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateTranscriptionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Transcribe audio
    ApiResponse<AIRequest> response = apiInstance.CreateTranscriptionWithHttpInfo(idempotencyKey, file, model, extraArgs, async);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.CreateTranscriptionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **idempotencyKey** | **string** | 8 to 128 characters, different for each new request. |  |
| **file** | **FileParameter****FileParameter** | The audio file. Size and length are limited by your account. |  |
| **model** | **string** | A model enabled for your account. |  |
| **extraArgs** | **string?** | Optional JSON text with &#x60;language&#x60;, &#x60;prompt&#x60; or &#x60;temperature&#x60;. | [optional]  |
| **async** | **string?** | &#x60;false&#x60;: wait for the result. | [optional] [default to true] |

### Return type

[**AIRequest**](AIRequest.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Completed |  -  |
| **202** | Not finished yet, or the charge is still being settled; ask again with **Get an AI request** |  -  |
| **400** | The request is not valid |  -  |
| **401** | Missing or invalid API key |  -  |
| **402** | Balance not available |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **405** | Method Not Allowed |  -  |
| **409** | The Idempotency-Key was used for a different request, or the account changed meanwhile; try again |  -  |
| **413** | The file is too large or too long |  -  |
| **415** | The audio format is not supported |  -  |
| **429** | A limit of your account or API key was reached |  -  |
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getairequest"></a>
# **GetAIRequest**
> AIRequest GetAIRequest (string requestId)

Get an AI request

The state, result, usage and charge of one of your AI requests. 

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
    public class GetAIRequestExample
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
            var apiInstance = new AIApi(httpClient, config, httpClientHandler);
            var requestId = "requestId_example";  // string | `request_id` from the answer of the request

            try
            {
                // Get an AI request
                AIRequest result = apiInstance.GetAIRequest(requestId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.GetAIRequest: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAIRequestWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get an AI request
    ApiResponse<AIRequest> response = apiInstance.GetAIRequestWithHttpInfo(requestId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.GetAIRequestWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **requestId** | **string** | &#x60;request_id&#x60; from the answer of the request |  |

### Return type

[**AIRequest**](AIRequest.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Completed |  -  |
| **202** | Not finished yet, or the charge is still being settled; ask again with **Get an AI request** |  -  |
| **401** | Missing or invalid API key |  -  |
| **403** | The API key has no ai scope |  -  |
| **404** | Request not found |  -  |
| **405** | Method Not Allowed |  -  |
| **429** | API rate limit exceeded |  -  |
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


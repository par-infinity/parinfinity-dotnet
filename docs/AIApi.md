# ParInfinity.Api.AIApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateChatCompletion**](AIApi.md#createchatcompletion) | **POST** /ai/chat/completions/ | Chat completion |
| [**CreateOpenAIChatCompletion**](AIApi.md#createopenaichatcompletion) | **POST** /ai/openai/chat/completions/ | Chat completion (OpenAI format) |
| [**CreateOpenAITranscription**](AIApi.md#createopenaitranscription) | **POST** /ai/openai/audio/transcriptions/ | Transcribe audio (OpenAI format) |
| [**CreateTranscription**](AIApi.md#createtranscription) | **POST** /ai/audio/transcriptions/ | Transcribe audio |
| [**GetAIModel**](AIApi.md#getaimodel) | **GET** /ai/openai/models/{model_id}/ | Get a model (OpenAI format) |
| [**GetAIRequest**](AIApi.md#getairequest) | **GET** /ai/requests/{request_id}/ | Get an AI request |
| [**ListAIModels**](AIApi.md#listaimodels) | **GET** /ai/openai/models/ | List models (OpenAI format) |

<a id="createchatcompletion"></a>
# **CreateChatCompletion**
> AIRequest CreateChatCompletion (ChatCompletionRequest chatCompletionRequest, string? idempotencyKey = null)

Chat completion

Send a conversation to a model and get its answer. The answer is in `result`.  Tools are never run by us: when the model wants one, `result` has the tool call for you to run.  With `stream` = `true` the answer is a list of server-sent events: `data:` with a part of the answer, at the end `event: settlement` and `data: [DONE]`; `event: error` if it fails.  For a library made for OpenAI, use **Chat completion (OpenAI format)**. 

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
            var chatCompletionRequest = new ChatCompletionRequest(); // ChatCompletionRequest | 
            var idempotencyKey = order-1042-summary;  // string? | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. (optional) 

            try
            {
                // Chat completion
                AIRequest result = apiInstance.CreateChatCompletion(chatCompletionRequest, idempotencyKey);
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
    ApiResponse<AIRequest> response = apiInstance.CreateChatCompletionWithHttpInfo(chatCompletionRequest, idempotencyKey);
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
| **chatCompletionRequest** | [**ChatCompletionRequest**](ChatCompletionRequest.md) |  |  |
| **idempotencyKey** | **string?** | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. | [optional]  |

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
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createopenaichatcompletion"></a>
# **CreateOpenAIChatCompletion**
> OpenAIChatResponse CreateOpenAIChatCompletion (OpenAIChatRequest openAIChatRequest, string? idempotencyKey = null)

Chat completion (OpenAI format)

The same service as **Chat completion**, with the request and answer of OpenAI, so that libraries and tools made for OpenAI work: set the base URL to `https://api.par-infinity.com/api/v1/ai/openai` and use your API key.  With `stream` = `true` the answer is a list of `data:` events with `chat.completion.chunk` objects, then `data: [DONE]`. Tools are never run by us: the answer has the tool call for you to run. 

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
    public class CreateOpenAIChatCompletionExample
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
            var openAIChatRequest = new OpenAIChatRequest(); // OpenAIChatRequest | 
            var idempotencyKey = order-1042-summary;  // string? | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. (optional) 

            try
            {
                // Chat completion (OpenAI format)
                OpenAIChatResponse result = apiInstance.CreateOpenAIChatCompletion(openAIChatRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.CreateOpenAIChatCompletion: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateOpenAIChatCompletionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Chat completion (OpenAI format)
    ApiResponse<OpenAIChatResponse> response = apiInstance.CreateOpenAIChatCompletionWithHttpInfo(openAIChatRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.CreateOpenAIChatCompletionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **openAIChatRequest** | [**OpenAIChatRequest**](OpenAIChatRequest.md) |  |  |
| **idempotencyKey** | **string?** | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. | [optional]  |

### Return type

[**OpenAIChatResponse**](OpenAIChatResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, text/event-stream


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The request is not valid |  -  |
| **401** | Missing or invalid API key |  -  |
| **402** | Balance not available |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **405** | Method Not Allowed |  -  |
| **409** | The Idempotency-Key was used for a different request, or that request is still running |  -  |
| **413** | The request is too large |  -  |
| **415** | Unsupported Media Type |  -  |
| **429** | A limit of your account or API key was reached |  -  |
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createopenaitranscription"></a>
# **CreateOpenAITranscription**
> OpenAITranscription CreateOpenAITranscription (FileParameter file, string model, string? idempotencyKey = null, string? language = null, string? prompt = null, decimal? temperature = null, string? responseFormat = null)

Transcribe audio (OpenAI format)

Turn an audio file into text; the answer has the text. For long files, **Transcribe audio** can work in the background. 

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
    public class CreateOpenAITranscriptionExample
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
            var file = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // FileParameter | The audio file. Size and length are limited by your account.
            var model = "model_example";  // string | 
            var idempotencyKey = order-1042-summary;  // string? | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. (optional) 
            var language = "language_example";  // string? |  (optional) 
            var prompt = "prompt_example";  // string? |  (optional) 
            var temperature = 8.14D;  // decimal? |  (optional) 
            var responseFormat = "json";  // string? |  (optional)  (default to json)

            try
            {
                // Transcribe audio (OpenAI format)
                OpenAITranscription result = apiInstance.CreateOpenAITranscription(file, model, idempotencyKey, language, prompt, temperature, responseFormat);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.CreateOpenAITranscription: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateOpenAITranscriptionWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Transcribe audio (OpenAI format)
    ApiResponse<OpenAITranscription> response = apiInstance.CreateOpenAITranscriptionWithHttpInfo(file, model, idempotencyKey, language, prompt, temperature, responseFormat);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.CreateOpenAITranscriptionWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **file** | **FileParameter****FileParameter** | The audio file. Size and length are limited by your account. |  |
| **model** | **string** |  |  |
| **idempotencyKey** | **string?** | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. | [optional]  |
| **language** | **string?** |  | [optional]  |
| **prompt** | **string?** |  | [optional]  |
| **temperature** | **decimal?** |  | [optional]  |
| **responseFormat** | **string?** |  | [optional] [default to json] |

### Return type

[**OpenAITranscription**](OpenAITranscription.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: application/json, text/plain


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The request is not valid |  -  |
| **401** | Missing or invalid API key |  -  |
| **402** | Balance not available |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **405** | Method Not Allowed |  -  |
| **409** | The Idempotency-Key was used for a different request, or that request is still running |  -  |
| **413** | The request is too large |  -  |
| **415** | Unsupported Media Type |  -  |
| **429** | A limit of your account or API key was reached |  -  |
| **502** | The request failed |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createtranscription"></a>
# **CreateTranscription**
> AIRequest CreateTranscription (FileParameter file, string model, string? idempotencyKey = null, string? extraArgs = null, string? async = null)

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
            var file = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // FileParameter | The audio file. Size and length are limited by your account.
            var model = "model_example";  // string | A model enabled for your account.
            var idempotencyKey = order-1042-summary;  // string? | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. (optional) 
            var extraArgs = "extraArgs_example";  // string? | Optional JSON text with `language`, `prompt` or `temperature`. (optional) 
            var async = "true";  // string? | `false`: wait for the result. (optional)  (default to true)

            try
            {
                // Transcribe audio
                AIRequest result = apiInstance.CreateTranscription(file, model, idempotencyKey, extraArgs, async);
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
    ApiResponse<AIRequest> response = apiInstance.CreateTranscriptionWithHttpInfo(file, model, idempotencyKey, extraArgs, async);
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
| **file** | **FileParameter****FileParameter** | The audio file. Size and length are limited by your account. |  |
| **model** | **string** | A model enabled for your account. |  |
| **idempotencyKey** | **string?** | Optional, 8 to 128 characters, different for each new request. A repeat with the same key gets the first answer and is charged once. | [optional]  |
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

<a id="getaimodel"></a>
# **GetAIModel**
> AIModel GetAIModel (string modelId)

Get a model (OpenAI format)

One model your account can use. 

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
    public class GetAIModelExample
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
            var modelId = "modelId_example";  // string | 

            try
            {
                // Get a model (OpenAI format)
                AIModel result = apiInstance.GetAIModel(modelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.GetAIModel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAIModelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a model (OpenAI format)
    ApiResponse<AIModel> response = apiInstance.GetAIModelWithHttpInfo(modelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.GetAIModelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **modelId** | **string** |  |  |

### Return type

[**AIModel**](AIModel.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **401** | Missing or invalid API key |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **404** | The model does not exist or is not enabled for your account |  -  |
| **405** | Method Not Allowed |  -  |
| **429** | A limit of your account or API key was reached |  -  |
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

<a id="listaimodels"></a>
# **ListAIModels**
> AIModelList ListAIModels ()

List models (OpenAI format)

The models your account can use now. 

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
    public class ListAIModelsExample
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

            try
            {
                // List models (OpenAI format)
                AIModelList result = apiInstance.ListAIModels();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AIApi.ListAIModels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAIModelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List models (OpenAI format)
    ApiResponse<AIModelList> response = apiInstance.ListAIModelsWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AIApi.ListAIModelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**AIModelList**](AIModelList.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **401** | Missing or invalid API key |  -  |
| **403** | AI or the model is not enabled for your account, or the API key has no ai scope |  -  |
| **405** | Method Not Allowed |  -  |
| **429** | A limit of your account or API key was reached |  -  |
| **503** | The service is not available; try again later |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


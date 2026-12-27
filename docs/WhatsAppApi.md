# ParInfinity.Api.WhatsAppApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SendWhatsappMessage**](WhatsAppApi.md#sendwhatsappmessage) | **POST** /whatsapp/send/ | Send a WhatsApp message |
| [**WhatsappBusiness**](WhatsAppApi.md#whatsappbusiness) | **GET** /whatsapp/business/{business_id}/ | Get a WhatsApp business |
| [**WhatsappBusinesses**](WhatsAppApi.md#whatsappbusinesses) | **GET** /whatsapp/business/ | List WhatsApp businesses |
| [**WhatsappInteractive**](WhatsAppApi.md#whatsappinteractive) | **GET** /whatsapp/interactive/{interactive_id}/ | Get an interactive message |
| [**WhatsappInteractives**](WhatsAppApi.md#whatsappinteractives) | **GET** /whatsapp/interactives/ | List interactive messages |
| [**WhatsappMessageStatus**](WhatsAppApi.md#whatsappmessagestatus) | **GET** /whatsapp/status/ | Get the status of a WhatsApp message |
| [**WhatsappNumber**](WhatsAppApi.md#whatsappnumber) | **GET** /whatsapp/number/{number_id}/ | Get a WhatsApp number |
| [**WhatsappNumbers**](WhatsAppApi.md#whatsappnumbers) | **GET** /whatsapp/numbers/ | List WhatsApp numbers |
| [**WhatsappTemplate**](WhatsAppApi.md#whatsapptemplate) | **GET** /whatsapp/template/{template_id}/ | Get a WhatsApp template |
| [**WhatsappTemplates**](WhatsAppApi.md#whatsapptemplates) | **GET** /whatsapp/templates/ | List WhatsApp templates |

<a id="sendwhatsappmessage"></a>
# **SendWhatsappMessage**
> SendWhatsappMessageResponse SendWhatsappMessage (SendWhatsappMessageRequest sendWhatsappMessageRequest)

Send a WhatsApp message

Send one WhatsApp message from one of your WhatsApp numbers. The API key needs the **whatsapp** scope, and your main KYC must be completed.  What to send depends on `message_type`:  - `text`: `message`, and optionally `preview_url`. - `location`: `longitude` and `latitude`, and optionally `location_name` and `location_address`. - `image`, `video`, `document`, `audio`, `sticker`: `media_id` or `link`, and for a document optionally `filename`. - `template`: `template_id`, and what the template needs: `header_variable` (text header with a variable), `media_id` or `link` (image, video or document header) and optionally `filename` (document), `longitude` and `latitude` and optionally `location_name` and `location_address` (location header), `body_variables`, `url_variable` (button link with a variable). - `interactive`: `interactive_id`.  The answer is `200` also when WhatsApp refused the message: check `status` (`sent` or `failed`). A number that opted out of your WhatsApp messages, a country blocked in your WhatsApp rates, an account without active WhatsApp and a reached spending limit answer `403`. An unknown `from` number answers `405`. 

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
    public class SendWhatsappMessageExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var sendWhatsappMessageRequest = new SendWhatsappMessageRequest(); // SendWhatsappMessageRequest | 

            try
            {
                // Send a WhatsApp message
                SendWhatsappMessageResponse result = apiInstance.SendWhatsappMessage(sendWhatsappMessageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.SendWhatsappMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendWhatsappMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send a WhatsApp message
    ApiResponse<SendWhatsappMessageResponse> response = apiInstance.SendWhatsappMessageWithHttpInfo(sendWhatsappMessageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.SendWhatsappMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **sendWhatsappMessageRequest** | [**SendWhatsappMessageRequest**](SendWhatsappMessageRequest.md) |  |  |

### Return type

[**SendWhatsappMessageResponse**](SendWhatsappMessageResponse.md)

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

<a id="whatsappbusiness"></a>
# **WhatsappBusiness**
> ListWhatsappBusinessesResponse WhatsappBusiness (string businessId)

Get a WhatsApp business

Returns one WhatsApp Business account, as a list with one entry. An unknown ID answers `200` with an empty `data` list. 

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
    public class WhatsappBusinessExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var businessId = "businessId_example";  // string | `business_id` from **List WhatsApp businesses**

            try
            {
                // Get a WhatsApp business
                ListWhatsappBusinessesResponse result = apiInstance.WhatsappBusiness(businessId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappBusiness: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappBusinessWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a WhatsApp business
    ApiResponse<ListWhatsappBusinessesResponse> response = apiInstance.WhatsappBusinessWithHttpInfo(businessId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappBusinessWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **businessId** | **string** | &#x60;business_id&#x60; from **List WhatsApp businesses** |  |

### Return type

[**ListWhatsappBusinessesResponse**](ListWhatsappBusinessesResponse.md)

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

<a id="whatsappbusinesses"></a>
# **WhatsappBusinesses**
> ListWhatsappBusinessesResponse WhatsappBusinesses ()

List WhatsApp businesses

Returns your WhatsApp Business accounts. The API key needs the **whatsapp** scope. 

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
    public class WhatsappBusinessesExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);

            try
            {
                // List WhatsApp businesses
                ListWhatsappBusinessesResponse result = apiInstance.WhatsappBusinesses();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappBusinesses: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappBusinessesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List WhatsApp businesses
    ApiResponse<ListWhatsappBusinessesResponse> response = apiInstance.WhatsappBusinessesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappBusinessesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListWhatsappBusinessesResponse**](ListWhatsappBusinessesResponse.md)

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

<a id="whatsappinteractive"></a>
# **WhatsappInteractive**
> GetWhatsappInteractiveResponse WhatsappInteractive (string interactiveId)

Get an interactive message

Returns one interactive message with its content (`interactive`), as a list with one entry. An unknown ID answers `200` with an empty `data` list. 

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
    public class WhatsappInteractiveExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var interactiveId = "interactiveId_example";  // string | `interactive_id` from **List interactive messages**

            try
            {
                // Get an interactive message
                GetWhatsappInteractiveResponse result = apiInstance.WhatsappInteractive(interactiveId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappInteractive: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappInteractiveWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get an interactive message
    ApiResponse<GetWhatsappInteractiveResponse> response = apiInstance.WhatsappInteractiveWithHttpInfo(interactiveId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappInteractiveWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **interactiveId** | **string** | &#x60;interactive_id&#x60; from **List interactive messages** |  |

### Return type

[**GetWhatsappInteractiveResponse**](GetWhatsappInteractiveResponse.md)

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

<a id="whatsappinteractives"></a>
# **WhatsappInteractives**
> ListWhatsappInteractivesResponse WhatsappInteractives ()

List interactive messages

Returns your saved interactive messages, without their content. The API key needs the **whatsapp** scope. 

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
    public class WhatsappInteractivesExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);

            try
            {
                // List interactive messages
                ListWhatsappInteractivesResponse result = apiInstance.WhatsappInteractives();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappInteractives: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappInteractivesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List interactive messages
    ApiResponse<ListWhatsappInteractivesResponse> response = apiInstance.WhatsappInteractivesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappInteractivesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListWhatsappInteractivesResponse**](ListWhatsappInteractivesResponse.md)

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

<a id="whatsappmessagestatus"></a>
# **WhatsappMessageStatus**
> GetWhatsappMessageStatusResponse WhatsappMessageStatus (string messageId)

Get the status of a WhatsApp message

Returns one message, as a list with one entry. The API key needs the **whatsapp** or the **sms** scope. 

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
    public class WhatsappMessageStatusExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var messageId = 0b7f2c3e-6a41-4c2d-9d55-2f1e8a7b9c10;  // string | `id` or `wa_id` from **Send a WhatsApp message**

            try
            {
                // Get the status of a WhatsApp message
                GetWhatsappMessageStatusResponse result = apiInstance.WhatsappMessageStatus(messageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappMessageStatus: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappMessageStatusWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the status of a WhatsApp message
    ApiResponse<GetWhatsappMessageStatusResponse> response = apiInstance.WhatsappMessageStatusWithHttpInfo(messageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappMessageStatusWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | &#x60;id&#x60; or &#x60;wa_id&#x60; from **Send a WhatsApp message** |  |

### Return type

[**GetWhatsappMessageStatusResponse**](GetWhatsappMessageStatusResponse.md)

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

<a id="whatsappnumber"></a>
# **WhatsappNumber**
> ListWhatsappNumbersResponse WhatsappNumber (string numberId)

Get a WhatsApp number

Returns one WhatsApp number, as a list with one entry. An unknown ID answers `200` with an empty `data` list. 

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
    public class WhatsappNumberExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var numberId = "numberId_example";  // string | `phone_number_id` from **List WhatsApp numbers**

            try
            {
                // Get a WhatsApp number
                ListWhatsappNumbersResponse result = apiInstance.WhatsappNumber(numberId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappNumber: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappNumberWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a WhatsApp number
    ApiResponse<ListWhatsappNumbersResponse> response = apiInstance.WhatsappNumberWithHttpInfo(numberId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappNumberWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **numberId** | **string** | &#x60;phone_number_id&#x60; from **List WhatsApp numbers** |  |

### Return type

[**ListWhatsappNumbersResponse**](ListWhatsappNumbersResponse.md)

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

<a id="whatsappnumbers"></a>
# **WhatsappNumbers**
> ListWhatsappNumbersResponse WhatsappNumbers ()

List WhatsApp numbers

Returns your WhatsApp numbers. The API key needs the **whatsapp** scope. 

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
    public class WhatsappNumbersExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);

            try
            {
                // List WhatsApp numbers
                ListWhatsappNumbersResponse result = apiInstance.WhatsappNumbers();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappNumbers: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappNumbersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List WhatsApp numbers
    ApiResponse<ListWhatsappNumbersResponse> response = apiInstance.WhatsappNumbersWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappNumbersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListWhatsappNumbersResponse**](ListWhatsappNumbersResponse.md)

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

<a id="whatsapptemplate"></a>
# **WhatsappTemplate**
> GetWhatsappTemplateResponse WhatsappTemplate (string templateId)

Get a WhatsApp template

Returns one template with its content (`components`), as a list with one entry. An unknown ID answers `200` with an empty `data` list. 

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
    public class WhatsappTemplateExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);
            var templateId = "templateId_example";  // string | `template_id` from **List WhatsApp templates**

            try
            {
                // Get a WhatsApp template
                GetWhatsappTemplateResponse result = apiInstance.WhatsappTemplate(templateId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappTemplate: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappTemplateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a WhatsApp template
    ApiResponse<GetWhatsappTemplateResponse> response = apiInstance.WhatsappTemplateWithHttpInfo(templateId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappTemplateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **templateId** | **string** | &#x60;template_id&#x60; from **List WhatsApp templates** |  |

### Return type

[**GetWhatsappTemplateResponse**](GetWhatsappTemplateResponse.md)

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

<a id="whatsapptemplates"></a>
# **WhatsappTemplates**
> ListWhatsappTemplatesResponse WhatsappTemplates ()

List WhatsApp templates

Returns your WhatsApp message templates, without their content. The API key needs the **whatsapp** scope. 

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
    public class WhatsappTemplatesExample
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
            var apiInstance = new WhatsAppApi(httpClient, config, httpClientHandler);

            try
            {
                // List WhatsApp templates
                ListWhatsappTemplatesResponse result = apiInstance.WhatsappTemplates();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WhatsAppApi.WhatsappTemplates: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the WhatsappTemplatesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List WhatsApp templates
    ApiResponse<ListWhatsappTemplatesResponse> response = apiInstance.WhatsappTemplatesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WhatsAppApi.WhatsappTemplatesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**ListWhatsappTemplatesResponse**](ListWhatsappTemplatesResponse.md)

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


# ParInfinity.Api.AccountApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ClientBalance**](AccountApi.md#clientbalance) | **GET** /balance/ | Get Balance |
| [**ClientKYC**](AccountApi.md#clientkyc) | **GET** /kyc/{kyc_id}/ | Get KYC |
| [**ClientKYCs**](AccountApi.md#clientkycs) | **GET** /kyc/ | Get KYC&#39;s |
| [**ClientKYCsPost**](AccountApi.md#clientkycspost) | **POST** /kyc/ | Create KYC |
| [**ClientKycDocuments**](AccountApi.md#clientkycdocuments) | **POST** /kyc/documents/ | Attach Document |
| [**KycTypes**](AccountApi.md#kyctypes) | **GET** /kyc/types/ | Get KYC Types |
| [**SmsReports**](AccountApi.md#smsreports) | **GET** /reports/sms/ | Get SMS Reports |
| [**VoiceReports**](AccountApi.md#voicereports) | **GET** /reports/voice/ | Get Voice Reports |

<a id="clientbalance"></a>
# **ClientBalance**
> Balance ClientBalance ()

Get Balance

Get your current balance 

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
    public class ClientBalanceExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);

            try
            {
                // Get Balance
                Balance result = apiInstance.ClientBalance();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.ClientBalance: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ClientBalanceWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Balance
    ApiResponse<Balance> response = apiInstance.ClientBalanceWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.ClientBalanceWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**Balance**](Balance.md)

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

<a id="clientkyc"></a>
# **ClientKYC**
> GetClientKYC ClientKYC (string kycId)

Get KYC

Returns KYC information for particular KYC. An unknown ID answers `200` with an empty `data` object. 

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
    public class ClientKYCExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var kycId = "kycId_example";  // string | Unique ID of the KYC

            try
            {
                // Get KYC
                GetClientKYC result = apiInstance.ClientKYC(kycId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.ClientKYC: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ClientKYCWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get KYC
    ApiResponse<GetClientKYC> response = apiInstance.ClientKYCWithHttpInfo(kycId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.ClientKYCWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **kycId** | **string** | Unique ID of the KYC |  |

### Return type

[**GetClientKYC**](GetClientKYC.md)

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

<a id="clientkycs"></a>
# **ClientKYCs**
> GetClientKYCs ClientKYCs (int? pageNumber = null, int? pageSize = null)

Get KYC's

Returns a list of KYC's 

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
    public class ClientKYCsExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var pageNumber = 1;  // int? | Page number, starting at 1 (optional)  (default to 1)
            var pageSize = 10;  // int? | Items per page (optional)  (default to 10)

            try
            {
                // Get KYC's
                GetClientKYCs result = apiInstance.ClientKYCs(pageNumber, pageSize);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.ClientKYCs: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ClientKYCsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get KYC's
    ApiResponse<GetClientKYCs> response = apiInstance.ClientKYCsWithHttpInfo(pageNumber, pageSize);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.ClientKYCsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageNumber** | **int?** | Page number, starting at 1 | [optional] [default to 1] |
| **pageSize** | **int?** | Items per page | [optional] [default to 10] |

### Return type

[**GetClientKYCs**](GetClientKYCs.md)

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

<a id="clientkycspost"></a>
# **ClientKYCsPost**
> CreateKYCResponse ClientKYCsPost (CreateKYCRequest createKYCRequest)

Create KYC

Create a new KYC. The fields needed depend on `kyc_type`. Countries are country names, as in the portal's lists. A missing or wrong field answers `403` with the reason. 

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
    public class ClientKYCsPostExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var createKYCRequest = new CreateKYCRequest(); // CreateKYCRequest | 

            try
            {
                // Create KYC
                CreateKYCResponse result = apiInstance.ClientKYCsPost(createKYCRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.ClientKYCsPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ClientKYCsPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create KYC
    ApiResponse<CreateKYCResponse> response = apiInstance.ClientKYCsPostWithHttpInfo(createKYCRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.ClientKYCsPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createKYCRequest** | [**CreateKYCRequest**](CreateKYCRequest.md) |  |  |

### Return type

[**CreateKYCResponse**](CreateKYCResponse.md)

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

<a id="clientkycdocuments"></a>
# **ClientKycDocuments**
> UploadKYCDocumentResponse ClientKycDocuments (FileParameter mediaFile, string mediaName, string kycId, string kycDocType)

Attach Document

Attach KYC documents to the KYC record 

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
    public class ClientKycDocumentsExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var mediaFile = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // FileParameter | 
            var mediaName = "mediaName_example";  // string | 
            var kycId = "kycId_example";  // string | 
            var kycDocType = "kycDocType_example";  // string | 

            try
            {
                // Attach Document
                UploadKYCDocumentResponse result = apiInstance.ClientKycDocuments(mediaFile, mediaName, kycId, kycDocType);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.ClientKycDocuments: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ClientKycDocumentsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Attach Document
    ApiResponse<UploadKYCDocumentResponse> response = apiInstance.ClientKycDocumentsWithHttpInfo(mediaFile, mediaName, kycId, kycDocType);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.ClientKycDocumentsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **mediaFile** | **FileParameter****FileParameter** |  |  |
| **mediaName** | **string** |  |  |
| **kycId** | **string** |  |  |
| **kycDocType** | **string** |  |  |

### Return type

[**UploadKYCDocumentResponse**](UploadKYCDocumentResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: multipart/form-data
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

<a id="kyctypes"></a>
# **KycTypes**
> GetKycTypes KycTypes ()

Get KYC Types

Returns list of KYC Types Available 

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
    public class KycTypesExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);

            try
            {
                // Get KYC Types
                GetKycTypes result = apiInstance.KycTypes();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.KycTypes: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the KycTypesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get KYC Types
    ApiResponse<GetKycTypes> response = apiInstance.KycTypesWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.KycTypesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetKycTypes**](GetKycTypes.md)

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

<a id="smsreports"></a>
# **SmsReports**
> GetSMSReports SmsReports (int? pageNumber = null, int? pageSize = null, string? sort = null, string? startDate = null, string? endDate = null, string? countryCode = null, string? source = null, string? destination = null, string? direction = null)

Get SMS Reports

Get SMS EDR 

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
    public class SmsReportsExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var pageNumber = 1;  // int? | Page number, starting at 1 (optional)  (default to 1)
            var pageSize = 10;  // int? | Items per page (optional)  (default to 10)
            var sort = country_code,destination;  // string? | One or more of `country_code`, `source`, `destination` and `direction`, separated by commas. A `-` before a field sorts descending. (optional) 
            var startDate = 01-01-2026;  // string? | First UTC day, DD-MM-YYYY. Default: 30 days before `end_date`. (optional) 
            var endDate = 01-01-2026;  // string? | Last UTC day, DD-MM-YYYY. Default: today. (optional) 
            var countryCode = 1;  // string? | Filter by Country Code (optional) 
            var source = Test;  // string? | Filter by Source Address (optional) 
            var destination = 15559281231;  // string? | Filter by Destination (optional) 
            var direction = "IN";  // string? | Filter by Direction (optional) 

            try
            {
                // Get SMS Reports
                GetSMSReports result = apiInstance.SmsReports(pageNumber, pageSize, sort, startDate, endDate, countryCode, source, destination, direction);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.SmsReports: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SmsReportsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get SMS Reports
    ApiResponse<GetSMSReports> response = apiInstance.SmsReportsWithHttpInfo(pageNumber, pageSize, sort, startDate, endDate, countryCode, source, destination, direction);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.SmsReportsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **pageNumber** | **int?** | Page number, starting at 1 | [optional] [default to 1] |
| **pageSize** | **int?** | Items per page | [optional] [default to 10] |
| **sort** | **string?** | One or more of &#x60;country_code&#x60;, &#x60;source&#x60;, &#x60;destination&#x60; and &#x60;direction&#x60;, separated by commas. A &#x60;-&#x60; before a field sorts descending. | [optional]  |
| **startDate** | **string?** | First UTC day, DD-MM-YYYY. Default: 30 days before &#x60;end_date&#x60;. | [optional]  |
| **endDate** | **string?** | Last UTC day, DD-MM-YYYY. Default: today. | [optional]  |
| **countryCode** | **string?** | Filter by Country Code | [optional]  |
| **source** | **string?** | Filter by Source Address | [optional]  |
| **destination** | **string?** | Filter by Destination | [optional]  |
| **direction** | **string?** | Filter by Direction | [optional]  |

### Return type

[**GetSMSReports**](GetSMSReports.md)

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

<a id="voicereports"></a>
# **VoiceReports**
> GetVoiceReports VoiceReports (string startDate, string endDate, int? pageNumber = null, int? pageSize = null, int? page = null, int? limit = null, string? start = null, string? end = null, string? countryCode = null, string? source = null, string? destination = null, string? direction = null, string? sourceIp = null, string? caller = null, string? callee = null, string? callDirection = null)

Get Voice Reports

Get a newest-first page of voice CDRs from the current or legacy report backend. `start_date` and `end_date` are inclusive and may span at most 31 days. A response contains at most 100 entries. Legacy parameter aliases remain accepted for backward compatibility.  Each call has `call_id` and `recording` (`true` if the call was recorded); download a recording with `GET /call/recording/{call_id}/`. 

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
    public class VoiceReportsExample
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
            var apiInstance = new AccountApi(httpClient, config, httpClientHandler);
            var startDate = 01-01-2026;  // string | Inclusive UTC start date.
            var endDate = 31-01-2026;  // string | Inclusive UTC end date; the range cannot exceed 31 days.
            var pageNumber = 1;  // int? | Page number, starting at 1 (optional)  (default to 1)
            var pageSize = 10;  // int? | Items per page (optional)  (default to 10)
            var page = 56;  // int? | Backward-compatible alias of `page_number`. (optional) 
            var limit = 56;  // int? | Backward-compatible alias of `page_size`. (optional) 
            var start = "start_example";  // string? | Backward-compatible alias of `start_date`. (optional) 
            var end = "end_example";  // string? | Backward-compatible alias of `end_date`. (optional) 
            var countryCode = 1;  // string? | Filter by called-number country or area code. (optional) 
            var source = 441111111111;  // string? | Filter by caller number. Current reports use an exact match; legacy reports use a contains match. (optional) 
            var destination = 15559281231;  // string? | Filter by called number. Current reports use an exact match; legacy reports use a contains match. (optional) 
            var direction = "IN";  // string? | Filter by Direction (optional) 
            var sourceIp = 192.0.2.10;  // string? | Filter by caller IP. This filter applies to legacy reports only. (optional) 
            var caller = "caller_example";  // string? | Backward-compatible alias of `source`. (optional) 
            var callee = "callee_example";  // string? | Backward-compatible alias of `destination`. (optional) 
            var callDirection = "IN";  // string? | Backward-compatible alias of `direction`. (optional) 

            try
            {
                // Get Voice Reports
                GetVoiceReports result = apiInstance.VoiceReports(startDate, endDate, pageNumber, pageSize, page, limit, start, end, countryCode, source, destination, direction, sourceIp, caller, callee, callDirection);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AccountApi.VoiceReports: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the VoiceReportsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Voice Reports
    ApiResponse<GetVoiceReports> response = apiInstance.VoiceReportsWithHttpInfo(startDate, endDate, pageNumber, pageSize, page, limit, start, end, countryCode, source, destination, direction, sourceIp, caller, callee, callDirection);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AccountApi.VoiceReportsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **startDate** | **string** | Inclusive UTC start date. |  |
| **endDate** | **string** | Inclusive UTC end date; the range cannot exceed 31 days. |  |
| **pageNumber** | **int?** | Page number, starting at 1 | [optional] [default to 1] |
| **pageSize** | **int?** | Items per page | [optional] [default to 10] |
| **page** | **int?** | Backward-compatible alias of &#x60;page_number&#x60;. | [optional]  |
| **limit** | **int?** | Backward-compatible alias of &#x60;page_size&#x60;. | [optional]  |
| **start** | **string?** | Backward-compatible alias of &#x60;start_date&#x60;. | [optional]  |
| **end** | **string?** | Backward-compatible alias of &#x60;end_date&#x60;. | [optional]  |
| **countryCode** | **string?** | Filter by called-number country or area code. | [optional]  |
| **source** | **string?** | Filter by caller number. Current reports use an exact match; legacy reports use a contains match. | [optional]  |
| **destination** | **string?** | Filter by called number. Current reports use an exact match; legacy reports use a contains match. | [optional]  |
| **direction** | **string?** | Filter by Direction | [optional]  |
| **sourceIp** | **string?** | Filter by caller IP. This filter applies to legacy reports only. | [optional]  |
| **caller** | **string?** | Backward-compatible alias of &#x60;source&#x60;. | [optional]  |
| **callee** | **string?** | Backward-compatible alias of &#x60;destination&#x60;. | [optional]  |
| **callDirection** | **string?** | Backward-compatible alias of &#x60;direction&#x60;. | [optional]  |

### Return type

[**GetVoiceReports**](GetVoiceReports.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Paginated voice CDR response. |  -  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **404** | Not Found |  -  |
| **405** | Method Not Allowed |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **500** | Internal Server Error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


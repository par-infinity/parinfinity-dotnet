# ParInfinity.Api.VoiceApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CallRecordings**](VoiceApi.md#callrecordings) | **GET** /call/recordings/ | List Call Recordings |
| [**GetCallRecording**](VoiceApi.md#getcallrecording) | **GET** /call/recording/{call_id}/ | Download a call recording |
| [**MakeVoiceCall**](VoiceApi.md#makevoicecall) | **POST** /voice/call/ | Make a Voice call |

<a id="callrecordings"></a>
# **CallRecordings**
> ListCallRecordingsResponse CallRecordings (string? date = null, int? pageNumber = null, int? pageSize = null)

List Call Recordings

Your recorded calls of one UTC day, newest first (answered calls whose recording belongs to your account). Download one with `recording_path` (`GET /call/recording/{call_id}/?date=...`). A call that ended in the last few minutes may be listed before its file is ready (the download then answers \"Recording not ready yet\"). 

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
    public class CallRecordingsExample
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
            var apiInstance = new VoiceApi(httpClient, config, httpClientHandler);
            var date = 06-12-2026;  // string? | UTC day, DD-MM-YYYY (default today). (optional) 
            var pageNumber = 1;  // int? |  (optional)  (default to 1)
            var pageSize = 10;  // int? |  (optional)  (default to 10)

            try
            {
                // List Call Recordings
                ListCallRecordingsResponse result = apiInstance.CallRecordings(date, pageNumber, pageSize);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VoiceApi.CallRecordings: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CallRecordingsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Call Recordings
    ApiResponse<ListCallRecordingsResponse> response = apiInstance.CallRecordingsWithHttpInfo(date, pageNumber, pageSize);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VoiceApi.CallRecordingsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **date** | **string?** | UTC day, DD-MM-YYYY (default today). | [optional]  |
| **pageNumber** | **int?** |  | [optional] [default to 1] |
| **pageSize** | **int?** |  | [optional] [default to 10] |

### Return type

[**ListCallRecordingsResponse**](ListCallRecordingsResponse.md)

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

<a id="getcallrecording"></a>
# **GetCallRecording**
> FileParameter GetCallRecording (string callId, string? date = null)

Download a call recording

Download the recording of one answered call on your PBX as an audio file, sent as an attachment. Recordings are MP3 (`audio/mpeg`) today, but the format may change: use the `Content-Type` header (and the file name's extension in `Content-Disposition`) to know the format. A successful answer always has an audio type (or `application/octet-stream`); errors are `application/json`.  `call_id` can be any of: - `call_id` from the `call_notification` webhook - `originate_call_id` returned by `POST /voice/call` - `call_id` from `GET /reports/voice`  The recording is uploaded a few seconds after the call ends. Until then (for up to 10 minutes after the call) the answer is `404` with the message `Recording not ready yet` and a `Retry-After` header (seconds): wait and try again. Only answered, recorded calls of your own account are found; every other case (no recording, not your call, removed after your recording retention period) answers `404` `Recording not found`.  Whether a call was recorded: `recording` in `GET /reports/voice` and in the `call_notification` hangup event.  Requires an API key with the `voice` scope. 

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
    public class GetCallRecordingExample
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
            var apiInstance = new VoiceApi(httpClient, config, httpClientHandler);
            var callId = 7f00a920-7c0d-47c4-a0f7-d4bf45b7714f;  // string | Letters, digits and `@ . _ : + -`, 6 to 128 characters. A trailing `.mp3` is ignored.
            var date = 19-11-2026;  // string? | The call's start day (UTC), `DD-MM-YYYY`; that day and the day before are searched. Without it, the last 3 days are searched. Send it for older calls.  (optional) 

            try
            {
                // Download a call recording
                FileParameter result = apiInstance.GetCallRecording(callId, date);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VoiceApi.GetCallRecording: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetCallRecordingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Download a call recording
    ApiResponse<FileParameter> response = apiInstance.GetCallRecordingWithHttpInfo(callId, date);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VoiceApi.GetCallRecordingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **callId** | **string** | Letters, digits and &#x60;@ . _ : + -&#x60;, 6 to 128 characters. A trailing &#x60;.mp3&#x60; is ignored. |  |
| **date** | **string?** | The call&#39;s start day (UTC), &#x60;DD-MM-YYYY&#x60;; that day and the day before are searched. Without it, the last 3 days are searched. Send it for older calls.  | [optional]  |

### Return type

[**FileParameter**](FileParameter.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: audio/mpeg, audio/wav, application/octet-stream, application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The recording file. Recordings are MP3 today, but the format may change: read the &#x60;Content-Type&#x60; header (and the file name&#39;s extension) instead of assuming MP3. A successful answer always has an audio type (or &#x60;application/octet-stream&#x60; for an unknown format); every error answers &#x60;application/json&#x60;.  |  * Content-Type - The file&#39;s audio type, e.g. &#x60;audio/mpeg&#x60; (MP3) or &#x60;audio/wav&#x60; (WAV). <br>  * Content-Disposition - &#x60;attachment; filename&#x3D;&lt;start YYYYMMDD_HHMMSS&gt;_&lt;extension&gt;_&lt;caller&gt;_&lt;callee&gt;.&lt;file extension&gt;&#x60; <br>  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **404** | &#x60;Recording not found&#x60;, or &#x60;Recording not ready yet&#x60; (the call ended moments ago and the file is still being uploaded; retry after the &#x60;Retry-After&#x60; seconds).  |  * Retry-After - Only with &#x60;Recording not ready yet&#x60;. Seconds to wait before trying again. <br>  |
| **405** | Method Not Allowed |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |
| **503** | Service Unavailable |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="makevoicecall"></a>
# **MakeVoiceCall**
> PostVoiceCall MakeVoiceCall (MakeVoiceCallRequest makeVoiceCallRequest)

Make a Voice call

Start a voice call on any number in the world.  The response contains `originate_call_id`. It is also sent in the call's `call_notification` webhooks and can be used to download the recording with `GET /call/recording/{call_id}/`. 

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
    public class MakeVoiceCallExample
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
            var apiInstance = new VoiceApi(httpClient, config, httpClientHandler);
            var makeVoiceCallRequest = new MakeVoiceCallRequest(); // MakeVoiceCallRequest | 

            try
            {
                // Make a Voice call
                PostVoiceCall result = apiInstance.MakeVoiceCall(makeVoiceCallRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VoiceApi.MakeVoiceCall: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the MakeVoiceCallWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Make a Voice call
    ApiResponse<PostVoiceCall> response = apiInstance.MakeVoiceCallWithHttpInfo(makeVoiceCallRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VoiceApi.MakeVoiceCallWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **makeVoiceCallRequest** | [**MakeVoiceCallRequest**](MakeVoiceCallRequest.md) |  |  |

### Return type

[**PostVoiceCall**](PostVoiceCall.md)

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
| **402** | Payment Required |  -  |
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


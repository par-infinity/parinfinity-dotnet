# ParInfinity.Api.EmailApi

All URIs are relative to *https://api.par-infinity.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SendEmail**](EmailApi.md#sendemail) | **POST** /mail/send/ | Send an email |

<a id="sendemail"></a>
# **SendEmail**
> SendEmailResponse SendEmail (SendEmailRequest sendEmailRequest)

Send an email

Send one email from a mailbox of your account. The API key needs the **mail** scope, and your main KYC must be completed.  - `from` is a mailbox saved under **Mail → Settings**. - Up to 20 recipients in total (`to`, `cc` and `bcc`), and 200 emails per account per day (UTC). - Addresses that opted out of your emails are left out. If every `to` address opted out, nothing is sent. - Attachments: up to 10 files, 20 MB together. Give a Media Center ID, or an `https://` link on a public   address and the standard port. Redirects are not followed. - `server_id` is the ID of the email in your mail logs. \"Email Sent\" means the mail server accepted the email,   not that it was delivered. 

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
    public class SendEmailExample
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
            var apiInstance = new EmailApi(httpClient, config, httpClientHandler);
            var sendEmailRequest = new SendEmailRequest(); // SendEmailRequest | 

            try
            {
                // Send an email
                SendEmailResponse result = apiInstance.SendEmail(sendEmailRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EmailApi.SendEmail: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendEmailWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send an email
    ApiResponse<SendEmailResponse> response = apiInstance.SendEmailWithHttpInfo(sendEmailRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EmailApi.SendEmailWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **sendEmailRequest** | [**SendEmailRequest**](SendEmailRequest.md) |  |  |

### Return type

[**SendEmailResponse**](SendEmailResponse.md)

### Authorization

[ApiKeyAuth](../README.md#ApiKeyAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Accepted by the mail server |  -  |
| **400** | The request is not valid; &#x60;reason&#x60; names the field |  -  |
| **401** | Unauthorized |  -  |
| **403** | Forbidden |  -  |
| **404** | Not Found |  -  |
| **405** | Method Not Allowed |  -  |
| **415** | Unsupported Media Type |  -  |
| **422** | Unprocessable Entity |  -  |
| **429** | Too Many Requests |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


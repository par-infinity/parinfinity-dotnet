# ParInfinity.Model.SendEmailRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**From** | **string** | A mailbox of your account. | 
**To** | **List&lt;string&gt;** | Main recipients. &#x60;to&#x60;, &#x60;cc&#x60; and &#x60;bcc&#x60; together may have at most 20 addresses. | 
**Cc** | **List&lt;string&gt;** | Optional. Copy recipients, visible to everyone who gets the email. | [optional] 
**Bcc** | **List&lt;string&gt;** | Optional. Copy recipients the others do not see. | [optional] 
**Subject** | **string** |  | [optional] [default to "No Subject"]
**Message** | **string** | The body of the email, as plain text or HTML (see &#x60;message_type&#x60;). | 
**MessageType** | **string** | &#x60;text&#x60;: &#x60;message&#x60; is sent as plain text. &#x60;html&#x60;: &#x60;message&#x60; is sent as HTML. | 
**Attachments** | **List&lt;string&gt;** | Media Center IDs or &#x60;https://&#x60; links. | [optional] 
**FileNames** | **List&lt;string&gt;** | Optional. One name for each attachment, in the same order. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


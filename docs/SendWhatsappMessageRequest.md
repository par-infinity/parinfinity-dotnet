# ParInfinity.Model.SendWhatsappMessageRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageType** | **string** |  | 
**From** | **string** | One of your WhatsApp numbers (&#x60;phone_number&#x60;). | 
**To** | **string** | The number to send to, with country code. | 
**Message** | **string** | Text. Required for &#x60;text&#x60;. | [optional] 
**PreviewUrl** | **bool?** | &#x60;text&#x60;: show a preview of a link in the text. | [optional] [default to true]
**Longitude** | **string** | &#x60;location&#x60;, or a template with a location header. | [optional] 
**Latitude** | **string** | &#x60;location&#x60;, or a template with a location header. | [optional] 
**LocationName** | **string** |  | [optional] 
**LocationAddress** | **string** |  | [optional] 
**MediaId** | **string** | ID of a WhatsApp media file saved in the portal. | [optional] 
**Link** | **string** | &#x60;https://&#x60; link to the file, when you do not use &#x60;media_id&#x60;. | [optional] 
**Filename** | **string** | File name shown for a document. | [optional] 
**TemplateId** | **string** | Required for &#x60;template&#x60;. | [optional] 
**HeaderVariable** | **string** |  | [optional] 
**BodyVariables** | **string** | Values of the template text, in order, separated by commas. For a template with named variables: in the order the names first appear in the text. | [optional] 
**UrlVariable** | **string** |  | [optional] 
**InteractiveId** | **string** | Required for &#x60;interactive&#x60;. | [optional] 
**RepliedBy** | **string** | Optional. A name to store with the message. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


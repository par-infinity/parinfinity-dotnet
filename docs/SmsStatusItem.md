# ParInfinity.Model.SmsStatusItem

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageId** | **string** |  | [optional] 
**Status** | **string** | &#x60;ESME_ROK&#x60; once the operator accepted the message; after the delivery receipt, the final result: &#x60;DELIVRD&#x60;, &#x60;UNDELIV&#x60;, &#x60;REJECTD&#x60;, &#x60;EXPIRED&#x60;, &#x60;DELETED&#x60; or &#x60;UNKNOWN&#x60; (also in &#x60;delivery_report.status&#x60;). Other &#x60;ESME_…&#x60; values: refused when submitted.  | [optional] 
**From** | **string** |  | [optional] 
**To** | **string** |  | [optional] 
**Country** | **string** |  | [optional] 
**CountryCode** | **string** |  | [optional] 
**MessageCount** | **string** |  | [optional] 
**Direction** | **string** |  | [optional] 
**SentAt** | **DateTime** |  | [optional] 
**DeliveryReport** | [**SmsStatusItemDeliveryReport**](SmsStatusItemDeliveryReport.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


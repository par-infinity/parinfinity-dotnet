# ParInfinity.Model.SmsSendBatch

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**From** | **string** | Approved sender ID or number. Leave it out to use the sender ID saved in the portal for the country of each number. | [optional] 
**SenderByCountry** | **bool?** | Optional. true: use the sender ID saved in the portal for the country of each number, and &#x60;from&#x60; for the other countries. | [optional] 
**PhoneNumbers** | **List&lt;string&gt;** |  | 
**Message** | **string** |  | 
**BindName** | **string** |  | 
**CampaignName** | **string** |  | 
**PeId** | **string** | Optional. Send pe_id and template_id together. | [optional] 
**TemplateId** | **string** | Optional. Send pe_id and template_id together. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


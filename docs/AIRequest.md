# ParInfinity.Model.AIRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**RequestId** | **string** |  | 
**Model** | **string** |  | 
**State** | **string** |  | 
**Currency** | **string** |  | 
**Reserved** | **string** | Amount reserved from your balance, as decimal text. | 
**Charged** | **string** | Amount charged, as decimal text; null until it is settled. | [optional] 
**Usage** | [**AIUsage**](AIUsage.md) |  | [optional] 
**Result** | **Dictionary&lt;string, Object&gt;** | The answer of the model: &#x60;choices&#x60; for a chat completion, &#x60;text&#x60; for a transcription, with &#x60;model&#x60; &#x3D; the model you asked for. Null until the request is completed. | [optional] 
**Error** | **string** | A short text when the request failed. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


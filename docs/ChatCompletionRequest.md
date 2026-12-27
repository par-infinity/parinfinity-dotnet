# ParInfinity.Model.ChatCompletionRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Model** | **string** | A model enabled for your account. | 
**Messages** | [**List&lt;ChatMessage&gt;**](ChatMessage.md) | The conversation so far, oldest first. | 
**MaxOutputTokens** | **int?** | Most tokens the answer may have. The highest value is a limit of your account. | [optional] 
**Stream** | **bool?** | &#x60;true&#x60;: the answer comes in parts, as server-sent events. | [optional] [default to false]
**ExtraArgs** | [**ChatExtraArgs**](ChatExtraArgs.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


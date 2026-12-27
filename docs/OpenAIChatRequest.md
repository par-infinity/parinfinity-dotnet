# ParInfinity.Model.OpenAIChatRequest
The chat request of OpenAI. A field or value that is not supported is refused with `400`, never ignored.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Model** | **string** | A model &#x60;id&#x60; of **List models (OpenAI format)**. | 
**Messages** | [**List&lt;ChatMessage&gt;**](ChatMessage.md) |  | 
**MaxTokens** | **int?** | Most tokens the answer may have; &#x60;max_completion_tokens&#x60; is the same. The highest value is a limit of your account. | [optional] 
**MaxCompletionTokens** | **int?** |  | [optional] 
**Stream** | **bool?** | &#x60;true&#x60;: the answer comes in parts, as server-sent events that end with &#x60;data: [DONE]&#x60;. | [optional] [default to false]
**StreamOptions** | [**OpenAIChatRequestStreamOptions**](OpenAIChatRequestStreamOptions.md) |  | [optional] 
**User** | **string** | Accepted, not used. | [optional] 
**Temperature** | **decimal?** |  | [optional] 
**TopP** | **decimal?** |  | [optional] 
**Seed** | **int?** |  | [optional] 
**Stop** | **Object** | A text or a list of texts. | [optional] 
**Tools** | **List&lt;Dictionary&lt;string, Object&gt;&gt;** |  | [optional] 
**ToolChoice** | **Object** | A text such as &#x60;auto&#x60;, or an object. | [optional] 
**ResponseFormat** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**FrequencyPenalty** | **decimal?** |  | [optional] 
**PresencePenalty** | **decimal?** |  | [optional] 
**ParallelToolCalls** | **bool?** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


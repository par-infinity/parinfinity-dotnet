# ParInfinity.Model.ChatMessage

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Role** | **string** |  | 
**Content** | **Object** | Text, or a list of parts (text and, for some models, images). May be null only for an &#x60;assistant&#x60; message with &#x60;tool_calls&#x60;. | [optional] 
**ToolCalls** | **List&lt;Dictionary&lt;string, Object&gt;&gt;** |  | [optional] 
**ToolCallId** | **string** | Required for the role &#x60;tool&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


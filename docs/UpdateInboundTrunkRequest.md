# ParInfinity.Model.UpdateInboundTrunkRequest
Send only the fields to change, at least one. A field that is left out keeps its value.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Label** | **string** | 2 to 40 letters, numbers, spaces, _ . or -; unique in your account. | [optional] 
**Destinations** | **List&lt;string&gt;** | 1 to 5 IPv4 addresses, each as \&quot;ip\&quot; or \&quot;ip:port\&quot; (5060 when no port is given). Calls are shared equally. Also accepted: one comma separated text, or objects with &#x60;ip&#x60; and &#x60;port&#x60;. | [optional] 
**Transport** | **string** |  | [optional] 
**Strip** | **int?** |  | [optional] 
**Prefix** | **string** |  | [optional] 
**Suffix** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


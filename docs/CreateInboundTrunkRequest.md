# ParInfinity.Model.CreateInboundTrunkRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Label** | **string** | 2 to 40 letters, numbers, spaces, _ . or -; unique in your account. | 
**Destinations** | **List&lt;string&gt;** | 1 to 5 IPv4 addresses, each as \&quot;ip\&quot; or \&quot;ip:port\&quot; (5060 when no port is given). Calls are shared equally. Also accepted: one comma separated text, or objects with &#x60;ip&#x60; and &#x60;port&#x60;. | 
**Transport** | **string** |  | [optional] [default to TransportEnum.Udp]
**Strip** | **int?** |  | [optional] [default to 0]
**Prefix** | **string** |  | [optional] [default to ""]
**Suffix** | **string** |  | [optional] [default to ""]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


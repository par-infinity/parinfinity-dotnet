# ParInfinity.Model.CreateNumberOrderRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PackageId** | **string** |  | 
**CategoryId** | **string** | The &#x60;category_id&#x60; of the package from &#x60;GET /inbound/packages/&#x60;, for a bundle \&quot;&lt;category id&gt;__&lt;plan&gt;\&quot;. | 
**Quantity** | **decimal?** |  | [optional] 
**Channels** | **decimal?** |  | [optional] 
**KycId** | **string** |  | 
**VoiceForwardType** | **string** | &#x60;inbound_trunk&#x60;: voice_forward_destination is the trunk_id of one of your inbound trunks (&#x60;ip&#x60; also accepts a trunk_id, or an IPv4 address). | [optional] 
**VoiceForwardDestination** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


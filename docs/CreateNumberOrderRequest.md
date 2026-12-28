# ParInfinity.Model.CreateNumberOrderRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PackageId** | **string** |  | 
**CategoryId** | **string** | The &#x60;category_id&#x60; of the package from &#x60;GET /inbound/packages/&#x60;, for a bundle \&quot;&lt;category id&gt;__&lt;plan&gt;\&quot;. | 
**Quantity** | **decimal?** |  | [optional] 
**Channels** | **decimal?** | Channels per number, at most the included plus the extra channels of the package (&#x60;max_channels&#x60; of a bundle). Leave it out or send &#x60;0&#x60; for the included channels; fewer than included also gives the included channels. More answers &#x60;403&#x60; with the allowed maximum.  | [optional] 
**KycId** | **string** |  | 
**VoiceForwardType** | **string** | &#x60;inbound_trunk&#x60;: voice_forward_destination is the trunk_id of one of your inbound trunks (&#x60;ip&#x60; also accepts a trunk_id, or an IPv4 address). | [optional] 
**VoiceForwardDestination** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


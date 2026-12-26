# ParInfinity.Model.InboundTrunk

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TrunkId** | **string** |  | [optional] 
**Label** | **string** |  | [optional] 
**Destinations** | [**List&lt;InboundTrunkDestination&gt;**](InboundTrunkDestination.md) |  | [optional] 
**Transport** | **string** |  | [optional] 
**Strip** | **int** | Leading digits removed from the called number (0-10). | [optional] 
**Prefix** | **string** | Digits added before the called number (up to 10 of 0-9 + | [optional] 
**Suffix** | **string** | Digits added after the called number. | [optional] 
**RewriteApplied** | **bool** | false while the transport / strip / prefix / suffix are saved but not yet applied by our switch (calls then go over UDP with the number unchanged). | [optional] 
**Numbers** | **int** | Numbers forwarding to this trunk. | [optional] 
**CreatedAt** | **DateTime** |  | [optional] 
**UpdatedAt** | **DateTime** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


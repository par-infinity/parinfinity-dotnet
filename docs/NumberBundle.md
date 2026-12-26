# ParInfinity.Model.NumberBundle
Sent only for numbers bought as a bundle.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Key** | **string** |  | [optional] 
**Name** | **string** |  | [optional] 
**CategoryId** | **string** |  | [optional] 
**IncludedMinutes** | **int** |  | [optional] 
**MonthlyMrc** | **float** |  | [optional] 
**OveragePerMinute** | **float** | Price per extra minute after the included minutes, for callers in the number&#39;s own country. | [optional] 
**CallerCountryRates** | [**List&lt;CallerCountryRate&gt;**](CallerCountryRate.md) | Rates per extra minute, after the included minutes, for callers from other countries than the number&#39;s own, lowest rate first. Callers in the number&#39;s own country pay overage_per_minute, and so do callers from a country that is not listed when no entry holds \&quot;other\&quot;. Fixed when the number was ordered; left out for numbers ordered before these rates were published. | [optional] 
**CommitmentMonths** | **int** |  | [optional] 
**CommitmentStart** | **string** |  | [optional] 
**CommitmentEnd** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


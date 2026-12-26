# ParInfinity.Model.NumberPackageCategory

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CategoryId** | **string** | ID to order with. A category ID (a UUID), or for a bundle \&quot;&lt;category id&gt;__&lt;plan&gt;\&quot;, for example fc817204-79ee-4af1-b69c-1eccd8ec3935__starter_line. | 
**Nrc** | **float** |  | 
**Mrc** | **float** |  | 
**LandlineVoiceFee** | **float** |  | 
**MobileVoiceFee** | **float** |  | 
**InitialPulse** | **int** |  | 
**IncrementalPulse** | **int** |  | 
**SmsFee** | **float** | Only when &#x60;sms_out&#x60; is true. | [optional] 
**DefaultChannels** | **int** |  | 
**VoiceIn** | **bool** |  | 
**VoiceOut** | **bool** |  | 
**SmsIn** | **bool** |  | 
**SmsOut** | **bool** |  | 
**Fax** | **bool** |  | 
**Emergency** | **bool** |  | 
**Pstn** | **bool** |  | 
**DocumentType** | **string** |  | 
**Documents** | **List&lt;string&gt;** |  | 
**DeliveryTime** | **int** |  | 
**ContractPeriod** | **int** |  | 
**Bundle** | **string** | Name of the bundle. This field and the ones below are sent only for bundles, whose category_id is \&quot;&lt;category id&gt;__&lt;plan&gt;\&quot;. | [optional] 
**IncludedMinutes** | **int** | Inbound minutes included per month. | [optional] 
**OveragePerMinute** | **float** | Price per extra minute after the included minutes, for callers in the number&#39;s own country. | [optional] 
**CallerCountryRates** | [**List&lt;CallerCountryRate&gt;**](CallerCountryRate.md) | Rates per extra minute, after the included minutes, for callers from other countries than the number&#39;s own, lowest rate first. Callers in the number&#39;s own country pay overage_per_minute, and so do callers from a country that is not listed when no entry holds \&quot;other\&quot;. An empty list means that every caller pays overage_per_minute. | [optional] 
**AfterMinutes** | **string** | What happens when the included minutes are used up. \&quot;connect\&quot; &#x3D; calls go on at the extra-minute rate; \&quot;block\&quot; &#x3D; new calls are rejected until the renewal. | [optional] 
**MinimumTermMonths** | **int** | Minimum term in full months, paid in advance. | [optional] 
**Billing** | **string** | Bundles are billed by calendar month. | [optional] 
**RenewalDay** | **int** | Day of the month on which the bundle and its minutes renew. | [optional] 
**FirstInvoice** | **string** | What the first invoice covers. Charges count from the day the number is assigned; a difference to the day of the order is corrected on the balance. | [optional] 
**IncludedChannels** | **int** |  | [optional] 
**MaxChannels** | **int** |  | [optional] 
**Upgradeable** | **bool** | Whether extra channels can be added. | [optional] 
**ExtraChannelNrc** | **float?** | One-time price per extra channel; null when channels cannot be added. | [optional] 
**ExtraChannelMrc** | **float?** | Monthly price per extra channel; null when channels cannot be added. | [optional] 
**IncludedFeatures** | **List&lt;string&gt;** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


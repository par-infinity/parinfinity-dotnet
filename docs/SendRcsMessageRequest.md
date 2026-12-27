# ParInfinity.Model.SendRcsMessageRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**From** | **string** | The ID of your RCS agent, with or without &#x60;@rbm.goog&#x60; | 
**To** | **string** | Number in international format | 
**MessageType** | **string** |  | 
**TrafficType** | **string** | Required, except for a template (then it replaces the template&#39;s own) | [optional] 
**Ttl** | **int?** | Seconds after which an undelivered message is taken back (6 seconds to 15 days). Without it Google keeps trying. | [optional] 
**Message** | **string** |  | [optional] 
**MediaId** | **string** |  | [optional] 
**Link** | **string** | Public link of the file | [optional] 
**Thumbnail** | **string** | Public link of a small preview image (up to 100 kB) | [optional] 
**Card** | [**RcsCard**](RcsCard.md) |  | [optional] 
**Cards** | [**List&lt;RcsCard&gt;**](RcsCard.md) |  | [optional] 
**CardWidth** | **string** | Only for &#x60;carousel&#x60; | [optional] [default to CardWidthEnum.Medium]
**Fit** | **bool?** | For &#x60;card&#x60; (vertical) and &#x60;carousel&#x60;. &#x60;true&#x60; shows the whole image or video instead of cropping it. | [optional] [default to false]
**TemplateId** | **string** |  | [optional] 
**Variables** | **List&lt;string&gt;** | The values for &#x60;{{1}}&#x60;, &#x60;{{2}}&#x60; and so on, in this order | [optional] 
**Suggestions** | [**List&lt;RcsSuggestion&gt;**](RcsSuggestion.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


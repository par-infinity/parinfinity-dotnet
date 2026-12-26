# ParInfinity.Model.VoiceCallRecord

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DetectedCallerid** | **string** | Caller number. Present on normalized current and legacy records. | [optional] 
**Caller** | **string** | Caller number on records that have not been normalized. | [optional] 
**InCallee** | **string** | Called number. Present on normalized current and legacy records. | [optional] 
**Callee** | **string** | Called number on records that have not been normalized. | [optional] 
**SrcIp** | **string** | IP address on your side of the call. Empty when not known. | [optional] 
**ClientIp** | **string** | Same as &#x60;src_ip&#x60; (legacy voice accounts only). | [optional] 
**Codec** | **string** |  | [optional] 
**VarClient** | **string** |  | [optional] 
**ClientAccount** | **string** |  | [optional] 
**CountryCode** | **string** |  | [optional] 
**AreaCode2** | **string** |  | [optional] 
**Areacode** | **string** | Legacy form of &#x60;area_code&#x60;. | [optional] 
**Country** | **string** |  | [optional] 
**StartTime** | **DateTime** |  | [optional] 
**AnswerTime** | **DateTime?** |  | [optional] 
**EndTime** | **DateTime** |  | [optional] 
**CallDuration** | **decimal** |  | [optional] 
**ClientChargedDuration** | **decimal** |  | [optional] 
**ClientCharges** | **double** |  | [optional] 
**Extension** | **string** |  | [optional] 
**FailReason** | **Object** |  | [optional] 
**TerminationReason** | **Object** |  | [optional] 
**HangupSide** | **string** |  | [optional] 
**Direction** | **string** |  | [optional] 
**CallDirection** | **string** |  | [optional] 
**CalleeType** | **Object** |  | [optional] 
**CallId** | **string** | Switch call ID (current voice accounts). Use it with &#x60;GET /call/recording/{call_id}/&#x60; to download the call&#39;s recording.  | [optional] 
**Recording** | **bool** | &#x60;true&#x60; if the call was recorded (an answered call on your PBX). Download it with &#x60;GET /call/recording/{call_id}/&#x60;; right after the call it may answer \&quot;Recording not ready yet\&quot; for a few seconds. Always &#x60;false&#x60; for legacy voice accounts.  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


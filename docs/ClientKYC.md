# ParInfinity.Model.ClientKYC
An `individual` KYC has no company fields; a `business` KYC has no `personal_tax_id`, `passport_number` and `country_residence`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | For both Business and Individual | [optional] 
**KycType** | **string** | For both Business and Individual | [optional] 
**DateSubmitted** | **string** | For both Business and Individual | [optional] 
**ExpiryDate** | **string** | For both Business and Individual | [optional] 
**FirstName** | **string** | For both Business and Individual | [optional] 
**LastName** | **string** | For both Business and Individual | [optional] 
**PhoneNumber** | **string** | For both Business and Individual | [optional] 
**EmailId** | **string** | For both Business and Individual | [optional] 
**PersonalTaxId** | **string** | For Individual | [optional] 
**PassportNumber** | **string** | For Individual | [optional] 
**CountryResidence** | **string** | For both Business and Individual | [optional] 
**BirthPlace** | **string** | For both Business and Individual | [optional] 
**DateOfBirth** | **string** | For both Business and Individual | [optional] 
**CompanyName** | **string** | For business | [optional] 
**RegistrationNumber** | **string** | For business | [optional] 
**TaxNumber** | **string** | For business | [optional] 
**CountryOfIncorporation** | **string** | For business | [optional] 
**CompanyWebsite** | **string** | For business | [optional] 
**CompanyAddress** | **string** | For business | [optional] 
**Description** | **string** | For business | [optional] 
**NationalIdNumber** | **string** | For business | [optional] 
**Status** | **string** | For both Business and Individual | [optional] 
**TaxId** | **string** | Business only. | [optional] 
**Docs** | [**List&lt;KYCDocument&gt;**](KYCDocument.md) | The uploaded documents. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


# MattermostClient.Net.Model.CreateOAuthAppRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | The name of the client application | 
**Description** | **string** | A short description of the application | 
**IconUrl** | **string** | A URL to an icon to display with the application | [optional] 
**CallbackUrls** | **List&lt;string&gt;** | A list of callback URLs for the appliation | 
**Homepage** | **string** | A link to the website of the application | 
**IsTrusted** | **bool** | Set this to &#x60;true&#x60; to skip asking users for permission | [optional] 
**IsPublic** | **bool** | Set this to &#x60;true&#x60; to create a public client (no client secret). Public clients must use PKCE for authorization. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


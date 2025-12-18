# MattermostClient.Net.Model.IntuneLoginRequest
Request body for Microsoft Intune MAM authentication using Azure AD/Entra ID access token

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccessToken** | **string** | Microsoft Entra ID access token obtained via MSAL (Microsoft Authentication Library). This token must be scoped to the Intune MAM app registration and will be validated against the configured tenant. | 
**DeviceId** | **string** | Optional mobile device identifier used for push notifications. If provided, the device will be registered for receiving push notifications. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


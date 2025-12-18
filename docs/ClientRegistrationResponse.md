# MattermostClient.Net.Model.ClientRegistrationResponse
OAuth 2.0 Dynamic Client Registration response as defined in RFC 7591

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientId** | **string** | OAuth 2.0 client identifier string | [optional] 
**ClientSecret** | **string** | OAuth 2.0 client secret string | [optional] 
**RedirectUris** | **List&lt;string&gt;** | Array of the registered redirection URI strings | [optional] 
**TokenEndpointAuthMethod** | **string** | String indicator of the requested authentication method for the token endpoint | [optional] 
**GrantTypes** | **List&lt;string&gt;** | Array of OAuth 2.0 grant type strings that the client can use at the token endpoint | [optional] 
**ResponseTypes** | **List&lt;string&gt;** | Array of the OAuth 2.0 response type strings that the client can use at the authorization endpoint | [optional] 
**Scope** | **string** | Space-separated list of scope values that the client can use when requesting access tokens | [optional] 
**ClientName** | **string** | Human-readable string name of the client to be presented to the end-user during authorization | [optional] 
**ClientUri** | **string** | URL string of a web page providing information about the client | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


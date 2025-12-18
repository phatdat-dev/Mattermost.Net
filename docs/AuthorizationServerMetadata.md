# MattermostClient.Net.Model.AuthorizationServerMetadata
OAuth 2.0 Authorization Server Metadata as defined in RFC 8414

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Issuer** | **string** | The authorization server&#39;s issuer identifier, which is a URL that uses the \&quot;https\&quot; scheme | 
**AuthorizationEndpoint** | **string** | URL of the authorization server&#39;s authorization endpoint | [optional] 
**TokenEndpoint** | **string** | URL of the authorization server&#39;s token endpoint | [optional] 
**ResponseTypesSupported** | **List&lt;string&gt;** | JSON array containing a list of the OAuth 2.0 response_type values that this authorization server supports | 
**RegistrationEndpoint** | **string** | URL of the authorization server&#39;s OAuth 2.0 Dynamic Client Registration endpoint | [optional] 
**ScopesSupported** | **List&lt;string&gt;** | JSON array containing a list of the OAuth 2.0 scope values that this authorization server supports | [optional] 
**GrantTypesSupported** | **List&lt;string&gt;** | JSON array containing a list of the OAuth 2.0 grant type values that this authorization server supports | [optional] 
**TokenEndpointAuthMethodsSupported** | **List&lt;string&gt;** | JSON array containing a list of client authentication methods supported by the token endpoint | [optional] 
**CodeChallengeMethodsSupported** | **List&lt;string&gt;** | JSON array containing a list of PKCE code challenge methods supported by this authorization server | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


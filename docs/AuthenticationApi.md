# MattermostClient.Net.Api.AuthenticationApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**MigrateAuthToLdap**](AuthenticationApi.md#migrateauthtoldap) | **POST** /api/v4/users/migrate_auth/ldap | Migrate user accounts authentication type to LDAP. |
| [**MigrateAuthToSaml**](AuthenticationApi.md#migrateauthtosaml) | **POST** /api/v4/users/migrate_auth/saml | Migrate user accounts authentication type to SAML. |

<a id="migrateauthtoldap"></a>
# **MigrateAuthToLdap**
> void MigrateAuthToLdap (MigrateAuthToLdapRequest? migrateAuthToLdapRequest = null)

Migrate user accounts authentication type to LDAP.

Migrates accounts from one authentication provider to another. For example, you can upgrade your authentication provider from email to LDAP. __Minimum server version__: 5.28 ##### Permissions Must have `manage_system` permission. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class MigrateAuthToLdapExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new AuthenticationApi(httpClient, config, httpClientHandler);
            var migrateAuthToLdapRequest = new MigrateAuthToLdapRequest?(); // MigrateAuthToLdapRequest? |  (optional) 

            try
            {
                // Migrate user accounts authentication type to LDAP.
                apiInstance.MigrateAuthToLdap(migrateAuthToLdapRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AuthenticationApi.MigrateAuthToLdap: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the MigrateAuthToLdapWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Migrate user accounts authentication type to LDAP.
    apiInstance.MigrateAuthToLdapWithHttpInfo(migrateAuthToLdapRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AuthenticationApi.MigrateAuthToLdapWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **migrateAuthToLdapRequest** | [**MigrateAuthToLdapRequest?**](MigrateAuthToLdapRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully migrated authentication type to LDAP. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="migrateauthtosaml"></a>
# **MigrateAuthToSaml**
> void MigrateAuthToSaml (MigrateAuthToSamlRequest? migrateAuthToSamlRequest = null)

Migrate user accounts authentication type to SAML.

Migrates accounts from one authentication provider to another. For example, you can upgrade your authentication provider from email to SAML. __Minimum server version__: 5.28 ##### Permissions Must have `manage_system` permission. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using MattermostClient.Net.Api;
using MattermostClient.Net.Client;
using MattermostClient.Net.Model;

namespace Example
{
    public class MigrateAuthToSamlExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new AuthenticationApi(httpClient, config, httpClientHandler);
            var migrateAuthToSamlRequest = new MigrateAuthToSamlRequest?(); // MigrateAuthToSamlRequest? |  (optional) 

            try
            {
                // Migrate user accounts authentication type to SAML.
                apiInstance.MigrateAuthToSaml(migrateAuthToSamlRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AuthenticationApi.MigrateAuthToSaml: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the MigrateAuthToSamlWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Migrate user accounts authentication type to SAML.
    apiInstance.MigrateAuthToSamlWithHttpInfo(migrateAuthToSamlRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AuthenticationApi.MigrateAuthToSamlWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **migrateAuthToSamlRequest** | [**MigrateAuthToSamlRequest?**](MigrateAuthToSamlRequest?.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully migrated authentication type to LDAP. |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


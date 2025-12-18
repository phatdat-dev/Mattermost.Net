# MattermostClient.Net.Api.PlaybookRunsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AddChecklistItem**](PlaybookRunsApi.md#addchecklistitem) | **POST** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/add | Add an item to a playbook run&#39;s checklist |
| [**ChangeOwner**](PlaybookRunsApi.md#changeowner) | **POST** /plugins/playbooks/api/v0/runs/{id}/owner | Update playbook run owner |
| [**CreatePlaybookRunFromPost**](PlaybookRunsApi.md#createplaybookrunfrompost) | **POST** /plugins/playbooks/api/v0/runs | Create a new playbook run |
| [**EndPlaybookRun**](PlaybookRunsApi.md#endplaybookrun) | **PUT** /plugins/playbooks/api/v0/runs/{id}/end | End a playbook run |
| [**Finish**](PlaybookRunsApi.md#finish) | **PUT** /plugins/playbooks/api/v0/runs/{id}/finish | Finish a playbook |
| [**GetChannels**](PlaybookRunsApi.md#getchannels) | **GET** /plugins/playbooks/api/v0/runs/channels | Get playbook run channels |
| [**GetOwners**](PlaybookRunsApi.md#getowners) | **GET** /plugins/playbooks/api/v0/runs/owners | Get all owners |
| [**GetPlaybookRun**](PlaybookRunsApi.md#getplaybookrun) | **GET** /plugins/playbooks/api/v0/runs/{id} | Get a playbook run |
| [**GetPlaybookRunByChannelId**](PlaybookRunsApi.md#getplaybookrunbychannelid) | **GET** /plugins/playbooks/api/v0/runs/channel/{channel_id} | Find playbook run by channel ID |
| [**GetPlaybookRunMetadata**](PlaybookRunsApi.md#getplaybookrunmetadata) | **GET** /plugins/playbooks/api/v0/runs/{id}/metadata | Get playbook run metadata |
| [**GetRunPropertyFields**](PlaybookRunsApi.md#getrunpropertyfields) | **GET** /plugins/playbooks/api/v0/runs/{id}/property_fields | Get property fields for a playbook run |
| [**GetRunPropertyValues**](PlaybookRunsApi.md#getrunpropertyvalues) | **GET** /plugins/playbooks/api/v0/runs/{id}/property_values | Get property values for a playbook run |
| [**ItemDelete**](PlaybookRunsApi.md#itemdelete) | **DELETE** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item} | Delete an item of a playbook run&#39;s checklist |
| [**ItemRename**](PlaybookRunsApi.md#itemrename) | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item} | Update an item of a playbook run&#39;s checklist |
| [**ItemRun**](PlaybookRunsApi.md#itemrun) | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/run | Run an item&#39;s slash command |
| [**ItemSetAssignee**](PlaybookRunsApi.md#itemsetassignee) | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/assignee | Update the assignee of an item |
| [**ItemSetState**](PlaybookRunsApi.md#itemsetstate) | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/item/{item}/state | Update the state of an item |
| [**ListPlaybookRuns**](PlaybookRunsApi.md#listplaybookruns) | **GET** /plugins/playbooks/api/v0/runs | List all playbook runs |
| [**ReoderChecklistItem**](PlaybookRunsApi.md#reoderchecklistitem) | **PUT** /plugins/playbooks/api/v0/runs/{id}/checklists/{checklist}/reorder | Reorder an item in a playbook run&#39;s checklist |
| [**RestartPlaybookRun**](PlaybookRunsApi.md#restartplaybookrun) | **PUT** /plugins/playbooks/api/v0/runs/{id}/restart | Restart a playbook run |
| [**SetRunPropertyValue**](PlaybookRunsApi.md#setrunpropertyvalue) | **PUT** /plugins/playbooks/api/v0/runs/{id}/property_fields/{field_id}/value | Set a property value for a playbook run |
| [**Status**](PlaybookRunsApi.md#status) | **POST** /plugins/playbooks/api/v0/runs/{id}/status | Update a playbook run&#39;s status |
| [**UpdatePlaybookRun**](PlaybookRunsApi.md#updateplaybookrun) | **PATCH** /plugins/playbooks/api/v0/runs/{id} | Update a playbook run |

<a id="addchecklistitem"></a>
# **AddChecklistItem**
> void AddChecklistItem (string id, int checklist, AddChecklistItemRequest? addChecklistItemRequest = null)

Add an item to a playbook run's checklist

The most common pattern to add a new item is to only send its title as the request payload. By default, it is an open item, with no assignee and no slash command.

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
    public class AddChecklistItemExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = twcqg0a2m37ydi6ebge3j9ev5z;  // string | ID of the playbook run whose checklist will be modified.
            var checklist = 1;  // int | Zero-based index of the checklist to modify.
            var addChecklistItemRequest = new AddChecklistItemRequest?(); // AddChecklistItemRequest? | Checklist item payload. (optional) 

            try
            {
                // Add an item to a playbook run's checklist
                apiInstance.AddChecklistItem(id, checklist, addChecklistItemRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.AddChecklistItem: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the AddChecklistItemWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add an item to a playbook run's checklist
    apiInstance.AddChecklistItemWithHttpInfo(id, checklist, addChecklistItemRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.AddChecklistItemWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose checklist will be modified. |  |
| **checklist** | **int** | Zero-based index of the checklist to modify. |  |
| **addChecklistItemRequest** | [**AddChecklistItemRequest?**](AddChecklistItemRequest?.md) | Checklist item payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item successfully added. |  -  |
| **0** | Error response |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="changeowner"></a>
# **ChangeOwner**
> void ChangeOwner (string id, ChangeOwnerRequest? changeOwnerRequest = null)

Update playbook run owner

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
    public class ChangeOwnerExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run whose owner will be changed.
            var changeOwnerRequest = new ChangeOwnerRequest?(); // ChangeOwnerRequest? | Payload to change the playbook run's owner. (optional) 

            try
            {
                // Update playbook run owner
                apiInstance.ChangeOwner(id, changeOwnerRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ChangeOwner: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ChangeOwnerWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update playbook run owner
    apiInstance.ChangeOwnerWithHttpInfo(id, changeOwnerRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ChangeOwnerWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose owner will be changed. |  |
| **changeOwnerRequest** | [**ChangeOwnerRequest?**](ChangeOwnerRequest?.md) | Payload to change the playbook run&#39;s owner. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Owner successfully changed. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createplaybookrunfrompost"></a>
# **CreatePlaybookRunFromPost**
> PlaybookRun CreatePlaybookRunFromPost (CreatePlaybookRunFromPostRequest? createPlaybookRunFromPostRequest = null)

Create a new playbook run

Create a new playbook run in a team, using a playbook as template, with a specific name and a specific owner.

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
    public class CreatePlaybookRunFromPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var createPlaybookRunFromPostRequest = new CreatePlaybookRunFromPostRequest?(); // CreatePlaybookRunFromPostRequest? | Playbook run payload. (optional) 

            try
            {
                // Create a new playbook run
                PlaybookRun result = apiInstance.CreatePlaybookRunFromPost(createPlaybookRunFromPostRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.CreatePlaybookRunFromPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreatePlaybookRunFromPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a new playbook run
    ApiResponse<PlaybookRun> response = apiInstance.CreatePlaybookRunFromPostWithHttpInfo(createPlaybookRunFromPostRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.CreatePlaybookRunFromPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createPlaybookRunFromPostRequest** | [**CreatePlaybookRunFromPostRequest?**](CreatePlaybookRunFromPostRequest?.md) | Playbook run payload. | [optional]  |

### Return type

[**PlaybookRun**](PlaybookRun.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created playbook run. |  * Location - Location of the created playbook run. <br>  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="endplaybookrun"></a>
# **EndPlaybookRun**
> void EndPlaybookRun (string id)

End a playbook run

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
    public class EndPlaybookRunExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run to end.

            try
            {
                // End a playbook run
                apiInstance.EndPlaybookRun(id);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.EndPlaybookRun: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EndPlaybookRunWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // End a playbook run
    apiInstance.EndPlaybookRunWithHttpInfo(id);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.EndPlaybookRunWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to end. |  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run ended |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="finish"></a>
# **Finish**
> void Finish (string id)

Finish a playbook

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
    public class FinishExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run to finish.

            try
            {
                // Finish a playbook
                apiInstance.Finish(id);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.Finish: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FinishWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Finish a playbook
    apiInstance.FinishWithHttpInfo(id);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.FinishWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to finish. |  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run finished. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getchannels"></a>
# **GetChannels**
> List&lt;string&gt; GetChannels (string teamId, string? sort = null, string? direction = null, string? status = null, string? ownerUserId = null, string? searchTerm = null, string? participantId = null)

Get playbook run channels

Get all channels associated with a playbook run, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team, or owner ID.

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
    public class GetChannelsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var teamId = el3d3t9p55pevvxs2qkdwz334k;  // string | ID of the team to filter by.
            var sort = end_at;  // string? | Field to sort the returned channels by, according to their playbook run. (optional)  (default to create_at)
            var direction = asc;  // string? | Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. (optional)  (default to desc)
            var status = active;  // string? | The returned list will contain only the channels whose playbook run has this status. (optional)  (default to all)
            var ownerUserId = lpn2ogt9qzkc59lfvvad9t15v4;  // string? | The returned list will contain only the channels whose playbook run is commanded by this user. (optional) 
            var searchTerm = server down;  // string? | The returned list will contain only the channels associated to a playbook run whose name contains the search term. (optional) 
            var participantId = bruhg1cs65retdbea798hrml4v;  // string? | The returned list will contain only the channels associated to a playbook run for which the given user is a participant. (optional) 

            try
            {
                // Get playbook run channels
                List<string> result = apiInstance.GetChannels(teamId, sort, direction, status, ownerUserId, searchTerm, participantId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetChannels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetChannelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get playbook run channels
    ApiResponse<List<string>> response = apiInstance.GetChannelsWithHttpInfo(teamId, sort, direction, status, ownerUserId, searchTerm, participantId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetChannelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | ID of the team to filter by. |  |
| **sort** | **string?** | Field to sort the returned channels by, according to their playbook run. | [optional] [default to create_at] |
| **direction** | **string?** | Direction (ascending or descending) followed by the sorting of the playbook runs associated to the channels. | [optional] [default to desc] |
| **status** | **string?** | The returned list will contain only the channels whose playbook run has this status. | [optional] [default to all] |
| **ownerUserId** | **string?** | The returned list will contain only the channels whose playbook run is commanded by this user. | [optional]  |
| **searchTerm** | **string?** | The returned list will contain only the channels associated to a playbook run whose name contains the search term. | [optional]  |
| **participantId** | **string?** | The returned list will contain only the channels associated to a playbook run for which the given user is a participant. | [optional]  |

### Return type

**List<string>**

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel IDs. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getowners"></a>
# **GetOwners**
> List&lt;OwnerInfo&gt; GetOwners (string teamId)

Get all owners

Get the owners of all playbook runs, filtered by team.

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
    public class GetOwnersExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var teamId = el3d3t9p55pevvxs2qkdwz334k;  // string | ID of the team to filter by.

            try
            {
                // Get all owners
                List<OwnerInfo> result = apiInstance.GetOwners(teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetOwners: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetOwnersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get all owners
    ApiResponse<List<OwnerInfo>> response = apiInstance.GetOwnersWithHttpInfo(teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetOwnersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | ID of the team to filter by. |  |

### Return type

[**List&lt;OwnerInfo&gt;**](OwnerInfo.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A list of owners. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybookrun"></a>
# **GetPlaybookRun**
> PlaybookRun GetPlaybookRun (string id)

Get a playbook run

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
    public class GetPlaybookRunExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run to retrieve.

            try
            {
                // Get a playbook run
                PlaybookRun result = apiInstance.GetPlaybookRun(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRun: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookRunWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a playbook run
    ApiResponse<PlaybookRun> response = apiInstance.GetPlaybookRunWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRunWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to retrieve. |  |

### Return type

[**PlaybookRun**](PlaybookRun.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybookrunbychannelid"></a>
# **GetPlaybookRunByChannelId**
> PlaybookRun GetPlaybookRunByChannelId (string channelId)

Find playbook run by channel ID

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
    public class GetPlaybookRunByChannelIdExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var channelId = hwrmiyzj3kadcilh3ukfcnsbt6;  // string | ID of the channel associated to the playbook run to retrieve.

            try
            {
                // Find playbook run by channel ID
                PlaybookRun result = apiInstance.GetPlaybookRunByChannelId(channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRunByChannelId: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookRunByChannelIdWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Find playbook run by channel ID
    ApiResponse<PlaybookRun> response = apiInstance.GetPlaybookRunByChannelIdWithHttpInfo(channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRunByChannelIdWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | ID of the channel associated to the playbook run to retrieve. |  |

### Return type

[**PlaybookRun**](PlaybookRun.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run associated to the channel. |  -  |
| **404** | Resource requested not found. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getplaybookrunmetadata"></a>
# **GetPlaybookRunMetadata**
> PlaybookRunMetadata GetPlaybookRunMetadata (string id)

Get playbook run metadata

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
    public class GetPlaybookRunMetadataExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run whose metadata will be retrieved.

            try
            {
                // Get playbook run metadata
                PlaybookRunMetadata result = apiInstance.GetPlaybookRunMetadata(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRunMetadata: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetPlaybookRunMetadataWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get playbook run metadata
    ApiResponse<PlaybookRunMetadata> response = apiInstance.GetPlaybookRunMetadataWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetPlaybookRunMetadataWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose metadata will be retrieved. |  |

### Return type

[**PlaybookRunMetadata**](PlaybookRunMetadata.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run metadata. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getrunpropertyfields"></a>
# **GetRunPropertyFields**
> List&lt;PropertyField&gt; GetRunPropertyFields (string id, long? updatedSince = null)

Get property fields for a playbook run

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
    public class GetRunPropertyFieldsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run to retrieve property fields from.
            var updatedSince = 1602235338837;  // long? | Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). (optional) 

            try
            {
                // Get property fields for a playbook run
                List<PropertyField> result = apiInstance.GetRunPropertyFields(id, updatedSince);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetRunPropertyFields: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRunPropertyFieldsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get property fields for a playbook run
    ApiResponse<List<PropertyField>> response = apiInstance.GetRunPropertyFieldsWithHttpInfo(id, updatedSince);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetRunPropertyFieldsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to retrieve property fields from. |  |
| **updatedSince** | **long?** | Filter results to only include property fields updated after this timestamp (Unix time in milliseconds). | [optional]  |

### Return type

[**List&lt;PropertyField&gt;**](PropertyField.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of property fields for the playbook run. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getrunpropertyvalues"></a>
# **GetRunPropertyValues**
> List&lt;PropertyValue&gt; GetRunPropertyValues (string id, long? updatedSince = null)

Get property values for a playbook run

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
    public class GetRunPropertyValuesExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run to retrieve property values from.
            var updatedSince = 1602235338837;  // long? | Filter results to only include property values updated after this timestamp (Unix time in milliseconds). (optional) 

            try
            {
                // Get property values for a playbook run
                List<PropertyValue> result = apiInstance.GetRunPropertyValues(id, updatedSince);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.GetRunPropertyValues: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetRunPropertyValuesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get property values for a playbook run
    ApiResponse<List<PropertyValue>> response = apiInstance.GetRunPropertyValuesWithHttpInfo(id, updatedSince);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.GetRunPropertyValuesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to retrieve property values from. |  |
| **updatedSince** | **long?** | Filter results to only include property values updated after this timestamp (Unix time in milliseconds). | [optional]  |

### Return type

[**List&lt;PropertyValue&gt;**](PropertyValue.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of property values for the playbook run. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="itemdelete"></a>
# **ItemDelete**
> void ItemDelete (string id, int checklist, int item)

Delete an item of a playbook run's checklist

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
    public class ItemDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = zjy2q2iy2jafl0lo2oddos5xn7;  // string | ID of the playbook run whose checklist will be modified.
            var checklist = 1;  // int | Zero-based index of the checklist to modify.
            var item = 2;  // int | Zero-based index of the item to modify.

            try
            {
                // Delete an item of a playbook run's checklist
                apiInstance.ItemDelete(id, checklist, item);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ItemDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ItemDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an item of a playbook run's checklist
    apiInstance.ItemDeleteWithHttpInfo(id, checklist, item);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ItemDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose checklist will be modified. |  |
| **checklist** | **int** | Zero-based index of the checklist to modify. |  |
| **item** | **int** | Zero-based index of the item to modify. |  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | Item successfully deleted. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="itemrename"></a>
# **ItemRename**
> void ItemRename (string id, int checklist, int item, ItemRenameRequest? itemRenameRequest = null)

Update an item of a playbook run's checklist

Update the title and the slash command of an item in one of the playbook run's checklists.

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
    public class ItemRenameExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 6t7jdgyqr7b5sk24zkauhmrb06;  // string | ID of the playbook run whose checklist will be modified.
            var checklist = 1;  // int | Zero-based index of the checklist to modify.
            var item = 2;  // int | Zero-based index of the item to modify.
            var itemRenameRequest = new ItemRenameRequest?(); // ItemRenameRequest? | Update checklist item payload. (optional) 

            try
            {
                // Update an item of a playbook run's checklist
                apiInstance.ItemRename(id, checklist, item, itemRenameRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ItemRename: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ItemRenameWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update an item of a playbook run's checklist
    apiInstance.ItemRenameWithHttpInfo(id, checklist, item, itemRenameRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ItemRenameWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose checklist will be modified. |  |
| **checklist** | **int** | Zero-based index of the checklist to modify. |  |
| **item** | **int** | Zero-based index of the item to modify. |  |
| **itemRenameRequest** | [**ItemRenameRequest?**](ItemRenameRequest?.md) | Update checklist item payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item updated. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="itemrun"></a>
# **ItemRun**
> TriggerIdReturn ItemRun (string id, int checklist, int item)

Run an item's slash command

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
    public class ItemRunExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 7l37isroz4e63giev62hs318bn;  // string | ID of the playbook run whose item will be executed.
            var checklist = 1;  // int | Zero-based index of the checklist whose item will be executed.
            var item = 2;  // int | Zero-based index of the item whose slash command will be executed.

            try
            {
                // Run an item's slash command
                TriggerIdReturn result = apiInstance.ItemRun(id, checklist, item);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ItemRun: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ItemRunWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Run an item's slash command
    ApiResponse<TriggerIdReturn> response = apiInstance.ItemRunWithHttpInfo(id, checklist, item);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ItemRunWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose item will be executed. |  |
| **checklist** | **int** | Zero-based index of the checklist whose item will be executed. |  |
| **item** | **int** | Zero-based index of the item whose slash command will be executed. |  |

### Return type

[**TriggerIdReturn**](TriggerIdReturn.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item&#39;s slash command successfully executed. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="itemsetassignee"></a>
# **ItemSetAssignee**
> void ItemSetAssignee (string id, int checklist, int item, ItemSetAssigneeRequest? itemSetAssigneeRequest = null)

Update the assignee of an item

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
    public class ItemSetAssigneeExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 7l37isroz4e63giev62hs318bn;  // string | ID of the playbook run whose item will get a new assignee.
            var checklist = 1;  // int | Zero-based index of the checklist whose item will get a new assignee.
            var item = 2;  // int | Zero-based index of the item that will get a new assignee.
            var itemSetAssigneeRequest = new ItemSetAssigneeRequest?(); // ItemSetAssigneeRequest? | User ID of the new assignee. (optional) 

            try
            {
                // Update the assignee of an item
                apiInstance.ItemSetAssignee(id, checklist, item, itemSetAssigneeRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ItemSetAssignee: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ItemSetAssigneeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update the assignee of an item
    apiInstance.ItemSetAssigneeWithHttpInfo(id, checklist, item, itemSetAssigneeRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ItemSetAssigneeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose item will get a new assignee. |  |
| **checklist** | **int** | Zero-based index of the checklist whose item will get a new assignee. |  |
| **item** | **int** | Zero-based index of the item that will get a new assignee. |  |
| **itemSetAssigneeRequest** | [**ItemSetAssigneeRequest?**](ItemSetAssigneeRequest?.md) | User ID of the new assignee. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item&#39;s assignee successfully updated. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="itemsetstate"></a>
# **ItemSetState**
> void ItemSetState (string id, int checklist, int item, ItemSetStateRequest? itemSetStateRequest = null)

Update the state of an item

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
    public class ItemSetStateExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 7l37isroz4e63giev62hs318bn;  // string | ID of the playbook run whose checklist will be modified.
            var checklist = 1;  // int | Zero-based index of the checklist to modify.
            var item = 2;  // int | Zero-based index of the item to modify.
            var itemSetStateRequest = new ItemSetStateRequest?(); // ItemSetStateRequest? | Update checklist item's state payload. (optional) 

            try
            {
                // Update the state of an item
                apiInstance.ItemSetState(id, checklist, item, itemSetStateRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ItemSetState: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ItemSetStateWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update the state of an item
    apiInstance.ItemSetStateWithHttpInfo(id, checklist, item, itemSetStateRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ItemSetStateWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose checklist will be modified. |  |
| **checklist** | **int** | Zero-based index of the checklist to modify. |  |
| **item** | **int** | Zero-based index of the item to modify. |  |
| **itemSetStateRequest** | [**ItemSetStateRequest?**](ItemSetStateRequest?.md) | Update checklist item&#39;s state payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item&#39;s state successfully updated. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listplaybookruns"></a>
# **ListPlaybookRuns**
> PlaybookRunList ListPlaybookRuns (string teamId, int? page = null, int? perPage = null, string? sort = null, string? direction = null, List<string>? statuses = null, string? ownerUserId = null, string? participantId = null, string? searchTerm = null, string? channelId = null, bool? omitEnded = null, long? since = null)

List all playbook runs

Retrieve a paged list of playbook runs, filtered by team, status, owner, name and/or members, and sorted by ID, name, status, creation date, end date, team or owner ID.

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
    public class ListPlaybookRunsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var teamId = el3d3t9p55pevvxs2qkdwz334k;  // string | ID of the team to filter by.
            var page = 3;  // int? | Zero-based index of the page to request. (optional)  (default to 0)
            var perPage = 50;  // int? | Number of playbook runs to return per page. (optional)  (default to 1000)
            var sort = end_at;  // string? | Field to sort the returned playbook runs by. (optional)  (default to create_at)
            var direction = asc;  // string? | Direction (ascending or descending) followed by the sorting of the playbook runs. (optional)  (default to desc)
            var statuses = new List<string>?(); // List<string>? | The returned list will contain only the playbook runs with the specified statuses. (optional) 
            var ownerUserId = lpn2ogt9qzkc59lfvvad9t15v4;  // string? | The returned list will contain only the playbook runs commanded by this user. Specify \"me\" for current user. (optional) 
            var participantId = bruhg1cs65retdbea798hrml4v;  // string? | The returned list will contain only the playbook runs for which the given user is a participant. Specify \"me\" for current user. (optional) 
            var searchTerm = server down;  // string? | The returned list will contain only the playbook runs whose name contains the search term. (optional) 
            var channelId = r3vk8jdys4rlya46xhdthatoyx;  // string? | The returned list will contain only the playbook runs associated with this channel ID. (optional) 
            var omitEnded = true;  // bool? | When set to true, only active runs (with EndAt = 0) are returned. When false or omitted, both active and ended runs are returned. (optional)  (default to false)
            var since = 1643673600000;  // long? | Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). (optional) 

            try
            {
                // List all playbook runs
                PlaybookRunList result = apiInstance.ListPlaybookRuns(teamId, page, perPage, sort, direction, statuses, ownerUserId, participantId, searchTerm, channelId, omitEnded, since);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ListPlaybookRuns: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListPlaybookRunsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List all playbook runs
    ApiResponse<PlaybookRunList> response = apiInstance.ListPlaybookRunsWithHttpInfo(teamId, page, perPage, sort, direction, statuses, ownerUserId, participantId, searchTerm, channelId, omitEnded, since);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ListPlaybookRunsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | ID of the team to filter by. |  |
| **page** | **int?** | Zero-based index of the page to request. | [optional] [default to 0] |
| **perPage** | **int?** | Number of playbook runs to return per page. | [optional] [default to 1000] |
| **sort** | **string?** | Field to sort the returned playbook runs by. | [optional] [default to create_at] |
| **direction** | **string?** | Direction (ascending or descending) followed by the sorting of the playbook runs. | [optional] [default to desc] |
| **statuses** | [**List&lt;string&gt;?**](string.md) | The returned list will contain only the playbook runs with the specified statuses. | [optional]  |
| **ownerUserId** | **string?** | The returned list will contain only the playbook runs commanded by this user. Specify \&quot;me\&quot; for current user. | [optional]  |
| **participantId** | **string?** | The returned list will contain only the playbook runs for which the given user is a participant. Specify \&quot;me\&quot; for current user. | [optional]  |
| **searchTerm** | **string?** | The returned list will contain only the playbook runs whose name contains the search term. | [optional]  |
| **channelId** | **string?** | The returned list will contain only the playbook runs associated with this channel ID. | [optional]  |
| **omitEnded** | **bool?** | When set to true, only active runs (with EndAt &#x3D; 0) are returned. When false or omitted, both active and ended runs are returned. | [optional] [default to false] |
| **since** | **long?** | Return only PlaybookRuns created/modified since the given timestamp (in milliseconds). | [optional]  |

### Return type

[**PlaybookRunList**](PlaybookRunList.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A paged list of playbook runs. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="reoderchecklistitem"></a>
# **ReoderChecklistItem**
> void ReoderChecklistItem (string id, int checklist, ReoderChecklistItemRequest? reoderChecklistItemRequest = null)

Reorder an item in a playbook run's checklist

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
    public class ReoderChecklistItemExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = yj74zsk7dvtsv6ndsynsps3g5s;  // string | ID of the playbook run whose checklist will be modified.
            var checklist = 1;  // int | Zero-based index of the checklist to modify.
            var reoderChecklistItemRequest = new ReoderChecklistItemRequest?(); // ReoderChecklistItemRequest? | Reorder checklist item payload. (optional) 

            try
            {
                // Reorder an item in a playbook run's checklist
                apiInstance.ReoderChecklistItem(id, checklist, reoderChecklistItemRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.ReoderChecklistItem: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReoderChecklistItemWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Reorder an item in a playbook run's checklist
    apiInstance.ReoderChecklistItemWithHttpInfo(id, checklist, reoderChecklistItemRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.ReoderChecklistItemWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run whose checklist will be modified. |  |
| **checklist** | **int** | Zero-based index of the checklist to modify. |  |
| **reoderChecklistItemRequest** | [**ReoderChecklistItemRequest?**](ReoderChecklistItemRequest?.md) | Reorder checklist item payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Item successfully reordered. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restartplaybookrun"></a>
# **RestartPlaybookRun**
> void RestartPlaybookRun (string id)

Restart a playbook run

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
    public class RestartPlaybookRunExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run to restart.

            try
            {
                // Restart a playbook run
                apiInstance.RestartPlaybookRun(id);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.RestartPlaybookRun: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestartPlaybookRunWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restart a playbook run
    apiInstance.RestartPlaybookRunWithHttpInfo(id);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.RestartPlaybookRunWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to restart. |  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run restarted. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setrunpropertyvalue"></a>
# **SetRunPropertyValue**
> PropertyValue SetRunPropertyValue (string id, string fieldId, PropertyValueRequest? propertyValueRequest = null)

Set a property value for a playbook run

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
    public class SetRunPropertyValueExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run to set property value for.
            var fieldId = p7fj3k2l5m8n9q1r4s6t8v0w2x;  // string | ID of the property field to set value for.
            var propertyValueRequest = new PropertyValueRequest?(); // PropertyValueRequest? | Property value payload (optional) 

            try
            {
                // Set a property value for a playbook run
                PropertyValue result = apiInstance.SetRunPropertyValue(id, fieldId, propertyValueRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.SetRunPropertyValue: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetRunPropertyValueWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set a property value for a playbook run
    ApiResponse<PropertyValue> response = apiInstance.SetRunPropertyValueWithHttpInfo(id, fieldId, propertyValueRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.SetRunPropertyValueWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to set property value for. |  |
| **fieldId** | **string** | ID of the property field to set value for. |  |
| **propertyValueRequest** | [**PropertyValueRequest?**](PropertyValueRequest?.md) | Property value payload | [optional]  |

### Return type

[**PropertyValue**](PropertyValue.md)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Property value set successfully. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="status"></a>
# **Status**
> void Status (string id, StatusRequest? statusRequest = null)

Update a playbook run's status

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
    public class StatusExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = 1igmynxs77ywmcbwbsujzktter;  // string | ID of the playbook run to update.
            var statusRequest = new StatusRequest?(); // StatusRequest? | Payload to change the playbook run's status update message. (optional) 

            try
            {
                // Update a playbook run's status
                apiInstance.Status(id, statusRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.Status: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatusWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a playbook run's status
    apiInstance.StatusWithHttpInfo(id, statusRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.StatusWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to update. |  |
| **statusRequest** | [**StatusRequest?**](StatusRequest?.md) | Payload to change the playbook run&#39;s status update message. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run updated. |  -  |
| **400** | The request is malformed. |  -  |
| **403** | Access to the resource is forbidden for this user. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateplaybookrun"></a>
# **UpdatePlaybookRun**
> void UpdatePlaybookRun (string id, UpdatePlaybookRunRequest? updatePlaybookRunRequest = null)

Update a playbook run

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
    public class UpdatePlaybookRunExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "http://localhost:8065";
            // Configure Bearer token for authorization: BearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new PlaybookRunsApi(httpClient, config, httpClientHandler);
            var id = mx3xyzdojfgyfdx8sc8of1gdme;  // string | ID of the playbook run to retrieve.
            var updatePlaybookRunRequest = new UpdatePlaybookRunRequest?(); // UpdatePlaybookRunRequest? | Playbook run update payload. (optional) 

            try
            {
                // Update a playbook run
                apiInstance.UpdatePlaybookRun(id, updatePlaybookRunRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling PlaybookRunsApi.UpdatePlaybookRun: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdatePlaybookRunWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a playbook run
    apiInstance.UpdatePlaybookRunWithHttpInfo(id, updatePlaybookRunRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling PlaybookRunsApi.UpdatePlaybookRunWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | ID of the playbook run to retrieve. |  |
| **updatePlaybookRunRequest** | [**UpdatePlaybookRunRequest?**](UpdatePlaybookRunRequest?.md) | Playbook run update payload. | [optional]  |

### Return type

void (empty response body)

### Authorization

[BearerAuth](../README.md#BearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Playbook run successfully updated. |  -  |
| **400** | The request is malformed. |  -  |
| **500** | There was an internal error in the server. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


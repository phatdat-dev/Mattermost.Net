# MattermostClient.Net.Api.GroupsApi

All URIs are relative to *http://localhost:8065*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AddGroupMembers**](GroupsApi.md#addgroupmembers) | **POST** /api/v4/groups/{group_id}/members | Adds members to a custom group |
| [**CreateGroup**](GroupsApi.md#creategroup) | **POST** /api/v4/groups | Create a custom group |
| [**DeleteGroup**](GroupsApi.md#deletegroup) | **DELETE** /api/v4/groups/{group_id} | Deletes a custom group |
| [**DeleteGroupMembers**](GroupsApi.md#deletegroupmembers) | **DELETE** /api/v4/groups/{group_id}/members | Removes members from a custom group |
| [**GetGroup**](GroupsApi.md#getgroup) | **GET** /api/v4/groups/{group_id} | Get a group |
| [**GetGroupStats**](GroupsApi.md#getgroupstats) | **GET** /api/v4/groups/{group_id}/stats | Get group stats |
| [**GetGroupSyncableForChannelId**](GroupsApi.md#getgroupsyncableforchannelid) | **GET** /api/v4/groups/{group_id}/channels/{channel_id} | Get GroupSyncable from channel ID |
| [**GetGroupSyncableForTeamId**](GroupsApi.md#getgroupsyncableforteamid) | **GET** /api/v4/groups/{group_id}/teams/{team_id} | Get GroupSyncable from Team ID |
| [**GetGroupSyncablesChannels**](GroupsApi.md#getgroupsyncableschannels) | **GET** /api/v4/groups/{group_id}/channels | Get group channels |
| [**GetGroupSyncablesTeams**](GroupsApi.md#getgroupsyncablesteams) | **GET** /api/v4/groups/{group_id}/teams | Get group teams |
| [**GetGroupUsers**](GroupsApi.md#getgroupusers) | **GET** /api/v4/groups/{group_id}/members | Get group users |
| [**GetGroups**](GroupsApi.md#getgroups) | **GET** /api/v4/groups | Get groups |
| [**GetGroupsAssociatedToChannelsByTeam**](GroupsApi.md#getgroupsassociatedtochannelsbyteam) | **GET** /api/v4/teams/{team_id}/groups_by_channels | Get team groups by channels |
| [**GetGroupsByChannel**](GroupsApi.md#getgroupsbychannel) | **GET** /api/v4/channels/{channel_id}/groups | Get channel groups |
| [**GetGroupsByNames**](GroupsApi.md#getgroupsbynames) | **POST** /api/v4/groups/names | Get groups by name |
| [**GetGroupsByTeam**](GroupsApi.md#getgroupsbyteam) | **GET** /api/v4/teams/{team_id}/groups | Get team groups |
| [**GetGroupsByUserId**](GroupsApi.md#getgroupsbyuserid) | **GET** /api/v4/users/{user_id}/groups | Get groups for a userId |
| [**LinkGroupSyncableForChannel**](GroupsApi.md#linkgroupsyncableforchannel) | **POST** /api/v4/groups/{group_id}/channels/{channel_id}/link | Link a channel to a group |
| [**LinkGroupSyncableForTeam**](GroupsApi.md#linkgroupsyncableforteam) | **POST** /api/v4/groups/{group_id}/teams/{team_id}/link | Link a team to a group |
| [**PatchGroup**](GroupsApi.md#patchgroup) | **PUT** /api/v4/groups/{group_id}/patch | Patch a group |
| [**PatchGroupSyncableForChannel**](GroupsApi.md#patchgroupsyncableforchannel) | **PUT** /api/v4/groups/{group_id}/channels/{channel_id}/patch | Patch a GroupSyncable associated to Channel |
| [**PatchGroupSyncableForTeam**](GroupsApi.md#patchgroupsyncableforteam) | **PUT** /api/v4/groups/{group_id}/teams/{team_id}/patch | Patch a GroupSyncable associated to Team |
| [**RestoreGroup**](GroupsApi.md#restoregroup) | **POST** /api/v4/groups/{group_id}/restore | Restore a previously deleted group. |
| [**UnlinkGroupSyncableForChannel**](GroupsApi.md#unlinkgroupsyncableforchannel) | **DELETE** /api/v4/groups/{group_id}/channels/{channel_id}/link | Delete a link from a channel to a group |
| [**UnlinkGroupSyncableForTeam**](GroupsApi.md#unlinkgroupsyncableforteam) | **DELETE** /api/v4/groups/{group_id}/teams/{team_id}/link | Delete a link from a team to a group |
| [**UnlinkLdapGroup**](GroupsApi.md#unlinkldapgroup) | **DELETE** /api/v4/ldap/groups/{remote_id}/link | Delete a link for LDAP group |

<a id="addgroupmembers"></a>
# **AddGroupMembers**
> List&lt;GroupMember&gt; AddGroupMembers (string groupId, AddGroupMembersRequest addGroupMembersRequest)

Adds members to a custom group

Adds members to a custom group.  ##### Permissions Must have `custom_group_manage_members` permission for the given group.  __Minimum server version__: 6.3 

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
    public class AddGroupMembersExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | The ID of the group.
            var addGroupMembersRequest = new AddGroupMembersRequest(); // AddGroupMembersRequest | 

            try
            {
                // Adds members to a custom group
                List<GroupMember> result = apiInstance.AddGroupMembers(groupId, addGroupMembersRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.AddGroupMembers: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the AddGroupMembersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Adds members to a custom group
    ApiResponse<List<GroupMember>> response = apiInstance.AddGroupMembersWithHttpInfo(groupId, addGroupMembersRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.AddGroupMembersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | The ID of the group. |  |
| **addGroupMembersRequest** | [**AddGroupMembersRequest**](AddGroupMembersRequest.md) |  |  |

### Return type

[**List&lt;GroupMember&gt;**](GroupMember.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **403** | Do not have appropriate permissions |  -  |
| **501** | If the group does not have a &#x60;source&#x60; value of &#x60;custom&#x60;. |  -  |
| **404** | Can&#39;t find the group. |  -  |
| **200** | Successfully added the group members. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="creategroup"></a>
# **CreateGroup**
> void CreateGroup (CreateGroupRequest createGroupRequest)

Create a custom group

Create a `custom` type group.  #### Permission Must have `create_custom_group` permission.  __Minimum server version__: 6.3 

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
    public class CreateGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var createGroupRequest = new CreateGroupRequest(); // CreateGroupRequest | Group object and initial members.

            try
            {
                // Create a custom group
                apiInstance.CreateGroup(createGroupRequest);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.CreateGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a custom group
    apiInstance.CreateGroupWithHttpInfo(createGroupRequest);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.CreateGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createGroupRequest** | [**CreateGroupRequest**](CreateGroupRequest.md) | Group object and initial members. |  |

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
| **501** | Group has an invalid &#x60;source&#x60;, or &#x60;allow_reference&#x60; is not &#x60;true&#x60;, or group has a &#x60;remote_id&#x60;.  |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **201** | Group creation and memberships successful. |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletegroup"></a>
# **DeleteGroup**
> StatusOK DeleteGroup (string groupId)

Deletes a custom group

Soft deletes a custom group.  ##### Permissions Must have `custom_group_delete` permission for the given group.  __Minimum server version__: 6.3 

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
    public class DeleteGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | The ID of the group.

            try
            {
                // Deletes a custom group
                StatusOK result = apiInstance.DeleteGroup(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.DeleteGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Deletes a custom group
    ApiResponse<StatusOK> response = apiInstance.DeleteGroupWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.DeleteGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | The ID of the group. |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **403** | Do not have appropriate permissions |  -  |
| **501** | The group doesn&#39;t have a &#x60;source&#x60; value of &#x60;custom&#x60;. |  -  |
| **404** | Group is already deleted or doesn&#39;t exist. |  -  |
| **200** | Successfully deleted the group. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletegroupmembers"></a>
# **DeleteGroupMembers**
> List&lt;GroupMember&gt; DeleteGroupMembers (string groupId, DeleteGroupMembersRequest deleteGroupMembersRequest)

Removes members from a custom group

Soft deletes a custom group members.  ##### Permissions Must have `custom_group_manage_members` permission for the given group.  __Minimum server version__: 6.3 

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
    public class DeleteGroupMembersExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | The ID of the group to delete.
            var deleteGroupMembersRequest = new DeleteGroupMembersRequest(); // DeleteGroupMembersRequest | 

            try
            {
                // Removes members from a custom group
                List<GroupMember> result = apiInstance.DeleteGroupMembers(groupId, deleteGroupMembersRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.DeleteGroupMembers: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteGroupMembersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Removes members from a custom group
    ApiResponse<List<GroupMember>> response = apiInstance.DeleteGroupMembersWithHttpInfo(groupId, deleteGroupMembersRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.DeleteGroupMembersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | The ID of the group to delete. |  |
| **deleteGroupMembersRequest** | [**DeleteGroupMembersRequest**](DeleteGroupMembersRequest.md) |  |  |

### Return type

[**List&lt;GroupMember&gt;**](GroupMember.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **403** | Do not have appropriate permissions |  -  |
| **501** | If the group does not have a &#x60;source&#x60; value of &#x60;custom&#x60;. |  -  |
| **404** | Can&#39;t find the group. |  -  |
| **200** | Successfully deleted the group members. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroup"></a>
# **GetGroup**
> Group GetGroup (string groupId)

Get a group

Get group from the provided group id string  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID

            try
            {
                // Get a group
                Group result = apiInstance.GetGroup(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a group
    ApiResponse<Group> response = apiInstance.GetGroupWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |

### Return type

[**Group**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupstats"></a>
# **GetGroupStats**
> GetGroupStats200Response GetGroupStats (string groupId)

Get group stats

Retrieve the stats of a given group.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.26 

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
    public class GetGroupStatsExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID

            try
            {
                // Get group stats
                GetGroupStats200Response result = apiInstance.GetGroupStats(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupStats: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupStatsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get group stats
    ApiResponse<GetGroupStats200Response> response = apiInstance.GetGroupStatsWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupStatsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |

### Return type

[**GetGroupStats200Response**](GetGroupStats200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group stats retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsyncableforchannelid"></a>
# **GetGroupSyncableForChannelId**
> GroupSyncableChannel GetGroupSyncableForChannelId (string groupId, string channelId)

Get GroupSyncable from channel ID

Get the GroupSyncable object with group_id and channel_id from params ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupSyncableForChannelIdExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var channelId = "channelId_example";  // string | Channel GUID

            try
            {
                // Get GroupSyncable from channel ID
                GroupSyncableChannel result = apiInstance.GetGroupSyncableForChannelId(groupId, channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupSyncableForChannelId: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupSyncableForChannelIdWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get GroupSyncable from channel ID
    ApiResponse<GroupSyncableChannel> response = apiInstance.GetGroupSyncableForChannelIdWithHttpInfo(groupId, channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupSyncableForChannelIdWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **channelId** | **string** | Channel GUID |  |

### Return type

[**GroupSyncableChannel**](GroupSyncableChannel.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | GroupSyncable object retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsyncableforteamid"></a>
# **GetGroupSyncableForTeamId**
> GroupSyncableTeam GetGroupSyncableForTeamId (string groupId, string teamId)

Get GroupSyncable from Team ID

Get the GroupSyncable object with group_id and team_id from params ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupSyncableForTeamIdExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var teamId = "teamId_example";  // string | Team GUID

            try
            {
                // Get GroupSyncable from Team ID
                GroupSyncableTeam result = apiInstance.GetGroupSyncableForTeamId(groupId, teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupSyncableForTeamId: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupSyncableForTeamIdWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get GroupSyncable from Team ID
    ApiResponse<GroupSyncableTeam> response = apiInstance.GetGroupSyncableForTeamIdWithHttpInfo(groupId, teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupSyncableForTeamIdWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **teamId** | **string** | Team GUID |  |

### Return type

[**GroupSyncableTeam**](GroupSyncableTeam.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | GroupSyncable object retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsyncableschannels"></a>
# **GetGroupSyncablesChannels**
> List&lt;GroupSyncableChannels&gt; GetGroupSyncablesChannels (string groupId)

Get group channels

Retrieve the list of channels associated to the group ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupSyncablesChannelsExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID

            try
            {
                // Get group channels
                List<GroupSyncableChannels> result = apiInstance.GetGroupSyncablesChannels(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupSyncablesChannels: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupSyncablesChannelsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get group channels
    ApiResponse<List<GroupSyncableChannels>> response = apiInstance.GetGroupSyncablesChannelsWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupSyncablesChannelsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |

### Return type

[**List&lt;GroupSyncableChannels&gt;**](GroupSyncableChannels.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Channel list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsyncablesteams"></a>
# **GetGroupSyncablesTeams**
> List&lt;GroupSyncableTeams&gt; GetGroupSyncablesTeams (string groupId)

Get group teams

Retrieve the list of teams associated to the group ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupSyncablesTeamsExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID

            try
            {
                // Get group teams
                List<GroupSyncableTeams> result = apiInstance.GetGroupSyncablesTeams(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupSyncablesTeams: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupSyncablesTeamsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get group teams
    ApiResponse<List<GroupSyncableTeams>> response = apiInstance.GetGroupSyncablesTeamsWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupSyncablesTeamsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |

### Return type

[**List&lt;GroupSyncableTeams&gt;**](GroupSyncableTeams.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Teams list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupusers"></a>
# **GetGroupUsers**
> GetGroupUsers200Response GetGroupUsers (string groupId, int? page = null, int? perPage = null)

Get group users

Retrieve the list of users associated with a given group.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupUsersExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 60;  // int? | The number of groups per page. (optional)  (default to 60)

            try
            {
                // Get group users
                GetGroupUsers200Response result = apiInstance.GetGroupUsers(groupId, page, perPage);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupUsers: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupUsersWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get group users
    ApiResponse<GetGroupUsers200Response> response = apiInstance.GetGroupUsersWithHttpInfo(groupId, page, perPage);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupUsersWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of groups per page. | [optional] [default to 60] |

### Return type

[**GetGroupUsers200Response**](GetGroupUsers200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | User list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroups"></a>
# **GetGroups**
> List&lt;Group&gt; GetGroups (int? page = null, int? perPage = null, string? q = null, bool? includeMemberCount = null, string? notAssociatedToTeam = null, string? notAssociatedToChannel = null, int? since = null, bool? filterAllowReference = null)

Get groups

Retrieve a list of all groups not associated to a particular channel or team.  If you use `not_associated_to_team`, you must be a team admin for that particular team (permission to manage that team).  If you use `not_associated_to_channel`, you must be a channel admin for that particular channel (permission to manage that channel).  __Minimum server version__: 5.11 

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
    public class GetGroupsExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 60;  // int? | The number of groups per page. (optional)  (default to 60)
            var q = "q_example";  // string? | String to pattern match the `name` and `display_name` field. Will return all groups whose `name` and `display_name` field match any of the text. (optional) 
            var includeMemberCount = true;  // bool? | Boolean which adds the `member_count` attribute to each group JSON object (optional) 
            var notAssociatedToTeam = "notAssociatedToTeam_example";  // string? | Team GUID which is used to return all the groups not associated to this team (optional) 
            var notAssociatedToChannel = "notAssociatedToChannel_example";  // string? | Group GUID which is used to return all the groups not associated to this channel (optional) 
            var since = 56;  // int? | Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  (optional) 
            var filterAllowReference = false;  // bool? | Boolean which filters the group entries with the `allow_reference` attribute set. (optional)  (default to false)

            try
            {
                // Get groups
                List<Group> result = apiInstance.GetGroups(page, perPage, q, includeMemberCount, notAssociatedToTeam, notAssociatedToChannel, since, filterAllowReference);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroups: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get groups
    ApiResponse<List<Group>> response = apiInstance.GetGroupsWithHttpInfo(page, perPage, q, includeMemberCount, notAssociatedToTeam, notAssociatedToChannel, since, filterAllowReference);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of groups per page. | [optional] [default to 60] |
| **q** | **string?** | String to pattern match the &#x60;name&#x60; and &#x60;display_name&#x60; field. Will return all groups whose &#x60;name&#x60; and &#x60;display_name&#x60; field match any of the text. | [optional]  |
| **includeMemberCount** | **bool?** | Boolean which adds the &#x60;member_count&#x60; attribute to each group JSON object | [optional]  |
| **notAssociatedToTeam** | **string?** | Team GUID which is used to return all the groups not associated to this team | [optional]  |
| **notAssociatedToChannel** | **string?** | Group GUID which is used to return all the groups not associated to this channel | [optional]  |
| **since** | **int?** | Only return groups that have been modified since the given Unix timestamp (in milliseconds). All modified groups, including deleted and created groups, will be returned. __Minimum server version__: 5.24  | [optional]  |
| **filterAllowReference** | **bool?** | Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. | [optional] [default to false] |

### Return type

[**List&lt;Group&gt;**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsassociatedtochannelsbyteam"></a>
# **GetGroupsAssociatedToChannelsByTeam**
> List&lt;Dictionary&lt;string, List&lt;GroupWithSchemeAdmin&gt;&gt;&gt; GetGroupsAssociatedToChannelsByTeam (string teamId, int? page = null, int? perPage = null, bool? filterAllowReference = null, bool? paginate = null)

Get team groups by channels

Retrieve the set of groups associated with the channels in the given team grouped by channel.  ##### Permissions Must have the `list_team_channels` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupsAssociatedToChannelsByTeamExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Team GUID
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 60;  // int? | The number of groups per page. (optional)  (default to 60)
            var filterAllowReference = false;  // bool? | Boolean which filters in the group entries with the `allow_reference` attribute set. (optional)  (default to false)
            var paginate = false;  // bool? | Boolean to determine whether the pagination should be applied or not (optional)  (default to false)

            try
            {
                // Get team groups by channels
                List<Dictionary<string, List<GroupWithSchemeAdmin>>> result = apiInstance.GetGroupsAssociatedToChannelsByTeam(teamId, page, perPage, filterAllowReference, paginate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupsAssociatedToChannelsByTeam: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsAssociatedToChannelsByTeamWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get team groups by channels
    ApiResponse<List<Dictionary<string, List<GroupWithSchemeAdmin>>>> response = apiInstance.GetGroupsAssociatedToChannelsByTeamWithHttpInfo(teamId, page, perPage, filterAllowReference, paginate);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsAssociatedToChannelsByTeamWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Team GUID |  |
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of groups per page. | [optional] [default to 60] |
| **filterAllowReference** | **bool?** | Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. | [optional] [default to false] |
| **paginate** | **bool?** | Boolean to determine whether the pagination should be applied or not | [optional] [default to false] |

### Return type

**List<Dictionary<string, List<GroupWithSchemeAdmin>>>**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsbychannel"></a>
# **GetGroupsByChannel**
> List&lt;Group&gt; GetGroupsByChannel (string channelId, int? page = null, int? perPage = null, bool? filterAllowReference = null)

Get channel groups

Retrieve the list of groups associated with a given channel.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupsByChannelExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var channelId = "channelId_example";  // string | Channel GUID
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 60;  // int? | The number of groups per page. (optional)  (default to 60)
            var filterAllowReference = false;  // bool? | Boolean which filters the group entries with the `allow_reference` attribute set. (optional)  (default to false)

            try
            {
                // Get channel groups
                List<Group> result = apiInstance.GetGroupsByChannel(channelId, page, perPage, filterAllowReference);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupsByChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsByChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get channel groups
    ApiResponse<List<Group>> response = apiInstance.GetGroupsByChannelWithHttpInfo(channelId, page, perPage, filterAllowReference);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsByChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **channelId** | **string** | Channel GUID |  |
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of groups per page. | [optional] [default to 60] |
| **filterAllowReference** | **bool?** | Boolean which filters the group entries with the &#x60;allow_reference&#x60; attribute set. | [optional] [default to false] |

### Return type

[**List&lt;Group&gt;**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsbynames"></a>
# **GetGroupsByNames**
> List&lt;Group&gt; GetGroupsByNames (List<string> requestBody)

Get groups by name

Get a list of groups based on a provided list of names.  ##### Permissions Requires an active session but no other permissions.  __Minimum server version__: 11.0 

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
    public class GetGroupsByNamesExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var requestBody = new List<string>(); // List<string> | List of group names

            try
            {
                // Get groups by name
                List<Group> result = apiInstance.GetGroupsByNames(requestBody);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupsByNames: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsByNamesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get groups by name
    ApiResponse<List<Group>> response = apiInstance.GetGroupsByNamesWithHttpInfo(requestBody);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsByNamesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **requestBody** | [**List&lt;string&gt;**](string.md) | List of group names |  |

### Return type

[**List&lt;Group&gt;**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successfully |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsbyteam"></a>
# **GetGroupsByTeam**
> List&lt;Group&gt; GetGroupsByTeam (string teamId, int? page = null, int? perPage = null, bool? filterAllowReference = null, bool? includeMemberCount = null, bool? includeTimezones = null, bool? includeTotalCount = null, bool? includeArchived = null, bool? filterArchived = null, bool? filterParentTeamPermitted = null, string? filterHasMember = null, bool? includeMemberIds = null, bool? onlySyncableSources = null)

Get team groups

Retrieve the list of groups associated with a given team.  ##### Permissions Must have the `list_team_channels` permission.  __Minimum server version__: 5.11 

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
    public class GetGroupsByTeamExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var teamId = "teamId_example";  // string | Team GUID
            var page = 0;  // int? | The page to select. (optional)  (default to 0)
            var perPage = 60;  // int? | The number of groups per page. (optional)  (default to 60)
            var filterAllowReference = false;  // bool? | Boolean which filters in the group entries with the `allow_reference` attribute set. (optional)  (default to false)
            var includeMemberCount = false;  // bool? | Boolean which adds a `member_count` field to each group object. (optional)  (default to false)
            var includeTimezones = false;  // bool? | Boolean which adds timezone information for group members. (optional)  (default to false)
            var includeTotalCount = false;  // bool? | Boolean which adds total count of groups in the response. (optional)  (default to false)
            var includeArchived = false;  // bool? | Boolean which includes archived groups in the response. (optional)  (default to false)
            var filterArchived = false;  // bool? | Boolean which filters out archived groups from the response. (optional)  (default to false)
            var filterParentTeamPermitted = false;  // bool? | Boolean which filters groups based on parent team permissions. (optional)  (default to false)
            var filterHasMember = "filterHasMember_example";  // string? | User ID to filter groups that have this member. (optional) 
            var includeMemberIds = false;  // bool? | Boolean which adds member IDs to the group objects. (optional)  (default to false)
            var onlySyncableSources = false;  // bool? | Boolean which includes groups from syncable sources. (optional)  (default to false)

            try
            {
                // Get team groups
                List<Group> result = apiInstance.GetGroupsByTeam(teamId, page, perPage, filterAllowReference, includeMemberCount, includeTimezones, includeTotalCount, includeArchived, filterArchived, filterParentTeamPermitted, filterHasMember, includeMemberIds, onlySyncableSources);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupsByTeam: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsByTeamWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get team groups
    ApiResponse<List<Group>> response = apiInstance.GetGroupsByTeamWithHttpInfo(teamId, page, perPage, filterAllowReference, includeMemberCount, includeTimezones, includeTotalCount, includeArchived, filterArchived, filterParentTeamPermitted, filterHasMember, includeMemberIds, onlySyncableSources);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsByTeamWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **teamId** | **string** | Team GUID |  |
| **page** | **int?** | The page to select. | [optional] [default to 0] |
| **perPage** | **int?** | The number of groups per page. | [optional] [default to 60] |
| **filterAllowReference** | **bool?** | Boolean which filters in the group entries with the &#x60;allow_reference&#x60; attribute set. | [optional] [default to false] |
| **includeMemberCount** | **bool?** | Boolean which adds a &#x60;member_count&#x60; field to each group object. | [optional] [default to false] |
| **includeTimezones** | **bool?** | Boolean which adds timezone information for group members. | [optional] [default to false] |
| **includeTotalCount** | **bool?** | Boolean which adds total count of groups in the response. | [optional] [default to false] |
| **includeArchived** | **bool?** | Boolean which includes archived groups in the response. | [optional] [default to false] |
| **filterArchived** | **bool?** | Boolean which filters out archived groups from the response. | [optional] [default to false] |
| **filterParentTeamPermitted** | **bool?** | Boolean which filters groups based on parent team permissions. | [optional] [default to false] |
| **filterHasMember** | **string?** | User ID to filter groups that have this member. | [optional]  |
| **includeMemberIds** | **bool?** | Boolean which adds member IDs to the group objects. | [optional] [default to false] |
| **onlySyncableSources** | **bool?** | Boolean which includes groups from syncable sources. | [optional] [default to false] |

### Return type

[**List&lt;Group&gt;**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **500** | Something went wrong with the server |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getgroupsbyuserid"></a>
# **GetGroupsByUserId**
> List&lt;Group&gt; GetGroupsByUserId (string userId)

Get groups for a userId

Retrieve the list of groups associated to the user  __Minimum server version__: 5.24 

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
    public class GetGroupsByUserIdExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var userId = "userId_example";  // string | User GUID

            try
            {
                // Get groups for a userId
                List<Group> result = apiInstance.GetGroupsByUserId(userId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.GetGroupsByUserId: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetGroupsByUserIdWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get groups for a userId
    ApiResponse<List<Group>> response = apiInstance.GetGroupsByUserIdWithHttpInfo(userId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.GetGroupsByUserIdWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **userId** | **string** | User GUID |  |

### Return type

[**List&lt;Group&gt;**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group list retrieval successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="linkgroupsyncableforchannel"></a>
# **LinkGroupSyncableForChannel**
> GroupSyncableChannel LinkGroupSyncableForChannel (string groupId, string channelId)

Link a channel to a group

Link a channel to a group ##### Permissions If the channel is private, you must have `manage_private_channel_members` permission. Otherwise, you must have the `manage_public_channel_members` permission.  __Minimum server version__: 5.11 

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
    public class LinkGroupSyncableForChannelExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var channelId = "channelId_example";  // string | Channel GUID

            try
            {
                // Link a channel to a group
                GroupSyncableChannel result = apiInstance.LinkGroupSyncableForChannel(groupId, channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.LinkGroupSyncableForChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the LinkGroupSyncableForChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Link a channel to a group
    ApiResponse<GroupSyncableChannel> response = apiInstance.LinkGroupSyncableForChannelWithHttpInfo(groupId, channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.LinkGroupSyncableForChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **channelId** | **string** | Channel GUID |  |

### Return type

[**GroupSyncableChannel**](GroupSyncableChannel.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Channel successfully linked to group |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="linkgroupsyncableforteam"></a>
# **LinkGroupSyncableForTeam**
> GroupSyncableTeam LinkGroupSyncableForTeam (string groupId, string teamId)

Link a team to a group

Link a team to a group ##### Permissions Must have `manage_team` permission.  __Minimum server version__: 5.11 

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
    public class LinkGroupSyncableForTeamExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var teamId = "teamId_example";  // string | Team GUID

            try
            {
                // Link a team to a group
                GroupSyncableTeam result = apiInstance.LinkGroupSyncableForTeam(groupId, teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.LinkGroupSyncableForTeam: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the LinkGroupSyncableForTeamWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Link a team to a group
    ApiResponse<GroupSyncableTeam> response = apiInstance.LinkGroupSyncableForTeamWithHttpInfo(groupId, teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.LinkGroupSyncableForTeamWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **teamId** | **string** | Team GUID |  |

### Return type

[**GroupSyncableTeam**](GroupSyncableTeam.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Team successfully linked to group |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchgroup"></a>
# **PatchGroup**
> Group PatchGroup (string groupId, PatchGroupRequest patchGroupRequest)

Patch a group

Partially update a group by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class PatchGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var patchGroupRequest = new PatchGroupRequest(); // PatchGroupRequest | Group object that is to be updated

            try
            {
                // Patch a group
                Group result = apiInstance.PatchGroup(groupId, patchGroupRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.PatchGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch a group
    ApiResponse<Group> response = apiInstance.PatchGroupWithHttpInfo(groupId, patchGroupRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.PatchGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **patchGroupRequest** | [**PatchGroupRequest**](PatchGroupRequest.md) | Group object that is to be updated |  |

### Return type

[**Group**](Group.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group patch successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchgroupsyncableforchannel"></a>
# **PatchGroupSyncableForChannel**
> GroupSyncableChannel PatchGroupSyncableForChannel (string groupId, string channelId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)

Patch a GroupSyncable associated to Channel

Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class PatchGroupSyncableForChannelExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var channelId = "channelId_example";  // string | Channel GUID
            var patchGroupSyncableForTeamRequest = new PatchGroupSyncableForTeamRequest(); // PatchGroupSyncableForTeamRequest | GroupSyncable object that is to be updated

            try
            {
                // Patch a GroupSyncable associated to Channel
                GroupSyncableChannel result = apiInstance.PatchGroupSyncableForChannel(groupId, channelId, patchGroupSyncableForTeamRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.PatchGroupSyncableForChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchGroupSyncableForChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch a GroupSyncable associated to Channel
    ApiResponse<GroupSyncableChannel> response = apiInstance.PatchGroupSyncableForChannelWithHttpInfo(groupId, channelId, patchGroupSyncableForTeamRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.PatchGroupSyncableForChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **channelId** | **string** | Channel GUID |  |
| **patchGroupSyncableForTeamRequest** | [**PatchGroupSyncableForTeamRequest**](PatchGroupSyncableForTeamRequest.md) | GroupSyncable object that is to be updated |  |

### Return type

[**GroupSyncableChannel**](GroupSyncableChannel.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | GroupSyncable patch successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="patchgroupsyncableforteam"></a>
# **PatchGroupSyncableForTeam**
> GroupSyncableTeam PatchGroupSyncableForTeam (string groupId, string teamId, PatchGroupSyncableForTeamRequest patchGroupSyncableForTeamRequest)

Patch a GroupSyncable associated to Team

Partially update a GroupSyncable by providing only the fields you want to update. Omitted fields will not be updated. The fields that can be updated are defined in the request body, all other provided fields will be ignored.  ##### Permissions Must have `manage_system` permission.  __Minimum server version__: 5.11 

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
    public class PatchGroupSyncableForTeamExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var teamId = "teamId_example";  // string | Team GUID
            var patchGroupSyncableForTeamRequest = new PatchGroupSyncableForTeamRequest(); // PatchGroupSyncableForTeamRequest | GroupSyncable object that is to be updated

            try
            {
                // Patch a GroupSyncable associated to Team
                GroupSyncableTeam result = apiInstance.PatchGroupSyncableForTeam(groupId, teamId, patchGroupSyncableForTeamRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.PatchGroupSyncableForTeam: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PatchGroupSyncableForTeamWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Patch a GroupSyncable associated to Team
    ApiResponse<GroupSyncableTeam> response = apiInstance.PatchGroupSyncableForTeamWithHttpInfo(groupId, teamId, patchGroupSyncableForTeamRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.PatchGroupSyncableForTeamWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **teamId** | **string** | Team GUID |  |
| **patchGroupSyncableForTeamRequest** | [**PatchGroupSyncableForTeamRequest**](PatchGroupSyncableForTeamRequest.md) | GroupSyncable object that is to be updated |  |

### Return type

[**GroupSyncableTeam**](GroupSyncableTeam.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | GroupSyncable patch successful |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restoregroup"></a>
# **RestoreGroup**
> StatusOK RestoreGroup (string groupId)

Restore a previously deleted group.

Restores a previously deleted custom group, allowing it to be used normally. May not be used with LDAP groups. ##### Permissions Must have `restore_custom_group` permission for the given group. __Minimum server version__: 7.7 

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
    public class RestoreGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID

            try
            {
                // Restore a previously deleted group.
                StatusOK result = apiInstance.RestoreGroup(groupId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.RestoreGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestoreGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restore a previously deleted group.
    ApiResponse<StatusOK> response = apiInstance.RestoreGroupWithHttpInfo(groupId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.RestoreGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Group restored successfully |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="unlinkgroupsyncableforchannel"></a>
# **UnlinkGroupSyncableForChannel**
> StatusOK UnlinkGroupSyncableForChannel (string groupId, string channelId)

Delete a link from a channel to a group

Delete a link from a channel to a group ##### Permissions If the channel is private, you must have `manage_private_channel_members` permission. Otherwise, you must have the `manage_public_channel_members` permission.  __Minimum server version__: 5.11 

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
    public class UnlinkGroupSyncableForChannelExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var channelId = "channelId_example";  // string | Channel GUID

            try
            {
                // Delete a link from a channel to a group
                StatusOK result = apiInstance.UnlinkGroupSyncableForChannel(groupId, channelId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.UnlinkGroupSyncableForChannel: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UnlinkGroupSyncableForChannelWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a link from a channel to a group
    ApiResponse<StatusOK> response = apiInstance.UnlinkGroupSyncableForChannelWithHttpInfo(groupId, channelId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.UnlinkGroupSyncableForChannelWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **channelId** | **string** | Channel GUID |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully deleted link between channel and group |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="unlinkgroupsyncableforteam"></a>
# **UnlinkGroupSyncableForTeam**
> StatusOK UnlinkGroupSyncableForTeam (string groupId, string teamId)

Delete a link from a team to a group

Delete a link from a team to a group ##### Permissions Must have `manage_team` permission.  __Minimum server version__: 5.11 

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
    public class UnlinkGroupSyncableForTeamExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var groupId = "groupId_example";  // string | Group GUID
            var teamId = "teamId_example";  // string | Team GUID

            try
            {
                // Delete a link from a team to a group
                StatusOK result = apiInstance.UnlinkGroupSyncableForTeam(groupId, teamId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.UnlinkGroupSyncableForTeam: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UnlinkGroupSyncableForTeamWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a link from a team to a group
    ApiResponse<StatusOK> response = apiInstance.UnlinkGroupSyncableForTeamWithHttpInfo(groupId, teamId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.UnlinkGroupSyncableForTeamWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **groupId** | **string** | Group GUID |  |
| **teamId** | **string** | Team GUID |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully deleted link between team and group |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |
| **501** | Feature is disabled |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="unlinkldapgroup"></a>
# **UnlinkLdapGroup**
> StatusOK UnlinkLdapGroup (string remoteId)

Delete a link for LDAP group

##### Permissions Must have `manage_system` permission. __Minimum server version__: 5.11 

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
    public class UnlinkLdapGroupExample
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
            var apiInstance = new GroupsApi(httpClient, config, httpClientHandler);
            var remoteId = "remoteId_example";  // string | Group GUID

            try
            {
                // Delete a link for LDAP group
                StatusOK result = apiInstance.UnlinkLdapGroup(remoteId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling GroupsApi.UnlinkLdapGroup: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UnlinkLdapGroupWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a link for LDAP group
    ApiResponse<StatusOK> response = apiInstance.UnlinkLdapGroupWithHttpInfo(remoteId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling GroupsApi.UnlinkLdapGroupWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **remoteId** | **string** | Group GUID |  |

### Return type

[**StatusOK**](StatusOK.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Successfully deleted ldap group link |  -  |
| **400** | Invalid or missing parameters in URL or request body |  -  |
| **401** | No access token provided |  -  |
| **403** | Do not have appropriate permissions |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)


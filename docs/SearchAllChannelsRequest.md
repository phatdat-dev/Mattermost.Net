# MattermostClient.Net.Model.SearchAllChannelsRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Term** | **string** | The string to search in the channel name, display name, and purpose. | 
**NotAssociatedToGroup** | **string** | A group id to exclude channels that are associated to that group via GroupChannel records. | [optional] 
**ExcludeDefaultChannels** | **bool** | Exclude default channels from the results by setting this parameter to true. | [optional] 
**TeamIds** | **List&lt;string&gt;** | Filters results to channels belonging to the given team ids  __Minimum server version__: 5.26  | [optional] 
**GroupConstrained** | **bool** | Filters results to only return channels constrained to a group  __Minimum server version__: 5.26  | [optional] 
**ExcludeGroupConstrained** | **bool** | Filters results to exclude channels constrained to a group  __Minimum server version__: 5.26  | [optional] 
**Public** | **bool** | Filters results to only return Public / Open channels, can be used in conjunction with &#x60;private&#x60; to return both &#x60;public&#x60; and &#x60;private&#x60; channels  __Minimum server version__: 5.26  | [optional] 
**Private** | **bool** | Filters results to only return Private channels, can be used in conjunction with &#x60;public&#x60; to return both &#x60;private&#x60; and &#x60;public&#x60; channels  __Minimum server version__: 5.26  | [optional] 
**Deleted** | **bool** | Filters results to only return deleted / archived channels  __Minimum server version__: 5.26  | [optional] 
**Page** | **string** | The page number to return, if paginated. If this parameter is not present with the &#x60;per_page&#x60; parameter then the results will be returned un-paged. | [optional] 
**PerPage** | **string** | The number of entries to return per page, if paginated. If this parameter is not present with the &#x60;page&#x60; parameter then the results will be returned un-paged. | [optional] 
**ExcludePolicyConstrained** | **bool** | If set to true, only channels which do not have a granular retention policy assigned to them will be returned. The &#x60;sysconsole_read_compliance_data_retention&#x60; permission is required to use this parameter. __Minimum server version__: 5.35  | [optional] [default to false]
**IncludeSearchById** | **bool** | If set to true, returns channels where given search &#39;term&#39; matches channel ID. __Minimum server version__: 5.35  | [optional] [default to false]
**ExcludeRemote** | **bool** | If set to true, only returns channels that are local to this server. __Minimum server version__: 10.2  | [optional] [default to false]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


# MattermostClient.Net.Model.GetPostsForReportingRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ChannelId** | **string** | The ID of the channel to retrieve posts from | 
**Cursor** | **string** | Opaque cursor string for pagination. Omit or use empty string for the first request. For subsequent requests, use the exact cursor value from the previous response&#39;s next_cursor. The cursor is base64-encoded and contains all pagination state including time, post ID, and query parameters. Do not attempt to parse or modify the cursor value.  | [optional] [default to ""]
**StartTime** | **long** | Optional start time for query range in Unix milliseconds. Only used for the first request (ignored when cursor is provided). - For \&quot;asc\&quot; (ascending): starts retrieving from this time going forward - For \&quot;desc\&quot; (descending): starts retrieving from this time going backward If omitted, defaults to 0 for ascending or MaxInt64 for descending.  | [optional] 
**TimeField** | **string** | Which timestamp field to use for sorting and filtering. Use \&quot;create_at\&quot; to retrieve posts by creation time, or \&quot;update_at\&quot; to retrieve posts by last modification time.  | [optional] [default to TimeFieldEnum.CreateAt]
**SortDirection** | **string** | Sort direction for pagination. Use \&quot;asc\&quot; to retrieve posts from oldest to newest, or \&quot;desc\&quot; to retrieve from newest to oldest.  | [optional] [default to SortDirectionEnum.Asc]
**PerPage** | **int** | Number of posts to return per page. Maximum 1000. | [optional] [default to 100]
**IncludeDeleted** | **bool** | If true, include posts that have been deleted (DeleteAt &gt; 0). By default, only non-deleted posts are returned.  | [optional] [default to false]
**ExcludeSystemPosts** | **bool** | If true, exclude all system posts.  | [optional] [default to false]
**IncludeMetadata** | **bool** | If true, enrich posts with additional metadata including file information, reactions, custom emojis, priority, and acknowledgements. Note that this may increase response time for large result sets.  | [optional] [default to false]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


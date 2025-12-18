# MattermostClient.Net.Model.UpdateChannelBookmarkRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FileId** | **string** | The ID of the file associated with the channel bookmark. Required for bookmarks of type &#39;file&#39; | [optional] 
**DisplayName** | **string** | The name of the channel bookmark | [optional] 
**SortOrder** | **long** | The order of the channel bookmark | [optional] 
**LinkUrl** | **string** | The URL associated with the channel bookmark. Required for type bookmarks of type &#39;link&#39; | [optional] 
**ImageUrl** | **string** | The URL of the image associated with the channel bookmark | [optional] 
**Emoji** | **string** | The emoji of the channel bookmark | [optional] 
**Type** | **string** | * &#x60;link&#x60; for channel bookmarks that reference a link. &#x60;link_url&#x60; is requied * &#x60;file&#x60; for channel bookmarks that reference a file. &#x60;file_id&#x60; is required  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


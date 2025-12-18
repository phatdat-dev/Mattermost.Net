# MattermostClient.Net.Model.CreateChannelBookmarkRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FileId** | **string** | The ID of the file associated with the channel bookmark. Required for bookmarks of type &#39;file&#39; | [optional] 
**DisplayName** | **string** | The name of the channel bookmark | 
**LinkUrl** | **string** | The URL associated with the channel bookmark. Required for bookmarks of type &#39;link&#39; | [optional] 
**ImageUrl** | **string** | The URL of the image associated with the channel bookmark. Optional, only applies for bookmarks of type &#39;link&#39; | [optional] 
**Emoji** | **string** | The emoji of the channel bookmark | [optional] 
**Type** | **string** | * &#x60;link&#x60; for channel bookmarks that reference a link. &#x60;link_url&#x60; is requied * &#x60;file&#x60; for channel bookmarks that reference a file. &#x60;file_id&#x60; is required  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


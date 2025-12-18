# MattermostClient.Net.Model.CreateScheduledPostRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ScheduledAt** | **int** | UNIX timestamp in milliseconds of the time when the scheduled post should be sent | 
**ChannelId** | **string** | The channel ID to post in | 
**Message** | **string** | The message contents, can be formatted with Markdown | 
**RootId** | **string** | The post ID to comment on | [optional] 
**FileIds** | **List&lt;string&gt;** | A list of file IDs to associate with the post. Note that posts are limited to 5 files maximum. Please use additional posts for more files. | [optional] 
**Props** | **Object** | A general JSON property bag to attach to the post | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


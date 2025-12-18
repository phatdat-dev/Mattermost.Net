# MattermostClient.Net.Model.UserThread
a thread that user is following

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | ID of the post that is this thread&#39;s root | [optional] 
**ReplyCount** | **int** | number of replies in this thread | [optional] 
**LastReplyAt** | **long** | timestamp of the last post to this thread | [optional] 
**LastViewedAt** | **long** | timestamp of the last time the user viewed this thread | [optional] 
**Participants** | [**List&lt;Post&gt;**](Post.md) | list of users participating in this thread. only includes IDs unless &#39;extended&#39; was set to &#39;true&#39; | [optional] 
**Post** | [**Post**](Post.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


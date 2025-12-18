# MattermostClient.Net.Model.UserNotifyProps

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Email** | **string** | Set to \&quot;true\&quot; to enable email notifications, \&quot;false\&quot; to disable. Defaults to \&quot;true\&quot;. | [optional] 
**Push** | **string** | Set to \&quot;all\&quot; to receive push notifications for all activity, \&quot;mention\&quot; for mentions and direct messages only, and \&quot;none\&quot; to disable. Defaults to \&quot;mention\&quot;. | [optional] 
**Desktop** | **string** | Set to \&quot;all\&quot; to receive desktop notifications for all activity, \&quot;mention\&quot; for mentions and direct messages only, and \&quot;none\&quot; to disable. Defaults to \&quot;all\&quot;. | [optional] 
**DesktopSound** | **string** | Set to \&quot;true\&quot; to enable sound on desktop notifications, \&quot;false\&quot; to disable. Defaults to \&quot;true\&quot;. | [optional] 
**MentionKeys** | **string** | A comma-separated list of words to count as mentions. Defaults to username and @username. | [optional] 
**Channel** | **string** | Set to \&quot;true\&quot; to enable channel-wide notifications (@channel, @all, etc.), \&quot;false\&quot; to disable. Defaults to \&quot;true\&quot;. | [optional] 
**FirstName** | **string** | Set to \&quot;true\&quot; to enable mentions for first name. Defaults to \&quot;true\&quot; if a first name is set, \&quot;false\&quot; otherwise. | [optional] 
**AutoResponderMessage** | **string** | The message sent to users when they are auto-responded to. Defaults to \&quot;\&quot;. | [optional] 
**PushThreads** | **string** | Set to \&quot;all\&quot; to enable mobile push notifications for followed threads and \&quot;none\&quot; to disable. Defaults to \&quot;all\&quot;. | [optional] 
**Comments** | **string** | Set to \&quot;any\&quot; to enable notifications for comments to any post you have replied to, \&quot;root\&quot; for comments on your posts, and \&quot;never\&quot; to disable. Only affects users with collapsed reply threads disabled. Defaults to \&quot;never\&quot;. | [optional] 
**DesktopThreads** | **string** | Set to \&quot;all\&quot; to enable desktop notifications for followed threads and \&quot;none\&quot; to disable. Defaults to \&quot;all\&quot;. | [optional] 
**EmailThreads** | **string** | Set to \&quot;all\&quot; to enable email notifications for followed threads and \&quot;none\&quot; to disable. Defaults to \&quot;all\&quot;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


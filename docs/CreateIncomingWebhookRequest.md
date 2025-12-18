# MattermostClient.Net.Model.CreateIncomingWebhookRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ChannelId** | **string** | The ID of a public channel or private group that receives the webhook payloads. | 
**UserId** | **string** | The ID of the owner of the webhook if different than the requester. Required for [local mode](https://docs.mattermost.com/administration/mmctl-cli-tool.html#local-mode). | [optional] 
**DisplayName** | **string** | The display name for this incoming webhook | [optional] 
**Description** | **string** | The description for this incoming webhook | [optional] 
**Username** | **string** | The username this incoming webhook will post as. | [optional] 
**IconUrl** | **string** | The profile picture this incoming webhook will use when posting. | [optional] 
**ChannelLocked** | **bool** | Whether the webhook is locked to the channel. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


# MattermostClient.Net.Model.DataRetentionPolicyWithTeamAndChannelIds

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DisplayName** | **string** | The display name for this retention policy. | [optional] 
**PostDuration** | **int** | The number of days a message will be retained before being deleted by this policy. If this value is less than 0, the policy has infinite retention (i.e. messages are never deleted).  | [optional] 
**TeamIds** | **List&lt;string&gt;** | The IDs of the teams to which this policy should be applied. | [optional] 
**ChannelIds** | **List&lt;string&gt;** | The IDs of the channels to which this policy should be applied. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


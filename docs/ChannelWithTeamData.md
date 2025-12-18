# MattermostClient.Net.Model.ChannelWithTeamData

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**CreateAt** | **long** | The time in milliseconds a channel was created | [optional] 
**UpdateAt** | **long** | The time in milliseconds a channel was last updated | [optional] 
**DeleteAt** | **long** | The time in milliseconds a channel was deleted | [optional] 
**TeamId** | **string** |  | [optional] 
**Type** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**Name** | **string** |  | [optional] 
**Header** | **string** |  | [optional] 
**Purpose** | **string** |  | [optional] 
**LastPostAt** | **long** | The time in milliseconds of the last post of a channel | [optional] 
**TotalMsgCount** | **int** |  | [optional] 
**ExtraUpdateAt** | **long** | Deprecated in Mattermost 5.0 release | [optional] 
**CreatorId** | **string** |  | [optional] 
**TeamDisplayName** | **string** | The display name of the team to which this channel belongs. | [optional] 
**TeamName** | **string** | The name of the team to which this channel belongs. | [optional] 
**TeamUpdateAt** | **int** | The time at which the team to which this channel belongs was last updated. | [optional] 
**PolicyId** | **string** | The data retention policy to which this team has been assigned. If no such policy exists, or the caller does not have the &#x60;sysconsole_read_compliance_data_retention&#x60; permission, this field will be null. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


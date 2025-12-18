# MattermostClient.Net.Model.CreatePlaybookRunFromDialogRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** |  | [optional] 
**Url** | **string** |  | [optional] 
**CallbackId** | **string** | Callback ID provided by the integration. | [optional] 
**State** | **string** | Stringified JSON with the post_id and the client_id. | [optional] 
**UserId** | **string** | ID of the user who submitted the dialog. | [optional] 
**ChannelId** | **string** | ID of the channel the user was in when submitting the dialog. | [optional] 
**TeamId** | **string** | ID of the team the user was on when submitting the dialog. | [optional] 
**Submission** | [**CreatePlaybookRunFromDialogRequestSubmission**](CreatePlaybookRunFromDialogRequestSubmission.md) |  | [optional] 
**Cancelled** | **bool** | If the dialog was cancelled. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


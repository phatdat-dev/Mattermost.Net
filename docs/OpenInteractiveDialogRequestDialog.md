# MattermostClient.Net.Model.OpenInteractiveDialogRequestDialog
Post object to create

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CallbackId** | **string** | Set an ID that will be included when the dialog is submitted | [optional] 
**Title** | **string** | Title of the dialog | 
**IntroductionText** | **string** | Markdown formatted introductory paragraph | [optional] 
**Elements** | **List&lt;Object&gt;** | Input elements, see https://docs.mattermost.com/developer/interactive-dialogs.html#elements | 
**SubmitLabel** | **string** | Label on the submit button | [optional] 
**NotifyOnCancel** | **bool** | Set true to receive payloads when user cancels a dialog | [optional] 
**State** | **string** | Set some state to be echoed back with the dialog submission | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


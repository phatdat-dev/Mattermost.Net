# MattermostClient.Net.Model.Notice

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Notice ID | [optional] 
**SysAdminOnly** | **bool** | Does this notice apply only to sysadmins | [optional] 
**TeamAdminOnly** | **bool** | Does this notice apply only to team admins | [optional] 
**Action** | **string** | Optional action to perform on action button click. (defaults to closing the notice) | [optional] 
**ActionParam** | **string** | Optional action parameter.  Example: {\&quot;action\&quot;: \&quot;url\&quot;, actionParam: \&quot;/console/some-page\&quot;} | [optional] 
**ActionText** | **string** | Optional override for the action button text (defaults to OK) | [optional] 
**Description** | **string** | Notice content. Use {{Mattermost}} instead of plain text to support white-labeling. Text supports Markdown. | [optional] 
**Image** | **string** | URL of image to display | [optional] 
**Title** | **string** | Notice title. Use {{Mattermost}} instead of plain text to support white-labeling. Text supports Markdown. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


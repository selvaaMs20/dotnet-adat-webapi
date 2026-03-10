Alter table  Master_Mapping_RiskAssertion
DROP constraint PK_Master_Mapping_RiskAssertion
Alter table  Master_Mapping_RiskAssertion
drop column Id

delete from Master_Mapping_RiskAssertion


Alter table  Master_Mapping_Risks
DROP constraint PK_Master_FS_Risks
Alter table  Master_Mapping_Risks
drop column Id

delete from Master_Mapping_Risks

delete from Master_Risk


Alter table  Master_Mapping_ItemAssertions
DROP constraint PK_Master_Mapping_ItemAssertions
Alter table  Master_Mapping_ItemAssertions
drop column Id

delete from Master_Mapping_ItemAssertions

Alter table  Engagement_Item_Assertion_Mapping
DROP constraint FK_AssertionID
delete from Master_Assertions









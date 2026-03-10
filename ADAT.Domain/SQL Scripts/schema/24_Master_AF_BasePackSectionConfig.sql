Update Master_AF_BasePackSectionConfig  set ControlRelianceFlgInclusion = 1 
where SectionCode='1021000' or SectionCode='1022000'
 
Update Master_AF_BasePackSectionConfig  set Material_UI = 0, Qual_UI = 0, InScope_UI = 0
where SectionCode='4060000'
 
Update Master_AF_BasePackSectionConfig  set InScope_UI = 0
where SectionCode='1530000' or SectionCode='1540000' or SectionCode='1550000'
 
Update Master_AF_BasePackSectionConfig  set SectionType='Document', SectionCategory='Part 2', 
ControlRelianceFlgInclusion=NULL, Ctrl_Rel_UI=NULL, RuleID=NULL, AuditInScope='True'
where SectionCode='2000000'
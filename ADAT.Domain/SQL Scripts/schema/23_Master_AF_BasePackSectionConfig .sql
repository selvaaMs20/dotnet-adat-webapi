Update Master_AF_BasePackSectionConfig 
set SectionCategory='Part 2', Inscope_UI=1, RuleID='ICFR', AuditInScope='RULE'
where SectionCode='1021000' or SectionCode='1022000'
 
Update Master_AF_BasePackSectionConfig 
set MaterialSignificanceFlgInclusion=1, QualitativeSignificanceFlgInclusion=1,ControlRelianceFlgInclusion=1
where SectionCode='1530000' or SectionCode='1540000'or SectionCode='1550000'
 
Update Master_AF_BasePackSectionConfig set Material_UI=1, Qual_UI=1, InScope_UI=1,
MaterialSignificanceFlgInclusion=1, QualitativeSignificanceFlgInclusion=1,ControlRelianceFlgInclusion=1
where SectionCode='4060000'
 
Update Master_AF_BasePackSectionConfig set InScope_UI=1
where SectionCode='1800000'or SectionCode='2000000'
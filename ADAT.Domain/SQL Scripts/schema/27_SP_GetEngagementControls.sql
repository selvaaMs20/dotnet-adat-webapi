CREATE PROCEDURE GetEngagementControls
    @EngCode NVARCHAR(50),
    @ItemId INT,
    @ItemCategory NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        engDI.CtrlId AS ControlId,
        engDI.Id AS EngDIId,
        engDI.Status AS DIStatus,
        engDI.Diattachment AS DIAttachment,
        engDI.Itattachment AS ITAttachment,
        engCtrlDetails.RiskId AS RiskId,
        engRiskDetails.IsRiskFraud AS IsRiskFraud,
        engRiskDetails.RiskDescription AS RiskDescription,
        engRisk.ItemId AS ItemId,
        engRisk.ItemName AS ItemName,
        engCtrlDetails.ControlDescription AS ControlDescription,
        engCtrlDetails.NatureControl AS NatureControl,
        engCtrlDetails.ControlFrequency AS ControlFrequency,
        engCtrlDetails.ControlOwner AS ControlOwner,
        engCtrlDetails.Itsystem AS Itsystem,
        engCtrlDetails.Attachment AS Attachment
    FROM 
       Engagement_Risks engRisk
        JOIN Engagement_RiskDetails engRiskDetails ON engRisk.EngCode = engRiskDetails.EngCode AND engRiskDetails.RiskId = engRisk.RiskId
        JOIN Engagement_Control engCtrl ON engRisk.EngCode = engCtrl.EngCode AND engCtrl.RiskId = engRisk.RiskId
        JOIN Engagement_ControlDetails engCtrlDetails ON engCtrl.ControlId = engCtrlDetails.ControlId
		JOIN Engagement_DI engDI ON engRisk.EngCode = engDI.EngCode  AND engCtrl.ControlId = engDI.CtrlId
    WHERE 
        engRisk.EngCode = @EngCode
        AND engRisk.ItemId = @ItemId
        AND LOWER(engRisk.ItemCategory) = LOWER(@ItemCategory)
		AND ISNULL(engRisk.Rommflag, 0) = 1
END;
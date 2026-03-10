using System;
using System.Collections.Generic;

namespace ADAT.Domain.DBModels;

public partial class WorkList
{
    public int Id { get; set; }

    public int OnBoardingId { get; set; }

    public int OnBoardingTypeId { get; set; }

    public string? Comments { get; set; }

    public int ApprovalStatusId { get; set; }

    public int CreatedUserId { get; set; }

    public DateTime CreatedTimeStamp { get; set; }

    public int ApprovalUserId { get; set; }

    public DateTime ApprovalTimeStamp { get; set; }

    public int? StatusId { get; set; }

    public string? CreatedUserName { get; set; }

    public string? ApprovalUserName { get; set; }

    public virtual MasterWorklistStatus? Status { get; set; }
}

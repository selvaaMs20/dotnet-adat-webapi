using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ChecklistResponseDto
    {
        public string checklistId { get; set; }
        public string? itemId { get; set; }
        public string? checklistName { get; set; }

      //  public List<ListCheckList> listCheckLists {  get; set; }    

        public bool? applicability { get; set; }

        public bool? complianceStatus { get; set; }

        public string docId { get; set; }

        /*public string? Preparers { get; set; }*/
        public List<Preparer>? preparers { get; set; }

        /*public List<string>? Reviewers { get; set; }*/
        public List<Reviewer>? reviewers { get; set; }
        /*public List<string>? EQCR { get; set; }*/

        public List<eqcr>? eqcr { get; set; }

        public List<string>? preparerSignoff { get; set; }

        public List<DateTime?>? preparerSignoffTimestamp { get; set; }
        public List<string>? reviewerSignoff { get; set; }
        public List<DateTime?>? reviewerSignoffTimestamp { get; set; }
        public List<string>? eqcrSignoff { get; set; }
        public List<DateTime?>? eqcrSignoffTimestamp { get; set; }

        /*public List<Object>? SectionName { get; set; }

        public List<Object>? SubSectionName { get; set; }*/

        /* public List<Object>? SectionDetails { get; set; }*/

        public Object? sectionDetails { get; set; }



        public string?  totalComments { get; set; }

        public string? openReviewComments { get;set; }

        public DateTime? createdTimestamp { get; set; }

        public string? createdUserId { get; set; }

        public DateTime? lastModifiedTimestamp { get; set; }

        public string? lastModifiedUserId { get; set; }

    }

    public class AllocatedUSerDetail
    {
        public string userName { get; set; }
        public string userId { get; set; }

        public string userInitials { get; set; }
    }

    public class Preparer
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
    }

    public class Reviewer
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
    }

    public class eqcr
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
    }

    public class SectionWithSubSections
    {
        public string sectionName { get; set; }
        public List<string> subSectionNames { get; set; }
    }


    public class ListCheckList
    {
        public string engCode { get; set; }
        public List <ChecklistResponseDto>checklistResponse { get; set; }
    }

    public class checkListResponseListDto
    {
        public List<SectionDetailDto> sectionDetail { get;set; }
        public string engCode { get; set; } // Add this line

        public int engId { get; set; }

    }

    public class SectionDetailDto
    {
        public string sectionName { get; set; }
        public List<SubSectionDetailDto>? subSectionDetail { get; set; }
        public string sectionCode { get;set; }
        public List<checkListDto>? checklists { get;set; }

        public List<AllocatedUSerDetail>? preparers { get; set; }

        public List<AllocatedUSerDetail>? reviewers { get; set; }

        public List<AllocatedUSerDetail>? eqcr { get; set; }

    }

    public class SubSectionDetailDto
    {
        public string subSectionname { get; set; }
        public List<SubSectionDetailDto>? subSectionDetail { get; set; }
        public string subSectionCode { get; set; }
        public List<checkListDto>? checklists { get; set; }
    }

    public class checkListDto
    {
        // REMOVE ? FROM NAME AND ID
        public string checklistId { get; set; }

        public string checklistName { get; set; }

        public bool? applicability { get; set; }

        public bool? complianceStatus { get; set; }

        public string docId { get; set; }

        public List<string>? preparerSignoff { get; set; }

        public List<DateTime?>? preparerSignoffTimestamp { get; set; }
        public List<string>? reviewerSignoff { get; set; }
        public List<DateTime?>? reviewerSignoffTimestamp { get; set; }
        public List<string>? eqcrSignoff { get; set; }
        public List<DateTime?>? eqcrSignoffTimestamp { get; set; }
        public List<string> preparerMailIds { get; set; }
        public List<string> reviewerMailIds { get; set; }



        public string? totalComments { get; set; }

        public string? openReviewComments { get; set; }

        public DateTime? createdTimestamp { get; set; }

        public string? createdUserId { get; set; }

        public DateTime? lastModifiedTimestamp { get; set; }

        public string? lastModifiedUserId { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class GetSubSectionDetailsBySectionCodeDto
    {
        public string? SubSectionCode { get; set; }
        public string? SubSectionName { get; set; }
        public string? DocumentCode { get; set; }
        public string? DocumentName { get; set; }
        public bool? PresenceInSpflg { get; set; }
        public List<SignOffUserNames> Preparers { get; set; }
        public List<SignOffUserNames> Reviewers { get; set; }
        public List<SignOffUserNames> EQCRReviewers { get; set; }
        public List<SignOffDetails> PreparerSignOffs { get; set; }
        public List<SignOffDetails> ReviewerSignOffs { get; set; }
        public List<SignOffDetails> EQCRSignOffs { get; set; }
        public int TotalComments { get; set; }
        public int OpenedComments { get; set; }
    }
    public class SignOffDetails
    {
        public string? UserInitial { get; set; }
        public string? UserName { get; set; }
        public DateTime? SignOffTimeStamp { get; set; }
        public bool? IsAccessible { get; set; }
    }
    public class SignOffUserNames
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public bool? IsAccessible { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.APIModels
{
    public class ASMWorkpaperDto
    {

        public List<SubstensiveTestingDetails>? st_TCWGCommunicateDetails { get; set; }
        public List<SubstensiveTestingDetails>? stMisstatementsDetails { get; set; }
        public List<SubstensiveTestingDetails>? stEmphasisOfMattersDetails { get; set; }
        public List<DesignAndOperativeTestingDetails>? DiAndOEControlsDetails { get; set; }
    }
    public class DesignAndOperativeTestingDetails
    {
        public string? riskId { get; set; }
        public string? riskDescription { get; set; }
        public string? fsLevelAssignedSectionDtos { get; set; }
        public string? engRiskAssertionsDtos { get; set; }
        public bool? isRiskFraud { get; set; }
        public string? upWorkpaperPath { get; set; }
        public List<ControlDetails> controlDetails { get; set; }
    }
    public class SubstensiveTestingDetails
    {
        public string? riskId { get; set; }
        public string? rommDescription { get; set; }
        public string? fsLevelAssignedSectionDtos { get; set; }
        public string? engRiskAssertionsDtos { get; set; }
        public bool? isRiskFraud { get; set; }
        public string? upWorkpaperPath { get; set; }
        public List<STDetails> stDetails { get; set; }
        public List<ControlDetails> controlDetails { get; set; }
    }
        public class STDetails
        {
            public string? procedure { get; set; }
            public string? stConclusion { get; set; }
            public string? stWorkpaperPath { get; set; }
        }
        public class ControlDetails
        {
            public string? controlId { get; set; }
            public string? controlDescription { get; set; }
            public string? controlOwner { get; set; }
            public string? isAutomated { get; set; }
            public string? frequency { get; set; }
            public string? riskAssociated { get; set; }
            public string? diConclusion { get; set; }
            public string? diWorkpaperPath { get; set; }
            public string? oeConclusion { get; set; }
            public string? oeWorkpaperPath { get; set; }
        }
    
}

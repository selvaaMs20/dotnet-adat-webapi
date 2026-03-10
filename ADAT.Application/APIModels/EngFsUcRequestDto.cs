namespace ADAT.Application.APIModels
{
    public class EngFsUcRequestDto
    {
        public int Id { get; set; }
        public int AbitemId { get; set; }

        public int ItpritemId { get; set; }

        public string ItemCategory { get; set; } = null!;

        public string RiskId { get; set; } = null!;

        public string ControId { get; set; } = null!;

        public string ControlDescription { get; set; } = null!;

        public string ControlOwner { get; set; } = null!;

        public string NatureControl { get; set; } = null!;

        public string Itsystem { get; set; } = null!;

        public string ControlFrequency { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string CreateUserId { get; set; } = null!;

        public DateTime CreateTimeStamp { get; set; }

        public string LastModifiedUserId { get; set; } = null!;

        public DateTime LastModifiedTimestamp { get; set; }

        public string LastApprovalUserId { get; set; } = null!;

        public DateTime LastApprovalTimestamp { get; set; }

        public int? RiskBranchId { get; set; }

        public List<EngFsIucRequestDto> engFsIucRequestDtos { get; set; }
    }
}

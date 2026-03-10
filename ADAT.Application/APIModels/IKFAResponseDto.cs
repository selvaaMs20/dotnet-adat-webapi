namespace ADAT.Application.APIModels
{
    public class IKFAResponseDto
    {
        public int? Id { get; set; }

        public string AppId { get; set; } = null!;

        public string AppDb { get; set; } = null!;

        public string AppDbdescription { get; set; } = null!;

        public bool? IsAutomatedControl { get; set; }

        public bool? IsAccessSecurity { get; set; }

        public bool? Itgscope { get; set; }

        public bool? AutoCalcSisGenRep { get; set; }

        public bool? IsComplex { get; set; }

        public bool? IsRelevence { get; set; }

        public string Justification { get; set; } = null!;
        public List<ClientBusinessProcessMappingDto>? BusinessProcess { get; set; }
        public List<RiskITAppModulesNames>? ModuleName { get; set; }


        public string AccountBalance { get; set; } = null!;

        public string EngCode { get; set; } = null!;

        public int UAUAppID { get; set; }

        public string CreatedUserId { get; set; } = null!;

        public DateTime CreatedTimestamp { get; set; }
        public bool? SysGenRep { get; set; }
        public string? LastModifiedUserId { get; set; }
        public DateTime? LastModifiedTimestamp { get; set; }


        public List<EngagementRiskMappedApplicationToBusinessDto>? engagementRiskMappedApplicationToBusinesses { get; set; }

    }
    public class EngagementRiskMappedApplicationToBusinessDto
    {
        public int? Id { get; set; }

        public string? ApplicationtoBusinessName { get; set; }

        public int? IkfaId { get; set; }

    }

    public class ClientBusinessProcessMappingDto
    {
        public int Id { get; set; }

        public int AuditfirmClientId { get; set; }

        public string? BusinessName { get; set; }
    }

    public class RiskITAppModulesNames
    {
        public int Id { get; set; }

        public string AppId { get; set; } = null!;

        public int AuditfirmClientId { get; set; }

        public string? ModuleName { get; set; }
    }
    public class IKFARequesteDto
    {
        public int? Id { get; set; }

        public string AppId { get; set; } = null!;

        public string AppDb { get; set; } = null!;

        public string AppDbdescription { get; set; } = null!;

        public bool? IsAutomatedControl { get; set; }

        public bool? IsAccessSecurity { get; set; }

        public bool? Itgscope { get; set; }

        public bool? AutoCalcSisGenRep { get; set; }

        public bool? IsComplex { get; set; }

        public bool? IsRelevence { get; set; }

        public string Justification { get; set; } = null!;

        public List<BusinessProcess>? BusinessProcess { get; set; }
        public List<ModuleNames>? ModuleName { get; set; }
        public string AccountBalance { get; set; } = null!;

        public string EngCode { get; set; } = null!;

        public int UauappId { get; set; }

        public string CreatedUserId { get; set; } = null!;

        public DateTime CreatedTimestamp { get; set; }
        public bool? SysGenRep { get; set; }
        public string? LastModifiedUserId { get; set; }
        public DateTime? LastModifiedTimestamp { get; set; }

        public List<MappedApplicationToBusinesses>? MappedApplicationToBusinesses { get; set; }

        public List<int> AppBusinessIdsToRemove { get; set; }
        public List<int>? BusinessNameIdsToRemove { get; set; }
        public List<int>? ModuleNameIdsToRemove { get; set; }

    }
    public class MappedApplicationToBusinesses
    {
        public int? Id { get; set; }

        public string? ApplicationtoBusinessName { get; set; }

    }

    public class BusinessProcess
    {
        public int? Id { get; set; }
        public string? BusinessName { get; set; }
    }
    public class ModuleNames
    {
        public int? Id { get; set; }
        public string? ModuleName { get; set; }
    }
}
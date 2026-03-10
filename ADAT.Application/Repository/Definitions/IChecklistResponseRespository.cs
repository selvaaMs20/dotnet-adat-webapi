using ADAT.Application.APIModels;
using ADAT.Domain.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADAT.Application.Repository.Definitions
{
    public interface IChecklistResponseRespository
    {
         public Task<APIResponseDTO<checkListResponseListDto>> ChecklistbyEngcode(string engCodeParam);
        // APIResponseDTO<ListCheckList> ChecklistbyEngcode(string EngCode);
        
    }
}

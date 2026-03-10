namespace ADAT.Application.APIModels
{
    public class MasterITSystemResponse
    {
        public List<MasterItSystemDto> MasterItSystemDtos { get; set; }
    }

    public class MasterItSystemDto
    {
        public int Id { get; set; }
        public string ITSystem { get; set; }
    }
}


namespace ADAT.Application.APIModels
{
    public class MasterControlFrequencyResponse
    {
        public List<MasterControlFrequencyDto> MasterControlFrequencyDtos { get; set; }
    }

    public class MasterControlFrequencyDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

    }
}

namespace ADAT.Application.APIModels
{
    public class Service
    {
        public int? Id { get; set; }

        public string? ServiceName { get; set; }

        public DateTime? ServiceStartDate { get; set; }

        public DateTime? ServiceRenewalDueDate { get; set; }

        public int? ServiceStatus { get; set; }
    }
}

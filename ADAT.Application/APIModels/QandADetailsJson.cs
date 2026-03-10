namespace ADAT.Application.APIModels
{
    public class EntityQuery
    {
        public string QueryId { get; set; }
        public bool Answer { get; set; }
    }

    public class NonPIEQuery
    {
        public string QueryId { get; set; }
        public bool Answer { get; set; }
    }

    public class CAROQuery
    {
        public string QueryId { get; set; }
        public bool Answer { get; set; }
    }

    public class EQCRQuery
    {
        public string QueryId { get; set; }
        public bool Answer { get; set; }
    }

    public class ICFRQuery
    {
        public string QueryId { get; set; }
        public bool Answer { get; set; }
    }

    public class QandADetailsJson
    {
        public List<EntityQuery> EntityQueries { get; set; }
        public List<NonPIEQuery> NonPIEQueries { get; set; }
        public List<CAROQuery> CAROQueries { get; set; }
        public List<ICFRQuery> ICFRQueries { get; set; }
        public List<EQCRQuery> EQCRQueries { get; set; }
    }

}

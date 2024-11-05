namespace WebAPIProject.Models.Query
{
    public class QueryClassification
    {
        public QueryType Type { get; set; }
        public bool IsMisspelled { get; set; }
        public bool IsAmbiguous { get; set; }
    }
}


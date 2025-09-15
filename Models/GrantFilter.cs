namespace OpenFinance_AuthTokenPersistenceApi.Models
{
    public class GrantFilter
    {
        public string? SubjectId { get; set; }
        public string? ClientId { get; set; }
        public string? SessionId { get; set; }
    }
}

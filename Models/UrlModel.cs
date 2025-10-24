namespace short_link_aspnet.Models
{
    public class UrlModel
    {
        public int Id { get; set; }
        public int QuantidadeCliques { get; set; } = 0;
        public string? Codigo { get; set; }
        public DateOnly DataExpiracao { get; set; }
        public string? UrlOriginal { get; set; }
        public string? UrlEncurtada { get; set; }
    }
}

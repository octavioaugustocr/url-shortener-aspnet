using short_link_aspnet.Dtos;

namespace short_link_aspnet.Models
{
    public class UrlPageViewModel
    {
        public UrlCriarDto UrlCriarDto {  get; set; }
        public List<UrlModel> Url { get; set; }
    }
}

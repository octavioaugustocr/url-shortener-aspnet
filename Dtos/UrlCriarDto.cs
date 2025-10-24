using System.ComponentModel.DataAnnotations;

namespace short_link_aspnet.Dtos
{
    public class UrlCriarDto
    {
        [Required(ErrorMessage = "Informe a URL")]
        [Url(ErrorMessage = "A URL informada é inválida!")]
        public string? UrlOriginal { get; set; }

        [Required(ErrorMessage = "Informe a data de expiração")]
        [DataType(DataType.Date, ErrorMessage = "A data informada é inválida!")]
        public DateOnly DataExpiracao { get; set; }

        public string? UrlEncurtada { get; set; }
    }
}

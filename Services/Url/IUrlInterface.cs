using short_link_aspnet.Dtos;
using short_link_aspnet.Models;

namespace short_link_aspnet.Services.Url
{
    public interface IUrlInterface
    {
        string EncurtarUrl();
        bool VerificarCodigoExistente(string codigo);
        List<UrlModel> PegarTodasUrls();
        List<UrlModel> FiltragemDecrescente(string filtro);
        UrlModel BuscarUrlPorId(int id);
        List<UrlModel> ObterUrlsPorFiltro(string descricao, string campo);
        UrlModel BuscarUrlPorCodigo(string codigo);
        void AdicionarCliqueUrl(string codigo);
        UrlModel AdicionarUrl(UrlCriarDto urlCriarDto);
        void EditarUrl(int id, DateOnly dataExpiracao);
        void ExcluirUrl(int id);
    }
}

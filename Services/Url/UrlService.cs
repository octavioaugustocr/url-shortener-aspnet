using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using short_link_aspnet.Data;
using short_link_aspnet.Dtos;
using short_link_aspnet.Models;

namespace short_link_aspnet.Services.Url
{
    public class UrlService : IUrlInterface
    {
        private readonly AppDbContext _appDbContext;

        public UrlService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public string EncurtarUrl()
        {
            var random = new Random();
            char[] chars = new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

            var codigo = "";

            while (codigo.Length != 6)
            {
                var indiceAleatorio = random.Next(0, chars.Length);
                codigo += chars[indiceAleatorio];
            }

            var urlJaExiste = VerificarCodigoExistente(codigo);
            if (urlJaExiste == true)
                return null!;

            return codigo;
        }

        public bool VerificarCodigoExistente(string codigo)
        {
            var urlCodigo = _appDbContext.Url.FirstOrDefault(c => c.Codigo == codigo);
            if (urlCodigo != null)
                return true;

            return false;
        }

        public List<UrlModel> PegarTodasUrls()
        {
            var listaUrls = _appDbContext.Url.ToList();
            return listaUrls;
        }

        public List<UrlModel> FiltragemDecrescente(string filtro)
        {
            var listaUrl = new List<UrlModel>();

            if (filtro == "id")
                listaUrl = _appDbContext.Url.OrderByDescending(c => c.Id).ToList();

            if (filtro == "clique")
                listaUrl = _appDbContext.Url.OrderByDescending(c => c.QuantidadeCliques).ToList();

            if (filtro == "dataExpiracao")
                listaUrl = _appDbContext.Url.OrderByDescending(c => c.DataExpiracao).ToList();

            return listaUrl;
        }

        public UrlModel BuscarUrlPorId(int id)
        {
            var url = _appDbContext.Url.Find(id);
            if (url == null)
                return null!;

            return url;
        }

        public List<UrlModel> ObterUrlsPorFiltro(string descricao, string campo)
        {
            var listaUrls = new List<UrlModel>();

            if (campo == null)
                return null!;

            if (campo.ToLower() == "urloriginal")
                listaUrls = _appDbContext.Url.Where(u => u.UrlOriginal!.Contains(descricao)).ToList();

            if (campo == "urlencurtada")
                listaUrls = _appDbContext.Url.Where(u => u.UrlEncurtada!.Contains(descricao)).ToList();

            if (campo == "dataExpiracao")
                listaUrls = _appDbContext.Url.AsEnumerable().Where(u => u.DataExpiracao.ToString("yyyy-MM-dd").Contains(descricao)).ToList();

            return listaUrls;
        }

        public UrlModel BuscarUrlPorCodigo(string codigo)
        {
            var url = _appDbContext.Url.FirstOrDefault(u => u.Codigo == codigo);
            if (url == null)
                return null!;

            return url;
        }

        public void AdicionarCliqueUrl(string codigo)
        {
            var url = BuscarUrlPorCodigo(codigo);
            if (url == null)
                return;

            url.QuantidadeCliques++;
            _appDbContext.Url.Update(url);
            _appDbContext.SaveChanges();
        }

        public UrlModel AdicionarUrl(UrlCriarDto urlCriarDto)
        {
            var codigo = urlCriarDto.UrlEncurtada.Substring(urlCriarDto.UrlEncurtada.Length -6);

            var url = new UrlModel
            {
                Codigo = codigo,
                DataExpiracao = urlCriarDto.DataExpiracao,
                UrlOriginal = urlCriarDto.UrlOriginal,
                UrlEncurtada = urlCriarDto.UrlEncurtada
            };

            _appDbContext.Url.Add(url);
            _appDbContext.SaveChanges();

            return url;
        }

        public void EditarUrl(int id, DateOnly dataExpiracao)
        {
            var url = BuscarUrlPorId(id);
            if (url == null)
                return;

            url.DataExpiracao = dataExpiracao;
            _appDbContext.Url.Update(url);
            _appDbContext.SaveChanges();
        }

        public void ExcluirUrl(int id)
        {
            var url = BuscarUrlPorId(id);
            _appDbContext.Url.Remove(url);
            _appDbContext.SaveChanges();
        }
    }
}

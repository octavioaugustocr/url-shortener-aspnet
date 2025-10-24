using Microsoft.AspNetCore.Mvc;
using short_link_aspnet.Dtos;
using short_link_aspnet.Models;
using short_link_aspnet.Services.Url;

namespace short_link_aspnet.Controllers
{
    public class ShortLinkController : Controller
    {
        private readonly IUrlInterface _urlInterface;

        public ShortLinkController(IUrlInterface urlInterface)
        {
            _urlInterface = urlInterface;
        }

        public IActionResult Index()
        {
            var viewModel = new UrlPageViewModel
            {
                UrlCriarDto = new UrlCriarDto(),
                Url = _urlInterface.PegarTodasUrls()
            };

            return View("Index", viewModel);
        }

        public IActionResult LimparFiltros()
        {
            var viewModel = new UrlPageViewModel
            {
                UrlCriarDto = new UrlCriarDto(),
                Url = _urlInterface.PegarTodasUrls()
            };

            return View("Index", viewModel);
        }

        [Route("ShortLink/FiltragemDecrescente/{filtro}")]
        public IActionResult FiltragemDecrescente(string filtro)
        {
            var urlsFiltradas = _urlInterface.FiltragemDecrescente(filtro);

            var viewModel = new UrlPageViewModel
            {
                UrlCriarDto = new UrlCriarDto(),
                Url = urlsFiltradas
            };

            return PartialView("_ListaUrls", urlsFiltradas);
        }

        public IActionResult OberTodasUrls()
        {
            var urls = _urlInterface.PegarTodasUrls();

            return PartialView("_ListaUrls", urls);
        }

        public IActionResult ObterUrlsPorFiltro(string descricao, string campo)
        {
            ViewBag.Descricao = descricao;
            ViewBag.Campo = campo;

            var viewModel = new UrlPageViewModel
            {
                UrlCriarDto = new UrlCriarDto(),
                Url = _urlInterface.ObterUrlsPorFiltro(descricao, campo)
            };

            return View("Index", viewModel);
        }

        [HttpGet("{codigo}")]
        public IActionResult RedirecionarParaUrlOriginal(string codigo)
        {
            var url = _urlInterface.BuscarUrlPorCodigo(codigo);
            if (url == null)
                return NotFound();

            _urlInterface.AdicionarCliqueUrl(codigo);

            return Redirect(url.UrlOriginal);
        }

        [HttpGet]
        public IActionResult ModalConfirmarExcluirUrl(int id)
        {
            var url = _urlInterface.BuscarUrlPorId(id);
            return PartialView("_ModalExcluirUrl", url);
        }

        [HttpGet]
        public IActionResult ModalEditarUrl(int id)
        {
            var url = _urlInterface.BuscarUrlPorId(id);
            return PartialView("_ModalEditarUrl", url);
        }

        public IActionResult ConfirmarExcluirUrl(int id)
        {
            _urlInterface.ExcluirUrl(id);
            return RedirectToAction("Index");
        }

        public IActionResult ConfirmarEditarUrl(UrlModel urlModel)
        {
            _urlInterface.EditarUrl(urlModel.Id, urlModel.DataExpiracao);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AdicionarUrl(UrlCriarDto urlCriarDto)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index", urlCriarDto);

            string urlEncurtada = null!;
            while (urlEncurtada == null)
                urlEncurtada = _urlInterface.EncurtarUrl();

            string urlCompleta = Url.RouteUrl(
            routeName: "shortlink", // O nome da rota que você definiu no Program.cs
            values: new { codigo = urlEncurtada }, // O parâmetro de rota
            protocol: Request.Scheme, // "http" ou "https"
            host: Request.Host.Value // "localhost:7145"
            );

            urlCriarDto.UrlEncurtada = urlCompleta;

            var result = _urlInterface.AdicionarUrl(urlCriarDto);

            return RedirectToAction("Index");
        }
    }
}
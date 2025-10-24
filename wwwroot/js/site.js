function atribuirEventosExcluir() {
    const btnExcluirUrl = document.querySelectorAll('.btn-excluir-url');
    btnExcluirUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');

            $.ajax({
                type: 'GET',
                url: "/ShortLink/ModalConfirmarExcluirUrl/" + urlId,
                success: function (result) {
                    $("#conteudoModalExcluirUrl").html(result);
                    const modal = new bootstrap.Modal(document.getElementById('modalConfirmarExcluirUrl'));
                    modal.show();
                }
            });
        });
    });
}

function atribuirEventosEditar() {
    const btnEditarUrl = document.querySelectorAll('.btn-editar-url');
    btnEditarUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');

            $.ajax({
                type: 'GET',
                url: "/ShortLink/ModalEditarUrl/" + urlId,
                success: function (result) {
                    $("#conteudoModalEditarUrl").html(result);
                    const modal = new bootstrap.Modal(document.getElementById('modalEditarUrl'));
                    modal.show();
                }
            });
        });
    });
}

function atribuirEventosCopiar() {
    const btnCopiarUrl = document.querySelectorAll('.btn-copiar-url');
    btnCopiarUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');
            var urlEncurtada = $(this).attr('url-encurtada');
            navigator.clipboard.writeText(urlEncurtada);
            const modal = new bootstrap.Modal(document.getElementById('modalCopiadoComSucesso'));
            modal.show();

            // Fecha o modal depois de 1s (1000ms)
            setTimeout(() => {
                modal.hide();
            }, 1000);
        });
    });
}

function atribuirEventosFiltrar() {
    const filtrarPorMaiorOuMenor = document.querySelectorAll('.filtrar-maior-menor');

    filtrarPorMaiorOuMenor.forEach((filtrarPorMaiorOuMenor, index) => {
        filtrarPorMaiorOuMenor.addEventListener('click', function () {
            console.log(`Ícone ${index} foi clicado`);

            var iconeAtual = filtrarPorMaiorOuMenor.className;

            var filtro = "";
            if (index == 0) {
                filtro = "id";
            } else if (index == 1) {
                filtro = "clique";
            } else if (index == 2) {
                filtro = "dataExpiracao"
            }

            switch (iconeAtual) {
                case "bi bi-caret-down filtrar-maior-menor":
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-up-fill filtrar-maior-menor"
                    break;
                case "bi bi-caret-up-fill filtrar-maior-menor":
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-down-fill filtrar-maior-menor";
                    break;
                default:
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-down filtrar-maior-menor";
                    break;
            }

            ControllerFiltro(filtro, index);
        });
    });
}

function ControllerFiltro(filtro, indexAntigo) {
    let urlAction = "/ShortLink/FiltragemDecrescente/" + filtro;
    let index = indexAntigo;

    console.log("INDEX REAL: ", indexAntigo);

    $.ajax({
        type: 'GET',
        url: urlAction,
        success: function (result) {
            $("#tabelaListaUrls").html(result);

            const filtrarPorMaiorOuMenor = document.querySelectorAll('.filtrar-maior-menor');

            let filtroEspecifico = filtrarPorMaiorOuMenor[indexAntigo];
            filtroEspecifico.className = "bi bi-caret-up-fill filtrar-maior-menor"

            atribuirEventosExcluir();
            atribuirEventosEditar();
            atribuirEventosCopiar();
            atribuirEventosFiltrar();

            console.log("Tabela atualizada com sucesso!");

            filtroEspecifico.addEventListener('click', function () {
                window.location.reload();
            });
        },
        error: function (xhr, status, error) {
            console.error("Erro ao carregar a tabela", erro);
        }
    });
}

document.addEventListener('DOMContentLoaded', function () {
    const btnExcluirUrl = document.querySelectorAll('.btn-excluir-url');
    btnExcluirUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');

            $.ajax({
                type: 'GET',
                url: "/ShortLink/ModalConfirmarExcluirUrl/" + urlId,
                success: function (result) {
                    $("#conteudoModalExcluirUrl").html(result);
                    const modal = new bootstrap.Modal(document.getElementById('modalConfirmarExcluirUrl'));
                    modal.show();
                }
            });
        });
    });
});

document.addEventListener('DOMContentLoaded', function () {
    const btnEditarUrl = document.querySelectorAll('.btn-editar-url');
    btnEditarUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');

            $.ajax({
                type: 'GET',
                url: "/ShortLink/ModalEditarUrl/" + urlId,
                success: function (result) {
                    $("#conteudoModalEditarUrl").html(result);
                    const modal = new bootstrap.Modal(document.getElementById('modalEditarUrl'));
                    modal.show();
                }
            });
        });
    });
});

document.addEventListener('DOMContentLoaded', function () {
    const btnCopiarUrl = document.querySelectorAll('.btn-copiar-url');
    btnCopiarUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');
            var urlEncurtada = $(this).attr('url-encurtada');
            navigator.clipboard.writeText(urlEncurtada);
            const modal = new bootstrap.Modal(document.getElementById('modalCopiadoComSucesso'));
            modal.show();

            // Fecha o modal depois de 1s (1000ms)
            setTimeout(() => {
                modal.hide();
            }, 1000);
        });
    });
});

document.addEventListener('DOMContentLoaded', function () {
    const btnCopiarUrl = document.querySelectorAll('.btn-copiar-url');
    btnCopiarUrl.forEach(botao => {
        botao.addEventListener('click', function () {
            var urlId = $(this).attr('url-id');
            var urlEncurtada = $(this).attr('url-encurtada');
            navigator.clipboard.writeText(urlEncurtada);
            const modal = new bootstrap.Modal(document.getElementById('modalCopiadoComSucesso'));
            modal.show();

            // Fecha o modal depois de 1s (1000ms)
            setTimeout(() => {
                modal.hide();
            }, 1000);
        });
    });
});

document.addEventListener('DOMContentLoaded', function () {
    const filtrarPorMaiorOuMenor = document.querySelectorAll('.filtrar-maior-menor');

    filtrarPorMaiorOuMenor.forEach((filtrarPorMaiorOuMenor, index) => {
        filtrarPorMaiorOuMenor.addEventListener('click', function () {
            console.log(`Ícone ${index} foi clicado`);

            var iconeAtual = filtrarPorMaiorOuMenor.className;

            var filtro = "";
            if (index == 0) {
                filtro = "id";
            } else if (index == 1) {
                filtro = "clique";
            } else if (index == 2) {
                filtro = "dataExpiracao"
            }

            switch (iconeAtual) {
                case "bi bi-caret-down filtrar-maior-menor":
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-up-fill filtrar-maior-menor"
                    break;
                case "bi bi-caret-up-fill filtrar-maior-menor":
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-down-fill filtrar-maior-menor";
                    break;
                default:
                    filtrarPorMaiorOuMenor.className = "bi bi-caret-down filtrar-maior-menor";
                    break;
            }

            ControllerFiltro(filtro, index);
        });
    });
});
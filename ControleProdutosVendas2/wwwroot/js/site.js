(() => {
    "use strict";

    const chaveTema = "studios-ti-theme";

    function obterTemaPreferido() {
        const temaSalvo = localStorage.getItem(chaveTema);

        if (temaSalvo === "light" || temaSalvo === "dark") {
            return temaSalvo;
        }

        return window.matchMedia("(prefers-color-scheme: dark)").matches
            ? "dark"
            : "light";
    }

    function atualizarBotaoTema(tema) {
        const botao = document.getElementById("theme-toggle");

        if (!botao) {
            return;
        }

        const iconeSol = botao.querySelector(
            '[data-theme-icon="sun"]'
        );

        const iconeLua = botao.querySelector(
            '[data-theme-icon="moon"]'
        );

        const texto = botao.querySelector(
            "[data-theme-text]"
        );

        const temaEscuroAtivo = tema === "dark";

        if (iconeSol) {
            iconeSol.hidden = !temaEscuroAtivo;
        }

        if (iconeLua) {
            iconeLua.hidden = temaEscuroAtivo;
        }

        const descricao = temaEscuroAtivo
            ? "Ativar tema claro"
            : "Ativar tema escuro";

        botao.setAttribute("aria-label", descricao);
        botao.setAttribute("title", descricao);

        if (texto) {
            texto.textContent = temaEscuroAtivo
                ? "Tema claro"
                : "Tema escuro";
        }
    }

    function aplicarTema(tema) {
        document.documentElement.dataset.theme = tema;
        document.documentElement.style.colorScheme = tema;

        atualizarBotaoTema(tema);
    }

    function alternarTema() {
        const temaAtual =
            document.documentElement.dataset.theme ||
            obterTemaPreferido();

        const novoTema =
            temaAtual === "dark"
                ? "light"
                : "dark";

        localStorage.setItem(chaveTema, novoTema);

        aplicarTema(novoTema);
    }

    function ocultarCarregamento() {
        const carregamento =
            document.getElementById("app-loading-screen");

        if (!carregamento) {
            return;
        }

        window.setTimeout(() => {
            carregamento.classList.add("loading-hidden");

            window.setTimeout(() => {
                carregamento.remove();
            }, 550);
        }, 700);
    }

    function inicializarInterface() {
        aplicarTema(obterTemaPreferido());
    }

    window.siteTheme = {
        toggle: alternarTema,
        apply: aplicarTema
    };

    document.addEventListener(
        "DOMContentLoaded",
        inicializarInterface
    );

    document.addEventListener(
        "enhancedload",
        inicializarInterface
    );

    if (document.readyState === "complete") {
        ocultarCarregamento();
    } else {
        window.addEventListener(
            "load",
            ocultarCarregamento,
            { once: true }
        );
    }
})();
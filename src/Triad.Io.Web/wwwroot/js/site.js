(function () {
    const LOADING_CLASS = "btn-loading";
    const translations = {
        pt: "Carregando...",
        en: "Loading...",
        es: "Cargando..."
    };

    function getLoadingText() {
        const lang = (document.documentElement.lang || "").toLowerCase();
        if (lang.startsWith("pt")) return translations.pt;
        if (lang.startsWith("es")) return translations.es;
        return translations.en;
    }

    function getSubmitButton(form, submitter) {
        if (submitter && submitter.tagName === "BUTTON") {
            return submitter;
        }

        if (submitter && submitter.tagName === "INPUT" && submitter.type === "submit") {
            return submitter;
        }

        return form.querySelector("button[type='submit'], input[type='submit']");
    }

    function applyLoading(button) {
        if (!button || button.disabled || button.dataset.noLoading === "true") {
            return;
        }

        const loadingText = button.dataset.loadingText || getLoadingText();

        if (!button.dataset.originalLabel) {
            button.dataset.originalLabel = button.tagName === "INPUT" ? button.value : button.innerHTML;
        }

        if (button.tagName === "INPUT") {
            button.value = loadingText;
        } else {
            button.innerHTML = "<span class=\"btn-loading-spinner\" aria-hidden=\"true\"></span><span>" + loadingText + "</span>";
        }

        button.classList.add(LOADING_CLASS);
        button.setAttribute("aria-busy", "true");
        button.disabled = true;
    }

    document.addEventListener("submit", function (event) {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        const button = getSubmitButton(form, event.submitter);
        applyLoading(button);
    });
})();

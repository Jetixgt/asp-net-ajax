// Общие скрипты сайта «Объява»

(function () {
    const toast = document.querySelector("#toast");
    let toastTimer;

    // короткое сообщение внизу экрана
    function showToast(text) {
        if (!toast) {
            return;
        }
        toast.textContent = text;
        toast.hidden = false;
        toast.classList.add("is-visible");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => {
            toast.classList.remove("is-visible");
            setTimeout(() => { toast.hidden = true; }, 250);
        }, 2600);
    }

    // копирование текста: Clipboard API, а если он недоступен или запрещён — через скрытое поле
    async function copyText(text) {
        if (navigator.clipboard && window.isSecureContext) {
            try {
                await navigator.clipboard.writeText(text);
                return;
            } catch {
                // браузер не дал доступ к буферу обмена, пробуем старый способ
            }
        }
        const field = document.createElement("textarea");
        field.value = text;
        field.setAttribute("readonly", "");
        field.style.position = "fixed";
        field.style.opacity = "0";
        document.body.appendChild(field);
        field.select();
        const ok = document.execCommand("copy");
        field.remove();
        if (!ok) {
            throw new Error("copy failed");
        }
    }

    // отрывные листочки: копируем телефон и «отрываем» листочек
    document.addEventListener("click", async function (event) {
        const tab = event.target.closest("button.tear-tab[data-copy]");
        if (!tab) {
            return;
        }

        const phone = tab.dataset.copy;
        try {
            await copyText(phone);
            showToast("Телефон " + phone + " скопирован");
        } catch {
            showToast("Скопировать не получилось. Телефон: " + phone);
        }

        tab.classList.add("is-torn");
        tab.disabled = true;
        tab.setAttribute("aria-hidden", "true");
    });

    // кнопка «Распечатать» на странице резюме
    document.addEventListener("click", function (event) {
        if (event.target.closest("[data-print]")) {
            window.print();
        }
    });
})();

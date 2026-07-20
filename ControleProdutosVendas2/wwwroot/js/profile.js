window.siteProfile = {
    storageKey: "controle-produtos-perfil",

    get: function () {
        try {
            const value =
                localStorage.getItem(
                    this.storageKey
                );

            if (!value) {
                return null;
            }

            return JSON.parse(value);
        } catch (error) {
            console.error(
                "Não foi possível carregar o perfil.",
                error
            );

            return null;
        }
    },

    save: function (nome, dataReferencia) {
        try {
            const profile = {
                nome: nome,
                dataReferencia: dataReferencia
            };

            localStorage.setItem(
                this.storageKey,
                JSON.stringify(profile)
            );

            return true;
        } catch (error) {
            console.error(
                "Não foi possível salvar o perfil.",
                error
            );

            return false;
        }
    },

    clear: function () {
        try {
            localStorage.removeItem(
                this.storageKey
            );
        } catch (error) {
            console.error(
                "Não foi possível remover o perfil.",
                error
            );
        }
    },

    waitForSplash: async function () {
        if (
            window.siteSplash &&
            typeof window.siteSplash.wait === "function"
        ) {
            await window.siteSplash.wait();
            return;
        }

        const start = Date.now();
        const maximumTime = 7000;

        while (
            document.getElementById("studio-splash") &&
            Date.now() - start < maximumTime
        ) {
            await new Promise(function (resolve) {
                window.setTimeout(resolve, 100);
            });
        }
    }
};
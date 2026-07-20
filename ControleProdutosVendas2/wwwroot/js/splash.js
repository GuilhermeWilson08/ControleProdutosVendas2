(function () {
    "use strict";

    let resolveSplash;
    let splashStarted = false;
    let splashFinished = false;

    const splashReady = new Promise(function (resolve) {
        resolveSplash = resolve;
    });

    function wait(milliseconds) {
        return new Promise(function (resolve) {
            window.setTimeout(resolve, milliseconds);
        });
    }

    function setStepState(steps, activeIndex) {
        steps.forEach(function (step, index) {
            step.classList.remove(
                "active",
                "completed"
            );

            if (index < activeIndex) {
                step.classList.add("completed");
            } else if (index === activeIndex) {
                step.classList.add("active");
            }
        });
    }

    async function startSplash() {
        if (splashStarted) {
            return splashReady;
        }

        splashStarted = true;

        const splash =
            document.getElementById("studio-splash");

        if (!splash) {
            splashFinished = true;
            resolveSplash();
            return splashReady;
        }

        document.documentElement.classList.add(
            "splash-active"
        );

        const statusElement =
            splash.querySelector(
                "[data-splash-status]"
            );

        const percentageElement =
            splash.querySelector(
                "[data-splash-percentage]"
            );

        const progressElement =
            splash.querySelector(
                "[data-splash-progress]"
            );

        const steps =
            Array.from(
                splash.querySelectorAll(
                    "[data-splash-step]"
                )
            );

        const phases = [
            {
                text: "Inicializando aplicação",
                percentage: 18,
                step: 0,
                duration: 600
            },
            {
                text: "Conectando recursos do sistema",
                percentage: 43,
                step: 0,
                duration: 600
            },
            {
                text: "Preparando produtos cadastrados",
                percentage: 68,
                step: 1,
                duration: 650
            },
            {
                text: "Analisando estoque e validade",
                percentage: 88,
                step: 2,
                duration: 650
            },
            {
                text: "Sistema pronto",
                percentage: 100,
                step: 3,
                duration: 450
            }
        ];

        window.requestAnimationFrame(function () {
            splash.classList.add("is-running");
        });

        for (const phase of phases) {
            if (statusElement) {
                statusElement.textContent =
                    phase.text;
            }

            if (percentageElement) {
                percentageElement.textContent =
                    phase.percentage + "%";
            }

            if (progressElement) {
                progressElement.style.width =
                    phase.percentage + "%";
            }

            if (phase.step >= steps.length) {
                steps.forEach(function (step) {
                    step.classList.remove("active");
                    step.classList.add("completed");
                });
            } else {
                setStepState(
                    steps,
                    phase.step
                );
            }

            await wait(phase.duration);
        }

        await wait(300);

        splash.classList.add("is-leaving");

        await wait(700);

        splash.remove();

        document.documentElement.classList.remove(
            "splash-active"
        );

        splashFinished = true;

        resolveSplash();

        return splashReady;
    }

    window.siteSplash = {
        start: startSplash,

        wait: function () {
            if (splashFinished) {
                return Promise.resolve();
            }

            if (!splashStarted) {
                startSplash();
            }

            return splashReady;
        }
    };

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            startSplash,
            { once: true }
        );
    } else {
        startSplash();
    }
})();
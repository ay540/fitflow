document.addEventListener("DOMContentLoaded", () => {
    const runner = document.querySelector("[data-workout-runner]");
    if (!runner) return;

    const steps = [...runner.querySelectorAll("[data-workout-step]")];
    const dots = [...runner.querySelectorAll("[data-go-step]")];
    const currentLabel = runner.querySelector("[data-runner-current]");
    let activeStep = Number.parseInt(runner.dataset.activeStep || "0", 10) || 0;
    let timerId = null;
    let remaining = 0;
    let phase = "work";

    const formatTime = seconds => {
        const safe = Math.max(0, seconds);
        const minutes = Math.floor(safe / 60).toString().padStart(2, "0");
        const rest = (safe % 60).toString().padStart(2, "0");
        return `${minutes}:${rest}`;
    };

    const currentStep = () => steps[activeStep];
    const timerElements = step => ({
        value: step.querySelector("[data-timer]"),
        phase: step.querySelector("[data-timer-phase]"),
        hint: step.querySelector("[data-timer-hint]"),
        toggle: step.querySelector("[data-timer-toggle]")
    });

    const renderTimer = () => {
        const elements = timerElements(currentStep());
        elements.value.textContent = formatTime(remaining);
        elements.phase.textContent = phase === "work" ? "Работа" : "Отдых";
        elements.toggle.textContent = timerId ? "Пауза" : "Запустить";
    };

    const resetTimer = () => {
        if (timerId) window.clearInterval(timerId);
        timerId = null;
        phase = "work";
        remaining = Number.parseInt(currentStep().dataset.workSeconds || "60", 10);
        const elements = timerElements(currentStep());
        elements.hint.textContent = "Нажми «Запустить», когда начнёшь этот блок";
        renderTimer();
    };

    const tick = () => {
        remaining -= 1;
        if (remaining <= 0) {
            if (phase === "work" && Number.parseInt(currentStep().dataset.restSeconds || "0", 10) > 0) {
                phase = "rest";
                remaining = Number.parseInt(currentStep().dataset.restSeconds, 10);
                timerElements(currentStep()).hint.textContent = "Рабочий блок закончился — восстановись";
            } else {
                window.clearInterval(timerId);
                timerId = null;
                remaining = 0;
                timerElements(currentStep()).hint.textContent = "Время вышло — отметь блок и переходи дальше";
            }
        }
        renderTimer();
    };

    const toggleTimer = () => {
        if (timerId) {
            window.clearInterval(timerId);
            timerId = null;
            timerElements(currentStep()).hint.textContent = "Таймер на паузе";
            renderTimer();
            return;
        }
        timerId = window.setInterval(tick, 1000);
        timerElements(currentStep()).hint.textContent = phase === "work" ? "Идёт рабочий блок" : "Идёт отдых";
        renderTimer();
    };

    const goToStep = index => {
        if (index < 0 || index >= steps.length) return;
        if (timerId) window.clearInterval(timerId);
        timerId = null;
        activeStep = index;
        runner.dataset.activeStep = index.toString();
        steps.forEach((step, stepIndex) => step.classList.toggle("is-current", stepIndex === activeStep));
        dots.forEach((dot, stepIndex) => dot.classList.toggle("is-current", stepIndex === activeStep));
        currentLabel.textContent = (activeStep + 1).toString();
        resetTimer();
    };

    dots.forEach(dot => dot.addEventListener("click", () => goToStep(Number.parseInt(dot.dataset.goStep, 10))));
    steps.forEach((step, index) => {
        step.querySelector("[data-timer-toggle]")?.addEventListener("click", toggleTimer);
        step.querySelector("[data-timer-reset]")?.addEventListener("click", resetTimer);
        step.querySelector("[data-prev-step]")?.addEventListener("click", () => goToStep(index - 1));
        step.querySelector("[data-next-step]")?.addEventListener("click", () => goToStep(index + 1));
    });
    goToStep(activeStep);
});

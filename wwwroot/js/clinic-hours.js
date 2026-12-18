for (const day of document.querySelectorAll("[data-clinic-day]")) {
    const closed = day.querySelector('input[type="checkbox"]');
    const [opening, closing] = day.querySelectorAll('input[type="time"]');

    const sync = () => {
        opening.disabled = closing.disabled = closed.checked;
        opening.required = closing.required = !closed.checked;
        const invalidRange = !closed.checked && opening.value && closing.value && closing.value <= opening.value;
        closing.setCustomValidity(invalidRange ? "Kapanış açılıştan sonra olmalıdır." : "");
    };

    day.addEventListener("input", sync);
    sync();
}

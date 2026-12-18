const schedule = document.querySelector("#veterinarian-schedule");
const hourRows = schedule.querySelector("[data-hour-rows]");
const addHour = schedule.querySelector("[data-add-hour]");
const hourTemplate = schedule.querySelector("[data-hour-template]");
const emptyMessage = schedule.querySelector("[data-no-hours]");

function renumberHours() {
    const rows = [...hourRows.querySelectorAll("[data-hour-row]")];
    emptyMessage.hidden = rows.length > 0;

    for (const [index, row] of rows.entries()) {
        for (const field of row.querySelectorAll("[data-hour-field]")) {
            const property = field.dataset.hourField;
            field.name = `Input.Hours[${index}].${property}`;
            field.id = `veterinarian-hour-${index}-${property}`;
            const error = row.querySelector(`[data-hour-error="${property}"]`);
            error.id = `${field.id}-error`;
            error.dataset.valmsgFor = field.name;
            field.setAttribute("aria-describedby", error.id);
        }
        for (const marker of row.querySelectorAll('input[name="__Invariant"]')) {
            const property = marker.value.split(".").at(-1);
            marker.value = `Input.Hours[${index}].${property}`;
        }
    }
}

function validateHours() {
    const ranges = [];
    for (const row of hourRows.querySelectorAll("[data-hour-row]")) {
        const day = row.querySelector('[data-hour-field="Day"]');
        const start = row.querySelector('[data-hour-field="StartsAt"]');
        const end = row.querySelector('[data-hour-field="EndsAt"]');
        start.setCustomValidity("");
        end.setCustomValidity("");

        if (!day.value || !start.value || !end.value)
            continue;
        if (end.value <= start.value) {
            end.setCustomValidity("Bitiş saati başlangıç saatinden sonra olmalıdır.");
            continue;
        }
        ranges.push({ day: day.value, start, end: end.value });
    }

    ranges.sort((left, right) => left.start.value.localeCompare(right.start.value));
    const dayEnds = new Map();
    for (const range of ranges) {
        const previousEnd = dayEnds.get(range.day) ?? "";
        if (range.start.value < previousEnd)
            range.start.setCustomValidity("Aynı günün müsaitlik aralıkları çakışamaz.");
        if (range.end > previousEnd)
            dayEnds.set(range.day, range.end);
    }
}

addHour.addEventListener("click", () => {
    const row = hourTemplate.content.firstElementChild.cloneNode(true);
    hourRows.append(row);
    renumberHours();
    row.querySelector("select").focus();
});

hourRows.addEventListener("click", event => {
    const button = event.target.closest("[data-remove-hour]");
    if (!button) return;

    const row = button.closest("[data-hour-row]");
    const nextField = (row.nextElementSibling ?? row.previousElementSibling)?.querySelector("select");
    row.remove();
    renumberHours();
    validateHours();
    (nextField ?? addHour).focus();
});

hourRows.addEventListener("input", () => {
    for (const error of hourRows.querySelectorAll("[data-hour-error]"))
        error.textContent = "";
    validateHours();
});

renumberHours();
validateHours();

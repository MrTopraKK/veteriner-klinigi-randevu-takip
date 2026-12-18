const bookingDate = document.querySelector("[data-booking-date]");
const dateInput = bookingDate.querySelector(".booking-date-input");
const calendar = bookingDate.querySelector(".booking-calendar");
const dateToggle = calendar.querySelector("summary");
const dateLabel = bookingDate.querySelector("#booking-date-label");
const dateValue = calendar.querySelector("#booking-date-value");
const dateError = bookingDate.querySelector("#booking-date-error");
const monthTitle = calendar.querySelector("[data-calendar-title]");
const monthGrid = calendar.querySelector("[data-calendar-grid]");
const previousMonth = calendar.querySelector('[data-calendar-month="-1"]');
const nextMonth = calendar.querySelector('[data-calendar-month="1"]');
const minimum = dateInput.min;
const locale = document.documentElement.lang;
const dayLabel = new Intl.DateTimeFormat(locale, {
    timeZone: "UTC", day: "numeric", month: "long", weekday: "long", year: "numeric"
});
const compactDate = new Intl.DateTimeFormat(locale, {
    timeZone: "UTC", day: "numeric", month: "long", weekday: "long"
});
const monthLabel = new Intl.DateTimeFormat(locale, { timeZone: "UTC", month: "long", year: "numeric" });

function readDate(isoDate) {
    return new Date(isoDate + "T12:00:00Z");
}

function firstOfMonth(isoDate) {
    const date = readDate(isoDate);
    date.setUTCDate(1);
    return date;
}

let displayedMonth = firstOfMonth(dateInput.value >= minimum ? dateInput.value : minimum);
const firstMonth = firstOfMonth(minimum);

function renderCalendar() {
    monthTitle.textContent = monthLabel.format(displayedMonth);
    previousMonth.disabled = displayedMonth <= firstMonth;
    nextMonth.disabled = displayedMonth.getUTCFullYear() === 9999 && displayedMonth.getUTCMonth() === 11;
    monthGrid.querySelectorAll("[data-calendar-cell]").forEach(cell => cell.remove());

    const cells = document.createDocumentFragment();
    const offset = (displayedMonth.getUTCDay() + 6) % 7;
    for (let i = 0; i < offset; i++) {
        const empty = document.createElement("span");
        empty.dataset.calendarCell = "";
        cells.append(empty);
    }

    const date = new Date(displayedMonth);
    const month = date.getUTCMonth();
    while (date.getUTCMonth() === month) {
        const isoDate = date.toISOString().slice(0, 10);
        const button = document.createElement("button");
        button.type = "button";
        button.className = "booking-calendar-day";
        button.dataset.calendarCell = "";
        button.dataset.calendarDate = isoDate;
        button.textContent = String(date.getUTCDate());
        button.disabled = isoDate < minimum;
        button.setAttribute("aria-label", dayLabel.format(date));
        button.setAttribute("aria-pressed", String(isoDate === dateInput.value));
        cells.append(button);
        date.setUTCDate(date.getUTCDate() + 1);
    }

    monthGrid.append(cells);
}

function updateDateLabel() {
    dateValue.textContent = dateInput.value ? compactDate.format(readDate(dateInput.value)) : "Tarih seçin";
    if (dateError.textContent.trim()) dateToggle.setAttribute("aria-invalid", "true");
    else dateToggle.removeAttribute("aria-invalid");
}

function focusCalendarDay() {
    const day = monthGrid.querySelector('[aria-pressed="true"]:not(:disabled)') ??
        monthGrid.querySelector("button:not(:disabled)");
    day?.focus();
}

calendar.addEventListener("toggle", () => {
    if (calendar.open) focusCalendarDay();
});

calendar.addEventListener("click", event => {
    const button = event.target.closest("button");
    if (!button) return;

    if (button.dataset.calendarDate) {
        dateInput.value = button.dataset.calendarDate;
        dateError.textContent = "";
        dateError.classList.replace("field-validation-error", "field-validation-valid");
        updateDateLabel();
        renderCalendar();
        calendar.open = false;
        dateToggle.focus();
    } else if (button.dataset.calendarMonth) {
        displayedMonth.setUTCMonth(displayedMonth.getUTCMonth() + Number(button.dataset.calendarMonth));
        renderCalendar();
        if (button.disabled) focusCalendarDay();
    }
});

calendar.addEventListener("keydown", event => {
    if (event.key !== "Escape") return;
    event.preventDefault();
    calendar.open = false;
    dateToggle.focus();
});

document.addEventListener("pointerdown", event => {
    if (!bookingDate.contains(event.target)) calendar.open = false;
});

dateLabel.addEventListener("click", event => {
    event.preventDefault();
    calendar.open = true;
    dateToggle.focus();
});

dateInput.addEventListener("invalid", event => {
    event.preventDefault();
    dateError.textContent = dateInput.validity.rangeUnderflow
        ? "Bugün veya sonraki bir gün seçin."
        : "Bir tarih seçin.";
    dateError.classList.replace("field-validation-valid", "field-validation-error");
    updateDateLabel();

    const hasService = dateInput.form.querySelector('input[name="Search.ServiceId"]:checked');
    if (hasService) {
        calendar.open = true;
        dateToggle.focus();
    }
});

renderCalendar();
updateDateLabel();
dateInput.classList.add("visually-hidden");
dateInput.setAttribute("aria-hidden", "true");
dateInput.tabIndex = -1;
calendar.hidden = false;

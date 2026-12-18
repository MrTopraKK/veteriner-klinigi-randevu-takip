const vaccinationForm = document.querySelector("#vaccination-form");
const givenDate = vaccinationForm.querySelector("[data-given-date]");
const nextDose = vaccinationForm.querySelector("[data-next-dose]");

function validateDoseDates() {
    const outOfOrder = givenDate.value && nextDose.value && nextDose.value <= givenDate.value;
    nextDose.setCustomValidity(outOfOrder ? "Sonraki doz tarihi uygulama tarihinden sonra olmalıdır." : "");
}

vaccinationForm.addEventListener("input", validateDoseDates);
validateDoseDates();

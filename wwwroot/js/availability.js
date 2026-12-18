const slotsForm = document.querySelector("#available-slots");
const selectionSummary = slotsForm.querySelector("[data-booking-selection]");

function updateSelection() {
    const selected = slotsForm.querySelector('input[name="Slot"]:checked');
    selectionSummary.textContent = selected?.dataset.selection ?? "Bir saat seçin.";
}

slotsForm.addEventListener("change", updateSelection);
updateSelection();

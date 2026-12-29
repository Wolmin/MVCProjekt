document.addEventListener("submit", e => {
    const form = e.target;
    if (!form.dataset.confirm || form.dataset.confirmed) return;
    e.preventDefault();
    const modalEl = document.getElementById("confirmModal");
    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    modalEl.querySelector(".modal-body").textContent = form.dataset.confirm;
    modalEl.querySelector("[data-confirm-ok]").onclick = () => {
        form.dataset.confirmed = "1";
        modal.hide();
        form.submit();
    };
    modal.show();
});

const serviceSelect = document.querySelector("form #ServiceId");
const slotSelect = document.querySelector("form select#TimeSlotId");
if (serviceSelect && slotSelect) {
    const noSlots = document.getElementById("noSlots");
    serviceSelect.addEventListener("change", async () => {
        slotSelect.length = 1;
        noSlots.hidden = true;
        if (!serviceSelect.value) return;
        const params = new URLSearchParams({ serviceId: serviceSelect.value, reservationId: slotSelect.dataset.reservation ?? "" });
        const slots = await (await fetch(`/api/timeslots?${params}`)).json();
        for (const s of slots) {
            slotSelect.add(new Option(`${s.start} (wolne miejsca: ${s.free})`, s.id));
        }
        noSlots.hidden = slots.length > 0;
    });
}

document.querySelectorAll("input[data-future]").forEach(input => {
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
    input.min = now.toISOString().slice(0, 16);
    input.form.addEventListener("submit", e => {
        if (new Date(input.value) > new Date()) return;
        e.preventDefault();
        input.form.querySelector(`[data-valmsg-for="${input.name}"]`).textContent = "Termin musi być w przyszłości.";
    });
});

document.querySelectorAll("textarea[data-counter]").forEach(area => {
    const counter = document.createElement("div");
    counter.className = "form-text text-end";
    const update = () => counter.textContent = `${area.value.length} / ${area.maxLength}`;
    area.after(counter);
    area.addEventListener("input", update);
    update();
});

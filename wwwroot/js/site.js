document.addEventListener("DOMContentLoaded", function () {
    // Toggle monthly stipend field based on paid/unpaid checkbox
    const isPaidCheckbox = document.getElementById("IsPaid");
    const stipendGroup = document.getElementById("stipendGroup");

    if (isPaidCheckbox && stipendGroup) {
        const toggleStipend = () => {
            stipendGroup.style.display = isPaidCheckbox.checked ? "block" : "none";
        };
        toggleStipend();
        isPaidCheckbox.addEventListener("change", toggleStipend);
    }

    // Quick skill pill insertion on Student Skills page
    document.querySelectorAll("[data-skill-quick]").forEach(btn => {
        btn.addEventListener("click", function () {
            const input = document.getElementById("SkillName");
            if (input) {
                input.value = this.getAttribute("data-skill-quick");
                input.focus();
            }
        });
    });

    // Subtle loading indicator on filter forms
    document.querySelectorAll("form[data-loading-form]").forEach(form => {
        form.addEventListener("submit", function () {
            const btn = form.querySelector("[data-loading-submit]");
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>Duke kërkuar...';
            }
        });
    });
});

document.addEventListener("DOMContentLoaded", () => {
    const currentActionButtons = document.querySelectorAll(".page-header-actions .btn");

    currentActionButtons.forEach((button) => {
        button.addEventListener("blur", () => {
            button.classList.remove("focus-visible");
        });
    });
});

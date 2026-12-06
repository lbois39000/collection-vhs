(() => {
    const form = document.getElementById("register-form");
    const email = document.getElementById("Input_Email");
    const emailError = document.getElementById("email-at-error");
    const password = document.getElementById("Input_Password");
    const confirmation = document.getElementById("Input_ConfirmPassword");
    const error = document.getElementById("password-match-error");

    if (!form || !email || !emailError || !password || !confirmation || !error) {
        return;
    }

    const updateEmail = () => {
        const missingAtSign = email.value.trim() !== "" && !email.value.includes("@");
        const message = missingAtSign ? "Email must include an @ character." : "";

        email.setCustomValidity(message);
        emailError.textContent = message;
    };

    const updatePasswordMatch = () => {
        const matches = confirmation.value === "" || password.value === confirmation.value;
        const message = matches ? "" : "Passwords must match.";

        confirmation.setCustomValidity(message);
        error.textContent = message;
    };

    email.addEventListener("input", updateEmail);
    password.addEventListener("input", updatePasswordMatch);
    confirmation.addEventListener("input", updatePasswordMatch);
    form.addEventListener("submit", (event) => {
        updateEmail();
        updatePasswordMatch();
        if (!form.checkValidity()) {
            event.preventDefault();
            form.reportValidity();
        }
    });
})();

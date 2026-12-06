function confirmDelete(button) {
    var title = button.getAttribute("data-title");
    return confirm('Czy na pewno chcesz usunąć film "' + title + '"?\nTej operacji nie można cofnąć.');
}

function showError(input, message) {
    input.classList.add("is-invalid");
    var span = input.parentElement.querySelector(".field-error");
    if (span) span.textContent = message;
}

function clearError(input) {
    input.classList.remove("is-invalid");
    var span = input.parentElement.querySelector(".field-error");
    if (span) span.textContent = "";
}

function validateMovieForm(form) {
    var valid = true;
    var title = form.querySelector("#Title");
    var duration = form.querySelector("#DurationMinutes");
    var director = form.querySelector("#Director");

    [title, duration, director].forEach(clearError);

    if (title.value.trim() === "") {
        showError(title, "Podaj tytuł filmu.");
        valid = false;
    }

    var minutes = Number(duration.value);
    if (duration.value.trim() === "" || !Number.isInteger(minutes) || minutes <= 0) {
        showError(duration, "Długość filmu musi być liczbą całkowitą większą od 0.");
        valid = false;
    } else if (minutes > 1000) {
        showError(duration, "Długość filmu nie może przekraczać 1000 minut.");
        valid = false;
    }

    if (director.value.trim() === "") {
        showError(director, "Podaj reżysera.");
        valid = false;
    }

    return valid;
}

document.addEventListener("DOMContentLoaded", function () {
    var form = document.getElementById("movie-form");
    if (form) {
        form.addEventListener("submit", function (event) {
            if (!validateMovieForm(form)) {
                event.preventDefault();
                var firstInvalid = form.querySelector(".is-invalid");
                if (firstInvalid) firstInvalid.focus();
            }
        });

        form.querySelectorAll("input.form-control").forEach(function (input) {
            input.addEventListener("input", function () { clearError(input); });
        });
    }

    var flash = document.getElementById("flash-message");
    if (flash) {
        var message = flash.getAttribute("data-message");
        setTimeout(function () { alert(message); }, 100);
    }
});

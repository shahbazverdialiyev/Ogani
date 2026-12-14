function getErrorMessage(xhr) {
    return xhr.responseJSON?.message ?? "Something went wrong. Please try again.";
}

function showMessage(message, type = "danger") {
    const $alert = $('<div class="alert site-alert" role="alert"></div>')
        .addClass("alert-" + type)
        .text(message);

    $("body").append($alert);
    setTimeout(() => $alert.fadeOut(300, () => $alert.remove()), 4000);
}
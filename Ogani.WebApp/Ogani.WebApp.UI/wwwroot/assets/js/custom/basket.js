$(document).on("click", ".add-to-basket", function (e) {
    e.preventDefault();

    $.ajax({
        url: "/Basket/Add",
        type: "POST",
        data: { productId: $(this).data("product-id"), quantity: 1 },
        success: function () {
            showMessage("Added to basket.", "success");
        },
        error: function (xhr) {
            showMessage(getErrorMessage(xhr));
        }
    });
});

function updateQuantity($input) {
    const quantity = parseInt($input.val());
    const previous = $input.data("previous");

    if (isNaN(quantity) || quantity < 1) {
        $input.val(previous);
        return;
    }
    if (quantity === previous) return;

    $.ajax({
        url: "/Basket/UpdateQuantity",
        type: "POST",
        data: { productId: $input.data("product-id"), quantity: quantity },
        success: function () {
            location.reload();
        },
        error: function (xhr) {
            showMessage(getErrorMessage(xhr));
            $input.val(previous);
        }
    });
}

$(document).on("click", ".shoping__cart__quantity .qtybtn", function () {
    const $input = $(this).siblings("input");
    if ($input.prop("disabled")) return;

    clearTimeout($input.data("timer"));
    $input.data("timer", setTimeout(function () { updateQuantity($input); }, 400));
});

$(document).on("change", ".shoping__cart__quantity input", function () {
    updateQuantity($(this));
});

$(document).on("click", ".basket-remove", function () {
    $.ajax({
        url: "/Basket/Remove",
        type: "POST",
        data: { productId: $(this).data("product-id") },
        success: function () {
            location.reload();
        },
        error: function (xhr) {
            showMessage(getErrorMessage(xhr));
        }
    });
});
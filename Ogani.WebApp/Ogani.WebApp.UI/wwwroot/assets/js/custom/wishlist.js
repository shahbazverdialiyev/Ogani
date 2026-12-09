$(document).on("click", ".wishlist-btn", function (e) {
    e.preventDefault();

    const $btn = $(this);
    if ($btn.hasClass("is-loading")) return;

    const productId = $btn.data("product-id");
    const inWishlist = $btn.hasClass("active");
    const actionName = inWishlist ? "Remove" : "Add";

    $btn.addClass("is-loading");

    $.ajax({
        url: `/Wishlist/${actionName}`,
        type: "POST",
        data: { productId: productId },
        success: function () {
            const nowActive = !inWishlist;
            $btn.toggleClass("active", nowActive);
            $btn.attr("title", nowActive ? "Remove from wishlist" : "Add back to wishlist");

            $btn.closest(".wishlist-item").toggleClass("is-removed", !nowActive);
        },
        error: function (xhr) {
            console.error("Wishlist AJAX Error:", xhr);
        },
        complete: function () {
            $btn.removeClass("is-loading");
        }
    });
});
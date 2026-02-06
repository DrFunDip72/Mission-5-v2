// jQuery-based calculator for the Tutor page.
// - validates that hours is a positive number
// - shows total in the readonly total field
// - prevents form submission when using the Calculate button
$(function () {
    const $hours = $("#hours");
    const $rate = $("#rate");
    const $total = $("#total");
    const $calculateBtn = $("#calculateBtn");
    const $hoursError = $("#hoursError");

    function parseRate() {
        // data-rate holds numeric value
        const dr = $rate.data("rate");
        return parseFloat(dr || 0);
    }

    $calculateBtn.on("click", function (e) {
        e.preventDefault();
        $hoursError.text("");
        const hoursVal = parseFloat($hours.val());
        if (!hoursVal || hoursVal <= 0) {
            $hoursError.text("Please enter a positive number of hours.");
            $total.val("");
            return;
        }

        const rateVal = parseRate();
        const total = hoursVal * rateVal;
        // format as currency (basic)
        $total.val("$" + total.toFixed(2));
    });

    // Optional: prevent non-positive on blur and show message
    $hours.on("blur", function () {
        const v = parseFloat($(this).val());
        if (!v || v <= 0) {
            $hoursError.text("Enter a positive number of hours.");
        } else {
            $hoursError.text("");
        }
    });
});

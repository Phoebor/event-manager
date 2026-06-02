// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Localize UTC timestamps to the browser's time zone and locale.
// Server renders <time class="js-local-datetime" datetime="...Z"> with an ISO-8601 UTC value;
// here we convert it to a human-readable string in the visitor's local time zone.
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("time.js-local-datetime").forEach(function (el) {
        var utc = el.getAttribute("datetime");
        if (!utc) {
            return;
        }
        var date = new Date(utc);
        if (isNaN(date)) {
            return;
        }
        el.textContent = date.toLocaleString();
    });
});

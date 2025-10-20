// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {
    // Yetenek barlarını doldur
    $('.bar_group_bar').each(function () {
        var value = $(this).attr('value');
        if (value) {
            // Value'ya göre genişlik
            $(this).find('::after').width = value + '%'; // CSS desteklemiyor ama ileride JS ile genişleteceğiz
            $(this).animate({ width: value + '%' }, 1000);
        }
    });
});

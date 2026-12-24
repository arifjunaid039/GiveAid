// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.querySelectorAll('.amount-options button').forEach(function (button) {
    button.addEventListener('click', function () {
        document.querySelectorAll('.amount-options button').forEach(function (item) { item.classList.remove('active'); });
        button.classList.add('active');
        var amount = button.dataset.amount;
        var custom = document.getElementById('customAmount');
        if (custom) custom.value = amount;
        var summary = document.getElementById('summaryAmount');
        if (summary) summary.textContent = '$' + amount;
    });
});

var customAmount = document.getElementById('customAmount');
if (customAmount) customAmount.addEventListener('input', function () {
    var summary = document.getElementById('summaryAmount');
    if (summary) summary.textContent = '$' + (customAmount.value || '0');
});
var cause = document.getElementById('cause');
if (cause) cause.addEventListener('change', function () {
    var summary = document.getElementById('summaryCause');
    if (summary) summary.textContent = cause.value;
});
var frequency = document.getElementById('frequency');
if (frequency) frequency.addEventListener('change', function () {
    var summary = document.getElementById('summaryFrequency');
    if (summary) summary.textContent = frequency.value;
});

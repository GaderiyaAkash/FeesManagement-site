$(document).ready(function() {
    // Toggle sidebar
    $("#menu-toggle").click(function(e) {
        e.preventDefault();
        $("#wrapper").toggleClass("toggled");
    });

    // Auto-hide alerts after 5 seconds
    setTimeout(function() {
        $(".alert").fadeOut("slow");
    }, 5000);

    // Confirm delete actions
    $(".btn-danger").click(function(e) {
        if ($(this).attr("href") && $(this).attr("href").includes("Delete")) {
            if (!confirm("Are you sure you want to delete this item? This action cannot be undone.")) {
                e.preventDefault();
            }
        }
    });

    // Format currency inputs
    $(".currency-input").on("input", function() {
        var value = $(this).val();
        if (value && !isNaN(value)) {
            // Keep as number for input, format will be handled in display
        }
    });

    // Date picker initialization
    if ($(".date-picker").length) {
        $(".date-picker").datepicker({
            format: "dd-mm-yyyy",
            autoclose: true,
            todayHighlight: true
        });
    }

    // Initialize tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function(tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Initialize popovers
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    var popoverList = popoverTriggerList.map(function(popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
});

// Utility function to format currency
function formatCurrency(amount) {
    return "₹" + parseFloat(amount).toLocaleString("en-IN", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

// Utility function to format date
function formatDate(date) {
    var d = new Date(date);
    var day = d.getDate().toString().padStart(2, "0");
    var month = (d.getMonth() + 1).toString().padStart(2, "0");
    var year = d.getFullYear();
    return day + "-" + month + "-" + year;
}

// Show loading spinner
function showLoading() {
    var html = '<div class="text-center py-5"><div class="spinner mx-auto"></div><p class="mt-3">Loading...</p></div>';
    return html;
}

// AJAX error handler
function handleAjaxError(xhr, status, error) {
    console.error("AJAX Error:", error);
    alert("An error occurred. Please try again.");
}

// Print receipt
function printReceipt() {
    window.print();
}

// Download file
function downloadFile(url, filename) {
    var link = document.createElement("a");
    link.href = url;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

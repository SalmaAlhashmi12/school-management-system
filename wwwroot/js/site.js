// Site-wide JavaScript functionality

// Auto-hide alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function() {
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function(alert) {
        setTimeout(function() {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 5000);
    });
});

// Confirm delete actions
function confirmDelete(message) {
    return confirm(message || 'Are you sure you want to delete this item?');
}

// Form validation helpers
function validateEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

// Quiz timer utilities
function formatTime(seconds) {
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = seconds % 60;
    return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`;
}

// Attendance marking helpers
function markAllPresent() {
    const presentRadios = document.querySelectorAll('input[type="radio"][value="Present"]');
    presentRadios.forEach(radio => radio.checked = true);
}

function markAllAbsent() {
    const absentRadios = document.querySelectorAll('input[type="radio"][value="Absent"]');
    absentRadios.forEach(radio => radio.checked = true);
}
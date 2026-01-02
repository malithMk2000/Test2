$(document).ready(function () {

    // OPTIONAL: Load dashboard stats via AJAX
    $.ajax({
        url: '/Admin/GetDashboardStats',
        type: 'GET',
        success: function (res) {
            $('#totalEmployees').text(res.totalEmployees);
            $('#pendingRequests').text(res.pendingRequests);
            $('#todayAttendance').text(res.todayAttendance);
        }
    });

});
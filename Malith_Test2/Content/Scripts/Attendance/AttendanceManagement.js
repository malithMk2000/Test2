$(document).ready(function () {
    let currentPage = 1, totalPages = 1;
    const saveAttendanceUrl = $('#saveAttendanceUrl').val();
    const getAttendanceUrl = $('#getAttendanceUrl').val();
    const getEmployeesUrl = $('#getEmployeesUrl').val();

    function resetForm() {
        $('#attendanceId').val(0);
        $('#attendanceForm')[0].reset();
        $('.error-message').text('');
    }

    function resetForm() {
        $('#attendanceId').val(0);
        $('#attendanceForm')[0].reset();
        $('.error-message').text('');

        // Restore Save button
        $('#btnSaveAttendance').text('Save')
            .removeClass('btn-warning')
            .addClass('btn-primary');
    }


    $('#resetForm').click(resetForm);

    $('#btnSaveAttendance').click(function () {
        $('.error-message').text('');
        let isValid = true;

        if ($('#employeeName').val() === '') { $('#employeeNameError').text('Employee is required'); isValid = false; }
        if ($('#attendanceDate').val() === '') { $('#attendanceDateError').text('Date is required'); isValid = false; }
        if ($('#inTime').val() === '') { $('#inTimeError').text('In time is required'); isValid = false; }
        if ($('#outTime').val() === '') { $('#outTimeError').text('Out time is required'); isValid = false; }
        if (!isValid) return;

        $.ajax({
            url: saveAttendanceUrl,
            type: 'POST',
            data: {
                AttendanceId: $('#attendanceId').val(),
                EmployeeId: $('#employeeName').val(),
                Date: $('#attendanceDate').val(),
                InTime: $('#inTime').val(),
                OutTime: $('#outTime').val()
            },
            success: function (res) {
                if (res.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: res.message,
                        confirmButtonText: 'OK'
                    }).then(() => {
                        resetForm();
                        loadAttendance();
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Failed',
                        text: res.message
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Something went wrong while saving attendance.'
                });
            }

        });
    });

    function loadAttendance() {
        $.ajax({
            url: getAttendanceUrl,
            type: 'GET',
            data: {
                page: currentPage,
                pageSize: $('#pageSize').val(),
                employeeId: $('#filterEmployee').val(),
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val()
            },

            success: function (res) {
                let tbody = $('#attendanceTable tbody');
                tbody.empty();
                totalPages = res.totalPages || 1;

                if (!res.data || res.data.length === 0) {
                    $('#attendanceTable tbody').html(`<tr><td colspan="6" class="text-center text-muted py-3">No Attendance Found</td></tr>`);
                    $('#pagination').hide(); return;
                }

                $('#attendanceTable').show();
                $('#pagination').show();
                $('#noDataMessage').hide();

                $.each(res.data, function (i, r) {
                    tbody.append(`<tr class="attendance-row"
                        data-id="${r.AttendanceId}"
                        data-employeeid="${r.EmployeeId}"
                        data-date="${r.Date}"
                        data-intime="${r.InTime}"
                        data-outtime="${r.OutTime}"
                        data-earlyot="${r.EarlyOT}"
                        data-normalot="${r.NormalOT}">
                        <td>${((currentPage - 1) * $('#pageSize').val()) + i + 1}</td>
                        <td>${r.EmployeeName}</td>
                        <td>${r.Date}</td>
                        <td>${r.InTime}</td>
                        <td>${r.OutTime}</td>
                        <td>${r.EarlyOT}</td>
                        <td>${r.NormalOT}</td>
                        <td>
                            <button class="btn btn-sm btn-danger ms-1 btn-delete" data-id="${r.AttendanceId}">Delete</button>
                        </td>
                    </tr>`);


                });

                renderPagination();
            }
        });
    }

    function renderPagination() {
        let html = '';
        for (let i = 1; i <= totalPages; i++) {
            html += `<li class="page-item ${i === currentPage ? 'active' : ''}">
                                    <a class="page-link page-num" href="#" data-page="${i}">${i}</a>
                                 </li>`;
        }
        $('#pageNumbers').html(html);
    }

    $(document).on('click', '.page-num', function (e) {
        e.preventDefault(); currentPage = $(this).data('page'); loadAttendance();
    });

    $('#btnFilter').click(function () {
        currentPage = 1;
        loadAttendance();
    });

    $('#btnClearFilter').click(function () {
        $('#filterEmployee').val('');
        $('#fromDate').val('');
        $('#toDate').val('');
        currentPage = 1;
        loadAttendance();
    });

    $('#pageSize').change(function () {
        currentPage = 1;
        loadAttendance();
    });

    const deleteAttendanceUrl = $('#deleteAttendanceUrl').val();

    $(document).on('click', '.btn-delete', function () {
        let attendanceId = $(this).data('id');
        Swal.fire({
            title: 'Are you sure?',
            text: 'This attendance record will be deleted',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Yes, Delete'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: deleteAttendanceUrl,
                    type: 'POST',
                    data: { attendanceId: attendanceId },
                    success: function (res) {
                        if (res.success) {
                            Swal.fire('Deleted!', res.message, 'success');
                            loadAttendance();
                        } else {
                            Swal.fire('Error', res.message, 'error');
                        }
                    },
                    error: function () {
                        Swal.fire('Error', 'Something went wrong', 'error');
                    }
                });
            }
        });
    });

    $(document).on('dblclick', '.attendance-row', function () {

        $('#attendanceId').val($(this).data('id'));
        $('#employeeName').val($(this).data('employeeid'));
        $('#attendanceDate').val($(this).data('date'));
        $('#inTime').val($(this).data('intime'));
        $('#outTime').val($(this).data('outtime'));

        // Change button to Update
        $('#btnSaveAttendance').text('Update').removeClass('btn-primary').addClass('btn-warning');
    });



    // Load employees for select filters
    function loadEmployees() {
        $.ajax({
            url: getEmployeesUrl,
            type: 'GET',
            success: function (res) {
                let select = $('#employeeName'); let filterSelect = $('#filterEmployee');
                select.empty(); filterSelect.empty();
                select.append('<option value="">Select Employee</option>');
                filterSelect.append('<option value="">All Employees</option>');

                $.each(res, function (i, e) {
                    select.append(`<option value="${e.EmployeeId}">${e.EmployeeCode} - ${e.Name}</option>`);
                    filterSelect.append(`<option value="${e.EmployeeId}">${e.EmployeeCode} - ${e.Name}</option>`);
                });


            }
        });
    }

    loadEmployees();
    loadAttendance();
});
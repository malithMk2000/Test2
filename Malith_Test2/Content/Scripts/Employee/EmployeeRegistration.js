$(document).ready(function () {

    const getNextCodeUrl = $('#getNextEmployeeCodeUrl').val();
    const registerUrl = $('#registerEmployeeUrl').val();

    // Load Employee Code
    const isEdit = $('#isEdit').val() === 'true';

    if (!isEdit) {
        // Only load next code for new employees
        $.get(getNextCodeUrl, function (res) {
            if (res.success) {
                $('#employeeCode').val(res.code);
            }
        });
    } else {
        $('#btnRegister').text('Update');
        // Keep EmployeeCode readonly for existing employee
        $('#employeeCode').prop('readonly', true);
        $('#toggleEmployeeCode').prop('checked', false);
    }

    // Prevent leading spaces
    $('.no-leading-space').on('keydown', function (e) {
        if (e.which === 32 && this.selectionStart === 0) {
            e.preventDefault();
        }
    });

    // Toggle Employee Code edit
    $('#toggleEmployeeCode').change(function () {
        if (!isEdit) {
            if (this.checked) {
                $('#employeeCode').prop('readonly', false).focus();
            } else {
                $('#employeeCode').prop('readonly', true);
                $.get(getNextCodeUrl, function (res) {
                    if (res.success) {
                        $('#employeeCode').val(res.code);
                    }
                });
            }
        }
    });

    // Register
    $('#btnRegister').click(function () {

        $('.error-message').text('');
        let isValid = true;

        if (!$('#employeeCode').val()) {
            $('#employeeCodeError').text('Employee Code is required');
            isValid = false;
        }

        if (!$('#name').val()) {
            $('#nameError').text('Name is required');
            isValid = false;
        }

        if (!$('#designationId').val()) {
            $('#designationError').text('Designation is required');
            isValid = false;
        }

        if (!$('#departmentId').val()) {
            $('#departmentError').text('Department is required');
            isValid = false;
        }

        if (!$('#email').val()) {
            $('#emailError').text('Email is required');
            isValid = false;
        }

        if (!$('#otRate').val() || $('#otRate').val() <= 0) {
            $('#otRateError').text('OT Rate must be greater than 0');
            isValid = false;
        }

        if (!$('#statusId').val()) {
            $('#statusError').text('Status is required');
            isValid = false;
        }

        if (!isValid) return;

        $.post(registerUrl, {
            EmployeeCode: $('#employeeCode').val(),
            Name: $('#name').val(),
            DesignationId: $('#designationId').val(),
            DepartmentId: $('#departmentId').val(),
            Email: $('#email').val(),
            OTRate: $('#otRate').val(),
            StatusId: $('#statusId').val()
        }, function (res) {
            if (res.success) {
                Swal.fire('Success', res.message, 'success')
                    .then(() => location.reload());
            } else {
                Swal.fire('Error', res.message, 'error');
            }
        });
    });
});

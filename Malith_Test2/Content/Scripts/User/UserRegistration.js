$(document).ready(function () {

    const getEmployeesUrl = $('#getEmployeesUrl').val();
    const registerUserUrl = $('#registerUserUrl').val();
    const updateUserUrl = $('#updateUserUrl').val();
    const userId = $('#userId').val();
    const isEditMode = userId && userId !== '';


    // Prevent leading spaces
    $('.no-leading-space').on('keydown', function (e) {
        if (e.which === 32 && this.selectionStart === 0) e.preventDefault();
    });

    $('.no-leading-space').on('paste', function (e) {
        var pastedData = e.originalEvent.clipboardData.getData('text');
        if (pastedData.charAt(0) === ' ') {
            e.preventDefault();
            $(this).val(pastedData.trim());
        }
    });

    // Load employees into dropdown
    function loadEmployees(selectedEmployeeId) {
        $.ajax({
            url: getEmployeesUrl,
            type: 'GET',
            success: function (res) {
                let select = $('#employeeSelect');
                select.empty();
                select.append('<option value="">Select Employee</option>');

                $.each(res, function (i, e) {
                    select.append(
                        `<option value="${e.EmployeeId}">
                        ${e.EmployeeCode} - ${e.Name}
                     </option>`
                    );
                });

                if (selectedEmployeeId) {
                    select.val(selectedEmployeeId); // ✅ SET AFTER LOAD
                }
            }
        });
    }


    loadEmployees($('#employeeSelect').data('selected'));

    if (isEditMode) {
        $('#employeeSelect').prop('disabled', true);
    }



    // Register user
    $('#btnRegisterUser').click(function () {

        $('.error-message').text('');

        let isValid = true;

        let employeeId = $('#employeeSelect').val();
        let username = $('#username').val().trim();
        let password = $('#password').val().trim();
        let confirmPassword = $('#confirmPassword').val().trim();
        let statusId = $('#statusId').val();

        if (employeeId === '') {
            $('#employeeSelectError').text('Please select an employee');
            isValid = false;
        }

        if (username === '') {
            $('#usernameError').text('Username is required');
            isValid = false;
        }

        if (!isEditMode && password === '') {
            $('#passwordError').text('Password is required');
            isValid = false;
        }

        if (password !== confirmPassword) {
            $('#confirmPasswordError').text('Passwords do not match');
            isValid = false;
        }


        if (!isEditMode && confirmPassword === '') {
            $('#confirmPasswordError').text('Confirm password is required');
            isValid = false;
        }

        if (!isValid) return;

        $.ajax({
            url: isEditMode ? updateUserUrl : registerUserUrl,
            type: 'POST',
            data: {
                userId: userId,
                employeeId: employeeId,
                username: username,
                password: password === '' ? null : password,
                statusId: statusId
            },
            success: function (res) {
                if (res.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: res.message
                    }).then(() => {
                        window.location.href = '/User/UserList';
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: res.message
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'An error occurred. Please try again.'
                });
            }
        });

    });

});

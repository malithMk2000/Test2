$('#loginForm').submit(function (e) {
    e.preventDefault();
    $('.error-text').text('');

    var username = $('#Username').val().trim();
    var password = $('#Password').val().trim();
    var isValid = true;

    if (!username) { $('#errUsername').text('Username is required'); isValid = false; }
    if (!password) { $('#errPassword').text('Password is required'); isValid = false; }
    if (!isValid) return;

    var loginUrl = $('#loginUrl').val();
    var dashboardUrl = $('#dashboardUrl').val();


    $.ajax({
        url: loginUrl,
        type: 'POST',
        data: { username: username, password: password },
        success: function (res) {
            if (res.success) {
                window.location.href = res.redirectUrl;
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Login Failed',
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
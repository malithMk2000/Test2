$(document).ready(function () {

    const saveUrl = $('#saveOTRateUrl').val();
    const getUrl = $('#getOTRatesUrl').val();
    const getByIdUrl = $('#getOTRateByIdUrl').val();
    const deleteUrl = $('#deleteOTRateUrl').val();
    // Reset form
    function resetForm() {
        $('#otRateId').val(0);
        $('#otRateForm')[0].reset();
        $('.error-message').text('');
        $('#otRateMessage').hide();
    }

    $('#btnResetOTRate').click(resetForm);

    // Save OT Rate
    $('#btnSaveOTRate').click(function () {

        $('.error-message').text('');
        $('#otRateMessage').hide();

        let isValid = true;

        if ($('#otType').val().trim() === '') {
            $('#otTypeError').text('OT Type is required');
            isValid = false;
        }

        if ($('#hourlyRate').val().trim() === '') {
            $('#hourlyRateError').text('Hourly rate is required');
            isValid = false;
        }

        if (!isValid) return;

        $.ajax({
            url: saveUrl,
            type: 'POST',
            data: {
                Id: $('#otRateId').val(),
                OTType: $('#otType').val(),
                HourlyRate: $('#hourlyRate').val()
            },
            success: function (res) {
                if (res.success) {
                    $('#otRateMessage').addClass('alert-success')
                        .removeClass('alert-danger')
                        .text(res.message).show();
                    resetForm();
                    loadOTRates();
                } else {
                    $('#otRateMessage').addClass('alert-danger')
                        .removeClass('alert-success')
                        .text(res.message).show();
                }
            }
        });
    });

    // Load OT Rates
    function loadOTRates() {
        $.ajax({
            url: getUrl,
            type: 'GET',
            success: function (res) {
                let tbody = $('#otRateTable tbody');
                tbody.empty();

                if (!res.data || res.data.length === 0) {
                    $('#noOTRates').show();
                    return;
                }

                $('#noOTRates').hide();

                $.each(res.data, function (i, r) {
                    tbody.append(`
                                    <tr>
                                        <td>${i + 1}</td>
                                        <td>${r.OTType}</td>
                                        <td>${r.HourlyRate}</td>
                                        <td>
                                            <button class="btn btn-sm btn-warning editOTRate" data-id="${r.Id}">Edit</button>
                                            <button class="btn btn-sm btn-danger deleteOTRate ms-1" data-id="${r.Id}">Delete</button>
                                        </td>
                                    </tr>
                                `);
                });
            }
        });
    }

    // Edit OT Rate
    $(document).on('click', '.editOTRate', function () {
        const id = $(this).data('id');
        $.get(getByIdUrl, { id: id }, function (res) {
            if (res.success) {
                $('#otRateId').val(res.data.Id);
                $('#otType').val(res.data.OTType);
                $('#hourlyRate').val(res.data.HourlyRate);
            }
        });
    });

    // Delete OT Rate
    $(document).on('click', '.deleteOTRate', function () {
        const id = $(this).data('id');
        if (!confirm('Are you sure you want to delete this OT rate?')) return;

        $.post(deleteUrl, { id: id }, function (res) {
            if (res.success) {
                loadOTRates();
            } else {
                alert(res.message);
            }
        });
    });

    loadOTRates();
});
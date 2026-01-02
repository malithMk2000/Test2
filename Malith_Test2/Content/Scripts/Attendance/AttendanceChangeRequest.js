$(document).ready(function () {

    let requestPage = 1;
    let requestTotalPages = 1;
    let pageSize = parseInt($('#pageSize').val()) || 10;

    const submitChangeRequestUrl = $('#submitChangeRequestUrl').val();
    const getMyChangeRequestsUrl = $('#getMyChangeRequestsUrl').val();

    function resetForm() {
        $('#requestId').val(0);
        $('#attendanceChangeForm')[0].reset();
        $('.error-message').text('');
    }

    // Load query params for editing
    const params = new URLSearchParams(window.location.search);
    const attendanceId = params.get('attendanceId');
    const date = params.get('date');
    const inTime = params.get('inTime');
    const outTime = params.get('outTime');

    if (attendanceId) {
        $('#requestId').val(attendanceId);
        $('#requestDate').val(date);
        $('#requestInTime').val(inTime);
        $('#requestOutTime').val(outTime);
    }

    $('#btnResetRequest').click(resetForm);

    // Filter & Clear buttons
    $('#btnFilterRequests').click(() => { requestPage = 1; loadRequests(); });
    $('#btnClearRequests').click(() => {
        $('#filterStatus').val('');
        $('#filterDate').val('');
        requestPage = 1;
        loadRequests();
    });

    // Page size change
    $('#pageSize').change(function () {
        pageSize = parseInt($(this).val());
        requestPage = 1;
        loadRequests();
    });

    // Submit request
    $('#btnSubmitRequest').click(function () {
        $('.error-message').text('');
        let isValid = true;

        if (!$('#requestDate').val()) { $('#requestDateError').text('Date is required'); isValid = false; }
        if (!$('#requestInTime').val()) { $('#requestInTimeError').text('In Time is required'); isValid = false; }
        if (!$('#requestOutTime').val()) { $('#requestOutTimeError').text('Out Time is required'); isValid = false; }
        if ($('#requestReason').val().trim() === '') { $('#requestReasonError').text('Reason is required'); isValid = false; }

        if (!isValid) return;

        $.ajax({
            url: submitChangeRequestUrl,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                Id: $('#requestId').val(),
                Date: $('#requestDate').val(),
                InTime: $('#requestInTime').val(),
                OutTime: $('#requestOutTime').val(),
                RealInTime: $('#realInTime').val() || "00:00",
                RealOutTime: $('#realOutTime').val() || "00:00",
                Reason: $('#requestReason').val()
            }),
            success: function (res) {
                if (res.success) {
                    Swal.fire({ icon: 'success', title: 'Success', text: res.message, timer: 2000, showConfirmButton: false });
                    resetForm();
                    loadRequests();
                } else {
                    Swal.fire({ icon: 'error', title: 'Error', text: res.message });
                }
            },
            error: function () {
                Swal.fire({ icon: 'error', title: 'Error', text: 'An unexpected error occurred.' });
            }
        });
    });

    // Load requests
    function loadRequests() {
        $.ajax({
            url: getMyChangeRequestsUrl,
            type: 'GET',
            data: {
                page: requestPage,
                pageSize: pageSize,
                status: $('#filterStatus').val(),
                date: $('#filterDate').val()
            },
            success: function (res) {
                let tbody = $('#requestTable tbody');
                tbody.empty();
                requestTotalPages = res.totalPages || 1;

                if (!res.data || res.data.length === 0) {
                    $('#requestTable').hide();
                    $('#noRequestData').show();
                    return;
                }

                $('#requestTable').show();
                $('#noRequestData').hide();

                $.each(res.data, function (i, r) {
                    tbody.append(`
                        <tr class="text-center">
                            <td>${((requestPage - 1) * pageSize) + i + 1}</td>
                            <td>${r.Date}</td>
                            <td>${r.InTime}</td>
                            <td>${r.OutTime}</td>
                            <td>${r.Reason}</td>
                            <td>${r.Status}</td>
                            <td>${r.ReasonForReject || ''}</td>
                        </tr>
                    `);
                });
            },
            error: function () {
                Swal.fire({ icon: 'error', title: 'Error', text: 'Failed to load requests.' });
            }
        });
    }

    $('#filterStatus, #filterDate').change(function () { requestPage = 1; loadRequests(); });

    loadRequests();
});

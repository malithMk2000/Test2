$(document).ready(function () {

    const saveShiftUrl = $('#saveShiftUrl').val();
    const getShiftsUrl = $('#getShiftsUrl').val();
    const getShiftByIdUrl = $('#getShiftByIdUrl').val();
    const deleteShiftUrl = $('#deleteShiftUrl').val();


    function resetShiftForm() {
        $('#shiftId').val(0);
        $('#shiftForm')[0].reset();
        $('.error-message').text('');
        $('#shiftMessage').hide();
    }

    $('#btnResetShift').click(resetShiftForm);

    // FILTER button
    $('#btnFilterShift').click(function () {
        loadShifts();
    });

    // CLEAR button
    $('#btnClearFilterShift').click(function () {
        $('#filterShiftName').val('');
        $('#filterShiftStartTime').val('');
        loadShifts();
    });


    $('#btnSaveShift').click(function () {
        $('.error-message').text('');
        $('#shiftMessage').hide();

        let isValid = true;
        if ($('#shiftName').val().trim() === '') { $('#shiftNameError').text('Shift Name is required'); isValid = false; }
        if ($('#shiftStartTime').val() === '') { $('#shiftStartTimeError').text('Start Time is required'); isValid = false; }
        if ($('#shiftEndTime').val() === '') { $('#shiftEndTimeError').text('End Time is required'); isValid = false; }

        if (!isValid) return;

        $.ajax({
            url: saveShiftUrl,
            type: 'POST',
            data: {
                Id: $('#shiftId').val(),
                Name: $('#shiftName').val(),
                StartTime: $('#shiftStartTime').val(),
                EndTime: $('#shiftEndTime').val(),
                Description: $('#shiftDescription').val()
            },
            success: function (res) {
                if (res.success) {
                    $('#shiftMessage').addClass('alert-success').removeClass('alert-danger').text(res.message).show();
                    resetShiftForm();
                    loadShifts();
                } else {
                    $('#shiftMessage').addClass('alert-danger').removeClass('alert-success').text(res.message).show();
                }
            }
        });
    });

    function loadShifts() {
        $.ajax({
            url: getShiftsUrl,
            type: 'GET',
            data: {
                name: $('#filterShiftName').val(),
                startTime: $('#filterShiftStartTime').val()
            },
            success: function (res) {
                let tbody = $('#shiftTable tbody');
                tbody.empty();

                if (!res.data || res.data.length === 0) {
                    $('#shiftTable').hide();
                    $('#noShiftData').show();
                    return;
                }

                $('#shiftTable').show();
                $('#noShiftData').hide();

                $.each(res.data, function (i, s) {
                    tbody.append(`
                                <tr class="text-center">
                                    <td>${i + 1}</td>
                                    <td>${s.Name}</td>
                                    <td>${s.StartTime}</td>
                                    <td>${s.EndTime}</td>
                                    <td>${s.Description}</td>
                                    <td>
                                        <button class="btn btn-sm btn-warning editShift" data-id="${s.Id}">Edit</button>
                                        <button class="btn btn-sm btn-danger ms-1 deleteShift" data-id="${s.Id}">Delete</button>
                                    </td>
                                </tr>
                            `);
                });
            }
        });
    }

    $('#filterShiftName, #filterShiftStartTime').on('input change', function () {
        loadShifts();
    });

    $(document).on('click', '.editShift', function () {
        let id = $(this).data('id');
        $.ajax({
            url: getShiftByIdUrl,
            type: 'GET',
            data: { id: id },
            success: function (res) {
                if (res.success) {
                    let s = res.data;
                    $('#shiftId').val(s.Id);
                    $('#shiftName').val(s.Name);
                    $('#shiftStartTime').val(s.StartTime);
                    $('#shiftEndTime').val(s.EndTime);
                    $('#shiftDescription').val(s.Description);
                }
            }
        });
    });

    $(document).on('click', '.deleteShift', function () {
        if (!confirm('Are you sure you want to delete this shift?')) return;
        let id = $(this).data('id');
        $.ajax({
            url: deleteShiftUrl,
            type: 'POST',
            data: { id: id },
            success: function (res) {
                alert(res.message);
                loadShifts();
            }
        });
    });

    loadShifts();

});
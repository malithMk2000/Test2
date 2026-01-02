$(document).ready(function () {

    // 1. Get URLs from Hidden Fields
    var getHolidaysUrl = $('#GetHolidaysUrl').val();
    var saveHolidayUrl = $('#SaveHolidayUrl').val();
    var deleteHolidayUrl = $('#DeleteHolidayUrl').val();
    var saveHolidayTypeUrl = $('#SaveHolidayTypeUrl').val();
    var getHolidayTypesListUrl = $('#GetHolidayTypesListUrl').val();
    var deleteHolidayTypeUrl = $('#DeleteHolidayTypeUrl').val(); // New URL

    var calendarEl = document.getElementById('calendar');
    var holidayModal = new bootstrap.Modal(document.getElementById('holidayModal'));
    var holidayTypeModal = new bootstrap.Modal(document.getElementById('holidayTypeModal'));

    // 2. Initialize FullCalendar
    var calendar = new FullCalendar.Calendar(calendarEl, {
        initialView: 'dayGridMonth',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,listMonth'
        },
        height: 'auto',
        themeSystem: 'bootstrap5',
        events: getHolidaysUrl,

        dateClick: function (info) {
            resetForm();
            $('#txtHolidayDate').val(info.dateStr);
            $('#holidayModalLabel').text("Add New Holiday");
            $('#btnDelete').hide();
            holidayModal.show();
        },

        eventClick: function (info) {
            resetForm();
            var eventObj = info.event;
            var props = eventObj.extendedProps;

            $('#hdnHolidayId').val(eventObj.id);
            $('#txtHolidayName').val(eventObj.title);

            var dateStr = eventObj.startStr;
            if (dateStr.indexOf('T') > -1) dateStr = dateStr.split('T')[0];
            $('#txtHolidayDate').val(dateStr);

            $('#ddlHolidayType').val(props.holidayType);
            $('#ddlDayType').val(props.dayType);
            $('#txtDescription').val(props.description);

            $('#holidayModalLabel').text("Edit Holiday");
            $('#btnDelete').show();
            holidayModal.show();
        },

        eventDidMount: function (info) {
            var type = info.event.extendedProps.holidayType;
            var color = info.event.extendedProps.colorCode || '#6c757d';

            if (type === 'Public') color = '#dc3545';
            else if (type === 'Company') color = '#0d6efd';
            else if (type === 'Special') color = '#198754';
            else if (type === 'Optional') color = '#fd7e14';

            info.el.style.backgroundColor = color;
            info.el.style.borderColor = color;

            if (info.event.extendedProps.description) {
                info.el.title = info.event.extendedProps.description;
            }
        }
    });

    calendar.render();

    // 3. SAVE HOLIDAY
    // 3. SAVE HOLIDAY
    $('#btnSave').click(function () {

        // --- Validation Start ---
        var isValid = true;

        // Reset styles first
        $('.text-danger').hide();
        $('.form-control, .form-select').removeClass('is-invalid');

        // Validate Date
        if ($('#txtHolidayDate').val().trim() === "") {
            $('#err_HolidayDate').show();
            $('#txtHolidayDate').addClass('is-invalid');
            isValid = false;
        }

        // Validate Name
        if ($('#txtHolidayName').val().trim() === "") {
            $('#err_HolidayName').show();
            $('#txtHolidayName').addClass('is-invalid');
            isValid = false;
        }

        // Validate Holiday Type
        if ($('#ddlHolidayType').val() === "" || $('#ddlHolidayType').val() === null) {
            $('#err_HolidayType').show();
            $('#ddlHolidayType').addClass('is-invalid');
            isValid = false;
        }

        // Validate Day Type
        if ($('#ddlDayType').val() === "" || $('#ddlDayType').val() === null) {
            $('#err_DayType').show();
            $('#ddlDayType').addClass('is-invalid');
            isValid = false;
        }

        // Stop if invalid
        if (!isValid) {
            return;
        }
        // --- Validation End ---

        var formData = {
            HolidayId: parseInt($('#hdnHolidayId').val()) || 0,
            HolidayDate: $('#txtHolidayDate').val(),
            HolidayName: $('#txtHolidayName').val(),
            HolidayType: $('#ddlHolidayType').val(),
            DayType: $('#ddlDayType').val(),
            Description: $('#txtDescription').val()
        };

        $.ajax({
            type: 'POST',
            url: saveHolidayUrl,
            data: formData,
            success: function (response) {
                if (response.success) {
                    holidayModal.hide();
                    calendar.refetchEvents();

                    Swal.fire({
                        icon: 'success',
                        title: 'Saved!',
                        text: response.message,
                        timer: 2000,
                        showConfirmButton: false
                    });
                } else {
                    Swal.fire('Error', response.message, 'error');
                }
            },
            error: function () {
                Swal.fire('Error', 'Server error occurred while saving.', 'error');
            }
        });
    });

    // 4. DELETE HOLIDAY
    $('#btnDelete').click(function () {
        var id = $('#hdnHolidayId').val();
        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#0d6efd',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    type: 'POST',
                    url: deleteHolidayUrl,
                    data: { id: id },
                    success: function (response) {
                        if (response.success) {
                            holidayModal.hide();
                            calendar.refetchEvents();
                            Swal.fire('Deleted!', 'Holiday has been deleted.', 'success');
                        } else {
                            Swal.fire('Error', 'Failed to delete holiday.', 'error');
                        }
                    },
                    error: function (xhr, status, error) {
                        // This prints the actual error to your browser console (F12 -> Console)
                        console.error("Status: " + status);
                        console.error("Error: " + error);
                        console.error("Response: " + xhr.responseText);

                        Swal.fire('Server Error', 'Check console for details: ' + error, 'error');
                    }
                });
            }
        });
    });

    // 5. DEFINE HOLIDAY TYPES HANDLERS

    function loadHolidayTypesTable() {
        $.ajax({
            url: getHolidayTypesListUrl,
            type: 'GET',
            success: function (res) {
                var html = '';
                if (res.success && res.data.length > 0) {
                    $.each(res.data, function (key, item) {
                        // Add data-attributes to store values for Edit
                        html += '<tr style="cursor: pointer;" data-id="' + item.HolidayTypeId + '" data-name="' + item.TypeName + '" data-color="' + item.ColorCode + '">';

                        html += '<td class="text-center"><span class="badge rounded-circle p-2 border" style="background-color: ' + item.ColorCode + '; width: 20px; height: 20px;"> </span></td>';
                        html += '<td>' + item.TypeName + '</td>';
                        html += '</tr>';
                    });
                } else {
                    html = '<tr><td colspan="2" class="text-center text-muted">No holiday types defined.</td></tr>';
                }
                $('#tblHolidayTypesBody').html(html);
            }
        });
    }

    // Open Modal (Add Mode)
    $('#btnDefineTypes').click(function () {
        $('#txtNewTypeName').val('');
        $('#txtNewTypeColor').val('#563d7c');
        $('#hdnHolidayTypeId').val('0'); // Reset ID to 0

        $('#holidayTypeModalLabel').text("Define Holiday Type");
        $('#btnSaveType').text("Save Type");
        $('#btnDeleteType').hide(); // Hide delete

        loadHolidayTypesTable();
        holidayTypeModal.show();
    });

    // Double Click Row to Edit
    $(document).on('dblclick', '#tblHolidayTypesBody tr', function () {
        var id = $(this).data('id');
        // If row is empty message, do nothing
        if (!id) return;

        var name = $(this).data('name');
        var color = $(this).data('color');

        // Populate Form
        $('#hdnHolidayTypeId').val(id);
        $('#txtNewTypeName').val(name);
        $('#txtNewTypeColor').val(color);

        // Update UI for Edit Mode
        $('#holidayTypeModalLabel').text("Edit Holiday Type");
        $('#btnSaveType').text("Update Type");
        $('#btnDeleteType').show(); // Show delete
    });

    // Save/Update Type
    $('#btnSaveType').click(function () {
        var id = $('#hdnHolidayTypeId').val();
        var typeName = $('#txtNewTypeName').val().trim();
        var typeColor = $('#txtNewTypeColor').val();

        // --- Validation Start ---
        // Reset styles
        $('#err_NewTypeName').hide();
        $('#txtNewTypeName').removeClass('is-invalid');

        if (typeName === "") {
            $('#err_NewTypeName').show();
            $('#txtNewTypeName').addClass('is-invalid');
            return; // Stop execution
        }
        // --- Validation End ---

        $.ajax({
            type: 'POST',
            url: saveHolidayTypeUrl,
            data: { id: id, typeName: typeName, colorCode: typeColor },
            success: function (response) {
                if (response.success) {
                    const Toast = Swal.mixin({
                        toast: true,
                        position: 'top-end',
                        showConfirmButton: false,
                        timer: 3000
                    });
                    var msg = (id == 0) ? 'Holiday Type Added' : 'Holiday Type Updated';
                    Toast.fire({ icon: 'success', title: msg });

                    // Reset Form
                    $('#txtNewTypeName').val('');
                    $('#hdnHolidayTypeId').val('0');
                    $('#btnSaveType').text("Save Type");
                    $('#btnDeleteType').hide();
                    $('#holidayTypeModalLabel').text("Define Holiday Type");

                    // Clear validation styles after success
                    $('#err_NewTypeName').hide();
                    $('#txtNewTypeName').removeClass('is-invalid');

                    loadHolidayTypesTable();
                } else {
                    Swal.fire('Error', response.message || 'Failed to save holiday type.', 'error');
                }
            },
            error: function () {
                Swal.fire('Error', 'Server error occurred.', 'error');
            }
        });
    });

    // Delete Type
    $('#btnDeleteType').click(function () {
        var id = $('#hdnHolidayTypeId').val();

        Swal.fire({
            title: 'Delete Holiday Type?',
            text: "This cannot be undone. Existing holidays of this type will remain but the type will be hidden.",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    type: 'POST',
                    url: deleteHolidayTypeUrl,
                    data: { id: id },
                    success: function (response) {
                        if (response.success) {
                            Swal.fire('Deleted!', 'Holiday Type has been removed.', 'success');

                            // Reset Form
                            $('#txtNewTypeName').val('');
                            $('#hdnHolidayTypeId').val('0');
                            $('#btnSaveType').text("Save Type");
                            $('#btnDeleteType').hide();

                            loadHolidayTypesTable(); // Refresh table
                        } else {
                            Swal.fire('Error', 'Failed to delete.', 'error');
                        }
                    },
                    error: function () {
                        Swal.fire('Error', 'Server error occurred.', 'error');
                    }
                });
            }
        });
    });

    // Reload page when closing modal to update dropdowns
    document.getElementById('holidayTypeModal').addEventListener('hidden.bs.modal', function () {
        location.reload();
    });

    function resetForm() {
        $('#holidayForm')[0].reset();
        $('#hdnHolidayId').val('0');
    }
});
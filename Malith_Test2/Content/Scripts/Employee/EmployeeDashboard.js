$(document).ready(function () {
    let currentPage = 1, totalPages = 1;
    let pageSize = parseInt($('#pageSize').val());
    const getAttendanceUrl = $('#getAttendanceUrl').val();
    const getOTDetailsUrl = $('#getOTDetailsUrl').val();
    const attendanceChangeRequestUrl = $('#attendanceChangeRequestUrl').val();

    var getHolidaysUrl = $('#GetHolidaysUrl').val();
    var calendarEl = document.getElementById('calendar');
    var viewHolidayModal = new bootstrap.Modal(document.getElementById('viewHolidayModal'));

    if (calendarEl) {
        var calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,listMonth'
            },
            height: 'auto',
            themeSystem: 'bootstrap5',
            events: getHolidaysUrl, // Fetch holidays from the Admin controller

            // 1. Disable Adding New Holidays (Do nothing on date click)
            dateClick: function (info) {
                // Optional: Show a toast saying "Only Admin can manage holidays"
            },

            // 2. Read-Only Details on Click
            eventClick: function (info) {
                var props = info.event.extendedProps;

                // Populate the Read-Only Modal
                var dateStr = info.event.startStr;
                if (dateStr.indexOf('T') > -1) dateStr = dateStr.split('T')[0];

                $('#viewDate').text(dateStr);
                $('#viewName').text(info.event.title);

                // --- FIX STARTS HERE ---
                // We must read colorCode from props, NOT info.event.backgroundColor
                var color = props.colorCode || '#6c757d';

                $('#viewTypeBadge')
                    .text(props.holidayType)       // Set the Text
                    .css('background-color', color) // Set the Background Color manually
                    .css('color', '#ffffff');       // Force White Text to ensure visibility
                // --- FIX ENDS HERE ---

                $('#viewDayType').text(props.dayType);
                $('#viewDesc').text(props.description || "No description provided.");

                viewHolidayModal.show();
            },

            // 3. Render Colors
            eventDidMount: function (info) {
                var color = info.event.extendedProps.colorCode || '#6c757d';
                info.el.style.backgroundColor = color;
                info.el.style.borderColor = color;

                // Add Tooltip
                info.el.title = info.event.title;
            }
        });

        calendar.render();
    }

    // Load Attendance Table
    function loadAttendance() {
        $.ajax({
            url: getAttendanceUrl,
            type: 'GET',
            data: {
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val(),
                page: currentPage,
                pageSize: pageSize
            },
            success: function (res) {
                let tbody = $('#attendanceTable tbody');
                tbody.empty();

                if (!res.data || res.data.length === 0) {
                    $('#noAttendance').show();
                    $('#attendancePagination').hide();
                    return;
                }

                $('#noAttendance').hide();
                $('#attendancePagination').show();
                totalPages = res.totalPages;

                $.each(res.data, function (i, row) {
                    tbody.append(`
                        <tr class="text-center attendanceRow" style="cursor:pointer;"
                            data-attendance-id="${row.Id}"
                            data-date="${row.Date}"
                            data-intime="${row.InTime}"
                            data-outtime="${row.OutTime}">
                            <td>${((currentPage - 1) * pageSize) + i + 1}</td>
                            <td>${row.Date}</td>
                            <td>${row.InTime}</td>
                            <td>${row.OutTime}</td>
                            <td>${row.EarlyOT}</td>
                            <td>${row.NormalOT}</td>
                            <td>${row.TotalOT}</td>
                        </tr>
                    `);
                });

                renderPagination();
            }
        });
    }

    // Render Pagination
    function renderPagination() {
        let html = '';
        for (let i = 1; i <= totalPages; i++) {
            html += `<li class="page-item ${i === currentPage ? 'active' : ''}">
                        <a class="page-link pageNo" href="#" data-page="${i}">${i}</a>
                     </li>`;
        }
        $('#pageNumbers').html(html);
        $('#prevPage').toggleClass('disabled', currentPage === 1);
        $('#nextPage').toggleClass('disabled', currentPage === totalPages);
    }

    // Click Attendance Row -> Redirect to Change Request
    $(document).on('click', '.attendanceRow', function () {
        const attendanceId = $(this).data('attendance-id');
        const date = $(this).data('date');
        const inTime = $(this).data('intime');
        const outTime = $(this).data('outtime');

        if (attendanceId) {
            const url = `${attendanceChangeRequestUrl}?id=${attendanceId}&date=${date}&inTime=${inTime}&outTime=${outTime}`;
            window.location.href = url;
        }
    });

    // Pagination events
    $(document).on('click', '.pageNo', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        loadAttendance();
    });

    $('#prevPage').click(function (e) {
        e.preventDefault();
        if (currentPage > 1) { currentPage--; loadAttendance(); }
    });

    $('#nextPage').click(function (e) {
        e.preventDefault();
        if (currentPage < totalPages) { currentPage++; loadAttendance(); }
    });

    // Filters
    $('#btnFilterAttendance').click(function () {
        currentPage = 1;
        loadAttendance();
    });

    $('#btnResetAttendance').click(function () {
        $('#fromDate').val('');
        $('#toDate').val('');
        currentPage = 1;
        loadAttendance();
    });

    $('#pageSize').change(function () {
        pageSize = parseInt($(this).val());
        currentPage = 1;
        loadAttendance();
    });

    loadAttendance();

    // Load OT Details
    function loadOTDetails() {
        $.ajax({
            url: getOTDetailsUrl,
            type: 'GET',
            success: function (res) {
                $('#totalEarlyOT').text(res.totalEarlyOT);
                $('#totalNormalOT').text(res.totalNormalOT);
                $('#totalOTAmount').text(`$${res.totalOTAmount}`);
            }
        });
    }

    loadOTDetails();
});

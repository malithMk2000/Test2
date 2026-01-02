$(document).ready(function () {

    let currentPage = 1;
    let totalPages = 1;
    let pageSize = 10;

    const getAttendanceUrl = $('#getAttendanceUrl').val();


    function loadAttendance() {

        $.ajax({
            url: getAttendanceUrl, // employee-only backend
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
                    tbody.html(`
                                <tr>
                                    <td colspan="8" class="text-center text-muted py-4 fst-italic">
                                        No Attendance Found
                                    </td>
                                </tr>
                            `);
                    $('#pagination').hide();
                    return;
                }

                $('#pagination').show();
                totalPages = res.totalPages;

                $.each(res.data, function (i, row) {
                    tbody.append(`
                                <tr class="text-center">
                                    <td>${((currentPage - 1) * pageSize) + i + 1}</td>
                                    <td>${row.Date}</td>
                                    <td>${row.InTime}</td>
                                    <td>${row.OutTime}</td>
                                    <td>${row.EarlyOT}</td>
                                    <td>${row.NormalOT}</td>
                                    <td>${row.TotalOT}</td>
                                    <td>${row.OTAmount}</td>
                                </tr>
                            `);
                });

                renderPagination();
            }
        });
    }

    function renderPagination() {

        let pages = '';
        for (let i = 1; i <= totalPages; i++) {
            pages += `
                        <li class="page-item ${i === currentPage ? 'active' : ''}">
                            <a class="page-link pageNo" href="#" data-page="${i}">${i}</a>
                        </li>
                    `;
        }
        $('#pageNumbers').html(pages);

        $('#prevPage').toggleClass('disabled', currentPage === 1);
        $('#nextPage').toggleClass('disabled', currentPage === totalPages);
    }

    // EVENTS
    $(document).on('click', '.pageNo', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        loadAttendance();
    });

    $('#prevPage').click(function (e) {
        e.preventDefault();
        if (currentPage > 1) {
            currentPage--;
            loadAttendance();
        }
    });

    $('#nextPage').click(function (e) {
        e.preventDefault();
        if (currentPage < totalPages) {
            currentPage++;
            loadAttendance();
        }
    });

    $('#btnFilter').click(function () {
        currentPage = 1;
        loadAttendance();
    });

    $('#btnReset').click(function () {
        $('#fromDate').val('');
        $('#toDate').val('');
        currentPage = 1;
        loadAttendance();
    });

    loadAttendance();
});
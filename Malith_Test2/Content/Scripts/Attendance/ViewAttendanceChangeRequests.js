$(document).ready(function () {

    let currentPage = 1;
    let totalPages = 1;

    const getUrl = $('#getRequestsUrl').val();
    const approveUrl = $('#approveRequestUrl').val();
    const rejectUrl = $('#rejectRequestUrl').val();

    function loadRequests() {
        $.ajax({
            url: getUrl,
            type: 'GET',
            data: {
                page: currentPage,
                pageSize: $('#pageSize').val(),
                employeeId: $('#filterEmployee').val(),
                status: $('#filterStatus').val(),
                fromDate: $('#filterFromDate').val(),
                toDate: $('#filterToDate').val()
            },
            success: function (res) {
                let tbody = $('#changeRequestTable tbody');
                tbody.empty();
                totalPages = res.totalPages || 1;

                if (!res.data || res.data.length === 0) {
                    $('#changeRequestTable tbody').html(`
                        <tr>
                            <td colspan="9" class="text-center text-muted py-3">No requests found</td>
                        </tr>
                    `);
                    $('#paginationRequests').hide();
                    return;
                }

                $('#paginationRequests').show();

                $.each(res.data, function (i, r) {
                    tbody.append(`
                        <tr>
                            <td>${((currentPage - 1) * $('#pageSize').val()) + i + 1}</td>
                            <td>${r.EmployeeName}</td>
                            <td>${r.Date}</td>
                            <td>${r.InTime}</td>
                            <td>${r.OutTime}</td>
                            <td>${r.Reason}</td>
                            <td>${r.AdminResponse ?? '-'}</td>
                            <td>${r.Status}</td>
                            <td>
                                ${r.Status === 'Pending' ? `
                                    <button class="btn btn-sm btn-success approveBtn" data-id="${r.Id}">Approve</button>
                                    <button class="btn btn-sm btn-danger rejectBtn ms-1" data-id="${r.Id}">Reject</button>
                                ` : ''}
                            </td>
                        </tr>
                    `);
                });

                renderPagination();
            }
        });
    }


    function renderPagination() {
        let html = '';
        for (let i = 1; i <= totalPages; i++) {
            html += `<li class="page-item ${i === currentPage ? 'active' : ''}">
                                    <a class="page-link pageNumReq" href="#" data-page="${i}">${i}</a>
                                 </li>`;
        }
        $('#pageNumbersReq').html(html);
        $('#prevPageReq').toggleClass('disabled', currentPage === 1);
        $('#nextPageReq').toggleClass('disabled', currentPage === totalPages);
    }

    $(document).on('click', '.pageNumReq', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        loadRequests();
    });

    $('#prevPageReq').click(function (e) {
        e.preventDefault();
        if (currentPage > 1) { currentPage--; loadRequests(); }
    });

    $('#btnClearFilters').click(function () {

        // Clear filter fields
        $('#filterEmployee').val('');
        $('#filterStatus').val('');
        $('#filterFromDate').val('');
        $('#filterToDate').val('');

        // Reset pagination
        currentPage = 1;

        // Reload all data
        loadRequests();
    });


    $('#nextPageReq').click(function (e) {
        e.preventDefault();
        if (currentPage < totalPages) { currentPage++; loadRequests(); }
    });

    $('#btnFilterRequests, #pageSize, #filterEmployee, #filterStatus').change(function () {
        currentPage = 1;
        loadRequests();
    });

    // Approve/Reject buttons
    $(document).on('click', '.approveBtn', function () {
        const id = $(this).data('id');
        $.post(approveUrl, { id: id }, function () {
            loadRequests();
        });
    });

    $(document).on('click', '.rejectBtn', function () {
        const id = $(this).data('id');

        Swal.fire({
            title: 'Reject Attendance Request',
            input: 'textarea',
            inputLabel: 'Rejection Reason',
            inputPlaceholder: 'Enter rejection reason here...',
            inputAttributes: {
                'aria-label': 'Rejection reason'
            },
            showCancelButton: true,
            confirmButtonText: 'Reject',
            cancelButtonText: 'Cancel',
            confirmButtonColor: '#dc3545',
            preConfirm: (reason) => {
                if (!reason || reason.trim() === '') {
                    Swal.showValidationMessage('Rejection reason is required');
                }
                return reason;
            }
        }).then((result) => {
            if (result.isConfirmed) {
                $.post(rejectUrl,
                    {
                        id: id,
                        reason: result.value
                    },
                    function () {
                        Swal.fire({
                            icon: 'success',
                            title: 'Rejected',
                            text: 'Attendance change request rejected successfully',
                            timer: 1500,
                            showConfirmButton: false
                        });
                        loadRequests();
                    }
                );
            }
        });
    });


    loadRequests();
});
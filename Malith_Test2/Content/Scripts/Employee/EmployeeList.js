$(document).ready(function () {
    let currentPage = 1, totalPages = 1;
    const getEmployeesUrl = $('#getEmployeesUrl').val();
    function loadEmployees(page = 1) {
        const pageSize = $('#pageSize').val();
        $.ajax({
            url: getEmployeesUrl,
            type: 'GET',
            data: {
                Name: $('#filterName').val(),
                Email: $('#filterEmail').val(),
                DesignationId: $('#designationId').val() || null,
                DepartmentId: $('#departmentId').val() || null,
                StatusId: $('#statusId').val() || null,
                Page: page,
                PageSize: pageSize
            },
            success: function (res) {
                const tbody = $('#employeeTable tbody');
                tbody.empty();

                totalPages = Math.ceil(res.totalCount / pageSize);

                if (!res.data || res.data.length === 0) {
                    $('#employeeTable').hide();
                    $('#noDataMessage').show();
                    $('#employeePagination').hide();
                } else {
                    $('#employeeTable').show();
                    $('#noDataMessage').hide();
                    $('#employeePagination').show();

                    res.data.forEach((emp, index) => {
                        tbody.append(`<tr>
                                    <td>${emp.EmployeeCode}</td>
                                    <td>${emp.Name}</td>
                                    <td>${emp.DesignationName}</td>
                                    <td>${emp.DepartmentName}</td>
                                    <td>${emp.Email}</td>
                                    <td>${emp.StatusName}</td>
                                </tr>`);
                    });
                }

                renderPagination();
            }
        });
    }

    function renderPagination() {
        let html = '';
        for (let i = 1; i <= totalPages; i++) {
            html += `<li class="page-item ${i === currentPage ? 'active' : ''}">
                                <a class="page-link page-num" href="#" data-page="${i}">${i}</a>
                             </li>`;
        }
        $('#pageNumbers').html(html);

        $('#prevPageNum').toggleClass('disabled', currentPage === 1);
        $('#nextPageNum').toggleClass('disabled', currentPage === totalPages);
    }

    // Pagination clicks
    $(document).on('click', '.page-num', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        loadEmployees(currentPage);
    });

    $(document).on('dblclick', '#employeeTable tbody tr', function () {
        const employeeCode = $(this).find('td:first').text().trim();

        window.location.href = '/Employee/EmployeeRegistration?employeeCode=' + employeeCode;
    });


    $('#prevPageNum a').click(function (e) {
        e.preventDefault();
        if (currentPage > 1) { currentPage--; loadEmployees(currentPage); }
    });

    $('#nextPageNum a').click(function (e) {
        e.preventDefault();
        if (currentPage < totalPages) { currentPage++; loadEmployees(currentPage); }
    });

    // Filters & page size change
    $('#btnFilter').click(() => { currentPage = 1; loadEmployees(); });
    $('#btnClear').click(() => {
        $('#filterName').val('');
        $('#filterEmail').val('');
        $('#designationId').val('');
        $('#departmentId').val('');
        $('#statusId').val('');
        currentPage = 1;
        loadEmployees();
    });

    $('#filterName, #filterEmail, #designationId, #departmentId, #statusId, #pageSize')
        .on('change keyup', () => { currentPage = 1; loadEmployees(); });

    // Initial load
    loadEmployees();
});
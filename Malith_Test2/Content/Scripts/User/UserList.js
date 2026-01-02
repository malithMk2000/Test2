$(document).ready(function () {
    let currentPage = 1, totalPages = 1;
    const getUsersUrl = $('#getUsersUrl').val();

    function loadUsers(page = 1) {
        const pageSize = $('#pageSize').val();
        $.ajax({
            url: getUsersUrl,
            type: 'GET',
            data: {
                username: $('#filterUsername').val().trim(),
                statusId: $('#filterStatus').val(),
                page: page,
                pageSize: pageSize
            },
            success: function (res) {
                const tbody = $('#userTable tbody');
                tbody.empty();

                totalPages = Math.ceil(res.totalCount / pageSize);

                if (res.data.length === 0) {
                    $('#userTable').hide();
                    $('#noDataMessage').show();
                    $('#userPagination').hide();
                } else {
                    $('#userTable').show();
                    $('#noDataMessage').hide();
                    $('#userPagination').show();

                    res.data.forEach((u, index) => {
                        tbody.append(`<tr data-id="${u.UserId}">
                            <td>${u.Username}</td>
                            <td>${u.StatusName}</td>
                            <td>${u.CreatedAt}</td>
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

        // Previous & Next buttons
        $('#prevPageNum').toggleClass('disabled', currentPage === 1);
        $('#nextPageNum').toggleClass('disabled', currentPage === totalPages);
    }

    // Pagination click
    $(document).on('click', '.page-num', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        loadUsers(currentPage);
    });

    $(document).on('dblclick', '#userTable tbody tr', function () {
        const userId = $(this).data('id');
        window.location.href = `/User/UserRegistration?userId=${userId}`;
    });


    $('#prevPageNum a').click(function (e) {
        e.preventDefault();
        if (currentPage > 1) { currentPage--; loadUsers(currentPage); }
    });

    $('#nextPageNum a').click(function (e) {
        e.preventDefault();
        if (currentPage < totalPages) { currentPage++; loadUsers(currentPage); }
    });

    // Filters & page size change
    $('#btnFilter').click(() => { currentPage = 1; loadUsers(); });
    $('#btnClear').click(() => {
        $('#filterUsername').val('');
        $('#filterStatus').val('');
        currentPage = 1;
        loadUsers();
    });
    $('#filterUsername, #filterStatus, #pageSize').on('change keyup', () => { currentPage = 1; loadUsers(); });

    // Initial load
    loadUsers();
});
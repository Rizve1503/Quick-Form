(function ($) {
    $(function () {
        const table = $("#formsTable").DataTable({
            serverSide: true,
            processing: true,
            ajax: {
                url: "/api/forms/list",
                dataSrc: "data"
            },
            columns: [
                { data: "title" },
                {
                    data: "createdOn",
                    render: function (data) {
                        if (!data) {
                            return "-";
                        }
                        const date = new Date(data);
                        return date.toLocaleString();
                    }
                },
                {
                    data: "id",
                    orderable: false,
                    searchable: false,
                    render: function (data) {
                        return `<a class="btn btn-sm btn-outline-secondary" href="/Forms/Preview/${data}">Preview</a>`;
                    }
                }
            ]
        });

        $("#formsTable").on("click", "tbody tr", function () {
            $(this).toggleClass("table-active");
        });
    });
})(jQuery);

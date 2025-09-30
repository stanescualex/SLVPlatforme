$(function () {

    $("#gridContainer").dxDataGrid({
        dataSource: DevExpress.data.AspNet.createStore({
            key: "id",
            loadUrl: "/api/productsapi",
            insertUrl: "/api/productsapi",
            updateUrl: "/api/productsapi",
            deleteUrl: "/api/productsapi",
            onBeforeSend: function (operation, ajaxSettings) {
                if (operation === "update" || operation === "delete") {
                    ajaxSettings.url += "/" + ajaxSettings.data.key;
                }
                if (operation === "update") {
                    ajaxSettings.contentType = "application/json";
                    var valuesObj = JSON.parse(ajaxSettings.data.values);
                    ajaxSettings.processData = false;
                    valuesObj.id = ajaxSettings.data.key;

                    ajaxSettings.data = JSON.stringify(valuesObj);
                }

                console.log(ajaxSettings)
            }
        }),
        remoteOperations: true,
        columns: [
            { dataField: "internLowPrice", caption: "Preț Intern", validationRules: [{ type: "required" }] },
            { dataField: "internHighPrice", caption: "Preț Intern Max" },
            { dataField: "externLowPrice", caption: "Preț Extern" },
            { dataField: "externHighPrice", caption: "Preț Extern Max" },
            { dataField: "description", caption: "Descriere" },
            { dataField: "isActive", caption: "Activ", dataType: "boolean" },
            {
                type: "buttons",
                buttons: [
                    {
                        hint: "Editează",
                        icon: "edit",
                        onClick: function (e) {
                            var id = e.row.data.id; // presupun că ai un id în model
                            window.location.href = '/Product/Edit/' + id;
                        }
                    },
                    {
                        hint: "Șterge",
                        icon: "trash",
                        onClick: function (e) {
                            const id = e.row.data.id;
                            if (confirm("Sigur dorești să ștergi acest produs?")) {
                                // Apelează API-ul DELETE manual
                                $.ajax({
                                    url: "/api/productsapi/" + id,
                                    type: "DELETE",
                                    success: function () {
                                        // Reîncarcă grila după ștergere
                                        $("#gridContainer").dxDataGrid("instance").refresh();
                                    },
                                    error: function (xhr) {
                                        alert(xhr.responseText || "Eroare la ștergerea produsului.");
                                    }
                                });
                            }
                        }
                    }
                    
                ]
            }
        ],
        toolbar: {
            items: [
                {
                    location: "before",
                    widget: "dxButton",
                    options: {
                        icon: "plus",
                        text: "Adaugă produs",
                        onClick: function () {
                            window.location.href = '/Product/Create';
                        }
                    }
                },
                "searchPanel",
                "pager"
            ]
        },
        editing: {
            allowAdding: false,
            allowUpdating: false,
            allowDeleting: false,

        },
        
        paging: {
            pageSize: 10
        },
        pager: {
            showPageSizeSelector: true,
            allowedPageSizes: [5, 10, 20],
            showInfo: true
        },
        searchPanel: {
            visible: true,
            width: 240,
            placeholder: "Caută produs..."
        },
        showBorders: true
    });
});

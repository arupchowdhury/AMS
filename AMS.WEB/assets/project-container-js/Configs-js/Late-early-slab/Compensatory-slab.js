var obj = new CT_ManinController();
var JQGrid_1;
var myData = [];
$(function () {
    JQGrid_1 = $('#JQGrid_1');
    fnJQGrid_1(JQGrid_1);
    setTimeout(function () {
        fnGridData_1()
    }, 1000);

    $('#update').click(function (e) {
        e.preventDefault();

        var rowIds = JQGrid_1.jqGrid('getDataIDs');
        var newlist = [];
        for (var i = 0, len = rowIds.length; i < len; i++) {
            JQGrid_1.jqGrid('saveRowcustom', rowIds[i])
            newlist.push(JQGrid_1.jqGrid("getRowData", rowIds[i]));
        }
        try {
            obj.fnPost({
                url: rootPath + '/LateEarly/UpdateSlab',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    if (newlist.length === 0) {
                        fnHideLoading();
                        fnError("list must be non empty.");
                        throw ("list must be non empty.")
                    }
                    else {

                        obj.fnaddListWithForm(formdata, newlist, 'slabs');
                    }
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {                        
                        JQGrid_1.jqGrid("clearGridData", true);
                        fnGridData_1();
                        fnSuccess("Successfully updated.")
                    }
                    else {
                        fnError(data);
                    }
                },
                errorSaveEvent: function (err) {
                    fnError(err);
                }
            });
        } catch (ex) {
            fnError(ex)
            return false;
        }
    });
    $('#fresh').click(function (e) {
        e.preventDefault();
        JQGrid_1.jqGrid("clearGridData", true);
        fnGridData_1();
    });

});
function fnJQGrid_1(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: myData,
        datatype: 'local',
        colNames: ['Id', 'Late Start', 'Late End', 'Late Duration', 'Early Start', 'Early End', 'Early Duration', '||'],//ActionName
        colModel: [
            { name: 'Id', index: 'Id', key: false, width: 20, hidden: true, editable: false },
            { name: 'LateF', index: 'LateF', key: false, width: 30, hidden: false, editable: true },
            { name: 'LateT', index: 'LateT', key: false, width: 30, hidden: false, editable: true },
            { name: 'LateDuration', index: 'LateDuration', key: false, width: 20, hidden: false, editable: true, align:'right' },
            { name: 'EarlyF', index: 'EarlyF', key: false, width: 30, hidden: false, editable: true },
            { name: 'EarlyT', index: 'EarlyT', key: false, width: 30, hidden: false, editable: true },
            { name: 'EarlyDuration', index: 'EarlyDuration', key: false, width: 20, hidden: false, editable: true, align: 'right' },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|"+
                        "<a href = '#' id = 'del' class='glyphicon glyphicon-trash'  style = 'color:red;align:center' > <span ></a>";
                }, sortable: false, width: 10, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.7 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        pager: "#pagger_1",
        caption: "",
        footerrow: true,
        loadonce: false,
        multiselect: true,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                JQGrid_1.jqGrid('editRow', rowid);
                return false;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
            //    location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);         
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQGrid_1',
        Gridfooter: 'pagger_1',
        edit: false,
        add: true,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}


function fnGridData_1() {
    obj.fnGetDataFromController({
        url: rootPath + '/LateEarly/GetSlabs',
        values: 'empty',
        afterLoadFun: function (data) {
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
////var obj = new CT_ManinController();
////var JQGrid_Dept;
////var mydata = [];
////$(function () {    
////    JQGrid_Dept = $('#JQGrid_Dept');
////    fnJQList_Dept(JQGrid_Dept);
////    setTimeout(function () {
////        fnGridData_Dept();
////    }, 100);
////});
function fnJQList_Dept(JQGrid_Dept) {
    JQGrid_Dept.jqGrid({
        data: DeptData,
        datatype: 'local',
        colNames: ['Dept. Id', 'Dept. Name','||'],
        colModel: [
            { name: 'DeptId', index: 'DeptId', key: false, width: 60, hidden: false, editable: false },
            { name: 'DeptName', index: 'DeptName', key: false, width: 100, hidden: false, editable: false },            
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.5 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        //pager: "#pagger_Dept",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_Dept.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                ///location.href = rootPath + '/YearlyDepriciation/UpdateManualYearDep/' + selectedRow.DeptId;
                fnGridData_From(selectedRow.DeptId)
                $('#DeptId').val(selectedRow.DeptId);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            };
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_Dept.closest(".ui-jqgrid").parent().width();
            JQGrid_Dept.jqGrid("setGridWidth", newWidth, true);
        },
    });
    //var footer = new JQGridFooter();
    //footer.JGFooter({
    //    GridName: 'JQGrid_Dept',
    //    Gridfooter: 'pagger_Dept',
    //    edit: false,
    //    add: false,
    //    del: false,
    //    refresh: false,
    //    view: false,
    //    search: false
    //});
}

function fnGridData_Dept() {
    obj.fnGetDataFromController({
        url: rootPath + '/FromSettings/GetDeptList',
        values: 'empty',
        afterLoadFun: function (data) {
            JQGrid_Dept.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}

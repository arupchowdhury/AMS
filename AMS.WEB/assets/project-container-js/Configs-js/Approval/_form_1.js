////var obj = new CT_ManinController();
////var JQGrid_FromList;
////var mydata = [];
////$(function () {
////    JQGrid_FromList = $('#JQGrid_FromList');
////    fnJQList_From(JQGrid_FromList);
////    setTimeout(function () {
////        fnGridData_Dept();
////    }, 100);
////});
var option;
function fnJQList_From(JQGrid_FromList) {
    JQGrid_FromList.jqGrid({
        data: FromData,
        datatype: 'local',
        colNames: ['Id', 'Form Id', 'Name', 'Dept.Id','DeptName','||'],
        colModel: [
            { name: 'Id', index: 'Id', key: false, width: 20, hidden: true, editable: false },
            { name: 'FormId', index: 'FormId', key: false, width: 20, hidden: false, editable: false },
            { name: 'FormName', index: 'FormName', key: false, width: 60, hidden: false, editable: false },
            { name: 'DeptId', index: 'DeptId', key: false, width: 40, hidden: true, editable: false },
            { name: 'DeptName', index: 'DeptName', key: false, width: 40, hidden: false, editable: false },            
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>";
                }, sortable: false, width: 30, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.7 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        //pager: "#pagger_FromList",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_FromList.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                // JQGrid_FromList.jqGrid('editRow', rowid);
                if (option === 0) {
                    $('#Id').val(selectedRow.Id);
                    fnGetApprovalStageList(selectedRow.Id);
                }
                else if (option === 1) {
                    //var empid = $('#EmployeeId').val(); 
                    JQGrid_Auth.jqGrid("clearGridData", true);
                    var formid = selectedRow.FormId;
                    var deptid = selectedRow.DeptId;
                    var usercode = $('#empid').val();
                    ///$('#Form').prependTo();
                    //$("#Form label").html('');
                    document.getElementById('Form').innerHTML
                        = selectedRow.FormName;
                    //$("#Form label").remove();
                    //$('#Form').append(selectedRow.FormName);
                    fnGridData_Auth(formid, deptid, usercode)
                }
                
                return false;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
            //    location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_FromList.closest(".ui-jqgrid").parent().width();
            JQGrid_FromList.jqGrid("setGridWidth", newWidth, true);

            //var $this = $(this), ids = $this.JQGrid_FromList('getDataIDs'), i, l = ids.length;
            //for (i = 0; i < l; i++) {
            //    $this.JQGrid_FromList('editRow', ids[i], true);
            //}
        },
    });
    //var footer = new JQGridFooter();
    //footer.JGFooter({
    //    GridName: 'JQGrid_FromList',
    //    Gridfooter: 'pagger_FromList',
    //    edit: false,
    //    add: false,
    //    del: false,
    //    refresh: false,
    //    view: false,
    //    search: false
    //});
}

function fnGridData_From(deptid) {
    obj.fnGetDataFromController({
        url: rootPath + '/ApprovalSettings/GetDeptWiseForm',
        values: { 'deptid': parseInt(deptid) },
        afterLoadFun: function (data) {            
            JQGrid_FromList.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
function fnGridData_From_1(empid) {
    obj.fnGetDataFromController({
        url: rootPath + '/FormAuthorization/GetDeptWiseForm',
        values: { 'empid': empid },
        afterLoadFun: function (data) {
            JQGrid_FromList.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
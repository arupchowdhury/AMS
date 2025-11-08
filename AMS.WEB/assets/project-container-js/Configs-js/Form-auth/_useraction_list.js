function fnJQList_Auth(JQGrid_Auth) {
    JQGrid_Auth.jqGrid({
        data: AuthData,
        datatype: 'local',
        colNames: ['Id', 'User Code', 'Form Id', 'ActionId','ActionName', 'Dept.Id', 'DepfWiseFormId','Authorize', '||'],//ActionName
        colModel: [
            { name: 'Id', index: 'Id', key: false, width: 20, hidden: false, editable: false },
            { name: 'UserCode', index: 'UserCode', key: false, width: 30, hidden: true, editable: false },
            { name: 'FormId', index: 'FormId', key: false, width: 20, hidden: true, editable: false },
            { name: 'ActionId', index: 'ActionId', key: false, width: 60, hidden: true, editable: false },
            { name: 'ActionName', index: 'ActionName', key: false, width: 60, hidden: false, editable: false },
            { name: 'DeptId', index: 'DeptId', key: false, width: 40, hidden: true, editable: false },
            { name: 'DepfWiseFormId', index: 'DepfWiseFormId', key: false, width: 40, hidden: true, editable: false },
            {
                name: 'Authorize', index: 'Authorize', key: false, width: 40, hidden: false, editable: true, formatter: 'checkbox', align: 'center',
                editoptions: { value: 'true:false', defaultValue: 'false' }, edittype: 'checkbox'
            },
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
            var selectedRow = JQGrid_Auth.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                JQGrid_Auth.jqGrid('editRow', rowid);              

                return false;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
            //    location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_Auth.closest(".ui-jqgrid").parent().width();
            JQGrid_Auth.jqGrid("setGridWidth", newWidth, true);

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


function fnGridData_Auth(formid,deptid,usercode) {
    obj.fnGetDataFromController({
        url: rootPath + '/FormAuthorization/GetFormActionAuth',
        values: { 'formid': parseInt(formid), 'deptid': parseInt(deptid), 'usercode': usercode },
        afterLoadFun: function (data) {
            JQGrid_Auth.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
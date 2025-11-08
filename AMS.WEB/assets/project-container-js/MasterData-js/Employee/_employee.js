
function fnJQList_Emp(JQGrid_Emp) {
    JQGrid_Emp.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['EmployeeId', 'EmployeeName', 'Divission', 'Dept', 'Designation', 'JoiningDate','Grade', '||'],
        colModel: [
            { name: 'EmployeeId', index: 'EmployeeId', key: false, width: 20, hidden: false, editable: false },
            { name: 'EmployeeName', index: 'EmployeeName', key: false, width: 60, hidden: false, editable: false },
            { name: 'Divission', index: 'Divission', key: false, width: 20, hidden: false, editable: false },
            { name: 'Dept', index: 'Dept', key: false, width: 40, hidden: false, editable: false },
            { name: 'Designation', index: 'Designation', key: false, width: 40, hidden: false, editable: false },
            { name: 'JoiningDate', index: 'JoiningDate', key: false, width: 40, hidden: false, editable: false, sorttype: "date", unformat: obj.pickDate() },
            { name: 'Grade', index: 'Grade', key: false, width: 40, hidden: false, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil' style='color:green;align:center' ><span ></a>|<a href='#' id='lock' class='glyphicon glyphicon-lock' style='color:red'></a>";
                }, sortable: false, width: 10, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.6 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        //pager: "#pagger_FromList",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_Emp.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                location.href = url_1 + selectedRow.EmployeeId;
                return false;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "lock") {
                if (pageid === 2) {
                    location.href = url_2 + selectedRow.EmployeeId;
                }
                
                return false;
            };
          
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_Emp.closest(".ui-jqgrid").parent().width();
            JQGrid_Emp.jqGrid("setGridWidth", newWidth, true);

            //var $this = $(this), ids = $this.JQGrid_FromList('getDataIDs'), i, l = ids.length;
            //for (i = 0; i < l; i++) {
            //    $this.JQGrid_FromList('editRow', ids[i], true);
            //}
        },
    });
    var footer = new JQGridFooter();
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

    var index = 0;
    $(footer.SelectorName({ GridName: 'JQGrid_Emp' })).click(function () {
        index = $(this).index();

    });
    $(document).on("keyup", "#GInput", function (e) {
        footer.JQFilter({
            myInput: 'GInput',
            GridName: 'JQGrid_Emp',
            index: index
        });
    });
}
function fnGridData_From(url) {
    obj.fnGetDataFromController({
        url: url,//rootPath + '/FormAuthorization/GetEmployeeList',
        values: 'empty',
        afterLoadFun: function (data) {
            JQGrid_Emp.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}

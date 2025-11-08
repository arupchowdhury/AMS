var cboapprovalStage;
var values;
function fnJQList_Stage(JQGrid_AppStage) {
    JQGrid_AppStage.jqGrid({
        data: FromData,
        datatype: 'local',
        colNames: ['Id', 'DFId','Approval Stage', 'Card Code','Sequence', '||'],
        colModel: [
            { name: 'Id', index: 'Id', key: false, width: 20, hidden: true, editable: false },
            { name: 'DFId', index: 'DFId', key: false, width: 20, hidden: true, editable: false },
            {
                name: 'AStageId', index: 'AStageId', key: false, width: 80, hidden: false, editable: true, edittype: 'select',
                formatter: 'select', editoptions: {
                    value: cboapprovalStage
                }
            },
            { name: 'CardCode', index: 'CardCode', key: false, width: 40, hidden: false, editable: true },
            { name: 'Sequence', index: 'Sequence', key: false, width: 40, hidden: false, editable: true },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>";
                }, sortable: false, width: 30, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.85 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        pager: "#pagger_AppStage",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_AppStage.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                JQGrid_AppStage.jqGrid('editRow', rowid);
                //$('#Id').val(selectedRow.Id);
                return false;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
            //    location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            //};

            $('#' + rowid + "_" + "CardCode").dblclick(function (event) {
                event.stopImmediatePropagation();
                fnEmployee(rowid);
            });

        },
        loadComplete: function (data) {
            var newWidth = JQGrid_AppStage.closest(".ui-jqgrid").parent().width();
            JQGrid_AppStage.jqGrid("setGridWidth", newWidth, true);

            //var $this = $(this), ids = $this.JQGrid_FromList('getDataIDs'), i, l = ids.length;
            //for (i = 0; i < l; i++) {
            //    $this.JQGrid_FromList('editRow', ids[i], true);
            //}
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQGrid_AppStage',
        Gridfooter: 'pagger_AppStage',
        edit: false,
        add: true,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}

function fngetAllOptions() {
    obj.fnJQGridDropDownMvcCT({
        url: rootPath + '/ApprovalSettings/CBOApprovalStages',
        values: 'empty',
        afterLoadFun: function (data) {           
            cboapprovalStage = data;           
        }
    });
}

function fnGetApprovalStageList(id) {
    obj.fnGetDataFromController({
        url: rootPath + '/ApprovalSettings/GetApprovalStageList',
        values: { 'id': parseInt(id) },
        afterLoadFun: function (data) {
            JQGrid_AppStage.jqGrid("clearGridData", true);
            JQGrid_AppStage.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");

        }
    });
}
function fnEmployee(rowid) {
    obj.fnFinderDefault({
        url: rootPath + '/ApprovalSettings/EmployeeList',
        values: 'empty',
        CallBackRowdata: function (data) {
            $('#' + rowid + "_" + "CardCode", "#JQGrid_AppStage").val(data.EmployeeId);
        }
    });
}
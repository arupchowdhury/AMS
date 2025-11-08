var obj = new CT_ManinController();
var JQGrid_1;
var myData = [];
$(function () {
    JQGrid_1 = $('#JQGrid_1');
    fnJQGrid_1(JQGrid_1);
    setTimeout(function () {
        fnGetCompensatoryList('025.007', '2022', '6')
    }, 1000)
    
});
function fnJQGrid_1(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: myData,
        datatype: 'local',
        colNames: ['SI', 'CardCode', 'CardName', 'Designation', 'Division', 'AttendDate', 'DayNme', 'YearName', 'ShiftName', 'TimeInAct',
            'TimeOtAct', 'AttendStatus', 'OT', 'OTWeekEnd', 'AttendOTExtra', 'LateAct', 'EarlyOutAct', 'AttendLeaveUsed', 'AttendComment',
            'DefaultIn', 'DefaultOut', 'InRound', 'OutRound', 'LateRound', 'EarlyRound', 'ApplicatonStatus', 'Publish','Squ', '||'],//ActionName
        colModel: [
            { name: 'SI', index: 'SI', key: false, width: 20, hidden: true, editable: false },
            { name: 'CardCode', index: 'CardCode', key: false, width: 30, hidden: true, editable: false },
            { name: 'CardName', index: 'CardName', key: false, width: 20, hidden: true, editable: false },
            { name: 'Designation', index: 'Designation', key: false, width: 60, hidden: true, editable: false },
            { name: 'Division', index: 'Division', key: false, width: 60, hidden: true, editable: false },
            {
                name: 'AttendDate', index: 'AttendDate', key: false, width: 60, hidden: false, editable: false, formatoptions: {
                    newformat: 'd/m/Y'
                },
                align: "center" },
            { name: 'DayNme', index: 'DayNme', key: false, width: 40, hidden: false, editable: false },
            { name: 'YearName', index: 'YearName', key: false, width: 30, hidden: false, editable: false },
            { name: 'ShiftName', index: 'ShiftName', key: false, width: 20, hidden: false, editable: false },
            { name: 'TimeInAct', index: 'TimeInAct', key: false, width: 40, hidden: false, editable: false },
            { name: 'TimeOtAct', index: 'TimeOtAct', key: false, width: 40, hidden: false, editable: false },
            { name: 'AttendStatus', index: 'AttendStatus', key: false, width: 40, hidden: false, editable: false },
            { name: 'OT', index: 'OT', key: false, width: 40, hidden: true, editable: false },
            { name: 'OTWeekEnd', index: 'OTWeekEnd', key: false, width: 40, hidden: true, editable: false },
            { name: 'AttendOTExtra', index: 'AttendOTExtra', key: false, width: 40, hidden: true, editable: false },
            { name: 'LateAct', index: 'LateAct', key: false, width: 40, hidden: false, editable: false },
            { name: 'EarlyOutAct', index: 'EarlyOutAct', key: false, width: 40, hidden: false, editable: false },
            { name: 'AttendLeaveUsed', index: 'AttendLeaveUsed', key: false, width: 40, hidden: true, editable: false },
            { name: 'AttendComment', index: 'AttendComment', key: false, width: 40, hidden: true, editable: false },
            { name: 'DefaultIn', index: 'DefaultIn', key: false, width: 40, hidden: false, editable: false },
            { name: 'DefaultOut', index: 'DefaultOut', key: false, width: 40, hidden: false, editable: false },
            { name: 'InRound', index: 'InRound', key: false, width: 40, hidden: false, editable: false },
            { name: 'OutRound', index: 'OutRound', key: false, width: 40, hidden: false, editable: false },
            { name: 'LateRound', index: 'LateRound', key: false, width: 40, hidden: false, editable: false },
            { name: 'EarlyRound', index: 'EarlyRound', key: false, width: 40, hidden: false, editable: false },
            { name: 'ApplicatonStatus', index: 'ApplicatonStatus', key: false, width: 40, hidden: false, editable: false },
            {
                name: 'Publish', index: 'Publish', key: false, width: 40, hidden: false, editable: true, formatter: 'checkbox', align: 'center',
                editoptions: { value: 'true:false', defaultValue: 'false' }, edittype: 'checkbox' },
            { name: 'Squ', index: 'Squ', key: false, width: 40, hidden: false, editable: false },
            //{
            //    name: 'Authorize', index: 'Authorize', key: false, width: 40, hidden: false, editable: true, formatter: 'checkbox', align: 'center',
            //    editoptions: { value: 'true:false', defaultValue: 'false' }, edittype: 'checkbox'
            //},
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>";
                }, sortable: false, width: 30, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 3 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        //pager: "#pagger_FromList",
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
                JQGrid_Auth.jqGrid('editRow', rowid);

                return false;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
            //    location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);

            //var $this = $(this), ids = $this.JQGrid_FromList('getDataIDs'), i, l = ids.length;
            //for (i = 0; i < l; i++) {
            //    $this.JQGrid_FromList('editRow', ids[i], true);
            //}
        },
    });
}

function fnGetCompensatoryList(empid, year, month) {
    obj.fnGetDataFromController({
        url: rootPath + '/CompensatoryLeave/GetCompesatoryList',
        values: { 'empid': empid, 'year': parseInt(year), 'month': parseInt(month) },
        afterLoadFun: function (data) {
            for (i = 0; i < data.length; i++) {
                data[i].AttendDate = obj.date(data[i].AttendDate);//'01/06/2022'
            }
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
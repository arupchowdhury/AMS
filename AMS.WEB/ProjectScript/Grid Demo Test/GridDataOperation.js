var JQEmp;
var mydata = [];
var jq;

//'EmpCode', 'EmpName', 'Designation', 'DOB', 'IsActive', 'Salary'
var Mdata =
[
    { EmpCode: "1", EmpName: "sub grid item 1", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "2", EmpName: "sub grid item 2", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "3", EmpName: "sub grid item 3", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "4", EmpName: "sub grid item 4", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "5", EmpName: "sub grid item 5", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "6", EmpName: "sub grid item 6", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "7", EmpName: "sub grid item 7", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'},
    { EmpCode: "8", EmpName: "sub grid item 8", Designation: "Oficer",DOB:"1980-01-01",IsActive:'true',Salary:'40000'}
];

var grid_data =
    [
        { id: "1", name: "Desktop Computer", note: "note", stock: "Yes", ship: "FedEx", sdate: "2007-12-03" },
        { id: "2", name: "Laptop", note: "Long text ", stock: "Yes", ship: "InTime", sdate: "2007-12-03" },
        { id: "3", name: "LCD Monitor", note: "note3", stock: "Yes", ship: "TNT", sdate: "2007-12-03" },
        { id: "4", name: "Speakers", note: "note", stock: "No", ship: "ARAMEX", sdate: "2007-12-03" },
        { id: "5", name: "Laser Printer", note: "note2", stock: "Yes", ship: "FedEx", sdate: "2007-12-03" },
        { id: "6", name: "Play Station", note: "note3", stock: "No", ship: "FedEx", sdate: "2007-12-03" },
        { id: "7", name: "Mobile Telephone", note: "note", stock: "Yes", ship: "ARAMEX", sdate: "2007-12-03" },
        { id: "8", name: "Server", note: "note2", stock: "Yes", ship: "TNT", sdate: "2007-12-03" },
        { id: "9", name: "Matrix Printer", note: "note3", stock: "No", ship: "FedEx", sdate: "2007-12-03" },
        { id: "10", name: "Desktop Computer", note: "note", stock: "Yes", ship: "FedEx", sdate: "2007-12-03" },
        { id: "11", name: "Laptop", note: "Long text ", stock: "Yes", ship: "InTime", sdate: "2007-12-03" },
        { id: "12", name: "LCD Monitor", note: "note3", stock: "Yes", ship: "TNT", sdate: "2007-12-03" },
        { id: "13", name: "Speakers", note: "note", stock: "No", ship: "ARAMEX", sdate: "2007-12-03" },
        { id: "14", name: "Laser Printer", note: "note2", stock: "Yes", ship: "FedEx", sdate: "2007-12-03" },
        { id: "15", name: "Play Station", note: "note3", stock: "No", ship: "FedEx", sdate: "2007-12-03" },
        { id: "16", name: "Mobile Telephone", note: "note", stock: "Yes", ship: "ARAMEX", sdate: "2007-12-03" },
        { id: "17", name: "Server", note: "note2", stock: "Yes", ship: "TNT", sdate: "2007-12-03" },
        { id: "18", name: "Matrix Printer", note: "note3", stock: "No", ship: "FedEx", sdate: "2007-12-03" },
        { id: "19", name: "Matrix Printer", note: "note3", stock: "No", ship: "FedEx", sdate: "2007-12-03" },
        { id: "20", name: "Desktop Computer", note: "note", stock: "Yes", ship: "FedEx", sdate: "2007-12-03" },
        { id: "21", name: "Laptop", note: "Long text ", stock: "Yes", ship: "InTime", sdate: "2007-12-03" },
        { id: "22", name: "LCD Monitor", note: "note3", stock: "Yes", ship: "TNT", sdate: "2007-12-03" },
        { id: "23", name: "Speakers", note: "note", stock: "No", ship: "ARAMEX", sdate: "2007-12-03" }
    ];


$(function () {
    fnCaption('Grid Operation')
    LocalData();
    JQEmp = $('#JQEmp');
    PFTransDetails(JQEmp);
    //jq = $("#grid-table")
    //Grids(jq);
})

function LocalData() {
    $.ajax({
        url: '/Home/EmployeeList',
        type: 'GET',
        dataType: 'json',
        async: false,
        success: function (data) {
            mydata = data;
            //alert("AS")
        },
        error: function () {
            st.hideloading();
            //alert('error');
        }
    });
}
function PFTransDetails(JQEmp) {
    JQEmp.jqGrid({
        data: mydata,
        datatype: 'local',
        height: 250,
        colNames: ['EmpCode', 'EmpName', 'Designation', 'DOB', 'IsActive', 'Salary','||'],
        colModel: [
            { name: 'empCode', index: 'empCode', key: false, width: 80, hidden: false, editable: true },
            { name: 'empName', index: 'empName', key: false, width: 100, hidden: false, editable: true },
            { name: 'designation', index: 'designation', key: false, width: 100, hidden: false, editable: true },
            { name: 'dob', index: 'dob', width: 90, editable: true, sorttype: "date", unformat: pickDate },
            { name: 'isActive', index: 'isActive', key: false, width: 100, hidden: false, editable: true, edittype: "checkbox", editoptions: { value: "true:false" },unformat: aceSwitch, align: 'right' },
            { name: 'salary', index: 'salary', key: false, width: 100, hidden: false, editable: true, align: 'right' },
            {//_SIS, _TransId, _RefNum, _Accountcode, _Accountname, _Debit, _Credit, _Offsetacc, _Memo
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='ace-icon fa fa-check'  style='color:green'></a>|<a href='#' class='fa fa-undo' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        viewrecords: true,
        rowNum: 10,
        rowList: [10, 20, 30],
        pager: "#ppagger",
        caption: "Employee List",
        footerrow: true,
        multiselect: true,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQEmp.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQEmp.jqGrid('saveRowcustom', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQEmp.jqGrid('restoreRow', rowid);
                return false; // don't select the row on click
            };
        },
        loadComplete: function (data) {

            var newWidth = JQEmp.closest(".ui-jqgrid").parent().width()-5;
            JQEmp.jqGrid("setGridWidth", newWidth, true);

            //setTimeout(function () {
            //    var colSumTotalPFEmp = JQPFTransdetailsImp.jqGrid("getCol", 'EmpCont', false, 'sum');
            //    JQPFTransdetailsImp.jqGrid('footerData', 'set', { EmpCont: colSumTotalPFEmp.toFixed(2) });

            //    var colSumTotalPFCom = JQPFTransdetailsImp.jqGrid("getCol", 'ComCont', false, 'sum');
            //    JQPFTransdetailsImp.jqGrid('footerData', 'set', { ComCont: colSumTotalPFCom.toFixed(2) });

            //    var colSumTotalPFLoanDeduct = JQPFTransdetailsImp.jqGrid("getCol", 'LoanDeduct', false, 'sum');
            //    JQPFTransdetailsImp.jqGrid('footerData', 'set', { LoanDeduct: colSumTotalPFLoanDeduct.toFixed(2) });

            //    var colSumTotalPFLoanIntDeduct = JQPFTransdetailsImp.jqGrid("getCol", 'InterestDeduct', false, 'sum');
            //    JQPFTransdetailsImp.jqGrid('footerData', 'set', { InterestDeduct: colSumTotalPFLoanIntDeduct.toFixed(2) });

            //    var colTotalEmp = JQPFTransdetailsImp.jqGrid("getCol", 'CardCode', false, 'count');
            //    JQPFTransdetailsImp.jqGrid('footerData', 'set', { CardCode: colTotalEmp });

            //}, 1000);
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQEmp',
        Gridfooter: 'ppagger',
        edit: true,
        add: true,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}


function Grids(jq) {
    jq.jqGrid({
        data: grid_data,
        datatype: "local",
        height: 250,
        colNames: ['ID', 'Last Sales', 'Name', 'Stock', 'Ship via', 'Notes'],
        colModel: [
            { name: 'id', index: 'id', width: 60, sorttype: "int", editable: true },
            { name: 'sdate', index: 'sdate', width: 90, editable: true, sorttype: "date", unformat: pickDate },
            { name: 'name', index: 'name', width: 150, editable: true, editoptions: { size: "20", maxlength: "30" } },
            { name: 'stock', index: 'stock', width: 70, editable: true, edittype: "checkbox", editoptions: { value: "Yes:No" }, unformat: aceSwitch },
            { name: 'ship', index: 'ship', width: 90, editable: true, edittype: "select", editoptions: { value: "FE:FedEx;IN:InTime;TN:TNT;AR:ARAMEX" } },
            { name: 'note', index: 'note', width: 150, sortable: false, editable: true, edittype: "textarea", editoptions: { rows: "2", cols: "10" } }
        ],

        viewrecords: true,
        rowNum: 10,
        rowList: [10, 20, 30],
        pager: "#grid-pager",
        
       
    })
}


//switch element when editing inline
function aceSwitch(cellvalue, options, cell) {
    setTimeout(function () {
        $(cell).find('input[type=checkbox]')
            .addClass('ace ace-switch ace-switch-5')
            .after('<span class="lbl"></span>');
    }, 0);
}
function pickDate(cellvalue, options, cell) {
    setTimeout(function () {
        $(cell).find('input[type=text]')
            .datepicker({ format: 'dd-mm-yyyy', autoclose: true });
    }, 0);
}
//.datepicker({ format: 'yyyy-mm-dd', autoclose: true });
var obj = new CT_ManinController();
var JQGrid_Dept;
var JQGrid_FromList;
var DeptData = [];
var FromData = [];
$(function () {

    JQGrid_Dept = $('#JQGrid_Dept');
    fnJQList_Dept(JQGrid_Dept);
    setTimeout(function () {
        fnGridData_Dept();
    }, 100);

    JQGrid_FromList = $('#JQGrid_FromList');
    fnJQList_From(JQGrid_FromList);

    $('#fresh').click(function () {
        fnFresh();
    })

    $('#update').click(function (e) {
        e.preventDefault();

        var rowIds = JQGrid_FromList.jqGrid('getDataIDs');       
        var formlist = [];
        for (var i = 0, len = rowIds.length; i < len; i++) {
            JQGrid_FromList.jqGrid('saveRowcustom', rowIds[i])
            formlist.push(JQGrid_FromList.jqGrid("getRowData", rowIds[i]));
        }
        try {
            obj.fnPost({
                url: rootPath + '/FromSettings/UpdateSettings',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    if (formlist.length === 0) {
                        fnHideLoading();
                        fnError("list must be non empty.");
                        throw ("list must be non empty.")
                    }
                    else {

                        obj.fnaddListWithForm(formdata, formlist, 'fromlist');
                        obj.fnaddFormData(formdata,parseInt($('#DeptId').val()), 'DeptId');
                    }
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {
                        fnFresh();                       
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
    })
    
});
function fnFresh() {
    $('#DeptId').val('');
    JQGrid_FromList.jqGrid("clearGridData", true);
}
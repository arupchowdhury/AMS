var obj = new CT_ManinController();

var JQGrid_FromList;
var JQGrid_AppStage;
var FromData = [];
var ApprovalStage = [];
$(function () {
    option = 0;
    JQGrid_FromList = $('#JQGrid_FromList');
    fnJQList_From(JQGrid_FromList);
    $('#Dept').change(function (e) {
        e.preventDefault();
        fnRefreshForm();
        var deptid = $(this).val();
        fnGridData_From(parseInt(deptid));
    })
    JQGrid_AppStage = $('#JQGrid_AppStage');
    fngetAllOptions();
    setTimeout(function () {
        fnJQList_Stage(JQGrid_AppStage);
    }, 1000);

    $('#update').click(function (e) {
        e.preventDefault();

        var rowIds = JQGrid_AppStage.jqGrid('getDataIDs');
        var newlist = [];
        for (var i = 0, len = rowIds.length; i < len; i++) {
            JQGrid_AppStage.jqGrid('saveRowcustom', rowIds[i])
            newlist.push(JQGrid_AppStage.jqGrid("getRowData", rowIds[i]));
        }
        try {
            obj.fnPost({
                url: rootPath + '/ApprovalSettings/UpdateApproval',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    if (newlist.length === 0) {
                        fnHideLoading();
                        fnError("list must be non empty.");
                        throw ("list must be non empty.")
                    }
                    else {

                        obj.fnaddListWithForm(formdata, newlist, 'settings');
                        obj.fnaddFormData(formdata, parseInt($('#Id').val()), 'Id');
                    }
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {
                        fnRefreshForm();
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

});

function fnRefreshForm() {
    //obj.fnResetFormControl();
    $('#DeptId').val('');
    $('#Id').val('');
    JQGrid_FromList.jqGrid("clearGridData", true);
    JQGrid_AppStage.jqGrid("clearGridData", true);
    fngetAllOptions();
    //fncboCar();
    //fncboExpenseHead();
    //fncboJournalType();
}


var obj = new CT_ManinController();
var JQGrid_FromList;
var JQGrid_Auth;
var FromData = [];
var AuthData = [];
$(function () {
    option = 1;
    var empid = $('#empid').val();
    $('#Emp').val(empid);
    JQGrid_FromList = $('#JQGrid_FromList')
    JQGrid_Auth = $('#JQGrid_Auth')
    fnJQList_From(JQGrid_FromList);
    fnJQList_Auth(JQGrid_Auth);
    setTimeout(function () {
        fnGridData_From_1(empid);
    }, 1000);

    $('#update').click(function (e) {
        e.preventDefault();

        var rowIds = JQGrid_Auth.jqGrid('getDataIDs');
        var newlist = [];
        for (var i = 0, len = rowIds.length; i < len; i++) {
            JQGrid_Auth.jqGrid('saveRowcustom', rowIds[i])
            newlist.push(JQGrid_Auth.jqGrid("getRowData", rowIds[i]));
        }
        try {
            obj.fnPost({
                url: rootPath + '/FormAuthorization/FormAuth',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    if (newlist.length === 0) {
                        fnHideLoading();
                        fnError("list must be non empty.");
                        throw ("list must be non empty.")
                    }
                    else {

                        obj.fnaddListWithForm(formdata, newlist, 'usersActions');
                        obj.fnaddFormData(formdata, $('#empid').val(), 'usercode');
                    }
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {
                        //fnRefreshForm();
                        JQGrid_Auth.jqGrid("clearGridData", true);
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
    //$('#DeptId').val('');
   //$('#Id').val('');
    JQGrid_Auth.jqGrid("clearGridData", true);
    ////JQGrid_AppStage.jqGrid("clearGridData", true);
    fngetAllOptions();
}
var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
var format;
var flag = 0;
var printflag = 0;
$(document).ready(function () {
    fnCaption('Update access permission');
    //obj.pickDate();
    //alert($('#RefUserCode').val())
    //fnRefreshForm()
    Menu($('#RefUserCode').val());
    setTimeout(function () {
        $('#demo_menu').easytree();
    }, 1000);
    
    $(document).on('click', 'span a', function () {
        //alert($(this).attr('href').replace('#/', '') + '---' + $('#RefUserCode').val())
        var menu_code = $(this).attr('href').replace('#/', '');
        if (menu_code !== '/Home/Home') {
          
            Menu_obj($('#RefUserCode').val(), menu_code)
        }
    });

    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Registration/Authorization',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
            },
            afterSaveEvent: function (data) {
                if (data === 0) {
                    $('#demo_menu').html("");
                    Menu($('#RefUserCode').val());
                    setTimeout(function () {
                        $('#demo_menu').easytree();
                    }, 1000);
                    var vals = $('#RefUserCode').val();
                    var SI = $('#SI').val();
                    fnRefreshForm();
                    $('#RefUserCode').val(vals);
                    $('#SI').val(SI);
                    fnSuccess("Data has been saved successfully.")
                }
                else {
                    fnError(data);
                }
            },
            errorSaveEvent: function (err) {
                fnError(err);
            }
        });
    });
    $('#updateonly').click(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Registration/Authorization',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
            },
            afterSaveEvent: function (data) {
                if (data === 0) {                    
                    //fnRefreshForm();
                    fnSuccess("Data has been saved successfully.")
                }
                else {
                    fnError(data);
                }
            },
            errorSaveEvent: function (err) {
                fnError(err);
            }
        });
    });
});

function Menu(usercode) {
    obj.fnGetDataFromController({
        url: rootPath + '/Registration/MenuStr',
        values: { 'usercode': parseInt(usercode)},
        afterLoadFun: function (data) {
            $('#demo_menu').append(data);
        }
    });
}

function Menu_obj(usercode, actionid) {
    obj.fnGetDataFromController({
        url: rootPath + '/Registration/PermissionObj',
        values: { 'usercode': parseInt(usercode), 'actionid': parseInt(actionid)},
        afterLoadFun: function (data) {
            $('#RefActionCode').val(data.ActionId);
            //$('#MenuName').html("")
            $('#SI').val(data.SI);
            $('#MenuName').val(data.DisplayName);

            if (data.Authorize !== "Authorize") {
                $('#IsAuthorize').prop('checked', false)
            }
            else {
                $('#IsAuthorize').prop('checked', true)
            }
        }
    });
}

function fnRefreshForm() {
    obj.fnResetFormControl();
}
var obj = new CT_ManinController();
$(function () {
    var usertype;
    $('#Registration_UserType').click(function () {
        usertype = $(this).val();       
    }).change(function (e) {
        if ($(this).val() === '1') {
            $(this).val(usertype);
        }
    });
})
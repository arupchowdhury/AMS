var obj = new CT_ManinController();
$(function () {
    //alert(rootPath + '/Home/LeftMenuString')
    obj.fnGetDataFromController({
        url: rootPath + '/Home/LeftMenuString',
        values: {},
        afterLoadFun: function (data) {
            //alert(data)
            $('#leftmenu').append(data);
        },
    });
    $('#main-container').css('height', $(window).innerHeight() - 110);
    $('#contenbody').css('height', $('#main-container').innerHeight() - 45);
    $('#main-container').css('width', $(window).innerWidth() - 5);

});
var obj = new CT_ManinController();
var JQGrid_Emp;
var mydata = [];
var pageid = 2;
var url_1 = rootPath + '/Registration/UpdateUser?usercode=';
var url_2 = rootPath + '/Registration/Authorization?usercode=';
$(function () {
    JQGrid_Emp = $('#JQGrid_Emp');
    fnJQList_Emp(JQGrid_Emp);
    setTimeout(function () {
        fnGridData_From(rootPath + '/Registration/Employee');
    }, 1000)
});
var obj = new CT_ManinController();
var JQGrid_Emp;
var mydata = [];
var pageid = 1;
var url_1 = rootPath + '/FormAuthorization/FormAuth?id=';

$(function () {
    JQGrid_Emp = $('#JQGrid_Emp');
    fnJQList_Emp(JQGrid_Emp);
    setTimeout(function () {
        fnGridData_From(rootPath + '/FormAuthorization/GetEmployeeList');
    }, 1000)
});
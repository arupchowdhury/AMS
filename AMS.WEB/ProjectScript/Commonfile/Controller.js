function CT_ManinController() {
    //==========Form Submitt===========
    this.fnPost = function (object) {
        var formdata = new FormData(object.form);
        var result = object.beforeSaveEvent(formdata);
        $.ajax({
            url: object.url,
            type: 'POST',
            data: formdata,
            contentType: false,
            cache: false,
            processData: false,
            async: false,
            success: function(data) {
                object.afterSaveEvent(data);
                return false;
            },
            error: function(data) {
                object.errorSaveEvent(data);
                return false;
            }
        });
    };
    //==================== Post custom object===========
    this.fnPostCustomObj = function (object) {
        var postObj = object.beforeSaveEvent();
        if (postObj !== '') {
            $.ajax({
                url: object.url,
                type: 'POST',
                data: postObj,
                dataType: 'json',
                async: false,
                success: function(data) {
                    object.afterSaveEvent(data);
                },
                error: function(data) {
                    object.afterErrorEvent(data);
                }
            });
        } else {
            object.EmptyObject(object);
        }
        
    };
    //================ Get Data From Controller==================
    this.fnGetDataFromController = function (object) {
        
        fnLoadding();
        setTimeout(function () {
            if (object.values ==='empty') {
                $.ajax({
                    url: object.url,
                    //headers: { 'authToken': 'abcd123xyz' },
                    type: 'POST',
                    dataType: 'json',
                    async: false,
                    success: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    },
                    error: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    }
                });
            }
            else if (object.values) {
                $.ajax({
                    url: object.url,
                    type: 'POST',
                    data: object.values,
                    dataType: 'json',
                    async: false,
                    success: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    },
                    error: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    }
                });
            }
        }, 1000);



    }

    //================= Retrive List Data (Handler)=============
    this.fnPostHandler = function (object) {
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                object.GetResultList(data);
            },
            error: function (data) {
                object.ErrorMessage(data);
            }
        });
    };
    //===============Retrive Jason List (Handler)======================
    this.fnPostHandlerJsonParse = function (object) {
        var result = [];
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                for (i = 0; i < data.length; i++) {
                    var obj = JSON.parse(data[i]);
                    result.push(obj);
                }
                object.GetJsonResultList(result);
            },
            error: function (data) {
                object.ErrorMessage(data.responseText);
            }
        });
    };
    //==================== Bind Json Array with Form object====================
    this.fnaddListWithForm = function(formdata, list, objectname) {
        for (index = 0; index < list.length; ++index) {
            for (var key in list[index]) {
                var value = list[index][key];
                formdata.append(objectname + '[' + index + '].' + key, value);
            }
        }
        return formdata;
    };
    this.fnaddFormData = function (formdata, field, fieldname) {        
        formdata.append(fieldname, field);
    }
    //=====================  Reset form control====================
    this.fnResetFormControl = function() {
        $('form').find('input:hidden,input:text, input:password, input:file, select, textarea').val('');
        $('form').find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
        $('form').find('select, textarea').empty();
    };
    //==================== Load combo box for view bag/view date/tempdata=====================
    this.fnComboBoxViewBag = function(object) {
        object.select.empty();
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function(data) {
                $.each(data,
                    function(i, item) {
                        object.select.append('<option value="' + data[i].Value + '">' + data[i].Text + '</option>');
                    });
            }
        });
    };

    //====================== Load combobox ============================
    this.fnComboBox = function(object) {
        object.select.empty();
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function(data) {
                select.append('<option value="">"' + object.text + '"</option>');
                $.each(data,
                    function(i, item) {
                        object.select.append('<option value="' + data[i].key + '">' + data[i].val + '</option>');
                    });
            }
        });
    };

    this.fnJQGridDropDownMvcCT = function (object) {
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            async: false,
            success: function (data) {
                var res = {};
                for (i = 0; i < data.length; i++) {
                    res[data[i].Value] = data[i].Text;
                }
                object.afterLoadFun(res);
                ///return res;
            },
        });
    }
    //================= HTML Finder (with cutom fields)==================
    this.fnFinderCustFields = function(object) {

    };
    //================= HTML Finder(with default fields)=================
    this.fnFinderDefault = function(object) {
        selectedValue = {};
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.values,
            dataType: 'json',
            async: false,
            success: function (data) {
                //*********************Modal*****************************
                var $textAndPic = '';
                $textAndPic = $('<div style="overflow-y:scroll;width:100%;max-height:400px;min-height:100px;"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control" style=";width:100%;top: 5;" >';
                $textAndPic.append(txtsearch);

                $textAndPic.append(data);
                $('table#tableDataA').css('table-layout', 'auto')
                $('table#tableDataA').css('width', '100%')
                //*************************************************** Text
                //$('#tableData tr').click(function (event) {
                //    alert($(this).attr('id')); //trying to alert id of the clicked row 
                //});
                BootstrapDialog.show({
                    title: object.Caption,
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            for (i = 0; i < $('.table tr').find('th').length; i++) {
                                selectedValue[$('.table tr').find('th')[i].innerText] = $(".table tr.selected").find("td").eq(i).html();
                            }
                            //for (var j = 0; j < object.ColumnId.length; j++) {
                            //    selectedValue[object.ColumnId[j].id] = $(".table tr.selected").find("td").eq(j).html();
                            //}
                            if (selectedValue !== null)
                                object.CallBackRowdata(selectedValue);
                            dialogRef.close();
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    e.stopImmediatePropagation();
                    //$(this).removeClass('selected');
                    $(this).addClass('selected').siblings().removeClass('selected');
                    return false;
                });


                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                });

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableDataA");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
            }
        });
    };
    //===============================
    this.pickDate=function(cellvalue, options, cell) {
        setTimeout(function () {
            $(cell).find('input[type=text]')
                .datepicker({ format: 'dd-mm-yyyy', autoclose: true });
        }, 0);
    }
}
$(document).ready(function () {
//***************************************************************************************************
    function visibleTableFeatures(table$, isDialog) {
        var dialogFeatures,
            dialogFeaturesInfo,
            tableFeatures,
            rows = table$.find('tr');

        if (isDialog) {
            dialogFeatures = $('.dialog-features');
            dialogFeaturesInfo = $('.dialog-features-info');

            if (rows.length === 0) {
                dialogFeatures.addClass('display-n');
                dialogFeaturesInfo.removeClass('display-n')
            } else {
                dialogFeatures.removeClass('display-n');
                dialogFeaturesInfo.addClass('display-n')
            }
        } else {
            tableFeatures = $('.table-features');

            if (rows.length === 0) {
                tableFeatures.addClass('display-n');
            } else {
                tableFeatures.removeClass('display-n');
            }
        }

        $.each(rows, function (index, element) {
            $(element).removeClass('rowColor');

            if (index % 2 === 1) {
                $(element).addClass('rowColor');
            }
        });
    }

    function getFeaturesTable() {
        return catalogFeaturesTable$ = $('.catalog-features-table tbody');
    }

    function eventRemoveFeatures() {
        $('.features-remove-button').on('click', function (e) {
            $(e.target).parents('tr').remove();
            visibleTableFeatures(getFeaturesTable());
        });
    }

    function AddFeaturesTable(catalogFeaturesTable$) {
        var row$,
            selectorCheckboxes$ = $('.catalog-features .catalog-features-checkbox:checked');

        selectorCheckboxes$.each(function (index, element) {
            row$ = $(element).parents('tr')
                .removeClass('rowColor')
                .addClass((index % 2 === 0 ? "pos" : "rowColor"))
                .append('<td class="catalog-features-remove"><div class="features-remove-button">-</div></td>');

            row$.find('.catalog-features-cell').remove();
            catalogFeaturesTable$.append(row$);

            visibleTableFeatures(catalogFeaturesTable$);
        });

        eventRemoveFeatures();
    }

    function AddFeaturesDialog(data, catalogFeatures$, catalogFeaturesTableRows$) {
        var arrayFeaturesId = [],
            id$ = $('#Id');

        $.each(catalogFeaturesTableRows$, function (index, element) {
            var idFeatures = parseInt($(element).find('.id-features').val());

            arrayFeaturesId.push(idFeatures);
        });

        $.each(data, function (index, element) {
            var result = $.grep(arrayFeaturesId, function (e) { return e == element.Id; });

            if (result.length === 0) {
                catalogFeatures$.append('<tr class="' + (index % 2 === 0 ? "pos" : "rowColor")
                    + '"><td class="display-n"><input class="id-features" type="hidden" name="features-'
                    + element.Id + '" value='
                    + element.Id + ' /></td><td class="catalog-features-cell"><input class="catalog-features-checkbox" type="checkbox" name="'
                    + element.Id + '" /></td><td class="Cell_155">'
                    + (id$ !== undefined ? '<a href="/admin/Articles/ViewsFeatures/' + element.Id + '?idItem=' + id$.val() + '">' + element.Name + '</a>' : element.Name) + '</td><td class="Cell_155">'
                    + element.Value + '</td></tr>');
            }
        });
    }

    function initializeDialog(catalogFeaturesTable$) {
        var dialogConfirm = $("#dialog-confirm"),
            tr = $('#catalog-features-tr'),
                add = tr.attr('data-tr-yes'),
                cancel = tr.attr('data-tr-cancel');

        dialogConfirm.dialog({
            resizable: false,
            height: "auto",
            maxHeight: 800,
            width: 722,
            modal: true,
            buttons: {
                [add]: function () {
                    AddFeaturesTable(catalogFeaturesTable$);

                    $(this).dialog("close");
                },
                [cancel]: function () {
                    $(this).dialog("close");
                }
            }
        });
    }

    $('#articles-features-add').on('click', function (e) {
        var catalogFeatures$ = $('.catalog-features tbody').empty(),
            catalogFeaturesTable$ = getFeaturesTable(),
            catalogFeaturesTableRows$ = catalogFeaturesTable$.find('tr');

        $.ajax({
            url: "/Articles/GetFeatures",
            type: "GET",
            success: function (data) {
                AddFeaturesDialog(data, catalogFeatures$, catalogFeaturesTableRows$);
                visibleTableFeatures(catalogFeatures$, true);
                initializeDialog(catalogFeaturesTable$);
            }
        });
    });

    eventRemoveFeatures();

    var tableFeatures$ = $('.table-features');

    if (tableFeatures$.find('td').length === 0) {
        tableFeatures$.addClass('display-n');
    }

//***************************************************************************************************

	$("#deleted-button").click(function (e) {
	    //return confirm("Вы действительно хотите удалить данный объект?");
	    return confirm($(e.target).attr('data-tr'));
	});

	$("#russian").addClass('select-link');

	if ($("#StatusDropDownList").val() != null)
		$("#StatusDropDownList").selectBox();

	$(".date-field").datepicker($.datepicker.regional["ru"]);

    var tr = $('#tr'),
        deleteMessage = tr.attr('data-tr-category-delete'),
        deleteInfo = tr.attr('data-tr-delete'),
        yes = tr.attr('data-tr-yes'),
        no = tr.attr('data-tr-no'),
        cancel = tr.attr('data-tr-cancel');

	$(function () {
	    $('.deleted').click(function (e) {
	        e.preventDefault();
	        var dialog = $(deleteMessage).dialog({
	            title: deleteInfo,
	            buttons: {
	                [yes]: function () {
	                    $('#deleteAll span').trigger('click');
	                },
	                [no]: function () {
	                    $('#delete span').trigger('click');
	                },
	                [cancel]: function () {
	                    dialog.dialog('close');
	                }
	            }
	        });
	    });
	});

	var idCategory = "#CategoryForm";

	if ($(idCategory).length !== 0) {
	    $('.image-upload-btn').on('click', function (e) {
                    $('.image-upload').trigger('click');

                    $('#fileInput').change(function (e) {
                        var fileInput = e.target,
                            formData = new FormData();

                        formData.append('file', fileInput.files[0]);

                        var xhr = new XMLHttpRequest();
                        xhr.open('POST', '/Articles/Upload');
                        xhr.send(formData);
                        xhr.onreadystatechange = function (e) {
                            if (xhr.readyState === 4 && xhr.status === 200) {
                                $('.image-wrapper').empty()
                                    .append(
                                        '<img class="item-img max-width-300px max-height-300px" src="data:image/jpeg;base64,' +
                                        xhr.responseText + '"/>');
                            }
                        }
                    });
                });
	}

    if ($("#ArticlesForm").length !== 0) {

        $('input[type="radio"]').click(function (e) {
            $('#IdMainPhotos').val($(e.target).attr('value'));
        });

        for (var pos = 1; pos <= 3; pos++) {
            $('.image-upload-btn-' + pos).on('click',
                function(e) {
                    var pos = $(e.target).data('pos');

                    $('.image-upload-' + pos).trigger('click');

                    $('#fileInput-' + pos).change(function(e) {
                        var fileInput = e.target,
                            formData = new FormData(),
                            articlesForm = $("#ArticlesForm");

                        formData.append('file', fileInput.files[0]);

                        var xhr = new XMLHttpRequest();
                        xhr.open('POST', '/Articles/Upload');
                        xhr.send(formData);
                        xhr.onreadystatechange = function(e) {
                            if (xhr.readyState === 4 && xhr.status === 200) {
                                $('.image-wrapper-' + pos).empty()
                                    .append(
                                        '<img class="item-img max-width-300px max-height-300px" src="data:image/jpeg;base64,' +
                                        xhr.responseText +
                                        '"/>');

                                if (articlesForm.length >= 1) {
                                    articlesForm.validate().element("#fileInput-" + pos);
                                }
                            }
                        }
                    });
                });
        }
    }
});

function cancel() {
	history.go(-1);
}

function selectLanguage(value) {
	$('#SelectLanguageHiddenId').val(value);
    $("#russian, #english, #germany").removeClass('select-link');

	if (value == 'ru')
		$("#russian").addClass('select-link');
	else if (value == 'en')
        $("#english").addClass('select-link');
	else if (value == 'de')
	    $("#germany").addClass('select-link');

}

function submitArticlesFilterForm() {
	$("#ArticlesFilterForm").submit();
}

function submitNewsFilterForm() {
	$("#NewsFilterForm").submit();
}

function expandFilter(value) {
	if (value == 1) {
		$('.filter').toggle(
			function () {
				$("#expand-button").html('<img src="/areas/admin/content/images/minus.png" />');
				$('.filter').slideDown(500);
				$("#filter-content").height(120);
				$('#ExpandValueHidden').val(true);
				$("#expand-button").attr("href", "javascript:expandFilter(2);");
			});
	} else if (value == 2) {
		$('.filter').toggle(
			function () {
				$("#expand-button").html('<img src="/areas/admin/content/images/plus.png" />');
				$('.filter').slideUp(500);
				$("#filter-content").height(30);
				$('#ExpandValueHidden').val(false);
				$("#expand-button").attr("href", "javascript:expandFilter(1);");
			}
		);
	}
}

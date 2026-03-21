var msgRequired;

$(document).ready(function () {

    msgRequired = jQuery.validator.messages.required;
    
	/* Login */
	$("#LogOnForm").validate({
		rules: {
			Login: { required: true },
			Password: { required: true }
		},
		messages: {
			Login: {
				required: msgRequired
			},
			Password: {
				required: msgRequired
			}
		},
		errorPlacement: function (error, element) {
			$(element).addClass("error-field-border");
			$(".errormsg", $(element).parent()).html(error).show();
		},
		unhighlight: function (element) {
			$(element).removeClass("error-field-border");
			$(".errormsg", $(element).parent()).hide();
		}
	});

	$("#log-on-submit").click(function () {
		$("#LogOnForm").submit();
	});

    /* Category */
	if ($("#CategoryForm").length !== 0) {
	    var rules = {
	        TitleTextBox: { required: true },
	        HtmlTextArea: { required: true }
	    };

	    var messages = {
	        TitleTextBox: {
	            required: msgRequired
	        },
	        HtmlTextArea: {
	            required: msgRequired
	        }
	    };

	    $("#CategoryForm").validate({
	        ignore: [],
	        rules,
            messages,
	            errorPlacement: function(error, element) {
                $(element).addClass("error-field-border");
	                $(".errormsg", $(element).parent()).html(error).show();
	            },
	        highlight: function (element, errorClass, validClass) {
	            $(".errormsg", $(element).parent()).show();
	        },
	        unhighlight: function (element) {
	            $(element).removeClass("error-field-border");
	            $(".errormsg", $(element).parent()).hide();
	        }
	    });

	    $("#category-submit").click(function () {
	        $("#CategoryForm").submit();
	    });

	    window.onload = function () {
	        var idHtml = "HtmlTextAreaId",
                html = tinyMCE.getInstanceById(idHtml);

	        if (html != undefined) {
	            html.onKeyUp.add(function (e) {
	                $('#' + idHtml).val(e.getContent());
	                $("#CategoryForm").validate().element("#" + idHtml);
	            });
	        }
	    }
	}

	/* News */
	$("#NewForm").validate({
		rules: {
			TitleTextArea: { required: true },
			DescriptionTextArea: { required: true }
		},
		messages: {
			TitleTextArea: {
				required: msgRequired
			},
			DescriptionTextArea: {
				required: msgRequired
			}
		},
		errorPlacement: function (error, element) {
			$(element).addClass("error-field-border");
			$(".errormsg", $(element).parent()).html(error).show();
		},
		unhighlight: function (element) {
			$(element).removeClass("error-field-border");
			$(".errormsg", $(element).parent()).hide();
		}
	});

	$("#new-submit").click(function () {
		var title = tinyMCE.get("TitleTextAreaId").getContent();
		var description = tinyMCE.get("DescriptionTextAreaId").getContent();

		$('#TitleTextAreaId').val(title);
		$('#DescriptionTextAreaId').val(description);
	
		$("#NewsForm").submit();
	});

    /* Articles */

	if ($("#ArticlesForm").length !== 0) {
	    var rules = {
	            TitleTextBox: { required: true },
	            DescriptionTextArea: { required: true },
	            TechnologyDescriptionTextArea: { required: true }
	    };

	    var messages = {
	        TitleTextBox: {
	            required: msgRequired
	        },
	        DescriptionTextArea: {
	            required: msgRequired
	        },
	        TechnologyDescriptionTextArea: {
	            required: msgRequired
	        },
	        FileNameTextBox: {
	            required: msgRequired
	        }
	    };

	    for (var pos = 1; pos <= 3; pos++) {
	        rules['FileNameTextBox' + pos] = { required: true };
	        messages['FileNameTextBox' + pos] = { required: msgRequired };
	    }

        $("#ArticlesForm").validate({
            ignore: [],
            rules,
            messages,
            errorPlacement: function(error, element) {
                $(element).addClass("error-field-border");
                $(".errormsg", $(element).parent()).html(error).show();
            },
            highlight: function(element, errorClass, validClass) {
                $(".errormsg", $(element).parent()).show();
            },
            unhighlight: function(element) {
                $(element).removeClass("error-field-border");
                $(".errormsg", $(element).parent()).hide();
            }
        });

        $("#articles-submit").click(function() {
            $("#ArticlesForm").submit();
        });

        window.onload = function() {
            var idDescription = "DescriptionTextAreaId",
                idTechnologyDescription = "TechnologyDescriptionTextAreaId",
                description = tinyMCE.getInstanceById(idDescription),
                technologyDescription = tinyMCE.getInstanceById(idTechnologyDescription);

            if (description != undefined) {
                description.onKeyUp.add(function(e) {
                    $('#' + idDescription).val(e.getContent());
                    $("#ArticlesForm").validate().element("#" + idDescription);
                });
            }

            if (technologyDescription != undefined) {
                technologyDescription.onKeyUp.add(function(e) {
                    $('#' + idTechnologyDescription).val(e.getContent());
                    $("#ArticlesForm").validate().element("#" + idTechnologyDescription);
                });
            }
        }
    }
});

/*Presentations*/

$("#PresentationsForm").validate({
	rules: {
		TitleTextArea: { required: true },
		DescriptionTextArea: { required: true }
	},
	messages: {
		TitleTextArea: {
			required: msgRequired
		},
		DescriptionTextArea: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#presentations-submit").click(function () {
	var title = tinyMCE.get("TitleTextAreaId").getContent();
	var description = tinyMCE.get("DescriptionTextAreaId").getContent();

	$('#TitleTextAreaId').val(title);
	$('#DescriptionTextAreaId').val(description);

	$("#PresentationsForm").submit();
});

/*Educations*/

$("#EducationsForm").validate({
	rules: {
		TitleTextArea: { required: true },
		DescriptionTextArea: { required: true }
	},
	messages: {
		TitleTextArea: {
			required: msgRequired
		},
		DescriptionTextArea: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#educations-submit").click(function () {
	var title = tinyMCE.get("TitleTextAreaId").getContent();
	var description = tinyMCE.get("DescriptionTextAreaId").getContent();

	$('#TitleTextAreaId').val(title);
	$('#DescriptionTextAreaId').val(description);

	$("#EducationsForm").submit();
});

/*Educations*/

$("#HtmlContentsForm").validate({
	rules: {
		UrlCodeTextBox: { required: true },
		NameTextBox: { required: true },
		TitleTextArea: { required: true },
		HtmlTextArea: { required: true }
	},
	messages: {
		UrlCodeTextBox: {
			required: msgRequired
		},
		NameTextBox: {
			required: msgRequired
		},
		TitleTextArea: {
			required: msgRequired
		},
		HtmlTextArea: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#html-contents-submit").click(function () {
	var title = tinyMCE.get("TitleTextAreaId").getContent();
	var html = tinyMCE.get("HtmlTextAreaId").getContent();

	$('#TitleTextAreaId').val(title);
	$('#HtmlTextAreaId').val(html);

	$("#HtmlContentsForm").submit();
});

/*Directory*/

$("#DirectoryForm").validate({
	rules: {
		DirectoryNameTextBox: { required: true }
	},
	messages: {
		DirectoryNameTextBox: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#directory-submit").click(function () {
	$("#DirectoryForm").submit();
});

/*Files*/

$("#FilesForm").validate({
	rules: {
		FileNameTextBox: { required: true }
	},
	messages: {
		FileNameTextBox: {
			required: msgRequired
		}
},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#files-submit").click(function () {
	$("#FilesForm").submit();
});

/*SocialButtons*/
$("#SocialButtonsForm").validate({
	rules: {
		SocialNameTextBox: { required: true },
		SocialOrderTextBox: { required: true, number: true }
	},
	messages: {
		SocialNameTextBox: {
			required: msgRequired
		},
		SocialOrderTextBox: {
			required: msgRequired,
			number: "Используйте только цифры"
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#social-buttons-submit").click(function () {

	$("#SocialButtonsForm").submit();
});

/*HomeServiceButtons*/

$("#HomeServiceButtonForm").validate({
	rules: {
		HomeServiceButtonNameTextBox: { required: true },
		HomeServiceButtonTitleRuTextBox: { required: true },
		HomeServiceButtonTitleEnTextBox: { required: true },
		HomeServiceButtonReferenceTextBox: { required: true },
		HomeServiceButtonOrderTextBox: { required: true, number: true },
		HomeServiceButtonImagePathTextBox: { required: true },
		HomeServiceButtonImageHoverPathTextBox: { required: true }
	},
	messages: {
		HomeServiceButtonNameTextBox: {
			required: msgRequired
		},
		HomeServiceButtonTitleRuTextBox: {
			required: msgRequired
		},
		HomeServiceButtonTitleEnTextBox: {
			required: msgRequired
		},
		HomeServiceButtonReferenceTextBox: {
			required: msgRequired
		},
		HomeServiceButtonOrderTextBox: {
			required: msgRequired,
			number: "Используйте только цифры"
		},
		HomeServiceButtonImagePathTextBox: {
			required: msgRequired
		},
		HomeServiceButtonImageHoverPathTextBox: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#service-button-submit").click(function () {
	$("#HomeServiceButtonForm").submit();
});

$("#HomeServiceButtonEditForm").validate({
	rules: {
		HomeServiceButtonNameTextBox: { required: true },
		HomeServiceButtonTitleRuTextBox: { required: true },
		HomeServiceButtonTitleEnTextBox: { required: true },
		HomeServiceButtonReferenceTextBox: { required: true },
		HomeServiceButtonOrderTextBox: { required: true, number: true }
	},
	messages: {
		HomeServiceButtonNameTextBox: {
			required: msgRequired
		},
		HomeServiceButtonTitleRuTextBox: {
			required: msgRequired
		},
		HomeServiceButtonTitleEnTextBox: {
			required: msgRequired
		},
		HomeServiceButtonReferenceTextBox: {
			required: msgRequired
		},
		HomeServiceButtonOrderTextBox: {
			required: msgRequired,
			number: "Используйте только цифры"
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#service-button-submit").click(function () {
	$("#HomeServiceButtonEditForm").submit();
});


/*Users*/
$("#UsersForm").validate({
	rules: {
		OldPasswordTextBox: { required: true },
		NewPasswordTextBox: { required: true },
		ConfirmPasswordTextBox: { required: true }
	},
	messages: {
		OldPasswordTextBox: {
			required: msgRequired
		},
		NewPasswordTextBox: {
			required: msgRequired
		},
		ConfirmPasswordTextBox: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#users-submit").click(function () {
	$("#UsersForm").submit();
});

/*Navigations*/
$("#NavigationForm").validate({
	rules: {
		Level1TextBox: { required: true },
		UrlCodeTextBox: { required: true },
	},
	messages: {
		Level1TextBox: {
			required: msgRequired
		},
		UrlCodeTextBox: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#navigation-submit").click(function () {
	$("#NavigationForm").submit();
});


/*Settings*/

$("#SettingsForm").validate({
	rules: {
		NameTextBox: { required: true },
		CodeTextBox: { required: true },
		ValueTextArea: { required: true }
	},
	messages: {
		NameTextBox: {
			required: msgRequired
		},
		CodeTextBox: {
			required: msgRequired
		},
		ValueTextArea: {
			required: msgRequired
		}
	},
	errorPlacement: function (error, element) {
		$(element).addClass("error-field-border");
		$(".errormsg", $(element).parent()).html(error).show();
	},
	unhighlight: function (element) {
		$(element).removeClass("error-field-border");
		$(".errormsg", $(element).parent()).hide();
	}
});

$("#settings-submit").click(function () {
	var value = tinyMCE.get("ValueTextAreaId").getContent();

	$('#ValueTextAreaId').val(value);
	$("#SettingsForm").submit();
});

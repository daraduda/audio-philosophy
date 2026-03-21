$(document).ready(function() {
	GetDetailItems();
});

function GetDetailItems() {
	var itemsId = $("#ItemsIdHidden").val();

    $.ajax({
		url: host + 'api/v1/items/getitems/' + itemsId,
		type: 'GET',
		dataType: 'json',
		contentType: 'application/json; charset=utf-8',
		success: function (data) {
			$("#items-views-id").append("<hr/>");
			$("#items-views-id").append("<div>");

			var imgHtml = "";
            var count = 0;

            $(".title").append("<p>Model: " + data.Name + "</p>");

			$.each(data.Photos, function (i, item) {
			var imagePath = host + item.FileName.replace(/\\/g, '/');
				imgHtml = "<img width='' height='' src='" + imagePath + "'/>";

				if (i == 0) {
					$("#items-views-id").append("<section id='ex1'>");
					$("#items-views-id").append("<div style='float:left;' class='zoom_img'>" + imgHtml + "</div><br/><br/>");
					$("#items-views-id").append("<div style='width: 50%; float:right; text-align: left;'><div style='font-weight: bold; font-size: 16px;'>Übersicht</div><br/>" + data.Description + "</div><br/><br/>");
					$("#items-views-id").append("</section>");
				}
				else if (count == data.Photos.length - 2) {
					var featuresHtml = '';

					$.each(data.Features, function (i, features) {
						featuresHtml += "<p> &mdash; " + features.Value + "</p>";
					});

					$("#items-views-id").append("<section id='ex2'>");
					$("#items-views-id").append("<div style='float:left; width: 50%; text-align: left;'><div style='font-weight: bold; font-size: 16px;'>Features</div><br/>"+ featuresHtml +"</div><br/><br/>");
					$("#items-views-id").append("<div style='float:right' class='zoom_img'>" + imgHtml + "</div><br/><br/>");
					$("#items-views-id").append("</section>");
				} else {
					$("#items-views-id").append("<section id='ex3'>");
					$("#items-views-id").append("<div style='float:left;' class='zoom_img'>" + imgHtml + "</div><br/><br/>");
                    $("#items-views-id").append("<div style='width: 50%; float:right; text-align: left;'><div style='font-weight: bold; font-size: 16px;'> Technologie</div><br/>" + data.TechnologyDescription + "</div><br/><br/>");
					$("#items-views-id").append("</section>");
				}

				$("#items-views-id").append("<div style='clear: both;'></div>");

				if (data.Photos.length-1 != count)
					$("#items-views-id").append("<hr/>");

				count++;

				imgHtml = "";
			});

			$("#items-views-id").append("</div><br/>");
		},
		error: function (x, y, z) {
			alert(x + '\n' + y + '\n' + z);
		}
	});
}	
$(document).ready(function () {
	GetItems();
});

function GetCategoryName(categoryId) {
	$.ajax({
        url: host + 'api/v1/category/get',
		type: 'GET',
		dataType: 'json',
		data: {
			id: categoryId
		},
		success: function (data) {
			$("#items-list-id").append("<div class='title'><div class='title-text'><img heigh='32px' width='32px' src='../../Content/images/speaker.png'/>" + data.Name.replace(/(<|&lt;)br\s*\/*(>|&gt;)/g,' ') + "</div></div> <br/>");
		}
	});
}

function GetItems() {
	var categoryId = $("#CategoryIdHidden").val();

	$.ajax({
		url: host + 'api/v1/items/getitemsbycategory/' + categoryId,
		type: 'GET',
		dataType: 'json',
		success: function (data) {
				$("#items-list-id").append("<div class='title'><div class='title-text'><img heigh='32px' width='32px' src='../../Content/images/speaker.png'/>" + data[0].Category.Translations[0].Name.replace(/(<|&lt;)br\s*\/*(>|&gt;)/g, ' ') + "</div></div> <br/>");
				$("#items-list-id").append("<div id='items-list-content' class='columns'>");

				var imgHtml = "";

                $.each(data, function (i, item) {
					if (item.Photos != null || item.Photos != 'undefined') {
						for (var j = 0; j < item.Photos.length; j++) {
							if (item.Photos[j].IsMain) {
                                var imagePath = host + item.Photos[j].FileName;
								var url = host + "product/" + item.Id + "/" + item.Name.seoURL(options);

								imgHtml = "<a class='item-list-image' href='" + url + "'><img title='" + item.Description + "' width='250px' src='" + imagePath + "'/></a>";

								$("#items-list-content").append("<div id='items-list-element' style='float:left;'>" + imgHtml + "<br/><span id='item-list-name'>" + item.Name + "</span> </div>");
							}
						}
						imgHtml = "";
					}
				});

				$("#items-list-content").append("</div>");
		},
		error: function (x, y, z) {
			alert(x + '\n' + y + '\n' + z);
		}
	});
}
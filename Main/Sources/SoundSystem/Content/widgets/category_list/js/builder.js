$(document).ready(function() {
	GetCategories();
});

function GetCategories() {
	$.ajax({
        url: host + 'api/v1/category/get',
		type: 'GET',
		dataType: 'json',
		success: function (data) {
		    $.each(data, function (i, item) {
		        if (item.IsShowCategory) {
		            var imagePath = host + item.ImagePath.replace(/^content\/uploads\/sites/i, 'Content/Uploads/Sites');

		            var url = host + "products/" + item.Id + "/" + item.Translations[0].Name.seoURL(options);

		            var html = "<figure class='effect-lily'>" +
                        "<img src='" + imagePath + "' />" +
                        "<figcaption>" +
                        "<div>" +
                        "<h2><span>" + item.Translations[0].Name + "</span></h2>" +
                        "<p>" + item.Translations[0].Html + "</p>" +
                        "</div>" +
                        "<a href='" + url + "'>View more</a>" +
                        "</figcaption>" +
                        "</figure>";

		            $("#category-list-grid-id").append(html);
		        }
			});
		},
		error: function (x, y, z) {
			alert(x + '\n' + y + '\n' + z);
		}
	});
}
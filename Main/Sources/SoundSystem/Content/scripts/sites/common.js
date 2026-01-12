var host = null;

var options = {
	'translitarate': true,
	'uppercase': false,
	"lowercase": true,
	"divider": '-'
}

$(document).ready(function () {
	jQuery.support.cors = true;

	host = $("#HostHidden").val();
});
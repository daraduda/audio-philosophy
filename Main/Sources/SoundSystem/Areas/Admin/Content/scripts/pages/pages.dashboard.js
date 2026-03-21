var Plastek = Plastek || {};
Plastek.Pages = Plastek.Pages || {};

Plastek.Pages.Home = function () {
	var init = function () {
		ko.applyBindings(new Plastek.VM.Home());
	};

	return {
		init: init
	};
}();

$(function () {
	Plastek.Pages.Home.init();
});

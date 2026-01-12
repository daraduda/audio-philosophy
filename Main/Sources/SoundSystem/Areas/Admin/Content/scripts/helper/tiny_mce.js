$(document).ready(function () {
	tinyMCE.init({
		// General options
		mode: "textareas",
		theme: "advanced",
		plugins: "autolink,lists,pagebreak,style,layer,table,save,advhr,advimage,advlink,emotions,iespell,inlinepopups,insertdatetime,preview,media,searchreplace,print,contextmenu,paste,directionality,fullscreen,noneditable,visualchars,nonbreaking,xhtmlxtras,template,wordcount,advlist,autosave",
		language: "ru",

		// Theme options
		theme_advanced_buttons1: "save,newdocument,|,bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull,styleselect,formatselect,fontselect,fontsizeselect",
		theme_advanced_buttons2: "cut,copy,paste,pastetext,pasteword,|,search,replace,|,bullist,numlist,|,outdent,indent,blockquote,|,undo,redo,|,link,unlink,anchor,image,cleanup,help,code,|,insertdate,inserttime,preview,|,forecolor,backcolor",
		theme_advanced_buttons3: "tablecontrols,|,hr,removeformat,visualaid,|,sub,sup,|,charmap,emotions,iespell,media,advhr,|,print,|,ltr,rtl,|,fullscreen",
		theme_advanced_buttons4: "insertlayer,moveforward,movebackward,absolute,|,styleprops,|,cite,abbr,acronym,del,ins,attribs,|,visualchars,nonbreaking,template,pagebreak,restoredraft",
		theme_advanced_toolbar_location: "top",
		theme_advanced_toolbar_align: "left",
		theme_advanced_statusbar_location: "bottom",
		valid_children: "+body[style]",
		extended_valid_elements: "div[*],*[*]",
		theme_advanced_resizing: true,
		forced_root_block: false,
		force_br_newlines: false,
		force_p_newlines: false,
		charLimit: 20000,
		convert_urls: false,

		setup: function (ed) {
			var content = '';
			var content_nohtml = '';

			ed.onKeyUp.add(function () {
				var tinymax = ed.settings.charLimit;
				var n_h = ed.getContent().replace(/(<([^>]+)>)/ig, "");

				if (n_h.length > tinymax) {
					window.setTimeout(function () {
						ed.setContent(content);
					}, 10);
				}
				else {
					content = ed.getContent();
					content_nohtml = n_h;
					var text = "<span style=\"display: block; text-align: right; float: right;\">" + content_nohtml.split(' ').length + " Words, " + content_nohtml.length + " Characters of " + ed.settings.charLimit + "</span>";
					tinymce.DOM.setHTML(tinymce.DOM.get(tinyMCE.activeEditor.id + '_path_row'), text);
				}

				//enable to override the limit for various editors here
				//tinyMCE.editors["TitleTextArea"].settings.charLimit = 99;
				//tinyMCE.editors["IdShortTextTextArea"].settings.charLimit = 399;
			});
		},

		// Style formats
		style_formats: [
			{ title: 'Bold text', inline: 'b' },
			{ title: 'Red text', inline: 'span', styles: { color: '#ff0000' } },
			{ title: 'Red header', block: 'h1', styles: { color: '#ff0000' } },
			{ title: 'Example 1', inline: 'span', classes: 'example1' },
			{ title: 'Example 2', inline: 'span', classes: 'example2' },
			{ title: 'Table styles' },
			{ title: 'Table row 1', selector: 'tr', classes: 'tablerow1' }
		]
	});
});

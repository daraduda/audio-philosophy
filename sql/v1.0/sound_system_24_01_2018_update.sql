use sound_system;

ALTER TABLE categories ADD isshowcategory BIT(1) NOT NULL DEFAULT b'1' after imagepath;
INSERT INTO `sound_system`.`language` (`code`, `name`) VALUES ('uk', 'uk-UA')

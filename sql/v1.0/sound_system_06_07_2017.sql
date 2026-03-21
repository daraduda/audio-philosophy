CREATE TABLE `sound_system`.`categorytranslations` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `category_id` INT NOT NULL,
  `languagecode` VARCHAR(2) NOT NULL,
  `name` VARCHAR(250) NOT NULL,
  `html` LONGTEXT NOT NULL,
  `ceatedate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `id_UNIQUE` (`id` ASC),
  INDEX `fk_categorytranslates_category_idx` (`category_id` ASC),
  INDEX `fk_categorytranslates_language_idx` (`languagecode` ASC),
  CONSTRAINT `fk_categorytranslates_category`
    FOREIGN KEY (`category_id`)
    REFERENCES `sound_system`.`categories` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_categorytranslates_language`
    FOREIGN KEY (`languagecode`)
    REFERENCES `sound_system`.`language` (`code`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION);


alter table sound_system.categories drop column name;

alter table sound_system.categories drop column description;

INSERT INTO sound_system.categorytranslations (category_id, languagecode, name, html)
VALUES (1, 'de', 'Verstärker', 'Verstärker');

INSERT INTO sound_system.categorytranslations (category_id, languagecode, name, html)
VALUES (2, 'de', 'Lautsprecher', 'Lautsprecher');

INSERT INTO sound_system.categorytranslations (category_id, languagecode, name, html)
VALUES (3, 'de', 'Turntable Plattenspieler', 'Turntable Plattenspieler');

INSERT INTO sound_system.categorytranslations (category_id, languagecode, name, html)
VALUES (4, 'de', 'Phono Vorstufen. Kopfhörerverstärker', 'Phono Vorstufen. <br/> Kopfhörerverstärker');
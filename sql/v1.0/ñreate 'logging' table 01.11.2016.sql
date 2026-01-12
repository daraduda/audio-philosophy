CREATE TABLE `Logging` (

   `ID` int(10) unsigned NOT NULL auto_increment,

   `Date` datetime NOT NULL,
   `Thread` varchar(32) NOT NULL,

   `Level` varchar(10) NOT NULL,
   `Logger` varchar(512) NOT NULL,

   `Message` varchar(1000) NOT NULL,
   `Exception` varchar(4000) default NULL,

   PRIMARY KEY  (`ID`)
   )AUTO_INCREMENT=1 DEFAULT CHARSET=utf8;
CREATE DATABASE  IF NOT EXISTS `sound_system` /*!40100 DEFAULT CHARACTER SET utf8 */;
USE `sound_system`;
-- MySQL dump 10.13  Distrib 5.7.17, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: sound_system
-- ------------------------------------------------------
-- Server version	5.7.18-log

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `categories` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `imagepath` varchar(200) DEFAULT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'content/uploads/sites/images/categories/amplifier.png','2015-11-28 01:22:46'),(2,'content/uploads/sites/images/categories/loudspeakers.jpg','2015-12-11 19:34:36'),(3,'content/uploads/sites/images/categories/streaming_and_multiroom.jpg','2015-12-11 19:34:36'),(4,'content/uploads/sites/images/categories/performanceupgrades.jpg','2015-12-11 19:34:36');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categorytranslations`
--

DROP TABLE IF EXISTS `categorytranslations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `categorytranslations` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `category_id` int(11) NOT NULL,
  `languagecode` varchar(2) NOT NULL,
  `name` varchar(250) NOT NULL,
  `html` longtext NOT NULL,
  `ceatedate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  KEY `fk_categorytranslates_category_idx` (`category_id`),
  KEY `fk_categorytranslates_language_idx` (`languagecode`),
  CONSTRAINT `fk_categorytranslates_category` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_categorytranslates_language` FOREIGN KEY (`languagecode`) REFERENCES `language` (`code`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categorytranslations`
--

LOCK TABLES `categorytranslations` WRITE;
/*!40000 ALTER TABLE `categorytranslations` DISABLE KEYS */;
INSERT INTO `categorytranslations` VALUES (1,1,'de','Verstärker','Verstärker','2017-07-16 22:34:39'),(2,2,'de','Lautsprecher','Lautsprecher','2017-07-16 22:34:39'),(3,3,'de','Turntable Plattenspieler','Turntable Plattenspieler','2017-07-16 22:34:39'),(4,4,'de','Phono Vorstufen. Kopfhörerverstärker','Phono Vorstufen. <br/> Kopfhörerverstärker','2017-07-16 22:34:39');
/*!40000 ALTER TABLE `categorytranslations` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `features`
--

DROP TABLE IF EXISTS `features`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `features` (
  `id` int(10) NOT NULL AUTO_INCREMENT,
  `name` varchar(500) NOT NULL,
  `value` varchar(500) DEFAULT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  KEY `idx_features_id` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `features`
--

LOCK TABLES `features` WRITE;
/*!40000 ALTER TABLE `features` DISABLE KEYS */;
INSERT INTO `features` VALUES (3,'Balanced Mode Radiato','zwei 280-mm-Basschassis mit Flachmembran, ein 82-mm-BMR (Balanced Mode Radiator)','2015-12-23 16:39:09'),(4,'Frequenzgang ','Frequenzgang von 20 Hz bis 35 kHz','2015-12-23 16:39:09'),(5,' Verbundgehäuse mit Vibrationsdämpfern','extrem steifes Verbundgehäuse mit Vibrationsdämpfern und durch Kammern für jedes Chassis optimiertes Arbeitsvolumen','2015-12-23 16:39:09'),(6,'Blattfederentkopplung ','Blattfederentkopplung zwischen Gehäuse und Sockel zur Minimierung von Verfärbungen im Tiefton','2015-12-23 16:39:09'),(7,'BMR-Modul','durch zwei Blattfedern entkoppeltes Zylindergehäuse für BMR-Modul','2015-12-23 16:39:09'),(8,'Carbon-Spezialausführung','erhältlich in der Ausführung Rosenholz sowie in einer Carbon-Spezialausführung','2015-12-23 16:39:09');
/*!40000 ALTER TABLE `features` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `files`
--

DROP TABLE IF EXISTS `files`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `files` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `url` varchar(45) DEFAULT NULL,
  `filename` varchar(150) DEFAULT NULL,
  `description` varchar(500) DEFAULT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `files`
--

LOCK TABLES `files` WRITE;
/*!40000 ALTER TABLE `files` DISABLE KEYS */;
/*!40000 ALTER TABLE `files` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `htmlcontents`
--

DROP TABLE IF EXISTS `htmlcontents`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `htmlcontents` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `codename` varchar(150) NOT NULL,
  `createdate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  UNIQUE KEY `codename_UNIQUE` (`codename`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `htmlcontents`
--

LOCK TABLES `htmlcontents` WRITE;
/*!40000 ALTER TABLE `htmlcontents` DISABLE KEYS */;
INSERT INTO `htmlcontents` VALUES (1,'contact_html_code','2015-12-12 18:12:58'),(2,'story_html_code','2016-01-11 17:53:32'),(3,'losung_html_code','2016-01-11 18:04:33'),(4,'finest_technique_html_code','2016-01-11 18:04:33'),(5,'exceptional_and_natural_html_code','2016-11-13 18:07:18'),(6,'everything_under_control_html_code','2016-11-13 18:07:18');
/*!40000 ALTER TABLE `htmlcontents` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `htmlcontentstranslations`
--

DROP TABLE IF EXISTS `htmlcontentstranslations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `htmlcontentstranslations` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `htmlcontents_id` int(11) NOT NULL,
  `languagecode` varchar(2) NOT NULL,
  `name` varchar(250) NOT NULL,
  `title` varchar(250) NOT NULL,
  `html` longtext NOT NULL,
  `createdate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  KEY `fk_idx` (`htmlcontents_id`),
  KEY `fk_htmlcontentstranslates_language_idx` (`languagecode`),
  KEY `fk_htmlcontentstranslate_htmlcontents_id_idx` (`htmlcontents_id`,`languagecode`),
  CONSTRAINT `fk_htmlcontentstranslates_htmlcontents` FOREIGN KEY (`htmlcontents_id`) REFERENCES `htmlcontents` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_htmlcontentstranslates_language` FOREIGN KEY (`languagecode`) REFERENCES `language` (`code`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `htmlcontentstranslations`
--

LOCK TABLES `htmlcontentstranslations` WRITE;
/*!40000 ALTER TABLE `htmlcontentstranslations` DISABLE KEYS */;
INSERT INTO `htmlcontentstranslations` VALUES (4,1,'de','contact_html_code','contact_html_code','<h3 style=\"width:450px;\">Kontakt <hr/></h3><p>Weitere Informationen erhalten Sie von der zuständigen Vertriebsgesellschaft:</p><p>Audio-Philosophi GmbH - Distributor (Germany)<br/>Service and Support<br/>Pommernweg 9<br/>58239 Schwerte<br/>Germany</p><p>Mob. +49 176 83-506-636</p><p>E-Mail <a href=\"mailto:info@audio-philosophi.de\">info@audio-philosophi.de</a></p><p>Wir hoffen, dass Ihnen unsere Website gefällt.</p><p> Gerne nehmen wir Anregungen entgegen: <a href=\"mailto:website@audio-philosophi.com\">website@audio-philosophi.com</a></p>','2017-02-09 18:12:58'),(5,2,'de','story_html_code','story_html_code','Story Content','2017-02-09 18:12:58'),(6,3,'de','losung_html_code','losung_html_code','Audio Philosophie Bewährte Technik im neuen Gewand.','2017-02-09 18:12:58'),(7,4,'de','finest_technique_html_code','finest_technique_html_code','Nur edelste von Hand selektierte Bauteile renommierter Hersteller bekommen ihre Verwendung in unseren Geräten.','2017-02-09 18:12:58'),(8,5,'de','exceptional_and_natural_html_code','exceptional_and_natural_html_code','Durch die Komposition aus hochwertigen unterschiedlichen Materialen verleihen wir unseren Lautsprechern eine Integrationsfähigkeit in Ihr bestehendes Mobiliar.','2017-02-09 18:12:58'),(9,6,'de','everything_under_control_html_code','everything_under_control_html_code','Jedes fertige Gerät kommt bei uns auf den Prüfstand!','2017-02-09 18:12:58');
/*!40000 ALTER TABLE `htmlcontentstranslations` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `items`
--

DROP TABLE IF EXISTS `items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `items` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` varchar(500) NOT NULL,
  `description` text,
  `category_id` int(11) NOT NULL,
  `version_id` int(11) DEFAULT NULL,
  `series_id` int(11) DEFAULT NULL,
  `videos_id` varchar(45) DEFAULT NULL,
  `files_id` int(11) DEFAULT NULL,
  `create_date` datetime NOT NULL,
  `update_date` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  KEY `items_category_id_to_category_id_idx` (`category_id`),
  CONSTRAINT `items_category_id_to_category_id_fk` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `items`
--

LOCK TABLES `items` WRITE;
/*!40000 ALTER TABLE `items` DISABLE KEYS */;
INSERT INTO `items` VALUES (1,'Sopran','Schlicht bemerkenswert. Monoendstufen der Extraklasse.Ausgestattet mit allem was dazugehört. Ein kleiner Auszug aus dem Innenleben. Magnetisch geschirmter Ringkerntrafo, 100.000 micro Farrad Pufferkapazität im geregeltem Netzteil. Völlig symetrischer Aufbau auf einer SC (Short Circuit) Platine ohne Brücken. Feinste von Hand erlesene Bauteile uvm. Weiter Geräte in Arbeit',1,1,1,NULL,NULL,'2015-12-23 16:40:29','2015-12-23 16:40:29'),(5,'Die Tyros','Man könnte auch sagen,das Auge hört mit. Die Tyros erscheint natürlich wegen ihrer imposanten Größe gigantisch. Das hat aber auch seinen Grund.Dieser liegt einfach darin, das die vier 20er Tieftöner durch ihr benötigtes Volumen zur Entfaltung gebracht werden müssen. Der Mittel-Hochtonbereich ist dabei in einer für den Zuhörer optimalen Position angebracht. Der Klang als solcher ist leider nicht in Worten zu beschreiben. Die edel bestückten Frequenzweichen befinden sich aus mechanischen Gründen im Fuß der Box',2,1,1,NULL,NULL,'2015-12-23 18:22:22','2015-12-23 18:22:22'),(6,'Stalla','Auch unsere kleinen sind ganz groß. Regal-Box in d \"Appolito\" Anordnung. Klein aber fein ist die Deviese',2,1,1,NULL,NULL,'2015-12-23 18:22:22','2015-12-23 18:22:22'),(7,'Phänomenon Ultra 1','Ein absoluter akustischer Leckerbissen. Formschönes Design gepaart mit edeler Optik. Dieser Lautsprecher ist ein absolutes allround Tallent.',2,1,1,NULL,NULL,'2015-12-23 18:22:22','2015-12-23 18:22:22'),(8,'Bild Bipolare Endstufe','Professionell gefertigte und durchkontaktierte Leiterplatten von Hand bestückt und verlötet. Dadurch wird ein mechanisches Versagen nahezu ausgeschlossen.',1,NULL,NULL,NULL,NULL,'2016-11-03 00:00:00','2016-11-03 00:00:00'),(9,'Pre-Boster DX-200','Übersicht Pre-Boster DX-200....',4,1,1,NULL,NULL,'2016-11-06 15:06:29','2016-11-06 15:06:29');
/*!40000 ALTER TABLE `items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `itemsfeatures`
--

DROP TABLE IF EXISTS `itemsfeatures`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `itemsfeatures` (
  `items_id` int(11) NOT NULL,
  `features_id` int(11) NOT NULL,
  PRIMARY KEY (`items_id`,`features_id`),
  KEY `idx_items_features_items_id` (`items_id`),
  KEY `idx_items_features_features_id` (`features_id`),
  CONSTRAINT `itemafeatures_items_id_to_items_id_fk` FOREIGN KEY (`items_id`) REFERENCES `items` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `itemsfeatures_features_id_to_features_id_fk` FOREIGN KEY (`features_id`) REFERENCES `features` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `itemsfeatures`
--

LOCK TABLES `itemsfeatures` WRITE;
/*!40000 ALTER TABLE `itemsfeatures` DISABLE KEYS */;
INSERT INTO `itemsfeatures` VALUES (1,3),(1,4),(1,5),(1,6),(1,7),(1,8),(5,3),(5,4),(5,5),(5,6),(5,7),(5,8),(6,3),(6,4),(6,5),(6,6),(6,7),(6,8),(7,3),(7,4),(7,5),(7,6),(7,7),(7,8);
/*!40000 ALTER TABLE `itemsfeatures` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `itemsphotos`
--

DROP TABLE IF EXISTS `itemsphotos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `itemsphotos` (
  `items_id` int(11) NOT NULL,
  `photos_id` int(11) NOT NULL,
  PRIMARY KEY (`photos_id`,`items_id`),
  KEY `idx_items_photos_items_id` (`items_id`),
  KEY `idx_items_photos_photos_id` (`photos_id`),
  CONSTRAINT `itemaphotos_items_id_to_items_id_fk` FOREIGN KEY (`items_id`) REFERENCES `items` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `itemsphotos_photos_id_to_photos_id_fk` FOREIGN KEY (`photos_id`) REFERENCES `photos` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `itemsphotos`
--

LOCK TABLES `itemsphotos` WRITE;
/*!40000 ALTER TABLE `itemsphotos` DISABLE KEYS */;
INSERT INTO `itemsphotos` VALUES (1,12),(1,13),(1,14),(5,3),(5,4),(5,5),(6,6),(6,7),(6,8),(7,9),(7,10),(7,11),(8,21),(8,22),(8,23),(9,24),(9,25),(9,26);
/*!40000 ALTER TABLE `itemsphotos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `language`
--

DROP TABLE IF EXISTS `language`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `language` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `code` varchar(2) NOT NULL,
  `name` varchar(20) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`),
  UNIQUE KEY `code_UNIQUE` (`code`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `language`
--

LOCK TABLES `language` WRITE;
/*!40000 ALTER TABLE `language` DISABLE KEYS */;
INSERT INTO `language` VALUES (1,'en','en-EN'),(2,'ru','ru-RU'),(3,'de','de-DE');
/*!40000 ALTER TABLE `language` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `logging`
--

DROP TABLE IF EXISTS `logging`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `logging` (
  `ID` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Date` datetime NOT NULL,
  `Thread` varchar(32) NOT NULL,
  `Level` varchar(10) NOT NULL,
  `Logger` varchar(512) NOT NULL,
  `Message` varchar(1000) NOT NULL,
  `Exception` varchar(4000) DEFAULT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=426 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `logging`
--

LOCK TABLES `logging` WRITE;
/*!40000 ALTER TABLE `logging` DISABLE KEYS */;
INSERT INTO `logging` VALUES (1,'2016-11-01 11:00:53','143','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(2,'2016-11-01 11:02:33','142','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(3,'2016-11-01 11:11:31','149','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/fac850085f99454f9ab71d6f1e2b50bb/arterySignalR/ping\' was not found or does not implement IController.',''),(4,'2016-11-01 11:14:22','133','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(5,'2016-11-01 11:19:28','152','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/fac850085f99454f9ab71d6f1e2b50bb/arterySignalR/ping\' was not found or does not implement IController.',''),(6,'2016-11-01 11:36:11','150','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/fac850085f99454f9ab71d6f1e2b50bb/arterySignalR/ping\' was not found or does not implement IController.',''),(7,'2016-11-01 11:45:02','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(8,'2016-11-01 11:45:39','9','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(9,'2016-11-03 20:29:13','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(10,'2016-11-03 20:37:36','39','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(11,'2016-11-03 20:47:24','59','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(12,'2016-11-03 20:52:25','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(13,'2016-11-03 20:53:50','53','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(14,'2016-11-03 20:54:01','53','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(15,'2016-11-03 20:54:33','53','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(16,'2016-11-03 20:54:54','44','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(17,'2016-11-03 20:54:55','54','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(18,'2016-11-03 20:54:55','52','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(19,'2016-11-03 20:55:06','43','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(20,'2016-11-03 20:55:36','49','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(21,'2016-11-03 20:56:03','47','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(22,'2016-11-03 20:58:20','43','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(23,'2016-11-03 20:58:26','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(24,'2016-11-03 20:58:26','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(25,'2016-11-03 20:58:26','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(26,'2016-11-03 20:59:20','21','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(27,'2016-11-03 20:59:20','7','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(28,'2016-11-03 20:59:21','55','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/~content/imags/logo-hover.png\' was not found or does not implement IController.',''),(29,'2016-11-03 20:59:36','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/~content/imags/logo-hover.png\' was not found or does not implement IController.',''),(30,'2016-11-03 20:59:36','44','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(31,'2016-11-03 20:59:37','21','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(32,'2016-11-03 20:59:37','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(33,'2016-11-03 20:59:37','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(34,'2016-11-03 20:59:37','18','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(35,'2016-11-03 20:59:37','19','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(36,'2016-11-03 20:59:37','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(37,'2016-11-03 20:59:38','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(38,'2016-11-03 20:59:38','7','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(39,'2016-11-03 20:59:38','55','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(40,'2016-11-03 21:00:02','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(41,'2016-11-03 21:00:22','28','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(42,'2016-11-03 21:00:23','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(43,'2016-11-03 21:00:24','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(44,'2016-11-03 21:00:24','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(45,'2016-11-03 21:00:24','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(46,'2016-11-03 21:00:25','20','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(47,'2016-11-03 21:00:25','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(48,'2016-11-03 21:00:25','18','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(49,'2016-11-03 21:00:25','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(50,'2016-11-03 21:00:25','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(51,'2016-11-03 21:00:25','20','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(52,'2016-11-03 21:00:25','18','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(53,'2016-11-03 21:00:25','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(54,'2016-11-03 21:00:25','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(55,'2016-11-03 21:00:25','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(56,'2016-11-03 21:00:25','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(57,'2016-11-03 21:00:25','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(58,'2016-11-03 21:00:25','18','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(59,'2016-11-03 21:00:25','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(60,'2016-11-03 21:00:25','7','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(61,'2016-11-03 21:00:25','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(62,'2016-11-03 21:00:25','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(63,'2016-11-03 21:00:25','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(64,'2016-11-03 21:00:25','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(65,'2016-11-03 21:00:25','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(66,'2016-11-03 21:00:25','7','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(67,'2016-11-03 21:00:25','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(68,'2016-11-03 21:00:26','50','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(69,'2016-11-03 21:00:26','23','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(70,'2016-11-03 21:00:26','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo-hover.png\' was not found or does not implement IController.',''),(71,'2016-11-03 21:00:26','44','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/content/imags/logo.png\' was not found or does not implement IController.',''),(72,'2016-11-03 21:00:40','20','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(73,'2016-11-03 21:01:03','11','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(74,'2016-11-03 21:01:03','22','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(75,'2016-11-03 21:01:07','22','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(76,'2016-11-03 21:01:21','31','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(77,'2016-11-03 21:03:35','56','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(78,'2016-11-03 21:03:35','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Content/images/home1.jpg\' was not found or does not implement IController.',''),(79,'2016-11-03 21:03:35','14','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Content/images/home1.jpg\' was not found or does not implement IController.',''),(80,'2016-11-03 21:04:27','32','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(81,'2016-11-03 21:04:28','32','ERROR','SoundSystem.Controllers.HomeController','An opening \"(\" is missing the corresponding closing \")\".\r\n',''),(82,'2016-11-03 21:04:30','19','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(83,'2016-11-03 21:04:31','19','ERROR','SoundSystem.Controllers.HomeController','An opening \"(\" is missing the corresponding closing \")\".\r\n',''),(84,'2016-11-03 21:04:43','32','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(85,'2016-11-03 21:05:00','32','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(86,'2016-11-03 21:05:02','24','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(87,'2016-11-03 21:05:17','22','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(88,'2016-11-03 21:05:32','46','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(89,'2016-11-03 21:06:01','56','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(90,'2016-11-03 21:06:14','22','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(91,'2016-11-03 21:55:06','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(92,'2016-11-03 21:55:50','35','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(93,'2016-11-03 22:01:13','49','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(94,'2016-11-03 22:06:14','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(95,'2016-11-03 22:09:11','69','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(96,'2016-11-03 22:14:16','30','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(97,'2016-11-03 22:21:53','75','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(98,'2016-11-03 22:21:57','77','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(99,'2016-11-03 22:22:05','83','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(100,'2016-11-03 22:23:32','30','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(101,'2016-11-03 22:23:32','90','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(102,'2016-11-03 22:23:32','72','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(103,'2016-11-03 22:23:32','79','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(104,'2016-11-03 22:26:05','91','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(105,'2016-11-03 22:26:08','78','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(106,'2016-11-03 22:31:18','79','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(107,'2016-11-03 22:49:24','79','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/ade7fd80c33b4102867e1b5ad0f8d502/arterySignalR/ping\' was not found or does not implement IController.',''),(108,'2016-11-03 23:24:09','28','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(109,'2016-11-03 23:30:54','55','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(110,'2016-11-06 15:23:35','9','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(111,'2016-11-06 15:31:14','10','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/4c37782499254cf9a20998b2c7030e46/arterySignalR/ping\' was not found or does not implement IController.',''),(112,'2016-11-06 15:45:39','33','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/4c37782499254cf9a20998b2c7030e46/arterySignalR/ping\' was not found or does not implement IController.',''),(113,'2016-11-06 19:03:54','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(114,'2016-11-06 19:04:18','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(115,'2016-11-06 19:09:48','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(116,'2016-11-06 19:10:00','6','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(117,'2016-11-06 19:10:58','8','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(118,'2016-11-06 19:11:00','17','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(119,'2016-11-06 19:11:01','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(120,'2016-11-06 19:11:03','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(121,'2016-11-06 19:11:10','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(122,'2016-11-06 19:11:12','8','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(123,'2016-11-06 19:11:13','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(124,'2016-11-06 19:11:15','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(125,'2016-11-06 19:11:44','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(126,'2016-11-06 19:11:46','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(127,'2016-11-06 19:11:51','6','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(128,'2016-11-06 19:11:52','13','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(129,'2016-11-06 19:11:52','8','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(130,'2016-11-06 19:11:53','13','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(131,'2016-11-06 19:11:56','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(132,'2016-11-06 19:11:57','13','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(133,'2016-11-06 19:11:59','13','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(134,'2016-11-06 19:12:01','6','ERROR','SoundSystem.Controllers.HomeController','Test Story logger',''),(135,'2016-11-06 19:12:02','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(136,'2016-11-06 19:12:26','10','ERROR','SoundSystem.Controllers.HomeController','Test Home logger',''),(137,'2016-11-13 13:37:20','10','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'pageType\' of non-nullable type \'SoundSystem.Controllers.Utils.PageTypeEnum\' for method \'System.Web.Mvc.ActionResult HtmlPage(SoundSystem.Controllers.Utils.PageTypeEnum)\' in \'SoundSystem.Controllers.HomeController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(138,'2016-11-13 13:39:18','8','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'pageType\' of non-nullable type \'SoundSystem.Controllers.Utils.PageTypeEnum\' for method \'System.Web.Mvc.ActionResult HtmlPage(SoundSystem.Controllers.Utils.PageTypeEnum)\' in \'SoundSystem.Controllers.HomeController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(139,'2016-11-13 13:44:35','12','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/69f1387c6e454186ac3248624c45150c/arterySignalR/ping\' was not found or does not implement IController.',''),(140,'2016-12-27 15:31:21','18','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(141,'2016-12-27 19:25:20','6','ERROR','SoundSystem.Controllers.HomeController','Multiple types were found that match the controller named \'Home\'. This can happen if the route that services this request (\'{controller}/{action}/{id}\') does not specify namespaces to search for a controller that matches the request. If this is the case, register this route by calling an overload of the \'MapRoute\' method that takes a \'namespaces\' parameter.\r\n\r\nThe request for \'Home\' has found the following matching controllers:\r\nSoundSystem.Areas.Admin.Controllers.HomeController\r\nSoundSystem.Controllers.HomeController',''),(142,'2016-12-27 19:25:22','6','ERROR','SoundSystem.Controllers.HomeController','Multiple types were found that match the controller named \'Home\'. This can happen if the route that services this request (\'{controller}/{action}/{id}\') does not specify namespaces to search for a controller that matches the request. If this is the case, register this route by calling an overload of the \'MapRoute\' method that takes a \'namespaces\' parameter.\r\n\r\nThe request for \'Home\' has found the following matching controllers:\r\nSoundSystem.Areas.Admin.Controllers.HomeController\r\nSoundSystem.Controllers.HomeController',''),(143,'2016-12-27 19:25:24','6','ERROR','SoundSystem.Controllers.HomeController','Multiple types were found that match the controller named \'Home\'. This can happen if the route that services this request (\'{controller}/{action}/{id}\') does not specify namespaces to search for a controller that matches the request. If this is the case, register this route by calling an overload of the \'MapRoute\' method that takes a \'namespaces\' parameter.\r\n\r\nThe request for \'Home\' has found the following matching controllers:\r\nSoundSystem.Areas.Admin.Controllers.HomeController\r\nSoundSystem.Controllers.HomeController',''),(144,'2016-12-27 19:25:40','7','ERROR','SoundSystem.Controllers.HomeController','The ConnectionString property has not been initialized.',''),(145,'2016-12-27 19:25:45','7','ERROR','SoundSystem.Controllers.HomeController','The ConnectionString property has not been initialized.',''),(146,'2016-12-27 19:25:45','7','ERROR','SoundSystem.Controllers.HomeController','The ConnectionString property has not been initialized.',''),(147,'2016-12-27 19:34:55','21','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(148,'2016-12-27 19:36:23','8','ERROR','SoundSystem.Controllers.HomeController','Cannot perform runtime binding on a null reference',''),(149,'2016-12-27 19:38:35','8','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(150,'2016-12-27 19:45:59','6','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(151,'2016-12-27 19:50:33','21','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(152,'2016-12-27 19:58:49','9','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(153,'2016-12-27 19:59:02','9','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(154,'2016-12-27 19:59:55','8','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(155,'2016-12-27 20:00:07','8','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(156,'2016-12-27 20:08:47','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/product/Verstärker\' was not found or does not implement IController.',''),(157,'2016-12-27 20:11:46','16','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(158,'2016-12-27 20:13:48','24','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(159,'2016-12-27 20:20:19','6','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(160,'2016-12-27 20:22:06','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(161,'2016-12-27 20:27:07','20','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(162,'2016-12-27 20:30:19','10','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(163,'2016-12-27 20:32:15','9','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(164,'2016-12-27 20:35:29','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(165,'2016-12-27 20:37:43','10','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(166,'2016-12-27 20:37:49','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/Verstärker\' was not found or does not implement IController.',''),(167,'2016-12-27 21:07:48','8','ERROR','SoundSystem.Controllers.HomeController','A public action method \'list\' was not found on controller \'SoundSystem.Controllers.ItemsController\'.',''),(168,'2016-12-27 21:09:08','8','ERROR','SoundSystem.Controllers.HomeController','A public action method \'list\' was not found on controller \'SoundSystem.Controllers.ItemsController\'.',''),(169,'2016-12-27 21:09:10','8','ERROR','SoundSystem.Controllers.HomeController','A public action method \'list\' was not found on controller \'SoundSystem.Controllers.ItemsController\'.',''),(170,'2016-12-27 21:11:39','9','ERROR','SoundSystem.Controllers.HomeController','A public action method \'list\' was not found on controller \'SoundSystem.Controllers.ItemsController\'.',''),(171,'2016-12-27 21:20:20','22','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(172,'2016-12-27 21:58:22','31','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(173,'2016-12-27 21:58:36','34','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(174,'2016-12-27 21:58:41','34','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(175,'2016-12-27 21:59:31','41','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(176,'2016-12-27 21:59:41','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(177,'2016-12-27 21:59:51','52','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(178,'2016-12-27 22:01:18','30','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(179,'2016-12-27 22:01:26','63','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2/Lautsprecher\' was not found or does not implement IController.',''),(180,'2016-12-27 22:02:44','47','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2\' was not found or does not implement IController.',''),(181,'2016-12-27 22:06:44','47','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/products/2\' was not found or does not implement IController.',''),(182,'2016-12-27 22:07:39','1','ERROR','SoundSystem.Controllers.HomeController','A route named \'Products\' is already in the route collection. Route names must be unique.\r\nParameter name: name',''),(183,'2016-12-27 22:07:51','58','ERROR','SoundSystem.Controllers.HomeController','A route named \'Products\' is already in the route collection. Route names must be unique.\r\nParameter name: name',''),(184,'2016-12-27 22:09:48','47','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'id\' of non-nullable type \'System.Int32\' for method \'System.Web.Mvc.ActionResult List(Int32, System.String)\' in \'SoundSystem.Controllers.ItemsController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(185,'2016-12-27 22:14:13','64','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(186,'2016-12-27 22:16:57','54','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'id\' of non-nullable type \'System.Int32\' for method \'System.Web.Mvc.ActionResult List(Int32, System.String)\' in \'SoundSystem.Controllers.ItemsController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(187,'2016-12-27 22:17:11','54','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'id\' of non-nullable type \'System.Int32\' for method \'System.Web.Mvc.ActionResult List(Int32, System.String)\' in \'SoundSystem.Controllers.ItemsController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(188,'2016-12-27 22:17:46','54','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'id\' of non-nullable type \'System.Int32\' for method \'System.Web.Mvc.ActionResult List(Int32, System.String)\' in \'SoundSystem.Controllers.ItemsController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(189,'2016-12-27 22:19:24','54','ERROR','SoundSystem.Controllers.HomeController','A public action method \'Lautsprecher\' was not found on controller \'SoundSystem.Controllers.CategoryController\'.',''),(190,'2016-12-27 22:19:33','54','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(191,'2016-12-27 22:19:37','54','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(192,'2016-12-27 22:20:58','54','ERROR','SoundSystem.Controllers.HomeController','The parameters dictionary contains a null entry for parameter \'id\' of non-nullable type \'System.Int32\' for method \'System.Web.Mvc.ActionResult List(System.String, Int32)\' in \'SoundSystem.Controllers.ItemsController\'. An optional parameter must be a reference type, a nullable type, or be declared as an optional parameter.\r\nParameter name: parameters',''),(193,'2016-12-27 22:29:42','60','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(194,'2016-12-27 22:35:19','7','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(195,'2016-12-27 22:35:21','7','ERROR','SoundSystem.Controllers.HomeController','A potentially dangerous Request.Path value was detected from the client (<).',''),(196,'2016-12-27 22:55:35','80','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(197,'2016-12-27 23:00:01','64','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/2c66c7d20d704ba9a0a635edb6476b3c/arterySignalR/ping\' was not found or does not implement IController.',''),(198,'2017-01-30 21:16:11','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/dashboard\' was not found or does not implement IController.',''),(199,'2017-01-30 21:16:20','9','ERROR','SoundSystem.Controllers.HomeController','The view \'add\' or its master was not found or no view engine supports the searched locations. The following locations were searched:\r\n~/Views/Html/add.aspx\r\n~/Views/Html/add.ascx\r\n~/Views/Shared/add.aspx\r\n~/Views/Shared/add.ascx\r\n~/Views/Html/add.cshtml\r\n~/Views/Html/add.vbhtml\r\n~/Views/Shared/add.cshtml\r\n~/Views/Shared/add.vbhtml',''),(200,'2017-02-06 21:01:07','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/dashboard\' was not found or does not implement IController.',''),(201,'2017-02-06 21:01:36','8','ERROR','SoundSystem.Controllers.HomeController','A public action method \'dashboard\' was not found on controller \'SoundSystem.Controllers.HomeController\'.',''),(202,'2017-02-06 21:01:43','8','ERROR','SoundSystem.Controllers.HomeController','A public action method \'dashboard\' was not found on controller \'SoundSystem.Controllers.HomeController\'.',''),(203,'2017-02-06 21:02:13','8','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/admin/dashboard\' was not found or does not implement IController.',''),(204,'2017-02-06 21:02:33','10','ERROR','SoundSystem.Controllers.HomeController','Could not find any resources appropriate for the specified culture or the neutral culture.  Make sure \"Admin.Controllers.Resources.Common.resources\" was correctly embedded or linked into assembly \"SoundSystem\" at compile time, or that all the satellite assemblies required are loadable and fully signed.',''),(205,'2017-02-06 21:04:29','8','ERROR','SoundSystem.Controllers.HomeController','Could not find any resources appropriate for the specified culture or the neutral culture.  Make sure \"Admin.Controllers.Resources.Common.resources\" was correctly embedded or linked into assembly \"SoundSystem\" at compile time, or that all the satellite assemblies required are loadable and fully signed.',''),(206,'2017-02-06 21:08:23','43','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(207,'2017-02-06 21:27:25','84','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(208,'2017-02-06 21:27:58','84','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(209,'2017-02-06 21:30:35','108','ERROR','SoundSystem.Controllers.HomeController','A public action method \'LogOn\' was not found on controller \'SoundSystem.Areas.Admin.Controllers.HtmlController\'.',''),(210,'2017-02-06 21:30:41','104','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/admin/dashboard\' was not found or does not implement IController.',''),(211,'2017-02-06 21:32:54','84','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(212,'2017-02-06 21:34:07','105','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(213,'2017-02-06 21:48:21','11','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/admin/dashboard\' was not found or does not implement IController.',''),(214,'2017-02-06 21:48:30','9','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(215,'2017-02-06 21:49:29','9','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(216,'2017-02-06 21:52:48','20','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/23ec883995234b92b5c537e950a1f57b/arterySignalR/ping\' was not found or does not implement IController.',''),(217,'2017-02-06 21:54:16','8','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(218,'2017-02-06 21:58:50','17','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/23ec883995234b92b5c537e950a1f57b/arterySignalR/ping\' was not found or does not implement IController.',''),(219,'2017-02-06 22:04:05','14','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(220,'2017-02-06 22:05:12','28','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(221,'2017-02-06 22:06:26','28','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(222,'2017-02-06 22:08:10','11','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(223,'2017-02-06 22:11:13','11','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(224,'2017-02-06 22:11:22','28','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/__browserLink/requestData/29a7712a0fde48c383a86a2df5ff281b\' was not found or does not implement IController.',''),(225,'2017-02-06 22:13:13','11','ERROR','SoundSystem.Controllers.HomeController','Value cannot be null.\r\nParameter name: source',''),(226,'2017-02-06 22:13:41','28','ERROR','SoundSystem.Controllers.HomeController','Value cannot be null.\r\nParameter name: source',''),(227,'2017-02-06 22:14:47','11','ERROR','SoundSystem.Controllers.HomeController','Value cannot be null.\r\nParameter name: source',''),(228,'2017-02-06 22:16:24','11','ERROR','SoundSystem.Controllers.HomeController','Entry point was not found.',''),(229,'2017-02-06 22:16:51','12','ERROR','SoundSystem.Controllers.HomeController','The entity type Navigations is not part of the model for the current context.',''),(230,'2017-02-08 21:25:55','6','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/287742fcc33e42fd9f3a518090d5e525/arterySignalR/ping\' was not found or does not implement IController.',''),(231,'2017-02-08 21:25:58','13','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/__browserLink/requestData/ad31646114a3478ab39bb1e060a95acb\' was not found or does not implement IController.',''),(232,'2017-02-08 21:31:07','19','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/287742fcc33e42fd9f3a518090d5e525/arterySignalR/ping\' was not found or does not implement IController.',''),(233,'2017-02-08 21:34:14','42','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/287742fcc33e42fd9f3a518090d5e525/arterySignalR/ping\' was not found or does not implement IController.',''),(234,'2017-02-08 21:38:07','8','ERROR','SoundSystem.Controllers.HomeController','Sequence contains no elements',''),(235,'2017-02-08 21:44:17','73','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/287742fcc33e42fd9f3a518090d5e525/arterySignalR/ping\' was not found or does not implement IController.',''),(236,'2017-02-08 21:46:46','82','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/287742fcc33e42fd9f3a518090d5e525/arterySignalR/ping\' was not found or does not implement IController.',''),(237,'2017-02-08 21:48:11','9','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(238,'2017-02-08 21:49:14','8','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(239,'2017-02-08 21:51:02','8','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(240,'2017-02-08 21:53:39','22','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(241,'2017-02-09 23:20:38','12','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/b100ec2c1e234a5d8ea9b844ef02a0fd/arterySignalR/ping\' was not found or does not implement IController.',''),(242,'2017-02-09 23:20:39','15','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/b100ec2c1e234a5d8ea9b844ef02a0fd/arterySignalR/ping\' was not found or does not implement IController.',''),(243,'2017-02-09 23:21:06','10','ERROR','SoundSystem.Controllers.HomeController','An error occurred while executing the command definition. See the inner exception for details.',''),(244,'2017-02-09 23:27:08','24','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Areas\\Admin\\Views\\Html\\List.cshtml(48): error CS1061: \'Model.HtmlContents\' does not contain a definition for \'Translations\' and no extension method \'Translations\' accepting a first argument of type \'Model.HtmlContents\' could be found (are you missing a using directive or an assembly reference?)',''),(245,'2017-02-09 23:37:30','32','ERROR','SoundSystem.Controllers.HomeController','The entity type Navigations is not part of the model for the current context.',''),(246,'2017-02-12 18:09:30','7','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Views\\Contacts\\Index.cshtml(4): error CS1061: \'Model.HtmlContents\' does not contain a definition for \'Html\' and no extension method \'Html\' accepting a first argument of type \'Model.HtmlContents\' could be found (are you missing a using directive or an assembly reference?)',''),(247,'2017-02-12 18:10:32','47','ERROR','SoundSystem.Controllers.HomeController','Object reference not set to an instance of an object.',''),(248,'2017-02-12 18:10:51','7','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Views\\Home\\Story.cshtml(4): error CS1061: \'Model.HtmlContents\' does not contain a definition for \'Html\' and no extension method \'Html\' accepting a first argument of type \'Model.HtmlContents\' could be found (are you missing a using directive or an assembly reference?)',''),(249,'2017-02-12 18:12:06','7','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Views\\Home\\Story.cshtml(4): error CS1061: \'Model.HtmlContents\' does not contain a definition for \'Html\' and no extension method \'Html\' accepting a first argument of type \'Model.HtmlContents\' could be found (are you missing a using directive or an assembly reference?)',''),(250,'2017-02-12 18:12:12','7','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Views\\Home\\Story.cshtml(4): error CS1061: \'Model.HtmlContents\' does not contain a definition for \'Html\' and no extension method \'Html\' accepting a first argument of type \'Model.HtmlContents\' could be found (are you missing a using directive or an assembly reference?)',''),(251,'2017-02-12 18:18:43','37','ERROR','SoundSystem.Controllers.HomeController','d:\\Bizico\\Bitbucket\\AudioPhilosophi\\Main\\Sources\\SoundSystem\\Areas\\Admin\\Views\\Shared\\Partials\\UserNavigation.cshtml(1): error CS0234: The type or namespace name \'Attributes\' does not exist in the namespace \'Admin.Controllers\' (are you missing an assembly reference?)',''),(252,'2017-02-12 18:23:44','33','ERROR','SoundSystem.Controllers.HomeController','The controller for path \'/30555ce51cbf4338863eaa8606c1c9c9/arterySignalR/ping\' was not found or does not implement IController.',''),(253,'2017-02-12 18:26:37','29','ERROR','SoundSystem.Controllers.HomeController','Could not find any resources appropriate for the specified culture or the neutral culture.  Make sure \"SoundSystem.Areas.Admin.Controllers.Resources.Common.resources\" was correctly embedded or linked into assembly \"Model\" at compile time, or that all the satellite assemblies required are loadable and fully signed.',''),(254,'2017-02-12 18:43:03','9','ERROR','File','Global.asax error.',''),(255,'2017-02-12 18:43:03','9','ERROR','Email','Global.asax error.',''),(256,'2017-02-12 18:43:04','13','ERROR','File','Global.asax error.',''),(257,'2017-02-12 18:43:04','13','ERROR','Email','Global.asax error.',''),(258,'2017-02-12 18:43:45','8','ERROR','File','Global.asax error.',''),(259,'2017-02-12 18:43:45','8','ERROR','Email','Global.asax error.',''),(260,'2017-02-12 18:44:18','8','ERROR','File','Global.asax error.',''),(261,'2017-02-12 18:44:18','8','ERROR','Email','Global.asax error.',''),(262,'2017-02-12 18:45:28','8','ERROR','File','Global.asax error.',''),(263,'2017-02-12 18:45:28','8','ERROR','Email','Global.asax error.',''),(264,'2017-02-12 18:49:58','36','ERROR','File','Global.asax error.',''),(265,'2017-02-12 18:49:58','36','ERROR','Email','Global.asax error.',''),(266,'2017-02-12 18:55:01','45','ERROR','File','Global.asax error.',''),(267,'2017-02-12 18:55:01','45','ERROR','Email','Global.asax error.',''),(268,'2017-02-12 18:59:58','21','ERROR','File','Global.asax error.',''),(269,'2017-02-12 18:59:58','21','ERROR','Email','Global.asax error.',''),(270,'2017-02-12 19:04:58','48','ERROR','File','Global.asax error.',''),(271,'2017-02-12 19:04:58','48','ERROR','Email','Global.asax error.',''),(272,'2017-02-12 19:09:58','71','ERROR','File','Global.asax error.',''),(273,'2017-02-12 19:09:58','71','ERROR','Email','Global.asax error.',''),(274,'2017-02-12 19:15:01','74','ERROR','File','Global.asax error.',''),(275,'2017-02-12 19:15:01','74','ERROR','Email','Global.asax error.',''),(276,'2017-02-12 19:20:01','67','ERROR','File','Global.asax error.',''),(277,'2017-02-12 19:20:01','67','ERROR','Email','Global.asax error.',''),(278,'2017-02-12 19:24:58','94','ERROR','File','Global.asax error.',''),(279,'2017-02-12 19:24:58','94','ERROR','Email','Global.asax error.',''),(280,'2017-02-12 19:29:59','98','ERROR','File','Global.asax error.',''),(281,'2017-02-12 19:29:59','98','ERROR','Email','Global.asax error.',''),(282,'2017-02-12 19:34:58','114','ERROR','File','Global.asax error.',''),(283,'2017-02-12 19:34:58','114','ERROR','Email','Global.asax error.',''),(284,'2017-02-12 19:39:58','116','ERROR','File','Global.asax error.',''),(285,'2017-02-12 19:39:58','116','ERROR','Email','Global.asax error.',''),(286,'2017-02-12 19:44:58','117','ERROR','File','Global.asax error.',''),(287,'2017-02-12 19:44:58','117','ERROR','Email','Global.asax error.',''),(288,'2017-02-13 20:15:12','123','ERROR','File','Global.asax error.',''),(289,'2017-02-13 20:15:12','123','ERROR','Email','Global.asax error.',''),(290,'2017-02-13 20:15:13','120','ERROR','File','Global.asax error.',''),(291,'2017-02-13 20:15:13','120','ERROR','Email','Global.asax error.',''),(292,'2017-02-13 21:43:32','9','ERROR','File','Global.asax error.',''),(293,'2017-02-13 21:43:32','9','ERROR','Email','Global.asax error.',''),(294,'2017-02-13 21:43:32','15','ERROR','File','Global.asax error.',''),(295,'2017-02-13 21:43:32','15','ERROR','Email','Global.asax error.',''),(296,'2017-02-13 21:45:27','8','ERROR','File','Global.asax error.',''),(297,'2017-02-13 21:45:27','8','ERROR','Email','Global.asax error.',''),(298,'2017-02-13 21:46:03','8','ERROR','File','Global.asax error.',''),(299,'2017-02-13 21:46:03','8','ERROR','Email','Global.asax error.',''),(300,'2017-02-13 21:47:47','10','ERROR','File','Global.asax error.',''),(301,'2017-02-13 21:47:47','10','ERROR','Email','Global.asax error.',''),(302,'2017-02-13 21:48:14','14','ERROR','File','Global.asax error.',''),(303,'2017-02-13 21:48:14','14','ERROR','Email','Global.asax error.',''),(304,'2017-02-13 21:48:14','26','ERROR','File','Global.asax error.',''),(305,'2017-02-13 21:48:14','26','ERROR','Email','Global.asax error.',''),(306,'2017-02-13 21:48:33','12','ERROR','File','Global.asax error.',''),(307,'2017-02-13 21:48:34','12','ERROR','Email','Global.asax error.',''),(308,'2017-02-13 21:49:03','38','ERROR','File','Global.asax error.',''),(309,'2017-02-13 21:49:03','38','ERROR','Email','Global.asax error.',''),(310,'2017-02-13 21:49:03','10','ERROR','File','Global.asax error.',''),(311,'2017-02-13 21:49:03','10','ERROR','Email','Global.asax error.',''),(312,'2017-02-13 21:51:24','12','ERROR','File','Global.asax error.',''),(313,'2017-02-13 21:51:24','12','ERROR','Email','Global.asax error.',''),(314,'2017-02-13 21:51:24','10','ERROR','File','Global.asax error.',''),(315,'2017-02-13 21:51:24','10','ERROR','Email','Global.asax error.',''),(316,'2017-02-13 21:51:24','52','ERROR','File','Global.asax error.',''),(317,'2017-02-13 21:51:24','52','ERROR','Email','Global.asax error.',''),(318,'2017-02-13 21:54:33','11','ERROR','File','Global.asax error.',''),(319,'2017-02-13 21:54:33','11','ERROR','Email','Global.asax error.',''),(320,'2017-02-13 21:54:35','13','ERROR','File','Global.asax error.',''),(321,'2017-02-13 21:54:35','13','ERROR','Email','Global.asax error.',''),(322,'2017-02-13 21:54:36','7','ERROR','File','Global.asax error.',''),(323,'2017-02-13 21:54:36','7','ERROR','Email','Global.asax error.',''),(324,'2017-02-13 21:55:35','6','ERROR','File','Global.asax error.',''),(325,'2017-02-13 21:55:35','6','ERROR','Email','Global.asax error.',''),(326,'2017-02-13 21:58:17','6','ERROR','File','Global.asax error.',''),(327,'2017-02-13 21:58:17','6','ERROR','Email','Global.asax error.',''),(328,'2017-02-13 21:58:58','19','ERROR','File','Global.asax error.',''),(329,'2017-02-13 21:58:58','19','ERROR','Email','Global.asax error.',''),(330,'2017-02-13 22:00:15','7','ERROR','File','Global.asax error.',''),(331,'2017-02-13 22:00:15','7','ERROR','Email','Global.asax error.',''),(332,'2017-02-13 22:00:48','8','ERROR','File','Global.asax error.',''),(333,'2017-02-13 22:00:48','8','ERROR','Email','Global.asax error.',''),(334,'2017-02-13 22:05:52','38','ERROR','File','Global.asax error.',''),(335,'2017-02-13 22:05:52','38','ERROR','Email','Global.asax error.',''),(336,'2017-02-13 22:09:23','11','ERROR','File','Global.asax error.',''),(337,'2017-02-13 22:09:23','11','ERROR','Email','Global.asax error.',''),(338,'2017-02-13 22:09:42','11','ERROR','File','Global.asax error.',''),(339,'2017-02-13 22:09:42','11','ERROR','Email','Global.asax error.',''),(340,'2017-02-13 22:10:19','11','ERROR','File','Global.asax error.',''),(341,'2017-02-13 22:10:19','11','ERROR','Email','Global.asax error.',''),(342,'2017-02-14 20:39:57','26','ERROR','File','Global.asax error.',''),(343,'2017-02-14 20:39:57','26','ERROR','Email','Global.asax error.',''),(344,'2017-02-14 20:44:57','20','ERROR','File','Global.asax error.',''),(345,'2017-02-14 20:44:57','20','ERROR','Email','Global.asax error.',''),(346,'2017-02-14 20:49:57','27','ERROR','File','Global.asax error.',''),(347,'2017-02-14 20:49:57','27','ERROR','Email','Global.asax error.',''),(348,'2017-02-14 23:26:52','9','ERROR','File','Global.asax error.',''),(349,'2017-02-14 23:26:52','9','ERROR','Email','Global.asax error.',''),(350,'2017-02-14 23:35:06','12','ERROR','File','Global.asax error.',''),(351,'2017-02-14 23:35:06','12','ERROR','Email','Global.asax error.',''),(352,'2017-02-14 23:35:49','12','ERROR','File','Global.asax error.',''),(353,'2017-02-14 23:35:49','10','ERROR','File','Global.asax error.',''),(354,'2017-02-14 23:35:49','10','ERROR','Email','Global.asax error.',''),(355,'2017-02-14 23:35:49','12','ERROR','Email','Global.asax error.',''),(356,'2017-02-14 23:36:43','14','ERROR','File','Global.asax error.',''),(357,'2017-02-14 23:36:43','14','ERROR','Email','Global.asax error.',''),(358,'2017-02-14 23:38:48','15','ERROR','File','Global.asax error.',''),(359,'2017-02-14 23:38:48','15','ERROR','Email','Global.asax error.',''),(360,'2017-02-14 23:39:24','8','ERROR','File','Global.asax error.',''),(361,'2017-02-14 23:39:24','8','ERROR','Email','Global.asax error.',''),(362,'2017-02-27 21:19:17','28','ERROR','File','Global.asax error.',''),(363,'2017-02-27 21:19:17','28','ERROR','Email','Global.asax error.',''),(364,'2017-03-26 21:41:21','15','ERROR','File','Global.asax error.',''),(365,'2017-03-26 21:41:22','15','ERROR','Email','Global.asax error.',''),(366,'2017-03-26 21:43:35','18','ERROR','File','Global.asax error.',''),(367,'2017-03-26 21:43:35','18','ERROR','Email','Global.asax error.',''),(368,'2017-03-26 21:50:39','41','ERROR','File','Global.asax error.',''),(369,'2017-03-26 21:50:39','41','ERROR','Email','Global.asax error.',''),(370,'2017-03-26 21:51:38','7','ERROR','File','Global.asax error.',''),(371,'2017-03-26 21:51:38','7','ERROR','Email','Global.asax error.',''),(372,'2017-03-26 21:52:26','7','ERROR','File','Global.asax error.',''),(373,'2017-03-26 21:52:26','7','ERROR','Email','Global.asax error.',''),(374,'2017-03-26 21:54:07','7','ERROR','File','Global.asax error.',''),(375,'2017-03-26 21:54:07','7','ERROR','Email','Global.asax error.',''),(376,'2017-03-26 21:54:28','28','ERROR','File','Global.asax error.',''),(377,'2017-03-26 21:54:28','28','ERROR','Email','Global.asax error.',''),(378,'2017-03-26 21:55:12','47','ERROR','File','Global.asax error.',''),(379,'2017-03-26 21:55:12','47','ERROR','Email','Global.asax error.',''),(380,'2017-03-26 21:59:28','47','ERROR','File','Global.asax error.',''),(381,'2017-03-26 21:59:28','47','ERROR','Email','Global.asax error.',''),(382,'2017-03-26 22:02:30','47','ERROR','File','Global.asax error.',''),(383,'2017-03-26 22:02:30','47','ERROR','Email','Global.asax error.',''),(384,'2017-03-26 22:02:52','47','ERROR','File','Global.asax error.',''),(385,'2017-03-26 22:02:52','47','ERROR','Email','Global.asax error.',''),(386,'2017-03-26 22:04:13','20','ERROR','File','Global.asax error.',''),(387,'2017-03-26 22:04:13','20','ERROR','Email','Global.asax error.',''),(388,'2017-03-26 22:04:28','10','ERROR','File','Global.asax error.',''),(389,'2017-03-26 22:04:28','10','ERROR','Email','Global.asax error.',''),(390,'2017-03-26 22:04:30','5','ERROR','File','Global.asax error.',''),(391,'2017-03-26 22:04:30','5','ERROR','Email','Global.asax error.',''),(392,'2017-03-26 22:04:31','20','ERROR','File','Global.asax error.',''),(393,'2017-03-26 22:04:31','20','ERROR','Email','Global.asax error.',''),(394,'2017-03-26 22:04:32','10','ERROR','File','Global.asax error.',''),(395,'2017-03-26 22:04:32','10','ERROR','Email','Global.asax error.',''),(396,'2017-03-26 22:04:35','22','ERROR','File','Global.asax error.',''),(397,'2017-03-26 22:04:35','22','ERROR','Email','Global.asax error.',''),(398,'2017-03-26 22:04:37','23','ERROR','File','Global.asax error.',''),(399,'2017-03-26 22:04:37','23','ERROR','Email','Global.asax error.',''),(400,'2017-03-26 22:04:38','20','ERROR','File','Global.asax error.',''),(401,'2017-03-26 22:04:38','20','ERROR','Email','Global.asax error.',''),(402,'2017-03-26 22:04:39','19','ERROR','File','Global.asax error.',''),(403,'2017-03-26 22:04:39','19','ERROR','Email','Global.asax error.',''),(404,'2017-03-26 22:04:39','22','ERROR','File','Global.asax error.',''),(405,'2017-03-26 22:04:39','22','ERROR','Email','Global.asax error.',''),(406,'2017-03-26 22:04:40','19','ERROR','File','Global.asax error.',''),(407,'2017-03-26 22:04:40','19','ERROR','Email','Global.asax error.',''),(408,'2017-05-15 22:55:22','19','ERROR','File','Global.asax error.',''),(409,'2017-05-15 22:55:22','19','ERROR','Email','Global.asax error.',''),(410,'2017-05-15 23:26:45','11','ERROR','File','Global.asax error.',''),(411,'2017-05-15 23:26:45','11','ERROR','Email','Global.asax error.',''),(412,'2017-05-15 23:27:47','9','ERROR','File','Global.asax error.',''),(413,'2017-05-15 23:27:47','9','ERROR','Email','Global.asax error.',''),(414,'2017-05-15 23:28:56','17','ERROR','File','Global.asax error.',''),(415,'2017-05-15 23:28:56','17','ERROR','Email','Global.asax error.',''),(416,'2017-05-15 23:30:09','16','ERROR','File','Global.asax error.',''),(417,'2017-05-15 23:30:09','16','ERROR','Email','Global.asax error.',''),(418,'2017-05-15 23:30:20','8','ERROR','File','Global.asax error.',''),(419,'2017-05-15 23:30:20','8','ERROR','Email','Global.asax error.',''),(420,'2017-05-15 23:30:22','6','ERROR','File','Global.asax error.',''),(421,'2017-05-15 23:30:22','6','ERROR','Email','Global.asax error.',''),(422,'2017-05-15 23:30:26','6','ERROR','File','Global.asax error.',''),(423,'2017-05-15 23:30:26','6','ERROR','Email','Global.asax error.',''),(424,'2017-05-15 23:30:28','6','ERROR','File','Global.asax error.',''),(425,'2017-05-15 23:30:28','6','ERROR','Email','Global.asax error.','');
/*!40000 ALTER TABLE `logging` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `photos`
--

DROP TABLE IF EXISTS `photos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `photos` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `filename` varchar(150) NOT NULL,
  `description` varchar(500) DEFAULT NULL,
  `ismain` bit(1) NOT NULL DEFAULT b'0',
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=27 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `photos`
--

LOCK TABLES `photos` WRITE;
/*!40000 ALTER TABLE `photos` DISABLE KEYS */;
INSERT INTO `photos` VALUES (3,'\\Content\\Uploads\\Sites\\images\\items\\booster\\lautspecher.png','Home Sound System','','2015-12-23 21:31:22'),(4,'\\Content\\Uploads\\Sites\\images\\items\\booster\\lautspecher2.png','Home Sound System','\0','2015-12-23 21:31:22'),(5,'\\Content\\Uploads\\Sites\\images\\items\\booster\\lautspecher3.png','Home Sound System','\0','2015-12-23 21:31:22'),(6,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomePowerEdition1.png','Home Sound System','','2015-12-23 21:31:22'),(7,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomePowerEdition2.png','Home Sound System','\0','2015-12-23 21:31:22'),(8,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomePowerEdition3.png','Home Sound System','\0','2015-12-23 21:31:22'),(9,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomeClassicEdition1.png','Home Sound System','','2015-12-23 21:31:22'),(10,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomeClassicEdition2.png','Home Sound System','\0','2015-12-23 21:31:22'),(11,'\\Content\\Uploads\\Sites\\images\\items\\booster\\HomeClassicEdition3.png','Home Sound System','\0','2015-12-23 21:31:22'),(12,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Home Booster X500_1.png','Home Sound System','','2015-12-23 21:31:22'),(13,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Home Booster X500_2.png','Home Sound System','\0','2015-12-23 21:31:22'),(14,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Home Booster X500_3.png','Home Sound System','\0','2015-12-23 21:31:22'),(21,'\\Content\\Uploads\\Sites\\images\\items\\booster\\amplifier1.png','Home Sound System','','2016-11-03 00:00:00'),(22,'\\Content\\Uploads\\Sites\\images\\items\\booster\\amplifier2.png','Home Sound System','\0','2016-11-03 00:00:00'),(23,'\\Content\\Uploads\\Sites\\images\\items\\booster\\amplifier3.png','Home Sound System','\0','2016-11-03 00:00:00'),(24,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Pre-Boster DX-200_1.png','Home Sound System','','2016-11-06 15:18:45'),(25,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Pre-Boster DX-200_1.png','Home Sound System','\0','2016-11-06 15:18:46'),(26,'\\Content\\Uploads\\Sites\\images\\items\\booster\\Pre-Boster DX-200_2.png','Home Sound System','\0','2016-11-06 15:18:46');
/*!40000 ALTER TABLE `photos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `roles` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  `description` varchar(100) DEFAULT NULL,
  `createdate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'admin','admin','2017-03-26 21:48:57');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `series`
--

DROP TABLE IF EXISTS `series`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `series` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` varchar(500) NOT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `series`
--

LOCK TABLES `series` WRITE;
/*!40000 ALTER TABLE `series` DISABLE KEYS */;
INSERT INTO `series` VALUES (1,'SN','2015-12-23 16:32:28');
/*!40000 ALTER TABLE `series` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `users` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `login` varchar(45) NOT NULL,
  `password` varchar(150) NOT NULL,
  `isactive` tinyint(1) NOT NULL,
  `lastlogindate` datetime NOT NULL,
  `createdate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'admin','19a28541-44b6-3a8f-7617-a6f225019b12',1,'2025-03-20 17:00:00','2017-03-26 21:48:38');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usersinroles`
--

DROP TABLE IF EXISTS `usersinroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `usersinroles` (
  `user_id` int(11) NOT NULL,
  `role_id` int(11) NOT NULL,
  KEY `fk_usersinroles_users_idx` (`user_id`),
  KEY `fk_usersinroles_roles_idx` (`role_id`),
  CONSTRAINT `fk_usersinroles_roles` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_usersinroles_users` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usersinroles`
--

LOCK TABLES `usersinroles` WRITE;
/*!40000 ALTER TABLE `usersinroles` DISABLE KEYS */;
INSERT INTO `usersinroles` VALUES (1,1);
/*!40000 ALTER TABLE `usersinroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `version`
--

DROP TABLE IF EXISTS `version`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `version` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `value` varchar(200) NOT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `version`
--

LOCK TABLES `version` WRITE;
/*!40000 ALTER TABLE `version` DISABLE KEYS */;
INSERT INTO `version` VALUES (1,' 2','2015-12-23 16:32:09');
/*!40000 ALTER TABLE `version` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `videos`
--

DROP TABLE IF EXISTS `videos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `videos` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `url` varchar(150) NOT NULL,
  `description` varchar(500) DEFAULT NULL,
  `createdate` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `videos`
--

LOCK TABLES `videos` WRITE;
/*!40000 ALTER TABLE `videos` DISABLE KEYS */;
/*!40000 ALTER TABLE `videos` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2017-10-16 19:01:23

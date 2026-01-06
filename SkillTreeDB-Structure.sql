-- MySQL dump 10.13  Distrib 8.0.42, for Win64 (x86_64)
--
-- Host: localhost    Database: quizapp
-- ------------------------------------------------------
-- Server version	8.0.42

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `certificates`
--

DROP TABLE IF EXISTS `certificates`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `certificates` (
  `CertificateId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `TopicId` int NOT NULL,
  `IssueDate` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `UniqueCode` varchar(50) NOT NULL,
  `CertificateImage` longblob,
  `CertificateType` enum('Topic','Subject') NOT NULL DEFAULT 'Topic',
  PRIMARY KEY (`CertificateId`),
  KEY `UserId` (`UserId`),
  KEY `TopicId` (`TopicId`),
  CONSTRAINT `certificates_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `certificates_ibfk_2` FOREIGN KEY (`TopicId`) REFERENCES `topics` (`TopicId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `questions`
--

DROP TABLE IF EXISTS `questions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `questions` (
  `QuestionId` int NOT NULL AUTO_INCREMENT,
  `TopicId` int NOT NULL,
  `Statement` varchar(500) NOT NULL,
  `OptionA` varchar(200) NOT NULL,
  `OptionB` varchar(200) NOT NULL,
  `OptionC` varchar(200) NOT NULL,
  `OptionD` varchar(200) NOT NULL,
  `CorrectAnswer` char(1) NOT NULL,
  `Difficulty` int DEFAULT '1',
  `Hint` varchar(200) DEFAULT NULL,
  `Explanation` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`QuestionId`),
  KEY `TopicId` (`TopicId`),
  CONSTRAINT `questions_ibfk_1` FOREIGN KEY (`TopicId`) REFERENCES `topics` (`TopicId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=14341 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `studentprogress`
--

DROP TABLE IF EXISTS `studentprogress`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `studentprogress` (
  `RecordId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `TopicId` int NOT NULL,
  `Status` enum('Locked','Unlocked','Completed') DEFAULT 'Locked',
  PRIMARY KEY (`RecordId`),
  UNIQUE KEY `UserId` (`UserId`,`TopicId`),
  KEY `TopicId` (`TopicId`),
  CONSTRAINT `studentprogress_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `studentprogress_ibfk_2` FOREIGN KEY (`TopicId`) REFERENCES `topics` (`TopicId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6500 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `topic_dependencies`
--

DROP TABLE IF EXISTS `topic_dependencies`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `topic_dependencies` (
  `DependencyId` int NOT NULL AUTO_INCREMENT,
  `TopicId` int NOT NULL,
  `PrerequisiteTopicId` int NOT NULL,
  PRIMARY KEY (`DependencyId`),
  UNIQUE KEY `unique_edge` (`TopicId`,`PrerequisiteTopicId`),
  KEY `fk_prereq_depend` (`PrerequisiteTopicId`),
  CONSTRAINT `fk_topic_depend` FOREIGN KEY (`TopicId`) REFERENCES `topics` (`TopicId`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=688 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `topics`
--

DROP TABLE IF EXISTS `topics`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `topics` (
  `TopicId` int NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Category` varchar(20) NOT NULL,
  `ParentTopicId` int DEFAULT NULL,
  PRIMARY KEY (`TopicId`),
  KEY `ParentTopicId` (`ParentTopicId`),
  CONSTRAINT `topics_ibfk_1` FOREIGN KEY (`ParentTopicId`) REFERENCES `topics` (`TopicId`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `UserId` int NOT NULL AUTO_INCREMENT,
  `FullName` varchar(100) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `TotalXP` int DEFAULT '0',
  `HintPoints` int DEFAULT '10',
  `CreatedAt` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `CurrentStreak` int DEFAULT '0',
  `LastLoginDate` datetime DEFAULT NULL,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `Email` (`Email`),
  KEY `idx_total_xp` (`TotalXP` DESC)
) ENGINE=InnoDB AUTO_INCREMENT=37 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-01-06 23:42:58

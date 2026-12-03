CREATE DATABASE  IF NOT EXISTS `clinica_veteninaria` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;
USE `clinica_veteninaria`;
-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: clinica_veteninaria
-- ------------------------------------------------------
-- Server version	5.5.5-10.11.19-MariaDB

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
-- Table structure for table `agendamento`
--

DROP TABLE IF EXISTS `agendamento`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `agendamento` (
  `idAgendamento` int(11) NOT NULL AUTO_INCREMENT,
  `data_inicio` datetime NOT NULL,
  `data_fim` datetime NOT NULL,
  `valor` decimal(10,0) NOT NULL,
  `status` varchar(45) NOT NULL,
  `Animal_idAnimal` int(11) NOT NULL,
  PRIMARY KEY (`idAgendamento`),
  UNIQUE KEY `idAgendamento_UNIQUE` (`idAgendamento`),
  KEY `fk_Agendamento_Animal1_idx` (`Animal_idAnimal`),
  CONSTRAINT `fk_Agendamento_Animal1` FOREIGN KEY (`Animal_idAnimal`) REFERENCES `animal` (`idAnimal`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `chk_status` CHECK (`status` in ('agendado','concluído','cancelado')),
  CONSTRAINT `chk_valor` CHECK (`valor` > 0)
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `agendamento`
--

LOCK TABLES `agendamento` WRITE;
/*!40000 ALTER TABLE `agendamento` DISABLE KEYS */;
INSERT INTO `agendamento` VALUES (1,'2026-11-20 09:00:00','2026-11-20 09:45:00',180,'concluído',1),(2,'2026-11-21 10:00:00','2026-11-21 10:30:00',150,'concluído',3),(3,'2026-12-05 08:00:00','2026-12-05 09:30:00',90,'agendado',2),(4,'2026-12-06 14:00:00','2026-12-06 15:00:00',70,'agendado',4),(5,'2026-12-07 11:00:00','2026-12-07 11:45:00',160,'agendado',6),(6,'2026-11-25 13:00:00','2026-11-25 13:40:00',120,'cancelado',7),(7,'2026-12-08 08:00:00','2026-12-08 08:30:00',50,'agendado',8),(8,'2026-12-08 09:00:00','2026-12-08 09:45:00',180,'agendado',9),(9,'2026-12-09 10:00:00','2026-12-09 10:30:00',75,'agendado',10),(10,'2026-12-09 11:00:00','2026-12-09 11:40:00',130,'agendado',11),(11,'2026-12-10 08:00:00','2026-12-10 08:20:00',60,'agendado',12),(12,'2026-12-10 09:00:00','2026-12-10 09:50:00',210,'agendado',13),(13,'2026-12-11 10:00:00','2026-12-11 10:40:00',95,'agendado',14),(14,'2026-12-11 11:00:00','2026-12-11 11:30:00',80,'agendado',15),(15,'2026-12-12 08:00:00','2026-12-12 08:45:00',65,'agendado',8),(16,'2026-12-12 09:00:00','2026-12-12 09:45:00',70,'agendado',9),(17,'2026-12-13 10:00:00','2026-12-13 10:40:00',85,'agendado',10),(18,'2026-12-13 11:00:00','2026-12-13 11:45:00',90,'agendado',11),(19,'2026-12-14 08:00:00','2026-12-14 08:30:00',55,'agendado',12),(20,'2026-12-14 09:00:00','2026-12-14 09:50:00',100,'agendado',13),(21,'2026-12-15 10:00:00','2026-12-15 10:45:00',110,'agendado',14);
/*!40000 ALTER TABLE `agendamento` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `animal`
--

DROP TABLE IF EXISTS `animal`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `animal` (
  `idAnimal` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(45) DEFAULT NULL,
  `sexo` varchar(1) NOT NULL,
  `peso` double NOT NULL,
  `data_nascimento` date DEFAULT NULL,
  `Raca_idRaca` int(11) NOT NULL,
  `Tutor_idtutor` int(11) DEFAULT NULL,
  PRIMARY KEY (`idAnimal`),
  UNIQUE KEY `idAnimal_UNIQUE` (`idAnimal`),
  KEY `fk_Animal_Raca1_idx` (`Raca_idRaca`),
  KEY `fk_Animal_Tutor1_idx` (`Tutor_idtutor`),
  CONSTRAINT `fk_Animal_Raca1` FOREIGN KEY (`Raca_idRaca`) REFERENCES `raca` (`idRaca`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_Animal_Tutor1` FOREIGN KEY (`Tutor_idtutor`) REFERENCES `tutor` (`idtutor`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `animal`
--

LOCK TABLES `animal` WRITE;
/*!40000 ALTER TABLE `animal` DISABLE KEYS */;
INSERT INTO `animal` VALUES (1,'Thor','M',28.5,'2020-03-15',1,1),(2,'Mel','F',6.2,'2021-07-10',2,1),(3,'Nina','F',4.1,'2019-11-22',4,2),(4,'Bob','M',12.3,'2018-05-04',3,3),(5,'Pipoca','F',0.1,'2023-01-18',6,4),(6,'Amora','F',1.8,'2022-09-09',7,2),(7,'Resgate','M',3.5,NULL,8,4),(8,'Luna','F',0.05,'2024-01-10',16,5),(9,'Max','M',32.8,'2017-06-20',9,6),(10,'','F',4.5,'2022-02-02',10,7),(11,'Simba','M',7.2,'2020-08-15',12,8),(12,'Nuvem','F',0.08,'2023-03-03',14,9),(13,'','M',1.25,'2021-12-12',17,10),(14,'Teca','F',2.4,'2019-04-04',18,NULL),(15,NULL,'F',0.9,NULL,20,12);
/*!40000 ALTER TABLE `animal` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aplicacao_vacina`
--

DROP TABLE IF EXISTS `aplicacao_vacina`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aplicacao_vacina` (
  `idAplicacao` int(11) NOT NULL AUTO_INCREMENT,
  `data_aplicacao` date NOT NULL,
  `data_proximo_retorno` date NOT NULL,
  `validade` int(11) NOT NULL,
  `lote` int(11) NOT NULL,
  `Animal_idAnimal` int(11) NOT NULL,
  `Vacina_idvacina` int(11) NOT NULL,
  PRIMARY KEY (`idAplicacao`,`Animal_idAnimal`,`Vacina_idvacina`),
  UNIQUE KEY `idAplicacao_UNIQUE` (`idAplicacao`),
  KEY `fk_Aplicacao_vacina_Animal1_idx` (`Animal_idAnimal`),
  KEY `fk_Aplicacao_vacina_Vacina1_idx` (`Vacina_idvacina`),
  CONSTRAINT `fk_Aplicacao_vacina_Animal1` FOREIGN KEY (`Animal_idAnimal`) REFERENCES `animal` (`idAnimal`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_Aplicacao_vacina_Vacina1` FOREIGN KEY (`Vacina_idvacina`) REFERENCES `vacina` (`idvacina`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aplicacao_vacina`
--

LOCK TABLES `aplicacao_vacina` WRITE;
/*!40000 ALTER TABLE `aplicacao_vacina` DISABLE KEYS */;
INSERT INTO `aplicacao_vacina` VALUES (1,'2025-01-10','2026-01-10',12,10001,1,2),(2,'2025-02-15','2026-02-15',12,10002,1,1),(3,'2025-03-20','2026-03-20',12,10003,2,3),(4,'2025-04-05','2026-04-05',12,10004,3,4),(5,'2025-05-12','2026-05-12',12,10005,4,1),(6,'2025-06-01','2026-06-01',12,10006,8,6),(7,'2025-07-01','2026-01-01',6,10007,9,7),(8,'2025-08-01','2026-08-01',12,10008,10,8),(9,'2025-09-01','2026-09-01',12,10009,11,9),(10,'2025-10-01','2026-04-01',6,10010,12,10),(11,'2025-11-01','2026-11-01',12,10011,13,1),(12,'2025-12-01','2026-12-01',12,10012,14,2);
/*!40000 ALTER TABLE `aplicacao_vacina` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `auxiliar_veteninario`
--

DROP TABLE IF EXISTS `auxiliar_veteninario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `auxiliar_veteninario` (
  `Funcionario_idFuncionario` int(11) NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  CONSTRAINT `fk_Auxiliar_veteninario_Funcionario1` FOREIGN KEY (`Funcionario_idFuncionario`) REFERENCES `funcionario` (`idFuncionario`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `auxiliar_veteninario`
--

LOCK TABLES `auxiliar_veteninario` WRITE;
/*!40000 ALTER TABLE `auxiliar_veteninario` DISABLE KEYS */;
INSERT INTO `auxiliar_veteninario` VALUES (4),(22),(23),(24),(25),(26),(27),(28),(29),(30);
/*!40000 ALTER TABLE `auxiliar_veteninario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `consulta`
--

DROP TABLE IF EXISTS `consulta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `consulta` (
  `diagnostico` varchar(400) NOT NULL,
  `sintomas` varchar(200) NOT NULL,
  `Agendamento_idAgendamento` int(11) NOT NULL,
  `Veterinario_Funcionario_idFuncionario` int(11) NOT NULL,
  PRIMARY KEY (`Agendamento_idAgendamento`),
  KEY `fk_Consulta_Veteninario1_idx` (`Veterinario_Funcionario_idFuncionario`),
  CONSTRAINT `fk_Consulta_Veteninario1` FOREIGN KEY (`Veterinario_Funcionario_idFuncionario`) REFERENCES `veterinario` (`Funcionario_idFuncionario`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_consulta_Agendamento1` FOREIGN KEY (`Agendamento_idAgendamento`) REFERENCES `agendamento` (`idAgendamento`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `consulta`
--

LOCK TABLES `consulta` WRITE;
/*!40000 ALTER TABLE `consulta` DISABLE KEYS */;
INSERT INTO `consulta` VALUES ('Paciente saudável, sem alterações clínicas relevantes.','Avaliação de rotina',1,1),('Suspeita de sensibilidade alimentar; recomendado acompanhamento.','Coceira e desconforto',2,2),('Exame clínico sem alterações relevantes.','Consulta de rotina',7,5),('Acompanhamento de condição dermatológica.','Coceira',8,6),('Recomendado acompanhamento nutricional.','Variação de peso',9,7),('Avaliação de saúde oral.','Halitose',10,8),('Paciente estável; retorno preventivo.','Sem sintomas aparentes',11,9),('Avaliação geral e orientação ao tutor.','Apatia leve',12,10),('Animal examinado após resgate.','Histórico desconhecido',13,11),('Avaliação clínica inicial.','Redução de apetite',14,12);
/*!40000 ALTER TABLE `consulta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `especie`
--

DROP TABLE IF EXISTS `especie`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `especie` (
  `idEspecie` int(11) NOT NULL AUTO_INCREMENT,
  `nome_especie` varchar(45) NOT NULL,
  PRIMARY KEY (`idEspecie`),
  UNIQUE KEY `idEspecie_UNIQUE` (`idEspecie`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `especie`
--

LOCK TABLES `especie` WRITE;
/*!40000 ALTER TABLE `especie` DISABLE KEYS */;
INSERT INTO `especie` VALUES (1,'Cão'),(2,'Gato'),(3,'Ave'),(4,'Coelho'),(5,'Animal silvestre resgatado'),(6,'Hamster'),(7,'Porquinho-da-india'),(8,'Tartaruga'),(9,'Cobra'),(10,'Ouriço');
/*!40000 ALTER TABLE `especie` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `funcionario`
--

DROP TABLE IF EXISTS `funcionario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `funcionario` (
  `idFuncionario` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(70) NOT NULL,
  `email` varchar(45) NOT NULL,
  `cpf` varchar(11) NOT NULL,
  `telefone` varchar(20) NOT NULL,
  `salario` decimal(10,0) NOT NULL,
  `end_logradouro` varchar(45) NOT NULL,
  `end_numero` int(11) NOT NULL,
  `end_cep` varchar(8) NOT NULL,
  PRIMARY KEY (`idFuncionario`),
  UNIQUE KEY `idFuncionario_UNIQUE` (`idFuncionario`),
  UNIQUE KEY `email_UNIQUE` (`email`),
  UNIQUE KEY `cpf_UNIQUE` (`cpf`),
  UNIQUE KEY `telefone_UNIQUE` (`telefone`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `funcionario`
--

LOCK TABLES `funcionario` WRITE;
/*!40000 ALTER TABLE `funcionario` DISABLE KEYS */;
INSERT INTO `funcionario` VALUES (1,'Mariana Costa','mariana.costa@clinica.example','56789012345','(19) 99222-2001',6500,'Rua Central',100,'13401000'),(2,'Rafael Santos','rafael.santos@clinica.example','67890123456','(19) 99222-2002',6200,'Rua das Acácias',210,'13401100'),(3,'Julia Ferreira','julia.ferreira@clinica.example','78901234567','(19) 99222-2003',2800,'Av. Independência',300,'13401200'),(4,'Pedro Almeida','pedro.almeida@clinica.example','89012345678','(19) 99222-2004',2500,'Rua do Comércio',410,'13401300'),(5,'Nadia Campos','nadia.campos@clinica.example','89012345001','(19) 99222-2005',6100,'Rua A',105,'13402005'),(6,'Otavio Melo','otavio.melo@clinica.example','89012345002','(19) 99222-2006',5900,'Rua B',106,'13402006'),(7,'Paula Reis','paula.reis@clinica.example','89012345003','(19) 99222-2007',5700,'Rua C',107,'13402007'),(8,'Quintino Luz','quintino.luz@clinica.example','89012345004','(19) 99222-2008',5600,'Rua D',108,'13402008'),(9,'Renata Pires','renata.pires@clinica.example','89012345005','(19) 99222-2009',5500,'Rua E',109,'13402009'),(10,'Sergio Prado','sergio.prado@clinica.example','89012345006','(19) 99222-2010',5400,'Rua F',110,'13402010'),(11,'Talita Moura','talita.moura@clinica.example','89012345007','(19) 99222-2011',5300,'Rua G',111,'13402011'),(12,'Ubirajara Reis','ubirajara.reis@clinica.example','89012345008','(19) 99222-2012',5200,'Rua H',112,'13402012'),(13,'Valeria Gomes','valeria.gomes@clinica.example','89012345009','(19) 99222-2013',2900,'Rua I',113,'13402013'),(14,'Wagner Lopes','wagner.lopes@clinica.example','89012345010','(19) 99222-2014',2850,'Rua J',114,'13402014'),(15,'Xenia Duarte','xenia.duarte@clinica.example','89012345011','(19) 99222-2015',2800,'Rua K',115,'13402015'),(16,'Yuri Farias','yuri.farias@clinica.example','89012345012','(19) 99222-2016',2750,'Rua L',116,'13402016'),(17,'Zelia Batista','zelia.batista@clinica.example','89012345013','(19) 99222-2017',2700,'Rua M',117,'13402017'),(18,'Andre Neves','andre.neves@clinica.example','89012345014','(19) 99222-2018',2650,'Rua N',118,'13402018'),(19,'Bianca Teles','bianca.teles@clinica.example','89012345015','(19) 99222-2019',2600,'Rua O',119,'13402019'),(20,'Caio Mendes','caio.mendes@clinica.example','89012345016','(19) 99222-2020',2550,'Rua P',120,'13402020'),(21,'Debora Rios','debora.rios@clinica.example','89012345017','(19) 99222-2021',2500,'Rua Q',121,'13402021'),(22,'Eduardo Vale','eduardo.vale@clinica.example','89012345018','(19) 99222-2022',2400,'Rua R',122,'13402022'),(23,'Fernanda Leal','fernanda.leal@clinica.example','89012345019','(19) 99222-2023',2400,'Rua S',123,'13402023'),(24,'Gustavo Pacheco','gustavo.pacheco@clinica.example','89012345020','(19) 99222-2024',2350,'Rua T',124,'13402024'),(25,'Helena Paiva','helena.paiva@clinica.example','89012345021','(19) 99222-2025',2350,'Rua U',125,'13402025'),(26,'Igor Cardoso','igor.cardoso@clinica.example','89012345022','(19) 99222-2026',2300,'Rua V',126,'13402026'),(27,'Joana Braga','joana.braga@clinica.example','89012345023','(19) 99222-2027',2300,'Rua W',127,'13402027'),(28,'Kleber Azevedo','kleber.azevedo@clinica.example','89012345024','(19) 99222-2028',2250,'Rua X',128,'13402028'),(29,'Larissa Monteiro','larissa.monteiro@clinica.example','89012345025','(19) 99222-2029',2250,'Rua Y',129,'13402029'),(30,'Marcos Silveira','marcos.silveira@clinica.example','89012345026','(19) 99222-2030',2200,'Rua Z',130,'13402030');
/*!40000 ALTER TABLE `funcionario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `prescricao`
--

DROP TABLE IF EXISTS `prescricao`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `prescricao` (
  `idPrescricao` int(11) NOT NULL AUTO_INCREMENT,
  `posologia` varchar(90) NOT NULL,
  `medicamentos` varchar(90) NOT NULL,
  `id_Consulta_Agendamento` int(11) NOT NULL,
  PRIMARY KEY (`idPrescricao`),
  UNIQUE KEY `idPrescricao_UNIQUE` (`idPrescricao`),
  KEY `fk_Prescricao_Consulta1_idx` (`id_Consulta_Agendamento`),
  CONSTRAINT `fk_Prescricao_Consulta1` FOREIGN KEY (`id_Consulta_Agendamento`) REFERENCES `consulta` (`Agendamento_idAgendamento`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `prescricao`
--

LOCK TABLES `prescricao` WRITE;
/*!40000 ALTER TABLE `prescricao` DISABLE KEYS */;
INSERT INTO `prescricao` VALUES (1,'Administrar conforme orientação veterinária.','Suplemento vitamínico (exemplo)',1),(2,'Uso conforme orientação veterinária.','Dieta de eliminação (exemplo)',2),(3,'Conforme avaliação e orientação profissional.','Produto dermatológico demonstrativo',7),(4,'Administrar conforme orientação veterinária.','Suplemento demonstrativo',8),(5,'Seguir recomendação registrada na consulta.','Dieta demonstrativa',9),(6,'Uso conforme orientação veterinária.','Higienizador oral demonstrativo',10),(7,'Conforme orientação veterinária.','Produto preventivo demonstrativo',11),(8,'Administrar conforme prescrição profissional.','Suplemento nutricional demonstrativo',12),(9,'Uso somente conforme orientação veterinária.','Produto de suporte demonstrativo',13),(10,'Seguir instruções da consulta.','Dieta de recuperação demonstrativa',14);
/*!40000 ALTER TABLE `prescricao` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `prontuario`
--

DROP TABLE IF EXISTS `prontuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `prontuario` (
  `idProntuario` int(11) NOT NULL AUTO_INCREMENT,
  `data_abertura` date NOT NULL,
  `observacoes_gerais` varchar(400) DEFAULT NULL,
  `Animal_idAnimal` int(11) NOT NULL,
  PRIMARY KEY (`idProntuario`),
  UNIQUE KEY `idProntuario_UNIQUE` (`idProntuario`),
  UNIQUE KEY `Animal_idAnimal_UNIQUE` (`Animal_idAnimal`),
  KEY `fk_Prontuario_Animal1_idx` (`Animal_idAnimal`),
  CONSTRAINT `fk_Prontuario_Animal1` FOREIGN KEY (`Animal_idAnimal`) REFERENCES `animal` (`idAnimal`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `prontuario`
--

LOCK TABLES `prontuario` WRITE;
/*!40000 ALTER TABLE `prontuario` DISABLE KEYS */;
INSERT INTO `prontuario` VALUES (1,'2024-01-10','Animal saudável. Histórico de vacinação registrado.',1),(2,'2024-02-12','Acompanhamento de peso e cuidados com pelagem.',2),(3,'2024-03-18','Histórico de sensibilidade alimentar relatado pelo tutor.',3),(4,'2024-04-22','Prontuário aberto para consultas de rotina.',4),(5,'2025-01-05','Ave em acompanhamento preventivo.',5),(6,'2025-02-08','Acompanhamento geral.',6),(7,'2025-03-11','Animal resgatado; histórico anterior desconhecido.',7),(8,'2025-01-15','Acompanhamento preventivo e controle de peso.',8),(9,'2025-02-15','Animal adulto; avaliar mobilidade em consultas futuras.',9),(10,'2025-03-15','Histórico de alergia ambiental informado.',10),(11,'2025-04-15','Acompanhamento de saúde oral.',11),(12,'2025-05-15','Ave com necessidade de controle nutricional.',12),(13,'2025-06-15','Animal pequeno; registrar variações de peso.',13),(14,'2025-07-15','Animal sem tutor associado no cadastro inicial.',14),(15,'2025-08-15',NULL,15);
/*!40000 ALTER TABLE `prontuario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `raca`
--

DROP TABLE IF EXISTS `raca`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `raca` (
  `idRaca` int(11) NOT NULL AUTO_INCREMENT,
  `nome_raca` varchar(80) NOT NULL,
  `Especie_idEspecie` int(11) NOT NULL,
  PRIMARY KEY (`idRaca`,`Especie_idEspecie`),
  UNIQUE KEY `idRaca_UNIQUE` (`idRaca`),
  KEY `fk_Raca_Especie1_idx` (`Especie_idEspecie`),
  CONSTRAINT `fk_Raca_Especie1` FOREIGN KEY (`Especie_idEspecie`) REFERENCES `especie` (`idEspecie`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `raca`
--

LOCK TABLES `raca` WRITE;
/*!40000 ALTER TABLE `raca` DISABLE KEYS */;
INSERT INTO `raca` VALUES (1,'Labrador',1),(2,'Poodle',1),(3,'Sem raça definida',1),(4,'Siamês',2),(5,'Persa',2),(6,'Calopsita',3),(7,'Mini Lop',4),(8,'Não identificada',5),(9,'Golden Retriever',1),(10,'Bulldog Frances',1),(11,'Border Collie',1),(12,'Maine Coon',2),(13,'Ragdoll',2),(14,'Periquito Australiano',3),(15,'Coelho Angora',4),(16,'Hamster Sirio',6),(17,'Abissinio',7),(18,'Tigre-dagua',8),(19,'Jiboia',9),(20,'Ouriço Pigmeu',10);
/*!40000 ALTER TABLE `raca` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `servico_estetico`
--

DROP TABLE IF EXISTS `servico_estetico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `servico_estetico` (
  `tipo_servico` varchar(60) NOT NULL,
  `observacoes` varchar(100) NOT NULL,
  `Agendamento_idAgendamento` int(11) NOT NULL,
  `Tosador_Funcionario_idFuncionario` int(11) NOT NULL,
  PRIMARY KEY (`Agendamento_idAgendamento`),
  KEY `fk_Servico_estetico_Tosador1_idx` (`Tosador_Funcionario_idFuncionario`),
  CONSTRAINT `fk_Servico_estetico_Agendamento1` FOREIGN KEY (`Agendamento_idAgendamento`) REFERENCES `agendamento` (`idAgendamento`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_Servico_estetico_Tosador1` FOREIGN KEY (`Tosador_Funcionario_idFuncionario`) REFERENCES `tosador` (`Funcionario_idFuncionario`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `servico_estetico`
--

LOCK TABLES `servico_estetico` WRITE;
/*!40000 ALTER TABLE `servico_estetico` DISABLE KEYS */;
INSERT INTO `servico_estetico` VALUES ('banho','Banho com shampoo neutro.',3,3),('tosa','Tosa higiênica.',4,3),('banho','Banho e escovação.',5,3),('banho','Banho com produto adequado ao porte.',15,13),('tosa','Tosa higiênica.',16,14),('banho','Banho e escovação.',17,15),('tosa','Tosa na tesoura.',18,16),('banho','Banho para pelagem sensível.',19,17),('tosa','Ajuste de pelagem.',20,18),('banho','Banho e secagem cuidadosa.',21,19);
/*!40000 ALTER TABLE `servico_estetico` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tosador`
--

DROP TABLE IF EXISTS `tosador`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tosador` (
  `especialidade` varchar(50) NOT NULL,
  `Funcionario_idFuncionario` int(11) NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  CONSTRAINT `fk_tosador_Funcionario1` FOREIGN KEY (`Funcionario_idFuncionario`) REFERENCES `funcionario` (`idFuncionario`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tosador`
--

LOCK TABLES `tosador` WRITE;
/*!40000 ALTER TABLE `tosador` DISABLE KEYS */;
INSERT INTO `tosador` VALUES ('Banho e tosa',3),('Banho e tosa',13),('Tosa higiênica',14),('Pelagem longa',15),('Banho terapêutico',16),('Tosa na tesoura',17),('Escovação',18),('Higiene',19),('Banho de filhotes',20),('Tosa geral',21);
/*!40000 ALTER TABLE `tosador` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tutor`
--

DROP TABLE IF EXISTS `tutor`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tutor` (
  `idtutor` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(70) NOT NULL,
  `cpf` varchar(11) NOT NULL,
  `email` varchar(45) NOT NULL,
  `end_logradouro` varchar(45) DEFAULT NULL,
  `end_numero` int(11) DEFAULT NULL,
  `end_cep` varchar(8) DEFAULT NULL,
  `telefone` varchar(20) NOT NULL,
  PRIMARY KEY (`idtutor`),
  UNIQUE KEY `idtutor_UNIQUE` (`idtutor`),
  UNIQUE KEY `cpf_UNIQUE` (`cpf`),
  UNIQUE KEY `telefone_UNIQUE` (`telefone`)
) ENGINE=InnoDB AUTO_INCREMENT=900002 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tutor`
--

LOCK TABLES `tutor` WRITE;
/*!40000 ALTER TABLE `tutor` DISABLE KEYS */;
INSERT INTO `tutor` VALUES (1,'Ana Souza','12345678901','ana.souza@example.com','Rua das Flores',120,'13400000','(19) 99111-1001'),(2,'Bruno Oliveira','23456789012','bruno.oliveira@example.com','Av. Brasil',450,'13400100','(19) 99111-1002'),(3,'Carla Mendes','34567890123','carla.mendes@example.com','Rua dos Ipês',85,'13400200','(19) 99111-1003'),(4,'Diego Lima','45678901234','diego.lima@example.com','Rua São João',900,'13400300','(19) 99111-1004'),(5,'Elisa Martins','56789012301','elisa.martins@example.com','Rua Um',10,'13410000','(19) 99111-1005'),(6,'Fabio Rocha','56789012302','fabio.rocha@example.com','Rua Dois',20,'13410001','(19) 99111-1006'),(7,'Gabriela Alves','56789012303','gabriela.alves@example.com','Rua Tres',30,'13410002','(19) 99111-1007'),(8,'Heitor Nunes','56789012304','heitor.nunes@example.com','Rua Quatro',40,'13410003','(19) 99111-1008'),(9,'Iara Ribeiro','56789012305','iara.ribeiro@example.com','Rua Cinco',50,'13410004','(19) 99111-1009'),(10,'Joao Barros','56789012306','joao.barros@example.com','Rua Seis',60,'13410005','(19) 99111-1010'),(11,'Karen Dias','56789012307','karen.dias@example.com','Rua Sete',70,'13410006','(19) 99111-1011'),(12,'Lucas Freitas','56789012308','lucas.freitas@example.com','Rua Oito',80,'13410007','(19) 99111-1012');
/*!40000 ALTER TABLE `tutor` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `vacina`
--

DROP TABLE IF EXISTS `vacina`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `vacina` (
  `idvacina` int(11) NOT NULL AUTO_INCREMENT,
  `nome_vacina` varchar(100) NOT NULL,
  `fabricante` varchar(45) NOT NULL,
  PRIMARY KEY (`idvacina`),
  UNIQUE KEY `idvacina_UNIQUE` (`idvacina`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vacina`
--

LOCK TABLES `vacina` WRITE;
/*!40000 ALTER TABLE `vacina` DISABLE KEYS */;
INSERT INTO `vacina` VALUES (1,'Antirrábica','Fabricante A'),(2,'V8','Fabricante B'),(3,'V10','Fabricante C'),(4,'Quádrupla felina','Fabricante D'),(5,'Polivalente felina','Fabricante E'),(6,'Leishmaniose','Fabricante F'),(7,'Gripe canina','Fabricante G'),(8,'Giardia','Fabricante H'),(9,'Rinotraqueite felina','Fabricante I'),(10,'Panleucopenia','Fabricante J');
/*!40000 ALTER TABLE `vacina` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `veterinario`
--

DROP TABLE IF EXISTS `veterinario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `veterinario` (
  `crmv` varchar(20) NOT NULL,
  `Funcionario_idFuncionario` int(11) NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  UNIQUE KEY `crmv_UNIQUE` (`crmv`),
  CONSTRAINT `fk_veteninario_Funcionario1` FOREIGN KEY (`Funcionario_idFuncionario`) REFERENCES `funcionario` (`idFuncionario`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `veterinario`
--

LOCK TABLES `veterinario` WRITE;
/*!40000 ALTER TABLE `veterinario` DISABLE KEYS */;
INSERT INTO `veterinario` VALUES ('CRMV-SP-12345',1),('CRMV-SP-20005',5),('CRMV-SP-20006',6),('CRMV-SP-20007',7),('CRMV-SP-20008',8),('CRMV-SP-20009',9),('CRMV-SP-20010',10),('CRMV-SP-20011',11),('CRMV-SP-20012',12),('CRMV-SP-67890',2);
/*!40000 ALTER TABLE `veterinario` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-03 11:03:41

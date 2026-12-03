-- MySQL Workbench Forward Engineering

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- -----------------------------------------------------
-- Schema Clinica_veteninaria
-- -----------------------------------------------------
DROP SCHEMA IF EXISTS `Clinica_veteninaria` ;

-- -----------------------------------------------------
-- Schema Clinica_veteninaria
-- -----------------------------------------------------
CREATE SCHEMA IF NOT EXISTS `Clinica_veteninaria` DEFAULT CHARACTER SET utf8mb4 ;
SHOW WARNINGS;
USE `Clinica_veteninaria` ;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Tutor`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Tutor` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Tutor` (
  `idtutor` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(70) NOT NULL,
  `cpf` VARCHAR(11) NOT NULL,
  `email` VARCHAR(45) NOT NULL,
  `end_logradouro` VARCHAR(45) NULL,
  `end_numero` INT NULL,
  `end_cep` VARCHAR(8) NULL,
  `telefone` VARCHAR(20) NOT NULL,
  PRIMARY KEY (`idtutor`),
  UNIQUE INDEX `idtutor_UNIQUE` (`idtutor` ASC) VISIBLE,
  UNIQUE INDEX `cpf_UNIQUE` (`cpf` ASC) VISIBLE,
  UNIQUE INDEX `telefone_UNIQUE` (`telefone` ASC) VISIBLE)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Especie`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Especie` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Especie` (
  `idEspecie` INT NOT NULL AUTO_INCREMENT,
  `nome_especie` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idEspecie`),
  UNIQUE INDEX `idEspecie_UNIQUE` (`idEspecie` ASC) VISIBLE)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Raca`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Raca` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Raca` (
  `idRaca` INT NOT NULL AUTO_INCREMENT,
  `nome_raca` VARCHAR(80) NOT NULL,
  `Especie_idEspecie` INT NOT NULL,
  PRIMARY KEY (`idRaca`, `Especie_idEspecie`),
  INDEX `fk_Raca_Especie1_idx` (`Especie_idEspecie` ASC) VISIBLE,
  UNIQUE INDEX `idRaca_UNIQUE` (`idRaca` ASC) VISIBLE,
  CONSTRAINT `fk_Raca_Especie1`
    FOREIGN KEY (`Especie_idEspecie`)
    REFERENCES `Clinica_veteninaria`.`Especie` (`idEspecie`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Animal`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Animal` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Animal` (
  `idAnimal` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(45) NULL,
  `sexo` VARCHAR(1) NOT NULL,
  `peso` DOUBLE NOT NULL,
  `data_nascimento` DATE NULL,
  `Raca_idRaca` INT NOT NULL,
  `Tutor_idtutor` INT NULL,
  PRIMARY KEY (`idAnimal`),
  UNIQUE INDEX `idAnimal_UNIQUE` (`idAnimal` ASC) VISIBLE,
  INDEX `fk_Animal_Raca1_idx` (`Raca_idRaca` ASC) VISIBLE,
  INDEX `fk_Animal_Tutor1_idx` (`Tutor_idtutor` ASC) VISIBLE,
  CONSTRAINT `fk_Animal_Raca1`
    FOREIGN KEY (`Raca_idRaca`)
    REFERENCES `Clinica_veteninaria`.`Raca` (`idRaca`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_Animal_Tutor1`
    FOREIGN KEY (`Tutor_idtutor`)
    REFERENCES `Clinica_veteninaria`.`Tutor` (`idtutor`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Vacina`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Vacina` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Vacina` (
  `idvacina` INT NOT NULL AUTO_INCREMENT,
  `nome_vacina` VARCHAR(100) NOT NULL,
  `fabricante` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idvacina`),
  UNIQUE INDEX `idvacina_UNIQUE` (`idvacina` ASC) VISIBLE)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Aplicacao_vacina`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Aplicacao_vacina` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Aplicacao_vacina` (
  `idAplicacao` INT NOT NULL AUTO_INCREMENT,
  `data_aplicacao` DATE NOT NULL,
  `data_proximo_retorno` DATE NOT NULL,
  `validade` INT NOT NULL,
  `lote` INT NOT NULL,
  `Animal_idAnimal` INT NOT NULL,
  `Vacina_idvacina` INT NOT NULL,
  PRIMARY KEY (`idAplicacao`, `Animal_idAnimal`, `Vacina_idvacina`),
  UNIQUE INDEX `idAplicacao_UNIQUE` (`idAplicacao` ASC) VISIBLE,
  INDEX `fk_Aplicacao_vacina_Animal1_idx` (`Animal_idAnimal` ASC) VISIBLE,
  INDEX `fk_Aplicacao_vacina_Vacina1_idx` (`Vacina_idvacina` ASC) VISIBLE,
  CONSTRAINT `fk_Aplicacao_vacina_Animal1`
    FOREIGN KEY (`Animal_idAnimal`)
    REFERENCES `Clinica_veteninaria`.`Animal` (`idAnimal`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_Aplicacao_vacina_Vacina1`
    FOREIGN KEY (`Vacina_idvacina`)
    REFERENCES `Clinica_veteninaria`.`Vacina` (`idvacina`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Funcionario`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Funcionario` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Funcionario` (
  `idFuncionario` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(70) NOT NULL,
  `email` VARCHAR(45) NOT NULL,
  `cpf` VARCHAR(11) NOT NULL,
  `telefone` VARCHAR(20) NOT NULL,
  `salario` DECIMAL NOT NULL,
  `end_logradouro` VARCHAR(45) NOT NULL,
  `end_numero` INT NOT NULL,
  `end_cep` VARCHAR(8) NOT NULL,
  UNIQUE INDEX `idFuncionario_UNIQUE` (`idFuncionario` ASC) VISIBLE,
  PRIMARY KEY (`idFuncionario`),
  UNIQUE INDEX `email_UNIQUE` (`email` ASC) VISIBLE,
  UNIQUE INDEX `cpf_UNIQUE` (`cpf` ASC) VISIBLE,
  UNIQUE INDEX `telefone_UNIQUE` (`telefone` ASC) VISIBLE)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Prontuario`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Prontuario` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Prontuario` (
  `idProntuario` INT NOT NULL AUTO_INCREMENT,
  `data_abertura` DATE NOT NULL,
  `observacoes_gerais` VARCHAR(400) NULL,
  `Animal_idAnimal` INT NOT NULL,
  PRIMARY KEY (`idProntuario`),
  UNIQUE INDEX `idProntuario_UNIQUE` (`idProntuario` ASC) VISIBLE,
  INDEX `fk_Prontuario_Animal1_idx` (`Animal_idAnimal` ASC) VISIBLE,
  UNIQUE INDEX `Animal_idAnimal_UNIQUE` (`Animal_idAnimal` ASC) VISIBLE,
  CONSTRAINT `fk_Prontuario_Animal1`
    FOREIGN KEY (`Animal_idAnimal`)
    REFERENCES `Clinica_veteninaria`.`Animal` (`idAnimal`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Agendamento`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Agendamento` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Agendamento` (
  `idAgendamento` INT NOT NULL AUTO_INCREMENT,
  `data_inicio` DATETIME NOT NULL,
  `data_fim` DATETIME NOT NULL,
  `valor` DECIMAL NOT NULL,
  `status` VARCHAR(45) NOT NULL,
  `Animal_idAnimal` INT NOT NULL,
  PRIMARY KEY (`idAgendamento`),
  UNIQUE INDEX `idAgendamento_UNIQUE` (`idAgendamento` ASC) VISIBLE,
  INDEX `fk_Agendamento_Animal1_idx` (`Animal_idAnimal` ASC) VISIBLE,
  CONSTRAINT `chk_status` CHECK (`status` IN ('agendado', 'concluído', 'cancelado')),
  CONSTRAINT `chk_valor` CHECK(`valor`>0),
  CONSTRAINT `fk_Agendamento_Animal1`
    FOREIGN KEY (`Animal_idAnimal`)
    REFERENCES `Clinica_veteninaria`.`Animal` (`idAnimal`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Veterinario`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Veterinario` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Veterinario` (
  `crmv` VARCHAR(20) NOT NULL,
  `Funcionario_idFuncionario` INT NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  UNIQUE INDEX `crmv_UNIQUE` (`crmv` ASC) VISIBLE,
  CONSTRAINT `fk_veteninario_Funcionario1`
    FOREIGN KEY (`Funcionario_idFuncionario`)
    REFERENCES `Clinica_veteninaria`.`Funcionario` (`idFuncionario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Consulta`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Consulta` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Consulta` (
  `diagnostico` VARCHAR(400) NOT NULL,
  `sintomas` VARCHAR(200) NOT NULL,
  `Agendamento_idAgendamento` INT NOT NULL,
  `Veterinario_Funcionario_idFuncionario` INT NOT NULL,
  PRIMARY KEY (`Agendamento_idAgendamento`),
  INDEX `fk_Consulta_Veteninario1_idx` (`Veterinario_Funcionario_idFuncionario` ASC) VISIBLE,
  CONSTRAINT `fk_consulta_Agendamento1`
    FOREIGN KEY (`Agendamento_idAgendamento`)
    REFERENCES `Clinica_veteninaria`.`Agendamento` (`idAgendamento`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_Consulta_Veteninario1`
    FOREIGN KEY (`Veterinario_Funcionario_idFuncionario`)
    REFERENCES `Clinica_veteninaria`.`Veterinario` (`Funcionario_idFuncionario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Tosador`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Tosador` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Tosador` (
  `especialidade` VARCHAR(50) NOT NULL,
  `Funcionario_idFuncionario` INT NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  CONSTRAINT `fk_tosador_Funcionario1`
    FOREIGN KEY (`Funcionario_idFuncionario`)
    REFERENCES `Clinica_veteninaria`.`Funcionario` (`idFuncionario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Servico_estetico`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Servico_estetico` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Servico_estetico` (
  `tipo_servico` VARCHAR(60) NOT NULL,
  `observacoes` VARCHAR(100) NOT NULL,
  `Agendamento_idAgendamento` INT NOT NULL,
  `Tosador_Funcionario_idFuncionario` INT NOT NULL,
  PRIMARY KEY (`Agendamento_idAgendamento`),
  INDEX `fk_Servico_estetico_Tosador1_idx` (`Tosador_Funcionario_idFuncionario` ASC) VISIBLE,
  CONSTRAINT `fk_Servico_estetico_Agendamento1`
    FOREIGN KEY (`Agendamento_idAgendamento`)
    REFERENCES `Clinica_veteninaria`.`Agendamento` (`idAgendamento`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_Servico_estetico_Tosador1`
    FOREIGN KEY (`Tosador_Funcionario_idFuncionario`)
    REFERENCES `Clinica_veteninaria`.`Tosador` (`Funcionario_idFuncionario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Prescricao`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Prescricao` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Prescricao` (
  `idPrescricao` INT NOT NULL AUTO_INCREMENT,
  `posologia` VARCHAR(90) NOT NULL,
  `medicamentos` VARCHAR(90) NOT NULL,
  `id_Consulta_Agendamento` INT NOT NULL,
  PRIMARY KEY (`idPrescricao`),
  UNIQUE INDEX `idPrescricao_UNIQUE` (`idPrescricao` ASC) VISIBLE,
  INDEX `fk_Prescricao_Consulta1_idx` (`id_Consulta_Agendamento` ASC) VISIBLE,
  CONSTRAINT `fk_Prescricao_Consulta1`
    FOREIGN KEY (`id_Consulta_Agendamento`)
    REFERENCES `Clinica_veteninaria`.`Consulta` (`Agendamento_idAgendamento`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

-- -----------------------------------------------------
-- Table `Clinica_veteninaria`.`Auxiliar_veteninario`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Clinica_veteninaria`.`Auxiliar_veteninario` ;

SHOW WARNINGS;
CREATE TABLE IF NOT EXISTS `Clinica_veteninaria`.`Auxiliar_veteninario` (
  `Funcionario_idFuncionario` INT NOT NULL,
  PRIMARY KEY (`Funcionario_idFuncionario`),
  CONSTRAINT `fk_Auxiliar_veteninario_Funcionario1`
    FOREIGN KEY (`Funcionario_idFuncionario`)
    REFERENCES `Clinica_veteninaria`.`Funcionario` (`idFuncionario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;

SHOW WARNINGS;

SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;

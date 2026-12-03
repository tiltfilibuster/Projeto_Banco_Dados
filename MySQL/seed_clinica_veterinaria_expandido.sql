-- =====================================================
-- SEED / DADOS DE TESTE - Clinica_veteninaria
-- Compatível com a estrutura enviada (MariaDB 10.4+)
-- Execute depois de criar as tabelas do banco.
-- Os IDs são explícitos para facilitar testes e consultas.
-- ATENÇÃO: os INSERTs podem falhar se esses IDs/valores
-- únicos já estiverem cadastrados. Use em banco vazio.
-- =====================================================

USE `Clinica_veteninaria`;

START TRANSACTION;

-- -----------------------------------------------------
-- 1. Tutores
-- -----------------------------------------------------
INSERT INTO `Tutor`
(`idtutor`, `nome`, `cpf`, `email`, `end_logradouro`, `end_numero`, `end_cep`, `telefone`)
VALUES
(1, 'Ana Souza',       '12345678901', 'ana.souza@example.com',       'Rua das Flores',       120, '13400000', '(19) 99111-1001'),
(2, 'Bruno Oliveira',  '23456789012', 'bruno.oliveira@example.com',  'Av. Brasil',           450, '13400100', '(19) 99111-1002'),
(3, 'Carla Mendes',   '34567890123', 'carla.mendes@example.com',    'Rua dos Ipês',          85, '13400200', '(19) 99111-1003'),
(4, 'Diego Lima',     '45678901234', 'diego.lima@example.com',      'Rua São João',         900, '13400300', '(19) 99111-1004');

-- -----------------------------------------------------
-- 2. Espécies
-- -----------------------------------------------------
INSERT INTO `Especie` (`idEspecie`, `nome_especie`)
VALUES
(1, 'Cão'),
(2, 'Gato'),
(3, 'Ave'),
(4, 'Coelho'),
(5, 'Animal silvestre resgatado');

-- -----------------------------------------------------
-- 3. Raças
-- -----------------------------------------------------
INSERT INTO `Raca` (`idRaca`, `nome_raca`, `Especie_idEspecie`)
VALUES
(1, 'Labrador',       1),
(2, 'Poodle',         1),
(3, 'Sem raça definida', 1),
(4, 'Siamês',         2),
(5, 'Persa',          2),
(6, 'Calopsita',      3),
(7, 'Mini Lop',       4),
(8, 'Não identificada', 5);

-- -----------------------------------------------------
-- 4. Animais
-- -----------------------------------------------------
INSERT INTO `Animal`
(`idAnimal`, `nome`, `sexo`, `peso`, `data_nascimento`, `Raca_idRaca`, `Tutor_idtutor`)
VALUES
(1, 'Thor',    'M', 28.50, '2020-03-15', 1, 1),
(2, 'Mel',     'F',  6.20, '2021-07-10', 2, 1),
(3, 'Nina',    'F',  4.10, '2019-11-22', 4, 2),
(4, 'Bob',     'M', 12.30, '2018-05-04', 3, 3),
(5, 'Pipoca',  'F',  0.10, '2023-01-18', 6, 4),
(6, 'Amora',   'F',  1.80, '2022-09-09', 7, 2),
(7, 'Resgate', 'M',  3.50, NULL,         8, 4);

-- -----------------------------------------------------
-- 5. Vacinas
-- -----------------------------------------------------
INSERT INTO `Vacina` (`idvacina`, `nome_vacina`, `fabricante`)
VALUES
(1, 'Antirrábica',       'Fabricante A'),
(2, 'V8',                'Fabricante B'),
(3, 'V10',               'Fabricante C'),
(4, 'Quádrupla felina',  'Fabricante D'),
(5, 'Polivalente felina','Fabricante E');

-- -----------------------------------------------------
-- 6. Aplicações de vacina
-- validade usada aqui como quantidade de meses (exemplo).
-- -----------------------------------------------------
INSERT INTO `Aplicacao_vacina`
(`idAplicacao`, `data_aplicacao`, `data_proximo_retorno`, `validade`, `lote`, `vacina_idvacina`, `Animal_idAnimal`)
VALUES
(1, '2025-01-10', '2026-01-10', 12, 10001, 2, 1),
(2, '2025-02-15', '2026-02-15', 12, 10002, 1, 1),
(3, '2025-03-20', '2026-03-20', 12, 10003, 3, 2),
(4, '2025-04-05', '2026-04-05', 12, 10004, 4, 3),
(5, '2025-05-12', '2026-05-12', 12, 10005, 1, 4);

-- -----------------------------------------------------
-- 7. Funcionários
-- -----------------------------------------------------
INSERT INTO `Funcionario`
(`idFuncionario`, `nome`, `email`, `cpf`, `telefone`, `salario`, `end_logradouro`, `end_numero`, `end_cep`)
VALUES
(1, 'Mariana Costa',  'mariana.costa@clinica.example', '56789012345', '(19) 99222-2001', 6500.00, 'Rua Central',       100, '13401000'),
(2, 'Rafael Santos',  'rafael.santos@clinica.example', '67890123456', '(19) 99222-2002', 6200.00, 'Rua das Acácias',   210, '13401100'),
(3, 'Julia Ferreira', 'julia.ferreira@clinica.example','78901234567', '(19) 99222-2003', 2800.00, 'Av. Independência', 300, '13401200'),
(4, 'Pedro Almeida',  'pedro.almeida@clinica.example', '89012345678', '(19) 99222-2004', 2500.00, 'Rua do Comércio',   410, '13401300');

-- -----------------------------------------------------
-- 8. Especializações de funcionários
-- -----------------------------------------------------
INSERT INTO `Veterinario` (`crmv`, `Funcionario_idFuncionario`)
VALUES
('CRMV-SP-12345', 1),
('CRMV-SP-67890', 2);

INSERT INTO `Tosador` (`especialidade`, `Funcionario_idFuncionario`)
VALUES
('Banho e tosa', 3);

INSERT INTO `Auxiliar_veteninario` (`Funcionario_idFuncionario`)
VALUES (4);

-- -----------------------------------------------------
-- 9. Prontuários (um por animal, conforme UNIQUE existente)
-- -----------------------------------------------------
INSERT INTO `Prontuario`
(`idProntuario`, `data_abertura`, `observacoes_gerais`, `Animal_idAnimal`)
VALUES
(1, '2024-01-10', 'Animal saudável. Histórico de vacinação registrado.', 1),
(2, '2024-02-12', 'Acompanhamento de peso e cuidados com pelagem.', 2),
(3, '2024-03-18', 'Histórico de sensibilidade alimentar relatado pelo tutor.', 3),
(4, '2024-04-22', 'Prontuário aberto para consultas de rotina.', 4),
(5, '2025-01-05', 'Ave em acompanhamento preventivo.', 5),
(6, '2025-02-08', 'Acompanhamento geral.', 6),
(7, '2025-03-11', 'Animal resgatado; histórico anterior desconhecido.', 7);

-- -----------------------------------------------------
-- 10. Agendamentos
-- Cada agendamento pode ser associado a Consulta OU Serviço
-- estético nas tabelas especializadas.
-- -----------------------------------------------------
INSERT INTO `Agendamento`
(`idAgendamento`, `data_inicio`, `data_fim`, `valor`, `status`, `Animal_idAnimal`)
VALUES
(1, '2026-11-20 09:00:00', '2026-11-20 09:45:00', 180.00, 'concluído', 1),
(2, '2026-11-21 10:00:00', '2026-11-21 10:30:00', 150.00, 'concluído', 3),
(3, '2026-12-05 08:00:00', '2026-12-05 09:30:00',  90.00, 'agendado', 2),
(4, '2026-12-06 14:00:00', '2026-12-06 15:00:00',  70.00, 'agendado', 4),
(5, '2026-12-07 11:00:00', '2026-12-07 11:45:00', 160.00, 'agendado', 6),
(6, '2026-11-25 13:00:00', '2026-11-25 13:40:00', 120.00, 'cancelado', 7);

-- -----------------------------------------------------
-- 11. Consultas
-- -----------------------------------------------------
INSERT INTO `Consulta`
(`diagnostico`, `sintomas`, `Agendamento_idAgendamento`, `Veterinario_Funcionario_idFuncionario`)
VALUES
('Paciente saudável, sem alterações clínicas relevantes.', 'Avaliação de rotina', 1, 1),
('Suspeita de sensibilidade alimentar; recomendado acompanhamento.', 'Coceira e desconforto', 2, 2);

-- -----------------------------------------------------
-- 12. Serviços estéticos
-- Valores de tipo_servico curtos para respeitar VARCHAR(10).
-- -----------------------------------------------------
INSERT INTO `Servico_estetico`
(`tipo_servico`, `observacoes`, `Agendamento_idAgendamento`, `Tosador_Funcionario_idFuncionario`)
VALUES
('banho', 'Banho com shampoo neutro.', 3, 3),
('tosa', 'Tosa higiênica.', 4, 3),
('banho', 'Banho e escovação.', 5, 3);

-- -----------------------------------------------------
-- 13. Prescrições (associadas às consultas 1 e 2)
-- -----------------------------------------------------
INSERT INTO `Prescricao`
(`idPrescricao`, `posologia`, `medicamentos`, `id_Consulta_Agendamento`)
VALUES
(1, 'Administrar conforme orientação veterinária.', 'Suplemento vitamínico (exemplo)', 1),
(2, 'Uso conforme orientação veterinária.', 'Dieta de eliminação (exemplo)', 2);

COMMIT;

-- -----------------------------------------------------
-- CONSULTAS RÁPIDAS PARA CONFERIR OS DADOS
-- -----------------------------------------------------
-- SELECT * FROM Tutor;
-- SELECT * FROM Animal;
-- SELECT * FROM Agendamento;
-- SELECT * FROM Consulta;
-- SELECT * FROM Servico_estetico;
-- SELECT * FROM Aplicacao_vacina;
--
-- Visão geral de animais com tutor, raça e espécie:
-- SELECT a.idAnimal, a.nome AS animal, t.nome AS tutor,
--        r.nome_raca AS raca, e.nome_especie AS especie
-- FROM Animal a
-- LEFT JOIN Tutor t ON t.idtutor = a.Tutor_idtutor
-- JOIN Raca r ON r.idRaca = a.Raca_idRaca
-- JOIN Especie e ON e.idEspecie = r.Especie_idEspecie;

-- COMPLEMENTO DO SEED: executar APOS o seed original.
-- Acrescenta registros para que todas as tabelas tenham pelo menos 10 linhas.
-- Casos de borda sao identificados em comentarios.
USE `Clinica_veteninaria`;
START TRANSACTION;

INSERT INTO `Tutor` (`idtutor`,`nome`,`cpf`,`email`,`end_logradouro`,`end_numero`,`end_cep`,`telefone`) VALUES
(5,'Elisa Martins','56789012301','elisa.martins@example.com','Rua Um',10,'13410000','(19) 99111-1005'),
(6,'Fabio Rocha','56789012302','fabio.rocha@example.com','Rua Dois',20,'13410001','(19) 99111-1006'),
(7,'Gabriela Alves','56789012303','gabriela.alves@example.com','Rua Tres',30,'13410002','(19) 99111-1007'),
(8,'Heitor Nunes','56789012304','heitor.nunes@example.com','Rua Quatro',40,'13410003','(19) 99111-1008'),
(9,'Iara Ribeiro','56789012305','iara.ribeiro@example.com','Rua Cinco',50,'13410004','(19) 99111-1009'),
(10,'Joao Barros','56789012306','joao.barros@example.com','Rua Seis',60,'13410005','(19) 99111-1010'),
(11,'Karen Dias','56789012307','karen.dias@example.com','Rua Sete',70,'13410006','(19) 99111-1011'),
(12,'Lucas Freitas','56789012308','lucas.freitas@example.com','Rua Oito',80,'13410007','(19) 99111-1012');

INSERT INTO `Especie` (`idEspecie`,`nome_especie`) VALUES
(6,'Hamster'),(7,'Porquinho-da-india'),(8,'Tartaruga'),(9,'Cobra'),(10,'Ouriço');

INSERT INTO `Raca` (`idRaca`,`nome_raca`,`Especie_idEspecie`) VALUES
(9,'Golden Retriever',1),(10,'Bulldog Frances',1),(11,'Border Collie',1),(12,'Maine Coon',2),
(13,'Ragdoll',2),(14,'Periquito Australiano',3),(15,'Coelho Angora',4),(16,'Hamster Sirio',6),
(17,'Abissinio',7),(18,'Tigre-dagua',8),(19,'Jiboia',9),(20,'Ouriço Pigmeu',10);

INSERT INTO `Animal` (`idAnimal`,`nome`,`sexo`,`peso`,`data_nascimento`,`Raca_idRaca`,`Tutor_idtutor`) VALUES
(8,'Luna','F',0.05,'2024-01-10',16,5),
(9,'Max','M',32.80,'2017-06-20',9,6),
(10,'','F',4.50,'2022-02-02',10,7),
(11,'Simba','M',7.20,'2020-08-15',12,8),
(12,'Nuvem','F',0.08,'2023-03-03',14,9),
(13,'','M',1.25,'2021-12-12',17,10),
(14,'Teca','F',2.40,'2019-04-04',18,NULL), -- caso de borda: animal sem tutor cadastrado
(15,NULL,'F',0.90,NULL,20,12); -- casos de borda: nome e nascimento desconhecidos

INSERT INTO `Vacina` (`idvacina`,`nome_vacina`,`fabricante`) VALUES
(6,'Leishmaniose','Fabricante F'),(7,'Gripe canina','Fabricante G'),(8,'Giardia','Fabricante H'),
(9,'Rinotraqueite felina','Fabricante I'),(10,'Panleucopenia','Fabricante J');

INSERT INTO `Aplicacao_vacina` (`idAplicacao`,`data_aplicacao`,`data_proximo_retorno`,`validade`,`lote`,`vacina_idvacina`,`Animal_idAnimal`) VALUES
(6,'2025-06-01','2026-06-01',12,10006,6,8),
(7,'2025-07-01','2026-01-01',6,10007,7,9),
(8,'2025-08-01','2026-08-01',12,10008,8,10),
(9,'2025-09-01','2026-09-01',12,10009,9,11),
(10,'2025-10-01','2026-04-01',6,10010,10,12),
(11,'2025-11-01','2026-11-01',12,10011,1,13),
(12,'2025-12-01','2026-12-01',12,10012,2,14);

INSERT INTO `Funcionario` (`idFuncionario`,`nome`,`email`,`cpf`,`telefone`,`salario`,`end_logradouro`,`end_numero`,`end_cep`) VALUES
(5,'Nadia Campos','nadia.campos@clinica.example','89012345001','(19) 99222-2005',6100.00,'Rua A',105,'13402005'),
(6,'Otavio Melo','otavio.melo@clinica.example','89012345002','(19) 99222-2006',5900.00,'Rua B',106,'13402006'),
(7,'Paula Reis','paula.reis@clinica.example','89012345003','(19) 99222-2007',5700.00,'Rua C',107,'13402007'),
(8,'Quintino Luz','quintino.luz@clinica.example','89012345004','(19) 99222-2008',5600.00,'Rua D',108,'13402008'),
(9,'Renata Pires','renata.pires@clinica.example','89012345005','(19) 99222-2009',5500.00,'Rua E',109,'13402009'),
(10,'Sergio Prado','sergio.prado@clinica.example','89012345006','(19) 99222-2010',5400.00,'Rua F',110,'13402010'),
(11,'Talita Moura','talita.moura@clinica.example','89012345007','(19) 99222-2011',5300.00,'Rua G',111,'13402011'),
(12,'Ubirajara Reis','ubirajara.reis@clinica.example','89012345008','(19) 99222-2012',5200.00,'Rua H',112,'13402012'),
(13,'Valeria Gomes','valeria.gomes@clinica.example','89012345009','(19) 99222-2013',2900.00,'Rua I',113,'13402013'),
(14,'Wagner Lopes','wagner.lopes@clinica.example','89012345010','(19) 99222-2014',2850.00,'Rua J',114,'13402014'),
(15,'Xenia Duarte','xenia.duarte@clinica.example','89012345011','(19) 99222-2015',2800.00,'Rua K',115,'13402015'),
(16,'Yuri Farias','yuri.farias@clinica.example','89012345012','(19) 99222-2016',2750.00,'Rua L',116,'13402016'),
(17,'Zelia Batista','zelia.batista@clinica.example','89012345013','(19) 99222-2017',2700.00,'Rua M',117,'13402017'),
(18,'Andre Neves','andre.neves@clinica.example','89012345014','(19) 99222-2018',2650.00,'Rua N',118,'13402018'),
(19,'Bianca Teles','bianca.teles@clinica.example','89012345015','(19) 99222-2019',2600.00,'Rua O',119,'13402019'),
(20,'Caio Mendes','caio.mendes@clinica.example','89012345016','(19) 99222-2020',2550.00,'Rua P',120,'13402020'),
(21,'Debora Rios','debora.rios@clinica.example','89012345017','(19) 99222-2021',2500.00,'Rua Q',121,'13402021'),
(22,'Eduardo Vale','eduardo.vale@clinica.example','89012345018','(19) 99222-2022',2400.00,'Rua R',122,'13402022'),
(23,'Fernanda Leal','fernanda.leal@clinica.example','89012345019','(19) 99222-2023',2400.00,'Rua S',123,'13402023'),
(24,'Gustavo Pacheco','gustavo.pacheco@clinica.example','89012345020','(19) 99222-2024',2350.00,'Rua T',124,'13402024'),
(25,'Helena Paiva','helena.paiva@clinica.example','89012345021','(19) 99222-2025',2350.00,'Rua U',125,'13402025'),
(26,'Igor Cardoso','igor.cardoso@clinica.example','89012345022','(19) 99222-2026',2300.00,'Rua V',126,'13402026'),
(27,'Joana Braga','joana.braga@clinica.example','89012345023','(19) 99222-2027',2300.00,'Rua W',127,'13402027'),
(28,'Kleber Azevedo','kleber.azevedo@clinica.example','89012345024','(19) 99222-2028',2250.00,'Rua X',128,'13402028'),
(29,'Larissa Monteiro','larissa.monteiro@clinica.example','89012345025','(19) 99222-2029',2250.00,'Rua Y',129,'13402029'),
(30,'Marcos Silveira','marcos.silveira@clinica.example','89012345026','(19) 99222-2030',2200.00,'Rua Z',130,'13402030');

INSERT INTO `Veterinario` (`crmv`,`Funcionario_idFuncionario`) VALUES
('CRMV-SP-20005',5),('CRMV-SP-20006',6),('CRMV-SP-20007',7),('CRMV-SP-20008',8),
('CRMV-SP-20009',9),('CRMV-SP-20010',10),('CRMV-SP-20011',11),('CRMV-SP-20012',12);

INSERT INTO `Tosador` (`especialidade`,`Funcionario_idFuncionario`) VALUES
('Banho e tosa',13),('Tosa higiênica',14),('Pelagem longa',15),('Banho terapêutico',16),
('Tosa na tesoura',17),('Escovação',18),('Higiene',19),('Banho de filhotes',20),('Tosa geral',21);

INSERT INTO `Auxiliar_veteninario` (`Funcionario_idFuncionario`) VALUES
(22),(23),(24),(25),(26),(27),(28),(29),(30);

INSERT INTO `Prontuario` (`idProntuario`,`data_abertura`,`observacoes_gerais`,`Animal_idAnimal`) VALUES
(8,'2025-01-15','Acompanhamento preventivo e controle de peso.',8),
(9,'2025-02-15','Animal adulto; avaliar mobilidade em consultas futuras.',9),
(10,'2025-03-15','Histórico de alergia ambiental informado.',10),
(11,'2025-04-15','Acompanhamento de saúde oral.',11),
(12,'2025-05-15','Ave com necessidade de controle nutricional.',12),
(13,'2025-06-15','Animal pequeno; registrar variações de peso.',13),
(14,'2025-07-15','Animal sem tutor associado no cadastro inicial.',14),
(15,'2025-08-15',NULL,15); -- caso de borda: observacoes_gerais opcional

INSERT INTO `Agendamento` (`idAgendamento`,`data_inicio`,`data_fim`,`valor`,`status`,`Animal_idAnimal`) VALUES
(7,'2026-12-08 08:00:00','2026-12-08 08:30:00',50.00,'agendado',8),
(8,'2026-12-08 09:00:00','2026-12-08 09:45:00',180.00,'agendado',9),
(9,'2026-12-09 10:00:00','2026-12-09 10:30:00',75.00,'agendado',10),
(10,'2026-12-09 11:00:00','2026-12-09 11:40:00',130.00,'agendado',11),
(11,'2026-12-10 08:00:00','2026-12-10 08:20:00',60.00,'agendado',12),
(12,'2026-12-10 09:00:00','2026-12-10 09:50:00',210.00,'agendado',13),
(13,'2026-12-11 10:00:00','2026-12-11 10:40:00',95.00,'agendado',14),
(14,'2026-12-11 11:00:00','2026-12-11 11:30:00',80.00,'agendado',15),
(15,'2026-12-12 08:00:00','2026-12-12 08:45:00',65.00,'agendado',8),
(16,'2026-12-12 09:00:00','2026-12-12 09:45:00',70.00,'agendado',9),
(17,'2026-12-13 10:00:00','2026-12-13 10:40:00',85.00,'agendado',10),
(18,'2026-12-13 11:00:00','2026-12-13 11:45:00',90.00,'agendado',11),
(19,'2026-12-14 08:00:00','2026-12-14 08:30:00',55.00,'agendado',12),
(20,'2026-12-14 09:00:00','2026-12-14 09:50:00',100.00,'agendado',13),
(21,'2026-12-15 10:00:00','2026-12-15 10:45:00',110.00,'agendado',14);

INSERT INTO `Consulta` (`diagnostico`,`sintomas`,`Agendamento_idAgendamento`,`Veterinario_Funcionario_idFuncionario`) VALUES
('Exame clínico sem alterações relevantes.','Consulta de rotina',7,5),
('Acompanhamento de condição dermatológica.','Coceira',8,6),
('Recomendado acompanhamento nutricional.','Variação de peso',9,7),
('Avaliação de saúde oral.','Halitose',10,8),
('Paciente estável; retorno preventivo.','Sem sintomas aparentes',11,9),
('Avaliação geral e orientação ao tutor.','Apatia leve',12,10),
('Animal examinado após resgate.','Histórico desconhecido',13,11),
('Avaliação clínica inicial.','Redução de apetite',14,12);

INSERT INTO `Servico_estetico` (`tipo_servico`,`observacoes`,`Agendamento_idAgendamento`,`Tosador_Funcionario_idFuncionario`) VALUES
('banho','Banho com produto adequado ao porte.',15,13),
('tosa','Tosa higiênica.',16,14),
('banho','Banho e escovação.',17,15),
('tosa','Tosa na tesoura.',18,16),
('banho','Banho para pelagem sensível.',19,17),
('tosa','Ajuste de pelagem.',20,18),
('banho','Banho e secagem cuidadosa.',21,19);

INSERT INTO `Prescricao` (`idPrescricao`,`posologia`,`medicamentos`,`id_Consulta_Agendamento`) VALUES
(3,'Conforme avaliação e orientação profissional.','Produto dermatológico demonstrativo',7),
(4,'Administrar conforme orientação veterinária.','Suplemento demonstrativo',8),
(5,'Seguir recomendação registrada na consulta.','Dieta demonstrativa',9),
(6,'Uso conforme orientação veterinária.','Higienizador oral demonstrativo',10),
(7,'Conforme orientação veterinária.','Produto preventivo demonstrativo',11),
(8,'Administrar conforme prescrição profissional.','Suplemento nutricional demonstrativo',12),
(9,'Uso somente conforme orientação veterinária.','Produto de suporte demonstrativo',13),
(10,'Seguir instruções da consulta.','Dieta de recuperação demonstrativa',14);

COMMIT;

-- Conferencia: todas as tabelas abaixo devem retornar COUNT(*) >= 10.
SELECT 'Tutor' tabela, COUNT(*) total FROM Tutor UNION ALL
SELECT 'Especie', COUNT(*) FROM Especie UNION ALL
SELECT 'Raca', COUNT(*) FROM Raca UNION ALL
SELECT 'Animal', COUNT(*) FROM Animal UNION ALL
SELECT 'Vacina', COUNT(*) FROM Vacina UNION ALL
SELECT 'Aplicacao_vacina', COUNT(*) FROM Aplicacao_vacina UNION ALL
SELECT 'Funcionario', COUNT(*) FROM Funcionario UNION ALL
SELECT 'Veterinario', COUNT(*) FROM Veterinario UNION ALL
SELECT 'Tosador', COUNT(*) FROM Tosador UNION ALL
SELECT 'Auxiliar_veteninario', COUNT(*) FROM Auxiliar_veteninario UNION ALL
SELECT 'Prontuario', COUNT(*) FROM Prontuario UNION ALL
SELECT 'Agendamento', COUNT(*) FROM Agendamento UNION ALL
SELECT 'Consulta', COUNT(*) FROM Consulta UNION ALL
SELECT 'Servico_estetico', COUNT(*) FROM Servico_estetico UNION ALL
SELECT 'Prescricao', COUNT(*) FROM Prescricao;

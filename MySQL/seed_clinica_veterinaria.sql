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
-- Funcionariocol foi preenchido com uma descrição genérica
-- da função, pois o nome/semântica do campo não está clara.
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

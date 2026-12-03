INSERT INTO Animal
(nome, sexo, peso, data_nascimento, Raca_idRaca, Tutor_idtutor)
VALUES
('Rex', 'M', 12.5, '2022-05-10', 1, 9999);

INSERT INTO Tutor
(idtutor, nome, cpf, email, telefone)
VALUES
(900001, 'João Silva', '11122233344',
 'joao.teste1@email.com', '11988880001'),

(900001, 'Maria Souza', '55566677788',
 'maria.teste2@email.com', '11988880002');
 
 INSERT INTO Agendamento
(data_inicio, data_fim, valor, status, Animal_idAnimal)
VALUES
('2026-12-10 10:00:00',
 '2026-12-10 11:00:00',
 150.00,
 'em andamento',
 1);
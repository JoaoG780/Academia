USE AcademiaDB;
GO

CREATE TABLE aluno (
    id INT PRIMARY KEY IDENTITY,
    nome VARCHAR(100) NOT NULL
);

CREATE TABLE matricula (
    id INT PRIMARY KEY IDENTITY,
    aluno_id INT NOT NULL,
    status INT NOT NULL,
    data_fim DATE NOT NULL,

    FOREIGN KEY(aluno_id)
    REFERENCES aluno(id)
);

CREATE TABLE pagamento (
    id INT PRIMARY KEY IDENTITY,
    matricula_id INT NOT NULL,
    status INT NOT NULL,
    valor DECIMAL(10,2),
    data_pagamento DATE,

    FOREIGN KEY(matricula_id)
    REFERENCES matricula(id)
);
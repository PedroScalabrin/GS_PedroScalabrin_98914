-- Script para criação da tabela Prompts
-- Global Solution - Pedro Scalabrin RM98914

-- Criar sequência para o ID
CREATE SEQUENCE Prompts_Seq
START WITH 1
INCREMENT BY 1
NOCACHE
NOCYCLE;

-- Criar tabela principal
CREATE TABLE Prompts (
    Id NUMBER(10) PRIMARY KEY,
    Titulo VARCHAR2(200) NOT NULL,
    Descricao VARCHAR2(500),
    Conteudo CLOB NOT NULL,
    DataCriacao DATE DEFAULT SYSDATE NOT NULL,
    Categoria VARCHAR2(100) NOT NULL,
    Ativo NUMBER(1) DEFAULT 1 NOT NULL,
    CONSTRAINT CHK_Ativo CHECK (Ativo IN (0, 1))
);

-- Trigger para auto-incremento do ID
CREATE OR REPLACE TRIGGER Prompts_Before_Insert
BEFORE INSERT ON Prompts
FOR EACH ROW
BEGIN
    IF :NEW.Id IS NULL THEN
        SELECT Prompts_Seq.NEXTVAL INTO :NEW.Id FROM DUAL;
    END IF;
END;
/

-- Índices para melhorar performance
CREATE INDEX IDX_Prompts_Categoria ON Prompts(Categoria);
CREATE INDEX IDX_Prompts_DataCriacao ON Prompts(DataCriacao DESC);
CREATE INDEX IDX_Prompts_Ativo ON Prompts(Ativo);

-- Inserir dados de exemplo
INSERT INTO Prompts (Titulo, Descricao, Conteudo, Categoria, Ativo) 
VALUES (
    'Assistente de Código',
    'Prompt para auxílio em desenvolvimento',
    'Você é um assistente especializado em desenvolvimento de software. Ajude o usuário com código limpo, boas práticas e soluções eficientes.',
    'Desenvolvimento',
    1
);

INSERT INTO Prompts (Titulo, Descricao, Conteudo, Categoria, Ativo) 
VALUES (
    'Revisor de Texto',
    'Prompt para revisão e correção de textos',
    'Você é um revisor profissional. Corrija erros gramaticais, melhore a clareza e mantenha o tom adequado ao contexto.',
    'Redação',
    1
);

INSERT INTO Prompts (Titulo, Descricao, Conteudo, Categoria, Ativo) 
VALUES (
    'Gerador de Ideias',
    'Prompt para brainstorming criativo',
    'Você é um especialista em criatividade e inovação. Gere ideias originais e práticas baseadas no contexto fornecido.',
    'Criatividade',
    1
);

COMMIT;

-- Verificar dados inseridos
SELECT * FROM Prompts ORDER BY DataCriacao DESC;

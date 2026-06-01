-- Criando o usuário
CREATE USER sistema WITH PASSWORD 'acesso123';

-- Permissão de conexão no banco
GRANT CONNECT ON DATABASE "EMPRESA_X" TO sistema;

-- Permissão para utilizar o schema public
GRANT USAGE ON SCHEMA public TO sistema;

-- Permissões nas tabelas
GRANT SELECT, INSERT, UPDATE, DELETE 
ON ALL TABLES IN SCHEMA public 
TO sistema;

-- Permissões nas sequencias
GRANT USAGE, SELECT 
ON ALL SEQUENCES IN SCHEMA public 
TO sistema;

-- Permissões futuras
ALTER DEFAULT PRIVILEGES IN SCHEMA public
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO sistema;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
GRANT USAGE, SELECT ON SEQUENCES TO sistema;

-- Permissão de login
ALTER ROLE sistema WITH LOGIN;
As classes se relacionam entre si, 1 tarefa para 1 categoria e 1 categoria para N Tarefas.

Configuracoes usadas no pgaadmin postgresql (fica a escolha do usuario, aqui foi usado o padrao)
Host: localhost
Port: 5432
User: postgres
Password: 123456

NpgSQL
Provedor de dados para o pacote microsoftEntityFrameworkCore(ORM)
Onde Temos DBContext (que representa ORM)

    Onde temos:
        DbSet
        DBContext options
        ModelBuilder
        MigrationBuilder

No caso o NpgSql que conversa com o banco de dados e serve a outra classe (ORM)
Aqui temos connection
Datasource
(um conjunto de classes proprias pra sqlserver)

    Instalar Extensao Nuget

Pra instalar os outros pacotes
Nuget e um plugin para facilitar a instalacao de packages, por exemplo:
Apertando ctrl + shift + p (nuget add package)
digitando o pacote, exemplo (microsoft (enter) + entity (enter ou selecione o pacote manualmente + selecionar versao)).

Criar migration

    dotnet ef migrations add Inicial (ou qualquer outro nome que escolher)

Atualizar banco

    dotnet ef database update

Listar migrations

    dotnet ef migrations list

    ---------------------------------

Temos o cliente (seja postman flutter netmaui etc)
Que vai falar/ fazer request do servidor(conversando diretamente com nossa webapi rest http)
Api essa que vai devolver (response) a solicitacao para o cliente (ou seja, request e rtesponse em http )
QUando chega no servidor ela fala com uma camada Controller, que seria apenas um ponto de entrada e saida da nossa aplicacao.
Nosso controller vai se comunicar com outra camada, de regras de negocio, conhecida aqui como Services
Mas a camada services nao acessa os dados diretamente, ela solicita de repositories o aceso aos dados
que devolve pra servces, devolvendo em seguida pra controller etc...

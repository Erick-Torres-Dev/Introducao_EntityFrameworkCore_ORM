As classes se relacionam entre si, 1 tarefa para 1 categoria e 1 categoria para N Tarefas.

Configuracoes usadas no pgaadmin postgresql (fica a escolha do usuario)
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

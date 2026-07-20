# Controle de Produtos e Vendas

Sistema web desenvolvido para o teste técnico da vaga de **Programador Trainee da studios.ti**.

A aplicação foi construída com **Blazor Web App**, **C#**, **.NET 8**, **Entity Framework Core** e **SQL Server**. O sistema permite cadastrar produtos, acompanhar estoque e validade, realizar simulações de venda e identificar itens que precisam de atenção.

---

## Status do projeto

**Projeto concluído, funcional e publicado no GitHub.**

O sistema atende aos requisitos principais do teste técnico:

- CRUD completo de produtos
- Persistência de dados com Entity Framework Core
- Banco de dados SQL Server
- Simulação de venda
- Atualização automática do estoque
- Script SQL com operações CRUD
- Separação da solução em camadas
- README com instruções de execução

Também foram adicionados recursos extras para melhorar a experiência de uso e apresentar um sistema mais completo.

---

## Principais funcionalidades

### Gerenciamento de produtos

O sistema permite:

- Cadastrar produtos
- Visualizar os produtos cadastrados
- Pesquisar por nome
- Pesquisar por código de barras
- Editar produtos
- Excluir produtos com confirmação
- Consultar produtos sem estoque
- Repor o estoque de produtos em falta

Cada produto possui os seguintes dados:

- Nome
- Código de barras
- Preço unitário
- Quantidade em estoque
- Data de validade

---

## Validações de produto

Durante o cadastro e a edição, o sistema verifica:

- Nome obrigatório
- Código de barras obrigatório
- Código de barras contendo somente números
- Código de barras único
- Preço maior que zero
- Quantidade igual ou maior que zero
- Data de validade obrigatória
- Limite de caracteres nos campos

As mensagens de validação são apresentadas em português brasileiro.

Exemplos de formatação:

```text
Preço: R$ 2.000,00
Quantidade: 2.000
Data: 19/07/2026
```

---

## Listagem e pesquisa

A página de produtos apresenta uma tabela com:

- Nome do produto
- Código de barras
- Preço unitário
- Quantidade disponível
- Data de validade
- Situação do estoque
- Ações de edição e exclusão

A pesquisa é atualizada enquanto o usuário digita.

É possível pesquisar utilizando:

- Nome do produto
- Código de barras

A página também mostra a quantidade de resultados encontrados.

---

## Simulação de venda

A tela de venda permite:

- Selecionar um produto cadastrado
- Informar a quantidade desejada
- Consultar o preço unitário
- Consultar o estoque disponível
- Visualizar o valor total
- Finalizar a venda
- Atualizar automaticamente o estoque

O cálculo da venda utiliza a regra:

```text
Valor total = Preço unitário × Quantidade
```

Depois da confirmação:

```text
Novo estoque = Estoque atual − Quantidade vendida
```

O sistema impede:

- Venda com quantidade igual a zero
- Venda com quantidade negativa
- Venda acima do estoque disponível
- Venda de produto inexistente
- Venda de produto sem estoque

Ao finalizar uma venda, o sistema apresenta o resultado da operação e a quantidade restante.

---

## Central Inteligente de Estoque e Validade

Como diferencial do projeto, foi desenvolvida uma central de monitoramento para transformar os dados cadastrados em informações úteis para o usuário.

A central classifica automaticamente os produtos nas seguintes situações:

### Sem estoque

Produtos cuja quantidade disponível é igual a zero.

### Estoque baixo

Produtos com estoque entre 1 e 5 unidades.

### Validade próxima

Produtos com vencimento previsto para os próximos 30 dias.

### Produtos vencidos

Produtos cuja data de validade é anterior à data atual do sistema.

### Produtos regulares

Produtos com estoque adequado e validade superior a 30 dias.

A central também possui:

- Contadores por situação
- Classificação de prioridade
- Pesquisa por nome ou código
- Filtros interativos
- Ordenação dos casos mais urgentes
- Botão para reposição de estoque
- Botão para revisão de produtos
- Indicadores visuais por nível de atenção

As prioridades são apresentadas como:

```text
Crítica
Alta
Atenção
Normal
```

---

## Página inicial

A página inicial apresenta uma visão geral do sistema com:

- Total de produtos cadastrados
- Soma das unidades disponíveis
- Quantidade de produtos sem estoque
- Atalhos para gerenciamento de produtos
- Atalho para simulação de venda
- Status operacional do sistema

Os dados apresentados são carregados diretamente do banco de dados.

---

## Tela inicial de carregamento

Ao iniciar a aplicação, o usuário visualiza uma tela de carregamento personalizada da **studios.ti**.

A tela apresenta:

- Identidade visual da empresa
- Progresso do carregamento
- Inicialização dos recursos
- Preparação dos produtos
- Análise de estoque e validade
- Confirmação de que o sistema está pronto

Após o carregamento, o usuário é direcionado para a tela de identificação.

---

## Identificação do usuário

Depois da tela de carregamento, o sistema solicita:

- Nome do usuário
- Data de referência da sessão

Essas informações ficam armazenadas somente no navegador utilizando `localStorage`.

Depois da identificação, o cabeçalho apresenta:

```text
Bem-vindo, Nome
Data informada
```

O usuário pode clicar nessa área para atualizar o nome e a data.

Nenhuma dessas informações é enviada para serviços externos.

---

## Interface

A aplicação possui uma interface responsiva, moderna e organizada.

Entre os recursos visuais estão:

- Tema claro
- Tema escuro
- Preferência de tema salva no navegador
- Tela de carregamento personalizada
- Tela de identificação do usuário
- Menu de navegação com ícones
- Central de estoque e validade
- Layout adaptável
- Tabelas responsivas
- Formulários estilizados
- Indicadores visuais de estoque
- Mensagens de validação em português
- Formatação monetária brasileira
- Máscaras de preço e quantidade
- Confirmação antes da exclusão
- Identidade visual da studios.ti

---

## Tecnologias utilizadas

- C#
- .NET 8
- ASP.NET Core
- Blazor Web App
- Entity Framework Core
- SQL Server
- SQL Server LocalDB
- Bootstrap
- HTML
- CSS
- JavaScript
- Git
- GitHub

---

## Arquitetura da solução

A solução foi dividida em três projetos para separar as responsabilidades da aplicação.

```text
ControleProdutosVendas2
│
├── ControleProdutosVendas2
│   ├── Components
│   │   ├── Layout
│   │   └── Pages
│   │       ├── Estoque
│   │       ├── Produtos
│   │       └── Vendas
│   ├── Scripts
│   ├── wwwroot
│   │   ├── js
│   │   ├── app.css
│   │   ├── profile.css
│   │   └── splash.css
│   ├── appsettings.json
│   └── Program.cs
│
├── ControleProdutosVendas2.Negocio
│   ├── DTOs
│   ├── Entidades
│   ├── Interfaces
│   └── Servicos
│
└── ControleProdutosVendas2.Dados
    ├── Contexto
    ├── Migrations
    └── Repositorios
```

---

## Camada de apresentação

Projeto:

```text
ControleProdutosVendas2
```

Responsável pela interface e pela interação com o usuário.

Contém:

- Páginas Blazor
- Formulários
- Layout principal
- Menu de navegação
- Página inicial
- Cadastro de produtos
- Listagem de produtos
- Edição de produtos
- Exclusão de produtos
- Simulação de venda
- Central de estoque e validade
- Tema claro e escuro
- Tela de carregamento
- Identificação do usuário
- Arquivos CSS
- Arquivos JavaScript
- Configuração da aplicação

---

## Camada de negócio

Projeto:

```text
ControleProdutosVendas2.Negocio
```

Responsável pelas entidades, contratos e regras de negócio.

Contém:

- Entidade `Produto`
- Interface `IProdutoRepository`
- Serviço de venda
- DTOs de resultado
- Validação de estoque
- Cálculo do valor total
- Regras da operação de venda

A regra de venda foi separada da interface para deixar o código mais organizado e facilitar futuras alterações.

---

## Camada de dados

Projeto:

```text
ControleProdutosVendas2.Dados
```

Responsável pela comunicação com o banco de dados.

Contém:

- `AppDbContext`
- Configuração do Entity Framework Core
- Repositório de produtos
- Migrations
- Consultas ao banco
- Cadastro de produtos
- Atualização de produtos
- Exclusão de produtos

---

## Padrão Repository

O acesso aos produtos é definido pela interface:

```text
IProdutoRepository
```

A implementação responsável pela comunicação com o banco é:

```text
ProdutoRepository
```

Essa organização evita que as páginas Blazor acessem diretamente o banco de dados.

Fluxo simplificado:

```text
Página Blazor
→ IProdutoRepository
→ ProdutoRepository
→ AppDbContext
→ SQL Server
```

---

## Pré-requisitos

Para executar o projeto, é necessário possuir:

- Visual Studio 2022
- SDK do .NET 8
- Carga de trabalho ASP.NET e desenvolvimento Web
- SQL Server ou SQL Server Express LocalDB
- Git

---

## Clonar o repositório

Execute:

```bash
git clone https://github.com/GuilhermeWilson08/ControleProdutosVendas2.git
```

Depois entre na pasta:

```bash
cd ControleProdutosVendas2
```

Abra o arquivo:

```text
ControleProdutosVendas2.slnx
```

---

## Restaurar os pacotes

Ao abrir a solução no Visual Studio, os pacotes normalmente são restaurados automaticamente.

Também é possível executar:

```bash
dotnet restore
```

---

## Configuração do banco de dados

A string de conexão está localizada em:

```text
ControleProdutosVendas2/appsettings.json
```

Configuração utilizada:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ControleProdutosVendas2DbLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Essa configuração utiliza o SQL Server LocalDB.

Caso seja utilizada outra instância do SQL Server, altere o valor de:

```text
DefaultConnection
```

---

## Criar o banco com Entity Framework

No Visual Studio, acesse:

```text
Ferramentas
→ Gerenciador de Pacotes NuGet
→ Console do Gerenciador de Pacotes
```

Execute:

```powershell
Update-Database -Project ControleProdutosVendas2.Dados -StartupProject ControleProdutosVendas2
```

Esse comando aplicará as migrations existentes e criará o banco de dados.

Resultado esperado:

```text
Build started...
Build succeeded.
Done.
```

---

## Criar o banco pelo terminal

Também é possível executar:

```bash
dotnet ef database update --project ControleProdutosVendas2.Dados --startup-project ControleProdutosVendas2
```

Caso a ferramenta do Entity Framework ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef
```

---

## Script SQL

O projeto contém o arquivo:

```text
ControleProdutosVendas2/Scripts/script.sql
```

O script possui:

- Criação do banco de dados
- Criação da tabela Produtos
- Inserção de pelo menos três registros
- Consulta de produtos
- Cadastro de produto
- Atualização de preço
- Exclusão de produto
- Chave primária
- Código de barras único
- Restrições de preço
- Restrições de estoque

Os comandos exigidos no teste estão presentes:

```sql
SELECT
INSERT
UPDATE
DELETE
```

> Utilize as migrations ou o script SQL para criar a estrutura do banco. Não é necessário executar os dois métodos no mesmo banco já criado.

---

## Executar o sistema

No Gerenciador de Soluções:

1. Clique com o botão direito no projeto `ControleProdutosVendas2`.
2. Escolha `Definir como Projeto de Inicialização`.
3. Recompile a solução.
4. Execute pelo botão verde do Visual Studio.

A aplicação será aberta em um endereço semelhante a:

```text
https://localhost:7000
```

A porta pode ser diferente dependendo da configuração do computador.

---

## Principais rotas

```text
/                         Página inicial
/produtos                 Listagem de produtos
/produtos/novo            Cadastro de produto
/produtos/editar/{id}     Edição de produto
/produtos/excluir/{id}    Exclusão de produto
/produtos/sem-estoque     Produtos sem estoque
/estoque                  Central de estoque e validade
/vendas                   Simulação de venda
```

---

## Fluxo da venda

A operação de venda funciona da seguinte maneira:

1. O usuário acessa a página de venda.
2. Seleciona um produto.
3. Informa a quantidade desejada.
4. O sistema consulta o produto no banco.
5. Verifica se a quantidade é válida.
6. Verifica se existe estoque suficiente.
7. Calcula o valor total.
8. Reduz a quantidade vendida do estoque.
9. Salva a alteração no banco.
10. Exibe o resultado da operação.

---

## Validações implementadas

### Produto

- Nome obrigatório
- Código de barras obrigatório
- Código contendo apenas números
- Código de barras único
- Preço maior que zero
- Quantidade igual ou maior que zero
- Data de validade obrigatória

### Venda

- Produto obrigatório
- Quantidade maior que zero
- Produto existente
- Produto com estoque
- Quantidade limitada ao estoque disponível

---

## Testes manuais recomendados

### Cadastro

- Cadastrar um produto válido
- Tentar cadastrar sem nome
- Tentar cadastrar sem código de barras
- Tentar cadastrar letras no código
- Tentar cadastrar código duplicado
- Tentar cadastrar preço igual a zero
- Tentar cadastrar quantidade negativa
- Cadastrar produto com estoque zero

### Pesquisa

- Pesquisar pelo nome
- Pesquisar pelo código de barras
- Pesquisar produto inexistente
- Limpar o campo de pesquisa

### Edição

- Alterar o nome
- Alterar o código
- Alterar o preço
- Alterar a quantidade
- Alterar a validade
- Tentar utilizar código duplicado
- Repor um produto sem estoque

### Exclusão

- Abrir a tela de confirmação
- Cancelar a exclusão
- Confirmar a exclusão
- Verificar se o produto foi removido

### Venda

- Realizar uma venda válida
- Conferir o valor total
- Conferir a redução do estoque
- Tentar vender quantidade zero
- Tentar vender acima do estoque
- Vender todo o estoque
- Conferir o produto na central

### Central de estoque

- Conferir produtos sem estoque
- Conferir produtos com estoque baixo
- Conferir produtos próximos do vencimento
- Conferir produtos vencidos
- Conferir produtos regulares
- Utilizar os filtros
- Utilizar a pesquisa
- Repor o estoque de um produto

### Interface

- Conferir a tela de carregamento
- Informar nome e data
- Alterar os dados do usuário
- Testar o tema claro
- Testar o tema escuro
- Atualizar a página
- Navegar por todas as telas
- Testar em uma janela menor

---

## Compilação

A solução foi recompilada em modo Release com sucesso.

```text
3 projetos compilados
0 falhas
0 avisos
```

---

## Diferenciais implementados

Além dos requisitos obrigatórios, o sistema possui:

- Central Inteligente de Estoque e Validade
- Classificação automática por prioridade
- Alertas de produtos vencidos
- Alertas de validade próxima
- Alertas de estoque baixo
- Pesquisa em tempo real
- Página de produtos sem estoque
- Reposição de estoque
- Indicadores na página inicial
- Tema claro e escuro
- Preferência de tema salva
- Tela de carregamento da studios.ti
- Identificação personalizada do usuário
- Nome e data exibidos no cabeçalho
- Máscaras brasileiras
- Interface responsiva
- Mensagens em português

---

## Melhorias futuras

Possíveis melhorias para próximas versões:

- Histórico de vendas
- Cadastro de clientes
- Cadastro de fornecedores
- Controle de entrada de mercadorias
- Relatórios de estoque
- Relatórios de vendas
- Autenticação de usuários
- Controle de permissões
- Dashboard com gráficos
- Exportação de relatórios
- Registro de data e horário das vendas
- Utilização da data de referência nos cálculos de validade

---

## Repositório

O código-fonte completo está disponível em:

```text
https://github.com/GuilhermeWilson08/ControleProdutosVendas2
```

---

## Autor

Desenvolvido por **Guilherme Wilson** para o teste técnico da vaga de **Programador Trainee da studios.ti**.
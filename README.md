# Controle de Produtos e Vendas

Sistema web desenvolvido em **Blazor Web App**, utilizando **C#**, **.NET 8**, **Entity Framework Core** e **SQL Server**.

O projeto foi criado para o teste técnico da vaga de **Programador Trainee da studios.ti**. O objetivo foi desenvolver uma aplicação organizada, funcional e simples de utilizar para gerenciamento de produtos, controle de estoque e simulação de vendas.

---

## Status do projeto

**Projeto concluído e funcional.**

As principais funcionalidades solicitadas no teste técnico foram implementadas:

- CRUD completo de produtos
- Integração com SQL Server
- Persistência com Entity Framework Core
- Simulação de vendas
- Cálculo automático do valor total
- Atualização automática do estoque
- Script SQL
- Separação da aplicação em camadas
- Validações de dados
- Interface responsiva

Além dos requisitos obrigatórios, também foram adicionadas melhorias de experiência e apresentação.

---

## Funcionalidades

### Gerenciamento de produtos

O sistema permite realizar todas as operações de um CRUD:

- Cadastrar produtos
- Listar produtos
- Pesquisar produtos
- Editar produtos
- Excluir produtos
- Consultar produtos sem estoque
- Repor a quantidade de produtos em falta

Cada produto possui os seguintes dados:

- Nome
- Código de barras
- Preço unitário
- Quantidade em estoque
- Data de validade

---

### Cadastro de produtos

Durante o cadastro, o sistema realiza validações para impedir informações inválidas.

São verificadas as seguintes condições:

- Nome obrigatório
- Código de barras obrigatório
- Código de barras contendo apenas números
- Código de barras único
- Preço maior que zero
- Quantidade igual ou maior que zero
- Data de validade obrigatória
- Limite de caracteres nos campos de texto

O preço e a quantidade possuem formatação no padrão brasileiro.

Exemplos:

```text
Preço: R$ 2.000,00
Quantidade: 2.000
```

---

### Listagem e pesquisa

A tela de produtos apresenta uma tabela com:

- Nome do produto
- Código de barras
- Preço unitário
- Quantidade em estoque
- Data de validade
- Ações disponíveis

A pesquisa pode ser realizada por:

- Nome do produto
- Código de barras

O resultado é atualizado enquanto o usuário digita.

---

### Controle de estoque

O sistema identifica visualmente a situação de cada produto:

- Estoque disponível
- Estoque baixo
- Produto sem estoque

Os produtos com quantidade igual a zero aparecem em uma página específica chamada **Em falta**.

Nessa página, o usuário pode utilizar a opção **Repor estoque**, que direciona para a edição do produto.

---

### Simulação de venda

A tela de venda permite:

- Selecionar um produto cadastrado
- Informar a quantidade desejada
- Consultar o preço unitário
- Consultar o estoque disponível
- Visualizar o valor total antes da confirmação
- Finalizar a venda
- Atualizar automaticamente o estoque

O valor total é calculado pela seguinte regra:

```text
Valor total = Preço unitário × Quantidade
```

Após a finalização:

```text
Novo estoque = Estoque atual − Quantidade vendida
```

O sistema impede:

- Venda com quantidade igual a zero
- Venda com quantidade negativa
- Venda acima do estoque disponível
- Venda de produto inexistente
- Venda de produto sem estoque

---

## Página inicial

A página inicial apresenta um resumo do sistema com:

- Quantidade de produtos cadastrados
- Total de unidades disponíveis
- Quantidade de produtos sem estoque
- Aviso de reposição
- Acesso ao gerenciamento de produtos
- Acesso à simulação de venda

Os dados são carregados diretamente do banco de dados.

---

## Interface

A aplicação possui uma interface responsiva, moderna e organizada.

Entre os recursos visuais estão:

- Tema claro
- Tema escuro
- Preferência de tema salva no navegador
- Tela de carregamento ao iniciar o sistema
- Navegação principal estilizada
- Layout adaptável
- Tabelas responsivas
- Mensagens de validação em português
- Formatação brasileira de números e valores
- Indicadores visuais de estoque
- Confirmação antes da exclusão
- Identidade visual aplicada ao sistema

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
│   ├── Scripts
│   ├── wwwroot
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

## Projeto de apresentação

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
- Tela de produtos
- Tela de venda
- Tema claro e escuro
- Tela de carregamento
- Arquivos CSS
- Arquivos JavaScript
- Configuração da aplicação

---

## Projeto de negócio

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

---

## Projeto de dados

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
- Operações de leitura e gravação no SQL Server

---

## Padrão Repository

O acesso aos produtos foi separado por meio de uma interface:

```text
IProdutoRepository
```

A implementação responsável pelo acesso ao banco é:

```text
ProdutoRepository
```

Essa separação evita que as páginas acessem diretamente o banco de dados e melhora a organização e a manutenção do código.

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

Também é possível restaurá-los pelo terminal:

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

Essa conexão utiliza o SQL Server LocalDB.

Caso seja utilizada outra instância do SQL Server, altere a propriedade:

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

O comando aplicará as migrations existentes e criará o banco de dados.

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
- Inserção de registros de exemplo
- Consulta de produtos
- Cadastro de produto
- Atualização de preço
- Exclusão de produto
- Chave primária
- Código de barras único
- Restrições de preço e estoque

Os principais comandos solicitados no teste estão presentes:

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
/produtos/sem-estoque     Produtos em falta
/vendas                   Simulação de venda
```

---

## Fluxo da venda

A operação de venda funciona da seguinte maneira:

1. O usuário acessa a tela de venda.
2. Seleciona um produto.
3. Informa a quantidade desejada.
4. O sistema consulta o produto no banco.
5. Verifica se a quantidade é válida.
6. Confere se existe estoque suficiente.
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
- Quantidade não negativa
- Data de validade obrigatória

### Venda

- Produto obrigatório
- Quantidade maior que zero
- Produto existente
- Estoque disponível
- Quantidade limitada ao estoque

---

## Testes manuais realizados

### Cadastro

- Cadastro de produto válido
- Validação de nome obrigatório
- Validação de código obrigatório
- Validação de código duplicado
- Validação de preço
- Validação de quantidade
- Cadastro de produto sem estoque

### Pesquisa

- Pesquisa por nome
- Pesquisa por código de barras
- Pesquisa de produto inexistente
- Limpeza da pesquisa

### Edição

- Alteração do nome
- Alteração do código
- Alteração do preço
- Alteração da quantidade
- Alteração da validade
- Validação de código duplicado
- Reposição de produto sem estoque

### Exclusão

- Abertura da confirmação
- Cancelamento da exclusão
- Confirmação da exclusão
- Remoção do registro da tabela

### Venda

- Venda com quantidade válida
- Cálculo do valor total
- Redução do estoque
- Bloqueio de quantidade zero
- Bloqueio de venda acima do estoque
- Venda de todo o estoque
- Exibição do produto na página Em falta

### Interface

- Tema claro
- Tema escuro
- Persistência do tema
- Tela de carregamento
- Navegação pelo menu
- Responsividade
- Máscaras de preço e quantidade

---

## Melhorias futuras

Possíveis melhorias para versões futuras:

- Histórico de vendas
- Cadastro de clientes
- Cadastro de fornecedores
- Controle de entrada de mercadorias
- Relatórios de estoque
- Relatórios de vendas
- Autenticação
- Controle de usuários
- Níveis de permissão
- Dashboard com gráficos
- Exportação de relatórios
- Registro de data e horário das vendas

---

## Repositório

O código-fonte completo está disponível em:

```text
https://github.com/GuilhermeWilson08/ControleProdutosVendas2
```

---

## Autor

Desenvolvido por **Guilherme Wilson** para o teste técnico da vaga de **Programador Trainee da studios.ti**.
# Controle de Produtos e Vendas

Sistema web desenvolvido para o teste técnico da vaga de **Programador Trainee da studios.ti**.

A aplicação foi criada para facilitar o cadastro de produtos, o acompanhamento do estoque e a realização de simulações de venda. O projeto utiliza uma arquitetura dividida em camadas, banco de dados SQL Server e uma interface responsiva com temas claro e escuro.

---

## Status do projeto

**Projeto concluído e funcional.**

O sistema possui:

- CRUD completo de produtos
- Integração com SQL Server
- Persistência com Entity Framework Core
- Simulação de vendas
- Atualização automática do estoque
- Validações de dados
- Script SQL
- Separação em camadas
- Interface responsiva
- Tema claro e escuro
- Documentação para instalação e execução

---

## Funcionalidades

### Gerenciamento de produtos

O sistema permite realizar as principais operações de gerenciamento de produtos:

- Cadastrar novos produtos
- Visualizar produtos cadastrados
- Pesquisar produtos por nome
- Pesquisar produtos por código de barras
- Editar informações de produtos
- Excluir produtos com confirmação
- Consultar produtos sem estoque
- Repor o estoque de produtos em falta

Cada produto possui:

- Nome
- Código de barras
- Preço unitário
- Quantidade em estoque
- Data de validade

---

## Cadastro de produtos

Durante o cadastro, o sistema verifica se os dados informados são válidos.

As principais validações são:

- Nome obrigatório
- Código de barras obrigatório
- Código de barras contendo somente números
- Código de barras único
- Preço maior que zero
- Quantidade igual ou maior que zero
- Data de validade obrigatória
- Limite de caracteres nos campos de texto

Os campos de preço e quantidade utilizam formatação brasileira.

Exemplos:

```text
Preço: R$ 2.000,00
Quantidade: 2.000
```

---

## Listagem e pesquisa

A página de produtos apresenta uma tabela com:

- Nome do produto
- Código de barras
- Preço unitário
- Quantidade em estoque
- Data de validade
- Botão para edição
- Botão para exclusão

A pesquisa é atualizada enquanto o usuário digita e permite localizar um produto pelo nome ou pelo código de barras.

A página também apresenta a quantidade de resultados encontrados.

---

## Controle de estoque

O sistema identifica visualmente a situação de cada produto:

- Produto com estoque disponível
- Produto com estoque baixo
- Produto sem estoque

Os produtos cuja quantidade chegou a zero são exibidos na página **Em falta**.

Nessa página, o usuário pode clicar em **Repor estoque** para acessar a edição do produto e informar uma nova quantidade.

---

## Simulação de venda

A página de venda permite:

- Selecionar um produto cadastrado
- Informar a quantidade desejada
- Consultar o preço unitário
- Consultar o estoque disponível
- Visualizar o valor total
- Finalizar a venda
- Atualizar automaticamente o estoque

O cálculo da venda utiliza a seguinte regra:

```text
Valor total = Preço unitário x Quantidade
```

Depois que a venda é confirmada, o estoque é atualizado:

```text
Novo estoque = Estoque atual - Quantidade vendida
```

O sistema impede:

- Venda com quantidade igual a zero
- Venda com quantidade negativa
- Venda acima do estoque disponível
- Venda de produto inexistente
- Venda de produto sem estoque

Ao finalizar uma venda, o sistema informa:

- Resultado da operação
- Valor total da venda
- Quantidade restante no estoque

---

## Página inicial

A página inicial apresenta uma visão geral do sistema.

Os indicadores exibidos são:

- Quantidade de produtos cadastrados
- Total de unidades disponíveis em estoque
- Quantidade de produtos sem estoque
- Aviso de produtos que precisam de reposição

Também existem acessos para:

- Gerenciamento de produtos
- Cadastro de produtos
- Produtos em falta
- Simulação de venda

Os dados apresentados são carregados diretamente do banco de dados.

---

## Interface

A aplicação possui uma interface organizada, responsiva e fácil de utilizar.

Entre os recursos visuais estão:

- Tema claro
- Tema escuro
- Preferência de tema salva no navegador
- Tela de carregamento ao iniciar o sistema
- Menu de navegação com ícones
- Layout adaptável
- Tabelas responsivas
- Formulários estilizados
- Indicadores visuais de estoque
- Mensagens de validação em português
- Formatação brasileira de preços e quantidades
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
- Página de produtos
- Página de produtos em falta
- Página de simulação de venda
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

A lógica da venda foi separada da interface para melhorar a organização e facilitar futuras alterações.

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
- Consultas ao banco de dados
- Cadastro de produtos
- Atualização de produtos
- Exclusão de produtos

---

## Padrão Repository

O acesso aos produtos foi organizado por meio da interface:

```text
IProdutoRepository
```

A implementação responsável pela comunicação com o banco é:

```text
ProdutoRepository
```

Essa separação evita que as páginas Blazor acessem diretamente o banco de dados e mantém o código mais organizado.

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

Execute o comando:

```bash
git clone https://github.com/GuilhermeWilson08/ControleProdutosVendas2.git
```

Depois entre na pasta do projeto:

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

Também é possível executar pelo terminal:

```bash
dotnet restore
```

---

## Configuração do banco de dados

A string de conexão está localizada no arquivo:

```text
ControleProdutosVendas2/appsettings.json
```

Configuração utilizada no projeto:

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

Também é possível utilizar o terminal:

```bash
dotnet ef database update --project ControleProdutosVendas2.Dados --startup-project ControleProdutosVendas2
```

Caso a ferramenta do Entity Framework ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef
```

---

## Script SQL

O projeto contém um script SQL localizado em:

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
- Restrições de preço
- Restrições de estoque

Os principais comandos solicitados no teste estão presentes:

```sql
SELECT
INSERT
UPDATE
DELETE
```

> Utilize as migrations ou o script SQL para criar a estrutura do banco. Não é necessário executar os dois métodos no mesmo banco.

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
- Tentar cadastrar letras no código de barras
- Tentar cadastrar um código duplicado
- Tentar cadastrar preço igual a zero
- Tentar cadastrar quantidade inválida
- Cadastrar produto com estoque zero

### Pesquisa

- Pesquisar pelo nome
- Pesquisar pelo código de barras
- Pesquisar um produto inexistente
- Limpar o campo de pesquisa

### Edição

- Alterar o nome
- Alterar o código de barras
- Alterar o preço
- Alterar a quantidade
- Alterar a validade
- Tentar utilizar um código duplicado
- Repor um produto sem estoque

### Exclusão

- Abrir a página de confirmação
- Cancelar a exclusão
- Confirmar a exclusão
- Verificar se o produto foi removido

### Venda

- Realizar uma venda válida
- Conferir o cálculo do valor total
- Conferir a redução do estoque
- Tentar vender quantidade zero
- Tentar vender acima do estoque
- Vender todo o estoque disponível
- Conferir o produto na página Em falta

### Interface

- Testar o tema claro
- Testar o tema escuro
- Atualizar a página e verificar se o tema permanece salvo
- Conferir a tela de carregamento
- Navegar por todas as páginas
- Testar o sistema em uma janela menor
- Conferir as máscaras de preço e quantidade

---

## Compilação

A solução foi recompilada em modo Release com o seguinte resultado:

```text
3 projetos compilados com sucesso
0 falhas
0 avisos
```

---

## Melhorias futuras

Possíveis melhorias para versões futuras:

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

---

## Repositório

O código-fonte completo está disponível em:

```text
https://github.com/GuilhermeWilson08/ControleProdutosVendas2
```

---

## Autor

Desenvolvido por **Guilherme Wilson** para o teste técnico da vaga de **Programador Trainee da studios.ti**.
# Teste Prático: Sistema de Gestão Empresa X

---

Sistema desktop desenvolvido em **C#**, utilizando **Windows Forms** e **PostgreSQL**, com o objetivo de gerenciar clientes, produtos, vendas, caixa e relatórios.

O sistema foi desenvolvido como teste prático para demonstrar conhecimentos em desenvolvimento desktop, banco de dados PostgreSQL, acesso a dados com Npgsql, organização de projeto e geração de relatórios com ReportViewer.

---

## Tecnologias utilizadas

* C#
* Windows Forms
* .NET Framework 4.6
* PostgreSQL 18.4 64-bit
* Npgsql
* ReportViewer
* Git

---

## Sobre o banco de dados

Todos os scripts de criação do banco, tabelas, views e usuário de acesso estão localizados na pasta `SISTEMA_EMPRESA_X/Scripts` dentro do projeto.

Os scripts devem ser executados na ordem numérica em que aparecem na pasta.

A pasta `Scripts` contém:

* Criação do banco de dados;
* Criação do usuário de acesso;
* Criação das tabelas de clientes e endereços;
* Criação da tabela de produtos;
* Criação das tabelas de vendas, itens da venda e caixa;
* Criação das views utilizadas para consultas e relatórios.

---

## Diagrama do banco de dados

![Diagrama do banco de dados](imagens/diagrama_banco.png)

---

## Estrutura do projeto

O projeto foi dividido em pastas para manter a organização e facilitar a manutenção.

### Pasta Classes

Armazena as classes principais do sistema, representando os objetos utilizados na aplicação.

Principais classes:

* Cliente;
* Endereco;
* Produto;
* Venda;
* VendaItem;
* Caixa.

### Pasta DAO

Armazena as classes responsáveis pela comunicação com o banco de dados PostgreSQL.

Nessa pasta ficam as operações de inserção, consulta, atualização, remoção e listagem dos dados.

Principais arquivos:

* ClienteDAO;
* ProdutoDAO;
* VendaDAO;
* CaixaDAO;
* RelatorioDAO.

### Pasta Forms

Armazena os formulários do sistema desenvolvidos com Windows Forms.

Principais telas:

* FrmPrincipal;
* FrmClientes;
* FrmProdutos;
* FrmVendas;
* frmCaixa;
* frmRelatorios;
* FrmVisualizarRelatorio.

### Pasta Relatorios

Armazena os arquivos utilizados para geração de relatórios com ReportViewer.

Os arquivos de relatório estão localizados na pasta `SISTEMA_EMPRESA_X/Relatorios`.

Arquivos principais:

* DataSet1.xsd;
* RelatorioClientes.rdlc;
* RelatorioProdutos.rdlc;
* RelatorioVendas.rdlc.

### Pasta Resources

Armazena imagens e ícones utilizados na interface gráfica do sistema.

### Pasta Scripts

Armazena os scripts SQL necessários para criação e configuração do banco de dados.

---

## Organização das pastas

![Estrutura do projeto](imagens/estrutura_projeto.png)

---

## Visão geral das telas

### Tela principal

A tela principal possui menu lateral para navegação entre os módulos do sistema.

Módulos disponíveis:

* Clientes;
* Produtos;
* Vendas;
* Caixa;
* Relatórios.

![Tela principal](imagens/tela_principal.png)

---

### Tela de cadastro de clientes

Funcionalidades:

* Cadastro de clientes;
* Edição de clientes;
* Remoção de clientes;
* Listagem de clientes;
* Registro de telefone;
* Registro de email;
* Registro de endereço do cliente.

O cadastro de clientes permite armazenar informações pessoais e dados de endereço, como CEP, logradouro, número, complemento, bairro, cidade e estado.

![Tela de clientes](imagens/tela_clientes.png)

---

### Tela de cadastro de produtos

Funcionalidades:

* Cadastro de produtos;
* Edição de produtos;
* Remoção de produtos;
* Listagem de produtos;
* Controle de descrição;
* Controle de preço;
* Controle de estoque.

![Tela de produtos](imagens/tela_produtos.png)

---

### Tela de vendas

A tela de vendas permite registrar pedidos de clientes, adicionando ou removendo produtos à lista de itens e calculando automaticamente o valor total da compra.

Funcionalidades:

* Seleção do cliente;
* Seleção dos produtos;
* Definição da quantidade;
* Adição e remoção de itens;
* Registro da forma de pagamento;
* Registro de observação da venda;
* Exibição da lista de itens da venda;
* Cálculo automático do valor total;
* Confirmação do registro da venda.

![Tela de vendas](imagens/tela_vendas.png)

---

### Tela de caixa

A tela de caixa apresenta as vendas finalizadas e os valores registrados no sistema, permitindo acompanhar as movimentações financeiras geradas pelas vendas.

Funcionalidades:

* Listagem das vendas finalizadas;
* Exibição do cliente vinculado à venda;
* Exibição da data do pedido e da conclusão;
* Exibição da observação da venda;
* Exibição da forma de pagamento;
* Cálculo do valor total em caixa;
* Atualização das informações exibidas.

![Tela de caixa](imagens/tela_caixa.png)

---

### Tela de relatórios

A tela de relatórios permite selecionar e visualizar os dados de clientes, produtos/estoque e vendas, centralizando a geração de relatórios do sistema.

Funcionalidades:

* Seleção do relatório de clientes;
* Seleção do relatório de produtos / estoque;
* Seleção do relatório de vendas;
* Exibição prévia dos dados carregados;
* Geração do relatório selecionado.

![Tela de relatórios](imagens/tela_relatorios.png)

---

### Relatório de clientes

O relatório de clientes apresenta os clientes cadastrados no sistema, exibindo informações como código, nome, CPF/CNPJ, telefone, email, cidade e estado.

![Relatório de clientes](imagens/relatorio_clientes.png)

---

### Relatório de produtos / estoque

O relatório de produtos apresenta os produtos cadastrados no sistema, exibindo informações como código, nome do produto, descrição, preço e quantidade em estoque.

![Relatório de produtos](imagens/relatorio_produtos.png)

---

### Relatório de vendas

O relatório de vendas exibe as vendas registradas no sistema, incluindo dados do pedido, cliente, data, observação, valor total e forma de pagamento.

![Relatório de vendas](imagens/relatorio_vendas.png)

---

## Como executar o projeto

1. Abrir o PostgreSQL ou pgAdmin.
2. Executar os scripts SQL disponíveis na pasta `SISTEMA_EMPRESA_X/Scripts`, seguindo a ordem numérica.
3. Conferir a string de conexão do projeto.
4. Abrir a solução no Visual Studio.
5. Restaurar os pacotes NuGet, se necessário.
6. Compilar a solução.
7. Executar o sistema.

---

## Testes realizados

Foram realizados testes manuais nas principais funcionalidades do sistema.

Testes realizados:

* Cadastro de cliente;
* Edição de cliente;
* Remoção de cliente;
* Cadastro de produto;
* Edição de produto;
* Remoção de produto;
* Registro de venda;
* Adição de itens na venda;
* Remoção de itens da venda;
* Finalização da venda;
* Registro da venda no caixa;
* Exibição das vendas finalizadas no caixa;
* Geração do relatório de clientes;
* Geração do relatório de produtos;
* Geração do relatório de vendas.

---

## Observações

O sistema foi desenvolvido com foco em organização, separação de responsabilidades e atendimento aos requisitos solicitados.

A aplicação utiliza Windows Forms para interface gráfica, PostgreSQL como banco de dados, Npgsql para comunicação com o banco e ReportViewer para geração dos relatórios.

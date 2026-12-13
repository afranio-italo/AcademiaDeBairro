# Iron Nation — Sistema de Cadastro de Alunos

Aplicativo desktop em **C# (Windows Forms, .NET Framework 4.8)** para uma academia de bairro,
desenvolvido como trabalho prático da disciplina de **Programação Orientada a Objetos**
(Tecnologia em Sistemas para Internet).

O sistema permite **cadastrar, buscar, atualizar, excluir e listar alunos**, mantendo os dados
gravados em disco em formato **JSON**.

---

## Requisitos da avaliação e onde cada um foi atendido

| Requisito | Como foi atendido |
|---|---|
| Aplicativo multi-janelas (MDI) com menu horizontal: Cadastro, Listagem e Sair | `FormPrincipal` é o contêiner MDI (`IsMdiContainer = true`) e possui um `MenuStrip` com os itens **Cadastro**, **Listagem** e **Sair** |
| Persistência dos objetos serializados em disco (XML ou JSON) | Escolhido **JSON**, com `System.Text.Json`. Classe `AlunoRepositorio` (arquivo `alunos.json`) |
| Formulário de cadastro com botões **Salvar** e **Excluir** | `FormCadastro` possui `btnSalvar` e `btnExcluir` (além de `btnBuscar` e `btnLimpar`) |
| Salvar verifica se os campos foram preenchidos e depois persiste | `btnSalvar_Click` valida todos os campos e só então grava o arquivo JSON |
| Listagem carrega e exibe os dados em forma tabular | `FormListagem` usa um `DataGridView` ligado à lista lida do JSON |
| Estratégia livre para localizar e excluir um registro | O usuário digita o **código** do aluno e clica em **Buscar**; os dados são carregados nos campos e então pode **Excluir** |

---

## Tecnologias

- C# e Windows Forms (.NET Framework 4.8)
- Visual Studio 2022
- `System.Text.Json` (pacote NuGet, restaurado automaticamente)

---

## Estrutura do projeto

```
AcademiaDeBairro.sln
AcademiaDeBairro/
├── Program.cs                  Ponto de entrada: mostra a splash e abre a janela principal
├── Aluno.cs                    Classe modelo (dados do aluno)
├── AlunoRepositorio.cs         Leitura e gravação do JSON
├── FormSplash.*                Tela de abertura (imagem + barra de carregamento)
├── FormPrincipal.*             Janela MDI com o menu
├── FormCadastro.*              Cadastro: salvar, buscar, excluir e limpar
├── FormListagem.*              Tabela com todos os alunos
├── Imagens/icone.ico           Ícone do aplicativo
└── AcademiaDeBairro.csproj
```

Cada formulário tem três arquivos: `.cs` (lógica), `.Designer.cs` (controles e aparência) e
`.resx` (recursos como ícone e imagem).

---

## Como abrir e executar

1. Se o arquivo veio por download, clique com o botão direito no `.zip` → **Propriedades** →
   **Desbloquear**, e só depois extraia. (Evita o erro `MSB3821` nos arquivos `.resx`.)
2. Extraia o zip e abra o arquivo **`AcademiaDeBairro.sln`** no Visual Studio 2022.
3. Na primeira vez, o Visual Studio baixa o pacote `System.Text.Json` (é preciso internet).
4. Pressione **F5** para executar.

O arquivo `alunos.json` é criado automaticamente, ao lado do executável
(`AcademiaDeBairro\bin\Debug\net48\`), no primeiro cadastro salvo.

---

## Como usar

1. Ao abrir, aparece a tela de abertura (clique nela para pular).
2. No menu **Cadastro**, informe código, nome, telefone, plano e data de matrícula e clique em **Salvar**.
   - Se o código já existir, os dados do aluno são **atualizados**; se não existir, um novo aluno é criado.
3. Para **excluir**: digite o código, clique em **Buscar** (os campos são preenchidos) e depois em **Excluir**.
4. No menu **Listagem**, veja todos os alunos em tabela. Ela se atualiza sozinha após salvar ou excluir.
5. **Sair** fecha o aplicativo.

---

## Persistência em JSON

A lista de alunos é serializada com `JsonSerializer.Serialize` (com `WriteIndented = true`, para
facilitar a leitura) e lida com `JsonSerializer.Deserialize<List<Aluno>>`. Exemplo do arquivo:

```json
[
  {
    "Codigo": 1001,
    "Nome": "Maria",
    "Telefone": "84 96666666",
    "Plano": "Mensal",
    "DataMatricula": "2026-12-13T10:30:00"
  }
]
```

---

## Conceitos de POO aplicados

- **Classe modelo e encapsulamento:** `Aluno` representa o aluno com propriedades públicas
  (`Codigo`, `Nome`, `Telefone`, `Plano`, `DataMatricula`).
- **Separação de responsabilidades:** a classe `AlunoRepositorio` cuida só da persistência; os
  formulários cuidam só da interface e das validações.
- **Herança:** todos os formulários herdam de `Form`.
- **Classes parciais (`partial`):** cada formulário é dividido entre o código do programador e o
  código gerado pelo Designer.
- **Comunicação entre formulários:** o `FormCadastro` acessa o formulário principal por
  `MdiParent` e chama o método público `AtualizarListagem()`, que atualiza a janela de listagem
  sem usar variáveis globais.
- **Método genérico:** `AbrirFilho<T>()` abre qualquer janela filha e evita abrir duas
  cópias da mesma janela.
- **Eventos:** cliques de botões e itens de menu, e o `Timer` da tela de abertura.

---

## Observações técnicas

- **Janela principal no Designer:** o `FormPrincipal` só vira contêiner MDI em tempo de execução
  (`IsMdiContainer = true` no construtor). No Designer ele aparece como formulário comum, com um
  painel de boas-vindas (`pnlInicio`) que mostra o mesmo visual da tela inicial. Ao executar, o painel
  é removido e a área MDI recebe o mesmo desenho (título e subtítulo).
- **Listagem:** as colunas são definidas no Designer; os dados entram em tempo de execução, lidos do JSON.

---

## Identidade visual

- Nome: **Iron Nation**
- Paleta: preto, cinza, azul e branco
- Ícone: capacete espartano, aplicado nas janelas e no executável
- Tela de abertura com a marca e barra de carregamento

---

## Possíveis melhorias futuras

- Gerar o código do aluno automaticamente (evita códigos repetidos digitados por engano)
- Validar o formato do telefone
- Campo de pesquisa por nome na listagem
- Outras entidades (instrutores, planos, pagamentos) e relatórios
- Troca do arquivo JSON por um banco de dados

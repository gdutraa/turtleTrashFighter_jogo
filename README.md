# Turtle Trash Fighter

<div align="center">

[![Assista à demonstração do Turtle Trash Fighter](https://img.youtube.com/vi/[ID_DO_VIDEO]/maxresdefault.jpg)](https://www.youtube.com/watch?v=[ID_DO_VIDEO])

▶️ Clique na imagem para assistir à demonstração

</div>

<div align="center">

*Um jogo sobre reciclagem: ajude a tartaruga a limpar o oceano e aprenda o descarte correto do lixo*

[![Unity](https://img.shields.io/badge/Unity-[versão]-000000?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Python](https://img.shields.io/badge/Python-3776AB?logo=python&logoColor=white)](https://www.python.org/)
[![API](https://img.shields.io/badge/API-ttf--api-3b82f6)](https://github.com/pedronjm/ttf-api)

<p align="center">
  <a href="#sobre"><img src="https://img.shields.io/badge/Sobre-6366f1?style=for-the-badge&logo=book&logoColor=white" /></a>
  <a href="#funcionalidades"><img src="https://img.shields.io/badge/Funcionalidades-8b5cf6?style=for-the-badge&logo=star&logoColor=white" /></a>
  <a href="#tecnologias"><img src="https://img.shields.io/badge/Tecnologias-ec4899?style=for-the-badge&logo=stackshare&logoColor=white" /></a>
  <a href="#instalação"><img src="https://img.shields.io/badge/Instalação-10b981?style=for-the-badge&logo=download&logoColor=white" /></a>
  <a href="#como-jogar"><img src="https://img.shields.io/badge/Como_jogar-f59e0b?style=for-the-badge&logo=rocket&logoColor=white" /></a>
  <a href="#integração-com-a-api"><img src="https://img.shields.io/badge/API-3b82f6?style=for-the-badge&logo=fastapi&logoColor=white" /></a>
</p>

</div>

---

## Sobre

*Turtle Trash Fighter* é um jogo [2D/3D] sobre reciclagem e preservação dos oceanos. O jogador controla [descreva o personagem e a mecânica principal: ex.: uma tartaruga que recolhe e separa o lixo do mar] e aprende, jogando, como descartar cada tipo de resíduo.

### Problema que aborda

- *Poluição dos oceanos* e o impacto do lixo plástico na vida marinha
- *Falta de conscientização* sobre a coleta seletiva e o descarte correto
- *Pouco engajamento* em conteúdos educativos tradicionais

### Diferenciais

- *Educação através do jogo:* [explique como o jogador aprende reciclagem]
- *Progresso salvo:* sistema de saves e menu de continuação
- *Integração com API:* [login, pontuação e ranking online]
- *Projeto de Tecnologia Sustentável*, feito para [disciplina/instituição]

---

## Funcionalidades

### Jogabilidade

- [Mecânica principal, ex.: movimentação e coleta de lixo]
- [Tipos de lixo e lixeiras/categorias de reciclagem]
- [Fases, dificuldade ou inimigos]
- [Pontuação, vidas ou tempo]

### Menu e saves

- Menu principal com [novo jogo, continuar, ranking, sair]
- Sistema de saves de progresso
- [Múltiplos slots de save, se houver]

### Online

- [Cadastro e login de jogadores]
- [Envio de pontuação]
- [Ranking global]

---

## Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| [Unity](https://unity.com/) | [versão] | Engine do jogo |
| C# | - | Scripts e lógica do jogo |
| [ttf-api](https://github.com/pedronjm/ttf-api) | - | API REST do jogo |
| Python | [versão] | Script de teste de integração |

### Ferramentas

- *Controle de versão:* Git e GitHub
- *IDE:* [Visual Studio / VS Code / Rider]
- *Arte e áudio:* [Aseprite, Photoshop, Audacity, etc.]

---

## Instalação

### Pré-requisitos

- Unity Hub e Unity [versão exata]
- Git
- A [ttf-api](https://github.com/pedronjm/ttf-api) em execução (opcional, para os recursos online)
- Python 3 (apenas para rodar o teste de integração)

### 1. Clone os repositórios

```bash
git clone https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter.git
git clone https://github.com/pedronjm/ttf-api.git
```

### 2. Abra o projeto no Unity

1. Abra o Unity Hub e clique em *Add > Add project from disk*
2. Selecione a pasta `Tecnologia-sustentavel-Turtle-trash-fighter`
3. Aguarde a importação dos assets
4. Abra a cena inicial: `Assets/[caminho]/[NomeDaCena].unity`

### 3. Configure a API

Defina o endereço da API em `[arquivo/script onde a URL é configurada]`:

| Ambiente | URL base |
|----------|----------|
| Local | `http://localhost:[porta]` |
| Produção | `[URL da API hospedada]` |

### 4. Execute

Clique em *Play* ▶ no editor do Unity.

---

## Como jogar

### Controles

| Ação | Tecla |
|------|-------|
| Mover | `[WASD / setas]` |
| [Ação] | `[tecla]` |
| Pausar | `[Esc]` |

### Objetivo

1. *Inicie* um novo jogo ou continue um save
2. *[Passo da mecânica principal]*
3. *[Passo seguinte]*
4. *Finalize a fase* e acompanhe sua pontuação no ranking

---

## Integração com a API

O jogo se comunica com a [ttf-api](https://github.com/pedronjm/ttf-api) para [autenticação, saves e ranking].

| Documento | Conteúdo |
|-----------|----------|
| [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) | Guia completo de integração |
| [INTEGRATION_SUMMARY.md](INTEGRATION_SUMMARY.md) | Resumo da integração |
| [MENU_SAVES_README.md](MENU_SAVES_README.md) | Menu e sistema de saves |

---

## Arquitetura

```
┌──────────────────┐      HTTP / REST      ┌──────────────────┐         ┌──────────────┐
│   Jogo (Unity)   │ ────────────────────► │     ttf-api      │ ──────► │ [Banco]      │
└──────────────────┘                       └──────────────────┘         └──────────────┘
```

### Estrutura do projeto

```
Assets/              # Cenas, scripts, sprites, áudio e prefabs
Packages/            # Dependências do Unity
ProjectSettings/     # Configurações do projeto
INTEGRATION_GUIDE.md
INTEGRATION_SUMMARY.md
MENU_SAVES_README.md
test_integration.py  # Teste de integração com a API
```

---

## Testes

Com a API em execução, rode o teste de integração:

```bash
python test_integration.py
```

---

## Build

1. No Unity, abra *File > Build Settings*
2. Escolha a plataforma ([Windows / WebGL / Android])
3. Adicione as cenas ao build
4. Clique em *Build*

---

## Próximos passos

- [Novas fases]
- [Novos tipos de lixo]
- [Conquistas e ranking semanal]

---

## Contribuindo

1. Faça um *fork* do projeto
2. Crie uma *branch* (`git checkout -b feature/MinhaFeature`)
3. Faça o *commit* (`git commit -m 'Adiciona MinhaFeature'`)
4. Envie a branch (`git push origin feature/MinhaFeature`)
5. Abra um *Pull Request*

---

## Reportar Bugs

Abra uma issue no [jogo](https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter/issues) ou na [API](https://github.com/pedronjm/ttf-api/issues) com:

- Descrição do problema
- Passos para reproduzir
- Comportamento esperado e atual
- Capturas de tela, se houver
- Ambiente (sistema operacional e versão do Unity)

---

## Autores

- *Pedro* - Desenvolvimento - [@pedronjm](https://github.com/pedronjm)
- *[Nome]* - [Função]

Projeto desenvolvido em [instituição/disciplina: Tecnologia Sustentável].

---

<div align="center">
<a href="#turtle-trash-fighter"><img src="https://img.shields.io/badge/⬆️_Voltar_ao_Topo-6366f1?style=for-the-badge" /></a>
</div># Turtle Trash Fighter

<div align="center">

[![Assista à demonstração do Turtle Trash Fighter](https://img.youtube.com/vi/[ID_DO_VIDEO]/maxresdefault.jpg)](https://www.youtube.com/watch?v=[ID_DO_VIDEO])

▶️ Clique na imagem para assistir à demonstração

</div>

<div align="center">

*Um jogo sobre reciclagem: ajude a tartaruga a limpar o oceano e aprenda o descarte correto do lixo*

[![Unity](https://img.shields.io/badge/Unity-[versão]-000000?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Python](https://img.shields.io/badge/Python-3776AB?logo=python&logoColor=white)](https://www.python.org/)
[![API](https://img.shields.io/badge/API-ttf--api-3b82f6)](https://github.com/pedronjm/ttf-api)

<p align="center">
  <a href="#sobre"><img src="https://img.shields.io/badge/Sobre-6366f1?style=for-the-badge&logo=book&logoColor=white" /></a>
  <a href="#funcionalidades"><img src="https://img.shields.io/badge/Funcionalidades-8b5cf6?style=for-the-badge&logo=star&logoColor=white" /></a>
  <a href="#tecnologias"><img src="https://img.shields.io/badge/Tecnologias-ec4899?style=for-the-badge&logo=stackshare&logoColor=white" /></a>
  <a href="#instalação"><img src="https://img.shields.io/badge/Instalação-10b981?style=for-the-badge&logo=download&logoColor=white" /></a>
  <a href="#como-jogar"><img src="https://img.shields.io/badge/Como_jogar-f59e0b?style=for-the-badge&logo=rocket&logoColor=white" /></a>
  <a href="#integração-com-a-api"><img src="https://img.shields.io/badge/API-3b82f6?style=for-the-badge&logo=fastapi&logoColor=white" /></a>
</p>

</div>

---

## Sobre

*Turtle Trash Fighter* é um jogo [2D/3D] sobre reciclagem e preservação dos oceanos. O jogador controla [descreva o personagem e a mecânica principal: ex.: uma tartaruga que recolhe e separa o lixo do mar] e aprende, jogando, como descartar cada tipo de resíduo.

### Problema que aborda

- *Poluição dos oceanos* e o impacto do lixo plástico na vida marinha
- *Falta de conscientização* sobre a coleta seletiva e o descarte correto
- *Pouco engajamento* em conteúdos educativos tradicionais

### Diferenciais

- *Educação através do jogo:* [explique como o jogador aprende reciclagem]
- *Progresso salvo:* sistema de saves e menu de continuação
- *Integração com API:* [login, pontuação e ranking online]
- *Projeto de Tecnologia Sustentável*, feito para [disciplina/instituição]

---

## Funcionalidades

### Jogabilidade

- [Mecânica principal, ex.: movimentação e coleta de lixo]
- [Tipos de lixo e lixeiras/categorias de reciclagem]
- [Fases, dificuldade ou inimigos]
- [Pontuação, vidas ou tempo]

### Menu e saves

- Menu principal com [novo jogo, continuar, ranking, sair]
- Sistema de saves de progresso
- [Múltiplos slots de save, se houver]

### Online

- [Cadastro e login de jogadores]
- [Envio de pontuação]
- [Ranking global]

---

## Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| [Unity](https://unity.com/) | [versão] | Engine do jogo |
| C# | - | Scripts e lógica do jogo |
| [ttf-api](https://github.com/pedronjm/ttf-api) | - | API REST do jogo |
| Python | [versão] | Script de teste de integração |

### Ferramentas

- *Controle de versão:* Git e GitHub
- *IDE:* [Visual Studio / VS Code / Rider]
- *Arte e áudio:* [Aseprite, Photoshop, Audacity, etc.]

---

## Instalação

### Pré-requisitos

- Unity Hub e Unity [versão exata]
- Git
- A [ttf-api](https://github.com/pedronjm/ttf-api) em execução (opcional, para os recursos online)
- Python 3 (apenas para rodar o teste de integração)

### 1. Clone os repositórios

```bash
git clone https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter.git
git clone https://github.com/pedronjm/ttf-api.git
```

### 2. Abra o projeto no Unity

1. Abra o Unity Hub e clique em *Add > Add project from disk*
2. Selecione a pasta `Tecnologia-sustentavel-Turtle-trash-fighter`
3. Aguarde a importação dos assets
4. Abra a cena inicial: `Assets/[caminho]/[NomeDaCena].unity`

### 3. Configure a API

Defina o endereço da API em `[arquivo/script onde a URL é configurada]`:

| Ambiente | URL base |
|----------|----------|
| Local | `http://localhost:[porta]` |
| Produção | `[URL da API hospedada]` |

### 4. Execute

Clique em *Play* ▶ no editor do Unity.

---

## Como jogar

### Controles

| Ação | Tecla |
|------|-------|
| Mover | `[WASD / setas]` |
| [Ação] | `[tecla]` |
| Pausar | `[Esc]` |

### Objetivo

1. *Inicie* um novo jogo ou continue um save
2. *[Passo da mecânica principal]*
3. *[Passo seguinte]*
4. *Finalize a fase* e acompanhe sua pontuação no ranking

---

## Integração com a API

O jogo se comunica com a [ttf-api](https://github.com/pedronjm/ttf-api) para [autenticação, saves e ranking].

| Documento | Conteúdo |
|-----------|----------|
| [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) | Guia completo de integração |
| [INTEGRATION_SUMMARY.md](INTEGRATION_SUMMARY.md) | Resumo da integração |
| [MENU_SAVES_README.md](MENU_SAVES_README.md) | Menu e sistema de saves |

---

## Arquitetura

```
┌──────────────────┐      HTTP / REST      ┌──────────────────┐         ┌──────────────┐
│   Jogo (Unity)   │ ────────────────────► │     ttf-api      │ ──────► │ [Banco]      │
└──────────────────┘                       └──────────────────┘         └──────────────┘
```

### Estrutura do projeto

```
Assets/              # Cenas, scripts, sprites, áudio e prefabs
Packages/            # Dependências do Unity
ProjectSettings/     # Configurações do projeto
INTEGRATION_GUIDE.md
INTEGRATION_SUMMARY.md
MENU_SAVES_README.md
test_integration.py  # Teste de integração com a API
```

---

## Testes

Com a API em execução, rode o teste de integração:

```bash
python test_integration.py
```

---

## Build

1. No Unity, abra *File > Build Settings*
2. Escolha a plataforma ([Windows / WebGL / Android])
3. Adicione as cenas ao build
4. Clique em *Build*

---

## Próximos passos

- [Novas fases]
- [Novos tipos de lixo]
- [Conquistas e ranking semanal]

---

## Contribuindo

1. Faça um *fork* do projeto
2. Crie uma *branch* (`git checkout -b feature/MinhaFeature`)
3. Faça o *commit* (`git commit -m 'Adiciona MinhaFeature'`)
4. Envie a branch (`git push origin feature/MinhaFeature`)
5. Abra um *Pull Request*

---

## Reportar Bugs

Abra uma issue no [jogo](https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter/issues) ou na [API](https://github.com/pedronjm/ttf-api/issues) com:

- Descrição do problema
- Passos para reproduzir
- Comportamento esperado e atual
- Capturas de tela, se houver
- Ambiente (sistema operacional e versão do Unity)

---

## Autores

- *Pedro* - Desenvolvimento - [@pedronjm](https://github.com/pedronjm)
- *[Nome]* - [Função]

Projeto desenvolvido em [instituição/disciplina: Tecnologia Sustentável].

---

<div align="center">
<a href="#turtle-trash-fighter"><img src="https://img.shields.io/badge/⬆️_Voltar_ao_Topo-6366f1?style=for-the-badge" /></a>
</div>

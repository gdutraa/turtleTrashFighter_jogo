# Turtle Trash Fighter

<div align="center">

Assista à demonstração do Turtle Trash Fighter: https://youtu.be/W6BGz49F-Z4
</div>

<div align="center">

Acesse nosso site para acessar um guia para construção do seu próprio projeto: https://pedronjm.github.io/ttf-Aplica/#etapa-11c
</div>

<div align="center">

*Um jogo sobre reciclagem: enfrente inimigos, recolha os resíduos e aprenda o descarte correto do lixo*

[![Unity](https://img.shields.io/badge/Unity-6.3-000000?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Python](https://img.shields.io/badge/Python-3776AB?logo=python&logoColor=white)](https://www.python.org/)
[![API](https://img.shields.io/badge/API-ttf--api-6DB33F?logo=springboot&logoColor=white)](https://github.com/pedronjm/ttf-api)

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

*Turtle Trash Fighter* é um jogo [2D/3D] de ação sobre reciclagem e preservação do meio ambiente. O jogador escolhe um personagem, enfrenta inimigos e recolhe resíduos espalhados pelas fases, aprendendo na prática como separar cada tipo de lixo.

### Problema que aborda

- *Poluição* causada pelo descarte incorreto de lixo
- *Falta de conscientização* sobre a coleta seletiva
- *Pouco engajamento* em conteúdos educativos tradicionais

### Diferenciais

- *Educação através do jogo:* o jogador coleta e classifica resíduos de seis tipos
- *Progresso na nuvem:* os saves ficam na API e podem ser acessados de qualquer dispositivo
- *Vários slots de save* por conta, com checkpoints e percentual de conclusão
- *Controles personalizáveis,* salvos junto com a conta do jogador
- *Projeto de Tecnologia Sustentável,* desenvolvido no CEFET-MG

---

## Funcionalidades

### Jogabilidade

- Escolha entre três personagens: Guerreiro, Arqueiro e Mago
- Ataque curto (corpo a corpo) e ataque longo (à distância)
- Dash, pulo e interação com o cenário
- Coleta de resíduos: maçã, vidro, papel, plástico, metal e eletrônicos
- Inimigos, checkpoints e níveis de dificuldade
- Tutorial inicial
- Pontuação, vida e contador de mortes

### Menu e saves

- Menu principal com acesso aos saves
- Vários slots de save por jogador
- Itens coletados e inimigos derrotados são lembrados ao carregar o save
- Percentual de conclusão de cada save

### Online

- Cadastro e login de jogadores
- Saves e configurações salvos na nuvem
- Volume e teclas remapeadas mantidos por conta

---

## Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| [Unity](https://unity.com/) | 6.3 | Engine do jogo |
| C# | - | Scripts e lógica do jogo |
| [ttf-api](https://github.com/pedronjm/ttf-api) | - | API REST (Spring Boot + PostgreSQL) |
| Python | 3.x | Script de teste de integração |

### Ferramentas

- *Controle de versão:* Git e GitHub
- *IDE:* [Visual Studio / VS Code / Rider]
- *Hospedagem da API:* Render

---

## Instalação

### Pré-requisitos

- Unity Hub e Unity 6.3
- Git
- Python 3 (apenas para rodar o teste de integração)
- A [ttf-api](https://github.com/pedronjm/ttf-api) (use a versão hospedada ou rode localmente)

### 1. Clone os repositórios

```bash
git clone https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter.git

# Opcional: apenas para rodar a API localmente
git clone https://github.com/pedronjm/ttf-api.git
```

### 2. Abra o projeto no Unity

1. Abra o Unity Hub e clique em *Add > Add project from disk*
2. Selecione a pasta `Tecnologia-sustentavel-Turtle-trash-fighter`
3. Abra com o Unity 6.3 e aguarde a importação dos assets
4. Abra a cena inicial: `Assets/[caminho]/[NomeDaCena].unity`

### 3. Configure a API

O endereço da API é definido em `RemoteSaveService.cs`.

| Ambiente | URL base |
|----------|----------|
| Produção | `https://ttf-api.onrender.com` |
| Local | `http://localhost:8080` |

> Para usar a API local, siga as instruções do README do [ttf-api](https://github.com/pedronjm/ttf-api#instalação). Se a API hospedada estiver inativa, a primeira requisição pode demorar alguns segundos.

### 4. Execute

Clique em *Play* ▶ no editor do Unity.

---

## Como jogar

### Controles

| Ação | Tecla padrão |
|------|--------------|
| Mover para esquerda / direita | `[A / D ou setas]` |
| Pular | `[Espaço]` |
| Interagir | `E` |
| Dash | `Shift` |
| Ataque curto | Botão esquerdo do mouse |
| Ataque longo | Botão direito do mouse |
| Pausar | `[Esc]` |

> As teclas acima são as padrões. As configurações de teclas e volume ficam salvas na conta do jogador.

### Passo a passo

1. *Crie sua conta* ou entre com login e senha
2. *Escolha um slot de save* e o seu personagem
3. *Explore a fase,* derrote inimigos e recolha os resíduos
4. *Passe pelos checkpoints* para salvar o progresso
5. *Acompanhe* sua pontuação e o percentual de conclusão

---

## Integração com a API

O jogo se comunica com a [ttf-api](https://github.com/pedronjm/ttf-api) para autenticação, saves e configurações.

```
Unity (registro/login) → API gera o JWT → Unity guarda o token
   → Unity envia PUT /saves (autenticado) → API persiste no banco de dados
```

| Rota | Uso no jogo |
|------|-------------|
| `POST /auth/register` | Cadastro do jogador |
| `POST /auth/login` | Login e obtenção do token |
| `GET /saves` | Lista os slots de save |
| `PUT /saves` | Salva o progresso de um slot |
| `DELETE /saves/{slotIndex}` | Exclui um slot |
| `GET /settings` e `PUT /settings` | Carrega e salva volume e teclas |

A lista completa de endpoints está no [README da API](https://github.com/pedronjm/ttf-api).

### Documentação do projeto

| Documento | Conteúdo |
|-----------|----------|
| [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) | Guia completo de integração |
| [INTEGRATION_SUMMARY.md](INTEGRATION_SUMMARY.md) | Resumo da integração |
| [MENU_SAVES_README.md](MENU_SAVES_README.md) | Menu e sistema de saves |

---

## Arquitetura

```
┌──────────────────┐   HTTP / REST + JWT   ┌──────────────────┐         ┌────────────┐
│   Jogo (Unity)   │ ────────────────────► │     ttf-api      │ ──────► │ PostgreSQL │
└──────────────────┘                       └──────────────────┘         └────────────┘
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

Com a API disponível, rode o teste de integração:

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
- [Novos inimigos e tipos de resíduo]
- [Ranking entre jogadores]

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

- *Pedro Nicolini* - Desenvolvimento - [@pedronjm](https://github.com/pedronjm)
- *Gabriel Dutra* - Desenvolvimento - [@gdutraa](https://github.com/gdutraa)

Projeto acadêmico do curso de Desenvolvimento de Sistemas do *CEFET-MG, campus Timóteo*.

---

<div align="center">
<a href="#turtle-trash-fighter"><img src="https://img.shields.io/badge/⬆️_Voltar_ao_Topo-6366f1?style=for-the-badge" /></a>
</div>

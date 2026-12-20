# 🐢 Turtle Trash Fighter

<div align="center">

**Um jogo sobre reciclagem: enfrente inimigos, recolha resíduos e aprenda o descarte correto do lixo.**

[![Unity](https://img.shields.io/badge/Unity-6.3-000000?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Python](https://img.shields.io/badge/Python-3776AB?logo=python&logoColor=white)](https://www.python.org/)
[![API](https://img.shields.io/badge/API-TTF_API-6DB33F?logo=springboot&logoColor=white)](https://github.com/gdutraa/turtleTrashFighter_api)

[![Jogo](https://img.shields.io/badge/Jogo-6366f1?style=for-the-badge&logo=unity&logoColor=white)](https://github.com/gdutraa/turtleTrashFighter_jogo)
[![API](https://img.shields.io/badge/API-8b5cf6?style=for-the-badge&logo=springboot&logoColor=white)](https://github.com/gdutraa/turtleTrashFighter_api)
[![Aplicativo](https://img.shields.io/badge/Aplicativo-ec4899?style=for-the-badge&logo=android&logoColor=white)](https://github.com/gdutraa/turtleTrashFighter_app)

**[▶️ Demonstração](https://youtu.be/W6BGz49F-Z4) | [🌐 Guia do Projeto](https://pedronjm.github.io/ttf-Aplica/#etapa-11c)**

</div>

---

## 📌 Sobre

*Turtle Trash Fighter* é um jogo de ação 2D sobre reciclagem e preservação do meio ambiente. O jogador escolhe um personagem, enfrenta inimigos e recolhe resíduos espalhados pelas fases, aprendendo na prática como separar cada tipo de lixo.

### Problema que aborda

- **Poluição:** causada pelo descarte incorreto de lixo.
- **Falta de conscientização:** sobre a coleta seletiva.
- **Pouco engajamento:** em conteúdos educativos tradicionais.

### Diferenciais

- **Educação através do jogo:** coleta e classificação de resíduos de seis tipos.
- **Progresso na nuvem:** saves armazenados na API e acessíveis de diferentes dispositivos.
- **Vários slots de save:** por conta, com checkpoints e percentual de conclusão.
- **Controles personalizáveis:** configurações salvas junto com a conta do jogador.
- **Projeto de Tecnologia Sustentável:** desenvolvido no CEFET-MG.

---

## ⭐ Funcionalidades

### Jogabilidade

- Escolha entre três personagens: Guerreiro, Arqueiro e Mago.
- Ataque curto (corpo a corpo) e ataque longo (à distância).
- Dash, pulo e interação com o cenário.
- Coleta de resíduos: maçã, vidro, papel, plástico, metal e eletrônicos.
- Inimigos, checkpoints e níveis de dificuldade.
- Tutorial inicial.
- Pontuação, vida e contador de mortes.

### Menu e saves

- Menu principal com acesso aos saves.
- Vários slots de save por jogador.
- Itens coletados e inimigos derrotados são lembrados ao carregar o save.
- Percentual de conclusão de cada save.

### Recursos online

- Cadastro e login de jogadores.
- Saves e configurações armazenados na nuvem.
- Volume e teclas remapeadas mantidos por conta.

---

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| [Unity](https://unity.com/) | 6.3 | Engine do jogo |
| C# | - | Scripts e lógica do jogo |
| [TTF API](https://github.com/gdutraa/turtleTrashFighter_api) | - | API REST (Spring Boot + PostgreSQL) |
| [Python](https://www.python.org/) | 3.x | Script de teste de integração |

### Ferramentas

- **Controle de versão:** Git e GitHub.
- **IDE:** Visual Studio / VS Code / Rider.
- **Hospedagem da API:** Render.

---

## 📥 Instalação

### Pré-requisitos

- Unity Hub e Unity 6.3.
- Git.
- Python 3 (apenas para rodar o teste de integração).
- A [TTF API](https://github.com/gdutraa/turtleTrashFighter_api), hospedada ou executada localmente.

### 1. Clone os repositórios

```bash
git clone https://github.com/gdutraa/turtleTrashFighter_jogo.git

# Opcional: para executar a API localmente
git clone https://github.com/gdutraa/turtleTrashFighter_api.git
```

### 2. Abra o projeto no Unity

1. Abra o Unity Hub e clique em **Add > Add project from disk**.
2. Selecione a pasta `turtleTrashFighter_jogo`.
3. Abra com o Unity 6.3 e aguarde a importação dos assets.
4. Abra a cena inicial do jogo.

### 3. Configure a API

O endereço da API é definido em `RemoteSaveService.cs`.

| Ambiente | URL base |
|----------|----------|
| Produção | `https://ttf-api.onrender.com` |
| Local | `http://localhost:8080` |

Para usar a API localmente, siga as instruções do README da [TTF API](https://github.com/gdutraa/turtleTrashFighter_api).

> Se a API hospedada estiver inativa, a primeira requisição pode demorar alguns segundos.

### 4. Execute

Clique em **Play** ▶ no editor do Unity.

---

## 🎮 Como jogar

### Controles

| Ação | Tecla padrão |
|------|--------------|
| Mover para esquerda / direita | A / D ou setas |
| Pular | Espaço |
| Interagir | E |
| Dash | Shift |
| Ataque curto | Botão esquerdo do mouse |
| Ataque longo | Botão direito do mouse |
| Pausar | Esc |

> As teclas acima são as padrões. As configurações de teclas e volume podem ser salvas na conta do jogador.

### Passo a passo

1. **Crie sua conta** ou entre com login e senha.
2. **Escolha um slot de save** e seu personagem.
3. **Explore a fase**, derrote inimigos e recolha resíduos.
4. **Passe pelos checkpoints** para salvar o progresso.
5. **Acompanhe** sua pontuação e percentual de conclusão.

---

## 🔗 Integração com a API

O jogo se comunica com a [TTF API](https://github.com/gdutraa/turtleTrashFighter_api) para autenticação, gerenciamento de saves e configurações.

### Fluxo de comunicação

```text
Unity (registro/login) → API gera o JWT → Unity guarda o token
     → Unity envia PUT /saves (autenticado)
     → API persiste no banco de dados
```

### Principais endpoints utilizados

| Rota | Uso no jogo |
|------|-------------|
| `POST /auth/register` | Cadastro do jogador |
| `POST /auth/login` | Login e obtenção do token |
| `GET /saves` | Lista os slots de save |
| `PUT /saves` | Salva o progresso de um slot |
| `DELETE /saves/{slotIndex}` | Exclui um slot |
| `GET /settings` e `PUT /settings` | Carrega e salva volume e teclas |

A documentação completa dos endpoints está no [README da API](https://github.com/gdutraa/turtleTrashFighter_api).

### Documentação adicional

| Documento | Conteúdo |
|-----------|----------|
| [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) | Guia completo de integração |
| [INTEGRATION_SUMMARY.md](INTEGRATION_SUMMARY.md) | Resumo da integração |
| [MENU_SAVES_README.md](MENU_SAVES_README.md) | Menu e sistema de saves |

---

## 🏗️ Arquitetura

```text
┌──────────────────┐   HTTP / REST + JWT   ┌──────────────────┐
│   Jogo (Unity)   │ ────────────────────► │     TTF API      │
└──────────────────┘                       └────────┬─────────┘
                                                   │
                                                   ▼
                                           ┌────────────┐
                                           │ PostgreSQL │
                                           └────────────┘
```

### Estrutura do projeto

```text
Assets/              # Cenas, scripts, sprites, áudio e prefabs
Packages/            # Dependências do Unity
ProjectSettings/     # Configurações do projeto
INTEGRATION_GUIDE.md
INTEGRATION_SUMMARY.md
MENU_SAVES_README.md
test_integration.py  # Teste de integração com a API
```

---

## 🧪 Testes

Com a API disponível, execute o teste de integração:

```bash
python test_integration.py
```

---

## 📦 Build

1. No Unity, abra **File > Build Settings**.
2. Escolha a plataforma desejada.
3. Adicione as cenas ao build.
4. Clique em **Build**.

---

## 🚀 Próximos passos

- Novas fases.
- Novos inimigos e tipos de resíduo.
- Ranking entre jogadores.

---

## 🤝 Projetos relacionados

O Turtle Trash Fighter faz parte de um ecossistema composto por três projetos:

| Projeto | Descrição | Repositório |
|---------|-----------|-------------|
| 🎮 Jogo | Jogo desenvolvido em Unity | [turtleTrashFighter_jogo](https://github.com/gdutraa/turtleTrashFighter_jogo) |
| ⚙️ API | Backend, autenticação e persistência de dados | [turtleTrashFighter_api](https://github.com/gdutraa/turtleTrashFighter_api) |
| 📱 Aplicativo | Aplicativo complementar do projeto | [turtleTrashFighter_app](https://github.com/gdutraa/turtleTrashFighter_app) |

---

## 🤝 Contribuindo

1. Faça um *fork* do projeto.
2. Crie uma *branch* (`git checkout -b feature/MinhaFeature`).
3. Faça o *commit* (`git commit -m 'Adiciona MinhaFeature'`).
4. Envie a branch (`git push origin feature/MinhaFeature`).
5. Abra um *Pull Request*.

---

## 🐛 Reportar Bugs

Abra uma issue no [repositório do jogo](https://github.com/gdutraa/turtleTrashFighter_jogo) ou na [API](https://github.com/gdutraa/turtleTrashFighter_api) com:

- Descrição do problema.
- Passos para reproduzir.
- Comportamento esperado e atual.
- Capturas de tela, se houver.
- Ambiente (sistema operacional e versão do Unity).

---

## 👨‍💻 Autores

- **Gabriel Dutra** — Desenvolvimento — [@gdutraa](https://github.com/gdutraa).
- **Pedro Nicolini** — Desenvolvimento — [@pedronjm](https://github.com/pedronjm).

Projeto acadêmico do curso de Desenvolvimento de Sistemas da **UFCI-MG (antigo CEFET-MG), campus Timóteo**.

---

<div align="center">

[![Voltar ao topo](https://img.shields.io/badge/⬆️_Voltar_ao_Topo-6366f1?style=for-the-badge)](#-turtle-trash-fighter)

</div>

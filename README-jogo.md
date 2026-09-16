# Turtle Trash Fighter 🐢

Jogo 2D de ação/plataforma feito em **Unity + C#**, com temática de educação ambiental: uma tartaruga (mutada pelo descarte incorreto de lixo nos oceanos) percorre fases coletando resíduos e descartando-os na lixeira correta, enquanto enfrenta inimigos e um chefão inspirado nos vilões da poluição marinha.

Este repositório contém o código-fonte do jogo. Para o backend de contas/saves, veja [`ttf-api`](https://github.com/pedronjm/ttf-api). Para a aplicação complementar usada como guia de desenvolvimento, veja [`ttf-Aplica`](https://github.com/pedronjm/ttf-Aplica).

> Projeto acadêmico do curso de Desenvolvimento de Sistemas — CEFET-MG, campus Timóteo. Desenvolvido por **Gabriel Dutra** e **Pedro Nicolini**.

## Sobre o jogo

Devido ao descarte incorreto de lixo, a tartaruga Gusheel sofreu uma mutação que a transformou em uma figura humanoide. Além de buscar justiça pela destruição de seu lar, ela pretende conscientizar as pessoas sobre o impacto do lixo nos oceanos.

- Gênero: ação/plataforma 2D, com inspiração em *Hollow Knight* (combate e desenho de mapa) e jogos de reciclagem como *LumbearJack*.
- Engine: Unity (2D), C#.
- Três personagens jogáveis: **Guerreiro** (corpo a corpo), **Arqueiro** e **Mago** (ataque à distância).
- Coleta de resíduos (maçã/orgânico, garrafa/plástico, papel, vidro, metal, eletrônicos) que precisam ser descartados na lixeira correta para pontuar.
- Inimigos, checkpoints com respawn e um chefão de fase (referência a um canudo plástico).
- Login, registro e save de progresso na nuvem através da [API](https://github.com/pedronjm/ttf-api), com suporte a múltiplos slots de save.

## Controles padrão

| Ação | Tecla |
|---|---|
| Mover para a esquerda | `A` |
| Mover para a direita | `D` |
| Pular | `Espaço` |
| Dash | `Shift esquerdo` |
| Interagir / usar checkpoint | `E` |
| Ataque corpo a corpo | `Clique esquerdo` |
| Ataque à distância | `Clique direito` |
| Pausar | `Esc` |

As teclas podem ser remapeadas no menu de opções (**Configurações → Controles**).

## Requisitos

- [Unity Hub](https://unity.com/download)
- Unity **2022 LTS** ou superior (versão 2D)
- Visual Studio Code (ou outra IDE com suporte a C#/Unity)

## Como rodar o projeto

1. Clone este repositório:
   ```bash
   git clone https://github.com/pedronjm/Tecnologia-sustentavel-Turtle-trash-fighter.git
   ```
2. Abra a pasta do projeto pelo **Unity Hub** (`Add project from disk`).
3. Deixe a Unity importar todos os assets na primeira abertura (pode levar alguns minutos).
4. Abra a cena inicial em `Assets/Scenes` e pressione **Play**.
5. (Opcional) Para testar login/registro e save na nuvem, suba a API localmente seguindo o README do repositório [`ttf-api`](https://github.com/pedronjm/ttf-api) e configure a URL do backend no script de sessão remota antes de dar Play.

## Estrutura do projeto

```
Assets/
├── codigos/
│   ├── player/        # Movimento e ataques de cada personagem jogável
│   ├── inimigos/       # Inimigos comuns e o chefão (ChefaoCanudo)
│   ├── combate/        # Damageable, Projectile
│   ├── coletaveis/     # Apple, Bottle, Paper, Plastic, Gear, Electronics
│   ├── checkpoint/      # Checkpoints e estado de respawn
│   ├── Triggers/       # Lixeiras, gatilho do chefão
│   ├── mercado/         # Sistema de itens compráveis (em desenvolvimento)
│   ├── ui/             # HUD, barras de vida, menus (login, registro,
│   │                    #   contato, keybinds, volume, saves)
│   └── sistema/         # GameControler, InputManager, save remoto, etc.
├── sprites/             # Sprites do guerreiro, arqueiro, mago e projéteis
├── audios/
├── fontes/
└── Editor/              # Ferramentas de editor (ex.: geração de IDs de coletáveis)
```

## Sistemas implementados

- **Movimentação e combate** por personagem, com ataque corpo a corpo e à distância.
- **Coleta e descarte de resíduos**, com pontuação por item entregue na lixeira correta (sem penalidade por erro).
- **Inimigos e chefão**, com dano, dash e desvio de obstáculos.
- **Checkpoints** com salvamento manual (`Esc → Salvar jogo`) e retomada no último ponto salvo.
- **HUD** de vida, coletáveis e pontuação.
- **Menus**: novo jogo (seleção de personagem, dificuldade, tutorial opcional), continuar (múltiplos slots de save), configurações (volume, controles), login/registro e contato com os desenvolvedores.
- **Save na nuvem** via API própria (JWT), com fallback conceitual para save local.
- **Áudio** centralizado por categoria (geral, música, efeitos).

## Documentação completa

A documentação técnica detalhada do desenvolvimento (passo a passo de cada sistema, decisões de arquitetura e como adaptar o projeto para um jogo diferente) está disponível no repositório da [aplicação complementar](https://github.com/pedronjm/ttf-Aplica).

## Licença

Projeto acadêmico sem fins comerciais, desenvolvido para fins educacionais.

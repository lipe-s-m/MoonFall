# L.U.N.A.

![Menu inicial do L.U.N.A.](Assets/MenuWallpaper.png)

Jogo de plataforma **2.5D**, com exploração, sobrevivência e furtividade em uma base lunar. Desenvolvido como trabalho de **Computação Gráfica** do curso de Ciência da Computação da **UFRRJ**, utilizando Unity e C#.

O jogador controla **Cooper**, atravessa a superfície e o interior da base, administra a energia da lanterna e enfrenta os perigos controlados por Luna. O código está neste repositório, chamado `MoonFall`; o nome do jogo é **L.U.N.A.**

**Liderança e desenvolvimento:** [Felipe Serejo Monteiro](https://github.com/lipe-s-m).

## Mecânicas e recursos

- Movimentação lateral em cenários 3D, salto, queda acelerada e colisões.
- Lanterna com consumo e recarga de energia, capaz de paralisar inimigos, ativar terminais e atingir objetos vulneráveis à luz.
- Portas, puzzles, plataformas temporárias e obstáculos com lasers.
- Inimigos com patrulha, perseguição e varredura por feixe de luz.
- Arena final com projéteis, núcleos destrutíveis e aumento progressivo da dificuldade conforme os núcleos são eliminados.
- Controlador específico para a arena, com corrida, saltos adicionais e controle da altura do salto.
- Câmera com transições, mudança de enquadramento, zoom e tremores de impacto.

O relatório da etapa final registra três fases integradas: superfície lunar, interior da base e confronto com Luna. Também descreve parallax, partículas, materiais emissivos, Bloom, vinheta, iluminação e ambientação sonora como parte do trabalho de Computação Gráfica.

## Tecnologias

| Tecnologia                            | Uso                                                       |
| ------------------------------------- | --------------------------------------------------------- |
| Unity **2022.3.39f1**                 | Versão registrada em `ProjectSettings/ProjectVersion.txt` |
| C#                                    | Mecânicas, interação, inimigos e progressão               |
| Universal Render Pipeline **14.0.11** | Pipeline de renderização configurado nas dependências     |
| Cinemachine **2.10.7**                | Câmeras virtuais                                          |
| Unity Physics                         | Movimento, colisões, gatilhos, Raycast e SphereCast       |
| Unity UI / TextMesh Pro               | Interface, energia e telas do jogo                        |
| Git LFS                               | Modelos, imagens, áudio e outros arquivos binários        |

## Abrir no Unity

1. Instale o **Git LFS**, o **Unity Hub** e o Editor **2022.3.39f1**.
2. Clone o projeto com os arquivos grandes:

   ```bash
   git lfs install
   git clone https://github.com/lipe-s-m/MoonFall.git
   cd MoonFall
   git lfs pull
   ```

3. No Unity Hub, adicione a pasta `MoonFall`, que contém `Assets`, `Packages` e `ProjectSettings`.
4. Abra o projeto com a versão indicada e aguarde a importação dos assets e a resolução dos pacotes.
5. Abra `Assets/Scenes/Menu.unity` e pressione **Play**. A tecla **E** inicia a cena `LUNA`.
6. Para testar uma fase isoladamente, abra `Assets/LUNA.unity`, `Assets/Scenes/Fase2.unity` ou `Assets/Scenes/Fase3.unity`.

As quatro cenas estão habilitadas, nessa ordem, em **File > Build Settings**: `Menu`, `LUNA`, `Fase2` e `Fase3`.

Os binários usam Git LFS. Se o clone exibir arquivos de texto com `version https://git-lfs.github.com/spec/v1` no lugar dos modelos ou imagens, os objetos ainda precisam ser baixados. Se o servidor indicar objetos ausentes, será necessário recuperar esses arquivos originais antes de reproduzir as cenas.

## Controles

| Tecla                                     | Ação                                                  |
| ----------------------------------------- | ----------------------------------------------------- |
| **A / D** ou **setas esquerda / direita** | Movimento lateral                                     |
| **Espaço**                                | Saltar; na arena, permite saltos adicionais           |
| **S**, no ar                              | Queda acelerada                                       |
| **Shift esquerdo**                        | Correr com o controlador da arena                     |
| **F**                                     | Ligar ou desligar a lanterna                          |
| **R**                                     | Reiniciar a fase nos sistemas de reinício / game over |
| **E**, no menu                            | Iniciar o jogo                                        |
| **Q**, no menu                            | Sair da versão compilada                              |
| **C**, na arena                           | Gatilho de teste do enquadramento da câmera           |

A disponibilidade de cada ação depende do controlador e dos componentes ativos na cena. Os controles acima foram conferidos nos scripts e no Input Manager.

## Organização do código

| Local                    | Conteúdo                                          |
| ------------------------ | ------------------------------------------------- |
| `Assets/Scripts/`        | Scripts das mecânicas e da progressão             |
| `Assets/LUNA.unity`      | Cena da primeira fase                             |
| `Assets/Scenes/`         | Menu e fases seguintes                            |
| `Packages/manifest.json` | Dependências do projeto                           |
| `ProjectSettings/`       | Versão do Editor, entradas, cenas e configurações |

Principais sistemas:

- **Jogador:** `PlayerController`, `AstronautPlayerArena` e `VidaCooper`.
- **Lanterna e puzzles:** `FlashlightSystem`, `ObjetoVulneravel`, `GerenciadorDePuzzle` e `ControladorDaPorta`.
- **Inimigos e perigos:** `EnemyAI`, `RoboPerseguidor`, `LunaScannerFixo`, `LaserSentinela` e `ProjetilLaser`.
- **Batalha final:** `GatilhoArenaBoss`, `GerenciadorDaLuna` e `ArmaDaLuna`.
- **Câmera e transições:** `ControladorDeCameraArena`, `TremorDeCamera` e os scripts de troca / reinício de fase.

Os núcleos notificam sua destruição ao `GerenciadorDaLuna`. O gerenciador ajusta as rajadas da arma e, ao final, inicia a sequência de derrota da antagonista. A interação da lanterna usa consultas físicas para identificar inimigos, terminais e objetos vulneráveis.

## Estado e reprodução

O relatório da etapa 3 registra a conclusão das três fases. Este README foi preparado a partir do relatório e de uma leitura do código; **não representa uma nova execução ou compilação validada no Unity**. Não há release executável publicada no GitHub no momento desta revisão.

Na reimportação, confira o Console, as referências do Inspector, os assets LFS, as tags e as camadas usadas por cada cena. Há scripts legados com nome de arquivo diferente da classe, como `ControllerMenu.cs` / `ControleMenu` e `CameraTransicao.cs` / `ControleCameraInteracao`; se o Editor indicar componentes ausentes, esses vínculos precisam ser revisados.

## Autoria e créditos

**Felipe Serejo Monteiro** liderou o projeto e foi o principal responsável pelo desenvolvimento e pela implementação do jogo.

O relatório acadêmico original da etapa 3 registra a equipe: **Daniel Pereira, Felipe Serejo, Guilherme Fernandes e Wanderson Santiago**, no curso de Ciência da Computação da UFRRJ.

O projeto incorpora modelos, materiais, texturas, sons e outros assets de terceiros. A autoria do desenvolvimento não implica autoria desses recursos; seus créditos e condições de uso devem ser preservados. Este README não altera nem concede uma licença geral sobre esses assets.

[Portfólio de Felipe Serejo](https://felipe-serejo-portfolio.vercel.app/)

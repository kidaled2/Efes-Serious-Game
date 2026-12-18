<div align="center">

# 🏛️ Efes'in Mirası — The Legacy of Ephesus

**A first-person serious game set in ancient Ephesus and the Library of Celsus**

Excavate artifacts, sort them into the right conservation storage, return the virtue statues of the Library of Celsus to their niches, then measure what you learned.

![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-black?logo=unity)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP%2014-blue)
![C#](https://img.shields.io/badge/C%23-MonoBehaviour-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20(PC)-lightgrey)
![Language](https://img.shields.io/badge/Game%20language-Turkish-red)

![Library of Celsus](Docs/Screenshots/06_celsus_library.jpg)

</div>

> **Note:** The in-game text is in Turkish. UI labels quoted below are given in Turkish with English translations.

---

## 📖 Table of Contents

- [About the Game](#-about-the-game)
- [Screenshots](#-screenshots)
- [Gameplay Flow](#-gameplay-flow)
- [Controls](#-controls)
- [Learning Objectives](#-learning-objectives)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Technical Architecture](#-technical-architecture)
- [Known Limitations and Roadmap](#-known-limitations-and-roadmap)
- [Third-Party Assets](#-third-party-assets)

---

## 🎮 About the Game

**Efes'in Mirası** is an educational game prototype that teaches cultural heritage awareness through play. The player walks around in front of the Library of Celsus in Ephesus as an archaeologist and:

- 🪏 **Excavates:** removes soil layers at dig sites to uncover hidden artifacts.
- 🏺 **Classifies:** places a ceramic vase, a glass bottle and an inscribed stone fragment into the conservation storage that suits each material.
- 🗿 **Restores:** carries the four virtue statues (Sophia, Arete, Ennoia, Episteme) to the correct niches on the library façade.
- 📝 **Is assessed:** takes the same quiz before and after playing and sees their improvement on the results screen.

Each artifact and statue opens an info panel when picked up, explaining its historical context and why it must be conserved in a certain way. Wrong placements get explanatory feedback.

---

## 📸 Screenshots

| Main Menu | Pre-Test |
| :---: | :---: |
| ![Main Menu](Docs/Screenshots/01_main_menu.jpg) | ![Pre-Test](Docs/Screenshots/02_pre_test.jpg) |
| **Dig sites with uncovered artifacts** | **Artifact info panel and storage areas** |
| ![Dig Sites](Docs/Screenshots/03_dig_sites.jpg) | ![Artifact Info](Docs/Screenshots/04_artifact_info.jpg) |
| **Statue placement quest** | **Final button inside the Library of Celsus** |
| ![Statue Quest](Docs/Screenshots/05_statue_quest.jpg) | ![Final Button](Docs/Screenshots/07_end_button.jpg) |
| **Assessment results** | **Pause menu** |
| ![Results](Docs/Screenshots/08_results.jpg) | ![Pause Menu](Docs/Screenshots/09_pause_menu.jpg) |

---

## 🗺️ Gameplay Flow

```mermaid
flowchart LR
    A[Main Menu] --> B[Pre-Test<br/>4 questions]
    B --> C[Quest 1<br/>Excavate and classify artifacts]
    C --> D[Quest 2<br/>Place statues on pedestals]
    D -->|Celsus gates open| E[Quest 3<br/>Press the button in the library]
    E --> F[Post-Test]
    F --> G[Results<br/>First score / Final score / Improvement]
    G --> A
```

1. **Main Menu** (`MainMenu.unity`): *Başlat* (Start) loads the gameplay scene.
2. **Pre-Test:** a four-question multiple-choice quiz. Player controls are locked while it is open.
3. **Quest 1, Archaeological Finds:** dig at three sites with `E`. Carry the uncovered **ceramic vase**, **glass bottle** and **stone inscription fragment** to their matching storage areas.
4. **Quest 2, Statues:** once Quest 1 is done, the statues and their pedestals become active. Placing **Sophia, Arete, Ennoia and Episteme** in the correct niches opens the Celsus gates with a sound effect.
5. **Quest 3, Finale:** press the **"OYUNU BİTİR!"** (End the Game!) button inside the library.
6. **Post-Test and Results:** the same quiz is shown again, followed by the first score, final score and improvement.

The active quest is shown in a compact top-left panel with a progress counter. Completed quests are listed while `Tab` is held down.

---

## ⌨️ Controls

| Key | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| Mouse | Look around |
| `Left Shift` | Sprint |
| `Space` | Jump |
| `E` | Dig, pick up / drop / place objects, press the final button |
| Left click | Drop the held object / try to place it |
| `R` | Rotate the held object |
| `Tab` (hold) | Show completed quests |
| `Esc` | Pause menu (Resume / Return to Main Menu) |

---

## 🎯 Learning Objectives

- Recognize the concepts represented by the **Sophia** (wisdom), **Arete** (virtue), **Ennoia** (thought / understanding) and **Episteme** (knowledge) figures on the façade of the Library of Celsus.
- Distinguish the different conservation needs of **ceramic, glass and stone** finds.
- Reinforce the excavate → extract → identify → classify process through hands-on play.
- Measure learning gains by comparing **pre-test and post-test** scores.

---

## 🚀 Getting Started

### Requirements

- **Unity 2022.3.62f3** (LTS), preferably installed through Unity Hub
- Windows 10/11
- Git and [Git LFS](https://git-lfs.com/) (models, textures and images are stored with LFS)

### Steps

```powershell
git clone https://github.com/kidaled2/Efes-Serious-Game.git
```

1. Unity Hub → **Add project from disk** → select the cloned folder.
2. Open the project with Unity 2022.3.62f3. The first import may take a few minutes.
3. Open `Assets/MainMenu.unity` and press **Play**.

> 💡 To test gameplay directly, open `Assets/Efes_Scene.unity`; the pre-test starts automatically.

### Building

The scene order is already set in `File → Build Settings`:

| Index | Scene |
| :---: | --- |
| 0 | `Assets/MainMenu.unity` |
| 1 | `Assets/Efes_Scene.unity` |

Select **PC, Mac & Linux Standalone** as the target platform and click **Build**.

---

## 📁 Project Structure

```
Efes-Serious-Game/
├── Assets/
│   ├── MainMenu.unity              # Main menu scene
│   ├── Efes_Scene.unity            # Main gameplay scene
│   ├── Scripts/
│   │   ├── Player/                 # First-person controller
│   │   ├── Interaction/            # Digging, pickup/carry, snap zones, hints
│   │   ├── Gameplay/               # Quest sequence and puzzle managers
│   │   └── UI/                     # Menus, quest panel, quiz, info panel
│   ├── Data/StatueInfo/            # Artifact/statue descriptions (ScriptableObjects)
│   ├── Prefabs/                    # Player, ArchaeologyDigSite, etc.
│   ├── Efes/, Gate_Assets/, DigSite Game Model/   # 3D models
│   ├── Materials/, VFX/, Sound Effects/, Images/
│   └── Terrain/, ProceduralTerrainPainter/
├── Docs/
│   ├── GAME_DESIGN_DOCUMENT.md     # Current game design document (Turkish)
│   └── Screenshots/                # README images
├── Packages/
└── ProjectSettings/
```

---

## 🧩 Technical Architecture

The game uses a manager + event based structure. Quest stages trigger each other through events:

```mermaid
flowchart TD
    QSM[QuestSequenceManager]
    APM[ArchaeologicalPlacementPuzzleManager] -- ProgressChanged / Completed --> QSM
    SPM[StatuePlacementPuzzleManager] -- ProgressChanged / Completed --> QSM
    WEB[WorldEndGameButton] -- Pressed --> QSM
    QSM --> QUI[QuestListUI]
    QSM -- activates --> SPM
    QSM -- activates --> WEB
    WEB --> AQM[AssessmentQuizManager]
    AQM --> AQP[AssessmentQuizPanel]
    MSZ[MouseSnapZone] -- OnSnapped --> APM
    MSZ -- OnSnapped --> SPM
    MPI[MousePickupInteractor] --> MPO[MousePickupObject]
    MPI --> ADS[ArchaeologyDigSite]
    MPI --> MSZ
```

### Key Scripts

| Script | Responsibility |
| --- | --- |
| `KeyboardMouseFirstPersonController` | `CharacterController`-based walking, sprinting, jumping, mouse look and cursor lock |
| `MousePickupInteractor` | Camera raycasts for digging, picking up, dropping, rotating and snapping |
| `MousePickupObject` | Carry / snap / drop state and physics settings of a pickable object |
| `MouseSnapZone` | Tag- or reference-based accept rules, snap radius, `UnityEvent<GameObject>` |
| `ArchaeologyDigSite` | Layer-by-layer digging, artifact reveal and particle effects |
| `DigToolAnimator` | First-person pickaxe swing animation while digging |
| `ArchaeologicalPlacementPuzzleManager` | Correct/wrong artifact placement, progress and feedback |
| `StatuePlacementPuzzleManager` | Statue placement, gate opening and sound |
| `QuestSequenceManager` | Quest order and stage activation |
| `WorldEndGameButton` | Final button interaction and post-test trigger |
| `AssessmentQuizManager` / `AssessmentQuizPanel` | Pre/post tests, scoring and results screen |
| `QuestListUI` | Compact active-quest panel |
| `StatueInfoPanel` | Artifact info and placement feedback panel |
| `StatuePuzzleHint` / `SnapZonePuzzleHint` | World-space hint labels and glow/pulse effects |
| `PauseMenuManager` | Pause menu on `Esc` |
| `MainMenuController` | Main menu Start/Quit |
| `SceneLightingRefreshOnLoad` | Refreshes environment lighting after a scene change |

### Data

Artifact and statue descriptions live in `StatueInfoData` ScriptableObjects (`Assets/Data/StatueInfo/`). To add a new artifact, create a new `StatueInfoData` asset and assign it to the object's `MousePickupObject` component.

### Packages

- Universal Render Pipeline 14
- TextMeshPro, Unity UI (uGUI)
- Visual Effect Graph, Timeline
- [MCP for Unity](https://github.com/CoplayDev/unity-mcp) and Coplay (AI-assisted editor automation during development)

For detailed design and implementation notes, see **[Docs/GAME_DESIGN_DOCUMENT.md](Docs/GAME_DESIGN_DOCUMENT.md)** (in Turkish).

---

## 🛣️ Known Limitations and Roadmap

**Current limitations**

- No save/load system; scores are kept only for the current session.
- Quiz questions and quest texts are hard-coded.
- Input is read through the legacy `UnityEngine.Input` API; there is no key rebinding screen.
- The game is available in Turkish only.

**Planned**

- [ ] More artifact types and conservation categories
- [ ] Move the quiz question pool into a data file and expand it
- [ ] Additional exploration points and contextual info panels
- [ ] UI improvements for different resolutions
- [ ] Persistent saving / exporting of scores

---

## 🎨 Third-Party Assets

The project uses the following third-party packages:

- Fantasy Skybox FREE (skybox)
- GPVFX Potions Pack (particle effects)
- Procedural Terrain Painter (terrain painting)
- BrokenVector and GVOZDY (environment models)

All third-party assets are subject to their own license terms.

---

<div align="center">

*Efes'in Mirası is a serious game prototype developed to teach cultural heritage through play.*

</div>

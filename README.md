# Flappy Bird Unity Game 🐦

A complete 2D Flappy Bird game built with Unity and C#. This project includes all necessary scripts, prefabs, and organized project structure.

## 📋 Features

✅ Bird physics and jumping mechanics
✅ Procedural pipe generation
✅ Collision detection
✅ Score tracking system
✅ Game states (Play, Pause, GameOver)
✅ UI with score display
✅ Sound effects support
✅ High score saving (PlayerPrefs)

## 🎮 Project Structure

```
Assets/
├── Scripts/
│   ├── Bird.cs              # Bird controller and physics
│   ├── Pipe.cs              # Individual pipe behavior
│   ├── PipeGenerator.cs     # Spawns pipes procedurally
│   ├── GameManager.cs       # Game state and logic
│   ├── ScoreManager.cs      # Score tracking
│   ├── UIManager.cs         # UI elements management
│   ├── CollisionDetector.cs # Collision handling
│   └── Ground.cs            # Ground movement
├── Prefabs/
│   ├── Bird.prefab
│   ├── Pipe.prefab
│   └── Canvas.prefab
├── Scenes/
│   └── GameScene.unity
└── Sprites/
    ├── bird.png
    ├── pipe.png
    ├── background.png
    └── ground.png
```

## 🚀 Quick Start

### 1. Create Unity Project
- Open Unity Hub → New Project
- Select 2D Core Template
- Name it `flappy-bird-game`
- Create the project

### 2. Add Scripts
Copy all C# scripts from `Assets/Scripts/` into your project's `Assets/Scripts/` folder

### 3. Create Game Objects

#### Bird Object
1. Right-click in Hierarchy → 2D Object → Sprite → Square
2. Name: "Bird"
3. Scale: (0.5, 0.5, 1)
4. Add Components:
   - Rigidbody2D:
     - Body Type: Dynamic
     - Gravity Scale: 2
     - Constraints: Freeze Rotation Z
   - BoxCollider2D (Is Trigger: OFF)
   - Circle Collider2D (Is Trigger: ON)
   - Bird.cs script
   - CollisionDetector.cs script
5. Add Tag: "Player"

#### Pipes Prefab
1. Right-click in Hierarchy → 2D Object → Sprite → Square
2. Name: "Pipe"
3. Scale: (1, 4, 1)
4. Add Components:
   - BoxCollider2D (Is Trigger: ON)
   - Pipe.cs script
5. Add Tag: "Obstacle"
6. Drag to Assets/Prefabs/ folder
7. Delete from hierarchy

#### Ground Object
1. Right-click in Hierarchy → 2D Object → Sprite → Square
2. Name: "Ground"
3. Position: (0, -5, 0)
4. Scale: (20, 2, 1)
5. Add Components:
   - BoxCollider2D (Is Trigger: OFF)
   - Ground.cs script
6. Add Tag: "Ground"

#### PipeGenerator Object
1. Right-click in Hierarchy → Create Empty
2. Name: "PipeGenerator"
3. Add PipeGenerator.cs script
4. Assign Pipe prefab in inspector

### 4. Setup UI (Canvas)

1. Right-click in Hierarchy → UI → Canvas
2. Create UI Panels:

**Game UI Panel**
- Right-click Canvas → UI → Panel
- Name: "GameUIPanel"
- Add TextMeshPro text for score

**Menu Panel**
- Right-click Canvas → UI → Panel
- Name: "MenuPanel"
- Add Title, Instructions, Play Button

**Game Over Panel**
- Right-click Canvas → UI → Panel
- Name: "GameOverPanel"
- Add Score, High Score, Restart Button

**Pause Panel**
- Right-click Canvas → UI → Panel
- Name: "PausePanel"
- Add Resume and Quit Buttons

### 5. Add Managers

**GameManager**
1. Right-click in Hierarchy → Create Empty
2. Name: "GameManager"
3. Add GameManager.cs script
4. Assign Bird, PipeGenerator, UIManager in inspector

**ScoreManager**
1. Right-click in Hierarchy → Create Empty
2. Name: "ScoreManager"
3. Add ScoreManager.cs script

**UIManager**
1. Select Canvas
2. Add UIManager.cs script
3. Assign all UI elements in inspector

## 🎮 Controls

| Action | Input |
|--------|-------|
| Jump/Flap | SPACE or Mouse Click |
| Pause | ESC |
| Restart | R |

## ⚙️ Physics Setup

Edit → Project Settings → Physics2D:
- Gravity Y: -20
- Default Material Friction: 0
- Default Material Bounciness: 0

## 🎯 Game Settings

Open `PipeGenerator.cs` and adjust:
- `spawnRate` (2-3): Lower = more pipes
- `pipeSpeed` (5-8): Higher = harder
- `pipeGap` (2-4): Lower = harder

Open `Bird.cs` and adjust:
- `jumpForce` (5-7): Higher = more jump power
- `maxFallSpeed` (8-15): Higher = falls faster

## 🐛 Common Issues

| Issue | Solution |
|-------|----------|
| Bird falls through pipes | Check collider sizes and Rigidbody2D settings |
| Pipes don't spawn | Verify Pipe prefab is assigned in PipeGenerator |
| Score not updating | Check ScoreManager in scene and UIManager assignment |
| UI not showing | Verify Canvas Render Mode is "Screen Space - Overlay" |

## 📦 Building the Game

1. File → Build Settings
2. Add GameScene to Scenes in Build
3. Select target platform
4. Click Build

## 🎨 Customization Tips

- Change bird/pipe graphics: Replace sprites in Assets/Sprites/
- Add sound effects: Create Assets/Audio/ folder and add .wav files
- Adjust difficulty: Modify PipeGenerator settings
- Change colors: Update Sprite Renderer colors

## 📝 License

Open source - feel free to modify and share!

## 🤝 Support

If you have issues:
1. Check the troubleshooting section above
2. Verify all scripts are in Assets/Scripts/
3. Ensure all GameObjects have proper tags
4. Check Physics2D settings match the guide

---

**Happy Gaming! 🎮**

Created with ❤️ for safty-77
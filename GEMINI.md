# PROJECT: MAZE ESCAPE 3D (ARCHIVE)
## Documentation for AI Instruction Set (GEMINI.md)

### 1. CORE ARCHITECTURE (OOP)
- **Base Class:** `Character.cs` -> Contains `Health`, `TakeDamage`, `Die`.
- **Inheritance:** ALL entities (Player, Enemy) MUST inherit from `Character`.
- **Global Access:** `GameManager.Instance` (Persists through scenes).

### 2. SCRIPT STRUCTURE & LOCATION
- **Assets/Scripts/Core/**
    - `GameManager`: Settings (width, length, charIndex, cameraMode).
    - `Character`: Core health logic.
- **Assets/Scripts/Player/**
    - `PlayerController`: Movement (WASD), input handling. Supports 1st/3rd person logic.
    - `StandardController`: Heavy combat class.
    - `ScoutController`: High mobility. Skills: Speed Boost (Space), Decoy (Q).
- **Assets/Scripts/AI/**
    - `EnemyAI`: Gorilla hunting logic. Uses `NavMeshAgent`. Dynamic target switching (Decoys vs Player).
- **Assets/Scripts/Generation/**
    - `MazeSystemPro`: Recursive Backtracker algorithm. Always uses ODD numbers for clean borders. Bakes NavMesh at runtime.
    - `SafeZone`: Victory trigger. Instantiates bush walls and reloads MainMenu.
- **Assets/Scripts/Camera/**
    - `CameraController`: Dual mode (Top-down / First Person + MouseLook).

### 3. TECHNICAL CONSTRAINTS (CRITICAL)
- **Maze Layout:** Always normalize dimensions to `ODD` (e.g., 15x15, 21x21). Even numbers create "thick walls".
- **AI Targeting:** Enemy targets the closest object with the `Player` tag.
- **Physics:** Player mass is high (100) to prevent clipping. Abilities must use `ForceMode.VelocityChange`.
- **Camera:** First Person mode locks cursor via `Cursor.lockState = CursorLockMode.Locked`. MainMenu MUST reset it.

### 4. ABILITY SYSTEM
- **Basic (Space):** Defined in `UseBasicAbility()`.
- **Ultimate (Q):** Defined in `UseUltimateAbility()`.
- **Decoys:** Created at runtime, must have `Player` tag and `isTrigger = true` to distract Gorilla and allow passthrough.

### 5. SCENE FLOW
1. **MainMenu:** Sets variables in `GameManager`.
2. **GameScene:** `MazeSystemPro` reads `GameManager` -> Generates Maze -> Spawns Player/Enemy -> Bakes NavMesh.
3. **Finish:** `SafeZone` triggers -> 1s delay -> Bush walls rise -> 0.5s delay -> Back to Menu.

### 6. CODING STANDARDS (RULES FOR AI)
- **Safety First:** Always check `.isActiveAndEnabled` and `.isOnNavMesh` before calling `agent.isStopped = true`.
- **Namespace Protocol:** Wrap all new scripts in the `Labirint.<Module>` namespace.
- **Debug Traceability:** Use rich-text colors: `[MAZE]` (magenta), `[AI]` (yellow), `[PLAYER]` (cyan), `[FINISH]` (green).
- **Robust Detection:** Always prioritize `GetComponentInParent<PlayerController>()` over simple Tag checks for triggers.
- **Physics Consistency:** Character abilities MUST use `ForceMode.VelocityChange` to bypass high-mass settings.
- **Decoupled Logic:** Use `Object.FindAnyObjectByType` in `Start()` instead of Inspector-dragging where possible.
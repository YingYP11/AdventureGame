# Adventure Game - Requirement Traceability Matrix

## Lesson 01 - Dungeon and Player

| Requirement | Implementation | Evidence | Status |
|---|---|---|---|
| AGB-FR-001 | Room.cs - Connect() | RoomTests, RoomConnectionTests | VERIFIED |
| AGB-FR-002 | Program.cs - ShowRoom() | Room descriptions and manual testing | PARTIAL |
| AGB-FR-003 | Player.cs - TryMove() | PlayerTests | PARTIAL |
| AGB-FR-004 | Player.cs - Movement validation | PlayerTests and manual testing | PARTIAL |
| AGB-NFR-001 | Console text interface | Manual gameplay | VERIFIED |
| AGB-NFR-002 | Command feedback | Manual gameplay | PARTIAL |
| AGB-NFR-003 | Input validation | InputTests | PARTIAL |
| AGB-RULE-003 | Persistent room references | RoomTests and PlayerTests | PARTIAL |

## Verification Results

### Lesson 01 - December 10, 2026

- Build: Successful
- Total automated tests: 21
- Passed: 21
- Failed: 0
- Manual gameplay: Successful for tested commands

## Lesson 02 - Items, Take, Drop and Inventory

| Requirement | Implementation | Evidence | Status |
|---|---|---|---|
| AGB-FR-008 | Room.Items, PlaceItem, ShowRoom | ItemTests and manual LOOK | VERIFIED |
| AGB-FR-009 | Player.TryTake | TakeTests and manual TAKE | VERIFIED |
| AGB-FR-010 | Player.Inventory, ShowInventory | TakeTests and manual INVENTORY | VERIFIED |
| AGB-FR-011 | Player.TryDrop | TakeTests and manual DROP | VERIFIED |
| AGB-RULE-001 | Item placement and transfers | ItemTests and TakeTests | PARTIAL |
| AGB-RULE-002 | TryTake and TryDrop | TakeTests | VERIFIED |
| AGB-RULE-003 | Persistent item collections | TakeTests and manual testing | PARTIAL |
| AGB-FR-002 | Updated ShowRoom | Manual LOOK | PARTIAL |
| AGB-NFR-002 | Command feedback | Manual testing | PARTIAL |
| AGB-NFR-003 | Input validation | InputTests and invalid commands | PARTIAL |

### Lesson 02 - December 10, 2026

- Build: Successful
- Total automated tests: 32
- Passed: 32
- Failed: 0
- Manual gameplay: Successful

## Lesson 03 - Darkness and Grue

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-005 | Room.IsLit and ShowRoom | DarknessStateTests | PARTIAL |
| AGB-FR-006 | ReturnDirection and Grue hazard | GrueCommandTests and manual testing | PARTIAL |
| AGB-FR-003–004 | Movement and return tracking | DarknessStateTests | PARTIAL |
| AGB-FR-024 | Grue defeat and game termination | GrueCommandTests | PARTIAL |
| AGB-FR-002 | Room visibility | Manual testing | PARTIAL |
| AGB-NFR-006 | DescribeGrueEncounter | Manual testing | VERIFIED |

### Evidence
- Build: Successful.
- Automated tests: 35 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 04 - Command Refactoring

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-001–004 | GO and LOOK command classes | Movement regression tests | PARTIAL |
| AGB-FR-005–006 | Centralized Grue hazard | GrueCommandTests | PARTIAL |
| AGB-FR-008–011 | TAKE and DROP command classes | CommandDispatchTests | VERIFIED |
| AGB-RULE-001–003 | Item transfers and persistence | Regression tests | PARTIAL |
| AGB-FR-024 | Grue termination in Program.Main | GrueCommandTests | PARTIAL |
| AGB-FR-025 | QUIT in Program.Main | Manual testing | VERIFIED |
| AGB-NFR-001–003 | Command lookup and argument validation | Regression tests | PARTIAL |
| AGB-NFR-006 | DescribeInterruptedAttempt | Narrative tests | VERIFIED |
| AGB-NFR-005 | C# and xUnit solution | Build and test | VERIFIED |

### Evidence
- Build: Successful.
- Automated tests: 39 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 05 - Lamp

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-002, AGB-FR-005 | HasLight and ShowRoom(Player) | LampTests and manual testing | VERIFIED |
| AGB-FR-006 | Grue hazard and Lamp reactivation | GrueCommandTests | VERIFIED |
| AGB-FR-007 | Lamp.Toggle and UseCommand | LampTests | VERIFIED |
| AGB-FR-008–011 | Inventory and Lamp transfers | Reference identity tests | VERIFIED |
| AGB-RULE-001–003 | Item identity and state persistence | LampTests | PARTIAL |
| AGB-FR-012–013 | USE command and item behavior | USE tests | PARTIAL |
| AGB-RULE-004–005 | Item-specific use | Manual and automated testing | PARTIAL |
| AGB-NFR-002–003 | Command feedback and validation | Regression tests | PARTIAL |
| AGB-NFR-006 | Interrupted USE narration | GrueCommandTests | PARTIAL |
| AGB-NFR-005 | Application and test solution | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 48 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 06 - Doors, Keys and Locks

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-001–004 | Storage and movement restrictions | DoorTests | VERIFIED |
| AGB-FR-014 | Door states and TryOpen | DoorTests | PARTIAL |
| AGB-FR-015 | Key compatibility and OpenCommand | Key identity tests | PARTIAL |
| AGB-FR-016 | Unlocked and repeated OPEN | DoorTests | PARTIAL |
| AGB-FR-005–007 | Lamp and Grue mechanics | Regression tests | VERIFIED |
| AGB-RULE-001–003 | Item identity and shared Door references | DoorTests | VERIFIED |
| AGB-RULE-004 | OPEN target lookup | Automated tests | PARTIAL |
| AGB-NFR-002–003 | OPEN feedback and validation | GrueCommandTests | PARTIAL |
| AGB-NFR-006 | Interrupted OPEN narration | GrueCommandTests | PARTIAL |
| AGB-NFR-005 | Application and test solution | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 57 passed, 0 failed.
- Manual scenarios: Passed

## Lesson 07 - Levers and World State

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-017 | Lever, PlaceLever and InteractCommand | LeverTests | VERIFIED |
| AGB-FR-001–004 | Workshop and reciprocal room connections | Movement and identity tests | VERIFIED |
| AGB-FR-002, AGB-FR-005 | ShowRoom and Lever state display | Display tests | VERIFIED |
| AGB-FR-006 | Centralized Grue hazard | GrueCommandTests | VERIFIED |
| AGB-NFR-006 | Interrupted INTERACT narration | GrueCommandTests | PARTIAL |
| AGB-RULE-001, AGB-RULE-003 | Lever placement and persistent connections | LeverTests | VERIFIED |
| AGB-RULE-004 | INTERACT target validation | Automated tests | PARTIAL |
| AGB-NFR-002–003 | Command feedback and syntax | Regression tests | PARTIAL |
| AGB-NFR-005 | Application and test solution | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 65 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 08 - Goblins

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-018 | Room.Goblins and PlaceGoblin | Goblin placement tests | PARTIAL |
| AGB-FR-019 | Goblin and FindGuard | Guarded exit tests | PARTIAL |
| AGB-FR-020 | Player health and Goblin attacks | Wounding and defeat tests | PARTIAL |
| AGB-FR-003–004 | Goblin-aware TryMove | Movement regression tests | VERIFIED |
| AGB-FR-024 | Player.IsDefeated and game termination | Fatal encounter tests | VERIFIED |
| AGB-FR-005–006 | Room visibility and Grue hazard | Darkness regression tests | VERIFIED |
| AGB-NFR-006 | Darkness and creature visibility | GoblinTests and GrueCommandTests | VERIFIED |
| AGB-RULE-003 | Persistent player health | Wounded retreat tests | PARTIAL |
| AGB-NFR-002–003 | Command and encounter feedback | Automated tests | PARTIAL |
| AGB-NFR-005 | Source and test projects | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 76 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 09 - Potions and Weapons

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-012 | Item.TryUse and UseCommand | Polymorphic use tests | VERIFIED |
| AGB-FR-013 | Lamp, Potion and Weapon overrides | ItemUseTests | VERIFIED |
| AGB-FR-020 | Weapon and Goblin removal | Combat and movement tests | VERIFIED |
| AGB-FR-006–007 | Grue hazard and Lamp reactivation | Darkness regression tests | VERIFIED |
| AGB-FR-009–011 | Inventory and item consumption | Item transfer tests | VERIFIED |
| AGB-RULE-001–002 | Item identity and inventory management | Potion consumption and Weapon retention | VERIFIED |
| AGB-RULE-003–005 | Persistent state and specialized item behavior | ItemUseTests and GrueCommandTests | VERIFIED |
| AGB-NFR-002–004 | Command feedback and gameplay scenarios | Automated and manual tests | PARTIAL |
| AGB-NFR-005 | Source and test projects | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 87 passed, 0 failed.
- Manual scenarios: Passed.

## Lesson 10 - Treasure Chests and Victory

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| AGB-FR-021 | TreasureChest and PlaceChest | Chest state tests | VERIFIED |
| AGB-FR-022 | Treasure release and TAKE | Treasure transfer tests | VERIFIED |
| AGB-FR-023 | Player.Carries and victory condition | Victory tests | VERIFIED |
| AGB-FR-014–016 | IOpenable, Door and TreasureChest | Opening and key tests | VERIFIED |
| AGB-FR-009–011 | Item transfer and inventory | Inventory tests | VERIFIED |
| AGB-RULE-001–003 | Object identity and persistent state | Treasure identity tests | VERIFIED |
| AGB-RULE-004–005 | Shared object capabilities | Interface tests | VERIFIED |
| AGB-FR-005–006 | Darkness and Grue | GrueCommandTests | VERIFIED |
| AGB-FR-020 | Goblin and Weapon | Combat regression tests | VERIFIED |
| AGB-FR-024 | Player defeat and game termination | Fatal encounter tests | VERIFIED |
| AGB-FR-025 | QUIT command | Console tests | VERIFIED |
| AGB-NFR-002–003 | Command feedback and validation | Automated tests | VERIFIED |
| AGB-NFR-004 | Complete gameplay scenarios | Manual verification | PARTIAL |
| AGB-NFR-005 | Repository and build instructions | Build and test | PARTIAL |

### Evidence
- Build: Successful.
- Automated tests: 98 passed, 0 failed.
- Manual scenarios: Passed.

## Bonus - Dungeon Map

| Requirement | Implementation | Verification | Status |
| --- | --- | --- | --- |
| Bonus - MAP Command | MapCommand.cs and ICommand.cs | MapCommandTests.cs and manual gameplay | VERIFIED |

### Evidence
- MAP displays all six dungeon rooms.
- Current player location updates after movement.
- Invalid MAP arguments are rejected.
- Automated tests: 100 passed, 0 failed.
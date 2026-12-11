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
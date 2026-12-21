# Требования и покрытие тестами

## Формат

- **ID** — `R-<категория>-<номер>` (например, `R-PAWN-01`).
- **Требование** — что должно работать.
- **Тесты** — какие тесты проверяют (имя + файл).

## Функциональные требования

### R-PAWN: Правила ратника

| ID | Требование | Тесты |
|---|---|---|
| R-PAWN-01 | Ратник ходит на 1 клетку вперёд (на пустую или свою башню) | `WhitePawn_FromStart_CanMoveOneOrTwoSquaresForward` (PawnMoveGeneratorTests) |
| R-PAWN-02 | Ратник на стартовой горизонтали (не ходил) ходит на 2 клетки вперёд | `WhitePawn_FromStart_CanMoveOneOrTwoSquaresForward`, `BlackPawn_MovesDownward` |
| R-PAWN-03 | Ратник, сделавший ход, теряет право на двойной ход | `Ratnik_WithHasMoved_DoesNotGenerateDoubleMove` (PromotionTests) |
| R-PAWN-04 | Ратник берёт по диагонали | `WhitePawn_CanCaptureDiagonally` |
| R-PAWN-05 | Ратник на последней горизонтали превращается в `PromotionTarget` | `Ratnik_ReachesLastRank_PromotesToTarget`, `Ratnik_PromotesToCorrectTargetForEachFile` |
| R-PAWN-06 | Превращённая фигура при попадании под башню (свою или вражескую) откатывается в ратника | `PromotedPiece_CoveredByFriendlyStack_RevertsToRatnik`, `PromotedPiece_CoveredByEnemyStack_RevertsToRatnik` |
| R-PAWN-07 | Взятие на проходе: пленится только верхний ратник | `BasicEnPassant_CapturesPawn`, `EnPassant_CapturesOnlyTopPawn_LeavesRestOfStack` |
| R-PAWN-08 | E.p. доступно только сразу после двойного хода | `EnPassant_NotAvailableAfterAnotherMove`, `EnPassant_NotAvailableIfLastMoveNotDoublePawn` |
| R-PAWN-09 | E.p. не оставляет своего короля под шахом | `EnPassant_PinnedToKing_IsIllegal` |

### R-TOWER: Башни (стеки)

| ID | Требование | Тесты |
|---|---|---|
| R-TOWER-01 | Фигура может вставать на свою башню (кроме волхва) | `SplitStack_MovesOnlyTopPart`, (добавить: `Rook_CanStackOnOwnPiece`) |
| R-TOWER-02 | Взятие = перемещение башни под захватчика | `BasicEnPassant_CapturesPawn`, (добавить: `Capture_FormsTower`) |
| R-TOWER-03 | Разделение башни (`SplitCount`) | `SplitStack_MovesOnlyTopPart`, `SplitStack_SplitsCorrectly` |
| R-TOWER-04 | Ни одна фигура не может встать на волхва | (добавить: `Piece_CannotStackOnVolkhv`, `Piece_CannotCaptureVolkhv`) |

### R-CASTLE: Рокировка

| ID | Требование | Тесты |
|---|---|---|
| R-CASTLE-01 | Короткая рокировка | `MakeMove_Castling_WorksCorrectly` |
| R-CASTLE-02 | Длинная рокировка | (добавить) |

### R-POS: Координаты

| ID | Требование | Тесты |
|---|---|---|
| R-POS-01 | `Position` хранит `Row`/`Col`, корректно сравнивается как value-тип | `Position_Equality_Works` (добавить) |
| R-POS-02 | `FromAlgebraic`/`ToAlgebraic` конвертируют `"e2"` ↔ `(1, 4)` | `FromAlgebraic_ValidInput_ReturnsCorrectPosition` |
| R-POS-03 | Некорректная нотация → `ArgumentException` | `FromAlgebraic_InvalidInput_ThrowsException` |
| R-POS-04 | `IsValid` для координат вне `0..7` → `false` | `IsValid_ValidCoordinates_ReturnsTrue`, `IsValid_InvalidCoordinates_ReturnsFalse` |

### R-MOVE: Ход

| ID | Требование | Тесты |
|---|---|---|
| R-MOVE-01 | `Move` хранит `From`/`To`, поддерживает `SplitCount`, `IsCastling`, `IsEnPassant` | `Move_StoresCorrectPositions` |
| R-MOVE-02 | `Equals`/`GetHashCode` учитывают все значимые поля (`SplitCount` включительно) | (добавить) |
| R-MOVE-03 | `CreateCastling`, `CreateEnPassant` корректно выставляют флаги | (добавить) |

### R-PIECE: Фигура

| ID | Требование | Тесты |
|---|---|---|
| R-PIECE-01 | Ратник создаётся с `PromotionTarget` | `PieceFactory_AllPawnsHavePromotionTarget` |
| R-PIECE-02 | `GetDisplayCode` корректен для всех типов, цветов, `IsPromoted` | (добавить) |
| R-PIECE-03 | `with { HasMoved = true }` создаёт копию, не мутируя оригинал | (добавить, если важно) |

### R-BOARD: Доска

| ID | Требование | Тесты |
|---|---|---|
| R-BOARD-01 | Начальная расстановка корректна (`PieceFactory.StartingPosition`) | `StartingPosition_HasCorrectPieces` |
| R-BOARD-02 | `SetPiece`/`SetStack`/`PushPiece`/`PopPiece`/`GetTopPiece`/`GetStack` работают | `SetPiece_UpdatesBoard`, `PushPiece_AddsToStack`, `PopPiece_RemovesTop`, `SetStack_ReplacesStack` |
| R-BOARD-03 | `SetPiece`/`SetStack` за границей → `ArgumentException` | `SetPiece_InvalidPosition_ThrowsArgumentException` |
| R-BOARD-04 | `ConcatStacks`/`SplitStack` сохраняют порядок | `ConcatStacks_CombinesTwoStacks`, `SplitStack_SplitsCorrectly` |
| R-BOARD-05 | `ToString` возвращает читаемое представление с кодами и координатами | `ToString_ReturnsExpectedFormat` |
| R-BOARD-06 | `MakeMove` для обычного/нелегального хода | `MakeMove_SimpleMove_UpdatesBoard`, `MakeMove_IllegalMove_ReturnsFalse` |
| R-BOARD-07 | `KingPositions` инициализируются из начальной расстановки | `KingPositions_InitializedCorrectly` |
| R-BOARD-08 | `DumpStacks` — отладочное представление | (добавить, если нужно) |

### R-ATTACK: Атака клеток

| ID | Требование | Тесты |
|---|---|---|
| R-ATTACK-01 | Линейные фигуры (R/A/K/H) атакуют по своим направлениям | (в `AttackDetectorTests`) |
| R-ATTACK-02 | Horseman и Helgi атакуют как конь | (в `AttackDetectorTests`) |
| R-ATTACK-03 | Волхв атакует на 1 клетку во все стороны | (в `AttackDetectorTests`) |
| R-ATTACK-04 | Ратник атакует по диагонали вперёд | (в `AttackDetectorTests`) |
| R-ATTACK-05 | Атака не «пробивает» фигуры (луч останавливается) | (в `AttackDetectorTests`) |

### R-VALIDATE: Валидация ходов

| ID | Требование | Тесты |
|---|---|---|
| R-VALIDATE-01 | `IsLegalMove` отсекает ходы, оставляющие короля под шахом | (в `MoveValidatorTests`) |
| R-VALIDATE-02 | `IsLegalMove` корректно откатывает доску после симуляции | `IsLegalMove_RestoresKingPositionAfterSimulation` |
| R-VALIDATE-03 | `IsLegalMove` при e.p. откатывает `enemyPos` | `EnPassant_IsLegalMove_RestoresBoard` |
| R-VALIDATE-04 | `IsLegalMove` при рокировке откатывает ладью и короля | (добавить) |
| R-VALIDATE-05 | `GetLegalMoves` возвращает только легальные ходы | (добавить) |

### R-KING: Король

| ID | Требование | Тесты |
|---|---|---|
| R-KING-01 | `UpdateKingPosition` обновляет позицию при перемещении короля (включая случай, когда король под башней) | `UpdateKingPosition_AfterMove_UpdatesPosition`, `UpdateKingPosition_KingUnderStack_StillUpdates` (BoardTests) |
| R-KING-02 | Позиция короля восстанавливается после отката симуляции | `IsLegalMove_RestoresKingPositionAfterSimulation` (MoveValidatorTests) |

### R-END: Конец игры

| ID | Требование | Тесты |
|---|---|---|
| R-END-01 | Мат: король под шахом + нет легальных ходов → `Checkmate` | `Checkmate_DetectedCorrectly` |
| R-END-02 | Пат: король не под шахом + нет легальных ходов → `Stalemate` | `Stalemate_DetectedCorrectly` |
| R-END-03 | `InProgress` — начальная позиция | `StartingPosition_ReturnsInProgress` |
| R-END-04 | `GetAllLegalMoves` возвращает легальные ходы для цвета | `StartingPosition_GetAllLegalMoves_ContainsKnownMoves`, `GetAllLegalMoves_NoPieces_ReturnsEmpty` |
| R-END-05 | `IsKingInCheck` корректно определяет шах | `InCheck_WithEscape_ReturnsInProgress` (косвенно) |
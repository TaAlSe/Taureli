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

### R-END: Конец игры

| ID | Требование | Тесты |
|---|---|---|
| R-END-01 | Определение мата | (после 2.3) |
| R-END-02 | Определение пата | (после 2.3) |
| R-END-03 | `GetAllLegalMoves` корректен | (после 2.3) |
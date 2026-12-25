# Taureli — ядро для русских шахмат (таврелей)

MVP десктопного приложения для игры в таврели. Реализована полная логика ходов всех фигур, включая башни (стеки), рокировку, проверку шаха и валидацию легальности. Ведётся работа над особыми правилами пешки.

## Архитектура

- **Core** — ядро (фигуры, доска, генерация ходов, валидация, атака).
- **Data** — (пусто, для хранения партий).
- **UI** — (будет WPF-интерфейс).
- **Tests** — юнит-тесты (xUnit).
- **Demo** — консольная демонстрация.

## Требования и покрытие тестами

Матрица функциональных требований с привязкой к тестам: [Core/docs/requirements.md](Core/docs/requirements.md).

При добавлении нового требования — строка в матрице. При добавлении теста — имя теста в колонку «Тесты».

## Команда и процесс работы

Проект ведётся ролевыми сессиями OpenCode (агенты в `.opencode/agents/`):

- **Руководитель** (`lead`) — декомпозиция, постановка задач, приоритеты, README, доска.
- **Аналитик** (`analyst`) — исследование требований и кода, критерии приёмки, риски.
- **Разработчик** (`developer`) — технический дизайн и реализация (код только предлагает, применяет пользователь вручную).
- **Ревьюер** (`reviewer`) — проверка изменений и поиск регрессий.
- **Тестировщик** (`tester`) — план тестов, покрытие, прогон тестов, дефекты.

Синхронизация независимых сессий — через документацию в `Core/docs/team/` (вход: [Core/docs/team/README.md](Core/docs/team/README.md)): роли, [workflow.md](Core/docs/team/workflow.md), [board.md](Core/docs/team/board.md), [decisions.md](Core/docs/team/decisions.md) и `inbox/` для заявок между ролями. Карточки задач — в [Core/docs/tasks/](Core/docs/tasks/README.md).

## Структура Core

### Board (partial class ChessBoard)
- `ChessBoard.Core.cs` — поля, конструкторы, свойства, `ToString`, `FindKing`.
- `ChessBoard.Stack.cs` — работа со стеками (`GetTopPiece`, `GetStack`, `SetStack`, `PushPiece`, `PopPiece`, `SetPiece`, `ConcatStacks`, `SplitStack`).
- `ChessBoard.Castling.cs` — права рокировки, `CheckRookPosition`, `UpdateCastlingRights`.
- `ChessBoard.Moves.cs` — `MakeMove`, `ExecuteMoveInternal`, `ExecuteCastling`.
- `ChessBoard.King.cs` — `UpdateKingPosition`.
- `ChessBoard.GameStatus.cs` — `GetAllLegalMoves`, `IsKingInCheck`, `GetStatus` (мат/пат).

### Pieces
- `PieceColor.cs` — enum (White, Black).
- `PieceType.cs` — типы фигур (Volkhv, Horseman, Helgi, Knyaz, Ratoborets, Archer, Ratnik).
- `Piece.cs` — record (Type, Color, PromotionTarget, IsPromoted, HasMoved).
- `PieceFactory.cs` — начальная расстановка.

### Moves
- `Position.cs` — координаты (Row, Col).
- `Move.cs` — класс хода (From, To, PromotionType, IsCastling, CastlingSide, SplitCount).
- `Directions.cs` — направления.
- `LinearMoveGenerator.cs` — линейные ходы.
- `PawnMoveGenerator.cs` — ходы пешки.
- `CastlingMoveGenerator.cs` — рокировка.
- `MoveGenerator.cs` — единая точка входа.

### Attack
- `AttackDetector.cs` — проверка атаки клетки.

### Validation
- `MoveValidator.cs` — `IsLegalMove`, `GetLegalMoves`.

## Дорожная карта MVP

### Сделано

- [x] 1.1–1.9.2 — базовые сущности, генераторы, валидация, рокировка.
- [x] 2.1.0–2.1.4 — башни (стеки), разделение, слияние, тесты.
- [x] 2.2.1 — `PromotionTarget`, `IsPromoted`, `HasMoved`.
- [x] 2.2.1а — `MarkMoved` и правило «ходил → нет двойного хода».
- [x] 2.2.1б — ход ратника на свою башню.
- [x] 2.2.2 — превращение (автоматическое, обратное при пленении, split).
- [x] 2.2.3 — взятие на проходе (пленение верхнего ратника, split, откат).
- [x] 2.2.3.5а — `MoveValidator` корректно откатывает `enemyPos`, ладью и позиции королей.
- [x] 2.2.3.1а — `SplitCount` в `Equals`/`GetHashCode`.
- [x] 2.2.4 — баг-фиксы правил таврелей (ход на свою башню, запрет на волхва).
- [x] 2.3 — определение конца игры (мат, пат, `GetAllLegalMoves`).
- [x] REQUIREMENTS.md — матрица требований и тестов (Core/docs/requirements.md).

### 2.2.2. Превращение ратника

- [x] 2.2.2.1. `Core/Board/ChessBoard.Promotion.cs`: `TryPromote` и `RevertToRatnik`.
- [x] 2.2.2.2. `Core/Board/ChessBoard.Stack.cs`: `MarkMoved(Position, int)` — помечает `HasMoved = true` для верхних `movedCount` фигур через `with`.
- [x] 2.2.2.3. `Core/Board/ChessBoard.Moves.cs`:
  - [x] удалить ветку `else if (move.PromotionType.HasValue)`;
  - [x] откат превращённой фигуры под башней (`targetStack[^1].IsPromoted`) — **до** `ConcatStacks`;
  - [x] вызвать `MarkMoved(move.To, movingStack.Count)`;
  - [x] вызвать `TryPromote(move.To)`.
- [x] 2.2.2.4. `Core/Board/ChessBoard.Core.cs`: поле `public Move? LastMove { get; private set; }`; в `MakeMove` — `LastMove = move;` в конце.
- [x] 2.2.2.5. `Core/Moves/PawnMoveGenerator.cs`: убрать `promotionRow` и `promotionType`.
- [x] 2.2.2.6. `Core/Moves/MoveGenerator.cs`: в блоке split убрать проверку `move.PromotionType.HasValue` и третий аргумент `new Move(from, to)`.
- [x] 2.2.2.7. `Core/Moves/Move.cs`: удалить `PromotionType` (поле, параметр, `Equals`/`GetHashCode`/`ToString`); `Shift+F12` → поправить `Demo/Program.cs`, `MoveTests.cs`, `PawnMoveGeneratorTests.cs`; `Ctrl+Shift+B`.
- [x] 2.2.2.8. Тесты:
  - [x] переписать `PawnMoveGeneratorTests`;
  - [x] новый `Tests/Core/Board/PromotionTests.cs`:
    - [x] `PieceFactory_AllPawnsHavePromotionTarget`;
    - [x] `Ratnik_ReachesLastRank_PromotesToTarget`;
    - [x] `Ratnik_OnTopOfStack_Promotes_StackBelowUnchanged`;
    - [x] `Ratnik_SplitFromStack_Promotes`;
    - [x] `PromotedPiece_CoveredByFriendlyStack_RevertsToRatnik`;
    - [x] `PromotedPiece_CoveredByEnemyStack_RevertsToRatnik`;
    - [x] `RevertToRatnik_PreservesPromotionTarget`;
    - [x] `Ratnik_ReturnsToStartRank_LosesDoubleMove`.
- [x] 2.2.2.9. README: отметить 2.2.2 как выполненный.

> **Примечание:** 2.2.4 «Превращение при разделении башни» из старого плана поглощается 2.2.2 — автоматическое превращение верхней фигуры работает и при split, отдельный пункт не нужен.

### 2.2.3. Взятие на проходе (пленение)

- [x] 2.2.3.1. `Core/Moves/Move.cs`: `public bool IsEnPassant { get; init; } = false;`, учесть в `Equals`/`GetHashCode`/`ToString`.
- [x] 2.2.3.1а. `Core/Moves/Move.cs`: добавить `SplitCount` в `Equals`/`GetHashCode` (сейчас не сравнивается — семантическая ошибка). Заодно удалить `PromotionType` из `Equals`/`GetHashCode` вместе с полем.
- [x] 2.2.3.2. `Core/Moves/PawnMoveGenerator.cs`: генерация e.p. (проверка `board.LastMove`, двойного хода Ratnik’а, горизонтали, соседней вертикали, пустой целевой клетки).
- [x] 2.2.3.3. `Core/Board/ChessBoard.Moves.cs`: ветка `if (move.IsEnPassant)` **до** общей ветки:
  - снять нашу пешку с `From` (`PopPiece`);
  - снять **только верхнего Ratnik’а** с `enemyPos` (`PopPiece`), остальная часть вражеской башни остаётся на `enemyPos`;
  - положить пленного ратника на `To`, сверху — нашу пешку; обоим `HasMoved = true`;
  - `TryPromote(move.To)`.
- [x] 2.2.3.3а. `Core/Moves/MoveGenerator.cs`: в блоке split запретить split для `IsEnPassant` (`if (move.IsCastling || move.IsEnPassant) continue;`). Зафиксировать решение комментарием.
- [x] 2.2.3.4. `Core/Moves/MoveGenerator.cs`: в split пробрасывать `IsEnPassant = move.IsEnPassant`.
- [x] 2.2.3.5. `Core/Validation/MoveValidator.cs`: при `move.IsEnPassant` сохранять/восстанавливать стек `enemyPos`.
- [x] 2.2.3.5а. `Core/Validation/MoveValidator.cs`: сохранять и восстанавливать после симуляции:
  - [x] стеки `move.From` и `move.To` (уже есть);
  - [x] стек `enemyPos` при `IsEnPassant`;
  - [x] стеки `rookFrom`/`rookTo` при `IsCastling`;
  - [x] `WhiteKingPosition` и `BlackKingPosition`.
  - [x] Тест: снять `Skip` с `IsLegalMove_RestoresKingPositionAfterSimulation`, убедиться в красном → починить → зелёный.
- [x] 2.2.3.6. Тесты `Tests/Core/Board/EnPassantTests.cs`:
  - [x] `BasicEnPassant_CapturesWholeStack`;
  - [x] `EnPassant_WhenEnemyPawnOnTopOfStack_CapturesWholeStack`;
  - [x] `EnPassant_NotAvailableAfterAnotherMove`;
  - [x] `EnPassant_NotAvailableIfLastMoveNotDoublePawn`;
  - [x] `EnPassant_NotAvailableIfTargetOccupied`;
  - [x] `EnPassant_NotAvailableIfPawnNotOnCorrectRank`;
  - [x] `EnPassant_PinnedToKing_IsIllegal`;
  - [x] `EnPassant_CapturingPawnMarkedHasMoved`.
- [x] 2.2.3.7. README: отметить 2.2.3 как выполненный.

### 2.2.4. Баг-фиксы правил таврелей

- [x] 2.2.4.1. `LinearMoveGenerator`: ход на свою башню для всех линейных фигур (ладья, слон, князь, хелги), блок на волхве.
- [x] 2.2.4.2. `PawnMoveGenerator`: запрет хода на волхва (своего и вражеского) в трёх ветках (одиночный, двойной, диагональ).
- [x] 2.2.4.3. Тесты: `Rook_CanStackOnOwnPiece`, `Piece_CannotStackOnVolkhv`, `Pawn_CannotMoveToVolkhv`; переписаны 4 теста под новое поведение.

### 2.3. Конец игры

- [x] 2.3.1. `Core/Board/GameStatus.cs` — enum `GameStatus`.
- [x] 2.3.2. `Core/Board/ChessBoard.GameStatus.cs` — `GetAllLegalMoves`, `IsKingInCheck` (public), `GetStatus`.
- [x] 2.3.3. `Tests/Core/Board/GameStatusTests.cs` — мат, пат, `InProgress`, `GetAllLegalMoves`, `IsKingInCheck`.
- [x] 2.3.4. README: отметить 2.3 как выполненный.

### 3.x. MVP2 и далее

- [ ] 3.1 — WPF UI.
- [ ] 3.2 — сохранение/загрузка PGN (или собственного формата `.tav`).
- [ ] Рефакторинг: заменить флаги `WhiteCanCastle*`/`BlackCanCastle*` на `HasMoved` + поиск короля/ладьи (после стабилизации `HasMoved`).
- [ ] Рефакторинг `PieceFactory`: массив `pawnPromotions` вместо `backRowTypes` + `if (col == 4)`.
- [ ] Полный снапшот доски в `MoveValidator` (если появятся правила, трогающие >2 квадратов).

## Планы на будущее

- **Магистерская работа**: «Разработка и исследование алгоритмов поиска и оценки позиций для игры таврели». После MVP — оптимизация под движки (битовые доски, alpha-beta).
- **MVP2**: оптимизация логики, функциональные требования к тестам.
- **Функциональные требования**: после стабилизации MVP составить матрицу «требование → тест».

## Как запустить

1. Собрать решение.
2. Назначить `Demo` запускаемым.
3. Запустить — выводятся примеры ходов для всех фигур.
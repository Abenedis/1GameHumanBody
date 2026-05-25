# 1GameHumanBody

**Version 1.0**

Интерактивная Unity-игра про ДНК: пользователь собирает пары оснований (A–T, G–C) на экране с drag-and-drop, после чего показывается результат (победа или поражение).

**Репозиторий:** [github.com/Abenedis/1GameHumanBody](https://github.com/Abenedis/1GameHumanBody)

---

## Технологии

| Компонент | Версия / пакет |
|-----------|----------------|
| Unity Editor | **2022.3.62f3** (LTS) |
| Render Pipeline | **URP 14.0.12** (`com.unity.render-pipelines.universal`) |
| UI | **uGUI** + **TextMesh Pro 3.0.7** |
| Язык | **C#** (MonoBehaviour, без сторонних DI-фреймворков) |
| Сцена | Одна: `Assets/Scenes/SampleScene.unity` |
| Сборка | Standalone (Windows), через Unity Build Settings |

Дополнительные ассеты в проекте:
- **Sci-Fi UI** — GUI-скин и демо-сцена
- **VisualX Studio** — Sci-Fi loading VFX (префабы эффектов)
- Кастомные шейдеры: `UIBlur.shader`, `BlurQuad3D_1.shader`, `BlurRawImage_1.shader`

---

## Архитектура

Проект построен по **экранной (screen-based) модели**: одна сцена, несколько корневых `GameObject`-экранов, переключение через `SetActive`. Логика разнесена по **MonoBehaviour-компонентам**, привязка объектов — через **Inspector** (публичные поля и `[SerializeField]`).

```
SampleScene
├── GameManager          ← навигация по 5 экранам
├── Screen1 … Screen5    ← UI/3D-контейнеры (вкл/выкл)
├── GameObjectsHolder    ← анимация на Screen3
├── Screen4Controller    ← основная механика игры (Screen4)
├── GameResultController ← переход победа/поражение
└── вспомогательные компоненты на объектах сцены
```

**Паттерны:**
- Нет отдельного слоя данных / сети / сохранений
- События: `Action` / `event` между соседними компонентами (`FloatingDraggable.OnDropped`, `GameResultController.OnResultCanvasShowing`)
- Поиск зависимостей при необходимости: `FindObjectOfType<GameManager>()`, `FindObjectOfType<GameResultController>()`

---

## Поток игры (экраны)

| Экран | Назначение | Ключевой скрипт |
|-------|------------|-----------------|
| **Screen1** | Старт / ввод | Кнопки → `GameManager.ShowScreen2()` |
| **Screen2** | Промежуточный UI | `GameManager.ShowScreen3()` |
| **Screen3** | Анимация «молекул» к целевым точкам | `GameObjectsHolder` |
| **Screen4** | Drag-and-drop ДНК, проверка пар | `Screen4Controller` |
| **Screen5** | Финальный экран | `GameManager.ShowScreen5()` (через ~8 сек после результата) |

Переключение экранов: `GameManager` включает один `screenN` и выключает остальные; для Screen3 дополнительно активирует 6 объектов `object1Screen3` … `object6Screen3`.

`RestartGame()` — перезагрузка текущей сцены через `SceneManager.LoadScene`.

---

## Скрипты (`Assets/Scripts/`)

### `GameManager.cs`
Центральный **навигатор экранов**. Ссылки на `screen1`–`screen5` и объекты Screen3. Методы `ShowScreen1()` … `ShowScreen5()`, `RestartGame()`.

### `GameObjectsHolder.cs` (Screen3)
Управляет анимацией при активации 4 основных объектов (`object1`–`object4`):
- движение по **дуге** (smooth step + синусоидальный вылет к центру сцены)
- звук при остановке каждой «молекулы»
- пульс масштаба для пар 1/3 и 2/4 с разной задержкой
- `object5` / `object6`: анимация scale по оси Y
- плавное появление UI-кнопки через `CanvasGroup` (задержка 2.5 сек)

### `Screen4Controller.cs` (Screen4) — основная логика
**Механика:** 8 перетаскиваемых элементов (`activeElement1`–`8`), 4 цели (`targets`), 4 неактивных пары (`inactiveObject1`–`4`), 4 коннектора.

При отпускании элемента рядом с целью (`FloatingDraggable.OnDropped`):
1. Объект **привязывается** к позиции цели, drag отключается
2. Цель скрывается
3. Проверка **пары оснований** по последней букве в имени объекта:
   - **Правильно:** A↔T, G↔C → зелёная подсветка `#00FF63`
   - **Неправильно:** A без T, G без C → розовая `#FF00D9`
4. Активный и неактивный элемент становятся **дочерними** коннектора

Когда все 4 коннектора заполнены:
- вызывается `GameResultController.StartImageTransition(isWin: !hasAnyWrongPair)`
- непоставленные активные элементы **исчезают** (пульс scale → 0)
- при победе: вращение коннекторов по Y
- при поражении: `BreakApartOnLose()` — Rigidbody + импульс разлёта
- через 8 сек → `GameManager.ShowScreen5()`

### `GameResultController.cs`
Двухслойный результат (`RawImage` back/front):
- фон: `imageDefault` → `imageSuccess`
- UI: `uiObjectFirst` (исчезает), `uiObjectSecond` (победа) или `uiObjectThird` (поражение)
- корутина с задержками и fade через `CanvasGroup`

Событие `OnResultCanvasShowing` — триггер для `Screen4Controller` (вращение / распад).

### `FloatingDraggable.cs`
3D drag на плоскости камеры:
- покой: хаотичное «плавание» (Perlin noise, только XY)
- drag: raycast в плоскость, поддержка `IBeginDragHandler` и `OnMouseDown/Drag/Up`
- после отпускания: плавный возврат + событие `OnDropped(position)`
- `SnapToPositionAndStop()` — фиксация на цели

**Требование:** Collider на объекте.

### `UIHoverScale.cs`
Hover для UI: масштаб, подсветка `Graphic` / TMP, звук при наведении. Используется на Screen3 (отключается на время пульса в `GameObjectsHolder`).

### `DnaRotating.cs`
Постоянное вращение объекта вокруг выбранной оси (X/Y/Z).

### `ButtonClickSound.cs`
Звук клика для списка кнопок `Button[]` через `onClick`.

---

## Структура репозитория

```
game_one/
├── Assets/
│   ├── Scenes/SampleScene.unity    # единственная игровая сцена
│   ├── Scripts/                    # вся логика (8 .cs)
│   ├── Materials/                  # материалы, FBX, аудио, текстуры
│   ├── Prefabs/
│   ├── Font/
│   ├── Settings/                   # URP-профили (Balanced, HighFidelity, Performant)
│   ├── Sci-Fi UI/                  # сторонний UI-пак
│   └── VisualX_Studio/             # VFX загрузки
├── Packages/manifest.json
├── ProjectSettings/
└── README.md
```

### Что **не** попадает в git (`.gitignore`)

| Папка / файл | Причина |
|--------------|---------|
| `Library/`, `Temp/`, `Obj/`, `Logs/` | Кэш и временные файлы Unity |
| `UserSettings/` | Локальные настройки редактора |
| `Build/`, `Builds/`, `1Game/`, `*.zip` | Собранные билды и архивы |
| `*.csproj`, `*.sln` | Генерируются IDE автоматически |

---

## Запуск для разработчика

1. Установить **Unity Hub** и редактор **2022.3.62f3**
2. Клонировать репозиторий:
   ```bash
   git clone https://github.com/Abenedis/1GameHumanBody.git
   ```
3. Открыть папку проекта в Unity Hub → **Open**
4. Дождаться импорта `Library/` (создаётся локально)
5. Открыть сцену `Assets/Scenes/SampleScene.unity`
6. Play в Editor

Сборка: **File → Build Settings** → платформа (например Windows) → **Build**.

---

## Настройка в Inspector (важно для правки)

| Компонент | Что назначить |
|-----------|---------------|
| `GameManager` | `screen1`–`screen5`, `object1Screen3`–`object6Screen3` |
| `GameObjectsHolder` | `object1`–`object6`, targets, звуки, `uiButtonToReveal` |
| `Screen4Controller` | active/inactive элементы, connectors, `targets[]`, `gameResultController` |
| `GameResultController` | `resultRawImageBack/Front`, текстуры, UI-объекты win/lose |
| `FloatingDraggable` | на каждом перетаскиваемом 3D-объекте + **Collider** |

Имена drag-объектов на Screen4 должны заканчиваться буквой основания (**A, T, G, C**) — от этого зависит проверка пары в `Screen4Controller.GetLastLetter()`.

---

## Звук

Все одноразовые звуки через `AudioSource.PlayClipAtPoint()` (без отдельного AudioManager):
- клики кнопок (`ButtonClickSound`)
- hover UI (`UIHoverScale`)
- drag start / drop on target (`Screen4Controller`)
- остановка молекул (`GameObjectsHolder`)

---

## Известные ограничения

- Один коммит в истории: **Version 1.0**
- Файл `Assets/Sci-Fi UI/_SciFi_GUISkin_/atlas.png` (~64 MB) — GitHub может предупреждать о размере; для продакшена лучше сжать или Git LFS
- Нет unit-тестов, нет Addressables, нет мультиплеера
- Логика победы/поражения завязана на **имена GameObject** (последний символ), а не на отдельные enum/ScriptableObject

---

## Версии

| Версия | Описание |
|--------|----------|
| **1.0** | Чистый снапшот проекта: исходники Unity без билдов, без TutorialInfo |

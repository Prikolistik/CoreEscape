# CORE ESCAPE. Практическое руководство

Руководство для первого знакомства с готовым проектом на Windows. Установленная версия редактора — **Unity 6.6 (6000.6.11f1)**. Папка проекта — `D:\CoreEscape`. Названия кнопок Unity и объектов даны так, как они отображаются в редакторе.

В инструкции **Project → Assets → Scenes → Gameplay** означает, что нужно открыть папки в нижнем окне Project и дважды нажать на ресурс `Gameplay`. **Hierarchy → Laboratory → Floor** означает, что надо раскрыть стрелку слева от `Laboratory` и нажать на дочерний объект `Floor`. Прямое нажатие по объекту показывает его компоненты справа, в Inspector.

## 1. Открытие и запуск

### Обычная игра из EXE

1. Откройте Проводник и введите в адресную строку `D:\CoreEscape\Builds\Desktop`.
2. Дважды нажмите `CoreEscape.exe`. Оставляйте его рядом с папкой `CoreEscape_Data` и остальными файлами сборки.
3. В меню **CORE ESCAPE** нажмите **Играть**. Двигайтесь **WASD**, осматривайтесь мышью. Space включает прыжок, Left Shift — бег, T переключает вид. Кристаллы собираются касанием. На экране видно здоровье, счётчик и цель.
4. Соберите пять кристаллов, подождите, пока дверь поднимется, и зайдите в шлюз. Робот отнимает 50 HP за удар. При нулевом здоровье появляется экран поражения.
5. **Esc** открывает паузу. Оттуда можно продолжить или вернуться в главное меню. Чтобы закрыть приложение, выберите **Выход** в главном меню.

### Открытие исходного проекта в Unity Hub

1. Откройте **Unity Hub → Projects**.
2. Если в списке уже есть `CoreEscape`, нажмите на него и переходите к следующему подразделу.
3. Если проекта в списке нет, нажмите **Add → Add project from disk**. В Проводнике выберите именно `D:\CoreEscape`. В выбранной папке должны быть `Assets`, `Packages` и `ProjectSettings`.
4. Нажмите на добавленный проект. Если Hub попросит версию, выберите **6000.6.11f1**. Дождитесь импорта ресурсов. [Справка Unity Hub по открытию проекта](https://docs.unity.com/en-us/hub/project-manage)

### Сцены и Play Mode

1. В Unity нажмите **Project → Assets → Scenes**, затем дважды нажмите нужную сцену. В верхней части Hierarchy появится её имя, а в Scene — объекты.
2. Для обычного прохождения откройте `D:\CoreEscape\Assets\Scenes\MainMenu.unity`. Для просмотра лаборатории и быстрого входа в основной уровень откройте `D:\CoreEscape\Assets\Scenes\Gameplay.unity`.
3. Нажмите кнопку **Play** с треугольником вверху редактора или **Ctrl+P**. Перейдите на вкладку **Game** и щёлкните внутри кадра для захвата мыши. В MainMenu дополнительно нажмите **Играть**.
4. Для остановки снова нажмите верхнюю кнопку **Play**. Если курсор захвачен игрой, нажмите **Esc** и затем кнопку **Play**. Кнопка с двумя вертикальными чертами приостанавливает сам редактор, а **Esc** открывает меню паузы игры.

### Сетевая демонстрация

1. Откройте две копии `D:\CoreEscape\Builds\Desktop\CoreEscape.exe`. В каждом окне нажмите **Сетевая демонстрация**.
2. В первом окне нажмите **Host (Server + Client)**. Во втором оставьте адрес `127.0.0.1` и порт `7777`, затем нажмите **Client**.
3. Проверьте появление двух роботов. Двигайтесь WASD, бегите с Left Shift, прыгайте через Space. Alt+Tab переключает окна. Esc освобождает курсор, правая кнопка возвращает управление.
4. В редакторе откройте `Multiplayer_01`, выберите **NetworkManager** и проверьте назначение транспорта и префаба по таблице ниже.

### XR без VR-шлема

1. В Unity откройте `Assets/Scenes/VR_01.unity` и нажмите **Play** либо запустите `D:\CoreEscape\Builds\XR\CoreEscapeXR.exe -simulate`.
2. Удерживайте Space для правого контроллера. Left Ctrl с мышью поворачивает его луч. Для выбора нажмите G. Для захвата удерживайте G.
3. Наведитесь на свободный участок пола или на жёлтую площадку. Нажмите и отпустите G. Перемещение выполняется после отпускания.
4. Выберите кнопки «ЦВЕТ» и «СОЗДАТЬ». Захватите куб с подставки слева. Для перемещения удерживаемого предмета нажмите 3 и используйте WASD и Q/E. Отпустите G.
5. Возьмите исходный кристалл со стенда и подведите к сокету справа. После отпускания G проверьте надпись «Генератор активирован» и зелёный индикатор. V сбрасывает позу контроллеров, F10 закрывает отдельную сборку.

## 2. Окна Unity и управление камерой редактора

| Окно | Где открыть | Что делать в CORE ESCAPE |
|---|---|---|
| **Hierarchy** | Обычно слева. **Window → General → Hierarchy** | Раскрыть `Laboratory`, выбрать `Player`, `Enemy`, `Door` и дочерние детали. |
| **Inspector** | Обычно справа. **Window → General → Inspector** | Прочитать Transform, развернуть компоненты, посмотреть числовые поля и ссылки. |
| **Project** | Обычно внизу. **Window → General → Project** | Открыть сцену, префаб, материал, скрипт или анимацию из `Assets`. |
| **Scene** | Центральная вкладка **Scene**. **Window → General → Scene** | Рассмотреть и выбрать объекты с любого ракурса вне игры. |
| **Game** | Центральная вкладка **Game**. **Window → General → Game** | Увидеть кадр игровой камеры, HUD и результат нажатий в Play Mode. |
| **Console** | Нижняя вкладка **Console**. **Window → General → Console** | Прочитать сообщения и ошибки. Двойной щелчок по строке со скриптом открывает место в коде. |
| **Animation** | **Window → Animation → Animation** | Посмотреть шкалу времени и ключи `DoorOpen`. |
| **Animator** | **Window → Animation → Animator** | Посмотреть состояния двери, переход и параметр `Open`. |

### Как приблизить, повернуть и переместить вид

- **Выбрать объект.** Нажмите на него в Hierarchy или по его геометрии в Scene. Стрелка слева от имени раскрывает дочерние объекты. Если мешает потолок, удобнее выбирать из Hierarchy.
- **Найти выбранный объект.** Наведите указатель на Scene и нажмите **F**. Вид отцентрируется на выделении. **Shift+F** удерживает центр на выбранном объекте. Прокрутка колеса приближает и отдаляет вид.
- **Обойти объект вокруг.** Удерживайте **Alt + левую кнопку мыши** и двигайте мышью. Для панорамирования удерживайте **среднюю кнопку мыши**. Если нужно перемещаться по коридору, удерживайте **правую кнопку** и используйте **WASD**. **Q/E** двигают камеру вниз и вверх, **Shift** ускоряет движение в этом режиме.
- **Посмотреть сверху, сбоку или спереди.** Нажмите нужную ось в кубике ориентации в правом верхнем углу Scene. Для вида сверху нажмите положительную ось **Y**. Щелчок по центру кубика переключает перспективу и ортографию.
- **Не перепутать инструмент с камерой.** Без удержания правой кнопки **Q** выбирает Hand, **W** — Move, **E** — Rotate, **R** — Scale. Перетаскивание стрелок в режиме Move изменяет сам объект. **Ctrl+Z** отменяет последнее редактирование, **Ctrl+S** сохраняет сцену. [Навигация в Scene View](https://docs.unity3d.com/6000.6/Documentation/Manual/SceneViewNavigation.html)

Если Inspector закреплён на старом объекте, нажмите значок замка в его верхнем углу. При выборе нового объекта Inspector должен обновляться.

## 3. Карта файлов

| Абсолютный путь | Что лежит внутри |
|---|---|
| `D:\CoreEscape\Assets\Scenes` | `MainMenu.unity` — меню, `Gameplay.unity` — лаборатория, `Results.unity` — итоги, `Multiplayer_01.unity` — сеть, `VR_01.unity` — XR. |
| `D:\CoreEscape\Assets\Models` | `CrystalFacets.asset` — геометрия кристалла, `HazardTape.asset` — геометрия жёлто-чёрной ленты, `LaboratoryNavMesh.asset` — запечённая навигация. |
| `D:\CoreEscape\Assets\Prefabs` | Девять шаблонов. Система частиц лежит прямо в `CollectEffect.prefab`. |
| `D:\CoreEscape\Assets\Materials` | `Wall.mat`, `Floor.mat`, `Metal.mat`, `Equipment.mat`, `Crystal.mat`, `Danger.mat`, `HazardYellow.mat`, `HazardCharcoal.mat` и другие материалы. |
| `D:\CoreEscape\Assets\Scripts` | `Core` — ход попытки, `Player` — управление и здоровье, `Enemy` — робот, `Interactions` — кристаллы, дверь и выход, `UI` — HUD и меню. |
| `D:\CoreEscape\Assets\Scripts\Network` | `NetworkPlayerController.cs` читает локальный ввод и передаёт состояние через Mirror, `MultiplayerPanel.cs` управляет возвратом в меню. |
| `D:\CoreEscape\Assets\Scripts\XR` и `D:\CoreEscape\Assets\XR` | `XRDemo.cs`, действия управления `CoreEscape XR.inputactions`, параметры OpenXR и действия симулятора в `Simulator`. Компоненты XR Origin, контроллеров и сокета находятся на объектах сцены VR_01. |
| `D:\CoreEscape\Assets\Animations` | `Door.controller`, `DoorClosed.anim`, `DoorOpen.anim` и `Guard.controller` с клипами Idle, Move и Attack. |
| `D:\CoreEscape\Assets\Audio` | `Robot.wav`, `Hurt.wav`, `Door.wav`, `Collect.wav`, `Activation.wav`. |
| `D:\CoreEscape\Assets\Editor` и `D:\CoreEscape\Assets\Tests` | Генерация ресурсов, сборки и проверки проекта в Unity. |
| `D:\CoreEscape\Packages` и `D:\CoreEscape\ProjectSettings` | Пакеты и настройки редактора. Для открытия выбирайте каталог проекта целиком. |
| `D:\CoreEscape\Builds\Desktop` и `D:\CoreEscape\Builds\XR` | Исполняемые файлы `CoreEscape.exe` и `CoreEscapeXR.exe` со своими папками данных. |
| `D:\CoreEscape\docs` | `План работ.pdf` и папка `screenshots`. `GUIDE.md`, `README.md`, `STUDY.md`, `REQUIREMENTS.md` и `PROGRESS.md` лежат в `D:\CoreEscape`. |

**Обычный текстовый редактор** подходит для чтения `.cs`, `.md` и `.json`. Если двойной щелчок по скрипту в Unity предлагает выбрать редактор, можно открыть `.cs` через Проводник и Блокнот. **Unity** нужна для просмотра сцен `.unity`, префабов `.prefab`, материалов `.mat`, мешей и данных `.asset`, анимаций `.anim`, `.controller` и визуального просмотра `.inputactions`. Самостоятельно правьте их через Inspector. Файлы `.meta` хранят идентификаторы ссылок между ресурсами.

В окне Project также может появиться папка `XRI`. Пакет XR Interaction Toolkit создаёт её для своих настроек редактора. Действия управления CORE ESCAPE лежат в `D:\CoreEscape\Assets\XR`.

## 4. Лаборатория, разметка и модели

Откройте `D:\CoreEscape\Assets\Scenes\Gameplay.unity` в Edit Mode. Для каждого пункта выберите объект слева, наведите мышь на Scene и нажмите **F**. По выделению появится оранжевый контур или инструмент Transform.

| Что посмотреть | Куда нажать и что увидеть |
|---|---|
| **Лаборатория целиком** | Выберите **Hierarchy → Laboratory**, нажмите **F**, затем немного отдалите колесом. Поверните вид **Alt + ЛКМ**. Площадка пола около 25 × 25 м. |
| **Вид сверху** | В Hierarchy раскройте **Laboratory**, наведитесь на строку **Ceiling** и нажмите значок глаза слева. Если перекрывают вид, так же скройте **OverheadConduit** и **OverheadFixture**. Нажмите верхнюю ось **Y** у кубика Scene и выберите ортографию. Видны проходы, перегородки и шлюз на северной стороне. Нажатие на глаз повторно возвращает объект в Scene View. [Видимость объектов в Hierarchy](https://docs.unity.com/en-us/engine/6000.6/manual/working-with-scenes/scenes-manage-gameobjects/scene-visibility) |
| **Отдельные участки и стены** | В **Laboratory** выберите **WestDivider**, **EastDivider**, **LabPartition** или **ServicePartition**. Это перегородки из экземпляров `Wall.prefab`. **NorthWallLeft** и **NorthWallRight** оставляют проём по центру. |
| **Дверь и шлюз** | Выберите корневой **Door**, раскройте **Slab** с панелью и дочерним **Latch**. **Door → Indicator** — сигнальная лампа. **Laboratory → DoorHeader** — верхняя перекладина, **ExitZone** в корне — триггер за дверью. |
| **Оборудование** | В **Laboratory** выберите одну из двух строк **Instrumentation**. Раскройте **Cabinet**, **Countertop**, **Screen**, **ScreenGlow** и **Vent**. Ящики находятся под повторяющимся именем **Laboratory → StorageCrate**, детали ящика — **Case**, **Brace** и **Mark**. |
| **Промышленная разметка** | Раскройте **Laboratory → IndustrialMarkings**. **ExitThreshold** — полоса на полу, **ExitJambLeft** и **ExitJambRight** — полосы по сторонам дверного проёма, **WestWorkbench** и **EastWorkbench** — у оборудования, **WestDividerCorner** — у угла. **LaneLeft** и **LaneRight** повторяются по проходу. Для чёрно-жёлтой ленты Inspector → **Mesh Renderer → Materials** покажет два материала. |
| **Робот на сцене** | Выберите корневой **Enemy**. В Inspector видны **Capsule Collider**, **Nav Mesh Agent**, **Enemy AI** и **Audio Source**. Точки маршрута раскрываются под отдельным **PatrolPoints**. |
| **Робот отдельно** | В **Project → Assets → Prefabs** дважды нажмите `Enemy.prefab`. В Prefab Mode выберите корень **Enemy**, нажмите **F** и обойдите его **Alt + ЛКМ**. **Body** — корпус, **Head** — голова, **Visor** — красная полоса. В **Visual → ShellDetails** находятся **WheelLeft**, **WheelRight**, **HubLeft**, **HubRight**, **Bumper**, **Armor**, **VisorFrame** и три объекта **Vent**. |
| **Кристалл** | Дважды нажмите `D:\CoreEscape\Assets\Prefabs\Crystal.prefab`. Выберите корень. В **Mesh Filter → Mesh** указан `CrystalFacets`, в **Mesh Renderer → Materials** — `Crystal`. При входе в Play Mode на уровне появятся реальные экземпляры под **CrystalSpawner**. |
| **Игрок** | Выберите корневой **Player**. Откройте **Character Controller**, затем раскройте **Camera_FirstPerson**, **Camera_ThirdPerson** и **PlayerModel**. Включите Gizmos для просмотра формы капсулы. |
| **Материалы** | Выберите **Laboratory → Floor** и раскройте **Mesh Renderer → Materials**. Нажмите на имя материала, чтобы подсветить его в Project, затем выберите подсвеченный ресурс. В Inspector материала видны шейдер и цвет **Albedo**. Для голубого кристалла выберите `D:\CoreEscape\Assets\Materials\Crystal.mat`. |
| **Освещение** | В корне Gameplay выберите **OverheadLight**. В Inspector раскройте **Light** и посмотрите **Type → Directional**, цвет, интенсивность и тени. **OverheadLight** даёт общий свет сцены. **Laboratory → OverheadFixture** показывает модель светильника с материалом `LightStrip`. |

Стены, пол, перегородки, корпус, голова, бампер, ящики и оборудование собраны из кубов с разными масштабами. Основание робота, колёса и ступицы сделаны из цилиндров. Детали робота сгруппированы под `Enemy/Visual` и `ShellDetails`, поэтому при перемещении корня сохраняются относительные позиции. Кристалл — собственный меш `CrystalFacets.asset` с треугольными гранями. Полосы промышленной ленты используют плоский меш `HazardTape.asset` с двумя материалами.

## 5. Девять префабов

Для **каждой строки** порядок просмотра один. В **Project → Assets → Prefabs** дважды нажмите файл из таблицы. В Hierarchy появится отдельный корень префаба. Нажмите на корень или деталь, наведите указатель на Scene и нажмите **F**. Для возвращения нажмите стрелку слева от имени префаба над Hierarchy. Для пробного дополнительного экземпляра выйдите из Prefab Mode и перетащите файл из Project в Hierarchy или Scene пробной сцены. Для эксперимента можно открыть **File → New Scene**, выбрать пустую сцену и закрыть её без сохранения. [Редактирование префабов в Unity](https://docs.unity3d.com/6000.6/Documentation/Manual/EditingInPrefabMode.html)

| Файл | Компоненты и способ увидеть объект | Где используется и что будет с дополнительным экземпляром |
|---|---|---|
| `Assets/Prefabs/Player.prefab` | Character Controller, Health, Audio Source, Player Controller. Обе камеры и модель являются дочерними объектами. | Экземпляр Player в Gameplay. |
| `D:\CoreEscape\Assets\Prefabs\Crystal.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Sphere Collider** с **Is Trigger**, **Crystal**. Голубой многогранник виден в Scene сразу. | Создаётся **Gameplay → CrystalSpawner** во время игры. Ручной экземпляр показывает модель и триггер. Сбор с начислением очков получает ссылку на игру при создании спавнером. |
| `D:\CoreEscape\Assets\Prefabs\Enemy.prefab` | **Transform**, **Capsule Collider**, **Nav Mesh Agent**, **Enemy AI**, **Audio Source**. Раскройте **ShellDetails** и поверните вид вокруг модели. | **Gameplay → Enemy**. Робот на уровне привязан к **Player** и точкам **PatrolPoints**. Для просмотра модели подойдёт пробный экземпляр вне Play Mode. |
| `D:\CoreEscape\Assets\Prefabs\Door.prefab` | На корне **Animator**, **Door Controller**, **Audio Source**. На **Slab** — **Mesh Filter**, **Mesh Renderer** и **Box Collider**. **Latch** — дочерняя деталь **Slab**. **Indicator** — отдельный объект на корне. | **Gameplay → Door**. Дополнительный экземпляр можно выделить и посмотреть **Slab**. Рабочую дверь уровня открывает **GameManager** через ссылку **Exit Door**. |
| `D:\CoreEscape\Assets\Prefabs\Wall.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Box Collider**. В отдельном префабе это куб, в сцене размеры задают в Transform каждого экземпляра. | Стены и перегородки под **Gameplay → Laboratory**. Пробный куб можно растянуть через **Transform → Scale**. |
| `D:\CoreEscape\Assets\Prefabs\CollectEffect.prefab` | **Transform**, **Particle System**, **Particle System Renderer**. Выберите корень и нажмите **Play** или **Restart** на панели эффекта в Scene для предпросмотра всплеска. | Эффект создаётся из `Crystal` при сборе и исчезает после проигрывания. В пробной сцене можно копировать его для просмотра настроек частиц. |
| `Assets/Prefabs/NetworkPlayer.prefab` | NetworkIdentity, NetworkTransformUnreliable, Rigidbody, Capsule Collider, Network Player Controller. | Mirror создаёт экземпляр после подключения. |
| `Assets/Prefabs/XRTestCube.prefab` | Box Collider, Rigidbody, XR Grab Interactable. | Создаётся кнопкой SpawnButton в VR_01. |
| `D:\CoreEscape\Assets\Prefabs\XRCrystal.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Mesh Collider** с **Convex**, **Rigidbody**, **XR Grab Interactable**. Это уменьшенный многогранник для захвата. | Корневой **XRCrystal** в **VR_01**. Можно перетащить в пробную сцену и посмотреть компоненты. Генератор проверяет конкретную ссылку **Required Crystal** в **VR_01**. |

### Пробное создание префаба кристалла вручную

1. Остановите Play Mode, выйдите из Prefab Mode и откройте пробную сцену через **File → New Scene**. В пустом месте Hierarchy нажмите правую кнопку → **Create Empty**. Выберите созданный объект, нажмите **F2** и назовите его `TrainingCrystal`.
2. С выбранным `TrainingCrystal` нажмите **Add Component → Mesh Filter**. В поле **Mesh** нажмите круг справа и выберите **CrystalFacets** из `D:\CoreEscape\Assets\Models\CrystalFacets.asset`.
3. Нажмите **Add Component → Mesh Renderer**. В его списке **Materials** перетащите `D:\CoreEscape\Assets\Materials\Crystal.mat` в **Element 0**. Наведите указатель на Scene и нажмите **F**. Должен быть виден голубой многогранник.
4. Нажмите **Add Component → Sphere Collider** и поставьте **Is Trigger**. В Inspector можно нажать **Edit Collider**, чтобы увидеть форму триггера в Scene.
5. В Project создайте пробную папку **Assets → Create → Folder**, назовите её `Training`. Перетащите **TrainingCrystal** из Hierarchy в эту папку. Unity сохранит `D:\CoreEscape\Assets\Training\TrainingCrystal.prefab` и свяжет с ним экземпляр.
6. Проверьте шаблон двойным щелчком по префабу. Вернитесь стрелкой назад и перетащите префаб в пробную сцену ещё раз. Это упражнение показывает создание модели и триггера. В рабочей механике дополнительно участвуют **Crystal**, **CrystalSpawner** и **GameManager**.

## 6. Игровые параметры в Inspector

Сначала остановите игру. Чтобы изменить настройку шаблона, откройте указанный префаб двойным щелчком, выберите его корень и раскройте компонент стрелкой в Inspector. Щёлкните поле с числом, введите значение и нажмите **Enter**. Для проверки запустите новый сеанс после выхода из Prefab Mode.

| Что менять | Где в Inspector | Текущее значение |
|---|---|---|
| Скорость игрока | `D:\CoreEscape\Assets\Prefabs\Player.prefab` → корень **Player → Player Controller → Speed** | **5 м/с** |
| Чувствительность мыши | Тот же корень → **Player Controller → Sensitivity** | **0,13** |
| Максимальное здоровье | Тот же корень → **Health → Maximum Health** | **100 HP** |
| Скорость робота | `D:\CoreEscape\Assets\Prefabs\Enemy.prefab` → корень **Enemy → Enemy AI → Speed** | **3 м/с** на Walkable. Поле **Run Speed** задаёт **6 м/с** на run. |
| Урон робота | Тот же корень → **Enemy AI → Damage** | **50 HP** за удар |
| Радиус обнаружения | Тот же корень → **Enemy AI → Detection Radius** | **14 м** при прямой видимости |
| Радиус атаки | Тот же корень → **Enemy AI → Attack Radius** | **1,65 м**. **Attack Interval** — **1 с**. |
| Число кристаллов | `D:\CoreEscape\Assets\Scenes\Gameplay.unity` → **Hierarchy → GameManager → Game Manager → Required Crystals** | **5**. Доступно 10 точек **SpawnPoints**, поэтому на старте код ограничивает значение диапазоном **1–10**. |
| Скорость вращения кристалла | `D:\CoreEscape\Assets\Prefabs\Crystal.prefab` → корень **Crystal → Crystal → Spin Speed** | **75°/с**. **Bob Height** — **0,13 м**. |

- В **Edit Mode** изменение компонента на объекте сцены остаётся в этой сцене после **Ctrl+S**. Правка в **Prefab Mode** меняет ресурс префаба. Если включён **Auto Save** в верхней полосе Prefab Mode, Unity сохраняет такие правки автоматически, иначе нажмите **Save**.
- Щелчок по **Player** или **Enemy** в Hierarchy рабочей сцены меняет конкретный экземпляр. Переопределённые значения видны через **Overrides**. Для учебного опыта удобно работать с пробной сценой. В рабочем экземпляре избегайте **Apply All**, если эксперимент затронул лишние поля.
- Правки параметров **объекта сцены** в **Play Mode** сбрасываются при остановке. Изменения **самих файлов-ресурсов** в Project, например материала или скрипта, могут сохраниться, даже если игра идёт. Чтобы временно сравнить скорости, меняйте экземпляр, а настройки префабов проверяйте после остановки. [Prefab Mode и сохранение правок](https://docs.unity3d.com/6000.6/Documentation/Manual/EditingInPrefabMode.html)

## 7. Системы, которые можно показать

### Физика, Transform и управление игроком

В Gameplay выберите **PhysicsSphere**. Rigidbody использует гравитацию, Sphere Collider опирается на физический пол. Для проверки запустите Play и наблюдайте падение в Scene.

На **Player** Character Controller задаёт капсулу высотой 1,8 м и радиусом 0,34 м. `PlayerController` рассчитывает движение и вертикальную скорость. Space запускает прыжок с земли. T переключает GameObject камеры вместе с Audio Listener. Внешняя камера приближается при обнаружении стены сферическим лучом.

### Генерация и процедура вращения кристаллов

1. В Gameplay **до старта** раскройте **Hierarchy → SpawnPoints**. Видны **Spawn01–Spawn10**. Выберите один маркер и нажмите **F**, чтобы увидеть место на полу. На **CrystalSpawner** в Inspector раскройте список **Spawn Points**, а на **GameManager** — поле **Required Crystals**.
2. Нажмите **Play**. При необходимости нажмите кнопку паузы редактора с двумя чертами, чтобы спокойно выбрать **Hierarchy → CrystalSpawner → Crystal(Clone)**. В текущей попытке под спавнером пять экземпляров.
3. Снимите паузу редактора. В Game подойдите к кристаллу и покажите вращение и лёгкое покачивание. При касании модель исчезнет, появится короткий эффект, а счётчик станет **1 / 5**.
4. Откройте `D:\CoreEscape\Assets\Scripts\Interactions\CrystalSpawner.cs` и покажите **Spawn** и **Instantiate**. Затем в `D:\CoreEscape\Assets\Scripts\Interactions\Crystal.cs` укажите **Update** для вращения и **OnTriggerEnter** для сбора.

### NavMesh и поведение робота

Выберите **Laboratory → RunZone**. У NavMesh Modifier Volume поле Area задано как `run`. У **Laboratory** находится NavMesh Surface, принимающая коллайдеры дочерних объектов. Включите **Show NavMesh** для просмотра обеих зон. У `EnemyAI` поле **Speed** задаёт 3 м/с, **Run Speed** — 6 м/с. Скрипт проверяет область в позиции агента через `NavMesh.SamplePosition` и меняет `agent.speed`.

### Canvas, HUD, меню и результаты

1. В Gameplay раскройте **Hierarchy → Canvas → HUD**. Щёлкните **Health**, **HealthBar → Fill** и **Crystals**. В Inspector у надписей виден **Text**, у полосы — **Image**. **Canvas → Mission** содержит подсказку цели, **Canvas → PauseOverlay** — интерфейс паузы.
2. В Play Mode соберите кристалл или получите удар. В **Game** счётчики обновятся. Нажмите **Esc**, чтобы показать панель паузы и регулятор громкости. В коде `D:\CoreEscape\Assets\Scripts\UI\GameUI.cs` найдите **SetHealth** и **SetCrystals**.
3. Откройте `D:\CoreEscape\Assets\Scenes\MainMenu.unity`. В **Hierarchy → Canvas → MainPanel** выберите **Play**, **Network**, **XR** или **Settings**. В Inspector раскройте **Button → On Click ()**, чтобы увидеть привязанный обработчик `MenuUI`. Объекты **SettingsPanel** и **XRPanel** раскрываются при соответствующих нажатиях.
4. Запустите MainMenu, нажмите **Играть** и доведите попытку до конца. В **Results** появятся исход, число кристаллов, оставшееся здоровье и время. В открытой отдельно сцене `D:\CoreEscape\Assets\Scenes\Results.unity` видны **Canvas → ResultsPanel → Title**, **Details**, **Retry** и **Menu**.
5. Для объяснения передачи данных откройте `D:\CoreEscape\Assets\Scripts\Core\GameManager.cs`, найдите вызов **GameSession.Complete** перед сменой сцены. Затем откройте `D:\CoreEscape\Assets\Scripts\Core\GameSession.cs` и `D:\CoreEscape\Assets\Scripts\UI\MenuUI.cs`. **MenuUI** читает значения в Results. Проще всего показать это после реальной попытки, так как отдельно открытая Results может не иметь данных.

### Частицы, дверь и звук

1. Дважды нажмите `D:\CoreEscape\Assets\Prefabs\CollectEffect.prefab` и в Prefab Mode выберите **CollectEffect**. Разверните в Inspector **Particle System → Emission**, **Shape**, **Renderer**. В Scene используйте кнопки предпросмотра эффекта. При сборе в Gameplay эффект проигрывается однократно.
2. Для ключевой анимации откройте Gameplay, выделите корневую **Door** и нажмите **Window → Animation → Animation**. В выпадающем списке клипов выберите **DoorOpen**. Раскройте дорожку **Slab → Position** и переместите указатель времени. Ромбики обозначают ключи, панель перемещается вверх. Кнопку красной записи оставьте выключенной. [Окно Animation в Unity](https://docs.unity3d.com/6000.6/Documentation/Manual/AnimationEditorGuide.html)
3. Дважды нажмите `D:\CoreEscape\Assets\Animations\Door.controller` в Project. В **Animator** видно **Closed → Opening**. На вкладке **Parameters** виден булев **Open**. Нажмите на стрелку перехода и покажите условие **Open** в Inspector. Полный переход в игре запускается после сбора последнего кристалла.
4. Откройте **Hierarchy → Enemy → Inspector → Audio Source**. В **Audio Resource / Audio Clip** назначен `Robot.wav`, звук объёмный и повторяется. У **Door → Audio Source** назначен `Door.wav`. Звуки принимает Audio Listener активной камеры Player.
5. Чтобы послушать звук без прохождения, выберите `.wav` в **Project → Assets → Audio** и нажмите **Play** в области предпросмотра Inspector. В Game дополнительно можно показать щелчок сбора, звук при получении урона и изменение общей громкости на паузе.

### Компоненты обновлённых практических работ

| Сцена и путь в Hierarchy | Компонент, настройка и скрипт |
|---|---|
| Gameplay / Player | Character Controller, `PlayerController.cs`. Speed 5, Sprint Multiplier 1,5, Jump Height 1,15, Gravity 15. |
| Gameplay / Player / Camera_FirstPerson, Camera_ThirdPerson | Camera и Audio Listener на каждой. `PlayerController.cs` активирует одну пару и проверяет стены по Camera Obstacles. |
| Gameplay / Player / PlayerModel | Capsule и Sphere с материалами костюма и шлема, без физических коллайдеров. |
| Gameplay / PhysicsSphere | Sphere Collider и Rigidbody, Use Gravity включён. |
| Gameplay / Laboratory / RunZone | NavMesh Modifier Volume, Area = run, Size = 7 × 1,4 × 6. NavMesh Surface на Laboratory. |
| Gameplay / Enemy / Visual | Animator, Guard.controller, Apply Root Motion выключен. Moving и Attack задаются в `EnemyAI.cs`. |
| Gameplay / Enemy | Audio Source с Robot.wav, Spatial Blend 1, Max Distance 9. Audio Low Pass Filter меняет частоту по дистанции и преграде через `EnemyAI.cs`. |
| Multiplayer_01 / NetworkManager | Network Manager, Network Manager HUD и Kcp Transport. Transport назначен, адрес 127.0.0.1, порт 7777, Round Robin, Player Prefab = NetworkPlayer. |
| Multiplayer_01 / SpawnPoints / SpawnPoint_01, 02, 03 | Network Start Position на каждой точке. |
| NetworkPlayer.prefab / NetworkPlayer | NetworkIdentity, NetworkTransformUnreliable, Sync Direction = Client To Server. Rigidbody, Capsule Collider и `NetworkPlayerController.cs`. |
| NetworkPlayer.prefab / NetworkPlayer / PlayerCamera | Camera и Audio Listener включаются в OnStartLocalPlayer. |
| VR_01 / XR Origin | Locomotion Mediator и Teleportation Provider, связанный с медиатором. XR Body Transformer связан с XR Origin. |
| VR_01 / XRLab / TeleportationFloor | Box Collider и Teleportation Area, Teleport Trigger = On Select Exited. |
| VR_01 / XRLab / TeleportPoints / TeleportPoint_01, 02, 03 / Plate | Collider и Teleportation Anchor. Teleport Anchor Transform указывает на родительскую точку. |
| VR_01 / XRCrystal | Convex Mesh Collider, Rigidbody и XR Grab Interactable. Сокет расположен в XRLab / Generator / CrystalSocket. |
| VR_01 / XRLab / ControlStation / ColorButton | Box Collider, XR Simple Interactable, `XRColorButton.cs`. Select Entered вызывает ChangeColor. |
| VR_01 / XRLab / ControlStation / SpawnButton | Box Collider и XR Simple Interactable. Select Entered вызывает SpawnObject у `XRSimpleSpawner.cs` на SimpleSpawner. |
| VR_01 / XRLab / ControlStation / SimpleSpawner | Spawn Prefab = XRTestCube с XR Grab Interactable. Spawn Point = XRLab / SpawnPoint. |

## 8. Сценарий защиты

Откройте [шпаргалку по защите](DEFENSE.md). Практические упражнения для повторения находятся в [STUDY.md](STUDY.md#повторение-новых-требований).

## 9. Скриншоты редактора

Кадры в `docs/screenshots` относятся к первоначальной версии лаборатории. Новые компоненты и результаты собраны в `Reports/Screenshots` по номерам работ.

Это снимки реального Unity Editor с открытым проектом. Файлы находятся в `D:\CoreEscape\docs\screenshots`.

| Снимок | Что видно |
|---|---|
| [Лаборатория сверху](docs/screenshots/01-laboratory-top.png) | Ортографический вид, перегородки, центральный проход, разметка и шлюз. Потолок скрыт только в Scene View. |
| [Лаборатория в Scene View](docs/screenshots/02-laboratory-scene.png) | Объёмный вид помещений и объект `Laboratory` в редакторе. |
| [Робот отдельно](docs/screenshots/03-enemy-prefab.png) | `Enemy` в Prefab Mode, лицевая панель и детали `ShellDetails`. |
| [Префаб кристалла](docs/screenshots/04-crystal-prefab.png) | Меш `CrystalFacets`, материал и настройки префаба `Crystal`. |
| [Компоненты игрока](docs/screenshots/05-player-inspector.png) | `Player` в Prefab Mode, Rigidbody, Health и Player Controller в Inspector. |
| [Компоненты робота](docs/screenshots/06-enemy-inspector.png) | `Enemy` на уровне и параметры **Enemy AI**. |
| [Навигационная поверхность](docs/screenshots/07-navmesh.png) | Покрытие NavMesh в Scene View и настройки **NavMesh Surface** у `Laboratory`. |
| [Animator двери](docs/screenshots/08-door-animator.png) | Контроллер `Door` и переход **Closed → Opening**. |
| [Система частиц](docs/screenshots/09-particle-system.png) | `CollectEffect` в Prefab Mode и модули **Particle System**. |
| [Папки проекта](docs/screenshots/10-project-folders.png) | Папки `Assets` в окне Project. |
| [XR-сцена](docs/screenshots/11-xr-scene.png) | Лаборатория XR и выбранный **XR Origin** с настройками камеры и контроллеров. |

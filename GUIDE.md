# CORE ESCAPE. Практическое руководство

Руководство для первого знакомства с готовым проектом на Windows. Установленная версия редактора — **Unity 6.6 (6000.6.11f1)**. Папка проекта — `D:\CoreEscape`. Названия кнопок Unity и объектов даны так, как они отображаются в редакторе.

В инструкции **Project → Assets → Scenes → Gameplay** означает, что нужно открыть папки в нижнем окне Project и дважды нажать на ресурс `Gameplay`. **Hierarchy → Laboratory → Floor** означает, что надо раскрыть стрелку слева от `Laboratory` и нажать на дочерний объект `Floor`. Прямое нажатие по объекту показывает его компоненты справа, в Inspector.

## 1. Открытие и запуск

### Обычная игра из EXE

1. Откройте Проводник и введите в адресную строку `D:\CoreEscape\Builds\Desktop`.
2. Дважды нажмите `CoreEscape.exe`. Оставляйте его рядом с папкой `CoreEscape_Data` и остальными файлами сборки.
3. В меню **CORE ESCAPE** нажмите **Играть**. Двигайтесь **WASD**, осматривайтесь мышью. Кристаллы собираются касанием. На экране видно здоровье, счётчик и цель.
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

1. Дважды запустите `D:\CoreEscape\Builds\Desktop\CoreEscape.exe`. В обоих окнах нажмите **Сетевая демонстрация**. Альтернатива — одно окно EXE и Play Mode со сценой `D:\CoreEscape\Assets\Scenes\NetworkDemo.unity`.
2. Оставьте **127.0.0.1** в обоих окнах. В первом нажмите **A · 7777**, во втором — **B · 7778**.
3. Дождитесь строки **Пакеты поступают**. Сфокусируйте первое окно и двигайтесь **WASD**. Во втором окне меняются положение удалённого робота, координаты и счётчик. Переключиться между приложениями можно через **Alt+Tab**.
4. Нажмите **Остановить** в окне B. Примерно через 2,5 секунды окно A покажет **Тайм-аут**. Снова включите B и дождитесь возобновления обмена. Порядок показа объектов и кода указан в [разделе 7](#7-системы-которые-можно-показать).

### XR без VR-шлема

1. В Unity откройте `D:\CoreEscape\Assets\Scenes\XRDemo.unity`. Нажмите **Play**, затем щёлкните по вкладке **Game**. XR Device Simulator в редакторе включается автоматически.
2. Для отдельной сборки откройте PowerShell и выполните команду ниже.

   ```powershell
   & 'D:\CoreEscape\Builds\XR\CoreEscapeXR.exe' -simulate
   ```

3. Кристалл стоит перед вами, гнездо находится правее и дальше. Удерживайте **Space** для правого контроллера и нажмите **G**, сохраняя обе клавиши нажатыми. Кристалл переместится к контроллеру.
4. Продолжая держать **Space** и **G**, один раз нажмите **3**. Теперь **D** двигает руку вправо, **W** — вперёд, **Q/E** — вниз/вверх. Для начальной позиции удобно около секунды удерживать **W+D**, затем поправить положение короткими нажатиями. Если промахнулись, удерживайте захват и подведите кристалл к круглой площадке.
5. У гнезда сначала отпустите **G**, затем **Space**. Кристалл защёлкнется, загорится зелёный индикатор, появится надпись **«Генератор активирован»** и прозвучит сигнал. **V** возвращает виртуальные устройства к исходной позе. **F10** закрывает отдельную XR-сборку.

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
| `D:\CoreEscape\Assets\Scenes` | `MainMenu.unity` — меню, `Gameplay.unity` — лаборатория, `Results.unity` — итоги, `NetworkDemo.unity` — сеть, `XRDemo.unity` — XR. |
| `D:\CoreEscape\Assets\Models` | `CrystalFacets.asset` — геометрия кристалла, `HazardTape.asset` — геометрия жёлто-чёрной ленты, `LaboratoryNavMesh.asset` — запечённая навигация. |
| `D:\CoreEscape\Assets\Prefabs` | Восемь шаблонов. Система частиц лежит прямо в `CollectEffect.prefab`. |
| `D:\CoreEscape\Assets\Materials` | `Wall.mat`, `Floor.mat`, `Metal.mat`, `Equipment.mat`, `Crystal.mat`, `Danger.mat`, `HazardYellow.mat`, `HazardCharcoal.mat` и другие материалы. |
| `D:\CoreEscape\Assets\Scripts` | `Core` — ход попытки, `Player` — управление и здоровье, `Enemy` — робот, `Interactions` — кристаллы, дверь и выход, `UI` — HUD и меню. |
| `D:\CoreEscape\Assets\Scripts\Network` | `NetworkDemo.cs` управляет сценой, `PeerConnection.cs` отправляет и принимает датаграммы UDP. |
| `D:\CoreEscape\Assets\Scripts\XR` и `D:\CoreEscape\Assets\XR` | `XRDemo.cs`, действия управления `CoreEscape XR.inputactions`, параметры OpenXR и действия симулятора в `Simulator`. Компоненты XR Origin, контроллеров и сокета находятся на объектах сцены XRDemo. |
| `D:\CoreEscape\Assets\Animations` | `Door.controller`, `DoorClosed.anim`, `DoorOpen.anim`. |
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
| **Робот отдельно** | В **Project → Assets → Prefabs** дважды нажмите `Enemy.prefab`. В Prefab Mode выберите корень **Enemy**, нажмите **F** и обойдите его **Alt + ЛКМ**. **Body** — корпус, **Head** — голова, **Visor** — красная полоса. В **ShellDetails** находятся **WheelLeft**, **WheelRight**, **HubLeft**, **HubRight**, **Bumper**, **Armor**, **VisorFrame** и три объекта **Vent**. |
| **Кристалл** | Дважды нажмите `D:\CoreEscape\Assets\Prefabs\Crystal.prefab`. Выберите корень. В **Mesh Filter → Mesh** указан `CrystalFacets`, в **Mesh Renderer → Materials** — `Crystal`. При входе в Play Mode на уровне появятся реальные экземпляры под **CrystalSpawner**. |
| **Игрок** | Выберите корневой **Player**. У игрока от первого лица есть физическая капсула и камера **Player → Main Camera**. Включите **Gizmos** у Scene и раскройте **Capsule Collider** в Inspector, чтобы увидеть зелёную форму. Выберите камеру, чтобы увидеть её рамку и компоненты. |
| **Материалы** | Выберите **Laboratory → Floor** и раскройте **Mesh Renderer → Materials**. Нажмите на имя материала, чтобы подсветить его в Project, затем выберите подсвеченный ресурс. В Inspector материала видны шейдер и цвет **Albedo**. Для голубого кристалла выберите `D:\CoreEscape\Assets\Materials\Crystal.mat`. |
| **Освещение** | В корне Gameplay выберите **OverheadLight**. В Inspector раскройте **Light** и посмотрите **Type → Directional**, цвет, интенсивность и тени. **OverheadLight** даёт общий свет сцены. **Laboratory → OverheadFixture** показывает модель светильника с материалом `LightStrip`. |

Стены, пол, перегородки, корпус, голова, бампер, ящики и оборудование собраны из кубов с разными масштабами. Основание робота, колёса и ступицы сделаны из цилиндров. Детали робота сгруппированы под `Enemy` и `ShellDetails`, поэтому при перемещении корня сохраняются относительные позиции. Кристалл — собственный меш `CrystalFacets.asset` с треугольными гранями. Полосы промышленной ленты используют плоский меш `HazardTape.asset` с двумя материалами.

## 5. Все восемь префабов

Для **каждой строки** порядок просмотра один. В **Project → Assets → Prefabs** дважды нажмите файл из таблицы. В Hierarchy появится отдельный корень префаба. Нажмите на корень или деталь, наведите указатель на Scene и нажмите **F**. Для возвращения нажмите стрелку слева от имени префаба над Hierarchy. Для пробного дополнительного экземпляра выйдите из Prefab Mode и перетащите файл из Project в Hierarchy или Scene пробной сцены. Для эксперимента можно открыть **File → New Scene**, выбрать пустую сцену и закрыть её без сохранения. [Редактирование префабов в Unity](https://docs.unity3d.com/6000.6/Documentation/Manual/EditingInPrefabMode.html)

| Файл | Компоненты и способ увидеть объект | Где используется и что будет с дополнительным экземпляром |
|---|---|---|
| `D:\CoreEscape\Assets\Prefabs\Player.prefab` | Корень — **Transform**, **Rigidbody**, **Capsule Collider**, **Health**, **Audio Source**, **Player Controller**. Дочерняя **Main Camera** — **Camera** и **Audio Listener**. При просмотре включите **Gizmos**, чтобы увидеть капсулу и рамку камеры. | **Gameplay → Player**. Для осмотра добавляйте в пробную сцену. В рабочем уровне камера и ссылки настроены на один экземпляр. |
| `D:\CoreEscape\Assets\Prefabs\Crystal.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Sphere Collider** с **Is Trigger**, **Crystal**. Голубой многогранник виден в Scene сразу. | Создаётся **Gameplay → CrystalSpawner** во время игры. Ручной экземпляр показывает модель и триггер. Сбор с начислением очков получает ссылку на игру при создании спавнером. |
| `D:\CoreEscape\Assets\Prefabs\Enemy.prefab` | **Transform**, **Capsule Collider**, **Nav Mesh Agent**, **Enemy AI**, **Audio Source**. Раскройте **ShellDetails** и поверните вид вокруг модели. | **Gameplay → Enemy**. Робот на уровне привязан к **Player** и точкам **PatrolPoints**. Для просмотра модели подойдёт пробный экземпляр вне Play Mode. |
| `D:\CoreEscape\Assets\Prefabs\Door.prefab` | На корне **Animator**, **Door Controller**, **Audio Source**. На **Slab** — **Mesh Filter**, **Mesh Renderer** и **Box Collider**. **Latch** — дочерняя деталь **Slab**. **Indicator** — отдельный объект на корне. | **Gameplay → Door**. Дополнительный экземпляр можно выделить и посмотреть **Slab**. Рабочую дверь уровня открывает **GameManager** через ссылку **Exit Door**. |
| `D:\CoreEscape\Assets\Prefabs\Wall.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Box Collider**. В отдельном префабе это куб, в сцене размеры задают в Transform каждого экземпляра. | Стены и перегородки под **Gameplay → Laboratory**. Пробный куб можно растянуть через **Transform → Scale**. |
| `D:\CoreEscape\Assets\Prefabs\CollectEffect.prefab` | **Transform**, **Particle System**, **Particle System Renderer**. Выберите корень и нажмите **Play** или **Restart** на панели эффекта в Scene для предпросмотра всплеска. | Эффект создаётся из `Crystal` при сборе и исчезает после проигрывания. В пробной сцене можно копировать его для просмотра настроек частиц. |
| `D:\CoreEscape\Assets\Prefabs\RemotePlayer.prefab` | На корне есть **Transform**. Дочерние **Base**, **Body**, **Head**, **Visor**, **RearMarker** содержат геометрию и материалы. Голубой визор отличает удалённого робота. | **NetworkDemo → NetworkRoom → RemotePlayer**. Объект появляется при поступлении пакетов. Пробный экземпляр показывает модель. Скрипт **Network Demo** обновляет Transform экземпляра, назначенного в поле **Remote Player**. |
| `D:\CoreEscape\Assets\Prefabs\XRCrystal.prefab` | **Transform**, **Mesh Filter**, **Mesh Renderer**, **Mesh Collider** с **Convex**, **Rigidbody**, **XR Grab Interactable**. Это уменьшенный многогранник для захвата. | Корневой **XRCrystal** в **XRDemo**. Можно перетащить в пробную сцену и посмотреть компоненты. Генератор проверяет конкретную ссылку **Required Crystal** в **XRDemo**. |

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
| Скорость робота | `D:\CoreEscape\Assets\Prefabs\Enemy.prefab` → корень **Enemy → Enemy AI → Speed** | **4,65 м/с**. При старте значение передаётся в **Nav Mesh Agent**. |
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

1. Откройте `D:\CoreEscape\Assets\Scenes\Gameplay.unity` и выделите **Hierarchy → Player**. В **Inspector → Transform** видны Position, Rotation и Scale. Сравните с локальной позицией **Player → Main Camera**.
2. На **Player** раскройте **Rigidbody**. Раскройте **Constraints**, чтобы показать замороженный поворот по X и Z. Затем откройте **Capsule Collider** и **Edit Collider**. В Scene видна форма, которая сталкивается с проходами и стенами.
3. Выберите **Laboratory → WestDivider**. Откройте его **Box Collider**. В Play Mode подойдите к перегородке, некоторое время держите **W** и покажите, что она останавливает движение.
4. На **Player → Player Controller** нажмите по полю **Script**, чтобы подсветить файл в Project. Двойной щелчок открывает `D:\CoreEscape\Assets\Scripts\Player\PlayerController.cs`. Найдите **Update** для чтения ввода и **FixedUpdate** для движения Rigidbody.
5. Откройте `D:\CoreEscape\Assets\Scripts\Core\Actor.cs`, `D:\CoreEscape\Assets\Scripts\Enemy\EnemyAI.cs` и `D:\CoreEscape\Assets\Scripts\Player\Health.cs`. Покажите `PlayerController : Actor` и `EnemyAI : Actor`, общее свойство `Speed` и метод `Health.TakeDamage`.

### Генерация и процедура вращения кристаллов

1. В Gameplay **до старта** раскройте **Hierarchy → SpawnPoints**. Видны **Spawn01–Spawn10**. Выберите один маркер и нажмите **F**, чтобы увидеть место на полу. На **CrystalSpawner** в Inspector раскройте список **Spawn Points**, а на **GameManager** — поле **Required Crystals**.
2. Нажмите **Play**. При необходимости нажмите кнопку паузы редактора с двумя чертами, чтобы спокойно выбрать **Hierarchy → CrystalSpawner → Crystal(Clone)**. В текущей попытке под спавнером пять экземпляров.
3. Снимите паузу редактора. В Game подойдите к кристаллу и покажите вращение и лёгкое покачивание. При касании модель исчезнет, появится короткий эффект, а счётчик станет **1 / 5**.
4. Откройте `D:\CoreEscape\Assets\Scripts\Interactions\CrystalSpawner.cs` и покажите **Spawn** и **Instantiate**. Затем в `D:\CoreEscape\Assets\Scripts\Interactions\Crystal.cs` укажите **Update** для вращения и **OnTriggerEnter** для сбора.

### NavMesh и поведение робота

1. В Gameplay выберите **Laboratory**. В Inspector разверните **NavMesh Surface**. Покажите, что поверхность использует дочерние объекты и физические коллайдеры. Запечённые данные лежат в `D:\CoreEscape\Assets\Models\LaboratoryNavMesh.asset`. Для просмотра повторное запекание не требуется.
2. Перейдите в Scene, включите **Gizmos**. Откройте меню **Overlays** окна Scene и включите **AI Navigation**. В появившемся оверлее раскройте **Surfaces** и отметьте **Show NavMesh**. Выберите **Laboratory**, если включено **Show Only Selected**. Для верхнего вида временно скройте потолок значком глаза. На полу будет видно цветное покрытие доступных участков.
3. Выберите **Hierarchy → Enemy → Inspector → Nav Mesh Agent**. Посмотрите **Radius**, **Height**, **Stopping Distance** и **Speed**. В **Enemy AI** покажите **Detection Radius** и список патрульных точек. В Edit Mode агент может отображаться выключенным. При запуске `EnemyAI.Start` включает его после регистрации поверхности.
4. В Game покажите, как робот меняет маршрут, когда игрок выходит на открытый участок, и как перегородка закрывает прямую видимость. Выберите позицию заранее. Для демонстрации поражения достаточно двух ударов.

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
4. Откройте **Hierarchy → Enemy → Inspector → Audio Source**. В **Audio Resource / Audio Clip** назначен `Robot.wav`, звук объёмный и повторяется. У **Door → Audio Source** назначен `Door.wav`, а **Player → Main Camera → Audio Listener** принимает звуки сцены.
5. Чтобы послушать звук без прохождения, выберите `.wav` в **Project → Assets → Audio** и нажмите **Play** в области предпросмотра Inspector. В Game дополнительно можно показать щелчок сбора, звук при получении урона и изменение общей громкости на паузе.

### UDP и XR в редакторе

1. Откройте `D:\CoreEscape\Assets\Scenes\NetworkDemo.unity`. Выберите **Hierarchy → NetworkDemo** и раскройте одноимённый компонент. Покажите ссылки **Local Player**, **Remote Player**, **Address** и **Stats**. В **NetworkRoom** видны два объекта-робота. Для просмотра GUI раскройте **Canvas → NetworkPanel → Address**, **ConnectA**, **ConnectB** и **Stats**.
2. Запустите обмен по шагам раздела 1. Затем откройте `D:\CoreEscape\Assets\Scripts\Network\PeerConnection.cs` и покажите **PeerPacket**, **Send** и **Poll**. `PeerPacket` хранит идентификатор игрока и сеанса, номер, XYZ и угол поворота. Коротко покажите `D:\CoreEscape\Assets\Scripts\Network\NetworkDemo.cs`, где принятые значения записываются в Transform удалённого робота.
3. Откройте `D:\CoreEscape\Assets\Scenes\XRDemo.unity`. Выберите **Hierarchy → XR Origin**, покажите компонент **XR Origin** и ссылку на камеру, а также **Input Action Manager** и **Continuous Move Provider**. Раскройте **XR Origin → Camera Offset → Main Camera**, **Left Controller** и **Right Controller**.
4. На одном из контроллеров покажите **Tracked Pose Driver** и **XR Ray Interactor**. У корневого **XRCrystal** в Inspector найдите **XR Grab Interactable** и физические компоненты. У **XRLab → Generator → CrystalSocket** раскройте **XR Socket Interactor**. Корневой **XR Interaction Manager** связывает участников взаимодействия.
5. В **Project → Assets → XR** дважды нажмите `CoreEscape XR.inputactions`. В окне действий покажите карты **Head**, **Left** и **Right** и действия **Position**, **Rotation**, **Select**. Перейдите в Game, запустите сцену и продемонстрируйте захват и установку по разделу 1. Успех виден по надписи и зелёному индикатору в Game.

## 8. Сценарий защиты на 13 минут

До начала откройте Unity на **Gameplay**, подготовьте два окна Desktop для UDP и оставьте XR-сборку доступной. Сочетания **Alt+Tab** переносят между уже открытыми окнами. Подготовленные вкладки Animator и Project сокращают переключения.

| Время | Что открыть и показать | Что сказать и какие пункты закрывает |
|---|---|---|
| 0:00–0:45 | Откройте `D:\CoreEscape\Builds\Desktop\CoreEscape.exe`, покажите главное меню. | «CORE ESCAPE — персональный проект. Цель — собрать пять кристаллов и покинуть лабораторию». **1.1 — выбор проекта**, **3.1 — интерактивный UI**. |
| 0:45–2:30 | Нажмите **Играть**, подойдите к кристаллу, покажите счётчик и паузу. Попробуйте дойти до выхода. Если времени мало, завершите попытку двумя ударами робота и покажите экран итога. | «HUD показывает счёт и HP. В Results отображаются значения завершённой попытки». **3.2 — визуальные показатели**, **3.3 — сцены и передача данных**, **4.1 — частицы при сборе**. |
| 2:30–3:35 | Переключитесь в Unity. В Gameplay включите вид сверху, раскройте **Laboratory → IndustrialMarkings** и выберите **ExitThreshold**. | «Препятствия и детали собраны из примитивов. Их размеры и взаимное расположение можно посмотреть через Transform». **2.1 — Transform, Rigidbody и Collider**, первая часть. |
| 3:35–4:35 | Откройте `Enemy.prefab`, раскройте **ShellDetails**. Покажите **Enemy AI** со скоростью 4,65, обнаружением 14 и уроном 50. | «Параметры персонажа видны в Inspector. Робот строит маршрут, а прямую видимость проверяет через препятствия». **2.3 — переменные и NPC**, первая часть. |
| 4:35–5:45 | Откройте `Crystal.prefab`, затем Gameplay → **SpawnPoints** и **CrystalSpawner**. Покажите **Instantiate** в `CrystalSpawner.cs`. | «Есть десять точек. Спавнер случайно выбирает уникальные позиции и создаёт пять кристаллов из префаба». **1.4 — генерация объектов**, **1.2 — C#-скрипты**. |
| 5:45–7:10 | Выберите **Player**, покажите Rigidbody, Capsule Collider и **Player Controller**. Откройте `Actor.cs` и `Health.cs`. | «Считываю ввод в Update, перемещаю тело в FixedUpdate. Игрок и робот наследуют Actor, здоровье меняется через TakeDamage». **2.1 — Transform, Rigidbody и Collider**, **2.2 — собственный контроллер**, **1.3 — ООП**. |
| 7:10–8:10 | Выберите **Laboratory**, включите **AI Navigation → Surfaces → Show NavMesh**. Выберите **Enemy → Nav Mesh Agent**. | «Цветное покрытие — проходимые области. Агент получает цель от EnemyAI и обходит препятствия». **2.3 — навигация и NPC**. |
| 8:10–9:45 | В Animator покажите **Closed → Opening**, в Animation — ключи **Slab**. Откройте `CollectEffect.prefab`, затем **Enemy → Audio Source**. | «Кристалл вращается из Update, дверь движется по ключам. Эффект создаётся отдельно, а громкость регулируется в меню и паузе». **4.1 — Particle System**, **4.2 — процедурная и ключевая анимация, Animator**, **4.3 — звук и регулировка**. |
| 9:45–11:15 | В двух Desktop-окнах выберите роли A и B. Покажите движение, счётчики и координаты. В `PeerConnection.cs` покажите `PeerPacket`. | «На одном ПК клиенты обмениваются напрямую по UDP. В пакете есть ID, номер и положение, по нему обновляется удалённый объект». **5.1 — PTP**, **5.2 — PTS**, в рабочей трактовке проекта. |
| 11:15–13:00 | В Unity откройте **XRDemo**, укажите **XR Origin**, правый контроллер и **CrystalSocket**. Запустите сцену и установите кристалл с помощью симулятора. | «Лучи и захват работают через XR Interaction Toolkit. Сокет подтверждает установку светом, текстом и звуком. Есть отдельная Windows XR-сборка». **5.3 — XR-сборка и адаптация контроллеров**. |

Пункты в таблице соответствуют всем **16 требованиям** оригинального плана. Проект демонстрирует PTP и PTS как прямой обмен двух клиентов и обработку пользовательского пакета. Официальной расшифровки этих сокращений в плане нет. Для демонстрации использованы отдельные сцены в одном проекте. Проверка с физической гарнитурой остаётся открытой. [PDF методички](docs/План%20работ.pdf) · [Таблица требований](REQUIREMENTS.md) · [Теория и вопросы для защиты](STUDY.md)

## 9. Скриншоты редактора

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

# Соответствие методичкам CORE ESCAPE

[Исходный план](docs/План%20работ.pdf) задаёт общие темы. Подробные указания преподавателя уточняют состав ПР №2, №4 и №5. ПР №1 и №3 зачтены.

| Работа и пункт | Реализация | Как показать |
|---|---|---|
| 1.1 Выбор проекта | CORE ESCAPE, эвакуация из лаборатории через шлюз. | Открыть MainMenu и Gameplay. |
| 1.2 C# в Unity | Компоненты GameManager, PlayerController, EnemyAI и скрипты взаимодействий. | Перейти из Inspector к скрипту Player. |
| 1.3 ООП | PlayerController и EnemyAI наследуют Actor. Health изменяет здоровье через TakeDamage. | Сравнить классы и показать шкалу здоровья. |
| 1.4 Генерация | CrystalSpawner выбирает пять разных точек из десяти. | В Play Mode раскрыть CrystalSpawner. |
| 2.1 Transform, Rigidbody, Collider | PhysicsSphere падает на пол и останавливается на коллайдере. | Выделить сферу и запустить Play. |
| 2.2 Контроллер | Character Controller, WASD и мышь, Space с проверкой isGrounded, Left Shift, две камеры с T, простая модель и защита камеры SphereCast. | Показать оба вида и движение у стены. |
| 2.3 NPC и NavMesh | Laboratory содержит NavMesh Surface, а RunZone — NavMesh Modifier Volume. EnemyAI использует SamplePosition и GetAreaFromName, задаёт скорости 3 и 6 м/с. | Перейти границу зоны, сравнить Speed агента. |
| 3.1 Меню и пауза | MenuUI, GameUI, Canvas, EventSystem, Button и Slider. | Открыть настройки, нажать Esc и продолжить. |
| 3.2 HUD | Gameplay/Canvas/HUD показывает HP и число кристаллов. | Собрать кристалл и получить удар. |
| 3.3 Переходы | GameSession передаёт результат в Results, новая попытка сбрасывает состояние. | Выйти через шлюз, запустить повтор и вернуться в меню. |
| 4.1 Частицы | Crystal создаёт CollectEffect с настроенной Particle System при сборе. | Собрать кристалл. |
| 4.2 Минимум три анимации | Guard.controller содержит Idle, Move и Attack. EnemyAI обновляет Moving и Attack. Кристалл вращается процедурно, дверь открывается по ключам. | Показать Animator у Enemy/Visual, окно Animation и открытие выхода. |
| 4.3 Три звука и динамический эффект | WAV Collect, Door, Hurt и Robot. Мотор пространственный и зацикленный. EnemyAI меняет частоту Audio Low Pass Filter. | Сравнить звук рядом с роботом и за стеной, проверить основные игровые действия. |
| 5.1 Mirror и KCP | Multiplayer_01/NetworkManager содержит NetworkManager, NetworkManagerHUD и KcpTransport. Префаб NetworkPlayer имеет NetworkIdentity, NetworkTransformUnreliable, Rigidbody и Collider. Есть три NetworkStartPosition. | Запустить Host и Client, по очереди передвинуть двух роботов. |
| 5.2 PTS | NetworkPlayerController принимает локальный ввод через isLocalPlayer. Command передаёт состояние движения, бега, земли и вертикальной скорости. Сервер распространяет их через SyncVar. | Прыгнуть и пробежать в обоих окнах, сверить положение в соседнем процессе. |
| 5.3 XR | VR_01, OpenXR, XR Origin, XR Interaction Manager, XR Device Simulator и отдельная Windows-сборка. | Запустить XR с параметром -simulate. |
| 5.3.1 Телепортация | У XR Origin есть Locomotion Mediator и Teleportation Provider. Пол и три точки используют Teleportation Area и Anchor. | Выбрать участок пола и площадку, отпустить G. |
| 5.3.2 Захват | XRCrystal и XRTestCube используют XR Grab Interactable, Rigidbody и Collider. | Захватить и отпустить оба объекта. |
| 5.3.3 Цвет и спавн | XR Simple Interactable вызывает XRColorButton.ChangeColor и XRSimpleSpawner.SpawnObject через Select Entered. | Выбрать обе кнопки и взять созданный куб. |

PTS используется в значении пакета состояния из подробной методички ПР №5. Сетевой обмен идёт через Host/Client. Дополнительные параметры и пути объектов приведены в [GUIDE.md](GUIDE.md#компоненты-обновлённых-практических-работ), сценарий защиты — в [DEFENSE.md](DEFENSE.md).

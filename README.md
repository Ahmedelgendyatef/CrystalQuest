# Crystal Quest

## Play the Game

Play Crystal Quest online / download the playable Windows build:

[Play Crystal Quest on itch.io](https://ahmedatefelgendy.itch.io/crystal-questt)

## About the Game

Crystal Quest is a 2D game developed using Unity.

## Screenshots

Game screenshots are available in the repository.









# Crystal Quest — لعبة بلاتفورمر ثنائية الأبعاد (Unity 2022.3)

لعبة 2D Platformer: اجمع العملات والجواهر، دوس على السلايم والنحل، تفادى الأشواك والمناشير ونار الأعداء، ووصل لعلم النهاية. مستويين: **Green Hills** (نهار) و **Night Cave** (كهف ليلي بإضاءة مشاعل).

- مكان المشروع: `D:\UnityProjects\CrystalQuest` (على درايف D عشان C ممتلئ)
- نسخة Windows جاهزة للتشغيل: `D:\UnityProjects\CrystalQuestBuild\CrystalQuest.exe`
- كل المشاهد والبريفات والأنيميشن اتبنت برمجياً من سكربت `Assets/Scripts/Editor/ProjectBuilder.cs`
  (قائمة **Crystal Quest > Build Whole Project** تعيد بناء المشروع كله في أي وقت)

## التشغيل
1. افتح Unity Hub > Add > حدد فولدر `D:\UnityProjects\CrystalQuest` > Open.
2. افتح مشهد `Assets/_Scenes/MainMenu` واضغط Play (ترتيب Build Settings جاهز: MainMenu ← Level 1 ← Level 2).
3. التحكم: **A/D أو الأسهم** للحركة، **Space** للنط، **ESC** للإيقاف المؤقت.

## خريطة الفولدرات (نفس تقسيمة مشروع 2B_Shooter)
```
Assets/
  _Scenes/          MainMenu, Level 1, Level 2
  Art/
    Animations/     كليبات وكونترولرات اللاعب والأعداء والعلم
    Enemies/        سبرايتات الأعداء (Kenney)
    Environment/    Tiles + TileAssets + Backgrounds + Decorations
    Icons/  Player/  Projectiles/
    Spritesheets/   شيت الشخصيات الأصلي (اتقطع برمجياً من ملف XML)
    UI Elements/    أزرار Kenney UI Pack + خط Kenney Pixel
  Audio/            Music (لوبين أصليين) + SFX + UI (click / win / lose jingles)
  ImportedCustomAssets/Kenney/   ملفات zip والرخصة الأصلية للمصدر
  Prefabs/
    Camera/  Effects/  Enemies/Individuals/Chasers + Stationary + Spawners/
    Environment/  Input/  Management/  Player/  Projectiles/  UI/UIPages + Utilities/
  Resources/
  Scripts/          Managers / Player / Enemies / Collectibles / Environment / UI / Editor
  TextMesh Pro/     TMP Essential Resources
  Settings/         إعدادات URP وRenderer2D (2D Lights)
```

## إثبات بنود المشروع (للعرض أمام اللجنة)
| البند | فين في المشروع |
|---|---|
| تعدد المراحل | مشهدان مختلفان: نهار بسلايم وحلزون ونحلة، وكهف ليلي بأعداء نار وبرميل نار/مناشير ومنصات متحركة رأسية وأفقية |
| Main Menu / Pause / Win / Lose | MainMenu (Start/Quit/HowTo)، زر ESC والزر على الشاشة للإيقاف، شاشتا LEVEL COMPLETE و GAME OVER |
| الأصول والتنظيم | باك Kenney واحد متماسك (New Platformer Pack) + UI Pack + خط Kenney Pixel، مرتبة في الفولدرات فوق، مع Sorting Layers: Background/Ground/Entities/Effects |
| Sprites & Slicing | `spritesheet-characters-default.png` اتقطع إلى 45 سبرايت من ملف XML المرفق (انظر `AssetFinder.SliceCharactersSpritesheet`)، وتلك القديمة (Tile Assets) |
| Prefabs & Instantiation | 23 بريفاب: Player, Slime, Snail, Bee, Barnacle, Saw, Coin, Gem, Heart, Spring, MovingPlatform, GoalFlag, Spikes, BarnacleBolt, تأثيرات. و `PrefabSpawner` و `ShooterEnemy` و `Collectible` بتنشيء بريفابات برمجياً بـ Instantiate |
| فيزياء 2D | Rigidbody2D + Capsule/Box/CircleCollider2D + Triggers (عملات، أخطار، علم) + TilemapCollider2D، طبقات Ground/Player/Enemy/Interactable |
| سلوكيات | `PlayerController` (coyote time + jump buffer)، `EnemyPatrol`, `FlyingEnemy`, `ShooterEnemy`, `MovingPlatform`, `Spring`, `Hazard`, `GoalFlag` |
| أنيميشن | AnimatorControllers بحالات Idle/Run/Jump/Fall/Hurt للاعب، Walk/Dead للأعداء، Attack للمطلق النار، Wave للعلم |
| صوت | موسيقى خلفية Loop لكل مستوى + 10 SFX من الباك + jingles للفوز/الخسارة، عبر `AudioManager` مركزي |
| إضاءة 2D | Global Light نهار/ليل + Point Lights للمشاعل وشخصية اللاعب في الكهف (URP 2D Renderer) |
| جزيئات | Coin/Gem/Heal/Death/Impact bursts + احتفال الفوز + Fireflies محيطة في الكهف، Order Effects |
| Scene Management | `GameManager` بينقل بين MainMenu وLevels وبيرستارت، وحالة العملات/القلوب في `UIManager` |

## إعادة البناء من الصفر (اختياري)
قائمة **Crystal Quest > Build Whole Project** في المحرر تعيد توليد البريفابات والمشاهد
والتقطيع والخط من ملفات `Assets/Scripts/Editor/`. لا تحذف فولدر `Assets/Scripts/Editor`.

## بناء نسخة اللاعب (itch.io)
1. File > Build Settings > Windows (المشاهد مضبوطة بالترتيب) > Build.  
   النسخة الحالية مبنية وجاهزة: `D:\UnityProjects\CrystalQuestBuild\CrystalQuest.exe` (+ فولدر Data).
2. على itch.io: أنشئ مشروعاً، ارفع zip مضغوط فيه محتويات فولدر البناء، أضف صور لعب واضحة من المشهدين والقائمة.
3. للتسليم: اضغط المشروع كاملاً في zip **بدون** فولدرات `Library`, `Temp`, `Logs`, `UserSettings` وملفات `*.csproj/*.sln` (حجم المشروع النظيف ~20MB). أضف البيلد كفولدر منفصل داخل الـ zip الرئيسي.

## تحذيرات
- درايف C شبه ممتلئ (<1GB حرة): شغّل Unity من D وأغلق المحررات الأخرى قبل أي Build، وإلا قد تظهر أخطاء ذاكرة (CoreCLR / paging file).
- الرخصة: كل أصول Kenney مرخصة CC0 (The works may be used freely, also commercially). ملفات الـ zip الأصلية محفوظة في `Assets/ImportedCustomAssets/Kenney/`. موسيقى الخلفية أصلية مولّدة خصيصاً لهذا المشروع وتعمل Loop بسلاسة.

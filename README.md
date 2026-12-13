# Catcher Man

**ステージ上のアイテムを「掴む・投げる・振る・置く」ことで敵や仕掛けを攻略する、2Dキャラクターと3Dステージを組み合わせた横スクロールアクションゲームです。**

取得したアイテムを武器として消費するか、足場や仕掛けに利用するかを選ぶことが遊びの中心です。

> **開発中の作品です。** この説明は公開リポジトリの2026年11月10日までの実装を確認して更新しています。タイトル画面とステージ1の制作が進んでいますが、完成版ではありません。記載した機能はコードと設定を確認したもので、全ルートの通しプレイを保証するものではありません。

## 制作概要

| 項目 | 内容 |
| --- | --- |
| ジャンル | 横スクロールアクション |
| プレイ人数 | 1人 |
| 制作形態 | 個人制作 |
| 主な制作範囲 | 企画、C#によるゲームロジック、ギミック・UIの実装、ステージ構成 |
| 制作期間 | 2026年8月〜開発継続中 |
| 開発環境 | Unity 6000.0.73f1 / C# |
| 使用技術 | Universal Render Pipeline、Input System、Cinemachine、Timeline、ScriptableObject、3D物理演算 |
| 入力 | キーボード・マウス／ゲームパッド向けの設定 |

グラフィックやエフェクトには外部アセットも使用しています。

## ゲームの特徴

### アイテムを使い分けるアクション

- **掴む**：取得したアイテムを4枠のスロットで管理し、同種のアイテムは個数をまとめます。
- **投げる**：選択中のアイテムを投げ、敵への攻撃や仕掛けの操作に利用します。
- **振る**：装備したアイテムを振って攻撃します。一部のアイテムには専用アクションがあります。
- **置く**：所持アイテムをステージ上に配置します。
- **探す**：周囲の取得可能なアイテムを強調表示します。

ステージには、はしご、ボタン連動の扉、エレベーター、歯車、ベルトコンベアなどを実装しています。戦闘とステージ攻略の双方でアイテムを活用します。

### タイトルからボス戦までの進行

タイトル画面では決定入力後に色収差・画面のゆがみ・白フェードを使ってプレイシーンへ遷移します。遷移後は説明画像を表示してゲーム内時間と操作を一時停止し、もう一度決定するとプレイを開始します。

ボスエリアではプレイヤーを演出位置まで自動歩行させ、Timelineによる登場演出が終わると操作と戦闘を開始します。ボスは近接攻撃と射撃を切り替え、条件に応じて特殊攻撃を行います。プレイヤーのHPが0になると暗転して「リトライ／タイトルに戻る」を表示します。ボス撃破後には結果表示の処理も用意しています。

## 操作方法

以下は[PlayerAction.inputactions](Catcher_Man/Assets/InputSystem/PlayerAction.inputactions)に登録された主な入力です。ゲームパッドの表示はSwitch Proコントローラー向けの設定です。

| 操作 | キーボード・マウス | ゲームパッド向け設定 |
| --- | --- | --- |
| 左右移動 | A / D | 左スティック左右 |
| ジャンプ | Space | B／左スティック上 |
| はしごを登る | はしごに触れてSpaceを押し続ける | はしごに触れてジャンプ入力を維持 |
| しゃがむ | 左Shiftを押し続ける | Y |
| アイテムを掴む | E | A |
| アイテムを探す | Qを押し続ける | 右スティック押し込み |
| アイテムを置く | マウス右ボタン | ZR |
| スロット切り替え | Tab | R |
| アイテムを投げる | F | L |
| アイテムを振る／専用アクション | X | X |
| タイトル・説明画像の決定 | Enter | A |
| ゲームオーバーの選択／決定 | ← / →、Enter | 左スティック、A |

ゲームパッドは機種・接続方式によって入力の認識が異なる場合があります。

## 技術詳細

関連資料：[Catcher Man 技術詳細スライド](https://docs.google.com/presentation/d/1jB8qVymoL5H8Ipt102nIsDsVuz-cZoVqYMy0-uOD3ok/edit?slide=id.h183f734dd215fbb0_3_175#slide=id.h183f734dd215fbb0_3_175)

### アイテム情報とシーン上の実体を分けて管理

[ItemDataBase.cs](Catcher_Man/Assets/Scripts/ItemDataBase.cs)はScriptableObjectで、アイテムのID・種類・アイコン・Prefab・攻撃値・投擲速度・装備時の大きさやCollider設定などを保持します。所持スロットはアイテムIDと個数を管理し、装備・投擲・設置時に対応するPrefabを生成します。これにより、所持情報とシーン上の物理オブジェクトを分けて扱います。

**関連コード：** [ActionController.cs](Catcher_Man/Assets/Scripts/ActionController.cs) / [SlotController.cs](Catcher_Man/Assets/Scripts/SlotController.cs) / [ItemGimmick.cs](Catcher_Man/Assets/Scripts/ItemGimmick.cs)

### 移動入力・接触判定・見た目の分離

[MoveController.cs](Catcher_Man/Assets/Scripts/MoveController.cs)はInput Systemから入力を受け取り、`FixedUpdate()`でRigidbodyの速度とジャンプを更新します。足元の[GroundCollisionArea.cs](Catcher_Man/Assets/Scripts/GroundCollisionArea.cs)による接触と本体Colliderの衝突情報を組み合わせて接地を判定します。はしごはプレイヤー本体との重なりを確認し、コンベアでは接触中の[ConveyorBelt.cs](Catcher_Man/Assets/Scripts/ConveyorBelt.cs)の速度と入力倍率を移動速度へ反映します。空中で壁に接触した場合は、壁へ押し込む方向の速度だけを止めます。

しゃがみ時は足元の高さを保って本体Colliderを縮め、立ち上がり時には頭上の空間を調べます。見た目の切り替えは[PlayerSpriteController.cs](Catcher_Man/Assets/Scripts/PlayerSpriteController.cs)に分けています。

### 状態と接触情報を使ったボス・ギミック制御

[BossController.cs](Catcher_Man/Assets/Scripts/BossController.cs)は移動・近接・射撃・特殊攻撃などの状態を管理します。[BossPassedWall.cs](Catcher_Man/Assets/Scripts/BossPassedWall.cs)がプレイヤーの自動歩行、ボス登場のTimeline、演出前後の操作・当たり判定の切り替えを担当します。通常BGMは演出中に止め、演出終了後にボス戦BGMへ切り替えます。

ボタン連動の扉は動作モードを設定で切り替えられます。歯車の設置判定では複数の接触相手を管理し、一つが離れただけでは状態を解除しないようにしています。

**関連コード：** [BossBgmController.cs](Catcher_Man/Assets/Scripts/BossBgmController.cs) / [ButtonDrivenDoor.cs](Catcher_Man/Assets/Scripts/ButtonDrivenDoor.cs) / [GearSet.cs](Catcher_Man/Assets/Scripts/GearSet.cs)

## 現在の開発状況

公開コードには、基本移動・ジャンプ・しゃがみ・はしご移動、アイテムの取得／ストック／装備／投擲／設置、通常敵とボスの行動、ステージギミック、タイトル遷移、ボス登場演出、ゲームオーバー・結果表示、足音やBGMの切り替えが含まれます。

引き続き、アイテムの取得・設置・攻撃時の当たり判定、コンベアとプレイヤーの物理挙動、ステージの配置・演出・難易度、各要素を組み合わせた通しプレイを調整しています。

## プロジェクトの開き方

1. このリポジトリを取得します。
2. Unity Hubでリポジトリ内の **`Catcher_Man`フォルダー** をプロジェクトとして追加します。
3. Unity **6000.0.73f1** で開き、パッケージの読み込みを待ちます。
4. [タイトルシーン](Catcher_Man/Assets/Scenes/Title.unity)を開いてPlayします。プレイシーンを直接確認する場合は[ProtoType.unity](Catcher_Man/Assets/Scenes/ProtoType.unity)を開きます。

Build Settingsにはタイトルシーンとプレイシーンが登録されています。初回のインポートには時間がかかる場合があります。

## コードを見る際の入口

| 確認したい内容 | ファイル |
| --- | --- |
| アイテムの取得・使用 | [ActionController.cs](Catcher_Man/Assets/Scripts/ActionController.cs) / [ItemGimmick.cs](Catcher_Man/Assets/Scripts/ItemGimmick.cs) |
| アイテムのデータ定義とスロット | [ItemDataBase.cs](Catcher_Man/Assets/Scripts/ItemDataBase.cs) / [SlotController.cs](Catcher_Man/Assets/Scripts/SlotController.cs) |
| プレイヤーの移動・接地・ジャンプ | [MoveController.cs](Catcher_Man/Assets/Scripts/MoveController.cs) / [GroundCollisionArea.cs](Catcher_Man/Assets/Scripts/GroundCollisionArea.cs) |
| タイトルからゲーム開始まで | [TitleTransitionController.cs](Catcher_Man/Assets/Scripts/TitleTransitionController.cs) |
| ボスの行動・登場演出 | [BossController.cs](Catcher_Man/Assets/Scripts/BossController.cs) / [BossPassedWall.cs](Catcher_Man/Assets/Scripts/BossPassedWall.cs) |
| ゲームオーバーと結果表示 | [GameOverController.cs](Catcher_Man/Assets/Scripts/GameOverController.cs) / [VictoryResultUI.cs](Catcher_Man/Assets/Scripts/VictoryResultUI.cs) |
| ボタンと扉の連動 | [ButtonPressGimmick.cs](Catcher_Man/Assets/Scripts/ButtonPressGimmick.cs) / [ButtonDrivenDoor.cs](Catcher_Man/Assets/Scripts/ButtonDrivenDoor.cs) |
| 足音とエリアによる音の切り替え | [PlayerMovementAudio.cs](Catcher_Man/Assets/Scripts/PlayerMovementAudio.cs) / [FootStepChangeArea.cs](Catcher_Man/Assets/Scripts/FootStepChangeArea.cs) |

## 素材について

外部アセットの権利は各制作者に帰属します。掲載されている素材の利用条件は、それぞれの配布元・ライセンスに従ってください。

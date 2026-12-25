# D=Running

Unityで制作中の2Dアクションゲームです。ランモードと円軌道上を移動するシューティングモードを交互にプレイし、スコアと倍率を稼ぎます。

## 開発環境・起動方法

- Unity 6（6000.2.10f1）
- C# / Universal Render Pipeline（URP）

1. このリポジトリをクローンします。
2. Unity Hubでプロジェクトのルートフォルダを開きます。
3. `Assets/Scenes/TitleScene.unity` を開き、Unity EditorのPlayボタンを押します。

初回起動時はUnityがキャッシュやパッケージを生成します。

## 操作方法

| 操作 | ランモード | シューティングモード |
| --- | --- | --- |
| 左右入力（矢印キー・A/D） | 左右移動 | 円軌道上の移動 |
| Space | ジャンプ（二段ジャンプまで） | 内側・外側の円軌道を切り替え |
| 左Shift | 斬撃 | — |

## 実装済み（コード確認済み）

- ランモード：移動、二段ジャンプ、斬撃、障害物・雲の生成と移動、バブル破壊による加点。
- シューティングモード：円軌道上の移動と軌道の切り替え、ガスブレードの生成・伸縮、月光の生成・取得による倍率加算。
- 共通：HP管理、ダメージ処理、残り時間の表示、モード間の遷移、HP・スコア・倍率の引き継ぎ。
- タイトル画面：ゲーム開始、ゲームオーバー時に最終スコアを表示（基礎スコア × 倍率）。

## 未実装・未確認

現在は開発途中のプロトタイプです。

- BGM・効果音、設定画面、ハイスコアの永続保存は、現時点のスクリプトに実装を確認できていません。
- ゲームバランス調整、全シーンの動作確認、配布用ビルドの検証は未確認です。

※ 実装状況はソースコードおよびシーン設定から整理したもので、実際のプレイテスト結果を保証するものではありません。

## 特に見てほしいスクリプト

C#スクリプトは [Assets/scripts/](Assets/scripts/) にあります。

| スクリプト | 内容 |
| --- | --- |
| [PlayerMove.cs](Assets/scripts/PlayerMove.cs) | ランモードの移動・二段ジャンプ |
| [PlayerAtack.cs](Assets/scripts/PlayerAtack.cs) | 斬撃の入力・発動 |
| [RunData.cs](Assets/scripts/RunData.cs) | シーン間で共有するHP・スコア・倍率 |
| [PlayerHP.cs](Assets/scripts/PlayerHP.cs) | ダメージ・HP表示・ゲームオーバー |
| [RunModeTimer.cs](Assets/scripts/RunModeTimer.cs) | ランモードからシューティングモードへの遷移 |
| [CircleMovements.cs](Assets/scripts/Shooting/CircleMovements.cs) | 円軌道上の移動・内外の切り替え |
| [GasBlade.cs](Assets/scripts/Shooting/GasBlade.cs) / [GasBladeSpawner.cs](Assets/scripts/Shooting/GasBladeSpawner.cs) | ガスブレードの移動・生成 |
| [MoonLightSpawner.cs](Assets/scripts/Shooting/MoonLightSpawner.cs) / [MoonLightScore.cs](Assets/scripts/Shooting/MoonLightScore.cs) | 月光の生成・取得と倍率加算 |
| [ShootingModeTimer.cs](Assets/scripts/Shooting/ShootingModeTimer.cs) | シューティングモードからランモードへの遷移 |
| [TitleManager.cs](Assets/scripts/Title/TitleManager.cs) / [ResultDisplay.cs](Assets/scripts/Title/ResultDisplay.cs) | ゲーム開始・結果表示 |

## プロジェクト構成

- `Assets/` — シーン、スクリプト、画像、アニメーション、Prefabなど
- `Packages/` — Unityパッケージの依存関係
- `ProjectSettings/` — Unityプロジェクト設定

`Library/`、`Logs/`、`obj/`、実行ファイルなどの生成物はGit管理の対象外です。

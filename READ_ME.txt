# Naninovel ItemSprite Addon

Naninovel導入済みのUnityプロジェクトに追加して使う、Sprite表示拡張サンプルです。

## 概要
シナリオからコマンドを呼び出すことで、
任意のSpriteを画面上に表示できます。

@itemSprite path:Naninovel/MiniSprite/teddyBear w:300 h:300

## 前提環境
- Unity 6
- Naninovel 導入済み
- TextMeshPro 導入済み

## 導入手順

1. Naninovelをプロジェクトに導入
2. 本リポジトリの `Assets` をプロジェクトにコピー
3. `Project Settings > Naninovel > UI` を開く
4. `ItemOverlayUI` が登録されていることを確認

## 動作確認

`Assets/Scenario/ItemSpriteTest.nani` を再生

## 特徴

- Naninovelの標準機能では難しい「任意タイミングのSprite表示」を実装
- コマンドベースで制御可能
- UIレイヤー上で表示されるため、演出に組み込みやすい

## 注意

- Naninovel本体は含まれていません
- 各自でAsset Storeから導入してください
- 同梱素材のみ利用可能です

## ライセンス

本リポジトリ内のコードは自由に利用可能です。
# VR_interactive

Meta Quest 3で動作する，分岐型の360度VR動画教材です．学習者は映像を見て状況を判断し，手で選択肢に触れて次の場面へ進みます．アプリは選択した項目，遷移先，選択までの時間を記録します．

## 共同研究用の配布版

このリポジトリは，torigoe-lab が開発した `VR_interactive` の2026年12月21日時点の構成を基にしています．開発用の履歴から独立して，Unityプロジェクトと配布用の教材動画を管理します．

**初めて復元する方へ**　リポジトリ直下の `Videos/` に，人物の映り込みを確認し，必要箇所にモザイク処理を施した配布用MP4を置きます．動画の実体は [Git LFS](https://git-lfs.com/) で管理します．動画はAPKには含まれません．クローン後，以下の手順でQuest側にも手動でコピーします．

- [Git LFSを設定](https://docs.github.com/en/repositories/working-with-files/managing-large-files/configuring-git-large-file-storage)した環境でクローンします．動画が小さなテキストファイルとして取得された場合は，クローン先の直下で `git lfs install --local`，続けて `git lfs pull` を実行します．
- `git lfs ls-files -s` で10本を確認します．同じ動画を複数のノードが参照するため，12ノードで10本です．ファイル名は下表とシーンのInspectorを照合してください．
- 取得した動画の利用と再配布は共同研究で合意した範囲に限定してください．元映像，編集素材，実験ログは登録しません．

| 教材動画（Videos/ 直下） | 参照するノードID |
|---|---|
| `オープニング_190度_injected.mp4` | `start` |
| `ボート操縦_190度_injected.mp4` | `case1` |
| `溺水_190度_injected.mp4` | `case1_drop`，`case1_end_bad`，`case2_end_bad` |
| `ただよい2_190度_injected.mp4` | `case1_continue` |
| `ボート復帰2_190度_injected.mp4` | `case1_return` |
| `帰還成功2_190度_injected.mp4` | `case1_survive` |
| `ビーチバレー_190度_injected.mp4` | `case2` |
| `ビーチボールただよい_190度_injected.mp4` | `case2_next` |
| `泳ぎ（外）_190度_injected.mp4` | `case2_swim` |
| `ビーチバレー復帰（？）_190度_injected.mp4` | `case2_survive` |

`Videos/` 内のMP4だけを端末にコピーします．Unityの `Assets/` に移す必要はありません．

## 復元して起動する

2026年12月21日，開発者が元の開発用リポジトリをWindows PC上の別フォルダにクローンしたプロジェクトからAPKをビルドし，Meta Quest 3へのインストール，起動，実機での動作を確認しました．[検証記録](#検証記録)にビルド条件と確認範囲をまとめています．

1. GitHubから本リポジトリをクローンします．Unity Hubの **Projects → Add → Add project from disk** で，`Assets`，`Packages`，`ProjectSettings` が並ぶフォルダを選びます．
2. **Unity 6.3 LTS（6000.3.5f2）** で開き，パッケージの復元とアセットのインポートが完了するまで待ちます．Android Build Support，Android SDK & NDK Tools，OpenJDKを使用します．
3. [SampleScene](Assets/Scenes/SampleScene.unity) を開きます．初回に `Untitled` が表示された場合も，Projectウィンドウからこのシーンを選びます．
4. **File → Build Profiles → Platforms → Meta Quest** を選び，`Active` の表示と，Scene Listの先頭で `Scenes/SampleScene` が有効になっていることを確認します．
5. Quest 3を開発用PCに接続し，**Build And Run** を実行します．APKだけを出力する場合は **Build** を使います．既存の端末を使う場合は，インストール前に必要な動画と記録を退避します．
6. 初回起動で開始画面を確認し，アプリを終了します．下記の手順で動画を配置してから再度起動します．同じアプリ用の動画が既にある場合は，ファイル名と教材の版を照合します．

### 教材動画を配置する

1. Hierarchyの `PanoVideo` を選択し，Inspectorの **Pano Branch Controller → Video Nodes** を展開します．
2. 再生する各ノードの `fileName` と，実際の動画ファイル名を拡張子まで一致させます．ノードIDと動画ファイル名は別の項目です．
3. Quest側の `Application.persistentDataPath` 直下に `Videos` フォルダを用意し，動画をコピーします．

検証したAPKのパッケージ名と，AndroidのユーザーIDが0の場合の配置例を示します．端末側で実際に使われる `Application.persistentDataPath` を優先してください．

```text
/storage/emulated/0/Android/data/com.UnityTechnologies.com.unity.template.urpblank_vrinteractive/files/Videos/
```

動画の読み込み先は実行時に設定します．Inspectorの **Video Clip** が `None` でも，動画をUnityに取り込む必要はありません．日本語ファイル名を含む動画では，実機で確認した `videoPlayer.url = "file://" + path` を使用しています．

## 教材の操作と分岐

開始画面で性別を選び，テンキーで年齢（1～120の整数）を入力して **Start** を押します．選択肢が出たら指でボタンに触れます．終了案内の **Back** で開始画面に戻ります．

| シーン上の設定 | 検証時の内容 |
|---|---|
| 開始ノード | `start` |
| 動画ノード | 全12件．`start` が1件，`case1` 系が6件，`case2` 系が5件 |
| 再生と分岐 | [PanoBranchController.cs](Assets/PanoBranchController.cs) が `PanoVideo` 上の `Video Player` とUIを制御 |
| 選択履歴 | [BranchSelectionLogger.cs](Assets/BranchSelectionLogger.cs) が選択記録を蓄積し，CSVに出力 |
| 映像 | `Video Player` → `RT_Pano` → `M_SkyboxPano`（Skybox/Panoramic） |
| 入力 | Meta XR SDK，`[BuildingBlock] Camera Rig`，`OVRInteractionComprehensive`，Poke Interaction |
| UI | シーン直下のWorld Space Canvas 12個．イベント用カメラは `CenterEyeAnchor` のCamera |
| トラッキング | `Floor Level`，`Controllers And Hands`，`OpenXR Hand Skeleton` |
| XR | Meta Quest用のAndroid設定で `Initialize XR on Startup`，`OpenXR`，`Meta XR feature group` を有効化 |

### 教材を編集する

`PanoVideo` の **Video Nodes** で，ノードごとに一意の `nodeId` と `fileName` を設定します．開始位置にはInspectorの **Opening Node Id** を使います．動画の終了時の処理は `EndAction` で指定します．

| EndAction | 動画終了後の動作 | 確認する設定 |
|---|---|---|
| `ShowChoices` | 質問文と最大3個の選択肢を表示 | `nextAId`，`nextBId`，`nextCId`．遷移先が空欄の選択肢は非表示 |
| `AutoTransition` | 指定時間の経過後に次の動画を再生 | `autoNextNodeId` と `autoTransitionDelay`（秒） |
| `ShowBack` | 終了案内とBackボタンを表示 | `backGuideText` |
| `None` | 追加のUI表示や自動遷移を行わない | その場面で停止する意図を確認 |

分岐を変更したら，遷移先のIDが登録済みであるか，対応する動画が端末にあるかを確認します．各分岐先の正本はシーンに保存したInspectorの値です．

## 記録の回収と解釈

保存場所はすべて `Application.persistentDataPath` からの相対パスです．

| 用途 | 保存先 |
|---|---|
| 教材動画 | `Videos/` |
| 選択履歴のCSV | `branch_selection_log_yyyyMMdd_HHmmss.csv`（動画フォルダの1階層上） |
| 実機の動作ログ | `Videos/app_log.txt`（追記） |

```csv
timestamp,gender,age,currentState,selectedChoice,nextState,reactionTime
```

- **日時と利用者情報**　`timestamp` は端末の選択日時，`gender` と `age` は入力値です．
- **選択経路**　`currentState` から `nextState` への遷移を記録します．`selectedChoice` はA・B・Cの識別子です．選択肢の文言を復元できるよう，測定時のシーンと教材の版を控えてください．
- **反応時間**　選択肢の表示処理から選択処理までの `Time.time` の差を秒単位で記録します．小数点以下3桁は保存形式です．表示遅延と入力遅延を含む実測精度は未評価です．

**複数の利用者で使う場合**　現行仕様では選択をメモリ上に蓄積し，`OnApplicationQuit()` でCSVにまとめて保存します．Back操作では保存やログの初期化を行わず，性別と年齢も残ります．参加者ID・セッションIDの列はありません．強制終了時には未保存の記録を失う可能性があります．一人ずつ記録を分ける場合は，交代前にアプリを終了してCSVの生成と内容を確認し，再起動してください．

処理前の教材動画，利用者のCSV，実機ログ，APK，署名鍵はリポジトリの外で管理します．特に，Questの `Videos/` に追記される `app_log.txt` をPCの配布用フォルダに混ぜないでください．

## 検証記録

以下は元の開発用プロジェクトの記録です．今回の配布用MP4全10本と新しいリポジトリの組み合わせについては，別途，確認日，コミットID，動画の版，確認した分岐と結果を記録してください．

| 項目 | 2026年12月21日の復元テスト |
|---|---|
| 条件 | 同一開発PC上の別フォルダにクローン．Unity 6.3 LTS（6000.3.5f2），Meta Quest，SampleScene |
| 操作 | Build And RunでMeta Quest 3へインストールして起動 |
| Unity Console | `Succeeded`，11,963 ms（11.963秒）．ビルド完了時の表示はエラー0件，警告0件 |
| APK | `test.apk`，85,381,850バイト（81.43 MiB）．ARM64，IL2CPP |
| アプリ識別情報 | `com.UnityTechnologies.com.unity.template.urpblank_vrinteractive`，versionName `0.1.0`，versionCode `1` |
| 実機確認 | 開発者がQuest 3上で正常動作を確認 |

クローンしたプロジェクトを使い，同じ開発環境でビルドから実機起動まで再現できました．ビルド時間は今回の1回の記録です．別PCからの復元，全分岐の網羅試験，CSVの欠損率や反応時間の精度評価は今回の確認範囲に含めていません．

<details>
<summary>検証APKの照合情報と，復元中に観察した警告</summary>

検証に使用したAPKのSHA-256です．同じファイルかどうかの照合に使います．

```text
639bc17a92ab21ded7e7777b74d27f36469b896c84d8af8054887e1ff71ce140
```

復元中に `OpenXR Package Settings.asset` の更新時刻に関する `Import Error Code:(4)` が複数回表示されました．Meta Questへの切り替え後と，今回のビルド完了時のConsoleでは確認されていません．再発条件は未特定です．

クローン側のGitHub Desktopには設定ファイル5件が変更として表示され，各ファイルの差分欄は `No content changes found` でした．この表示だけでは，ビルド時の全ファイルとコミットの完全な一致は判定できません．

</details>

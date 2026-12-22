using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class PanoBranchController : MonoBehaviour
{
    // =========================================================
    // 動画終了後の動作
    // =========================================================
    // ShowChoices:
    //   A/B/Cの選択肢を表示する
    //
    // AutoTransition:
    //   選択肢を表示せず、指定された次ノードへ自動遷移する
    //
    // ShowBack:
    //   戻るボタンを表示する
    //
    // None:
    //   動画終了後に何も表示・遷移しない
    public enum EndAction
    {
        ShowChoices,
        AutoTransition,
        ShowBack,
        None
    }

    // =========================================================
    // 1本の動画と、その後の遷移情報
    // =========================================================
    [Serializable]
    public class VideoNode
    {
        [Header("Basic Settings")]

        // ノードの識別名
        // 他のノードのnextAIdなどから、この名前を指定する
        public string nodeId;

        // QuestのpersistentDataPath/Videos内に置く動画ファイル名
        public string fileName;

        [Header("After Video Ends")]

        // 動画終了後に何を行うか
        public EndAction endAction = EndAction.ShowChoices;

        [Header("Choice Screen")]

        // 選択肢を表示するとき、画面上部などに表示する説明文・質問文
        // End ActionがShowChoicesのときに使用する
        [TextArea(2, 5)]
        public string choiceGuideText;

        // 各ボタン上に表示する文言
        public string choiceALabel = "A";
        public string choiceBLabel = "B";
        public string choiceCLabel = "C";

        // 各ボタンを押したときの遷移先ノードID
        // 空欄にした選択肢のCanvasは表示されない
        public string nextAId;
        public string nextBId;
        public string nextCId;

        [Header("Back Screen")]

        [TextArea(2, 5)]
        public string backGuideText;

        [Header("Automatic Transition")]

        // End ActionがAutoTransitionのときの遷移先
        public string autoNextNodeId;

        // 動画終了後、自動遷移するまでの待機時間
        // すぐ遷移させる場合は0
        [Min(0f)]
        public float autoTransitionDelay = 0f;
    }

    // =========================================================
    // Unityコンポーネント参照
    // =========================================================
    [Header("References")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private BranchSelectionLogger logger;

    // =========================================================
    // スタート画面
    // =========================================================
    [Header("Start UI")]
    [SerializeField] private TMP_Text ageDisplayText;

    [Header("Start Screen Canvases")]
    [SerializeField] private GameObject canvasStart;
    [SerializeField] private GameObject canvasGenderMale;
    [SerializeField] private GameObject canvasGenderFemale;
    [SerializeField] private GameObject canvasGenderOther;
    [SerializeField] private GameObject canvasAgeField;
    [SerializeField] private GameObject canvasText;

    // =========================================================
    // 分岐・戻る・テンキーCanvas
    // =========================================================
    [Header("Other UI Canvases")]
    [SerializeField] private GameObject canvasA;
    [SerializeField] private GameObject canvasB;
    [SerializeField] private GameObject canvasC;
    [SerializeField] private GameObject canvasBack;
    [SerializeField] private GameObject canvasKeypad;

    // 選択肢表示時の説明文・質問文を表示するCanvas
    [SerializeField] private GameObject canvasChoiceGuide;

    // =========================================================
    // 動的に変更するテキスト
    // =========================================================
    [Header("Choice Text Components")]

    // Canvas_A内のButton_AのText (TMP)
    [SerializeField] private TMP_Text choiceAText;

    // Canvas_B内のButton_BのText (TMP)
    [SerializeField] private TMP_Text choiceBText;

    // Canvas_C内のButton_CのText (TMP)
    [SerializeField] private TMP_Text choiceCText;

    // Canvas_ChoiceGuide内のText (TMP)
    [SerializeField] private TMP_Text choiceGuideText;

    // =========================================================
    // ノード設定
    // =========================================================
    [Header("Node Settings")]

    // Startボタンを押した後、最初に再生するノードID
    [SerializeField] private string openingNodeId = "Opening";

    // Inspectorから登録する全動画ノード
    [SerializeField] private List<VideoNode> videoNodes = new List<VideoNode>();

    // =========================================================
    // 内部管理変数
    // =========================================================
    private const string LOG_FILE_NAME = "app_log.txt";

    // 動画切り替え中のボタン多重入力を防止する
    private bool isSwitching = false;

    // 選択肢が表示された時刻
    // 選択までの反応時間を計算するために使用
    private float branchShownTime = 0f;

    private string selectedGender = "";
    private string ageText = "";

    // nodeIdからVideoNodeを検索するための辞書
    private readonly Dictionary<string, VideoNode> nodeDict =
        new Dictionary<string, VideoNode>();

    // 現在再生中の動画ノード
    private VideoNode currentNode;

    // 自動遷移処理の重複実行を防ぐために保持する
    private Coroutine autoTransitionCoroutine;

    // =========================================================
    // Quest内の動画保存フォルダ
    // =========================================================
    private string GetQuestVideoFolder()
    {
        return Path.Combine(Application.persistentDataPath, "Videos");
    }

    // =========================================================
    // 初期化
    // =========================================================
    private void Awake()
    {
        // Inspectorで未設定なら、同じGameObjectからVideoPlayerを取得
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        // InspectorのvideoNodesを検索用辞書へ変換する
        BuildNodeDictionary();
    }

    private void OnEnable()
    {
        if (videoPlayer == null)
        {
            return;
        }

        // 動画終了時のイベント
        videoPlayer.loopPointReached += OnVideoFinished;

        // 動画読み込み・再生エラー時のイベント
        videoPlayer.errorReceived += OnVideoError;
    }

    private void OnDisable()
    {
        if (videoPlayer == null)
        {
            return;
        }

        videoPlayer.loopPointReached -= OnVideoFinished;
        videoPlayer.errorReceived -= OnVideoError;
    }

    private void Start()
    {
        WriteRuntimeLog("===== App Start =====");
        WriteRuntimeLog("Video folder = " + GetQuestVideoFolder());

        ShowStartUI();
        UpdateAgeDisplay();
        HideKeypad();
    }

    private void OnApplicationQuit()
    {
        WriteRuntimeLog("===== App Quit =====");

        // 追記保存版Loggerの場合はすでに保存済みだが、
        // 互換性のためSaveToCsvも呼び出す
        logger?.SaveToCsv();
    }

    // =========================================================
    // ノード辞書の作成
    // =========================================================
    private void BuildNodeDictionary()
    {
        nodeDict.Clear();

        foreach (VideoNode node in videoNodes)
        {
            if (node == null || string.IsNullOrWhiteSpace(node.nodeId))
            {
                continue;
            }

            string nodeId = node.nodeId.Trim();

            // nodeIdの重複は遷移先を特定できなくなるため登録しない
            if (nodeDict.ContainsKey(nodeId))
            {
                Debug.LogWarning("重複したnodeIdがあります: " + nodeId);
                continue;
            }

            node.nodeId = nodeId;
            nodeDict.Add(nodeId, node);
        }

        ValidateNodeLinks();
    }

    // 各遷移先IDが実在するかを起動時に確認する
    private void ValidateNodeLinks()
    {
        foreach (VideoNode node in videoNodes)
        {
            if (node == null || string.IsNullOrWhiteSpace(node.nodeId))
            {
                continue;
            }

            if (node.endAction == EndAction.ShowChoices)
            {
                ValidateDestination(node.nodeId, "A", node.nextAId);
                ValidateDestination(node.nodeId, "B", node.nextBId);
                ValidateDestination(node.nodeId, "C", node.nextCId);
            }

            if (node.endAction == EndAction.AutoTransition)
            {
                ValidateDestination(
                    node.nodeId,
                    "自動遷移",
                    node.autoNextNodeId
                );
            }
        }
    }

    private void ValidateDestination(
        string sourceNodeId,
        string routeName,
        string destinationNodeId)
    {
        // 空欄は「その選択肢を使わない」という意味なので許容する
        if (string.IsNullOrWhiteSpace(destinationNodeId))
        {
            return;
        }

        if (!nodeDict.ContainsKey(destinationNodeId.Trim()))
        {
            Debug.LogWarning(
                $"遷移先ノードが見つかりません: " +
                $"source={sourceNodeId}, route={routeName}, " +
                $"destination={destinationNodeId}"
            );
        }
    }

    // =========================================================
    // 動画終了後の処理
    // =========================================================
    private void OnVideoFinished(VideoPlayer source)
    {
        if (currentNode == null)
        {
            WriteRuntimeLog("OnVideoFinished: currentNode is null");
            return;
        }

        WriteRuntimeLog(
            $"OnVideoFinished: node={currentNode.nodeId}, " +
            $"endAction={currentNode.endAction}"
        );

        switch (currentNode.endAction)
        {
            case EndAction.ShowChoices:
                // 機能1・2:
                // ボタン文言と案内文を設定して選択肢を表示する
                ShowBranchButtons(currentNode);
                break;

            case EndAction.AutoTransition:
                // 機能3:
                // 選択肢を表示せず、指定ノードへ自動遷移する
                BeginAutoTransition(currentNode);
                break;

            case EndAction.ShowBack:
                ShowBackButton(currentNode);
                break;

            case EndAction.None:
                HideAllUI();
                WriteRuntimeLog(
                    "Video ended with EndAction.None: " +
                    currentNode.nodeId
                );
                break;
        }
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        string logMessage = "VideoPlayer error: " + message;

        Debug.LogError(logMessage);
        WriteRuntimeLog(logMessage);

        isSwitching = false;
    }

    // =========================================================
    // 自動遷移
    // =========================================================
    private void BeginAutoTransition(VideoNode finishedNode)
    {
        if (string.IsNullOrWhiteSpace(finishedNode.autoNextNodeId))
        {
            WriteRuntimeLog(
                "AutoTransition failed: autoNextNodeId is empty. " +
                "node=" + finishedNode.nodeId
            );

            return;
        }

        // 念のため、以前の自動遷移Coroutineが残っていれば停止する
        if (autoTransitionCoroutine != null)
        {
            StopCoroutine(autoTransitionCoroutine);
        }

        autoTransitionCoroutine = StartCoroutine(
            AutoTransitionCoroutine(
                finishedNode.nodeId,
                finishedNode.autoNextNodeId.Trim(),
                finishedNode.autoTransitionDelay
            )
        );
    }

    private IEnumerator AutoTransitionCoroutine(
        string sourceNodeId,
        string destinationNodeId,
        float delaySeconds)
    {
        HideAllUI();

        WriteRuntimeLog(
            $"AutoTransition scheduled: " +
            $"{sourceNodeId} -> {destinationNodeId}, " +
            $"delay={delaySeconds:F2}"
        );

        if (delaySeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(delaySeconds);
        }

        // 待機中に別ノードへ変わっていないか確認する
        if (currentNode == null || currentNode.nodeId != sourceNodeId)
        {
            WriteRuntimeLog(
                "AutoTransition cancelled: current node changed"
            );

            autoTransitionCoroutine = null;
            yield break;
        }

        WriteRuntimeLog(
            $"AutoTransition start: {sourceNodeId} -> {destinationNodeId}"
        );

        autoTransitionCoroutine = null;
        PlayNodeById(destinationNodeId);
    }

    // =========================================================
    // 性別選択
    // =========================================================
    public void OnClick_SelectGenderMale()
    {
        selectedGender = "male";
        UpdateAgeDisplay();
        WriteRuntimeLog("Gender selected: male");
    }

    public void OnClick_SelectGenderFemale()
    {
        selectedGender = "female";
        UpdateAgeDisplay();
        WriteRuntimeLog("Gender selected: female");
    }

    public void OnClick_SelectGenderOther()
    {
        selectedGender = "other";
        UpdateAgeDisplay();
        WriteRuntimeLog("Gender selected: other");
    }

    // =========================================================
    // テンキー
    // =========================================================
    public void OnClick_OpenKeypad()
    {
        SetCanvasActive(canvasKeypad, true);
        WriteRuntimeLog("Open keypad");
    }

    public void OnClick_CloseKeypad()
    {
        HideKeypad();
        WriteRuntimeLog("Close keypad");
    }

    public void OnClick_Number(string digit)
    {
        if (string.IsNullOrEmpty(digit))
        {
            return;
        }

        // 年齢は最大3桁
        if (ageText.Length >= 3)
        {
            return;
        }

        ageText += digit;

        UpdateAgeDisplay();
        WriteRuntimeLog("Age input: " + ageText);
    }

    public void OnClick_Backspace()
    {
        if (string.IsNullOrEmpty(ageText))
        {
            return;
        }

        ageText = ageText.Substring(0, ageText.Length - 1);

        UpdateAgeDisplay();
        WriteRuntimeLog("Age backspace: " + ageText);
    }

    public void OnClick_ClearAge()
    {
        ageText = "";

        UpdateAgeDisplay();
        WriteRuntimeLog("Age cleared");
    }

    public void OnClick_EnterAge()
    {
        HideKeypad();
        WriteRuntimeLog("Age confirmed: " + ageText);
    }

    // =========================================================
    // Startボタン
    // =========================================================
    public void OnClick_Start()
    {
        WriteRuntimeLog(
            $"Start pressed. gender={selectedGender}, age={ageText}"
        );

        if (string.IsNullOrEmpty(selectedGender))
        {
            WriteRuntimeLog("Start failed: gender not selected");
            return;
        }

        if (string.IsNullOrEmpty(ageText))
        {
            WriteRuntimeLog("Start failed: age not entered");
            return;
        }

        if (!int.TryParse(ageText, out int parsedAge))
        {
            WriteRuntimeLog("Start failed: age parse error");
            return;
        }

        if (parsedAge <= 0 || parsedAge > 120)
        {
            WriteRuntimeLog("Start failed: invalid age");
            return;
        }

        logger?.SetParticipantInfo(selectedGender, ageText);

        HideAllUI();
        PlayNodeById(openingNodeId);
    }

    // =========================================================
    // A/B/Cボタン
    // =========================================================
    public void OnClick_A()
    {
        SelectBranch("A");
    }

    public void OnClick_B()
    {
        SelectBranch("B");
    }

    public void OnClick_C()
    {
        SelectBranch("C");
    }

    // =========================================================
    // 戻るボタン
    // =========================================================
    public void OnClick_Back()
    {
        WriteRuntimeLog("Back pressed");

        // 自動遷移待機中なら停止する
        if (autoTransitionCoroutine != null)
        {
            StopCoroutine(autoTransitionCoroutine);
            autoTransitionCoroutine = null;
        }

        // 最終動画を停止し、画面から消す
        StopAndClearVideo();

        // 現在のノード情報をリセット
        currentNode = null;

        // 性別・年齢入力画面へ戻る
        ShowStartUI();
        UpdateAgeDisplay();
        HideKeypad();

        //WriteRuntimeLog("Back pressed");

        //// 自動遷移待機中なら停止する
        //if (autoTransitionCoroutine != null)
        //{
        //    StopCoroutine(autoTransitionCoroutine);
        //    autoTransitionCoroutine = null;
        //}

        //currentNode = null;

        //ShowStartUI();
        //UpdateAgeDisplay();
        //HideKeypad();
    }
    // =========================================================
    // 動画を停止し、RenderTextureに残った最後のフレームを消去
    // =========================================================
    private void StopAndClearVideo()
    {
        if (videoPlayer == null)
        {
            return;
        }

        // 動画再生を停止
        videoPlayer.Stop();

        // URL参照も解除
        videoPlayer.url = "";

        // VideoPlayerが描画しているRenderTextureを取得
        RenderTexture targetTexture = videoPlayer.targetTexture;

        if (targetTexture != null && targetTexture.IsCreated())
        {
            // 現在使用中のRenderTextureを退避
            RenderTexture previous = RenderTexture.active;

            // 動画用RenderTextureを描画対象にする
            RenderTexture.active = targetTexture;

            // 黒色でクリアする
            GL.Clear(true, true, Color.black);

            // 元のRenderTextureへ戻す
            RenderTexture.active = previous;
        }

        WriteRuntimeLog("Video stopped and RenderTexture cleared");
    }

    // =========================================================
    // 分岐選択処理
    // =========================================================
    private void SelectBranch(string choice)
    {
        if (currentNode == null)
        {
            WriteRuntimeLog(
                "SelectBranch failed: currentNode is null"
            );

            return;
        }

        string nextNodeId;
        string selectedLabel;

        switch (choice)
        {
            case "A":
                nextNodeId = currentNode.nextAId;
                selectedLabel = currentNode.choiceALabel;
                break;

            case "B":
                nextNodeId = currentNode.nextBId;
                selectedLabel = currentNode.choiceBLabel;
                break;

            case "C":
                nextNodeId = currentNode.nextCId;
                selectedLabel = currentNode.choiceCLabel;
                break;

            default:
                WriteRuntimeLog(
                    "SelectBranch failed: invalid choice=" + choice
                );

                return;
        }

        if (string.IsNullOrWhiteSpace(nextNodeId))
        {
            WriteRuntimeLog(
                $"SelectBranch failed: next node is empty. " +
                $"node={currentNode.nodeId}, choice={choice}"
            );

            return;
        }

        nextNodeId = nextNodeId.Trim();

        float reactionTime = Time.time - branchShownTime;

        // CSVにはこれまでどおりA/B/Cを記録する
        logger?.LogSelection(
            currentNode.nodeId,
            choice,
            nextNodeId,
            reactionTime
        );

        // 実機ログには、実際のボタン文言も記録する
        WriteRuntimeLog(
            $"Branch selected: current={currentNode.nodeId}, " +
            $"choice={choice}, label={selectedLabel}, " +
            $"next={nextNodeId}, rt={reactionTime:F3}"
        );

        HideAllUI();
        PlayNodeById(nextNodeId);
    }

    // =========================================================
    // nodeIdからノードを検索して再生
    // =========================================================
    private void PlayNodeById(string nodeId)
    {
        if (string.IsNullOrWhiteSpace(nodeId))
        {
            WriteRuntimeLog(
                "PlayNodeById failed: nodeId is empty"
            );

            return;
        }

        nodeId = nodeId.Trim();

        if (!nodeDict.TryGetValue(nodeId, out VideoNode node))
        {
            WriteRuntimeLog(
                "PlayNodeById failed: node not found -> " + nodeId
            );

            return;
        }

        PlayNode(node);
    }

    private void PlayNode(VideoNode node)
    {
        if (isSwitching)
        {
            WriteRuntimeLog(
                "PlayNode ignored: switching in progress"
            );

            return;
        }

        if (videoPlayer == null)
        {
            WriteRuntimeLog(
                "PlayNode failed: VideoPlayer is null"
            );

            return;
        }

        if (node == null)
        {
            WriteRuntimeLog("PlayNode failed: node is null");
            return;
        }

        if (string.IsNullOrWhiteSpace(node.fileName))
        {
            WriteRuntimeLog(
                "PlayNode failed: fileName is empty. node=" +
                node.nodeId
            );

            return;
        }

        StartCoroutine(SwitchVideoCoroutine(node));
    }

    // =========================================================
    // 動画切り替え
    // =========================================================
    private IEnumerator SwitchVideoCoroutine(VideoNode node)
    {
        isSwitching = true;

        string path = Path.Combine(
            GetQuestVideoFolder(),
            node.fileName
        );

        WriteRuntimeLog(
            $"PlayNode start: node={node.nodeId}, file={node.fileName}"
        );
        WriteRuntimeLog("Video path = " + path);
        WriteRuntimeLog("File.Exists = " + File.Exists(path));

        if (!File.Exists(path))
        {
            WriteRuntimeLog(
                "動画ファイルが見つかりません: " + path
            );

            isSwitching = false;
            yield break;
        }

        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;

        // file://形式へ安全に変換する
        // 日本語やスペースを含むファイル名にも対応しやすい
        //videoPlayer.url = new Uri(path).AbsoluteUri;
        videoPlayer.url = "file://" + path;

        WriteRuntimeLog(
            "videoPlayer.url = " + videoPlayer.url
        );

        videoPlayer.Prepare();

        // 動画準備が完了しない場合に無限待機しないための制限
        const float prepareTimeout = 30f;
        float timer = 0f;

        while (!videoPlayer.isPrepared)
        {
            timer += Time.unscaledDeltaTime;

            if (timer >= prepareTimeout)
            {
                WriteRuntimeLog(
                    "Prepare timeout: " + node.fileName
                );

                isSwitching = false;
                yield break;
            }

            yield return null;
        }

        // 再生開始直前に現在ノードを更新する
        currentNode = node;

        videoPlayer.Play();

        WriteRuntimeLog("Video started: " + node.nodeId);

        isSwitching = false;
    }

    // =========================================================
    // UI表示制御
    // =========================================================
    private void HideAllUI()
    {
        // スタート画面
        SetCanvasActive(canvasStart, false);
        SetCanvasActive(canvasGenderMale, false);
        SetCanvasActive(canvasGenderFemale, false);
        SetCanvasActive(canvasGenderOther, false);
        SetCanvasActive(canvasAgeField, false);
        SetCanvasActive(canvasText, false);

        // 分岐・説明・戻る
        SetCanvasActive(canvasA, false);
        SetCanvasActive(canvasB, false);
        SetCanvasActive(canvasC, false);
        SetCanvasActive(canvasChoiceGuide, false);
        SetCanvasActive(canvasBack, false);

        // テンキー
        SetCanvasActive(canvasKeypad, false);
    }

    private void ShowStartUI()
    {
        HideAllUI();

        SetCanvasActive(canvasStart, true);
        SetCanvasActive(canvasGenderMale, true);
        SetCanvasActive(canvasGenderFemale, true);
        SetCanvasActive(canvasGenderOther, true);
        SetCanvasActive(canvasAgeField, true);
        SetCanvasActive(canvasText, true);

        WriteRuntimeLog("ShowStartUI");
    }

    // =========================================================
    // 選択肢表示
    // 機能1・機能2の中心部分
    // =========================================================
    private void ShowBranchButtons(VideoNode node)
    {
        HideAllUI();

        // -----------------------------
        // 機能1: ボタンの文言を変更
        // -----------------------------
        SetText(
            choiceAText,
            node.choiceALabel,
            "A"
        );

        SetText(
            choiceBText,
            node.choiceBLabel,
            "B"
        );

        SetText(
            choiceCText,
            node.choiceCLabel,
            "C"
        );

        // 遷移先が設定されている選択肢だけ表示する
        bool showA = !string.IsNullOrWhiteSpace(node.nextAId);
        bool showB = !string.IsNullOrWhiteSpace(node.nextBId);
        bool showC = !string.IsNullOrWhiteSpace(node.nextCId);

        SetCanvasActive(canvasA, showA);
        SetCanvasActive(canvasB, showB);
        SetCanvasActive(canvasC, showC);

        // -----------------------------
        // 機能2: 画面上に説明文を表示
        // -----------------------------
        bool hasGuideText =
            !string.IsNullOrWhiteSpace(node.choiceGuideText);

        if (choiceGuideText != null)
        {
            choiceGuideText.text =
                hasGuideText ? node.choiceGuideText : "";
        }

        SetCanvasActive(canvasChoiceGuide, hasGuideText);

        branchShownTime = Time.time;

        WriteRuntimeLog(
            $"ShowBranchButtons: node={node.nodeId}, " +
            $"showA={showA}, showB={showB}, showC={showC}, " +
            $"guide={node.choiceGuideText}"
        );

        if (!showA && !showB && !showC)
        {
            WriteRuntimeLog(
                "Warning: ShowChoicesですが、遷移先が1つもありません。"
            );
        }
    }

    private void ShowBackButton(VideoNode node)
    {
        HideAllUI();

        // 戻るボタンを表示
        SetCanvasActive(canvasBack, true);

        // 戻る画面用の案内文が設定されているか確認
        bool hasBackGuideText =
            node != null &&
            !string.IsNullOrWhiteSpace(node.backGuideText);

        // 文章を設定
        if (choiceGuideText != null)
        {
            choiceGuideText.text =
                hasBackGuideText ? node.backGuideText : "";
        }

        // 文章がある場合だけGuide Canvasを表示
        SetCanvasActive(canvasChoiceGuide, hasBackGuideText);

        WriteRuntimeLog(
            $"ShowBackButton: node={node?.nodeId}, " +
            $"guide={node?.backGuideText}"
        );

        //HideAllUI();
        //SetCanvasActive(canvasBack, true);

        //WriteRuntimeLog("ShowBackButton");
    }

    private void HideKeypad()
    {
        SetCanvasActive(canvasKeypad, false);
    }

    private void SetCanvasActive(GameObject target, bool isActive)
    {
        if (target != null)
        {
            target.SetActive(isActive);
        }
    }

    // 空欄の場合はA/B/Cなどの既定値を表示する
    private void SetText(
        TMP_Text target,
        string configuredText,
        string defaultText)
    {
        if (target == null)
        {
            return;
        }

        target.text = string.IsNullOrWhiteSpace(configuredText)
            ? defaultText
            : configuredText;
    }

    // =========================================================
    // 性別・年齢の表示
    // =========================================================
    private void UpdateAgeDisplay()
    {
        if (ageDisplayText == null)
        {
            return;
        }

        string genderLabel = selectedGender switch
        {
            "male" => "男性",
            "female" => "女性",
            "other" => "その他",
            _ => "未選択"
        };

        string ageLabel = string.IsNullOrEmpty(ageText)
            ? "未入力"
            : ageText;

        ageDisplayText.text =
            $"性別: {genderLabel} / 年齢: {ageLabel}";
    }

    // =========================================================
    // Quest実機ログ
    // =========================================================
    private void WriteRuntimeLog(string message)
    {
        string timestamp =
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        string line = $"[{timestamp}] {message}";

        Debug.Log(line);

        try
        {
            Directory.CreateDirectory(GetQuestVideoFolder());

            string logPath = Path.Combine(
                GetQuestVideoFolder(),
                LOG_FILE_NAME
            );

            File.AppendAllText(
                logPath,
                line + Environment.NewLine
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Log write failed: " + exception.Message
            );
        }
    }
}
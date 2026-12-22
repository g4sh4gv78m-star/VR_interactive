English | [日本語](README_ja.md)

# VR_interactive

A branching 360-degree VR video learning module for Meta Quest 3. Learners watch each scene, judge the situation, and touch an on-screen option to continue. The application records the selected option, the destination node, and the time taken to make the selection.

This repository is the English supplement for the accompanying paper. The original Japanese documentation is preserved in [`README_ja.md`](README_ja.md).

## Distribution snapshot for collaborative research

This repository is based on the `VR_interactive` project developed by `[Author / Affiliation]` as of 21 December 2026. It is maintained independently of the development history and stores the Unity project together with the distribution teaching videos.

**First-time restore.** Place the distribution MP4 files in `Videos/` at the repository root. These files have been checked for identifiable people, and mosaic processing has been applied where needed. The video payloads are stored with [Git LFS](https://git-lfs.com/). The videos are not packed into the APK. After cloning, copy them manually to the Quest as described below.

- Clone in an environment where [Git LFS is configured](https://docs.github.com/en/repositories/working-with-files/managing-large-files/configuring-git-large-file-storage). If the videos arrive as small text pointer files, run `git lfs install --local` in the clone root, then `git lfs pull`.
- Confirm the 10 files with `git lfs ls-files -s`. Twelve nodes refer to 10 videos because some nodes reuse the same clip. Match the filenames against the table below and against the Inspector of the scene.
- Use and redistribute the videos only within the scope agreed for the collaborative study. Source footage, editing materials, and experimental logs are not stored in this repository.

Copy only the MP4 files in `Videos/` to the headset. Do not import them into Unity `Assets/`.

### Important: obtain the videos with Git LFS

GitHub’s web **Download ZIP** archive does **not** contain the video payloads (about 692 MiB in total). That archive contains Git LFS pointer files only. Always retrieve this repository with `git clone` and `git lfs pull`.

```bash
git lfs install
git clone https://github.com/g4sh4gv78m-star/VR_interactive.git
cd VR_interactive
git lfs pull
git lfs ls-files -s
```

If a clone was made before LFS was installed, run the following in the repository root:

```bash
git lfs install --local
git lfs pull
git lfs ls-files -s
```

`git lfs ls-files -s` should list the 10 MP4 files in the table below.

### Branch nodes and distribution videos

The Unity scene and the `.gitignore` exception rules refer to the Japanese UTF-8 filenames below. Those filenames are retained so that `SampleScene.unity`, the on-device `Videos` folder, and Git tracking stay consistent. **Do not rename the MP4 files.**

| No. | Node ID(s) | Scene Description (English) | Filename in Videos/ | Size (Bytes) |
|---|---|---|---|---|
| 1 | `start` | Opening: the module introduces a seaside accident scenario and asks the learner to choose the option they believe is correct. | `オープニング_190度_injected.mp4` | 24119688 |
| 2 | `case1` | Case 1: wind rises while the learner is steering a boat. | `ボート操縦_190度_injected.mp4` | 218870824 |
| 3 | `case1_drop`, `case1_end_bad`, `case2_end_bad` | Shared drowning clip used after falling from the boat, after being swept away in Case 1, and after being swept away in Case 2. | `溺水_190度_injected.mp4` | 32152816 |
| 4 | `case1_continue` | Case 1: the learner is drifting and at risk of being carried by the waves. | `ただよい2_190度_injected.mp4` | 38305979 |
| 5 | `case1_return` | Case 1: the learner has returned safely to the boat. | `ボート復帰2_190度_injected.mp4` | 89393995 |
| 6 | `case1_survive` | Case 1: the learner has survived and returned safely. | `帰還成功2_190度_injected.mp4` | 74147573 |
| 7 | `case2` | Case 2: a beach-volleyball ball falls into the sea. | `ビーチバレー_190度_injected.mp4` | 60935065 |
| 8 | `case2_next` | Case 2: the ball will drift away if nothing is done. | `ビーチボールただよい_190度_injected.mp4` | 46041562 |
| 9 | `case2_swim` | Case 2: swimming outward to retrieve the ball. This node auto-transitions after playback. | `泳ぎ（外）_190度_injected.mp4` | 73979517 |
| 10 | `case2_survive` | Case 2: the session ends after the group decides to play with a new ball. | `ビーチバレー復帰（？）_190度_injected.mp4` | 67675544 |

The 10 files total **725,622,563 bytes** (about 692 MiB).

## Restore and run

On 21 December 2026, the developer built an APK from a project cloned into a separate folder on a Windows PC, installed it on Meta Quest 3, launched it, and confirmed on-device operation. Build conditions and the verification scope are summarized in [Verification record](#verification-record).

1. Clone this repository from GitHub using Git LFS, as described above. In Unity Hub, choose **Projects → Add → Add project from disk**, and select the folder that contains `Assets`, `Packages`, and `ProjectSettings`.
2. Open the project in **Unity 6.3 LTS (6000.3.5f2)** and wait until package restore and asset import have finished. Use Android Build Support, Android SDK & NDK Tools, and OpenJDK.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity). If the Editor first shows `Untitled`, select this scene from the Project window.
4. Choose **File → Build Profiles → Platforms → Meta Quest**. Confirm that the platform is `Active` and that `Scenes/SampleScene` is enabled at the top of the Scene List.
5. Connect Quest 3 to the development PC and run **Build And Run**. Use **Build** if you only need an APK. If the headset already contains videos or logs for this application, back them up before installing.
6. On first launch, confirm the start screen and then quit the application. Copy the videos as described below, then launch again. If videos for this application are already present, check the filenames and the teaching-material version.

### Place the teaching videos on the headset

1. Select `PanoVideo` in the Hierarchy and expand **Pano Branch Controller → Video Nodes** in the Inspector.
2. Match each node’s `fileName` exactly, including the extension, to the actual video filename. The node ID and the video filename are separate fields.
3. Create a `Videos` folder directly under the Quest `Application.persistentDataPath` and copy the videos into that folder.

The following path is an example for the verified APK package name when the Android user ID is 0. Prefer the `Application.persistentDataPath` actually used on the device.

```text
/storage/emulated/0/Android/data/com.UnityTechnologies.com.unity.template.urpblank_vrinteractive/files/Videos/
```

The playback path is set at runtime. The videos do not need to be imported into Unity even if **Video Clip** in the Inspector is `None`. For filenames that include Japanese characters, the build confirmed on device uses `videoPlayer.url = "file://" + path`.

## Operation and branching

On the start screen, select a gender, enter an age from 1 to 120 with the keypad, and press **Start**. When options appear, touch a button with a finger. On the closing screen, **Back** returns to the start screen.

| Scene setting | Value used in verification |
|---|---|
| Opening node | `start` |
| Video nodes | 12 in total: 1 `start` node, 6 `case1` nodes, and 5 `case2` nodes |
| Playback and branching | [`PanoBranchController.cs`](Assets/PanoBranchController.cs) controls the `Video Player` and UI on `PanoVideo` |
| Selection history | [`BranchSelectionLogger.cs`](Assets/BranchSelectionLogger.cs) accumulates selection records and writes a CSV file |
| Video path | `Video Player` → `RT_Pano` → `M_SkyboxPano` (`Skybox/Panoramic`) |
| Input | Meta XR SDK, `[BuildingBlock] Camera Rig`, `OVRInteractionComprehensive`, Poke Interaction |
| UI | 12 World Space canvases under the scene root. The event camera is the Camera on `CenterEyeAnchor` |
| Tracking | `Floor Level`, `Controllers And Hands`, `OpenXR Hand Skeleton` |
| XR | Android settings for Meta Quest enable `Initialize XR on Startup`, `OpenXR`, and the `Meta XR feature group` |

The Android application identifier is `com.UnityTechnologies.com.unity.template.urpblank_vrinteractive`, with versionName `0.1.0` and versionCode `1`.

### Edit the teaching sequence

In **Video Nodes** on `PanoVideo`, assign a unique `nodeId` and a `fileName` to each node. Use **Opening Node Id** in the Inspector as the starting node. `EndAction` specifies what happens when a video ends.

| EndAction | Behaviour after the video | Settings to check |
|---|---|---|
| `ShowChoices` | Show the prompt and up to three options | `nextAId`, `nextBId`, `nextCId`. An option whose destination is blank is hidden |
| `AutoTransition` | Play the next video after a delay | `autoNextNodeId` and `autoTransitionDelay` (seconds) |
| `ShowBack` | Show the closing guidance and the Back button | `backGuideText` |
| `None` | Do not show additional UI or change nodes | Confirm that the scene is intended to stop there |

After changing a branch, confirm that each destination ID is registered and that the corresponding video is present on the device. The Inspector values saved in the scene are the source of truth for branch destinations.

## Retrieve and interpret logs

All paths below are relative to `Application.persistentDataPath`.

| Purpose | Location |
|---|---|
| Teaching videos | `Videos/` |
| Selection-history CSV | `branch_selection_log_yyyyMMdd_HHmmss.csv` (one level above the video folder) |
| On-device runtime log | `Videos/app_log.txt` (appended) |

```csv
timestamp,gender,age,currentState,selectedChoice,nextState,reactionTime
```

- **Time and participant fields.** `timestamp` is the selection time on the device. `gender` and `age` are the values entered on the start screen.
- **Path through the scenario.** `currentState` to `nextState` records the transition. `selectedChoice` is the identifier A, B, or C. Keep a copy of the scene and teaching-material version used in the session so that the option wording can be recovered later.
- **Reaction time.** The value is the difference in `Time.time`, in seconds, from presentation of the choices to the selection action. Three decimal places are the stored format. Empirical accuracy, including display delay and input delay, has not been evaluated.

**Multiple participants.** In the current implementation, selections are accumulated in memory and written to CSV in `OnApplicationQuit()`. The Back action does not save the log or reset it, and the selected gender and age remain. The CSV has no participant-ID or session-ID column. Unsaved records can be lost if the application is force-quit. To keep one record per person, quit the application before the next participant starts, confirm that the CSV was written, and then relaunch.

Keep unprocessed teaching videos, participant CSV files, on-device logs, APKs, and signing keys outside this repository. In particular, do not mix the Quest `Videos/app_log.txt` file into the PC distribution folder.

## Verification record

The following record comes from the original development project. For the combination of the 10 distribution MP4 files and this repository, record the confirmation date, commit ID, video version, branches checked, and results separately.

| Item | Restore test on 21 December 2026 |
|---|---|
| Conditions | Cloned into a separate folder on the same development PC. Unity 6.3 LTS (6000.3.5f2), Meta Quest, SampleScene |
| Action | Installed on Meta Quest 3 with Build And Run and launched |
| Unity Console | `Succeeded`, 11,963 ms (11.963 s). The completed build showed 0 errors and 0 warnings |
| APK | `test.apk`, 85,381,850 bytes (81.43 MiB). ARM64, IL2CPP |
| Application identity | `com.UnityTechnologies.com.unity.template.urpblank_vrinteractive`, versionName `0.1.0`, versionCode `1` |
| On-device check | The developer confirmed normal operation on Quest 3 |

Using the cloned project, the same development environment reproduced the path from build to on-device launch. The build time is a single recorded run. Restore from another PC, exhaustive testing of every branch, CSV loss rate, and reaction-time accuracy were outside the scope of this check.

<details>
<summary>Verification APK checksum and warnings observed during restore</summary>

SHA-256 of the APK used in verification. Use this value to check whether a file is the same build.

```text
639bc17a92ab21ded7e7777b74d27f36469b896c84d8af8054887e1ff71ce140
```

During restore, `Import Error Code:(4)` related to the timestamp of `OpenXR Package Settings.asset` appeared several times. It was not observed after switching to Meta Quest or in the Console at the end of this build. The conditions that reproduce it have not been identified.

GitHub Desktop on the clone showed five configuration files as changed, and each file’s diff pane showed `No content changes found`. That display alone does not prove that every file at build time matched the commit.

</details>

## Citation

`[CITATION: add the paper title, authors, venue, year, and DOI]`

```bibtex
@article{placeholder2026vrinteractive,
  title   = {[Paper title]},
  author  = {[Author / Affiliation]},
  journal = {[Venue]},
  year    = {2026},
  doi     = {[DOI]}
}
```

## Data / Archive Availability

`[DATA / ARCHIVE: add the Zenodo or other long-term archive DOI, version, and access conditions]`

This Git repository is the working supplement for the Unity project and the LFS-managed distribution videos. A frozen archival snapshot, if deposited, should be cited separately from the GitHub URL.

## License & Terms of Use

These terms must be confirmed before publication. Code, video/audio media, fonts, and third-party packages are not automatically covered by a single license.

- **Source code and Unity project files:** `[LICENSE: confirm the license for C# scripts, scenes, and project settings]`
- **Distribution videos and audio in `Videos/`:** `[LICENSE / TERMS: confirm permitted use, redistribution, and whether faces or voices remain restricted after mosaic processing]`
- **Fonts:** `[LICENSE: confirm Yu Gothic / YuGothR.ttc redistribution terms. Liberation Sans is bundled with TextMesh Pro under the SIL Open Font License 1.1; keep the accompanying OFL notice.]`
- **Third-party software:** `[LICENSE: confirm Meta XR SDK, Unity packages, and any other redistributed dependencies]`
- **Research data:** participant CSV files, on-device logs, and source footage are not included in this repository. `[TERMS: state where such data are stored and who may access them]`

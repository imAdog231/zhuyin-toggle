[繁體中文](#zh-tw) | [简体中文](#zh-cn)

[![⬇️ 下載 Windows 安裝程式](https://img.shields.io/badge/⬇️_下載_Windows_安裝程式-17634f?style=for-the-badge)](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Setup.exe)　[下載免安裝版 ZIP](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Portable.zip) · [SHA-256 與兩份 VirusTotal 報告](https://github.com/RyanBNB/zhuyin-toggle/releases/latest)

<a id="zh-tw"></a>

# ZhuyinToggle｜微軟注音繁簡切換

在同一個輸入框打出 **電腦 电脑 電腦**。每按一次 `F8`，微軟注音便切換下一段文字的字形；已輸入的草稿不會被改寫，也不會送出。

![同一輸入框按兩次 F8 與設定視窗示意](assets/demo.svg)

### 首次使用

1. 在 Windows 11 或 Windows 10 1903 以上，選用「中文（繁體，台灣）／微軟注音」。從上方按鈕下載 `ZhuyinToggle-Setup.exe`，雙擊安裝。不需要管理員權限、PowerShell 或另外安裝 .NET Runtime。
2. 完成頁保留「立即啟動」。第一次開啟會顯示設定視窗，預設快捷鍵 `F8`。點選錄入欄，按下 `F9` 或 `Ctrl + Alt + B` 等新鍵，再選「儲存設定」。也可以選「恢復預設 F8」後儲存。
3. 依需要勾選「顯示繁簡切換通知」並儲存。「登入 Windows 時自動啟動」預設關閉，勾選或取消會**立即**更新啟動捷徑，不用再按儲存。已有 `ZhuyinToggle-F8.lnk` 時，啟用會將它改為啟動新版，不另留一份舊版自啟。
4. 按 `X` 收回通知區。從繁體模式開始，在同一則草稿輸入「電腦」，完成選字後按 `F8`，輸入「电脑」，再按 `F8` 輸入「電腦」。從托盤右鍵可再次「設定快捷鍵」或「結束」。

### 安全性與透明度說明

安裝版與[免安裝版](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Portable.zip) 共用同一個 C# 主程式，由公開的 [GitHub Actions](https://github.com/RyanBNB/zhuyin-toggle/actions/workflows/release.yml) 從原始碼編譯、測試及打包。選用免安裝版時，請將整個 ZIP 解壓縮到固定資料夾，再執行 `ZhuyinToggle.exe`。從 v1.0.1 起，`SHA256SUMS.txt` 列出安裝檔、ZIP 與解壓後主程式的雜湊；下方指令的檔名可換成要驗證的檔案。

少數引擎對未簽章 Inno Setup 安裝檔標示 `InnoMod`、`ObfuscatedPoly` 或 `Generic` 時，可能是針對安裝外殼的啟發式誤報。單憑標籤無法斷定是誤報；可在 Release 分別查看安裝檔與純主程式的 VirusTotal 報告，並對照該次公開建置紀錄。

從[同一個 Release](https://github.com/RyanBNB/zhuyin-toggle/releases/latest) 下載安裝檔與校驗檔，在下載位置開啟 PowerShell：

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\ZhuyinToggle-Setup.exe
```

將 `Hash` 欄的 64 個字元與 `SHA256SUMS.txt` 比對（不分大小寫）；不一致就不要執行。由於未購買商業程式碼簽章憑證，首次執行可能出現 Windows Defender SmartScreen 藍框，少數防毒軟體也可能出現啟發式誤報。確認來源及雜湊後，如決定執行，選 **「其他資訊 → 仍要執行」**，無須關閉 Defender。

若希望自行檢查並編譯，可執行 `git clone https://github.com/RyanBNB/zhuyin-toggle.git`，切換至對應版本標籤，再依下方「建置與發布」操作。

### 常見問題與已知限制

- **快捷鍵無法註冊？** 先檢查舊版 PowerShell 工具、輸入法輔助程式或錄影／遊戲快捷鍵。舊版若已在執行，請由其托盤選單結束；更新自啟捷徑不會強制終止舊程序。新鍵衝突時，原先已註冊的鍵仍可用；若啟動時就衝突，設定頁會顯示「未註冊」，請改鍵或釋放原鍵後再儲存。支援 `F1`–`F24`（Windows 保留的 `F12` 除外），或含 `Ctrl`／`Alt` 的英數組合；不能把一般打字單鍵設為快捷鍵。
- **切換後還是舊字形？** 先確認目前使用微軟注音；若提示找不到相容設定，在微軟注音的「一般 → 選取輸入字元類型」手動切換一次。工具會修改目前使用者的 `HKCU\SOFTWARE\Microsoft\IME\15.0\IMETC` → `Enable Simplified Chinese Output`（字串），讓小視窗短暫取得焦點，約 120 毫秒後切回。若應用程式阻止重新聚焦，點一下工作列再點回草稿。建議在完成選字後切換；未完成的組字由目標程式處理。
- **全螢幕遊戲會閃一下？** 短暫重新聚焦可能讓畫面閃爍或切回桌面，尤其是獨佔全螢幕。
- **設定存在哪裡？如何移除？** 快捷鍵與通知偏好在 `%LocalAppData%\ZhuyinToggle\preferences.xml`。自啟勾選依 `shell:startup` 中實際指向本程式的捷徑判斷；若工作管理員停用了該啟動項目，也要在那裡重新啟用。請先從托盤「結束」，再從 Windows「已安裝的應用程式」（Windows 10：「應用程式與功能」）解除安裝；會清除本工具的偏好與自啟捷徑，保留微軟注音目前的輸出模式。

### 建置與發布

使用 Visual Studio Build Tools（MSBuild、.NET Framework 4.8 Targeting Pack）與 Inno Setup 6.7.1。在專案根目錄執行：

```bat
msbuild src\ZhuyinToggle.csproj /p:Configuration=Release
ISCC installer\ZhuyinToggle.iss
```

要重跑 CI 的驗收，請使用沒有安裝本工具、也沒有既有偏好檔的 Windows 測試帳號。執行 `msbuild tests\ZhuyinToggle.Checks.csproj /p:Configuration=Release /p:TreatWarningsAsErrors=true`，再執行 `tests\bin\Release\ZhuyinToggle.Checks.exe`。打包後執行 `tests\Check-Installer.ps1`，會實際安裝、驗證執行中阻擋覆蓋與解除安裝，再退出測試程序並解除安裝。

輸出：`dist\ZhuyinToggle-Setup.exe`。分支與 PR 建置提供測試用安裝檔。推送 `v*` 標籤或手動執行 **Publish Windows release** 會建置正式版；手動發布既有標籤時，請選取該標籤作為執行來源。

**致謝與授權：** 繁簡切換登錄值的做法參考 LinYa 的巴哈姆特文章〈[微軟注音輸入法 一鍵切換簡體繁體輸入](https://home.gamer.com.tw/artwork.php?sn=6002596)〉。聚焦流程移植自 `ZhuyinToggle-Focus.ps1`。專案採 [MIT 授權](LICENSE)；安裝程式的[繁體中文翻譯](installer/ChineseTraditional.isl)來自 Inno Setup，由原作者依[其授權](installer/Inno-LICENSE.txt)提供。

---

<a id="zh-cn"></a>

# ZhuyinToggle｜微软注音繁简切换

在同一个输入框打出 **電腦 电脑 電腦**。每按一次 `F8`，微软注音就会切换接下来输入的字形。它不会改写草稿、模拟回车或发送消息。工具界面使用繁体中文。

![同一输入框内按两次 F8 与设置界面示意](assets/demo.svg)

### 首次使用

1. 适用于 Windows 11 和 Windows 10 1903 及以上版本，输入法请选择“中文（繁体，台湾）／微软注音”。点击顶部按钮下载 `ZhuyinToggle-Setup.exe`，双击安装。无需管理员权限、PowerShell 或额外的 .NET Runtime。
2. 安装结束时保留“立即启动”。首次启动会打开设置窗口，默认 `F8`。点击录入框，按下 `F9` 或 `Ctrl + Alt + B` 等新键，点击“儲存設定”立即生效。要恢复 `F8`，点击“恢復預設 F8”并保存。
3. “顯示繁簡切換通知”随设置保存。“登入 Windows 時自動啟動”默认关闭，勾选或取消后**立即**更新启动快捷方式。启用时会替换旧版 `ZhuyinToggle-F8.lnk`，避免重复启动。
4. 点击 `X` 收回托盘。先输入繁体“電腦”，完成选字后按 `F8` 输入“电脑”，再按 `F8` 输入“電腦”。右键托盘图标可打开设置或选择“結束”退出。

### 安全性与透明度说明

安装版与[免安装版](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Portable.zip) 使用同一个 C# 主程序，由公开的 [GitHub Actions](https://github.com/RyanBNB/zhuyin-toggle/actions/workflows/release.yml) 从源码编译、测试并打包。选择免安装版时，请将整个 ZIP 解压到固定文件夹，再运行 `ZhuyinToggle.exe`。从 v1.0.1 起，`SHA256SUMS.txt` 列出安装程序、ZIP 和解压后主程序的哈希；可将下方命令中的文件名换成要验证的文件。

少数引擎对未签名的 Inno Setup 安装程序标记 `InnoMod`、`ObfuscatedPoly` 或 `Generic` 时，可能是针对安装程序外壳的启发式误报。仅凭标签无法断定是误报；可在 Release 分别查看安装程序与纯主程序的 VirusTotal 报告，并对照当次公开构建记录。

从[同一个 Release](https://github.com/RyanBNB/zhuyin-toggle/releases/latest) 下载安装程序与校验文件，在下载位置打开 PowerShell：

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\ZhuyinToggle-Setup.exe
```

将 `Hash` 栏中的 64 个字符与 `SHA256SUMS.txt` 比对（不区分大小写）；不一致就不要运行。由于未购买商业代码签名证书，首次运行可能出现 Windows Defender SmartScreen 提示，少数杀毒软件也可能出现启发式误报。确认来源和哈希后，如决定运行，点击 **“更多信息 → 仍要运行”**（繁体界面：“其他資訊 → 仍要執行”），无需关闭 Defender。

如需自行检查和编译，可运行 `git clone https://github.com/RyanBNB/zhuyin-toggle.git`，切换到对应版本标签，再按下方的构建说明操作。

### 常见问题与已知限制

- **快捷键注册失败：** 检查旧版 PowerShell 工具、其他输入法辅助工具、录屏或游戏热键。已运行的旧版需要从托盘退出；替换启动快捷方式不会终止旧进程。新键冲突时原键仍然有效；如果启动时热键已被占用，设置页会显示“未註冊”，可改键或释放原键后重新保存。允许 `F1`–`F24`（`F12` 除外），或包含 `Ctrl`／`Alt` 的字母数字组合，不允许普通打字单键。
- **字形没有变化：** 确认使用的是微软注音。若找不到兼容设置，请先在微软注音“常规 → 选择输入字符类型”中手动切换一次。工具更改 `HKCU\SOFTWARE\Microsoft\IME\15.0\IMETC` 下的字符串 `Enable Simplified Chinese Output`，短暂移开焦点，约 120 毫秒后切回。若应用阻止重新聚焦，点击任务栏再点回输入框。建议先完成选字，未完成的组合文本由应用处理。
- **全屏游戏：** 切换时因短暂重新聚焦，可能出现闪烁或切回桌面。
- **设置和卸载：** 热键及通知保存在 `%LocalAppData%\ZhuyinToggle\preferences.xml`。自启勾选反映 `shell:startup` 中指向本程序的快捷方式；如果在任务管理器里禁用了该启动项，也需要在那里启用。先从托盘退出，再到“已安装的应用”（Windows 10：“应用和功能”）卸载。卸载会清理本工具的偏好与自启快捷方式，保持输入法当前的输出模式。

### 构建、发布与致谢

要重跑自动验收，请使用未安装本工具且没有既有偏好文件的 Windows 测试账号，按[繁体中文部分](#zh-tw)的命令运行核心测试和安装测试。测试会实际安装和卸载程序。

使用 MSBuild、.NET Framework 4.8 Targeting Pack 和 Inno Setup 6.7.1，按[繁体中文部分](#zh-tw)的两条命令构建，产物为 `dist\ZhuyinToggle-Setup.exe`。分支与 PR 构建提供测试用安装程序。推送 `v*` 标签或手动运行 **Publish Windows release** 会构建正式版；手动发布已有标签时，请选择该标签作为运行来源。

繁简切换的注册表方法参考 LinYa 的巴哈姆特文章〈[微軟注音輸入法 一鍵切換簡體繁體輸入](https://home.gamer.com.tw/artwork.php?sn=6002596)〉，焦点处理移植自 `ZhuyinToggle-Focus.ps1`。项目使用 [MIT 许可证](LICENSE)；安装程序的繁体译文保留 [Inno Setup 许可](installer/Inno-LICENSE.txt)。

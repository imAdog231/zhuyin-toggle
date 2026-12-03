[繁體中文](#zh-tw) | [简体中文](#zh-cn)

<a id="zh-tw"></a>

# ZhuyinToggle｜微軟注音繁簡一鍵切換

在同一個輸入框按 `F8`，就能從「電腦」切到「电脑」，不改動草稿，也不會送出訊息。

<div align="center">
  <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Setup.exe"><img src="assets/btn-download.svg" width="320" height="52" alt="立即下載 Windows 安裝檔 (.exe)"></a><br>
  下載後雙擊即可安裝，免管理員權限｜按 F8 切換繁簡<br>
  <sub><a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Portable.zip">免安裝 ZIP</a> · <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/SHA256SUMS.txt">SHA-256 校驗檔</a> · <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest">VirusTotal 掃毒報告</a></sub>
</div>

![同一個輸入框先後打出「電腦 电脑 電腦」，右側是快捷鍵設定示意](assets/demo.svg)

適用於 **Windows 11** 或 **Windows 10 1903 以上版本**，搭配「中文（繁體，台灣）」的微軟注音輸入法。工具介面為繁體中文。

### 下載安裝，只要三步

1. **[⬇ 下載 Windows 安裝程式（ZhuyinToggle-Setup.exe）](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Setup.exe)**。
2. 連按兩下下載好的檔案，依畫面提示完成安裝，保留最後一頁的「立即啟動」。不需要管理員權限，也不用另外安裝軟體。
3. 在原本的輸入框按 **`F8`** 切換繁簡，繼續打字。想換快捷鍵或登入 Windows 時自動啟動，可在首次開啟的設定視窗調整。

如果選了免安裝版，請將整個 ZIP 解壓縮到固定資料夾，再連按兩下 `ZhuyinToggle.exe`。

### 點開後出現 Windows 藍色提示框？

這是個人開發的開源小工具，沒有購買商業程式碼簽章憑證。新版剛發布時，Windows SmartScreen 可能還不認識它。確認是從上面的專案連結下載後，點選 **「其他資訊 → 仍要執行」** 即可，不需要關閉防毒軟體。

少數使用 AI 判斷風險的防毒軟體也可能誤報，顯示 `InnoMod` 或 `Generic`。光看這些標籤無法判斷檔案是否安全。你可以[對照安裝檔和主程式的兩份 VirusTotal 報告](https://github.com/RyanBNB/zhuyin-toggle/releases/latest)，也可以查看[公開的 GitHub Actions 自動建置紀錄](https://github.com/RyanBNB/zhuyin-toggle/actions/workflows/release.yml)。

<details>
<summary>想確認下載的檔案是否與發布版一致？</summary>

下載同一版本的 [SHA256SUMS.txt](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/SHA256SUMS.txt)，在安裝檔所在的資料夾開啟 PowerShell，執行：

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\ZhuyinToggle-Setup.exe
```

將 `Hash` 與校驗檔中同名檔案的那一行比對，不分大小寫。兩者應完全一致；若不同，請勿執行。

</details>

### 使用小提示

- **找不到設定？** 按 `X` 只會收起視窗。在工作列右下角找到工具圖示（可能在 `∧` 裡），按右鍵選「設定快捷鍵」；選「結束」才會退出。
- **提示快捷鍵被占用？** 試試 `F9` 或 `Ctrl + Alt + B`，再按「儲存設定」。如果新鍵被占用，原本能用的鍵仍然有效。
- **切換後還是原本的字形？** 先確認使用的是微軟注音，並完成目前的選字。若提示找不到設定，可在微軟注音的「一般」設定裡手動切換一次繁簡。全螢幕遊戲可能因短暫切換焦點而閃爍或切回桌面。

感謝 LinYa 分享[微軟注音繁簡切換方法](https://home.gamer.com.tw/artwork.php?sn=6002596)。專案採 [MIT 授權](LICENSE)；安裝程式的繁體中文譯文保留 [Inno Setup 授權](installer/Inno-LICENSE.txt)。

---

<a id="zh-cn"></a>

# ZhuyinToggle｜微软注音繁简一键切换

在同一个输入框按 `F8`，就能从「電腦」切到「电脑」，不改动草稿，也不会发送消息。

<div align="center">
  <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Setup.exe"><img src="assets/btn-download-cn.svg" width="320" height="52" alt="立即下载 Windows 安装文件 (.exe)"></a><br>
  下载后双击即可安装，免管理员权限｜按 F8 切换繁简<br>
  <sub><a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Portable.zip">免安装 ZIP</a> · <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/SHA256SUMS.txt">SHA-256 校验文件</a> · <a href="https://github.com/RyanBNB/zhuyin-toggle/releases/latest">VirusTotal 扫描报告</a></sub>
</div>

![同一个输入框先后打出「電腦 电脑 電腦」，右侧是快捷键设置示意](assets/demo.svg)

适用于 **Windows 11** 或 **Windows 10 1903 及以上版本**，搭配「中文（繁体，台湾）」的微软注音输入法。工具界面为繁体中文。

### 下载安装，只需三步

1. **[⬇ 下载 Windows 安装程序（ZhuyinToggle-Setup.exe）](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/ZhuyinToggle-Setup.exe)**。
2. 双击下载好的文件，按提示完成安装，保留最后一页默认勾选的立即启动选项。无需管理员权限，也不用安装其他软件。
3. 在原来的输入框按 **`F8`** 切换繁简，继续打字。想换快捷键或登录 Windows 时自动启动，可在首次打开的设置窗口里调整。

如果选了免安装版，请将整个 ZIP 解压到固定文件夹，再双击 `ZhuyinToggle.exe`。

### 双击后出现 Windows 蓝色提示框？

这是个人开发的开源小工具，没有购买商业代码签名证书。新版刚发布时，Windows SmartScreen 可能还不认识它。确认是从上面的项目链接下载后，点击 **「更多信息 → 仍要运行」** 即可，不需要关闭杀毒软件。

少数使用 AI 判断风险的杀毒软件也可能误报，显示 `InnoMod` 或 `Generic`。单凭这些标签无法判断文件是否安全。你可以[对照安装程序和主程序的两份 VirusTotal 报告](https://github.com/RyanBNB/zhuyin-toggle/releases/latest)，也可以查看[公开的 GitHub Actions 自动构建记录](https://github.com/RyanBNB/zhuyin-toggle/actions/workflows/release.yml)。

<details>
<summary>想确认下载的文件是否与发布版一致？</summary>

下载同一版本的 [SHA256SUMS.txt](https://github.com/RyanBNB/zhuyin-toggle/releases/latest/download/SHA256SUMS.txt)，在安装程序所在的文件夹打开 PowerShell，运行：

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\ZhuyinToggle-Setup.exe
```

将 `Hash` 与校验文件中同名文件的那一行比对，忽略大小写。两者应完全一致；如果不同，请勿运行。

</details>

### 使用小提示

- **找不到设置？** 点 `X` 只会收起窗口。在任务栏右下角找到工具图标（可能在 `∧` 里），右键可以打开快捷键设置，也可以退出工具。
- **提示快捷键被占用？** 试试 `F9` 或 `Ctrl + Alt + B`，然后保存设置。如果新键被占用，原来能用的键仍然有效。
- **切换后还是原来的字形？** 先确认使用的是微软注音，并完成当前选字。若提示找不到设置，可在微软注音的「一般」设置里手动切换一次繁简。全屏游戏可能因短暂切换焦点而闪烁或切回桌面。

感谢 LinYa 分享[微软注音繁简切换方法](https://home.gamer.com.tw/artwork.php?sn=6002596)。项目采用 [MIT 许可证](LICENSE)；安装程序的繁体译文保留 [Inno Setup 许可](installer/Inno-LICENSE.txt)。

<details>
<summary>開發者：建置與發布｜开发者：构建与发布</summary>

若想自行編譯，請準備 Visual Studio Build Tools（MSBuild、.NET Framework 4.8 Targeting Pack）及 Inno Setup 6.7.1，再執行以下指令。

如需自行编译，请准备上述工具，然后运行以下命令。

```bat
git clone https://github.com/RyanBNB/zhuyin-toggle.git
cd zhuyin-toggle
msbuild src\ZhuyinToggle.csproj /p:Configuration=Release
ISCC installer\ZhuyinToggle.iss
```

安裝檔位於 `dist\ZhuyinToggle-Setup.exe`。[建置流程](.github/workflows/build.yml)包含自動測試；推送 `v*` 標籤或手動執行 [Publish Windows release](.github/workflows/release.yml) 即可發布。

安装程序位于 `dist\ZhuyinToggle-Setup.exe`。[构建流程](.github/workflows/build.yml)包含自动测试；推送 `v*` 标签或手动运行 [Publish Windows release](.github/workflows/release.yml) 即可发布。

</details>

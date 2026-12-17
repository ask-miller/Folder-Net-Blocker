using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Security.Principal;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Threading;
using System.Globalization;

// 软件元数据（v1.3.2.0 八语言正式版）
[assembly: AssemblyTitle("Folder Net Blocker")]
[assembly: AssemblyDescription("Batch block inbound and outbound network access for all executables in a folder.")]
[assembly: AssemblyProduct("Folder Net Blocker")]
[assembly: AssemblyCompany("ASK.MILLER")]
[assembly: AssemblyCopyright("Copyright © 2026 ASK.MILLER")]
[assembly: AssemblyVersion("1.3.2.0")]
[assembly: AssemblyFileVersion("1.3.2.0")]

namespace FolderNetBlocker
{
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; }
        public Color BorderColor { get; set; }
        public bool DashedBorder { get; set; }

        public RoundedPanel()
        {
            this.DoubleBuffered = true;
            this.CornerRadius = 10;
            this.BorderColor = Color.FromArgb(226, 232, 240);
            this.BackColor = Color.White;
            this.DashedBorder = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = GetRoundedPath(rect, CornerRadius))
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }
                using (Pen pen = new Pen(BorderColor, DashedBorder ? 1.5f : 1f))
                {
                    if (DashedBorder) pen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        public static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class PillBadge : Control
    {
        public Color PillBackColor { get; set; }
        public Color PillForeColor { get; set; }

        public PillBadge()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(108, 28);
            this.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            this.PillBackColor = Color.FromArgb(220, 252, 231);
            this.PillForeColor = Color.FromArgb(22, 163, 74);
            this.Text = "● Ready";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(this.Parent != null ? this.Parent.BackColor : Color.FromArgb(248, 250, 252));

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = RoundedPanel.GetRoundedPath(rect, rect.Height / 2))
            {
                using (SolidBrush brush = new SolidBrush(PillBackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }
            TextRenderer.DrawText(
                e.Graphics,
                this.Text,
                this.Font,
                rect,
                PillForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
    }

    public class ModernButton : Button
    {
        public int CornerRadius { get; set; }
        public Color NormalColor { get; set; }
        public Color HoverColor { get; set; }
        public Color BorderCol { get; set; }
        private bool isHovered = false;

        public ModernButton()
        {
            this.DoubleBuffered = true;
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.CornerRadius = 8;
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            this.BorderCol = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            isHovered = true;
            this.Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isHovered = false;
            this.Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(this.Parent != null ? this.Parent.BackColor : Color.White);

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = RoundedPanel.GetRoundedPath(rect, CornerRadius))
            {
                Color fill = !this.Enabled ? Color.FromArgb(203, 213, 225) : (isHovered ? HoverColor : NormalColor);
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }
                if (BorderCol != Color.Transparent && this.Enabled)
                {
                    using (Pen pen = new Pen(BorderCol, 1f))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }

            Color textCol = !this.Enabled ? Color.FromArgb(100, 116, 139) : this.ForeColor;
            TextRenderer.DrawText(
                e.Graphics,
                this.Text,
                this.Font,
                rect,
                textCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
    }

    public class MainForm : Form
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeWindowMessageFilter(uint message, uint dwFlag);

        [DllImport("shcore.dll")]
        private static extern int SetProcessDpiAwareness(int value);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        private const uint WM_DROPFILES = 0x0233;
        private const uint WM_COPYDATA = 0x004A;
        private const uint WM_COPYGLOBALDATA = 0x0049;
        private const uint MSGFLT_ADD = 1;

        private const string OFFICIAL_SITE_URL = "https://ask-miller.github.io/Folder-Net-Blocker/";

        private Label lblTitle;
        private Label lblSub;
        private Label lblDropHint;
        private Label lblHist;
        private Label lblLogTitle;
        private Label lblFooterCopy;
        private LinkLabel lnkFirewall;
        private LinkLabel lnkWebsite;
        private ComboBox cmbLang;
        private TextBox txtPath;
        private ComboBox cmbHistory;
        private RichTextBox rtbLog;
        private PillBadge badgeStatus;
        private RoundedPanel cardInput;
        private RoundedPanel cardLog;
        private ModernButton btnBrowse;
        private ModernButton btnBlock;
        private ModernButton btnRestore;
        private ModernButton btnVerify;

        private bool isBusy = false;
        private bool isInitLog = true;
        private string currentLang = "en";
        private List<string> cachedFolders = new List<string>();
        private Dictionary<string, Dictionary<string, string>> i18n;

        public MainForm()
        {
            try
            {
                ChangeWindowMessageFilter(WM_DROPFILES, MSGFLT_ADD);
                ChangeWindowMessageFilter(WM_COPYDATA, MSGFLT_ADD);
                ChangeWindowMessageFilter(WM_COPYGLOBALDATA, MSGFLT_ADD);
            }
            catch { }

            InitLocalization();

            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;

            // 高度微调至 664，给底部页脚留出舒适空间
            this.ClientSize = new Size(760, 664);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Microsoft YaHei UI", 9.5f);
            this.AllowDrop = true;

            try
            {
                IntPtr hIcon = ExtractIcon(IntPtr.Zero, Application.ExecutablePath, 0);
                if (hIcon != IntPtr.Zero) this.Icon = Icon.FromHandle(hIcon);
            }
            catch { }

            InitializeModernUI();

            // 自动识别 Windows 系统语言，未匹配则默认回退至 English
            string fullCulture = CultureInfo.CurrentUICulture.Name.ToLower();
            string twoLetter = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLower();
            if (fullCulture == "zh-tw") cmbLang.SelectedIndex = 2;       // 臺灣正體
            else if (fullCulture == "zh-hk" || fullCulture == "zh-mo" || fullCulture == "zh-hant") cmbLang.SelectedIndex = 1; // 繁體中文
            else if (twoLetter == "zh") cmbLang.SelectedIndex = 0;       // 简体中文
            else if (twoLetter == "ja") cmbLang.SelectedIndex = 4;       // 日本語
            else if (twoLetter == "ko") cmbLang.SelectedIndex = 5;       // 한국어
            else if (twoLetter == "de") cmbLang.SelectedIndex = 6;       // Deutsch
            else if (twoLetter == "es") cmbLang.SelectedIndex = 7;       // Español
            else cmbLang.SelectedIndex = 3;                              // English

            ApplyLanguage();
            this.Shown += (s, e) => RefreshBlockedHistoryAsync();
        }

        private void InitLocalization()
        {
            i18n = new Dictionary<string, Dictionary<string, string>>();

            // 1. 简体中文
            i18n["zh"] = new Dictionary<string, string>
            {
                { "win_title", "文件夹网络访问控制器 v1.3.2" },
                { "title", "文件夹网络访问控制" },
                { "sub", "批量隔离指定文件夹内所有可执行程序的入站与出站网络连接" },
                { "drop_hint", "目标文件夹路径（可直接将文件夹拖入此虚线框内，或粘贴/浏览选择）" },
                { "browse", "浏览..." },
                { "hist_label", "已断网目录：" },
                { "hist_empty", "（当前暂无正在生效的断网文件夹记录）" },
                { "hist_pick", "选择已断网目录以快速恢复或核验（共 {0} 个）..." },
                { "btn_block", "禁止访问网络" },
                { "btn_restore", "恢复网络访问" },
                { "btn_verify", "验证当前状态" },
                { "log_title", "执行明细与状态核验" },
                { "fw_link", "打开系统高级防火墙面板 ↗" },
                { "site_link", "官网 / GitHub ↗" },
                { "ready_log", "系统已就绪。请将目标文件夹拖入上方虚线框，或从下拉框选择已断网目录。" },
                { "badge_ready", "● 就绪" },
                { "badge_working", "● 处理中" },
                { "badge_restoring", "● 恢复中" },
                { "badge_checking", "● 检测中" },
                { "badge_blocked", "● 已拦截" },
                { "badge_restored", "● 已恢复" },
                { "badge_verified", "● 已核验" },
                { "badge_error", "● 出错" },
                { "msg_tip", "提示" },
                { "msg_err", "错误" },
                { "msg_no_path", "请先拖入、粘贴或选择目标文件夹路径！" },
                { "msg_bad_path", "找不到指定的文件夹，请检查路径是否正确！" },
                { "msg_no_fw", "无法启动高级安全 Windows 防火墙面板（wf.msc）。" },
                { "log_loaded", "已加载文件夹：" },
                { "log_file_parent", "检测到文件，已自动定位至所属文件夹：" },
                { "log_scanning", "正在扫描文件夹：" },
                { "log_no_exe", "未在该文件夹及子文件夹中找到任何 .exe 可执行程序。" },
                { "log_found", "发现 {0} 个程序，正在写入唯一双向防火墙拦截规则..." },
                { "log_blocked_done", "完成：已成功为 {0} 个程序配置双向断网。" },
                { "log_restoring", "正在清理目标文件夹对应的防火墙限制规则..." },
                { "log_removed", "共清除 {0} 条防火墙阻止规则。" },
                { "log_restored_done", "完成：目标文件夹相关的网络访问限制已清理。" },
                { "log_verifying", "正在核验系统防火墙状态与规则列表..." },
                { "log_fw_warn", "[警告] 检测到部分系统防火墙配置未开启，规则可能不生效！" },
                { "log_tag_blocked", "[已拦截] " },
                { "log_tag_allow", "[可联网] " },
                { "log_tag_done", "[已禁止] " },
                { "log_summary", "汇总：共扫描 {0} 个程序，其中 {1} 个处于断网拦截状态。" },
                { "browse_desc", "请选择要控制网络访问的文件夹" }
            };

            // 2. 繁體中文（通用/港澳）
            i18n["zh-hk"] = new Dictionary<string, string>
            {
                { "win_title", "資料夾網絡存取控制器 v1.3.2" },
                { "title", "資料夾網絡存取控制" },
                { "sub", "批量隔離指定資料夾內所有可執行程式的入站及出站網絡連線" },
                { "drop_hint", "目標資料夾路徑（可直接將資料夾拖入此虛線框內，或貼上/瀏覽選擇）" },
                { "browse", "瀏覽..." },
                { "hist_label", "已斷網目錄：" },
                { "hist_empty", "（目前暫無生效中的斷網資料夾記錄）" },
                { "hist_pick", "選擇已斷網目錄以快速恢復或核驗（共 {0} 個）..." },
                { "btn_block", "禁止存取網絡" },
                { "btn_restore", "恢復網絡存取" },
                { "btn_verify", "驗證目前狀態" },
                { "log_title", "執行明細與狀態核驗" },
                { "fw_link", "開啟系統進階防火牆面板 ↗" },
                { "site_link", "官方網站 / GitHub ↗" },
                { "ready_log", "系統已就緒。請將目標資料夾拖入上方虛線框，或從下拉選單選擇已斷網目錄。" },
                { "badge_ready", "● 就緒" },
                { "badge_working", "● 處理中" },
                { "badge_restoring", "● 恢復中" },
                { "badge_checking", "● 檢測中" },
                { "badge_blocked", "● 已攔截" },
                { "badge_restored", "● 已恢復" },
                { "badge_verified", "● 已核驗" },
                { "badge_error", "● 出錯" },
                { "msg_tip", "提示" },
                { "msg_err", "錯誤" },
                { "msg_no_path", "請先拖入、貼上或選擇目標資料夾路徑！" },
                { "msg_bad_path", "找不到指定的資料夾，請檢查路徑是否正確！" },
                { "msg_no_fw", "無法啟動進階安全性 Windows 防火牆面板（wf.msc）。" },
                { "log_loaded", "已載入資料夾：" },
                { "log_file_parent", "偵測到檔案，已自動定位至所屬資料夾：" },
                { "log_scanning", "正在掃描資料夾：" },
                { "log_no_exe", "未在該資料夾及子資料夾中找到任何 .exe 可執行程式。" },
                { "log_found", "發現 {0} 個程式，正在寫入唯一雙向防火牆攔截規則..." },
                { "log_blocked_done", "完成：已成功為 {0} 個程式設定雙向斷網。" },
                { "log_restoring", "正在清理目標資料夾對應的防火牆限制規則..." },
                { "log_removed", "共清除 {0} 條防火牆封鎖規則。" },
                { "log_restored_done", "完成：目標資料夾相關的網絡存取限制已清理。" },
                { "log_verifying", "正在核驗系統防火牆狀態與規則清單..." },
                { "log_fw_warn", "[警告] 偵測到部分系統防火牆設定未開啟，規則可能無法生效！" },
                { "log_tag_blocked", "[已攔截] " },
                { "log_tag_allow", "[可連線] " },
                { "log_tag_done", "[已禁止] " },
                { "log_summary", "彙總：共掃描 {0} 個程式，其中 {1} 個處於斷網攔截狀態。" },
                { "browse_desc", "請選擇要控制網絡存取的資料夾" }
            };

            // 3. 臺灣正體（台灣習慣用語）
            i18n["zh-tw"] = new Dictionary<string, string>
            {
                { "win_title", "資料夾網路存取控制器 v1.3.2" },
                { "title", "資料夾網路存取控制" },
                { "sub", "批次隔離指定資料夾內所有執行檔的輸入與輸出網路連線" },
                { "drop_hint", "目標資料夾路徑（可直接將資料夾拖曳至此虛線框內，或貼上/瀏覽選取）" },
                { "browse", "瀏覽..." },
                { "hist_label", "已封鎖目錄：" },
                { "hist_empty", "（目前尚無生效中的封鎖資料夾紀錄）" },
                { "hist_pick", "選取已封鎖目錄以快速還原或驗證（共 {0} 個）..." },
                { "btn_block", "封鎖網路存取" },
                { "btn_restore", "還原網路存取" },
                { "btn_verify", "驗證目前狀態" },
                { "log_title", "執行明細與狀態驗證" },
                { "fw_link", "開啟 Windows 防火牆進階設定 ↗" },
                { "site_link", "官方網站 / GitHub ↗" },
                { "ready_log", "系統已就緒。請將目標資料夾拖曳至上方虛線框，或從下拉選單選取已封鎖目錄。" },
                { "badge_ready", "● 就緒" },
                { "badge_working", "● 處理中" },
                { "badge_restoring", "● 還原中" },
                { "badge_checking", "● 檢查中" },
                { "badge_blocked", "● 已封鎖" },
                { "badge_restored", "● 已還原" },
                { "badge_verified", "● 已驗證" },
                { "badge_error", "● 錯誤" },
                { "msg_tip", "提示" },
                { "msg_err", "錯誤" },
                { "msg_no_path", "請先拖曳、貼上或選取目標資料夾路徑！" },
                { "msg_bad_path", "找不到指定的資料夾，請檢查路徑是否正確！" },
                { "msg_no_fw", "無法啟動具有進階安全性的 Windows 防火牆（wf.msc）。" },
                { "log_loaded", "已載入資料夾：" },
                { "log_file_parent", "偵測到檔案，已自動定位至所屬資料夾：" },
                { "log_scanning", "正在掃描資料夾：" },
                { "log_no_exe", "在此資料夾及子資料夾中找不到任何 .exe 執行檔。" },
                { "log_found", "找到 {0} 個執行檔，正在寫入雙向防火牆封鎖規則..." },
                { "log_blocked_done", "完成：已成功為 {0} 個執行檔設定雙向封鎖。" },
                { "log_restoring", "正在清除目標資料夾對應的防火牆限制規則..." },
                { "log_removed", "共清除 {0} 條防火牆封鎖規則。" },
                { "log_restored_done", "完成：目標資料夾相關的網路存取限制已清除。" },
                { "log_verifying", "正在驗證系統防火牆狀態與規則清單..." },
                { "log_fw_warn", "[警告] 偵測到部分系統防火牆設定檔未開啟，規則可能無法生效！" },
                { "log_tag_blocked", "[已封鎖] " },
                { "log_tag_allow", "[可連線] " },
                { "log_tag_done", "[已封鎖] " },
                { "log_summary", "彙整：共掃描 {0} 個執行檔，其中 {1} 個處於封鎖狀態。" },
                { "browse_desc", "請選取要控制網路存取的資料夾" }
            };

            // 4. English
            i18n["en"] = new Dictionary<string, string>
            {
                { "win_title", "Folder Net Blocker v1.3.2" },
                { "title", "Folder Network Access Control" },
                { "sub", "Batch block inbound & outbound network access for all .exe files inside a folder" },
                { "drop_hint", "Target folder path (drag & drop folder here, paste path, or browse)" },
                { "browse", "Browse..." },
                { "hist_label", "Blocked dirs:" },
                { "hist_empty", "(No active blocked folders found)" },
                { "hist_pick", "Select a blocked folder to restore or verify ({0})..." },
                { "btn_block", "Block Network" },
                { "btn_restore", "Restore Network" },
                { "btn_verify", "Verify Status" },
                { "log_title", "Activity Log & Verification" },
                { "fw_link", "Open Windows Firewall ↗" },
                { "site_link", "Website / GitHub ↗" },
                { "ready_log", "Ready. Drag & drop a folder into the dashed box above, or pick from history." },
                { "badge_ready", "● Ready" },
                { "badge_working", "● Working" },
                { "badge_restoring", "● Restoring" },
                { "badge_checking", "● Checking" },
                { "badge_blocked", "● Blocked" },
                { "badge_restored", "● Restored" },
                { "badge_verified", "● Verified" },
                { "badge_error", "● Error" },
                { "msg_tip", "Notice" },
                { "msg_err", "Error" },
                { "msg_no_path", "Please drag, paste, or select a target folder path first!" },
                { "msg_bad_path", "The specified folder does not exist. Please check the path." },
                { "msg_no_fw", "Unable to launch Windows Firewall with Advanced Security (wf.msc)." },
                { "log_loaded", "Folder loaded: " },
                { "log_file_parent", "File detected, auto-selected parent folder: " },
                { "log_scanning", "Scanning folder: " },
                { "log_no_exe", "No .exe files found in this folder or its subfolders." },
                { "log_found", "Found {0} executable(s). Applying unique bi-directional block rules..." },
                { "log_blocked_done", "Done: Successfully blocked {0} executable(s)." },
                { "log_restoring", "Removing firewall block rules for the target folder..." },
                { "log_removed", "Removed {0} firewall block rule(s)." },
                { "log_restored_done", "Done: Network access restrictions for this folder have been cleared." },
                { "log_verifying", "Verifying Windows Firewall status and rules..." },
                { "log_fw_warn", "[Warning] Some Windows Firewall profiles are disabled; rules may not take effect!" },
                { "log_tag_blocked", "[Blocked] " },
                { "log_tag_allow", "[Allowed] " },
                { "log_tag_done", "[Blocked] " },
                { "log_summary", "Summary: Scanned {0} executable(s), {1} currently blocked." },
                { "browse_desc", "Select the folder to control network access" }
            };

            // 5. 日本語
            i18n["ja"] = new Dictionary<string, string>
            {
                { "win_title", "フォルダ通信遮断ツール v1.3.2" },
                { "title", "フォルダ通信アクセス制御" },
                { "sub", "指定フォルダ内のすべての .exe の送受信通信を一括でブロックします" },
                { "drop_hint", "対象フォルダパス（ここにドラッグ＆ドロップ、貼り付け、または参照）" },
                { "browse", "参照..." },
                { "hist_label", "遮断履歴:" },
                { "hist_empty", "（現在有効な遮断フォルダはありません）" },
                { "hist_pick", "履歴からフォルダを選択（計 {0} 件）..." },
                { "btn_block", "通信を遮断" },
                { "btn_restore", "通信を復元" },
                { "btn_verify", "状態を確認" },
                { "log_title", "実行ログと状態確認" },
                { "fw_link", "ファイアウォール詳細を開く ↗" },
                { "site_link", "公式サイト / GitHub ↗" },
                { "ready_log", "準備完了。フォルダを上の点線枠にドロップするか、履歴から選択してください。" },
                { "badge_ready", "● 待機中" },
                { "badge_working", "● 処理中" },
                { "badge_restoring", "● 復元中" },
                { "badge_checking", "● 確認中" },
                { "badge_blocked", "● 遮断済" },
                { "badge_restored", "● 復元済" },
                { "badge_verified", "● 確認済" },
                { "badge_error", "● エラー" },
                { "msg_tip", "確認" },
                { "msg_err", "エラー" },
                { "msg_no_path", "先に対象フォルダのパスを指定してください。" },
                { "msg_bad_path", "指定されたフォルダが見つかりません。" },
                { "msg_no_fw", "Windows ファイアウォール (wf.msc) を起動できませんでした。" },
                { "log_loaded", "フォルダを読み込みました: " },
                { "log_file_parent", "ファイルを検出したため親フォルダを選択しました: " },
                { "log_scanning", "フォルダをスキャン中: " },
                { "log_no_exe", ".exe ファイルが見つかりませんでした。" },
                { "log_found", "{0} 個の実行ファイルを検出しました。双方向遮断規則を適用中..." },
                { "log_blocked_done", "完了: {0} 個の実行ファイルの通信を遮断しました。" },
                { "log_restoring", "対象フォルダのファイアウォール規則を削除中..." },
                { "log_removed", "{0} 件の遮断規則を削除しました。" },
                { "log_restored_done", "完了: 対象フォルダの通信制限を解除しました。" },
                { "log_verifying", "ファイアウォール状態と規則を確認中..." },
                { "log_fw_warn", "[警告] 一部のファイアウォールプロファイルが無効です。" },
                { "log_tag_blocked", "[遮断済] " },
                { "log_tag_allow", "[許可中] " },
                { "log_tag_done", "[遮断済] " },
                { "log_summary", "集計: 計 {0} 個中、{1} 個が遮断状態です。" },
                { "browse_desc", "通信を制御するフォルダを選択してください" }
            };

            // 6. 한국어
            i18n["ko"] = new Dictionary<string, string>
            {
                { "win_title", "폴더 네트워크 차단기 v1.3.2" },
                { "title", "폴더 네트워크 액세스 제어" },
                { "sub", "지정한 폴더 내 모든 .exe 파일의 인바운드 및 아웃바운드 통신을 일괄 차단합니다" },
                { "drop_hint", "대상 폴더 경로 (여기에 드래그 앤 드롭, 붙여넣기 또는 찾아보기)" },
                { "browse", "찾아보기..." },
                { "hist_label", "차단 기록:" },
                { "hist_empty", "(현재 활성화된 차단 폴더 기록이 없습니다)" },
                { "hist_pick", "기록에서 폴더 선택 (총 {0}개)..." },
                { "btn_block", "네트워크 차단" },
                { "btn_restore", "네트워크 복구" },
                { "btn_verify", "상태 확인" },
                { "log_title", "실행 로그 및 상태 확인" },
                { "fw_link", "Windows 방화벽 열기 ↗" },
                { "site_link", "공식 웹사이트 / GitHub ↗" },
                { "ready_log", "준비 완료. 폴더를 위 점선 상자에 드롭하거나 기록에서 선택하세요." },
                { "badge_ready", "● 준비" },
                { "badge_working", "● 처리 중" },
                { "badge_restoring", "● 복구 중" },
                { "badge_checking", "● 확인 중" },
                { "badge_blocked", "● 차단됨" },
                { "badge_restored", "● 복구됨" },
                { "badge_verified", "● 확인됨" },
                { "badge_error", "● 오류" },
                { "msg_tip", "알림" },
                { "msg_err", "오류" },
                { "msg_no_path", "먼저 대상 폴더 경로를 지정하세요!" },
                { "msg_bad_path", "지정한 폴더를 찾을 수 없습니다." },
                { "msg_no_fw", "Windows 방화벽 (wf.msc)을 실행할 수 없습니다." },
                { "log_loaded", "폴더 로드됨: " },
                { "log_file_parent", "파일 감지됨, 상위 폴더 자동 선택: " },
                { "log_scanning", "폴더 스캔 중: " },
                { "log_no_exe", "이 폴더에서 .exe 파일을 찾을 수 없습니다." },
                { "log_found", "{0}개의 실행 파일 발견. 양방향 차단 규칙 적용 중..." },
                { "log_blocked_done", "완료: {0}개의 실행 파일을 차단했습니다." },
                { "log_restoring", "대상 폴더의 방화벽 차단 규칙 제거 중..." },
                { "log_removed", "{0}개의 방화벽 차단 규칙이 제거되었습니다." },
                { "log_restored_done", "완료: 대상 폴더의 네트워크 제한이 해제되었습니다." },
                { "log_verifying", "방화벽 상태 및 규칙 확인 중..." },
                { "log_fw_warn", "[경고] 일부 방화벽 프로필이 비활성화되어 있습니다!" },
                { "log_tag_blocked", "[차단됨] " },
                { "log_tag_allow", "[허용됨] " },
                { "log_tag_done", "[차단됨] " },
                { "log_summary", "요약: 총 {0}개 중 {1}개 차단됨." },
                { "browse_desc", "네트워크를 제어할 폴더를 선택하세요" }
            };

            // 7. Deutsch
            i18n["de"] = new Dictionary<string, string>
            {
                { "win_title", "Folder Net Blocker v1.3.2" },
                { "title", "Ordner-Netzwerksteuerung" },
                { "sub", "Blockiert ein- und ausgehenden Datenverkehr für alle .exe-Dateien im Ordner" },
                { "drop_hint", "Zielordnerpfad (Ordner hierher ziehen, einfügen oder auswählen)" },
                { "browse", "Durchsuchen" },
                { "hist_label", "Blockierte:" },
                { "hist_empty", "(Keine aktiven blockierten Ordner gefunden)" },
                { "hist_pick", "Blockierten Ordner auswählen ({0})..." },
                { "btn_block", "Netzwerk sperren" },
                { "btn_restore", "Wiederherstellen" },
                { "btn_verify", "Status prüfen" },
                { "log_title", "Protokoll & Überprüfung" },
                { "fw_link", "Windows-Firewall öffnen ↗" },
                { "site_link", "Website / GitHub ↗" },
                { "ready_log", "Bereit. Ziehen Sie einen Ordner in den Rahmen oben oder wählen Sie aus dem Verlauf." },
                { "badge_ready", "● Bereit" },
                { "badge_working", "● Läuft" },
                { "badge_restoring", "● Löscht" },
                { "badge_checking", "● Prüft" },
                { "badge_blocked", "● Gesperrt" },
                { "badge_restored", "● Frei" },
                { "badge_verified", "● Geprüft" },
                { "badge_error", "● Fehler" },
                { "msg_tip", "Hinweis" },
                { "msg_err", "Fehler" },
                { "msg_no_path", "Bitte geben Sie zuerst einen Zielordner an!" },
                { "msg_bad_path", "Der angegebene Ordner wurde nicht gefunden." },
                { "msg_no_fw", "Windows-Firewall (wf.msc) konnte nicht gestartet werden." },
                { "log_loaded", "Ordner geladen: " },
                { "log_file_parent", "Datei erkannt, übergeordneter Ordner gewählt: " },
                { "log_scanning", "Ordner wird durchsucht: " },
                { "log_no_exe", "Keine .exe-Dateien in diesem Ordner gefunden." },
                { "log_found", "{0} Programm(e) gefunden. Regeln werden erstellt..." },
                { "log_blocked_done", "Fertig: {0} Programm(e) erfolgreich blockiert." },
                { "log_restoring", "Firewall-Regeln werden entfernt..." },
                { "log_removed", "{0} Firewall-Regel(n) entfernt." },
                { "log_restored_done", "Fertig: Netzwerkbeschränkungen wurden aufgehoben." },
                { "log_verifying", "Firewall-Status und Regeln werden geprüft..." },
                { "log_fw_warn", "[Warnung] Einige Firewall-Profile sind deaktiviert!" },
                { "log_tag_blocked", "[Gesperrt] " },
                { "log_tag_allow", "[Erlaubt] " },
                { "log_tag_done", "[Gesperrt] " },
                { "log_summary", "Gesamt: {0} geprüft, {1} aktuell blockiert." },
                { "browse_desc", "Wählen Sie den gewünschten Ordner aus" }
            };

            // 8. Español
            i18n["es"] = new Dictionary<string, string>
            {
                { "win_title", "Folder Net Blocker v1.3.2" },
                { "title", "Control de Red por Carpeta" },
                { "sub", "Bloquea el acceso entrante y saliente de todos los .exe en una carpeta" },
                { "drop_hint", "Ruta de la carpeta (arrastra aquí, pega la ruta o examina)" },
                { "browse", "Examinar" },
                { "hist_label", "Bloqueadas:" },
                { "hist_empty", "(No hay carpetas bloqueadas activas)" },
                { "hist_pick", "Selecciona una carpeta bloqueada ({0})..." },
                { "btn_block", "Bloquear Red" },
                { "btn_restore", "Restaurar Red" },
                { "btn_verify", "Verificar Estado" },
                { "log_title", "Registro y Verificación" },
                { "fw_link", "Abrir Firewall de Windows ↗" },
                { "site_link", "Sitio web / GitHub ↗" },
                { "ready_log", "Listo. Arrastra una carpeta al recuadro superior o elige del historial." },
                { "badge_ready", "● Listo" },
                { "badge_working", "● Procesando" },
                { "badge_restoring", "● Limpiando" },
                { "badge_checking", "● Verificando" },
                { "badge_blocked", "● Bloqueado" },
                { "badge_restored", "● Restaurado" },
                { "badge_verified", "● Verificado" },
                { "badge_error", "● Error" },
                { "msg_tip", "Aviso" },
                { "msg_err", "Error" },
                { "msg_no_path", "¡Primero arrastra, pega o selecciona una carpeta!" },
                { "msg_bad_path", "No se encontró la carpeta especificada." },
                { "msg_no_fw", "No se pudo abrir el Firewall de Windows (wf.msc)." },
                { "log_loaded", "Carpeta cargada: " },
                { "log_file_parent", "Archivo detectado, carpeta principal elegida: " },
                { "log_scanning", "Escaneando carpeta: " },
                { "log_no_exe", "No se encontraron archivos .exe en esta carpeta." },
                { "log_found", "Se encontraron {0} ejecutables. Aplicando reglas..." },
                { "log_blocked_done", "Listo: Se bloquearon {0} ejecutable(s)." },
                { "log_restoring", "Eliminando reglas de bloqueo del Firewall..." },
                { "log_removed", "Se eliminaron {0} regla(s) del Firewall." },
                { "log_restored_done", "Listo: Restricciones de red eliminadas." },
                { "log_verifying", "Verificando estado del Firewall y reglas..." },
                { "log_fw_warn", "[Aviso] ¡Algunos perfiles del Firewall están desactivados!" },
                { "log_tag_blocked", "[Bloqueado] " },
                { "log_tag_allow", "[Permitido] " },
                { "log_tag_done", "[Bloqueado] " },
                { "log_summary", "Resumen: {0} escaneados, {1} bloqueados." },
                { "browse_desc", "Selecciona la carpeta para controlar el acceso" }
            };
        }

        private string T(string key)
        {
            if (i18n.ContainsKey(currentLang) && i18n[currentLang].ContainsKey(key))
                return i18n[currentLang][key];
            return i18n["en"].ContainsKey(key) ? i18n["en"][key] : key;
        }

        private void ApplyLanguage()
        {
            this.Text = T("win_title");
            lblTitle.Text = T("title");
            lblSub.Text = T("sub");
            lblDropHint.Text = T("drop_hint");
            btnBrowse.Text = T("browse");
            lblHist.Text = T("hist_label");
            btnBlock.Text = T("btn_block");
            btnRestore.Text = T("btn_restore");
            btnVerify.Text = T("btn_verify");
            lblLogTitle.Text = T("log_title");
            lnkFirewall.Text = T("fw_link");
            lnkWebsite.Text = T("site_link");

            // 动态右对齐链接文字
            lnkFirewall.Location = new Point(cardLog.Width - lnkFirewall.PreferredWidth - 18, 13);
            lnkWebsite.Location = new Point(cardLog.Right - lnkWebsite.PreferredWidth - 2, 626);

            // 动态刷新历史下拉框语言
            UpdateHistoryComboDisplay();

            // 如果当前日志框处于初始就绪状态，同步切换初始提示语言
            if (isInitLog || rtbLog.TextLength == 0)
            {
                rtbLog.Clear();
                AppendColorLog(T("ready_log"), Color.FromArgb(100, 116, 139));
                isInitLog = true;
            }

            if (!isBusy)
            {
                SetBadge(T("badge_ready"), Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231));
            }
        }

        private void UpdateHistoryComboDisplay()
        {
            int prevIdx = cmbHistory.SelectedIndex;
            cmbHistory.Items.Clear();
            if (cachedFolders.Count == 0)
            {
                cmbHistory.Items.Add(T("hist_empty"));
            }
            else
            {
                cmbHistory.Items.Add(string.Format(T("hist_pick"), cachedFolders.Count));
                foreach (string f in cachedFolders) cmbHistory.Items.Add(f);
            }
            cmbHistory.SelectedIndex = (prevIdx >= 0 && prevIdx < cmbHistory.Items.Count) ? prevIdx : 0;
        }

        private void InitializeModernUI()
        {
            lblTitle = new Label();
            lblTitle.UseMnemonic = false;
            lblTitle.Font = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(30, 22);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            lblSub = new Label();
            lblSub.UseMnemonic = false;
            lblSub.Font = new Font("Microsoft YaHei UI", 9f);
            lblSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblSub.Location = new Point(31, 62);
            lblSub.AutoSize = true;
            this.Controls.Add(lblSub);

            // 右上角语言切换下拉框（8 种语言）
            cmbLang = new ComboBox();
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.FlatStyle = FlatStyle.Flat;
            cmbLang.BackColor = Color.White;
            cmbLang.ForeColor = Color.FromArgb(51, 65, 85);
            cmbLang.Font = new Font("Microsoft YaHei UI", 8.5f);
            cmbLang.Size = new Size(116, 28);
            cmbLang.Location = new Point(496, 24);
            cmbLang.Items.AddRange(new object[] { "简体中文", "繁體中文", "臺灣正體", "English", "日本語", "한국어", "Deutsch", "Español" });
            cmbLang.SelectedIndexChanged += (s, e) =>
            {
                string[] codes = { "zh", "zh-hk", "zh-tw", "en", "ja", "ko", "de", "es" };
                if (cmbLang.SelectedIndex >= 0)
                {
                    currentLang = codes[cmbLang.SelectedIndex];
                    ApplyLanguage();
                }
            };
            this.Controls.Add(cmbLang);

            badgeStatus = new PillBadge();
            badgeStatus.Location = new Point(622, 24);
            badgeStatus.Size = new Size(108, 28);
            this.Controls.Add(badgeStatus);

            // 1. 目标文件夹卡片
            cardInput = new RoundedPanel();
            cardInput.Location = new Point(30, 104);
            cardInput.Size = new Size(700, 160);
            cardInput.DashedBorder = true;
            cardInput.BorderColor = Color.FromArgb(148, 163, 184);
            cardInput.AllowDrop = true;
            this.Controls.Add(cardInput);

            lblDropHint = new Label();
            lblDropHint.UseMnemonic = false;
            lblDropHint.Font = new Font("Microsoft YaHei UI", 9f);
            lblDropHint.ForeColor = Color.FromArgb(71, 85, 105);
            lblDropHint.Location = new Point(20, 16);
            lblDropHint.AutoSize = true;
            cardInput.Controls.Add(lblDropHint);

            RoundedPanel inputWrapper = new RoundedPanel();
            inputWrapper.Location = new Point(20, 48);
            inputWrapper.Size = new Size(512, 44);
            inputWrapper.CornerRadius = 6;
            inputWrapper.BackColor = Color.FromArgb(241, 245, 249);
            inputWrapper.BorderColor = Color.FromArgb(203, 213, 225);
            cardInput.Controls.Add(inputWrapper);

            txtPath = new TextBox();
            txtPath.BorderStyle = BorderStyle.None;
            txtPath.BackColor = Color.FromArgb(241, 245, 249);
            txtPath.ForeColor = Color.FromArgb(30, 41, 59);
            txtPath.Font = new Font("Microsoft YaHei UI", 9.5f);
            txtPath.Location = new Point(12, 12);
            txtPath.Size = new Size(488, 22);
            inputWrapper.Controls.Add(txtPath);

            btnBrowse = new ModernButton();
            btnBrowse.Location = new Point(544, 48);
            btnBrowse.Size = new Size(136, 44);
            btnBrowse.NormalColor = Color.White;
            btnBrowse.HoverColor = Color.FromArgb(241, 245, 249);
            btnBrowse.ForeColor = Color.FromArgb(51, 65, 85);
            btnBrowse.BorderCol = Color.FromArgb(203, 213, 225);
            btnBrowse.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            btnBrowse.Click += BtnBrowse_Click;
            cardInput.Controls.Add(btnBrowse);

            lblHist = new Label();
            lblHist.UseMnemonic = false;
            lblHist.Font = new Font("Microsoft YaHei UI", 8.5f);
            lblHist.ForeColor = Color.FromArgb(100, 116, 139);
            lblHist.Location = new Point(20, 112);
            lblHist.AutoSize = true;
            cardInput.Controls.Add(lblHist);

            cmbHistory = new ComboBox();
            cmbHistory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistory.FlatStyle = FlatStyle.Flat;
            cmbHistory.BackColor = Color.FromArgb(248, 250, 252);
            cmbHistory.ForeColor = Color.FromArgb(51, 65, 85);
            cmbHistory.Font = new Font("Microsoft YaHei UI", 8.5f);
            cmbHistory.Location = new Point(136, 108);
            cmbHistory.Size = new Size(544, 28);
            cmbHistory.SelectedIndexChanged += (s, e) =>
            {
                if (cmbHistory.SelectedIndex > 0)
                {
                    txtPath.Text = cmbHistory.SelectedItem.ToString();
                }
            };
            cardInput.Controls.Add(cmbHistory);

            // 2. 三大操作按钮区
            btnBlock = new ModernButton();
            btnBlock.Location = new Point(30, 282);
            btnBlock.Size = new Size(220, 46);
            btnBlock.NormalColor = Color.FromArgb(220, 38, 38);
            btnBlock.HoverColor = Color.FromArgb(185, 28, 28);
            btnBlock.ForeColor = Color.White;
            btnBlock.Click += BtnBlock_Click;
            this.Controls.Add(btnBlock);

            btnRestore = new ModernButton();
            btnRestore.Location = new Point(270, 282);
            btnRestore.Size = new Size(220, 46);
            btnRestore.NormalColor = Color.FromArgb(22, 163, 74);
            btnRestore.HoverColor = Color.FromArgb(21, 128, 61);
            btnRestore.ForeColor = Color.White;
            btnRestore.Click += BtnRestore_Click;
            this.Controls.Add(btnRestore);

            btnVerify = new ModernButton();
            btnVerify.Location = new Point(510, 282);
            btnVerify.Size = new Size(220, 46);
            btnVerify.NormalColor = Color.FromArgb(37, 99, 235);
            btnVerify.HoverColor = Color.FromArgb(29, 78, 216);
            btnVerify.ForeColor = Color.White;
            btnVerify.Click += BtnVerify_Click;
            this.Controls.Add(btnVerify);

            // 3. 底部结果日志卡片
            cardLog = new RoundedPanel();
            cardLog.Location = new Point(30, 346);
            cardLog.Size = new Size(700, 260);
            cardLog.CornerRadius = 10;
            cardLog.BackColor = Color.White;
            cardLog.BorderColor = Color.FromArgb(226, 232, 240);
            this.Controls.Add(cardLog);

            lblLogTitle = new Label();
            lblLogTitle.UseMnemonic = false;
            lblLogTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            lblLogTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLogTitle.Location = new Point(18, 12);
            lblLogTitle.AutoSize = true;
            cardLog.Controls.Add(lblLogTitle);

            lnkFirewall = new LinkLabel();
            lnkFirewall.Font = new Font("Microsoft YaHei UI", 8.5f);
            lnkFirewall.LinkColor = Color.FromArgb(37, 99, 235);
            lnkFirewall.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            lnkFirewall.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkFirewall.AutoSize = true;
            lnkFirewall.LinkClicked += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo("wf.msc") { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show(T("msg_no_fw"), T("msg_tip"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            cardLog.Controls.Add(lnkFirewall);

            rtbLog = new RichTextBox();
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.BackColor = Color.White;
            rtbLog.ForeColor = Color.FromArgb(51, 65, 85);
            rtbLog.Font = new Font("Microsoft YaHei UI", 9f);
            rtbLog.Location = new Point(18, 40);
            rtbLog.Size = new Size(664, 204);
            rtbLog.ReadOnly = true;
            cardLog.Controls.Add(rtbLog);

            // 4. 极简底部版权与官网链接栏
            lblFooterCopy = new Label();
            lblFooterCopy.UseMnemonic = false;
            lblFooterCopy.Text = "© 2026 ASK.MILLER · v1.3.2.0";
            lblFooterCopy.Font = new Font("Microsoft YaHei UI", 8.5f);
            lblFooterCopy.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterCopy.Location = new Point(32, 626);
            lblFooterCopy.AutoSize = true;
            this.Controls.Add(lblFooterCopy);

            lnkWebsite = new LinkLabel();
            lnkWebsite.UseMnemonic = false;
            lnkWebsite.Font = new Font("Microsoft YaHei UI", 8.5f);
            lnkWebsite.LinkColor = Color.FromArgb(100, 116, 139);
            lnkWebsite.ActiveLinkColor = Color.FromArgb(37, 99, 235);
            lnkWebsite.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkWebsite.AutoSize = true;
            lnkWebsite.LinkClicked += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo(OFFICIAL_SITE_URL) { UseShellExecute = true });
                }
                catch { }
            };
            this.Controls.Add(lnkWebsite);

            this.DragEnter += Form_DragEnter;
            this.DragDrop += Form_DragDrop;
            cardInput.DragEnter += Form_DragEnter;
            cardInput.DragDrop += Form_DragDrop;
        }

        private void SetBusyState(bool busy)
        {
            isBusy = busy;
            btnBlock.Enabled = !busy;
            btnRestore.Enabled = !busy;
            btnVerify.Enabled = !busy;
            btnBrowse.Enabled = !busy;
            cmbLang.Enabled = !busy;
        }

        private void SetBadge(string text, Color fore, Color back)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((Action)(() => SetBadge(text, fore, back)));
                return;
            }
            badgeStatus.Text = text;
            badgeStatus.PillForeColor = fore;
            badgeStatus.PillBackColor = back;
            badgeStatus.Invalidate();
        }

        private void AppendColorLog(string text, Color color)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((Action)(() => AppendColorLog(text, color)));
                return;
            }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(text + Environment.NewLine);
            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private void RefreshBlockedHistoryAsync()
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    string script =
                        "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8;" +
                        "$rules = Get-NetFirewallRule -DisplayName 'Block_Folder_*' -ErrorAction SilentlyContinue | Where-Object { $_.Enabled -eq 'True' -and $_.Action -eq 'Block' };" +
                        "if ($rules) {" +
                        "  $paths = ($rules | Get-NetFirewallApplicationFilter).Program | Where-Object { $_ -and $_ -ne 'Any' };" +
                        "  $dirs = $paths | ForEach-Object { Split-Path -Path $_ -Parent } | Sort-Object -Unique;" +
                        "  $dirs | ForEach-Object { Write-Output $_ }" +
                        "}";

                    string raw = RunPowerShell(script).Trim();
                    List<string> folders = new List<string>();
                    foreach (string line in raw.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string clean = line.Trim();
                        if (!string.IsNullOrEmpty(clean) && !folders.Contains(clean))
                        {
                            folders.Add(clean);
                        }
                    }

                    this.BeginInvoke((Action)(() =>
                    {
                        cachedFolders = folders;
                        UpdateHistoryComboDisplay();
                    }));
                }
                catch { }
            });
        }

        private void Form_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                cardInput.BorderColor = Color.FromArgb(37, 99, 235);
                cardInput.BackColor = Color.FromArgb(239, 246, 255);
                cardInput.Invalidate();
            }
        }

        private void Form_DragDrop(object sender, DragEventArgs e)
        {
            cardInput.BorderColor = Color.FromArgb(148, 163, 184);
            cardInput.BackColor = Color.White;
            cardInput.Invalidate();

            string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (paths != null && paths.Length > 0)
            {
                isInitLog = false;
                string dropped = paths[0];
                if (Directory.Exists(dropped))
                {
                    txtPath.Text = dropped;
                    AppendColorLog(T("log_loaded") + dropped, Color.FromArgb(37, 99, 235));
                }
                else if (File.Exists(dropped))
                {
                    string parentDir = Path.GetDirectoryName(dropped);
                    txtPath.Text = parentDir;
                    AppendColorLog(T("log_file_parent") + parentDir, Color.FromArgb(37, 99, 235));
                }
            }
        }

        private string GetValidDir()
        {
            string dir = txtPath.Text.Trim().Trim('"').TrimEnd('\\');
            if (string.IsNullOrWhiteSpace(dir))
            {
                MessageBox.Show(T("msg_no_path"), T("msg_tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (!Directory.Exists(dir))
            {
                MessageBox.Show(T("msg_bad_path"), T("msg_err"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            txtPath.Text = dir;
            return dir;
        }

        private string RunPowerShell(string psCommand)
        {
            byte[] bytes = System.Text.Encoding.Unicode.GetBytes(psCommand);
            string encoded = Convert.ToBase64String(bytes);

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "powershell.exe";
            psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + encoded;
            psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.StandardOutputEncoding = System.Text.Encoding.UTF8;

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();
                return output;
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = T("browse_desc");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnBlock_Click(object sender, EventArgs e)
        {
            if (isBusy) return;
            string dir = GetValidDir();
            if (dir == null) return;

            isInitLog = false;
            rtbLog.Clear();
            SetBusyState(true);
            SetBadge(T("badge_working"), Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199));
            AppendColorLog(T("log_scanning") + dir, Color.FromArgb(71, 85, 105));

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    string[] exes = Directory.GetFiles(dir, "*.exe", SearchOption.AllDirectories);
                    if (exes.Length == 0)
                    {
                        AppendColorLog(T("log_no_exe"), Color.FromArgb(217, 119, 6));
                        SetBadge(T("badge_ready"), Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231));
                        return;
                    }

                    AppendColorLog(string.Format(T("log_found"), exes.Length), Color.FromArgb(37, 99, 235));

                    string safeDir = dir.Replace("'", "''");
                    string script = string.Format(
                        "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8;" +
                        "$md5 = [System.Security.Cryptography.MD5]::Create();" +
                        "$exes = Get-ChildItem -LiteralPath '{0}' -Filter '*.exe' -Recurse -File -ErrorAction SilentlyContinue;" +
                        "foreach ($exe in $exes) {{" +
                        "  $hashBytes = $md5.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($exe.FullName.ToLower()));" +
                        "  $shortHash = ([System.BitConverter]::ToString($hashBytes)).Replace('-', '').Substring(0, 8);" +
                        "  $ruleOut = 'Block_Folder_Out_' + $exe.Name + '_' + $shortHash;" +
                        "  $ruleIn  = 'Block_Folder_In_' + $exe.Name + '_' + $shortHash;" +
                        "  Remove-NetFirewallRule -DisplayName $ruleOut -ErrorAction SilentlyContinue;" +
                        "  Remove-NetFirewallRule -DisplayName $ruleIn -ErrorAction SilentlyContinue;" +
                        "  New-NetFirewallRule -DisplayName $ruleOut -Direction Outbound -Program $exe.FullName -Action Block -Profile Any | Out-Null;" +
                        "  New-NetFirewallRule -DisplayName $ruleIn -Direction Inbound -Program $exe.FullName -Action Block -Profile Any | Out-Null;" +
                        "  Write-Output $exe.Name;" +
                        "}}", safeDir);

                    string result = RunPowerShell(script).Trim();
                    foreach (string line in result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        AppendColorLog(T("log_tag_done") + line, Color.FromArgb(220, 38, 38));
                    }
                    AppendColorLog(string.Format(T("log_blocked_done"), exes.Length), Color.FromArgb(15, 23, 42));
                    SetBadge(T("badge_blocked"), Color.FromArgb(220, 38, 38), Color.FromArgb(254, 226, 226));
                    RefreshBlockedHistoryAsync();
                }
                catch (Exception ex)
                {
                    AppendColorLog("[Error] " + ex.Message, Color.FromArgb(220, 38, 38));
                    SetBadge(T("badge_error"), Color.FromArgb(220, 38, 38), Color.FromArgb(254, 226, 226));
                }
                finally
                {
                    this.BeginInvoke((Action)(() => SetBusyState(false)));
                }
            });
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            if (isBusy) return;
            string dir = txtPath.Text.Trim().Trim('"').TrimEnd('\\');
            if (string.IsNullOrWhiteSpace(dir))
            {
                MessageBox.Show(T("msg_no_path"), T("msg_tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isInitLog = false;
            rtbLog.Clear();
            SetBusyState(true);
            SetBadge(T("badge_restoring"), Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199));
            AppendColorLog(T("log_restoring"), Color.FromArgb(71, 85, 105));

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    string safeDir = dir.ToLower().Replace("'", "''");
                    string script = string.Format(
                        "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8;" +
                        "$prefix = '{0}\\';" +
                        "$allFilters = Get-NetFirewallApplicationFilter | Where-Object {{ $_.Program -ne 'Any' -and $_.Program.ToLower().StartsWith($prefix) }};" +
                        "$removed = 0;" +
                        "foreach ($f in $allFilters) {{" +
                        "  $r = $f | Get-NetFirewallRule;" +
                        "  if ($r.Action -eq 'Block' -and $r.DisplayName.StartsWith('Block_Folder_')) {{" +
                        "    Remove-NetFirewallRule -Name $r.Name -ErrorAction SilentlyContinue; $removed++;" +
                        "  }}" +
                        "}};" +
                        "Write-Output $removed;", safeDir);

                    string result = RunPowerShell(script).Trim();
                    AppendColorLog(string.Format(T("log_removed"), result), Color.FromArgb(22, 163, 74));
                    AppendColorLog(T("log_restored_done"), Color.FromArgb(15, 23, 42));
                    SetBadge(T("badge_restored"), Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231));
                    RefreshBlockedHistoryAsync();
                }
                catch (Exception ex)
                {
                    AppendColorLog("[Error] " + ex.Message, Color.FromArgb(220, 38, 38));
                    SetBadge(T("badge_error"), Color.FromArgb(220, 38, 38), Color.FromArgb(254, 226, 226));
                }
                finally
                {
                    this.BeginInvoke((Action)(() => SetBusyState(false)));
                }
            });
        }

        private void BtnVerify_Click(object sender, EventArgs e)
        {
            if (isBusy) return;
            string dir = GetValidDir();
            if (dir == null) return;

            isInitLog = false;
            rtbLog.Clear();
            SetBusyState(true);
            SetBadge(T("badge_checking"), Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254));
            AppendColorLog(T("log_verifying"), Color.FromArgb(71, 85, 105));

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    string safeDir = dir.Replace("'", "''");
                    string script = string.Format(
                        "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8;" +
                        "$fwOff = Get-NetFirewallProfile | Where-Object {{ $_.Enabled -eq $false }};" +
                        "if ($fwOff) {{ Write-Output 'WARN_FW_OFF' }};" +
                        "$rules = Get-NetFirewallRule -DisplayName 'Block_Folder_*' -ErrorAction SilentlyContinue | Where-Object {{ $_.Enabled -eq 'True' -and $_.Action -eq 'Block' }};" +
                        "$blockedPaths = @();" +
                        "if ($rules) {{ $blockedPaths = ($rules | Get-NetFirewallApplicationFilter).Program | ForEach-Object {{ $_.ToLower() }} }};" +
                        "$exes = Get-ChildItem -LiteralPath '{0}' -Filter '*.exe' -Recurse -File -ErrorAction SilentlyContinue;" +
                        "$blockedCount = 0;" +
                        "foreach ($exe in $exes) {{" +
                        "  if ($blockedPaths -contains $exe.FullName.ToLower()) {{ Write-Output ('B|' + $exe.Name); $blockedCount++; }}" +
                        "  else {{ Write-Output ('A|' + $exe.Name); }}" +
                        "}};" +
                        "Write-Output ('S|' + $exes.Count + '|' + $blockedCount);", safeDir);

                    string result = RunPowerShell(script).Trim();
                    foreach (string line in result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (line == "WARN_FW_OFF")
                            AppendColorLog(T("log_fw_warn"), Color.FromArgb(220, 38, 38));
                        else if (line.StartsWith("B|"))
                            AppendColorLog(T("log_tag_blocked") + line.Substring(2), Color.FromArgb(22, 163, 74));
                        else if (line.StartsWith("A|"))
                            AppendColorLog(T("log_tag_allow") + line.Substring(2), Color.FromArgb(220, 38, 38));
                        else if (line.StartsWith("S|"))
                        {
                            string[] parts = line.Split('|');
                            if (parts.Length == 3)
                                AppendColorLog(string.Format(T("log_summary"), parts[1], parts[2]), Color.FromArgb(15, 23, 42));
                        }
                    }
                    SetBadge(T("badge_verified"), Color.FromArgb(37, 99, 235), Color.FromArgb(219, 234, 254));
                }
                catch (Exception ex)
                {
                    AppendColorLog("[Error] " + ex.Message, Color.FromArgb(220, 38, 38));
                    SetBadge(T("badge_error"), Color.FromArgb(220, 38, 38), Color.FromArgb(254, 226, 226));
                }
                finally
                {
                    this.BeginInvoke((Action)(() => SetBusyState(false)));
                }
            });
        }

        [STAThread]
        static void Main()
        {
            try
            {
                SetProcessDpiAwareness(2);
            }
            catch
            {
                try { SetProcessDPIAware(); } catch { }
            }

            WindowsIdentity id = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(id);
            if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
            {
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.UseShellExecute = true;
                    startInfo.WorkingDirectory = Environment.CurrentDirectory;
                    startInfo.FileName = Application.ExecutablePath;
                    startInfo.Verb = "runas";
                    Process.Start(startInfo);
                }
                catch { }
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
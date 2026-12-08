using System.Diagnostics;

namespace WinFormsStudy.Projects
{
    // 13. 미니 프로젝트: 파일 탐색기 (읽기 전용 — 지우기·이름 바꾸기 기능은 일부러 없음)
    //
    //   왼쪽 TreeView   : 폴더 트리. 펼칠 때 그 아래 폴더를 읽어 옴 (tvFolders_BeforeExpand)
    //   오른쪽 ListView : 폴더 내용. 보기 방식 4가지, 머리글 클릭하면 정렬 (lvFiles_ColumnClick)
    //   가운데 막대      : SplitContainer — 끌어서 왼쪽/오른쪽 크기 조절
    //   위 ToolStrip    : 뒤로, 위로, 주소창, 보기 방식, 숨김 파일
    //   우클릭 메뉴      : ContextMenuStrip (열기, 경로 복사, Windows 탐색기에서 보기)
    public partial class ExplorerForm : Form
    {
        readonly Stack<string> _history = new();   // 뒤로 가기용: 지나온 폴더를 쌓아 둠
        string _current = "";

        public ExplorerForm() : this(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)) { }

        public ExplorerForm(string startFolder)
        {
            InitializeComponent();

            // 아이콘은 Windows가 가진 기본 아이콘을 빌려 씀 (폴더, 드라이브)
            AddIcon("folder", SystemIcons.GetStockIcon(StockIconId.Folder));
            AddIcon("drive", SystemIcons.GetStockIcon(StockIconId.DriveFixed));
            AddIcon("file", SystemIcons.GetStockIcon(StockIconId.DocumentNoAssociation));

            lvFiles.ListViewItemSorter = new FileListSorter();   // 정렬 규칙 (아래 클래스, 속성 창에는 없음)
            cboView.SelectedIndex = 0;
            BuildTree();
            Navigate(startFolder);
        }

        void AddIcon(string key, Icon icon)
        {
            imlSmall.Images.Add(key, icon);   // ImageList가 크기(16, 32)에 맞게 줄여서 보관
            imlLarge.Images.Add(key, icon);
        }

        // ── 왼쪽 트리 ─────────────────────────────────────────────

        void BuildTree()
        {
            tvFolders.Nodes.Add(MakeNode("바탕 화면", Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "folder"));
            tvFolders.Nodes.Add(MakeNode("문서", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "folder"));
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
                tvFolders.Nodes.Add(MakeNode(drive.Name.TrimEnd('\\'), drive.RootDirectory.FullName, "drive"));
        }

        // 노드 하나. 아직 안 읽은 폴더에는 가짜 자식("…")을 하나 넣어서 ▶ 표시가 보이게 함
        static TreeNode MakeNode(string text, string path, string icon)
        {
            var node = new TreeNode(text) { Tag = path, ImageKey = icon, SelectedImageKey = icon };
            node.Nodes.Add(new TreeNode("…"));   // Tag가 null인 가짜 노드
            return node;
        }

        // ▶를 눌러 펼치기 직전: 가짜 노드를 진짜 하위 폴더로 바꿈 (처음 펼칠 때 한 번만)
        private void tvFolders_BeforeExpand(object? sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node!;
            if (node.Nodes.Count != 1 || node.Nodes[0].Tag != null) return;   // 이미 읽은 폴더

            node.Nodes.Clear();
            try
            {
                foreach (var dir in new DirectoryInfo((string)node.Tag!).EnumerateDirectories().Where(d => !IsHidden(d)).ToList())
                    node.Nodes.Add(MakeNode(dir.Name, dir.FullName, "folder"));
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                lblStatus.Text = $"'{node.Text}' 폴더는 열 수 없어요 ({ex.GetType().Name})";
            }
        }

        // 트리에서 폴더를 클릭하면 오른쪽에 내용 보여 주기
        private void tvFolders_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Action != TreeViewAction.Unknown && e.Node?.Tag is string path)   // Unknown = 코드가 바꾼 선택
                Navigate(path);
        }

        // ── 오른쪽 목록 ───────────────────────────────────────────

        void Navigate(string path, bool remember = true)
        {
            var dir = new DirectoryInfo(path.Trim());
            if (!dir.Exists)
            {
                lblStatus.Text = $"'{path}' 폴더가 없어요";
                txtPath.Text = _current;
                return;
            }

            List<FileSystemInfo> entries;
            try
            {
                entries = dir.EnumerateFileSystemInfos().Where(f => btnHidden.Checked || !IsHidden(f)).ToList();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                lblStatus.Text = $"'{dir.Name}' 폴더는 열 수 없어요 ({ex.GetType().Name})";
                txtPath.Text = _current;
                return;
            }

            if (remember && _current.Length > 0 && _current != dir.FullName) _history.Push(_current);
            _current = dir.FullName;
            txtPath.Text = _current;
            Text = $"13 파일 탐색기 — {dir.Name}";
            btnBack.Enabled = _history.Count > 0;
            btnUp.Enabled = dir.Parent != null;

            lvFiles.BeginUpdate();   // 항목을 많이 넣는 동안 화면 갱신 멈춤 (깜빡임·속도)
            lvFiles.Items.Clear();
            foreach (var entry in entries)
                lvFiles.Items.Add(MakeItem(entry));
            lvFiles.Sort();
            lvFiles.EndUpdate();

            lblStatus.Text = $"항목 {entries.Count}개";
            lblSelection.Text = "";
        }

        ListViewItem MakeItem(FileSystemInfo entry)
        {
            bool isDir = entry is DirectoryInfo;
            var item = new ListViewItem(entry.Name)
            {
                Tag = entry,   // 줄마다 원본 정보를 붙여 둠 → 정렬, 열기, 경로 복사에 씀
                ImageKey = isDir ? "folder" : FileIconKey((FileInfo)entry),
            };
            // 첫 칸(이름) 다음 칸들 = SubItems
            item.SubItems.Add(isDir ? "" : FormatSize(((FileInfo)entry).Length));
            item.SubItems.Add(isDir ? "파일 폴더" : $"{entry.Extension.TrimStart('.').ToUpperInvariant()} 파일");
            item.SubItems.Add(entry.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
            return item;
        }

        // 확장자마다 아이콘을 한 번만 꺼내서 ImageList에 보관 (.txt 파일이 100개여도 아이콘은 1개)
        string FileIconKey(FileInfo file)
        {
            string key = file.Extension.ToLowerInvariant();
            if (key is "" or ".exe" or ".lnk" or ".ico") key = file.FullName;   // 파일마다 아이콘이 다른 종류
            if (imlSmall.Images.ContainsKey(key)) return key;
            try
            {
                // using(Dispose) 하면 안 됨: ImageList는 화면에 처음 그릴 때까지 원본 Icon을 들고 있다가 변환한다.
                // 미리 Dispose하면 목록이 텅 비어 보이고 아주 느려진다. (직접 겪은 버그)
                var icon = Icon.ExtractAssociatedIcon(file.FullName);
                if (icon == null) return "file";
                AddIcon(key, icon);
                return key;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return "file";
            }
        }

        static bool IsHidden(FileSystemInfo f) => (f.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0;

        // 1536 → "1.5 KB"
        public static string FormatSize(long bytes)
        {
            string[] units = ["B", "KB", "MB", "GB", "TB"];
            double size = bytes;
            int unit = 0;
            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }
            return unit == 0 ? $"{bytes} B" : $"{size:0.#} {units[unit]}";
        }

        // 두 번 클릭 또는 Enter: 폴더면 들어가고, 파일이면 연결된 프로그램으로 열기
        private void lvFiles_ItemActivate(object? sender, EventArgs e) => OpenSelected();

        void OpenSelected()
        {
            if (lvFiles.SelectedItems.Count == 0) return;
            switch (lvFiles.SelectedItems[0].Tag)
            {
                case DirectoryInfo dir:
                    Navigate(dir.FullName);
                    break;
                case FileInfo file:
                    try
                    {
                        // UseShellExecute = true → 더블클릭한 것처럼 Windows가 알맞은 프로그램으로 열어 줌
                        Process.Start(new ProcessStartInfo(file.FullName) { UseShellExecute = true });
                    }
                    catch (System.ComponentModel.Win32Exception ex)
                    {
                        MessageBox.Show(this, $"파일을 열지 못했어요.\n{ex.Message}", "열기 실패");
                    }
                    break;
            }
        }

        // 머리글 클릭 → 그 칸으로 정렬. 같은 칸을 또 누르면 순서 뒤집기
        private void lvFiles_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            var sorter = (FileListSorter)lvFiles.ListViewItemSorter!;
            sorter.Descending = sorter.Column == e.Column && !sorter.Descending;
            sorter.Column = e.Column;
            lvFiles.Sort();
        }

        private void lvFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var files = lvFiles.SelectedItems.Cast<ListViewItem>().Select(i => i.Tag).OfType<FileInfo>().ToList();
            int count = lvFiles.SelectedItems.Count;
            lblSelection.Text = count == 0 ? ""
                : files.Count > 0 ? $"{count}개 선택 · {FormatSize(files.Sum(f => f.Length))}"
                : $"{count}개 선택";
        }

        // ── 위 도구 막대 ──────────────────────────────────────────

        private void btnBack_Click(object? sender, EventArgs e)
        {
            if (_history.Count > 0) Navigate(_history.Pop(), remember: false);
        }

        private void btnUp_Click(object? sender, EventArgs e)
        {
            var parent = Directory.GetParent(_current);
            if (parent != null) Navigate(parent.FullName);
        }

        private void btnGo_Click(object? sender, EventArgs e) => Navigate(txtPath.Text);

        private void txtPath_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;   // "띵" 소리 막기
            Navigate(txtPath.Text);
        }

        private void btnHidden_Click(object? sender, EventArgs e) => Navigate(_current, remember: false);   // 다시 읽기

        // 콤보박스 순서 = 자세히, 큰 아이콘, 작은 아이콘, 목록
        private void cboView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lvFiles.View = cboView.SelectedIndex switch
            {
                1 => View.LargeIcon,
                2 => View.SmallIcon,
                3 => View.List,
                _ => View.Details,
            };
        }

        // ── 우클릭 메뉴 ───────────────────────────────────────────

        // 메뉴가 열리기 직전: 아무것도 선택 안 했으면 메뉴 항목 끄기
        private void cmsFile_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            bool any = lvFiles.SelectedItems.Count > 0;
            mnuOpen.Enabled = mnuCopyPath.Enabled = mnuShowInExplorer.Enabled = any;
        }

        private void mnuOpen_Click(object? sender, EventArgs e) => OpenSelected();

        private void mnuCopyPath_Click(object? sender, EventArgs e)
        {
            var paths = lvFiles.SelectedItems.Cast<ListViewItem>().Select(i => ((FileSystemInfo)i.Tag!).FullName);
            Clipboard.SetText(string.Join(Environment.NewLine, paths));
            lblStatus.Text = "경로를 복사했어요 (Ctrl+V로 붙여 넣기)";
        }

        private void mnuShowInExplorer_Click(object? sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) return;
            var path = ((FileSystemInfo)lvFiles.SelectedItems[0].Tag!).FullName;
            Process.Start("explorer.exe", $"/select,\"{path}\"");
        }
    }

    // ListView 정렬 규칙: 폴더가 항상 위, 그다음 고른 칸 기준
    public class FileListSorter : System.Collections.IComparer
    {
        public int Column { get; set; }
        public bool Descending { get; set; }

        public int Compare(object? x, object? y)
        {
            var a = (FileSystemInfo)((ListViewItem)x!).Tag!;
            var b = (FileSystemInfo)((ListViewItem)y!).Tag!;

            int folderFirst = (b is DirectoryInfo).CompareTo(a is DirectoryInfo);
            if (folderFirst != 0) return folderFirst;

            int result = Column switch
            {
                1 => (a as FileInfo)?.Length.CompareTo((b as FileInfo)?.Length ?? 0) ?? 0,   // 크기
                2 => string.Compare(a.Extension, b.Extension, StringComparison.OrdinalIgnoreCase),   // 종류
                3 => a.LastWriteTime.CompareTo(b.LastWriteTime),   // 수정한 날짜
                _ => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase),   // 이름
            };
            return Descending ? -result : result;
        }
    }
}

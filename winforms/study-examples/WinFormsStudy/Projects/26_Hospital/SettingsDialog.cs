namespace WinFormsStudy.Projects
{
    // 설정 창. PropertyGrid에 객체만 넣으면 칸이 저절로 생긴다.
    public partial class SettingsDialog : Form
    {
        readonly HospitalStore _store;
        readonly HospitalSettings _draft;

        public SettingsDialog(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            _draft = store.Data.Settings.Copy();   // 복사본을 고친다 → 취소하면 그냥 버리면 됨
            gridSettings.SelectedObject = _draft;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            // DialogResult를 넣는 순간 창이 닫힌다. 값이 틀리면 넣지 않아서 창이 그대로 남음
            if (HospitalUi.Try(this, () => _store.ApplySettings(_draft))) DialogResult = DialogResult.OK;
        }
    }
}

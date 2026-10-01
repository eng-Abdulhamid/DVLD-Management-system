namespace DVLD.PL
{
    public partial class FrmPersonCard : Form
    {
        private readonly int _personId;

        public event Action<int>? PersonUpdated;
        public event Action? PersonDeleted;

        public FrmPersonCard() : this(-1)
        {
        }

        public FrmPersonCard(int personId)
        {
            InitializeComponent();
            _personId = personId;
            btnEdit.BringToFront();
        }

        private async void frmPersonCard_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (_personId <= 0)
            {
                Close();
                return;
            }

            await LoadPersonDataAsync();
        }

        private async Task LoadPersonDataAsync()
        {
            await PersonCard.LoadPersonInfoAsync(_personId);
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            await OpenEditDialogAsync();
        }

        private async Task OpenEditDialogAsync()
        {
            using FrmSavePerson frm = new FrmSavePerson(_personId);

            frm.PersonSaved += async (id) =>
            {
                await LoadPersonDataAsync();
                PersonUpdated?.Invoke(id);
            };

            await frm.ShowDialogAsync();
        }
    }
}
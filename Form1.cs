namespace SmartNote
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DateBase.Init();
            LoadNotes();
        }

        void LoadNotes()
        {
            var notes = DateBase.GetAll();

            listNotes.DataSource = null;
            listNotes.DataSource = notes;
            listNotes.DisplayMember = "Title";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtTitle.Text = "";
            txtContents.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DateBase.Add(txtTitle.Text, txtContents.Text);
            MessageBox.Show("ï€ë∂ÇµÇΩÅI");
            LoadNotes();
        }

        private void listNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var note = (Note)listNotes.SelectedItem;
            if (note == null) return;

            txtTitle.Text = note.Title;
            txtContents.Text = note.Content;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var note = (Note)listNotes.SelectedItem;
            if (note == null) return;
            DateBase.Delete(note.Id);
            MessageBox.Show("çÌèúÇµÇΩÅI");
            LoadNotes();
        }
    }
}

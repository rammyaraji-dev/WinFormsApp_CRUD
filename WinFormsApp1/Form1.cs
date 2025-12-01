using System.Data;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ReadClients();
        }

        private void ReadClients()
        {

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Phone");
            dataTable.Columns.Add("Date");

            var repo = new Repository.ClientRepository();
            var clients = repo.GetClients();
            foreach (var client in clients)
            {
                var row = dataTable.NewRow();
                row["ID"] = client.id;
                row["Name"] = client.firstname + " " + client.lastname;
                row["Email"] = client.email;
                row["Phone"] = client.phone;
                row["Date"] = client.created_at;

                dataTable.Rows.Add(row);
            }
            this.Clientstable.DataSource = dataTable;
        }

        private void bntadd_Click(object sender, EventArgs e)
        {
            CreateEditForm createEditForm = new CreateEditForm();
            if (createEditForm.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            var val = this.Clientstable.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;
            int clientId = int.Parse(val);

            var repo = new Repository.ClientRepository();
            var client = repo.GetClients(clientId);
            if (client == null) return;

            CreateEditForm createEditForm = new CreateEditForm();
            createEditForm.EditClient(client); // Call EditClient on the CreateEditForm instance, passing the client object
            if (createEditForm.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }


        }

        private void bntdelete_Click(object sender, EventArgs e)
        {
            var val = this.Clientstable.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;
            int clientId = int.Parse(val);

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this client?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (DialogResult == DialogResult.No)
            {
                return;
            }
            else
            {
                var repo = new Repository.ClientRepository();
                repo.deleteClient(clientId);
                ReadClients();
            }
        }
        //private void Form1_Load(object sender, EventArgs e)
        //{

        //}
    }
}

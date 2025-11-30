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

        private void bntedit_Click(object sender, EventArgs e)
        {
            CreateEditForm createEditForm = new CreateEditForm();
            if(createEditForm.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }
        }
        //private void Form1_Load(object sender, EventArgs e)
        //{

        //}
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class CreateEditForm : Form
    {
        public CreateEditForm()
        {
            InitializeComponent();
            this.DialogResult=DialogResult.Cancel;
        }

      
        private void BtnSave_Click(object sender, EventArgs e)
        {
            Clients clients = new Clients();
            clients.id = 0;
            clients.firstname = txtFirstName.Text;
            clients.lastname = txtLastName.Text;
            clients.email = txtEmail.Text;
            clients.phone = txtPhone.Text;
            clients.address = txtAddress.Text;

            var repo = new Repository.ClientRepository();
            repo.createClient(clients);

            this.DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}

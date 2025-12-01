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

       private int clientId = 0;
        public void EditClient(Clients client)
        {
            this.Text = "Edit Client";
            this.label1.Text = "Edit Client";
            this.txtFirstName.Text = client.firstname;
            this.txtLastName.Text = client.lastname;
            this.txtEmail.Text = client.email;
            this.txtPhone.Text = client.phone;
            this.txtAddress.Text = client.address;
            this.clientId= client.id;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Clients clients = new Clients();
            clients.id = this.clientId;
            clients.firstname = txtFirstName.Text;
            clients.lastname = txtLastName.Text;
            clients.email = txtEmail.Text;
            clients.phone = txtPhone.Text;
            clients.address = txtAddress.Text;

            var repo = new Repository.ClientRepository();
            if(clients.id == 0)
            { 
             
            repo.createClient(clients);
            }
            else
            {
                repo.updateClient(clients);
            }
            this.DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}

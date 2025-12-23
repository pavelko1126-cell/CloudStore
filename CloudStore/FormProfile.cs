using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CloudStore
{
    public partial class FormProfile : Form
    {
        public FormProfile()
        {
            InitializeComponent();
            textBoxName.Text = Profile.name;
            textBoxSurname.Text = Profile.surname;
            textBoxEmail.Text = Profile.email;
            textBoxLogin.Text = Profile.login;
        }

        private void buttonPChange_Click(object sender, EventArgs e)
        {
            new FormPChange().ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

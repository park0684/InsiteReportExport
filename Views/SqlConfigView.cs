using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InsiteReportExport.Views
{
    public partial class SqlConfigView : Form, ISqlConfigView
    {
        public SqlConfigView()
        {
            InitializeComponent();
            ViewEvent();
            this.ControlBox = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            txtPassword.PasswordChar = '*';
        }

        public string Address { get => txtAddress.Text; set => txtAddress.Text = value; }
        public int Port { get => int.Parse(txtPort.Text); set => txtPort.Text = value.ToString(); }
        public string User { get => txtUser.Text; set => txtUser.Text = value; }
        public string Password { get => txtPassword.Text; set => txtPassword.Text = value; }
        public string Database { get => txtDatabase.Text; set => txtDatabase.Text = value; }

        public event EventHandler SaveEvent;
        public event EventHandler CloseEvent;
        public event EventHandler TestEvent;

        public void CloseForm()
        {
            this.Close();
        }

        public void SaveConfig()
        {
            throw new NotImplementedException();
        }

        public bool ShowConfirmation(string message)
        {
            return MessageBox.Show(message, "확인", MessageBoxButtons.YesNo) == DialogResult.Yes;
        }

        public void ShowForm()
        {
            Form form = (Form)this;
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public void DisplayMenuTitle(string title)
        {
            this.Text = title;
        }

        private void TxtPort_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void ViewEvent()
        {
            btnSave.Click += (s, e) => SaveEvent?.Invoke(this, EventArgs.Empty);
            btnClose.Click += (s, e) => CloseEvent?.Invoke(this, EventArgs.Empty);
            btnConnection.Click += (s, e) => TestEvent?.Invoke(this, EventArgs.Empty);
            txtPort.KeyPress += TxtPort_KeyPress;
        }
    }
}

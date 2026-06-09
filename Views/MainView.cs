using InsiteReportExport.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InsiteReportExport.views
{
    public partial class MainView : Form, IMainView
    {
        public MainView()
        {
            InitializeComponent();
        }

        public DateTime StartDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime EndDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int SelectYear { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int SelectWeek { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FilePath { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Database { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event EventHandler ExportReportEvet;
        public event EventHandler FilePahtSetEvent;
        public event EventHandler DataBaseSetEvet;
        public event EventHandler CloseEvet;
        public event EventHandler ShowEvet;

        public void ShowMessage()
        {
            throw new NotImplementedException();
        }

        public void ViewClose()
        {
            throw new NotImplementedException();
        }

        public void ViewShow()
        {
            throw new NotImplementedException();
        }
    }
}

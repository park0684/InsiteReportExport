using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsiteReportExport.Views
{
    internal interface ISqlConfigView
    {
        string Address { get; set; }
        int Port { get; set; }
        string User { get; set; }
        string Password { get; set; }
        string Database { get; set; }

        event EventHandler SaveEvent;
        event EventHandler CloseEvent;
        event EventHandler TestEvent;

        void ShowMessage(string message);
        void SaveConfig();
        void CloseForm();
        bool ShowConfirmation(string message);
        void ShowForm();
        void DisplayMenuTitle(string title);
    }
}

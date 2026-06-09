using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsiteReportExport.Views
{
    internal interface IMainView
    {
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }

        int SelectYear { get; set; }
        int SelectWeek { get; set; }
        string FilePath {  get; set; }
        string Database { get; set; }

        event EventHandler ExportReportEvet;
        event EventHandler FilePahtSetEvent;
        event EventHandler DataBaseSetEvet;
        event EventHandler CloseEvet;
        event EventHandler ShowEvet;

        void ViewClose();
        void ViewShow();
        void ShowMessage();
    }
}

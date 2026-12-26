using Microsoft.ReportingServices.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Logging;
using Org.BouncyCastle.Ocsp;
using SANSANG;
using SANSANG.Class;
using SANSANG.Constant;
using SANSANG.Utilites.App.Forms;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Telerik.WinControls;
using Tesseract;
using static Telerik.WinControls.VirtualKeyboard.VirtualKeyboardNativeMethods;

namespace App
{
    public partial class FrmDocumentConverter : Form
    {
        public string AppCode = "CONDM00";
        public string AppName = "FrmDocumentConverter";
        private string FilePath = "";


        public string UserId;
        public string UserName;
        public string UserSurname;
        public string UserType;
        public string AbbProvince;
        public bool Start = true;
        private Timer Timer = new Timer();
        private clsDataList List = new clsDataList();
        private clsConvert Convert = new clsConvert();
        private DataListConstant DataList = new DataListConstant();
        private FrmAnimatedProgress Loading = new FrmAnimatedProgress(25);
        private clsFunction Function = new clsFunction();
        private clsMessage Message = new clsMessage();

        public FrmDocumentConverter(string UserIdLogin, string UserNameLogin, string UserSurNameLogin, string UserTypeLogin)
        {
            InitializeComponent();
            UserId = UserIdLogin;
            UserName = UserNameLogin;
            UserSurname = UserSurNameLogin;
            UserType = UserTypeLogin;
        }

        private void FrmLoad(object sender, EventArgs e)
        {
            Loading.Show();
            Timer.Interval = (1000);
            Timer.Start();
            Timer.Tick += new EventHandler(LoadList);
        }

        private void LoadList(object sender, EventArgs e)
        {
            SetDefaultConversionFormat();
            cbbFormat.BackColor = Color.WhiteSmoke;

            Start = true;
            AbbProvince = "";
            gbForm.Enabled = true;
            Clear();
            Timer.Stop();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog Dialog = new OpenFileDialog())
            {
                Dialog.Filter = "PDF Files (*.pdf)|*.pdf";

                if (Dialog.ShowDialog() == DialogResult.OK)
                {
                    FilePath = Dialog.FileName;
                    txtFilePath.Text = Path.GetFileName(FilePath);
                }
            }
        }

       
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cbbFormat.SelectedIndex == -1)
            {
                Message.MessageConfirmation("IM", "", "Please Select a Conversion Format");

                using (var mes = new FrmMessagesBoxOK(
                    Message.strOperation,
                    Message.strMes,
                    "OK",
                    Message.strImage))
                {
                    mes.ShowDialog();
                }

                cbbFormat.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                Message.MessageConfirmation("IM", "", "Please Select a PDF File");

                using (var mes = new FrmMessagesBoxOK(
                    Message.strOperation,
                    Message.strMes,
                    "OK",
                    Message.strImage))
                {
                    mes.ShowDialog();
                }

                txtFilePath.Focus();
                return;
            }

            try
            {
                string FilePath = this.FilePath;
                string FileName = Path.GetFileNameWithoutExtension(FilePath);
                string OutputPath = Path.GetDirectoryName(FilePath);

                Convert.PdfToPng(FilePath, OutputPath, 600, FileName);

                Message.MessageConfirmation("CO", "", "Convert Complete");

                using (var mes = new FrmMessagesBoxOK(
                    Message.strOperation,
                    Message.strMes,
                    "OK",
                    Message.strImage))
                {
                    mes.ShowDialog();
                }

                txtFilePath.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                   ex.Message,
                   "Error",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        public void Clear()
        {
            Function.ClearAll(gbForm);
            SetDefaultConversionFormat();
            Start = false;
        }

        private void SetDefaultConversionFormat()
        {
            cbbFormat.SelectedIndex = -1;

            int index = cbbFormat.Items.IndexOf("PDF to PNG");

            if (index >= 0)
            {
                cbbFormat.SelectedIndex = index;
            }
        }
    }
}
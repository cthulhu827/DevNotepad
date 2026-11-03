using System;
using System.Windows.Forms;
using System.Drawing;

namespace Framework.UI
{
    public partial class ModalDialog : Form
    {
        public ModalDialog()
        {
            InitializeComponent();
        }

        public Func<bool>? Validator;

        [Obsolete("Use DialogResultOk() method instead")]
        public new DialogResult DialogResult
        {
            get { return base.DialogResult; }
            set { base.DialogResult = value; }
        }

        public void DialogResultOk()
        {
            if (Validator == null || Validator())
            {
                base.DialogResult = DialogResult.OK;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            btnCancel.Location = new Point(ClientSize.Width - 8 - btnCancel.Width, ClientSize.Height - 8 - btnCancel.Height);
            btnOK.Location = new Point(btnCancel.Left - 8 - btnOK.Width, ClientSize.Height - 8 - btnOK.Height);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData & Keys.Control) == Keys.Control)
            {
                Keys key = keyData & Keys.KeyCode;
                if (key >= Keys.NumPad1 && key <= Keys.NumPad9)
                {
                    MoveToNumpadPosition(key);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MoveToNumpadPosition(Keys key)
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;

            int col = 1;
            int row = 1;

            switch (key)
            {
                case Keys.NumPad7:
                case Keys.NumPad4:
                case Keys.NumPad1:
                    col = 0;
                    break;
                case Keys.NumPad9:
                case Keys.NumPad6:
                case Keys.NumPad3:
                    col = 2;
                    break;
            }

            switch (key)
            {
                case Keys.NumPad7:
                case Keys.NumPad8:
                case Keys.NumPad9:
                    row = 0;
                    break;
                case Keys.NumPad1:
                case Keys.NumPad2:
                case Keys.NumPad3:
                    row = 2;
                    break;
            }

            int x;
            int y;

            switch (col)
            {
                case 0:
                    x = workArea.Left;
                    break;
                case 2:
                    x = workArea.Right - Width;
                    break;
                default:
                    x = workArea.Left + (workArea.Width - Width) / 2;
                    break;
            }

            switch (row)
            {
                case 0:
                    y = workArea.Top;
                    break;
                case 2:
                    y = workArea.Bottom - Height;
                    break;
                default:
                    y = workArea.Top + (workArea.Height - Height) / 2;
                    break;
            }

            Location = new Point(x, y);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResultOk();
        }
    }
}

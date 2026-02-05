using System.Drawing;
using System.Windows.Forms;

namespace Week4Assignment4._1
{
    class AddPersonForm : Form
    {
        // allow null until OK clicked
        public Person? Person { get; private set; }

        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtAddress;
        private TextBox txtMobileNum;
        private TextBox txtWorkNum;
        private Button btnOk;
        private Button btnCancel;

        public AddPersonForm()
        {
            Text = "Add Person";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(360, 260);

            var lblF = new Label { Text = "First name", Left = 10, Top = 12, AutoSize = true };
            txtFname = new TextBox { Left = 110, Top = 8, Width = 220 };

            var lblL = new Label { Text = "Last name", Left = 10, Top = 44, AutoSize = true };
            txtLname = new TextBox { Left = 110, Top = 40, Width = 220 };

            var lblA = new Label { Text = "Address", Left = 10, Top = 76, AutoSize = true };
            txtAddress = new TextBox { Left = 110, Top = 72, Width = 220 };

            var lblM = new Label { Text = "Mobile", Left = 10, Top = 108, AutoSize = true };
            txtMobileNum = new TextBox { Left = 110, Top = 104, Width = 220 };

            var lblW = new Label { Text = "Work", Left = 10, Top = 140, AutoSize = true };
            txtWorkNum = new TextBox { Left = 110, Top = 136, Width = 220 };

            btnOk = new Button { Text = "OK", Left = 110, Top = 180, Width = 90 };
            btnCancel = new Button { Text = "Cancel", Left = 230, Top = 180, Width = 90 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] {
                lblF, txtFname,
                lblL, txtLname,
                lblA, txtAddress,
                lblM, txtMobileNum,
                lblW, txtWorkNum,
                btnOk, btnCancel
            });

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

      
        public AddPersonForm(Person? initial) : this()
        {
            if (initial == null) return;
            txtFname.Text = initial.Fname ?? string.Empty;
            txtLname.Text = initial.Lname ?? string.Empty;
            txtAddress.Text = initial.Address ?? string.Empty;
            txtMobileNum.Text = initial.MobileNum != 0 ? initial.MobileNum.ToString() : string.Empty;
            txtWorkNum.Text = initial.WorkNum != 0 ? initial.WorkNum.ToString() : string.Empty;
        }

        private void BtnOk_Click(object? sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text))
            {
                MessageBox.Show("Please enter both first and last name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int.TryParse(txtMobileNum.Text.Trim(), out var mobile);
            int.TryParse(txtWorkNum.Text.Trim(), out var work);

            Person = new Person
            {
                Fname = txtFname.Text.Trim(),
                Lname = txtLname.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                MobileNum = mobile,
                WorkNum = work
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
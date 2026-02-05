using System;
using System.Linq;
using System.Windows.Forms;

namespace Week4Assignment4._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnDel.Click += btnDel_Click;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.DataSource = PhoneBook.list.Values.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = PhoneBook.list.Values.ToList();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var initial = new Person
            {
                Fname = txtFname.Text.Trim(),
                Lname = txtLname.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                MobileNum = int.TryParse(txtMobileNum.Text.Trim(), out var m) ? m : 0,
                WorkNum = int.TryParse(txtWorkNum.Text.Trim(), out var w) ? w : 0
            };

            using var addForm = new AddPersonForm(initial);
            if (addForm.ShowDialog() != DialogResult.OK)
                return;

            var per1 = addForm.Person;

            if (per1 == null)
            {
                MessageBox.Show("No personal data was provided.", "Add Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Please fill in the person's details.", "Add Person", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var confirm = MessageBox.Show($"Add {per1.Fname} {per1.Lname} to phone book?", "Confirm Add", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var baseKey = $"{per1.Fname}{per1.Lname}";
            var key = baseKey;
            var i = 1;
            while (PhoneBook.list.ContainsKey(key))
            {
                key = $"{baseKey} {i++}";
            }

            PhoneBook.list[key] = per1;
            dataGridView1.DataSource = PhoneBook.list.Values.ToList();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a row to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = dataGridView1.CurrentRow.DataBoundItem as Person;
            if (selected == null)
            {
                MessageBox.Show("Could not determine selected person.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            var key = PhoneBook.list.FirstOrDefault(kvp => ReferenceEquals(kvp.Value, selected)).Key;
            if (key == null)
            {
                MessageBox.Show("Could not find that contact in the phone book.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show($"Delete {selected.Fname} {selected.Lname}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            PhoneBook.list.Remove(key);
            dataGridView1.DataSource = PhoneBook.list.Values.ToList();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var key = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Enter FirstName LastName", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!PhoneBook.list.TryGetValue(key, out var person))
            {
                MessageBox.Show($"Key '{key}' not found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var list = PhoneBook.list.Values.ToList();
            dataGridView1.DataSource = list;
        }
    }
}

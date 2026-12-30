using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactBusinessLogicLayer;

namespace ContactPresentationWindForm
{
    public partial class ContactsListFrom : Form
    {
        public ContactsListFrom()
        {
            InitializeComponent();
        }
        private void _RefreshContactsList()
        {
            dgvContactsList.DataSource = clsContactInfo.GetAllContacts();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditContactForm EditContactFrom=new AddEditContactForm( (int) dgvContactsList.CurrentRow.Cells[0].Value);
            EditContactFrom.ShowDialog();
            _RefreshContactsList();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditContactForm frm = new AddEditContactForm(-1);
            frm.ShowDialog();

            _RefreshContactsList();
        }

        private void حدفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ContactID = (int)dgvContactsList.CurrentRow.Cells[0].Value;
            if (ContactID > 0)
            {
                if (MessageBox.Show(ContactID.ToString() + " :هل أنت متأكد انك تريد حدف جهة الاتصال ", "حدف",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    clsContactInfo.DeleteContact(ContactID);
                   _RefreshContactsList() ;
                }
               
            }
            else
                MessageBox.Show("جهة الاتصال غير موجودة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
           

        }
    }
}

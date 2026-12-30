using ContactBusinessLogicLayer;
using CountriesLogicBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactPresentationWindForm
{
    public partial class AddEditContactForm : Form
    {
        private clsContactInfo _ContactInfo;
        private clsCountriesInfo _CountriesInfo;
        private int _ContactID=-1;
        public enum enMode { Add=1,Update }
        enMode Mode;
        public AddEditContactForm(int ContactID)
        {
            InitializeComponent();
            this._ContactID = ContactID;
            if (this._ContactID == -1)
                Mode = enMode.Add;
            else
                Mode = enMode.Update;
            

        }
        private void _LoadAllCountriesToComoboBox()
        {
            DataTable dt = clsCountriesInfo.GetAllCountries();

            foreach(DataRow Row  in dt.Rows)
            {
                cbCountries.Items.Add( Row["CountryName"].ToString());
            }
            cbCountries.SelectedIndex = 0;

        }
        private void _LoadContactData()
        {
            cbCountries.Items.Clear();//Avoid Reaprating items
            _LoadAllCountriesToComoboBox();
            if ( Mode== enMode.Add )
            {
                lbMode.Text = "أضف بيانات جهة الاتصال";
                _ContactInfo = new clsContactInfo();
                return;
            }

            _ContactInfo = clsContactInfo.Find(_ContactID);
            if (_ContactInfo == null)
            {
                MessageBox.Show("the Form will close becase  The Contact Dosen't exists","Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }

            lbMode.Text = "تعديل جهة الاتصال = " + _ContactInfo.ContactID;

            tbContactID.Text= _ContactInfo.ContactID.ToString();
            tbFirstName.Text = _ContactInfo.FirstName;
            tbLastName.Text = _ContactInfo.LastName;
            dtBirthOfDate.Text = _ContactInfo.DateOfBirth.ToShortDateString();
            tbEmail.Text = _ContactInfo.Email;
            tbPhone.Text = _ContactInfo.Phone;
            tbAddress.Text = _ContactInfo.Address;
           
            //set Country,PhoneCode,CountryCode

            cbCountries.SelectedIndex = cbCountries.FindString(clsCountriesInfo.Find(_ContactInfo.CountryID).Name);
            tbPhoneCode.Text = clsCountriesInfo.Find(_ContactInfo.CountryID).PhoneCode;
                tbCountryCode.Text = clsCountriesInfo.Find(_ContactInfo.CountryID).Code;

            //SetImage
            pContact.ImageLocation = _ContactInfo.ImagePath;
            if(pContact.Visible = !String.IsNullOrEmpty(_ContactInfo.ImagePath))
            {
                llSetImageContact.Text = "تعديل الصورة";
                llDeleteContactImage.Visible = true;
            }
            else
            {
                llSetImageContact.Text = "أضافة صورة";
            }


             




        }
        private bool _IsTextBoxesFilled()
        {
            return
                (
                  !string.IsNullOrEmpty(tbFirstName.Text) &&
                  !string.IsNullOrEmpty(tbLastName.Text) &&
                  !string.IsNullOrEmpty(tbEmail.Text)&&
                  !string.IsNullOrEmpty(tbPhone.Text)&&
                  !string.IsNullOrEmpty(tbAddress.Text)
                );
        }
        private bool _PutTextBoxesInputInContactObject ()
        {
           
            int CountryID = clsCountriesInfo.Find(cbCountries.Text.ToString()).ID;
            if(_IsTextBoxesFilled())
            {
               _ContactInfo.FirstName = tbFirstName.Text;
                _ContactInfo.LastName = tbLastName.Text;
                _ContactInfo.Phone = tbPhone.Text;
                _ContactInfo.Email = tbEmail.Text;
                _ContactInfo.Address = tbAddress.Text;
                _ContactInfo.DateOfBirth = dtBirthOfDate.Value;
                _ContactInfo.CountryID = CountryID;

                if (pContact.ImageLocation != null)
                    _ContactInfo.ImagePath = pContact.ImageLocation;
                else
                    _ContactInfo.ImagePath = "";
                return true;

            }
            else
            {
                MessageBox.Show("تأكد من تعبئة الحقول المطلوبة كاملا", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
             return false; 

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AddEditContactForm_Load(object sender, EventArgs e)
        {
            _LoadContactData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!_PutTextBoxesInputInContactObject())
                return;

            if(_ContactInfo.Save())
            {
                MessageBox.Show("تم حفظ جهة الاتصال بنجاح","الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Mode = enMode.Update;
            }
            else
            {
                MessageBox.Show(" لم يتم حفظ جهة الاتصال بنجاح","خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _LoadContactData();
        }

        private void llSetImageContact_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Title = "حدد صورة";
            openFileDialog1.InitialDirectory = @"C:";
            openFileDialog1.DefaultExt = "jpg";
            openFileDialog1.Filter = "Files(*.jpg;*.png;*.gif)| *.jpg;*.png;*.gif";
            if ( (openFileDialog1.ShowDialog()==DialogResult.OK) && !string.IsNullOrEmpty(openFileDialog1.FileName))
            {
                pContact.ImageLocation = openFileDialog1.FileName;
                pContact.Visible = true;

                llSetImageContact.Text = "تعديل الصورة";
                llDeleteContactImage.Visible= true;
                
            }
            
           

        }

        private void llDeleteContactImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد أنك تريد ازالة الصورة","حدف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
            {
                pContact.ImageLocation = "";

                pContact.Visible = false;
                llDeleteContactImage.Visible = false;
            }
            return;
          
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

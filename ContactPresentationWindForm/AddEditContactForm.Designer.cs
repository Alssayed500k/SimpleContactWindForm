namespace ContactPresentationWindForm
{
    partial class AddEditContactForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEditContactForm));
            this.lbMode = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pContact = new System.Windows.Forms.PictureBox();
            this.llSetImageContact = new System.Windows.Forms.LinkLabel();
            this.tbFirstName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbLastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbPhone = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.lable = new System.Windows.Forms.Label();
            this.tbAddress = new System.Windows.Forms.TextBox();
            this.la = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbCountries = new System.Windows.Forms.ComboBox();
            this.tbCountryCode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.llDeleteContactImage = new System.Windows.Forms.LinkLabel();
            this.label6 = new System.Windows.Forms.Label();
            this.tbContactID = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnSaveContact = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.dtBirthOfDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.tbPhoneCode = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pContact)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMode
            // 
            this.lbMode.AutoSize = true;
            this.lbMode.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMode.Location = new System.Drawing.Point(209, 12);
            this.lbMode.Name = "lbMode";
            this.lbMode.Size = new System.Drawing.Size(154, 29);
            this.lbMode.TabIndex = 15;
            this.lbMode.Text = "أضافة  عميل";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ContactPresentationWindForm.Properties.Resources.information;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(191, 65);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // pContact
            // 
            this.pContact.Image = global::ContactPresentationWindForm.Properties.Resources.information;
            this.pContact.Location = new System.Drawing.Point(674, 12);
            this.pContact.Name = "pContact";
            this.pContact.Size = new System.Drawing.Size(173, 89);
            this.pContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pContact.TabIndex = 17;
            this.pContact.TabStop = false;
            this.pContact.Visible = false;
            // 
            // llSetImageContact
            // 
            this.llSetImageContact.AutoSize = true;
            this.llSetImageContact.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llSetImageContact.Location = new System.Drawing.Point(772, 114);
            this.llSetImageContact.Name = "llSetImageContact";
            this.llSetImageContact.Size = new System.Drawing.Size(75, 19);
            this.llSetImageContact.TabIndex = 18;
            this.llSetImageContact.TabStop = true;
            this.llSetImageContact.Text = "وضع صورة";
            this.llSetImageContact.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llSetImageContact_LinkClicked);
            // 
            // tbFirstName
            // 
            this.tbFirstName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFirstName.Location = new System.Drawing.Point(435, 200);
            this.tbFirstName.Name = "tbFirstName";
            this.tbFirstName.Size = new System.Drawing.Size(277, 27);
            this.tbFirstName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(733, 200);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "الأسم الأول";
            // 
            // tbLastName
            // 
            this.tbLastName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLastName.Location = new System.Drawing.Point(435, 244);
            this.tbLastName.Name = "tbLastName";
            this.tbLastName.Size = new System.Drawing.Size(277, 27);
            this.tbLastName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(733, 239);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "الأسم الأخير";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // tbPhone
            // 
            this.tbPhone.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPhone.Location = new System.Drawing.Point(435, 332);
            this.tbPhone.Name = "tbPhone";
            this.tbPhone.Size = new System.Drawing.Size(277, 27);
            this.tbPhone.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(733, 327);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "رقم الهاتف";
            // 
            // tbEmail
            // 
            this.tbEmail.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEmail.Location = new System.Drawing.Point(435, 368);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(277, 27);
            this.tbEmail.TabIndex = 6;
            // 
            // lable
            // 
            this.lable.AutoSize = true;
            this.lable.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lable.Location = new System.Drawing.Point(733, 363);
            this.lable.Name = "lable";
            this.lable.Size = new System.Drawing.Size(65, 23);
            this.lable.TabIndex = 7;
            this.lable.Text = "الايميل";
            // 
            // tbAddress
            // 
            this.tbAddress.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAddress.Location = new System.Drawing.Point(12, 303);
            this.tbAddress.Multiline = true;
            this.tbAddress.Name = "tbAddress";
            this.tbAddress.Size = new System.Drawing.Size(277, 92);
            this.tbAddress.TabIndex = 8;
            // 
            // la
            // 
            this.la.AutoSize = true;
            this.la.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.la.Location = new System.Drawing.Point(310, 303);
            this.la.Name = "la";
            this.la.Size = new System.Drawing.Size(62, 23);
            this.la.TabIndex = 9;
            this.la.Text = "العنوان";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(310, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 23);
            this.label4.TabIndex = 11;
            this.label4.Text = "الدولة";
            // 
            // cbCountries
            // 
            this.cbCountries.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCountries.FormattingEnabled = true;
            this.cbCountries.Location = new System.Drawing.Point(12, 164);
            this.cbCountries.Name = "cbCountries";
            this.cbCountries.Size = new System.Drawing.Size(277, 27);
            this.cbCountries.TabIndex = 12;
            // 
            // tbCountryCode
            // 
            this.tbCountryCode.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCountryCode.Location = new System.Drawing.Point(12, 200);
            this.tbCountryCode.Name = "tbCountryCode";
            this.tbCountryCode.ReadOnly = true;
            this.tbCountryCode.Size = new System.Drawing.Size(277, 27);
            this.tbCountryCode.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(307, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 23);
            this.label5.TabIndex = 14;
            this.label5.Text = "Country Code";
            // 
            // llDeleteContactImage
            // 
            this.llDeleteContactImage.AutoSize = true;
            this.llDeleteContactImage.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llDeleteContactImage.Location = new System.Drawing.Point(670, 114);
            this.llDeleteContactImage.Name = "llDeleteContactImage";
            this.llDeleteContactImage.Size = new System.Drawing.Size(90, 19);
            this.llDeleteContactImage.TabIndex = 19;
            this.llDeleteContactImage.TabStop = true;
            this.llDeleteContactImage.Text = "حدف الصورة";
            this.llDeleteContactImage.Visible = false;
            this.llDeleteContactImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llDeleteContactImage_LinkClicked);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(733, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 23);
            this.label6.TabIndex = 21;
            this.label6.Text = "ContactID";
            // 
            // tbContactID
            // 
            this.tbContactID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbContactID.Location = new System.Drawing.Point(435, 164);
            this.tbContactID.Name = "tbContactID";
            this.tbContactID.ReadOnly = true;
            this.tbContactID.Size = new System.Drawing.Size(277, 27);
            this.tbContactID.TabIndex = 20;
            this.tbContactID.Text = "????????????";
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.ImageIndex = 1;
            this.btnClose.ImageList = this.imageList1;
            this.btnClose.Location = new System.Drawing.Point(756, 522);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(91, 36);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "أغلاق";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "diskette.png");
            this.imageList1.Images.SetKeyName(1, "x-button.png");
            // 
            // btnSaveContact
            // 
            this.btnSaveContact.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveContact.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveContact.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSaveContact.ImageIndex = 0;
            this.btnSaveContact.ImageList = this.imageList1;
            this.btnSaveContact.Location = new System.Drawing.Point(647, 522);
            this.btnSaveContact.Name = "btnSaveContact";
            this.btnSaveContact.Size = new System.Drawing.Size(91, 36);
            this.btnSaveContact.TabIndex = 23;
            this.btnSaveContact.Text = "حفظ";
            this.btnSaveContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaveContact.UseVisualStyleBackColor = true;
            this.btnSaveContact.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(731, 282);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 23);
            this.label7.TabIndex = 25;
            this.label7.Text = "تأريخ الميلاد";
            // 
            // dtBirthOfDate
            // 
            this.dtBirthOfDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtBirthOfDate.Location = new System.Drawing.Point(435, 285);
            this.dtBirthOfDate.Name = "dtBirthOfDate";
            this.dtBirthOfDate.Size = new System.Drawing.Size(277, 27);
            this.dtBirthOfDate.TabIndex = 26;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(307, 244);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 23);
            this.label8.TabIndex = 27;
            this.label8.Text = "Phone Code";
            // 
            // tbPhoneCode
            // 
            this.tbPhoneCode.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPhoneCode.Location = new System.Drawing.Point(12, 244);
            this.tbPhoneCode.Name = "tbPhoneCode";
            this.tbPhoneCode.ReadOnly = true;
            this.tbPhoneCode.Size = new System.Drawing.Size(277, 27);
            this.tbPhoneCode.TabIndex = 28;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // AddEditContactForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(859, 570);
            this.Controls.Add(this.tbPhoneCode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtBirthOfDate);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnSaveContact);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbContactID);
            this.Controls.Add(this.llDeleteContactImage);
            this.Controls.Add(this.llSetImageContact);
            this.Controls.Add(this.pContact);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbMode);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbCountryCode);
            this.Controls.Add(this.cbCountries);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.la);
            this.Controls.Add(this.tbAddress);
            this.Controls.Add(this.lable);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbPhone);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbLastName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbFirstName);
            this.Name = "AddEditContactForm";
            this.Text = "AddEditContactForm";
            this.Load += new System.EventHandler(this.AddEditContactForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pContact)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbMode;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pContact;
        private System.Windows.Forms.LinkLabel llSetImageContact;
        private System.Windows.Forms.TextBox tbFirstName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbLastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbPhone;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.Label lable;
        private System.Windows.Forms.TextBox tbAddress;
        private System.Windows.Forms.Label la;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbCountries;
        private System.Windows.Forms.TextBox tbCountryCode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.LinkLabel llDeleteContactImage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbContactID;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnSaveContact;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtBirthOfDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbPhoneCode;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}
namespace BankDetails
{
    partial class Form4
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
            this.todaysdate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.requestid = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comments = new System.Windows.Forms.TextBox();
            this.subject = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.completiontime = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.completiondate = new System.Windows.Forms.DateTimePicker();
            this.bankdetailsauthoriser = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.confirmationsentby = new System.Windows.Forms.ComboBox();
            this.receiveddate = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.receivedtime = new System.Windows.Forms.DateTimePicker();
            this.rejectionreason = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.actioneddate = new System.Windows.Forms.DateTimePicker();
            this.records_rejected = new System.Windows.Forms.NumericUpDown();
            this.actionedtime = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.records_uploaded = new System.Windows.Forms.NumericUpDown();
            this.reset = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.insert = new System.Windows.Forms.Button();
            this.subject_searchby = new System.Windows.Forms.TextBox();
            this.requestid_searchby = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBankDetailsAuthoriser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtReceivedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtReceivedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtActionedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtActionedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtActionedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRecords_Uploaded = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRecords_Rejected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRejectionReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtConfirmationEmailSentBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCompletionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCompletionTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtComments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtIsDeleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLastUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLastUpdatedDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtMachineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.actionedby = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.requestor = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.records_rejected)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.records_uploaded)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // todaysdate
            // 
            this.todaysdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.todaysdate.Location = new System.Drawing.Point(868, 11);
            this.todaysdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.todaysdate.Name = "todaysdate";
            this.todaysdate.Size = new System.Drawing.Size(150, 23);
            this.todaysdate.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Request ID";
            // 
            // requestid
            // 
            this.requestid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.requestid.Location = new System.Drawing.Point(169, 25);
            this.requestid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.requestid.Name = "requestid";
            this.requestid.Size = new System.Drawing.Size(217, 23);
            this.requestid.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(419, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Requestor";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(875, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Subject";
            // 
            // comments
            // 
            this.comments.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comments.Location = new System.Drawing.Point(832, 280);
            this.comments.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comments.Name = "comments";
            this.comments.Size = new System.Drawing.Size(582, 23);
            this.comments.TabIndex = 28;
            // 
            // subject
            // 
            this.subject.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subject.Location = new System.Drawing.Point(936, 23);
            this.subject.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.subject.Multiline = true;
            this.subject.Name = "subject";
            this.subject.Size = new System.Drawing.Size(482, 42);
            this.subject.TabIndex = 5;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(731, 283);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 17);
            this.label12.TabIndex = 27;
            this.label12.Text = "Comments";
            // 
            // completiontime
            // 
            this.completiontime.CustomFormat = " ";
            this.completiontime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completiontime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.completiontime.Location = new System.Drawing.Point(421, 283);
            this.completiontime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.completiontime.Name = "completiontime";
            this.completiontime.ShowUpDown = true;
            this.completiontime.Size = new System.Drawing.Size(140, 23);
            this.completiontime.TabIndex = 26;
            this.completiontime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.completiontime_KeyDown);
            this.completiontime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.completiontime_MouseDown);
            this.completiontime.MouseHover += new System.EventHandler(this.completiontime_MouseHover);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 34);
            this.label4.TabIndex = 6;
            this.label4.Text = "Bank Details\r\nAuthoriser";
            // 
            // completiondate
            // 
            this.completiondate.CustomFormat = " ";
            this.completiondate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completiondate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.completiondate.Location = new System.Drawing.Point(161, 283);
            this.completiondate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.completiondate.Name = "completiondate";
            this.completiondate.Size = new System.Drawing.Size(257, 23);
            this.completiondate.TabIndex = 25;
            this.completiondate.ValueChanged += new System.EventHandler(this.completiondate_ValueChanged);
            this.completiondate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.completiondate_KeyDown);
            this.completiondate.MouseHover += new System.EventHandler(this.completiondate_MouseHover);
            // 
            // bankdetailsauthoriser
            // 
            this.bankdetailsauthoriser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bankdetailsauthoriser.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bankdetailsauthoriser.FormattingEnabled = true;
            this.bankdetailsauthoriser.Location = new System.Drawing.Point(169, 101);
            this.bankdetailsauthoriser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bankdetailsauthoriser.Name = "bankdetailsauthoriser";
            this.bankdetailsauthoriser.Size = new System.Drawing.Size(257, 24);
            this.bankdetailsauthoriser.TabIndex = 7;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(26, 283);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 17);
            this.label11.TabIndex = 24;
            this.label11.Text = "Completion Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(469, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "Received Date";
            // 
            // confirmationsentby
            // 
            this.confirmationsentby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.confirmationsentby.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmationsentby.FormattingEnabled = true;
            this.confirmationsentby.Location = new System.Drawing.Point(1162, 185);
            this.confirmationsentby.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.confirmationsentby.Name = "confirmationsentby";
            this.confirmationsentby.Size = new System.Drawing.Size(255, 24);
            this.confirmationsentby.TabIndex = 23;
            this.confirmationsentby.KeyDown += new System.Windows.Forms.KeyEventHandler(this.confirmationsentby_KeyDown);
            // 
            // receiveddate
            // 
            this.receiveddate.CustomFormat = " ";
            this.receiveddate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receiveddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.receiveddate.Location = new System.Drawing.Point(576, 103);
            this.receiveddate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.receiveddate.Name = "receiveddate";
            this.receiveddate.Size = new System.Drawing.Size(237, 23);
            this.receiveddate.TabIndex = 9;
            this.receiveddate.ValueChanged += new System.EventHandler(this.receiveddate_ValueChanged);
            this.receiveddate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.receiveddate_KeyDown);
            this.receiveddate.MouseHover += new System.EventHandler(this.receiveddate_MouseHover);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1011, 185);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(140, 17);
            this.label10.TabIndex = 22;
            this.label10.Text = "Confirmation Sent By";
            // 
            // receivedtime
            // 
            this.receivedtime.CustomFormat = " ";
            this.receivedtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivedtime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.receivedtime.Location = new System.Drawing.Point(816, 103);
            this.receivedtime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.receivedtime.Name = "receivedtime";
            this.receivedtime.ShowUpDown = true;
            this.receivedtime.Size = new System.Drawing.Size(122, 23);
            this.receivedtime.TabIndex = 10;
            this.receivedtime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.receivedtime_KeyDown);
            this.receivedtime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.receivedtime_MouseDown);
            this.receivedtime.MouseHover += new System.EventHandler(this.receivedtime_MouseHover);
            // 
            // rejectionreason
            // 
            this.rejectionreason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rejectionreason.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rejectionreason.FormattingEnabled = true;
            this.rejectionreason.Location = new System.Drawing.Point(708, 187);
            this.rejectionreason.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rejectionreason.Name = "rejectionreason";
            this.rejectionreason.Size = new System.Drawing.Size(285, 24);
            this.rejectionreason.TabIndex = 21;
            this.rejectionreason.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rejectionreason_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(959, 103);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "Actioned Date";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(573, 187);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(120, 17);
            this.label9.TabIndex = 20;
            this.label9.Text = "Rejection Reason";
            // 
            // actioneddate
            // 
            this.actioneddate.CustomFormat = " ";
            this.actioneddate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actioneddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.actioneddate.Location = new System.Drawing.Point(1062, 104);
            this.actioneddate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.actioneddate.Name = "actioneddate";
            this.actioneddate.Size = new System.Drawing.Size(229, 23);
            this.actioneddate.TabIndex = 12;
            this.actioneddate.ValueChanged += new System.EventHandler(this.actioneddate_ValueChanged);
            this.actioneddate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.actioneddate_KeyDown);
            this.actioneddate.MouseHover += new System.EventHandler(this.actioneddate_MouseHover);
            // 
            // records_rejected
            // 
            this.records_rejected.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.records_rejected.Location = new System.Drawing.Point(157, 214);
            this.records_rejected.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.records_rejected.Name = "records_rejected";
            this.records_rejected.Size = new System.Drawing.Size(67, 23);
            this.records_rejected.TabIndex = 17;
            // 
            // actionedtime
            // 
            this.actionedtime.CustomFormat = " ";
            this.actionedtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actionedtime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.actionedtime.Location = new System.Drawing.Point(1292, 104);
            this.actionedtime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.actionedtime.Name = "actionedtime";
            this.actionedtime.ShowUpDown = true;
            this.actionedtime.Size = new System.Drawing.Size(126, 23);
            this.actionedtime.TabIndex = 13;
            this.actionedtime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.actionedtime_KeyDown);
            this.actionedtime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.actionedtime_MouseDown);
            this.actionedtime.MouseHover += new System.EventHandler(this.actionedtime_MouseHover);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(26, 216);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(121, 17);
            this.label15.TabIndex = 16;
            this.label15.Text = "Records Rejected";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(26, 185);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 17);
            this.label7.TabIndex = 14;
            this.label7.Text = "Records Uploaded";
            // 
            // records_uploaded
            // 
            this.records_uploaded.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.records_uploaded.Location = new System.Drawing.Point(157, 185);
            this.records_uploaded.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.records_uploaded.Name = "records_uploaded";
            this.records_uploaded.Size = new System.Drawing.Size(67, 23);
            this.records_uploaded.TabIndex = 15;
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(674, 338);
            this.reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(136, 33);
            this.reset.TabIndex = 31;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            // 
            // update
            // 
            this.update.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.Location = new System.Drawing.Point(516, 338);
            this.update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(136, 33);
            this.update.TabIndex = 30;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // insert
            // 
            this.insert.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insert.Location = new System.Drawing.Point(360, 338);
            this.insert.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.insert.Name = "insert";
            this.insert.Size = new System.Drawing.Size(136, 33);
            this.insert.TabIndex = 29;
            this.insert.Text = "Insert";
            this.insert.UseVisualStyleBackColor = true;
            this.insert.Click += new System.EventHandler(this.insert_Click);
            // 
            // subject_searchby
            // 
            this.subject_searchby.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subject_searchby.Location = new System.Drawing.Point(356, 20);
            this.subject_searchby.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.subject_searchby.Name = "subject_searchby";
            this.subject_searchby.Size = new System.Drawing.Size(269, 23);
            this.subject_searchby.TabIndex = 13;
            this.subject_searchby.TextChanged += new System.EventHandler(this.subject_searchby_TextChanged);
            // 
            // requestid_searchby
            // 
            this.requestid_searchby.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.requestid_searchby.Location = new System.Drawing.Point(147, 20);
            this.requestid_searchby.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.requestid_searchby.Name = "requestid_searchby";
            this.requestid_searchby.Size = new System.Drawing.Size(197, 23);
            this.requestid_searchby.TabIndex = 12;
            this.requestid_searchby.TextChanged += new System.EventHandler(this.requestid_searchby_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(425, 44);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(123, 17);
            this.label14.TabIndex = 11;
            this.label14.Text = "Search by Subject";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(173, 44);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(147, 17);
            this.label13.TabIndex = 10;
            this.label13.Text = "Search By Request ID";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtRequestID,
            this.txtRequestor,
            this.txtSubject,
            this.txtBankDetailsAuthoriser,
            this.txtReceivedDate,
            this.txtReceivedTime,
            this.txtActionedDate,
            this.txtActionedTime,
            this.txtActionedBy,
            this.txtRecords_Uploaded,
            this.txtRecords_Rejected,
            this.txtRejectionReason,
            this.txtConfirmationEmailSentBy,
            this.txtCompletionDate,
            this.txtCompletionTime,
            this.txtComments,
            this.txtIsDeleted,
            this.txtLastUpdatedBy,
            this.txtLastUpdatedDateTime,
            this.txtMachineName});
            this.dataGridView1.Location = new System.Drawing.Point(29, 76);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1592, 301);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "RequestID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtRequestor
            // 
            this.txtRequestor.DataPropertyName = "Requestor";
            this.txtRequestor.HeaderText = "Requestor";
            this.txtRequestor.Name = "txtRequestor";
            this.txtRequestor.ReadOnly = true;
            // 
            // txtSubject
            // 
            this.txtSubject.DataPropertyName = "Subject";
            this.txtSubject.HeaderText = "Subject";
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.ReadOnly = true;
            // 
            // txtBankDetailsAuthoriser
            // 
            this.txtBankDetailsAuthoriser.DataPropertyName = "BankDetailsAuthoriser";
            this.txtBankDetailsAuthoriser.HeaderText = "BankDetailsAuthoriser";
            this.txtBankDetailsAuthoriser.Name = "txtBankDetailsAuthoriser";
            this.txtBankDetailsAuthoriser.ReadOnly = true;
            // 
            // txtReceivedDate
            // 
            this.txtReceivedDate.DataPropertyName = "ReceivedDate";
            this.txtReceivedDate.HeaderText = "ReceivedDate";
            this.txtReceivedDate.Name = "txtReceivedDate";
            this.txtReceivedDate.ReadOnly = true;
            // 
            // txtReceivedTime
            // 
            this.txtReceivedTime.DataPropertyName = "ReceivedTime";
            this.txtReceivedTime.HeaderText = "ReceivedTime";
            this.txtReceivedTime.Name = "txtReceivedTime";
            this.txtReceivedTime.ReadOnly = true;
            // 
            // txtActionedDate
            // 
            this.txtActionedDate.DataPropertyName = "ActionedDate";
            this.txtActionedDate.HeaderText = "ActionedDate";
            this.txtActionedDate.Name = "txtActionedDate";
            this.txtActionedDate.ReadOnly = true;
            // 
            // txtActionedTime
            // 
            this.txtActionedTime.DataPropertyName = "ActionedTime";
            this.txtActionedTime.HeaderText = "ActionedTime";
            this.txtActionedTime.Name = "txtActionedTime";
            this.txtActionedTime.ReadOnly = true;
            // 
            // txtActionedBy
            // 
            this.txtActionedBy.DataPropertyName = "ActionedBy";
            this.txtActionedBy.HeaderText = "ActionedBy";
            this.txtActionedBy.Name = "txtActionedBy";
            this.txtActionedBy.ReadOnly = true;
            // 
            // txtRecords_Uploaded
            // 
            this.txtRecords_Uploaded.DataPropertyName = "Records_Uploaded";
            this.txtRecords_Uploaded.HeaderText = "Records_Uploaded";
            this.txtRecords_Uploaded.Name = "txtRecords_Uploaded";
            this.txtRecords_Uploaded.ReadOnly = true;
            // 
            // txtRecords_Rejected
            // 
            this.txtRecords_Rejected.DataPropertyName = "Records_Rejected";
            this.txtRecords_Rejected.HeaderText = "Records_Rejected";
            this.txtRecords_Rejected.Name = "txtRecords_Rejected";
            this.txtRecords_Rejected.ReadOnly = true;
            // 
            // txtRejectionReason
            // 
            this.txtRejectionReason.DataPropertyName = "RejectionReason";
            this.txtRejectionReason.HeaderText = "RejectionReason";
            this.txtRejectionReason.Name = "txtRejectionReason";
            this.txtRejectionReason.ReadOnly = true;
            // 
            // txtConfirmationEmailSentBy
            // 
            this.txtConfirmationEmailSentBy.DataPropertyName = "ConfirmationEmailSentBy";
            this.txtConfirmationEmailSentBy.HeaderText = "ConfirmationEmailSentBy";
            this.txtConfirmationEmailSentBy.Name = "txtConfirmationEmailSentBy";
            this.txtConfirmationEmailSentBy.ReadOnly = true;
            // 
            // txtCompletionDate
            // 
            this.txtCompletionDate.DataPropertyName = "CompletionDate";
            this.txtCompletionDate.HeaderText = "CompletionDate";
            this.txtCompletionDate.Name = "txtCompletionDate";
            this.txtCompletionDate.ReadOnly = true;
            // 
            // txtCompletionTime
            // 
            this.txtCompletionTime.DataPropertyName = "CompletionTime";
            this.txtCompletionTime.HeaderText = "CompletionTime";
            this.txtCompletionTime.Name = "txtCompletionTime";
            this.txtCompletionTime.ReadOnly = true;
            // 
            // txtComments
            // 
            this.txtComments.DataPropertyName = "Comments";
            this.txtComments.HeaderText = "Comments";
            this.txtComments.Name = "txtComments";
            this.txtComments.ReadOnly = true;
            // 
            // txtIsDeleted
            // 
            this.txtIsDeleted.DataPropertyName = "IsDeleted";
            this.txtIsDeleted.HeaderText = "IsDeleted";
            this.txtIsDeleted.Name = "txtIsDeleted";
            this.txtIsDeleted.ReadOnly = true;
            // 
            // txtLastUpdatedBy
            // 
            this.txtLastUpdatedBy.DataPropertyName = "LastUpdatedBy";
            this.txtLastUpdatedBy.HeaderText = "LastUpdatedBy";
            this.txtLastUpdatedBy.Name = "txtLastUpdatedBy";
            this.txtLastUpdatedBy.ReadOnly = true;
            // 
            // txtLastUpdatedDateTime
            // 
            this.txtLastUpdatedDateTime.DataPropertyName = "LastUpdatedDateTime";
            this.txtLastUpdatedDateTime.HeaderText = "LastUpdatedDateTime";
            this.txtLastUpdatedDateTime.Name = "txtLastUpdatedDateTime";
            this.txtLastUpdatedDateTime.ReadOnly = true;
            // 
            // txtMachineName
            // 
            this.txtMachineName.DataPropertyName = "MachineName";
            this.txtMachineName.HeaderText = "MachineName";
            this.txtMachineName.Name = "txtMachineName";
            this.txtMachineName.ReadOnly = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 7);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 27);
            this.button1.TabIndex = 14;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(29, 20);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(108, 52);
            this.button2.TabIndex = 15;
            this.button2.Text = "Pending Records";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.actionedby);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.requestor);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.completiondate);
            this.groupBox1.Controls.Add(this.completiontime);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.requestid);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.comments);
            this.groupBox1.Controls.Add(this.update);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.rejectionreason);
            this.groupBox1.Controls.Add(this.insert);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.records_rejected);
            this.groupBox1.Controls.Add(this.subject);
            this.groupBox1.Controls.Add(this.confirmationsentby);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.records_uploaded);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.receivedtime);
            this.groupBox1.Controls.Add(this.actioneddate);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.receiveddate);
            this.groupBox1.Controls.Add(this.actionedtime);
            this.groupBox1.Controls.Add(this.bankdetailsauthoriser);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(12, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1672, 396);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            // 
            // actionedby
            // 
            this.actionedby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.actionedby.FormattingEnabled = true;
            this.actionedby.Location = new System.Drawing.Point(324, 185);
            this.actionedby.Name = "actionedby";
            this.actionedby.Size = new System.Drawing.Size(237, 24);
            this.actionedby.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(235, 188);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 17);
            this.label8.TabIndex = 18;
            this.label8.Text = "Actioned By";
            // 
            // requestor
            // 
            this.requestor.FormattingEnabled = true;
            this.requestor.Location = new System.Drawing.Point(504, 25);
            this.requestor.Name = "requestor";
            this.requestor.Size = new System.Drawing.Size(334, 24);
            this.requestor.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.requestid_searchby);
            this.groupBox2.Controls.Add(this.subject_searchby);
            this.groupBox2.Location = new System.Drawing.Point(12, 464);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1672, 419);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1924, 998);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.todaysdate);
            this.Controls.Add(this.button1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form4";
            this.Text = "Bank Details Bulk Upload";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.records_rejected)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.records_uploaded)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker todaysdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.TextBox requestid;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button insert;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox comments;
        private System.Windows.Forms.TextBox subject;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker completiontime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker completiondate;
        private System.Windows.Forms.ComboBox bankdetailsauthoriser;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox confirmationsentby;
        private System.Windows.Forms.DateTimePicker receiveddate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker receivedtime;
        private System.Windows.Forms.ComboBox rejectionreason;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker actioneddate;
        private System.Windows.Forms.NumericUpDown records_rejected;
        private System.Windows.Forms.DateTimePicker actionedtime;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown records_uploaded;
        private System.Windows.Forms.TextBox subject_searchby;
        private System.Windows.Forms.TextBox requestid_searchby;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestor;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtBankDetailsAuthoriser;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtReceivedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtReceivedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtActionedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtActionedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtActionedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRecords_Uploaded;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRecords_Rejected;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRejectionReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtConfirmationEmailSentBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCompletionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCompletionTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtComments;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtIsDeleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtLastUpdatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtLastUpdatedDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtMachineName;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox requestor;
        private System.Windows.Forms.ComboBox actionedby;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}
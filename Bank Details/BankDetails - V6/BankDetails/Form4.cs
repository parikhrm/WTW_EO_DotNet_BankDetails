using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace BankDetails
{
    public partial class Form4 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 60000;//30 secs
            timer1.Tick += new System.EventHandler(timer1_Tick);
            timer1.Start();


            bankauthorizer_list();
            rejectionreason_list();
            confirmationsentby_list();
            reset_overall();
            requestor_list();
            actionedby_list();
        }

        public void reset_overall()
        {
            datagridview();
            requestid.Enabled = false;
            requestid.Text = string.Empty;
            requestor.Text = string.Empty;
            subject.Text = string.Empty;
            bankdetailsauthoriser.SelectedIndex = -1;
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            actioneddate.CustomFormat = " ";
            actionedtime.CustomFormat = " ";
            records_uploaded.Value = 0;
            records_rejected.Value = 0;
            rejectionreason.SelectedIndex = -1;
            confirmationsentby.SelectedIndex = -1;
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            comments.Text = string.Empty;
            todaysdate.Visible = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            insert.Enabled = true;
            update.Enabled = false;
            actionedby.SelectedIndex = -1;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            datagridview();
        }

        public void requestor_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Requestor obj_requestorlist = new Requestor();
                DataTable dtaa = new DataTable();
                obj_requestorlist.requestor_list(dtaa);
                requestor.DataSource = dtaa;
                requestor.DisplayMember = "Requestor";
                conn.Close();
                requestor.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void bankauthorizer_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                AuthorizerList obj_authorizerlist = new AuthorizerList();
                DataTable dtaa = new DataTable();
                obj_authorizerlist.authorizer_list(dtaa);
                bankdetailsauthoriser.DataSource = dtaa;
                bankdetailsauthoriser.DisplayMember = "Name";
                conn.Close();
                bankdetailsauthoriser.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void actionedby_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                ActionedBy obj_actionedby = new ActionedBy();
                DataTable dtaa = new DataTable();
                obj_actionedby.actionedby_list(dtaa);
                actionedby.DataSource = dtaa;
                actionedby.DisplayMember = "SPOEBy";
                conn.Close();
                actionedby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void rejectionreason_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RejectionReason obj_rejectionreason = new RejectionReason();
                DataTable dtaa = new DataTable();
                obj_rejectionreason.rejectionreason_list(dtaa);
                rejectionreason.DataSource = dtaa;
                rejectionreason.DisplayMember = "RejectionReason";
                conn.Close();
                rejectionreason.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void confirmationsentby_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SPOEBy obj_spoeby = new SPOEBy();
                DataTable dtaa = new DataTable();
                obj_spoeby.spoeby_list(dtaa);
                confirmationsentby.DataSource = dtaa;
                confirmationsentby.DisplayMember = "SPOEBy";
                conn.Close();
                confirmationsentby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void datagridview()
        {
            if (string.IsNullOrEmpty(requestid_searchby.Text) && string.IsNullOrEmpty(subject_searchby.Text))
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter();
                    DataTable dt = new DataTable();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,Records_Uploaded,Records_Rejected,RejectionReason,ConfirmationEmailSentBy,CompletionDate,CompletionTime,Comments from dbo.tbl_bankdetails_bulkupload_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 order by ReceivedDate desc";
                    cmd.ExecuteNonQuery();
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
            else if (!string.IsNullOrEmpty(requestid_searchby.Text) && string.IsNullOrEmpty(subject_searchby.Text))
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter();
                    DataTable dt = new DataTable();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,Records_Uploaded,Records_Rejected,RejectionReason,ConfirmationEmailSentBy,CompletionDate,CompletionTime,Comments from dbo.tbl_bankdetails_bulkupload_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and requestid like @requestid order by ReceivedDate desc";
                    cmd.Parameters.AddWithValue("@requestid", "%" + requestid_searchby.Text + "%");
                    cmd.ExecuteNonQuery();
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
            else if (string.IsNullOrEmpty(requestid_searchby.Text) && !string.IsNullOrEmpty(subject_searchby.Text))
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter();
                    DataTable dt = new DataTable();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,Records_Uploaded,Records_Rejected,RejectionReason,ConfirmationEmailSentBy,CompletionDate,CompletionTime,Comments from dbo.tbl_bankdetails_bulkupload_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and subject like @subject order by ReceivedDate desc";
                    cmd.Parameters.AddWithValue("@subject", "%" + subject_searchby.Text + "%");
                    cmd.ExecuteNonQuery();
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
            else if (!string.IsNullOrEmpty(requestid_searchby.Text) && !string.IsNullOrEmpty(subject_searchby.Text))
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter();
                    DataTable dt = new DataTable();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,Records_Uploaded,Records_Rejected,RejectionReason,ConfirmationEmailSentBy,CompletionDate,CompletionTime,Comments from dbo.tbl_bankdetails_bulkupload_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and subject like @subject and requestid like @requestid order by ReceivedDate desc";
                    cmd.Parameters.AddWithValue("@subject", "%" + subject_searchby.Text + "%");
                    cmd.Parameters.AddWithValue("@requestid", "%" + requestid_searchby.Text + "%");
                    cmd.ExecuteNonQuery();
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
        }

        private void insert_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to insert this record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                try
                {
                    cmd.Parameters.Clear();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_bankdetails_bulkupload_insert_dotnet";
                    cmd.Parameters.AddWithValue("@Requestor", requestor.Text);
                    cmd.Parameters.AddWithValue("@Subject", subject.Text);
                    cmd.Parameters.AddWithValue("@BankDetailsAuthoriser", bankdetailsauthoriser.Text);
                    cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ActionedDate", actioneddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ActionedTime", actionedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ActionedBy", actionedby.Text);
                    cmd.Parameters.AddWithValue("@Records_Uploaded", records_uploaded.Value);
                    cmd.Parameters.AddWithValue("@Records_Rejected", records_rejected.Value);
                    if (!string.IsNullOrEmpty(rejectionreason.Text))
                    {
                        cmd.Parameters.AddWithValue("@RejectionReason", rejectionreason.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@RejectionReason", DBNull.Value);
                    }
                    if (!string.IsNullOrEmpty(confirmationsentby.Text))
                    {
                        cmd.Parameters.AddWithValue("@ConfirmationEmailSentBy", confirmationsentby.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ConfirmationEmailSentBy", DBNull.Value);
                    }
                    if (completiondate.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                        cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                    }
                    if (!string.IsNullOrEmpty(comments.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments", comments.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                    }
                    cmd.Parameters.AddWithValue("@IsDeleted", 0);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                    //if conditions
                    if (string.IsNullOrEmpty(requestor.Text))
                    {
                        MessageBox.Show("Please update Requestor");
                    }
                    else if (string.IsNullOrEmpty(subject.Text))
                    {
                        MessageBox.Show("Please update Subject");
                    }
                    else if (string.IsNullOrEmpty(bankdetailsauthoriser.Text))
                    {
                        MessageBox.Show("Please update Bank Details Authoriser");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else if (receivedtime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Time");
                    }
                    else if (actioneddate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Actioned Date");
                    }
                    else if (actionedtime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Action Time");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannot be more than Today's date");
                    }
                    else if (actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Actioned Date cannot be more than Today's date");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && actioneddate.Text.Trim() != string.Empty && receiveddate.Value.Date > actioneddate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannot be more than Actioned Date");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                    {
                        MessageBox.Show("Received date cannot be greater than Completion Date");
                    }
                    else if (actioneddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && actioneddate.Value.Date > completiondate.Value.Date)
                    {
                        MessageBox.Show("Actioned Date cannnot be greater than Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Time");
                    }
                    else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (records_uploaded.Value == 0 && records_rejected.Value == 0)
                    {
                        MessageBox.Show("Please update records uploaded or records rejected");
                    }
                    else if (records_rejected.Value > 0 && string.IsNullOrEmpty(rejectionreason.Text))
                    {
                        MessageBox.Show("Please update Rejection Reason");
                    }
                    else if (!string.IsNullOrEmpty(rejectionreason.Text) && records_rejected.Value <= 0)
                    {
                        MessageBox.Show("Please update Records Rejected");
                    }
                    else if (!string.IsNullOrEmpty(confirmationsentby.Text) && completiondate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && string.IsNullOrEmpty(confirmationsentby.Text))
                    {
                        MessageBox.Show("Please update Confirmation Sent By");
                    }
                    else if (string.IsNullOrEmpty(actionedby.Text))
                    {
                        MessageBox.Show("Please update Actioned By");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else if (actioneddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else
                    {

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Inserted Successfully");
                        cmd.Parameters.Clear();
                        reset_overall();
                        conn.Close();
                    }

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details" + ab.ToString());
                }
            }
            else
            {
                requestid.Focus();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    requestid.Text = row.Cells["txtrequestID"].Value.ToString();
                    requestor.Text = row.Cells["txtRequestor"].Value.ToString();
                    subject.Text = row.Cells["txtSubject"].Value.ToString();
                    bankdetailsauthoriser.Text = row.Cells["txtBankDetailsAuthoriser"].Value.ToString();
                    receiveddate.Text = row.Cells["txtReceivedDate"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyy";
                    receivedtime.Text = row.Cells["txtReceivedTime"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    actioneddate.Text = row.Cells["txtActionedDate"].Value.ToString();
                    actioneddate.CustomFormat = "dd-MMMM-yyyy";
                    actionedtime.Text = row.Cells["txtActionedTime"].Value.ToString();
                    actionedtime.CustomFormat = "HH:mm:ss";
                    actionedby.Text = row.Cells["txtActionedBy"].Value.ToString();
                    records_uploaded.Value = Convert.ToInt32(row.Cells["txtRecords_Uploaded"].Value);
                    records_rejected.Value = Convert.ToInt32(row.Cells["txtRecords_Rejected"].Value);
                    if (!string.IsNullOrEmpty(row.Cells["txtRejectionReason"].Value.ToString()))
                    {
                        rejectionreason.Text = row.Cells["txtRejectionReason"].Value.ToString();
                    }
                    else
                    {
                        rejectionreason.SelectedIndex = -1;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtConfirmationEmailSentBy"].Value.ToString()))
                    {
                        confirmationsentby.Text = row.Cells["txtConfirmationEmailSentBy"].Value.ToString();
                    }
                    else
                    {
                        confirmationsentby.SelectedIndex = -1;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtCompletionDate"].Value.ToString()))
                    {
                        completiondate.Text = row.Cells["txtCompletionDate"].Value.ToString();
                        completiondate.CustomFormat = "dd-MMMM-yyyy";
                        completiontime.Text = row.Cells["txtCompletionTime"].Value.ToString();
                        completiontime.CustomFormat = "HH:mm:ss";
                    }
                    else
                    {
                        completiondate.CustomFormat = " ";
                        completiontime.CustomFormat = " ";
                    }
                    comments.Text = row.Cells["txtComments"].Value.ToString();
                    insert.Enabled = false;
                    update.Enabled = true;
                }
            }
            else
            {
                requestid.Focus();
            }
        }

        private void receiveddate_ValueChanged(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void receiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receiveddate.CustomFormat = " ";
            }
        }

        private void receiveddate_MouseHover(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void receivedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receivedtime.CustomFormat = " ";
            }
        }

        private void receivedtime_MouseDown(object sender, MouseEventArgs e)
        {
            receivedtime.Text = DateTime.Now.ToLongTimeString();
            receivedtime.CustomFormat = "HH:mm:ss";
        }

        private void receivedtime_MouseHover(object sender, EventArgs e)
        {
            receivedtime.Text = DateTime.Now.ToLongTimeString();
            receivedtime.CustomFormat = "HH:mm:ss";
        }

        private void actioneddate_ValueChanged(object sender, EventArgs e)
        {
            actioneddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void actioneddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                actioneddate.CustomFormat = " ";
            }
        }

        private void actioneddate_MouseHover(object sender, EventArgs e)
        {
            actioneddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void actionedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receivedtime.CustomFormat = " ";
            }
        }

        private void actionedtime_MouseDown(object sender, MouseEventArgs e)
        {
            actionedtime.Text = DateTime.Now.ToLongTimeString();
            actionedtime.CustomFormat = "HH:mm:ss";
        }

        private void actionedtime_MouseHover(object sender, EventArgs e)
        {
            actionedtime.Text = DateTime.Now.ToLongTimeString();
            actionedtime.CustomFormat = "HH:mm:ss";
        }

        private void completiondate_ValueChanged(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completiondate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiondate.CustomFormat = " ";
            }
        }

        private void completiondate_MouseHover(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completiontime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiontime.CustomFormat = " ";
            }
        }

        private void completiontime_MouseDown(object sender, MouseEventArgs e)
        {
            completiontime.Text = DateTime.Now.ToLongTimeString();
            completiontime.CustomFormat = "HH:mm:ss";
        }

        private void completiontime_MouseHover(object sender, EventArgs e)
        {
            completiontime.Text = DateTime.Now.ToLongTimeString();
            completiontime.CustomFormat = "HH:mm:ss";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 obj_form3 = new Form3();
            obj_form3.Show();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            foreach (DataGridViewRow myrow in dataGridView1.Rows)
            {
                if (!string.IsNullOrEmpty(myrow.Cells["txtCompletionDate"].Value.ToString()))
                {
                    myrow.DefaultCellStyle.BackColor = Color.Green;
                }
                else
                {
                    myrow.DefaultCellStyle.BackColor = Color.Orange;
                }
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to update this record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                try
                {
                    cmd.Parameters.Clear();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_bankdetails_bulkupload_update_dotnet";
                    cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                    cmd.Parameters.AddWithValue("@Requestor", requestor.Text);
                    cmd.Parameters.AddWithValue("@Subject", subject.Text);
                    cmd.Parameters.AddWithValue("@BankDetailsAuthoriser", bankdetailsauthoriser.Text);
                    cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ActionedDate", actioneddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ActionedTime", actionedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ActionedBy", actionedby.Text);
                    cmd.Parameters.AddWithValue("@Records_Uploaded", records_uploaded.Value);
                    cmd.Parameters.AddWithValue("@Records_Rejected", records_rejected.Value);
                    if (!string.IsNullOrEmpty(rejectionreason.Text))
                    {
                        cmd.Parameters.AddWithValue("@RejectionReason", rejectionreason.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@RejectionReason", DBNull.Value);
                    }
                    if (!string.IsNullOrEmpty(confirmationsentby.Text))
                    {
                        cmd.Parameters.AddWithValue("@ConfirmationEmailSentBy", confirmationsentby.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ConfirmationEmailSentBy", DBNull.Value);
                    }
                    if (completiondate.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                        cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                    }
                    if (!string.IsNullOrEmpty(comments.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments", comments.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                    }
                    cmd.Parameters.AddWithValue("@IsDeleted", 0);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                    //if conditions
                    if (string.IsNullOrEmpty(requestor.Text))
                    {
                        MessageBox.Show("Please update Requestor");
                    }
                    else if (string.IsNullOrEmpty(subject.Text))
                    {
                        MessageBox.Show("Please update Subject");
                    }
                    else if (string.IsNullOrEmpty(bankdetailsauthoriser.Text))
                    {
                        MessageBox.Show("Please update Bank Details Authoriser");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else if (receivedtime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Time");
                    }
                    else if (actioneddate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Actioned Date");
                    }
                    else if (actionedtime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Action Time");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannot be more than Today's date");
                    }
                    else if (actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Actioned Date cannot be more than Today's date");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && actioneddate.Text.Trim() != string.Empty && receiveddate.Value.Date > actioneddate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannot be more than Actioned Date");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                    {
                        MessageBox.Show("Received date cannot be greater than Completion Date");
                    }
                    else if (actioneddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && actioneddate.Value.Date > completiondate.Value.Date)
                    {
                        MessageBox.Show("Actioned Date cannnot be greater than Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Time");
                    }
                    else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (records_uploaded.Value == 0 && records_rejected.Value == 0)
                    {
                        MessageBox.Show("Please update records uploaded or records rejected");
                    }
                    else if (records_rejected.Value > 0 && string.IsNullOrEmpty(rejectionreason.Text))
                    {
                        MessageBox.Show("Please update Rejection Reason");
                    }
                    else if (!string.IsNullOrEmpty(rejectionreason.Text) && records_rejected.Value <= 0)
                    {
                        MessageBox.Show("Please update Records Rejected");
                    }
                    else if (!string.IsNullOrEmpty(confirmationsentby.Text) && completiondate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && string.IsNullOrEmpty(confirmationsentby.Text))
                    {
                        MessageBox.Show("Please update Confirmation Sent By");
                    }
                    else if (string.IsNullOrEmpty(actionedby.Text))
                    {
                        MessageBox.Show("Please update Actioned By");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else if (actioneddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else
                    {

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Updated Successfully");
                        cmd.Parameters.Clear();
                        reset_overall();
                        conn.Close();
                    }

                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details" + ab.ToString());
                }
            }
            else
            {
                requestid.Focus();
            }
        }

        private void rejectionreason_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                rejectionreason.SelectedIndex = -1;
            }
        }

        private void confirmationsentby_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                confirmationsentby.SelectedIndex = -1;
            }
        }

        private void requestid_searchby_TextChanged(object sender, EventArgs e)
        {
            datagridview();
        }

        private void subject_searchby_TextChanged(object sender, EventArgs e)
        {
            datagridview();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,Records_Uploaded,Records_Rejected,RejectionReason,ConfirmationEmailSentBy,CompletionDate,CompletionTime,Comments from tbl_bankdetails_bulkupload_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and completiondate is null order by ReceivedDate desc";
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }



    }
}

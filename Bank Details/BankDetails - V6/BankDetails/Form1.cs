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
    public partial class Form1 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 60000;//60 secs
            timer1.Tick += new System.EventHandler(timer1_Tick);
            timer1.Start();

            
            bankauthorizer_list();
            broadcategory_list();
            requestorbusinessunit_list();
            location_list();
            paymenttype_list();
            querysentby_list();
            spoeby_list();
            status_list();
            typeofreject_list();
            typeofrequest_list();
            requestor_list();
            actionedby_list();
            reset_overall();
        }

        public void reset_overall()
        {
            datagridview();
            todaysdate.Visible = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            requestid.Text = string.Empty;
            requestid.Enabled = false;
            requestor.Text = string.Empty;
            subject.Text = string.Empty;
            bankdetailsauthorizer.SelectedIndex = -1;
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            actioneddate.CustomFormat = " ";
            actionedtime.CustomFormat = " ";
            orgname.Text = string.Empty;
            orgid.Text = string.Empty;
            //rejectiondate.CustomFormat = " ";
            //rejectiontime.CustomFormat = " ";
            typeofreject.SelectedIndex = -1;
            broadcategory.SelectedIndex = -1;
            status.SelectedIndex = -1;
            spoeby.SelectedIndex = -1;
            actionedby.SelectedIndex = -1;
            noofcurrencies.Value = 1;
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            comments.Text = string.Empty;
            error.Text = string.Empty;
            requestorbusinessunit.SelectedIndex = -1;
            location.SelectedIndex = -1;
            querysentby.SelectedIndex = -1;
            paymenttype.SelectedIndex = -1;
            typeofrequest.SelectedIndex = -1;
            checkBox1.Checked = false;
            insert.Enabled = true;
            update.Enabled = false;
            rejectiondate.Visible = false;
            rejectiontime.Visible = false;
            //typeofreject.Enabled = false;
            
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
                bankdetailsauthorizer.DataSource = dtaa;
                bankdetailsauthorizer.DisplayMember = "Name";
                conn.Close();
                bankdetailsauthorizer.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void broadcategory_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                BroadCategory obj_broadcategory = new BroadCategory();
                DataTable dtaa = new DataTable();
                obj_broadcategory.broadcategory_list(dtaa);
                broadcategory.DataSource = dtaa;
                broadcategory.DisplayMember = "BroadCategory";
                conn.Close();
                broadcategory.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requestorbusinessunit_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                BusinessUnit obj_businessunit = new BusinessUnit();
                DataTable dtaa = new DataTable();
                obj_businessunit.requestorbusinessunit_list(dtaa);
                requestorbusinessunit.DataSource = dtaa;
                requestorbusinessunit.DisplayMember = "BusinessUnit";
                conn.Close();
                requestorbusinessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void location_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Location obj_location = new Location();
                DataTable dtaa = new DataTable();
                obj_location.location_list(dtaa);
                location.DataSource = dtaa;
                location.DisplayMember = "Location";
                conn.Close();
                location.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void paymenttype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                PaymentType obj_paymenttype = new PaymentType();
                DataTable dtaa = new DataTable();
                obj_paymenttype.paymenttype_list(dtaa);
                paymenttype.DataSource = dtaa;
                paymenttype.DisplayMember = "PaymentType";
                conn.Close();
                paymenttype.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void querysentby_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QuerySentBy obj_querysentby = new QuerySentBy();
                DataTable dtaa = new DataTable();
                obj_querysentby.querysentby_list(dtaa);
                querysentby.DataSource = dtaa;
                querysentby.DisplayMember = "QuerySentBy";
                conn.Close();
                querysentby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void spoeby_list()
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
                spoeby.DataSource = dtaa;
                spoeby.DisplayMember = "SPOEBy";
                conn.Close();
                spoeby.SelectedIndex = -1;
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

        public void status_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Status obj_status = new Status();
                DataTable dtaa = new DataTable();
                obj_status.status_list(dtaa);
                status.DataSource = dtaa;
                status.DisplayMember = "Status";
                conn.Close();
                status.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void typeofreject_list()
        {
            
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    TypeOfReject obj_typeofreject = new TypeOfReject();
                    DataTable dtaa = new DataTable();
                    obj_typeofreject.typeofreject_list(dtaa);
                    typeofreject.DataSource = dtaa;
                    typeofreject.DisplayMember = "TypeOfReject";
                    conn.Close();
                    typeofreject.SelectedIndex = -1;
                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            
        }

        public void typeofrequest_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                TypeOfRequest obj_typeofrequest = new TypeOfRequest();
                DataTable dtaa = new DataTable();
                obj_typeofrequest.typeofrequest_list(dtaa);
                typeofrequest.DataSource = dtaa;
                typeofrequest.DisplayMember = "TypeOfRequest";
                conn.Close();
                typeofrequest.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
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

        private void receiveddate_MouseHover(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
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
                actionedtime.CustomFormat = " ";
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

        private void rejectiondate_ValueChanged(object sender, EventArgs e)
        {
            rejectiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void rejectiondate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                rejectiondate.CustomFormat = " ";
            }
        }

        private void rejectiondate_MouseHover(object sender, EventArgs e)
        {
            rejectiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void rejectiontime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                rejectiontime.CustomFormat = " ";
            }
        }

        private void rejectiontime_MouseDown(object sender, MouseEventArgs e)
        {
            rejectiontime.Text = DateTime.Now.ToLongTimeString();
            rejectiontime.CustomFormat = "HH:mm:ss";
        }

        private void rejectiontime_MouseHover(object sender, EventArgs e)
        {
            rejectiontime.Text = DateTime.Now.ToLongTimeString();
            rejectiontime.CustomFormat = "HH:mm:ss";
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

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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
                        //cmd.CommandText = "insert into tbl_bankdetails_daily_dotnet(Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType,LastUpdatedBy,LastUpdatedDateTime,IsDeleted,MachineName) values (@Requestor,@Subject,@BankDetailsAuthoriser,@ReceivedDate,@ReceivedTime,@ActionedDate,@ActionedTime,@ActionedBy,@OrgName,@OrgID,@RejectionDate,@RejectionTime,@TypeOfReject,@BroadCategory,@Status,@SPOEBy,@NoOfCurrencies,@CompletionDate,@CompletionTime,@Comments,@Error,@BusinessUnit,@Location,@QuerySentBy,@TypoErrorRequest,@TypeOfRequest,@PaymentType,@LastUpdatedBy,@LastUpdatedDateTime,@IsDeleted,@MachineName)";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "usp_bankdetails_insert_dotnet";
                        cmd.Parameters.AddWithValue("@Requestor",requestor.Text);
                        cmd.Parameters.AddWithValue("@Subject",subject.Text);
                        cmd.Parameters.AddWithValue("@BankDetailsAuthoriser", bankdetailsauthorizer.Text);
                        cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                        cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                        cmd.Parameters.AddWithValue("@ActionedDate", actioneddate.Value.Date);
                        cmd.Parameters.AddWithValue("@ActionedTime", actionedtime.Value.ToLongTimeString());
                        cmd.Parameters.AddWithValue("@ActionedBy",actionedby.Text);
                        cmd.Parameters.AddWithValue("@OrgName",orgname.Text);
                        cmd.Parameters.AddWithValue("@OrgID",orgid.Text);
                        if (rejectiondate.Text.Trim() == string.Empty)
                        {
                            cmd.Parameters.AddWithValue("@RejectionDate", DBNull.Value);
                            cmd.Parameters.AddWithValue("@RejectionTime", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@RejectionDate", DBNull.Value);
                            cmd.Parameters.AddWithValue("@RejectionTime", DBNull.Value);
                        }
                        if (string.IsNullOrEmpty(typeofreject.Text))
                        {
                            cmd.Parameters.AddWithValue("@TypeOfReject", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@TypeOfReject", typeofreject.Text);
                        }
                        if (string.IsNullOrEmpty(broadcategory.Text))
                        {
                            cmd.Parameters.AddWithValue("@BroadCategory", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@BroadCategory", broadcategory.Text);
                        }
                        cmd.Parameters.AddWithValue("@Status",status.Text);
                        if (string.IsNullOrEmpty(spoeby.Text))
                        {
                            cmd.Parameters.AddWithValue("@SPOEBy", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@SPOEBy", spoeby.Text);
                        }
                        cmd.Parameters.AddWithValue("@NoOfCurrencies",noofcurrencies.Value);
                        if (completiondate.Text.Trim() == string.Empty)
                        {
                            cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                            cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                            cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                        }
                        if (string.IsNullOrEmpty(comments.Text))
                        {
                            cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Comments", comments.Text);
                        }
                        if (string.IsNullOrEmpty(error.Text))
                        {
                            cmd.Parameters.AddWithValue("@Error", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Error", error.Text);
                        }
                        cmd.Parameters.AddWithValue("@BusinessUnit", requestorbusinessunit.Text);
                        cmd.Parameters.AddWithValue("@Location",location.Text);
                        if (string.IsNullOrEmpty(querysentby.Text))
                        {
                            cmd.Parameters.AddWithValue("@QuerySentBy", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@QuerySentBy", querysentby.Text);
                        }
                        if (checkBox1.Checked == true)
                        {
                            cmd.Parameters.AddWithValue("@TypoErrorRequest", 1);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@TypoErrorRequest", 0);
                        }
                        cmd.Parameters.AddWithValue("@TypeOfRequest", typeofrequest.Text);
                        cmd.Parameters.AddWithValue("@PaymentType",paymenttype.Text);
                        cmd.Parameters.AddWithValue("@LastUpdatedBy",Environment.UserName.ToString());
                        cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                        cmd.Parameters.AddWithValue("@IsDeleted",0);
                        cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());

                        //if conditions
                        if (string.IsNullOrEmpty(requestor.Text))
                        {
                            MessageBox.Show("Please update Requestor Name");
                        }
                        else if (string.IsNullOrEmpty(subject.Text))
                        {
                            MessageBox.Show("Please update Subject");
                        }
                        else if (string.IsNullOrEmpty(bankdetailsauthorizer.Text))
                        {
                            MessageBox.Show("Please update Bank Details Authorizer");
                        }
                        else if (receiveddate.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("Please update Received Date");
                        }
                        else if (receivedtime.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("Please update Received Time");
                        }
                        else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                        {
                            MessageBox.Show("Received Date cannot be more than Today's date");
                        }
                        //else if (actioneddate.Text.Trim() == string.Empty)
                        //{
                        //    MessageBox.Show("Please update Actioned Date");
                        //}
                        //else if (actionedtime.Text.Trim() == string.Empty)
                        //{
                        //    MessageBox.Show("Please update Actioned Time");
                        //}
                        //else if (actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date > todaysdate.Value.Date)
                        //{
                        //    MessageBox.Show("Actioned Date cannot be more than Today's date");
                        //}
                        else if (string.IsNullOrEmpty(actionedby.Text))
                        {
                            MessageBox.Show("Please update Actioned By");
                        }
                        else if (string.IsNullOrEmpty(orgname.Text))
                        {
                            MessageBox.Show("Please update OrgName");
                        }
                        else if (string.IsNullOrEmpty(orgid.Text))
                        {
                            MessageBox.Show("Please update OrgID");
                        }
                        //else if (status.Text == "Reject" && rejectiondate.Text.Trim() == string.Empty)
                        //{
                        //    MessageBox.Show("Please update Rejection Date");
                        //}
                        //else if (rejectiondate.Text.Trim() != string.Empty && rejectiontime.Text.Trim() == string.Empty)
                        //{
                        //    MessageBox.Show("Please update Rejection Time");
                        //}
                        //else if (rejectiondate.Text.Trim() == string.Empty && rejectiontime.Text.Trim() != string.Empty)
                        //{
                        //    MessageBox.Show("Please update Rejection Date");
                        //}
                        //else if (rejectiondate.Text.Trim() != string.Empty && rejectiondate.Value.Date > todaysdate.Value.Date)
                        //{
                        //    MessageBox.Show("Rejection Date cannot be more than Todays date");
                        //}
                        else if (status.Text == "Reject" && string.IsNullOrEmpty(typeofreject.Text))
                        {
                            MessageBox.Show("Please update Type Of Reject");
                        }
                        else if (status.Text == "Reject" && string.IsNullOrEmpty(broadcategory.Text))
                        {
                            MessageBox.Show("Please update Broad Category");
                        }
                        else if (completiondate.Text.Trim() != string.Empty && string.IsNullOrEmpty(spoeby.Text) && status.Text == "Uploaded In Eclipse")
                        {
                            MessageBox.Show("Please update SPOE By");
                        }
                        else if (!string.IsNullOrEmpty(spoeby.Text) && completiondate.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("Please update Completion Date");
                        }
                        else if (status.Text == "Reject" && completiondate.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("Please update Completion Date");
                        }
                        else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("Please update Completion Time");
                        }
                        else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                        {
                            MessageBox.Show("Please update Completion Date");
                        }
                        else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                        {
                            MessageBox.Show("Completion Date cannot be more than Todays date");
                        }
                        else if (string.IsNullOrEmpty(typeofrequest.Text))
                        {
                            MessageBox.Show("Please update Type Of Request");
                        }
                        else if (string.IsNullOrEmpty(paymenttype.Text))
                        {
                            MessageBox.Show("Please update Payment Type");
                        }
                        else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                        {
                            MessageBox.Show("Received Date cannnot be greater than Completion Date");
                        }
                        else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && completiondate.Value.Date < receiveddate.Value.Date)
                        {
                            MessageBox.Show("Completion Date cannnot be less than Received Date");
                        }
                        //else if (receiveddate.Text.Trim() != string.Empty && actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date < receiveddate.Value.Date)
                        //{
                        //    MessageBox.Show("Actioned Date cannot be less than Received Date");
                        //}
                        //else if (actioneddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && actioneddate.Value.Date > completiondate.Value.Date)
                        //{
                        //    MessageBox.Show("Action Date cannot be greater than Completion Date");
                        //}
                        else if (string.IsNullOrEmpty(status.Text))
                        {
                            MessageBox.Show("Please update Status");
                        }
                        else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                        {
                            MessageBox.Show("Please update Requestor Business Unit");
                        }
                        else if (string.IsNullOrEmpty(location.Text))
                        {
                            MessageBox.Show("Please update Location");
                        }
                        else if (!string.IsNullOrEmpty(actionedby.Text) && !string.IsNullOrEmpty(spoeby.Text) && actionedby.Text == spoeby.Text)
                        {
                            MessageBox.Show("SPOE By and Actioned By cannot be the same person");
                        }
                        else if (receiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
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

        private void typeofreject_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                typeofreject.SelectedIndex = -1;
            }
        }

        private void broadcategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                broadcategory.SelectedIndex = -1;
            }
        }

        private void spoeby_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                spoeby.SelectedIndex = -1;
            }
        }

        private void querysentby_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                querysentby.SelectedIndex = -1;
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
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType from dbo.tbl_bankdetails_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and convert(date,receiveddate) >= eomonth(getdate(),-2)  order by ReceivedDate desc";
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
            else if (!string.IsNullOrEmpty(requestid_searchby.Text))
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
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType from dbo.tbl_bankdetails_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and requestid like @requestid order by RequestID desc";
                    cmd.Parameters.AddWithValue("@requestid","%" + requestid_searchby.Text + "%");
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
            else if (!string.IsNullOrEmpty(subject_searchby.Text))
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
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType from dbo.tbl_bankdetails_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and subject like @subject order by ReceivedDate desc";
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
            else if (!string.IsNullOrEmpty(subject_searchby.Text) && !string.IsNullOrEmpty(requestid_searchby.Text))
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
                    cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType from dbo.tbl_bankdetails_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and subject like @subject and requestid like @requestid order by ReceivedDate desc";
                    cmd.Parameters.AddWithValue("@subject", "%" + subject_searchby.Text + "%");
                    cmd.Parameters.AddWithValue("@requestid",  "%" + requestid_searchby.Text + "%");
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

        private void requestid_searchby_TextChanged(object sender, EventArgs e)
        {
            datagridview();
        }

        private void subject_searchby_TextChanged(object sender, EventArgs e)
        {
            datagridview();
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
                    bankdetailsauthorizer.Text = row.Cells["txtBankDetailsAuthoriser"].Value.ToString();
                    receiveddate.Text = row.Cells["txtReceivedDate"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyyy";
                    receivedtime.Text = row.Cells["txtReceivedTime"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    actioneddate.Text = row.Cells["txtActionedDate"].Value.ToString();
                    actioneddate.CustomFormat = "dd-MMMM-yyyy";
                    actionedtime.Text = row.Cells["txtActionedTime"].Value.ToString();
                    actionedtime.CustomFormat = "HH:mm:ss";
                    orgname.Text = row.Cells["txtOrgName"].Value.ToString();
                    orgid.Text = row.Cells["txtOrgID"].Value.ToString();
                    //if (!string.IsNullOrEmpty(row.Cells["txtRejectionDate"].Value.ToString()))
                    //{
                    //    rejectiondate.Text = row.Cells["txtRejectionDate"].Value.ToString();
                    //    rejectiondate.CustomFormat = "dd-MMMM-yyyy";
                    //    rejectiontime.Text = row.Cells["txtRejectionTime"].Value.ToString();
                    //    rejectiontime.CustomFormat = "HH:mm:ss";
                    //}
                    //else
                    //{
                    //    rejectiondate.CustomFormat = " ";
                    //    rejectiontime.CustomFormat = " ";
                    //}
                    if (!string.IsNullOrEmpty(row.Cells["txtTypeOfReject"].Value.ToString()))
                    {
                        typeofreject.Text = row.Cells["txtTypeOfReject"].Value.ToString();
                    }
                    else
                    {
                        typeofreject.SelectedIndex = -1;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtBroadCategory"].Value.ToString()))
                    {
                        broadcategory.Text = row.Cells["txtBroadCategory"].Value.ToString();
                    }
                    else
                    {
                        broadcategory.SelectedIndex = -1;
                    }
                    status.Text = row.Cells["txtStatus"].Value.ToString();
                    actionedby.Text = row.Cells["txtActionedBy"].Value.ToString();
                    if (!string.IsNullOrEmpty(row.Cells["txtSPOEBy"].Value.ToString()))
                    {
                        spoeby.Text = row.Cells["txtSPOEBy"].Value.ToString();
                    }
                    else
                    {
                        spoeby.SelectedIndex = -1;
                    }
                    noofcurrencies.Value = Convert.ToInt32(row.Cells["txtNoOfCurrencies"].Value);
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
                    if (!string.IsNullOrEmpty(row.Cells["txtComments"].Value.ToString()))
                    {
                        comments.Text = row.Cells["txtComments"].Value.ToString();
                    }
                    else
                    {
                        comments.Text = string.Empty;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtError"].Value.ToString()))
                    {
                        error.Text = row.Cells["txtError"].Value.ToString();
                    }
                    else
                    {
                        error.Text = string.Empty;
                    }
                    requestorbusinessunit.Text = row.Cells["txtBusinessUnit"].Value.ToString();
                    location.Text = row.Cells["txtLocation"].Value.ToString();
                    if (!string.IsNullOrEmpty(row.Cells["txtQuerySentBy"].Value.ToString()))
                    {
                        querysentby.Text = row.Cells["txtQuerySentBy"].Value.ToString();
                    }
                    else
                    {
                        querysentby.SelectedIndex = -1;
                    }
                    paymenttype.Text = row.Cells["txtPaymentType"].Value.ToString();
                    typeofrequest.Text = row.Cells["txtTypeOfRequest"].Value.ToString();
                    if (Convert.ToInt32(row.Cells["txtTypoErrorRequest"].Value) == 1)
                    {
                        checkBox1.Checked = true;
                    }
                    else
                    {
                        checkBox1.Checked = false;
                    }
                    insert.Enabled = false;
                    update.Enabled = true;
                }
            }
            else
            {
                requestid.Focus();
            }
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
                    //cmd.CommandText = "insert into tbl_bankdetails_daily_dotnet(Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType,LastUpdatedBy,LastUpdatedDateTime,IsDeleted,MachineName) values (@Requestor,@Subject,@BankDetailsAuthoriser,@ReceivedDate,@ReceivedTime,@ActionedDate,@ActionedTime,@ActionedBy,@OrgName,@OrgID,@RejectionDate,@RejectionTime,@TypeOfReject,@BroadCategory,@Status,@SPOEBy,@NoOfCurrencies,@CompletionDate,@CompletionTime,@Comments,@Error,@BusinessUnit,@Location,@QuerySentBy,@TypoErrorRequest,@TypeOfRequest,@PaymentType,@LastUpdatedBy,@LastUpdatedDateTime,@IsDeleted,@MachineName)";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_bankdetails_update_dotnet";
                    cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                    cmd.Parameters.AddWithValue("@Requestor", requestor.Text);
                    cmd.Parameters.AddWithValue("@Subject", subject.Text);
                    cmd.Parameters.AddWithValue("@BankDetailsAuthoriser", bankdetailsauthorizer.Text);
                    cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                    //cmd.Parameters.AddWithValue("@ActionedDate", DBNull.Value);
                    //cmd.Parameters.AddWithValue("@ActionedTime", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ActionedDate", actioneddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ActionedTime", actionedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ActionedBy", actionedby.Text);
                    cmd.Parameters.AddWithValue("@OrgName", orgname.Text);
                    cmd.Parameters.AddWithValue("@OrgID", orgid.Text);
                    if (rejectiondate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@RejectionDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RejectionTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@RejectionDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RejectionTime", DBNull.Value);
                    }
                    if (string.IsNullOrEmpty(typeofreject.Text))
                    {
                        cmd.Parameters.AddWithValue("@TypeOfReject", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@TypeOfReject", typeofreject.Text);
                    }
                    if (string.IsNullOrEmpty(broadcategory.Text))
                    {
                        cmd.Parameters.AddWithValue("@BroadCategory", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@BroadCategory", broadcategory.Text);
                    }
                    cmd.Parameters.AddWithValue("@Status", status.Text);
                    if (string.IsNullOrEmpty(spoeby.Text))
                    {
                        cmd.Parameters.AddWithValue("@SPOEBy", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@SPOEBy", spoeby.Text);
                    }
                    cmd.Parameters.AddWithValue("@NoOfCurrencies", noofcurrencies.Value);
                    if (completiondate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                        cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                    }
                    if (string.IsNullOrEmpty(comments.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", comments.Text);
                    }
                    if (string.IsNullOrEmpty(error.Text))
                    {
                        cmd.Parameters.AddWithValue("@Error", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Error", error.Text);
                    }
                    cmd.Parameters.AddWithValue("@BusinessUnit", requestorbusinessunit.Text);
                    cmd.Parameters.AddWithValue("@Location", location.Text);
                    if (string.IsNullOrEmpty(querysentby.Text))
                    {
                        cmd.Parameters.AddWithValue("@QuerySentBy", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QuerySentBy", querysentby.Text);
                    }
                    if (checkBox1.Checked == true)
                    {
                        cmd.Parameters.AddWithValue("@TypoErrorRequest", 1);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@TypoErrorRequest", 0);
                    }
                    cmd.Parameters.AddWithValue("@TypeOfRequest", typeofrequest.Text);
                    cmd.Parameters.AddWithValue("@PaymentType", paymenttype.Text);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@IsDeleted", 0);
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                    //if conditions
                    if (string.IsNullOrEmpty(requestor.Text))
                    {
                        MessageBox.Show("Please update Requestor Name");
                    }
                    else if (string.IsNullOrEmpty(subject.Text))
                    {
                        MessageBox.Show("Please update Subject");
                    }
                    else if (string.IsNullOrEmpty(bankdetailsauthorizer.Text))
                    {
                        MessageBox.Show("Please update Bank Details Authorizer");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Date");
                    }
                    else if (receivedtime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Received Time");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannot be more than Today's date");
                    }
                    //else if (actioneddate.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please update Actioned Date");
                    //}
                    //else if (actionedtime.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please update Actioned Time");
                    //}
                    //else if (actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date > todaysdate.Value.Date)
                    //{
                    //    MessageBox.Show("Actioned Date cannot be more than Today's date");
                    //}
                    else if (string.IsNullOrEmpty(actionedby.Text))
                    {
                        MessageBox.Show("Please update Actioned By");
                    }
                    else if (string.IsNullOrEmpty(orgname.Text))
                    {
                        MessageBox.Show("Please update OrgName");
                    }
                    else if (string.IsNullOrEmpty(orgid.Text))
                    {
                        MessageBox.Show("Please update OrgID");
                    }
                    //else if (status.Text == "Reject" && rejectiondate.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please update Rejection Date");
                    //}
                    //else if (rejectiondate.Text.Trim() != string.Empty && rejectiontime.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please update Rejection Time");
                    //}
                    //else if (rejectiondate.Text.Trim() == string.Empty && rejectiontime.Text.Trim() != string.Empty)
                    //{
                    //    MessageBox.Show("Please update Rejection Date");
                    //}
                    //else if (rejectiondate.Text.Trim() != string.Empty && rejectiondate.Value.Date > todaysdate.Value.Date)
                    //{
                    //    MessageBox.Show("Rejection Date cannot be more than Todays date");
                    //}
                    else if (status.Text == "Reject" && string.IsNullOrEmpty(typeofreject.Text))
                    {
                        MessageBox.Show("Please update Type Of Reject");
                    }
                    else if (status.Text == "Reject" && string.IsNullOrEmpty(broadcategory.Text))
                    {
                        MessageBox.Show("Please update Broad Category");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && string.IsNullOrEmpty(spoeby.Text) && status.Text == "Uploaded In Eclipse")
                    {
                        MessageBox.Show("Please update SPOE By");
                    }
                    else if (!string.IsNullOrEmpty(spoeby.Text) && completiondate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (status.Text == "Reject" && completiondate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Completion Time");
                    }
                    else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                    {
                        MessageBox.Show("Please update Completion Date");
                    }
                    else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Completion Date cannot be more than Todays date");
                    }
                    else if (string.IsNullOrEmpty(typeofrequest.Text))
                    {
                        MessageBox.Show("Please update Type Of Request");
                    }
                    else if (string.IsNullOrEmpty(paymenttype.Text))
                    {
                        MessageBox.Show("Please update Payment Type");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                    {
                        MessageBox.Show("Received Date cannnot be greater than Completion Date");
                    }
                    else if (receiveddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && completiondate.Value.Date < receiveddate.Value.Date)
                    {
                        MessageBox.Show("Completion Date cannnot be less than Received Date");
                    }
                    //else if (receiveddate.Text.Trim() != string.Empty && actioneddate.Text.Trim() != string.Empty && actioneddate.Value.Date < receiveddate.Value.Date)
                    //{
                    //    MessageBox.Show("Actioned Date cannot be less than Received Date");
                    //}
                    //else if (actioneddate.Text.Trim() != string.Empty && completiondate.Text.Trim() != string.Empty && actioneddate.Value.Date > completiondate.Value.Date)
                    //{
                    //    MessageBox.Show("Action Date cannot be greater than Completion Date");
                    //}
                    else if (string.IsNullOrEmpty(status.Text))
                    {
                        MessageBox.Show("Please update Status");
                    }
                    else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                    {
                        MessageBox.Show("Please update Requestor Business Unit");
                    }
                    else if (string.IsNullOrEmpty(location.Text))
                    {
                        MessageBox.Show("Please update Location");
                    }
                    else if (!string.IsNullOrEmpty(actionedby.Text) && !string.IsNullOrEmpty(spoeby.Text) && actionedby.Text == spoeby.Text)
                    {
                        MessageBox.Show("SPOE By and Actioned By cannot be the same person");
                    }
                    else if (receiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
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
                cmd.CommandText = "select RequestID,Requestor,Subject,BankDetailsAuthoriser,ReceivedDate,ReceivedTime,ActionedDate,ActionedTime,ActionedBy,OrgName,OrgID,RejectionDate,RejectionTime,TypeOfReject,BroadCategory,Status,SPOEBy,NoOfCurrencies,CompletionDate,CompletionTime,Comments,Error,BusinessUnit,Location,QuerySentBy,TypoErrorRequest,TypeOfRequest,PaymentType from tbl_bankdetails_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and completiondate is null order by ReceivedDate desc";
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

        private void broadcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //typeofreject_list();
            //typeofreject.Enabled = true;
        }

        private void dataGridView1_MouseLeave(object sender, EventArgs e)
        {
            
        }
    }
}

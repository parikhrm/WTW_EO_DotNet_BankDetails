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
    public partial class MFCMumbai : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        public MFCMumbai()
        {
            InitializeComponent();
        }

        private void MFCMumbai_Load(object sender, EventArgs e)
        {
            processtype_list();
            globaldirectory_list();
            checktype_list();
            reset_overall();
        }

        public void reset_overall()
        {
            
            requestid.Text = string.Empty;
            requestid.Enabled = false;
            requestoremailaddress.Text = string.Empty;
            subject.Text = string.Empty;
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            todaysdate.Visible = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            segmentname.SelectedIndex = -1;
            businessunit.SelectedIndex = -1;
            country.SelectedIndex = -1;
            processtype.SelectedIndex = -1;
            activitytype.SelectedIndex = -1;
            activitytype.Enabled = false;
            projectactivitytype.SelectedIndex = -1;
            noofrecords.Value = 1;
            queryraiseddate.CustomFormat = " ";
            queryraisedtime.CustomFormat = " ";
            queryresolveddate.CustomFormat = " ";
            queryresolvedtime.CustomFormat = " ";
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            comments.Text = string.Empty;
            checktype.SelectedIndex = -1;
            insert.Enabled = true;
            update.Enabled = false;
            datagridview_display_overall();
            datagridview_click.Visible = false;
            datagridview_click.Enabled = false;
        }

        public void processtype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                ProcessTypeActivityType obj_processtype = new ProcessTypeActivityType();
                DataTable dtaa = new DataTable();
                obj_processtype.processtype_list(dtaa);
                processtype.DataSource = dtaa;
                processtype.DisplayMember = "ProcessType";
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void activitytype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                ProcessTypeActivityType obj_activitytype = new ProcessTypeActivityType();
                DataTable dtaa = new DataTable();
                obj_activitytype.activitytype_list(dtaa,processtype.Text);
                activitytype.DataSource = dtaa;
                activitytype.DisplayMember = "ActivityType";
                activitytype.Enabled = true;
                conn.Close();
                activitytype.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void checktype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                CheckType obj_checktype = new CheckType();
                DataTable dtaa = new DataTable();
                obj_checktype.checktype_list(dtaa);
                checktype.DataSource = dtaa;
                checktype.DisplayMember = "CheckType";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void globaldirectory_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa_segment = new DataTable();
                DataTable dtaa_businessunit = new DataTable();
                DataTable dtaa_country = new DataTable();
                obj_globaldirectory.businessunit_list(dtaa_businessunit);
                obj_globaldirectory.segmentname_list(dtaa_segment);
                obj_globaldirectory.country_list(dtaa_country);
                segmentname.DataSource = dtaa_segment;
                segmentname.DisplayMember = "SegmentName";
                businessunit.DataSource = dtaa_businessunit;
                businessunit.DisplayMember = "BusinessUnit";
                country.DataSource = dtaa_country;
                country.DisplayMember = "Country";
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void autopopulate_segment()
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
                cmd.CommandText = "exec usp_mfcmumbai_segment_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                segmentname.DataSource = dt;
                segmentname.DisplayMember = "Segment";
                conn.Close();
                segmentname.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void autopopulate_country()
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
                cmd.CommandText = "exec usp_mfcmumbai_country_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                country.DataSource = dt;
                country.DisplayMember = "Country";
                conn.Close();
                country.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void autopopulate_businessunit()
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
                cmd.CommandText = "exec usp_mfcmumbai_businessunit_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                businessunit.DataSource = dt;
                businessunit.DisplayMember = "BusinessUnit";
                conn.Close();
                businessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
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

        private void queryraiseddate_ValueChanged(object sender, EventArgs e)
        {
            queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryraiseddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraiseddate.CustomFormat = " ";
            }
        }

        private void queryraisedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraisedtime.CustomFormat = " ";
            }
        }

        private void queryraisedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryraisedtime.Text = DateTime.Now.ToLongTimeString();
            queryraisedtime.CustomFormat = "HH:mm:ss";
        }

        private void queryresolveddate_ValueChanged(object sender, EventArgs e)
        {
            queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryresolveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolveddate.CustomFormat = " ";
            }
        }

        private void queryresolvedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolvedtime.CustomFormat = " ";
            }
        }

        private void queryresolvedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryresolvedtime.Text = DateTime.Now.ToLongTimeString();
            queryresolvedtime.CustomFormat = "HH:mm:ss";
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

        private void receiveddate_MouseHover(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void receivedtime_MouseHover(object sender, EventArgs e)
        {
            receivedtime.Text = DateTime.Now.ToLongTimeString();
            receivedtime.CustomFormat = "HH:mm:ss";
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void processtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            activitytype_list();
        }

        private void requestoremailaddress_TextChanged(object sender, EventArgs e)
        {
            if (datagridview_click.Enabled == false)
            {
                autopopulate_businessunit();
                autopopulate_country();
                autopopulate_segment();
            }
        }

        private void insert_Click(object sender, EventArgs e)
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
                cmd.CommandText = "dbo.usp_mfcmumbaiworkflow_insert_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                cmd.Parameters.AddWithValue("@CheckType", checktype.Text);
                if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                }
                if (string.IsNullOrEmpty(subject.Text))
                {
                    cmd.Parameters.AddWithValue("@Subject", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Subject", subject.Text);
                }
                cmd.Parameters.AddWithValue("@ReceivedDate",receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                if (string.IsNullOrEmpty(segmentname.Text))
                {
                    cmd.Parameters.AddWithValue("@SegmentName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                }
                if (string.IsNullOrEmpty(businessunit.Text))
                {
                    cmd.Parameters.AddWithValue("@BusinessUnit", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BusinessUnit", businessunit.Text);
                }
                cmd.Parameters.AddWithValue("@ProcessType",processtype.Text);
                cmd.Parameters.AddWithValue("@ActivityType",activitytype.Text);
                if (string.IsNullOrEmpty(projectactivitytype.Text))
                {
                    cmd.Parameters.AddWithValue("@ProjectActivityType", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ProjectActivityType", projectactivitytype.Text);
                }
                cmd.Parameters.AddWithValue("@NoOfRecords",noofrecords.Value);
                if (string.IsNullOrEmpty(country.Text))
                {
                    cmd.Parameters.AddWithValue("@Country", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Country", country.Text);
                }
               
                if (queryraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                }
                if (queryresolveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                }
                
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
                cmd.Parameters.AddWithValue("@LastUpdatedBy",Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime",DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());

                //if conditions
                if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (string.IsNullOrEmpty(subject.Text))
                {
                    MessageBox.Show("Please update Subject");
                }
                else if (string.IsNullOrEmpty(checktype.Text))
                {
                    MessageBox.Show("Please update Check Type");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than todays date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than today's date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Resolved Date cannot be more than today's date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be more than today's date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && receiveddate.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more the Query Resolved Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (queryresolveddate.Text.Trim() == string.Empty && queryresolvedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Time");
                }
                else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (string.IsNullOrEmpty(processtype.Text))
                {
                    MessageBox.Show("Please update Process Type");
                }
                else if (string.IsNullOrEmpty(activitytype.Text))
                {
                    MessageBox.Show("Please update Activity Type");
                }
                else if (noofrecords.Value <= 0)
                {
                    MessageBox.Show("Please update No Of Records");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date or Completion Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void update_Click(object sender, EventArgs e)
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
                cmd.CommandText = "dbo.usp_mfcmumbaiworkflow_update_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                cmd.Parameters.AddWithValue("@CheckType", checktype.Text);
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                }
                if (string.IsNullOrEmpty(subject.Text))
                {
                    cmd.Parameters.AddWithValue("@Subject", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Subject", subject.Text);
                }
                cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                if (string.IsNullOrEmpty(segmentname.Text))
                {
                    cmd.Parameters.AddWithValue("@SegmentName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                }
                if (string.IsNullOrEmpty(businessunit.Text))
                {
                    cmd.Parameters.AddWithValue("@BusinessUnit", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@BusinessUnit", businessunit.Text);
                }
                cmd.Parameters.AddWithValue("@ProcessType", processtype.Text);
                cmd.Parameters.AddWithValue("@ActivityType", activitytype.Text);
                if (string.IsNullOrEmpty(projectactivitytype.Text))
                {
                    cmd.Parameters.AddWithValue("@ProjectActivityType", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ProjectActivityType", projectactivitytype.Text);
                }
                cmd.Parameters.AddWithValue("@NoOfRecords", noofrecords.Value);
                if (string.IsNullOrEmpty(country.Text))
                {
                    cmd.Parameters.AddWithValue("@Country", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Country", country.Text);
                }

                if (queryraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                }
                if (queryresolveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                }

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
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                //if conditions
                if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (string.IsNullOrEmpty(subject.Text))
                {
                    MessageBox.Show("Please update Subject");
                }
                else if (string.IsNullOrEmpty(checktype.Text))
                {
                    MessageBox.Show("Please update Check Type");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (receiveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than todays date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than today's date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Resolved Date cannot be more than today's date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be more than today's date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && receiveddate.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && receiveddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more the Query Resolved Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && receiveddate.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (queryresolveddate.Text.Trim() == string.Empty && queryresolvedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Time");
                }
                else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (string.IsNullOrEmpty(processtype.Text))
                {
                    MessageBox.Show("Please update Process Type");
                }
                else if (string.IsNullOrEmpty(activitytype.Text))
                {
                    MessageBox.Show("Please update Activity Type");
                }
                else if (noofrecords.Value <= 0)
                {
                    MessageBox.Show("Please update No Of Records");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date or Completion Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void segmentname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                segmentname.SelectedIndex = -1;
            }
        }

        private void businessunit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                businessunit.SelectedIndex = -1;
            }
        }

        private void country_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                country.SelectedIndex = -1;
            }
        }

        public void datagridview_display_overall()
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
                if (string.IsNullOrEmpty(searchby_requestid.Text) && string.IsNullOrEmpty(searchby_subject.Text))
                {
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select RequestID,CheckType,RequestorEmailAddress,Subject,ReceivedDate,ReceivedTime,SegmentName,BusinessUnit,ProcessType,ActivityType,ProjectActivityType,NoOfRecords,Country,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,CompletionDate,CompletionTime,Comments,LastUpdatedBy from dbo.tbl_mfcmumbai_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and lastupdatedby = @intid order by RequestID desc";
                    cmd.Parameters.AddWithValue("@intid", Environment.UserName.ToString());
                }
                else
                {
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_mfcmumbai_workflow_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchby_subject.Text))
                    {
                        cmd.Parameters.AddWithValue("@subject", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@subject", searchby_subject.Text);
                    }
                    if (string.IsNullOrEmpty(searchby_requestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@requestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requestid", searchby_requestid.Text);
                    }
                }
                //if (string.IsNullOrEmpty(searchby_requestid.Text) && string.IsNullOrEmpty(searchby_subject.Text))
                //{
                //    cmd.CommandText = "select RequestID,CheckType,RequestorEmailAddress,Subject,ReceivedDate,ReceivedTime,SegmentName,BusinessUnit,ProcessType,ActivityType,ProjectActivityType,NoOfRecords,Country,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,CompletionDate,CompletionTime,Comments,LastUpdatedBy from dbo.tbl_mfcmumbai_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 order by RequestID asc";
                //}
                //else if (string.IsNullOrEmpty(searchby_requestid.Text) && !string.IsNullOrEmpty(searchby_subject.Text))
                //{
                //    cmd.CommandText = "select RequestID,CheckType,RequestorEmailAddress,Subject,ReceivedDate,ReceivedTime,SegmentName,BusinessUnit,ProcessType,ActivityType,ProjectActivityType,NoOfRecords,Country,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,CompletionDate,CompletionTime,Comments,LastUpdatedBy from dbo.tbl_mfcmumbai_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and Subject like @Subject order by RequestID asc";
                //    cmd.Parameters.AddWithValue("@Subject","%" + searchby_subject.Text + "%");
                //}
                //else if (!string.IsNullOrEmpty(searchby_requestid.Text) && string.IsNullOrEmpty(searchby_subject.Text))
                //{
                //    cmd.CommandText = "select RequestID,CheckType,RequestorEmailAddress,Subject,ReceivedDate,ReceivedTime,SegmentName,BusinessUnit,ProcessType,ActivityType,ProjectActivityType,NoOfRecords,Country,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,CompletionDate,CompletionTime,Comments,LastUpdatedBy from dbo.tbl_mfcmumbai_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and RequestID = @RequestID order by RequestID asc";
                //    cmd.Parameters.AddWithValue("@RequestID", searchby_requestid.Text);
                //}
                //else if (!string.IsNullOrEmpty(searchby_requestid.Text) && !string.IsNullOrEmpty(searchby_subject.Text))
                //{
                //    cmd.CommandText = "select RequestID,CheckType,RequestorEmailAddress,Subject,ReceivedDate,ReceivedTime,SegmentName,BusinessUnit,ProcessType,ActivityType,ProjectActivityType,NoOfRecords,Country,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,CompletionDate,CompletionTime,Comments,LastUpdatedBy from dbo.tbl_mfcmumbai_daily_dotnet with(nolock) where 1=1 and IsDeleted = 0 and RequestID = @RequestID and Subject like @Subject order by RequestID asc";
                //    cmd.Parameters.AddWithValue("@RequestID", searchby_requestid.Text);
                //    cmd.Parameters.AddWithValue("@Subject", "%" + searchby_subject.Text + "%");
                //}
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

        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                datagridview_click.Enabled = true;
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    checktype.Text = row.Cells["txtCheckType"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txtRequestorEmailAddress"].Value.ToString()))
                    {
                        requestoremailaddress.Text = string.Empty;
                    }
                    else
                    {
                        requestoremailaddress.Text = row.Cells["txtRequestorEmailAddress"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSubject"].Value.ToString()))
                    {
                        subject.Text = string.Empty;
                    }
                    else
                    {
                        subject.Text = row.Cells["txtSubject"].Value.ToString();
                    }
                    receiveddate.Text = row.Cells["txtReceivedDate"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyy";
                    receivedtime.Text = row.Cells["txtReceivedTime"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    if (string.IsNullOrEmpty(row.Cells["txtSegmentName"].Value.ToString()))
                    {
                        segmentname.SelectedIndex = -1;
                    }
                    else
                    {
                        segmentname.Text = row.Cells["txtSegmentName"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtBusinessUnit"].Value.ToString()))
                    {
                        businessunit.SelectedIndex = -1;
                    }
                    else
                    {
                        businessunit.Text = row.Cells["txtBusinessUnit"].Value.ToString();
                    }
                    processtype.Text = row.Cells["txtProcessType"].Value.ToString();
                    activitytype.Text = row.Cells["txtActivityType"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txtProjectActivityType"].Value.ToString()))
                    {
                        projectactivitytype.SelectedIndex = -1;
                    }
                    else
                    {
                        projectactivitytype.Text = row.Cells["txtProjectActivityType"].Value.ToString();
                    }
                    noofrecords.Value = Convert.ToInt32(row.Cells["txtNoOfRecords"].Value.ToString());
                    if (string.IsNullOrEmpty(row.Cells["txtCountry"].Value.ToString()))
                    {
                        country.SelectedIndex = -1;
                    }
                    else
                    {
                        country.Text = row.Cells["txtCountry"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryRaisedDate"].Value.ToString()))
                    {
                        queryraiseddate.CustomFormat = " ";
                        queryraisedtime.CustomFormat = " ";
                    }
                    else
                    {
                        queryraiseddate.Text = row.Cells["txtQueryRaisedDate"].Value.ToString();
                        queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
                        queryraisedtime.Text = row.Cells["txtQueryRaisedTime"].Value.ToString();
                        queryraisedtime.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryResolvedDate"].Value.ToString()))
                    {
                        queryresolveddate.CustomFormat = " ";
                        queryresolvedtime.CustomFormat = " ";
                    }
                    else
                    {
                        queryresolveddate.Text = row.Cells["txtQueryResolvedDate"].Value.ToString();
                        queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
                        queryresolvedtime.Text = row.Cells["txtQueryResolvedTime"].Value.ToString();
                        queryresolvedtime.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtCompletionDate"].Value.ToString()))
                    {
                        completiondate.CustomFormat = " ";
                        completiontime.CustomFormat = " ";
                    }
                    else
                    {
                        completiondate.Text = row.Cells["txtCompletionDate"].Value.ToString();
                        completiondate.CustomFormat = "dd-MMMM-yyyy";
                        completiontime.Text = row.Cells["txtCompletionTime"].Value.ToString();
                        completiontime.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtComments"].Value.ToString()))
                    {
                        comments.Text = string.Empty;
                    }
                    else
                    {
                        comments.Text = row.Cells["txtComments"].Value.ToString();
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

       

        private void businessunit_TextUpdate(object sender, EventArgs e)
        {
            
        }

        private void datagridview_businessunit_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = this.datagridview_businessunit.Rows[e.RowIndex];
            //    businessunit.Text = row.Cells["txtNewBU"].Value.ToString();
            //}
        }

        private void datagridview_businessunit_MouseHover(object sender, EventArgs e)
        {
            businessunit.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_MFCMumbai_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 obj_form3 = new Form3();
            obj_form3.Show();
        }

        private void completiondate_MouseHover(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completiontime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void completiontime_MouseHover(object sender, EventArgs e)
        {
            completiontime.Text = DateTime.Now.ToLongTimeString();
            completiontime.CustomFormat = "HH:mm:ss";
        }

        private void searchby_subject_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchby_requestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }


    }
}

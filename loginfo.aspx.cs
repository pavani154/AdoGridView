using System;
using System.Data;
using System.Data.SqlClient;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace loginAdo.Net
{
    public partial class loginfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindGridData();
        }
        protected void btnSubmit_Click(object sender , EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginAdoDatabase;" + "Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Insert into loginfo" + "Values('" + txtUsername.Text + " ','" + txtPassword.Text + "')",con);
                cmd.ExecuteNonQuery();
        }
        private void BindGridData()
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginAdoDatabase;" + "Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from loginfo", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource = ds;
            grdData.DataBind();
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginAdoDatabase;" + "Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update loginfo set Password='" + txtPassword.Text + "' where Username='" + txtUsername.Text +"'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginAdoDatabase;" + "Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete from loginfo where Username='" + txtUsername.Text + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection con= new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginAdoDatabase;" + "Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from loginfo wheree Username like'%"+txtUsername.Text + "'", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            grdData.DataSource= ds;
            grdData.DataBind();


        }


        protected void grdData_PageIndexChanging(object sender,GridViewPageEventArgs e)
        {
            grdData.PageIndex = e.NewPageIndex;
            BindGridData();
        }
        protected void grdData_RowEditing(object sender,GridViewEditEventArgs e)
        {
            grdData.EditIndex = e.NewEditIndex;
            BindGridData();
        }
        protected void grdData_rowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdData.EditIndex = -1;
            BindGridData();
        }
        protected void grdData_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginfo;" + "Integrated Security=True");
            con.Open();
            GridViewRow grd = grdData.Rows[e.RowIndex];
            int uid = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);
            string Username = ((TextBox)grd.FindControl("txtUsername")).Text;
            string Password = ((TextBox)grd.FindControl("txtPassword")).Text;
            //string username=((TextBox)grd.Rows[e.RowIndex].Cells[1].Controls[0].Text;
            //string Password=((TextBox)grdData.Rows[e.RowIndex].
            //Cells[2].Control[0]).Text;
            SqlCommand cmd = new SqlCommand("update loginfo set Username=lakshman," + "Password=lakshman234 where uid=id", con);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("Password", Password);
            cmd.Parameters.AddWithValue("id", uid);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGridData();
        }

        protected void grdData_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=PAVANISREE\\SQLEXPRESS;" + "Initial Catalog=loginfo;" + "Integrated Security=True");
            con.Open();

            int id = Convert.ToInt32(grdData.DataKeys[e.RowIndex].Value);

                string query = "DELETE FROM loginfo WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                
                cmd.ExecuteNonQuery();
            con.Close();

            BindGridData();
        }

    }

}
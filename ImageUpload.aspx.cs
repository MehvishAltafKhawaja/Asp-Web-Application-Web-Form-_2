using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.IO;

namespace AdvanceProject
{
    public partial class ImageUpload : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["imagedb"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                getGridImages();

            }
            if(IsPostBack)
            {
                getGridImages();
            }
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string path = Server.MapPath("/images");
            if (FileUpload1.HasFile)
            {
                string filename = Path.GetFileName(FileUpload1.FileName);
                string ext = Path.GetExtension(filename);
                HttpPostedFile postedfile = FileUpload1.PostedFile;
                int length = postedfile.ContentLength;
                if (ext.ToLower() == ".jpg" || ext.ToLower() == ".jpeg" || ext.ToLower() == ".png")
                {
                    if (length <= 1000000)
                    {
                        FileUpload1.SaveAs(path + filename);
                        string name = "/images/" + filename;
                        string query = "insert into imagedb values(@img)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@img", name);
                        con.Open();
                        int a = cmd.ExecuteNonQuery();
                        if (a > 0)
                        {
                            Label1.Text = "Image Uploaded Successfully";
                            Label1.ForeColor = System.Drawing.Color.Green;
                            Label1.Visible = true;
                            getGridImages();
                        }
                        else
                        {
                            Label1.Text = "Image Not Uploaded";
                            Label1.ForeColor = System.Drawing.Color.Red;
                            Label1.Visible = true;
                        }
                        con.Close();
                    }
                    else
                    {
                        Label1.Text = "Size of Image should be lesethen 1Mb";
                        Label1.ForeColor = System.Drawing.Color.Red;
                        Label1.Visible = true;
                    }
                }
                else
                {
                    Label1.Text = "Image format should be jpg, jpeg, png";
                    Label1.ForeColor = System.Drawing.Color.Red;
                    Label1.Visible = true;
                }
            }
            else
            {
                Label1.Text = "Select an image for uploading";
                Label1.ForeColor = System.Drawing.Color.Red;
                Label1.Visible = true;
            }
        }

        void getGridImages()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from imagedb";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable data = new DataTable();
            sda.Fill(data);
            GridView1.DataSource = data;
            GridView1.DataBind();
        }
       
    }
}
using _77NeoWeb.prg;
using _77NeoWeb.Prg.PrgIngenieria;
using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _77NeoWeb.Forms.Almacen
{
    public partial class FrmAlertaReservaPenRevisar : System.Web.UI.Page
    {
        ClsConexion Cnx = new ClsConexion();
        DataTable Idioma = new DataTable();
        DataTable DT = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Login77"] == null)
            {
                if (Cnx.GetProduccion().Trim().Equals("Y")) { Response.Redirect("~/FrmAcceso.aspx"); }
            }
            ViewState["PFileName"] = System.IO.Path.GetFileNameWithoutExtension(Request.PhysicalPath); // Nombre del archivo 
            Page.Title = "";
            if (Session["C77U"] == null)
            {
                Session["C77U"] = "";
                if (Cnx.GetProduccion().Trim().Equals("N"))
                {
                    Session["C77U"] = Cnx.GetUsr(); //00000082|00000133
                    Session["D[BX"] = Cnx.GetBD();//|DbNeoDempV2  |DbNeoAda | DbNeoHCT
                    Session["$VR"] = Cnx.GetSvr();
                    Session["V$U@"] = Cnx.GetUsSvr();
                    Session["P@$"] = Cnx.GetPas();
                    Session["N77U"] = Session["D[BX"];
                    Session["Nit77Cia"] = Cnx.GetNit(); // 811035879-1 TwoGoWo |800019344-4  DbNeoAda | 860064038-4 DbNeoHCT
                    Session["!dC!@"] = Cnx.GetIdCia();
                    Session["77IDM"] = Cnx.GetIdm();
                }
            }
            if (!IsPostBack)
            {
                TitForm.Text = "";
                IdiomaControles();
                BindModalRvNew();
                // Llama a la función JavaScript para iniciar el parpadeo
                string S_Mensj = "";
                DataRow[] Result = Idioma.Select("Objeto= 'MensjAlert'");
                foreach (DataRow row in Result)
                { S_Mensj = row["Texto"].ToString().Trim(); }//NUEVA ALERTA.
                string script = string.Format("startFlash('{0}','{1}');", S_Mensj, "red");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "FlashTitle", script, true);
            }
        }
        protected void IdiomaControles()
        {
            Idioma.Columns.Add("Objeto", typeof(string));
            Idioma.Columns.Add("Texto", typeof(string));
            using (SqlConnection sqlCon = new SqlConnection(Cnx.BaseDatosPrmtr()))
            {
                string LtxtSql = "EXEC Idioma @I,@F1,@F2,@F3,@F4";
                SqlCommand SC = new SqlCommand(LtxtSql, sqlCon);
                SC.Parameters.AddWithValue("@I", Session["77IDM"].ToString().Trim());
                SC.Parameters.AddWithValue("@F1", ViewState["PFileName"]);
                SC.Parameters.AddWithValue("@F2", "");
                SC.Parameters.AddWithValue("@F3", "");
                SC.Parameters.AddWithValue("@F4", "");
                sqlCon.Open();
                SqlDataReader tbl = SC.ExecuteReader();
                while (tbl.Read())  //Todos los objetos
                {
                    string bO = tbl["Objeto"].ToString().Trim();
                    string bT = tbl["Texto"].ToString().Trim();
                    Idioma.Rows.Add(bO, bT);
                    if (bO.Equals("Caption"))
                    { Page.Title = bT; ViewState["PageTit"] = bT; }
                    TitForm.Text = bO.Equals("Titulo") ? bT : TitForm.Text;                    
                    GrdAlrta.EmptyDataText = bO.Equals("SinRegistros") ? bT : GrdAlrta.EmptyDataText;
                    GrdAlrta.Columns[1].HeaderText = bO.Equals("LblOTMstr") ? bT : GrdAlrta.Columns[1].HeaderText;
                    GrdAlrta.Columns[2].HeaderText = bO.Equals("GrdPos") ? bT : GrdAlrta.Columns[2].HeaderText;
                    GrdAlrta.Columns[3].HeaderText = bO.Equals("ReferenciaMst") ? bT : GrdAlrta.Columns[3].HeaderText;
                    GrdAlrta.Columns[5].HeaderText = bO.Equals("GrdCantSol") ? bT : GrdAlrta.Columns[5].HeaderText;
                    GrdAlrta.Columns[6].HeaderText = bO.Equals("GrdCantEnt") ? bT : GrdAlrta.Columns[6].HeaderText;
                    GrdAlrta.Columns[7].HeaderText = bO.Equals("GrdStok") ? bT : GrdAlrta.Columns[7].HeaderText;
                    GrdAlrta.Columns[8].HeaderText = bO.Equals("GrdCantInsp") ? bT : GrdAlrta.Columns[8].HeaderText;
                    GrdAlrta.Columns[9].HeaderText = bO.Equals("GrdSP") ? bT : GrdAlrta.Columns[9].HeaderText;
                    GrdAlrta.Columns[10].HeaderText = bO.Equals("LblUsrMstr") ? bT : GrdAlrta.Columns[10].HeaderText;
                    GrdAlrta.Columns[11].HeaderText = bO.Equals("GrdDate") ? bT : GrdAlrta.Columns[11].HeaderText;
                    BtnExportar.Text = bO.Equals("BtnExportMstr") ? bT : BtnExportar.Text;
                    BtnVerificado.Text = bO.Equals("BtnCerrarMst") ? bT : BtnVerificado.Text;
                }
                sqlCon.Close();
                ViewState["TablaIdioma"] = Idioma;
            }
        }
        protected string AnchoGrid = "80%"; // Asignas width  dinámicamente al estilo CentrarGridV2
        protected string TopGrid = "15px"; // Asigna top  dinámicamente al estilo CentrarGridV2
        protected string AltoGrid = "400px"; // Asigna Alto de la Div
        protected void BindModalRvNew()
        {
            Cnx.SelecBD();
            using (SqlConnection sqlConB = new SqlConnection(Cnx.GetConex()))
            {
                string VbTxtSql = "EXEC SP_PANTALLA_Reserva 8, @Cs,'','','',0,0,0, @ICC,'01-1-2009','01-01-1900','01-01-1900'";

                sqlConB.Open();
                using (SqlCommand SC = new SqlCommand(VbTxtSql, sqlConB))
                {
                    SC.Parameters.AddWithValue("@Cs", Session["C77U"].ToString());
                    SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);

                    using (SqlDataAdapter DAB = new SqlDataAdapter())
                    {
                        DAB.SelectCommand = SC;
                        DAB.Fill(DT);
                        if (DT.Rows.Count > 0) { GrdAlrta.DataSource = DT; GrdAlrta.DataBind(); }
                        else { GrdAlrta.DataSource = null; GrdAlrta.DataBind(); }
                        ViewState["DT"] = DT;
                    }
                }
            }
        }       
        protected void GrdAlrta_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView dr = e.Row.DataItem as DataRowView;
                Literal litSmfro = (Literal)e.Row.FindControl("litSmfro");

                if (dr["Revisado"].ToString().Equals("0")) { litSmfro.Text = "<i class='bi bi-circle-fill semaforo-alerta' style='color:Orange; font-size:20px;'></i>"; }
                else { litSmfro.Text = "<i class='bi bi-circle-fill' style='color:Green; font-size:20px;'></i>"; }
            }
        }
        protected void BtnVerificado_Click(object sender, EventArgs e)
        {
            Cnx.SelecBD();
            using (SqlConnection SCx = new SqlConnection(Cnx.GetConex()))
            {
                string S_Qry = string.Format("DELETE FROM TblAlertaUsuario WHERE CodUsuario = '{0}' AND IdAlerta= {1} AND IdConfigCia ={2}",
                                                Session["C77U"].ToString(), 3, Session["!dC!@"]);
                SCx.Open();
                using (SqlCommand SC = new SqlCommand(S_Qry, SCx))
                { SC.ExecuteNonQuery(); }
            }
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), "window.close();", true);
        }
        protected void BtnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Title = ViewState["PageTit"].ToString().Trim();
                DT = (DataTable)ViewState["DT"];
                string StSql, VbNomRpt = "Reserva Nueva";
                CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
                CursorIdioma.Alimentar("CurExportRsvNew", Session["77IDM"].ToString().Trim());
                StSql = "EXEC Consultas_General_Logistica 12,'','','CurExportRsvNew',0, 0,@ICC,'01-01-1','01-01-1'";
                Idioma = (DataTable)ViewState["TablaIdioma"];
                DataRow[] Result = Idioma.Select("Objeto= 'Caption'");
                foreach (DataRow row in Result)
                { VbNomRpt = row["Texto"].ToString().Trim(); }// 
                Cnx.SelecBD();
                using (SqlConnection con = new SqlConnection(Cnx.GetConex()))
                {
                    using (SqlCommand SC = new SqlCommand(StSql, con))
                    {
                        SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                        SC.CommandTimeout = 90000000;
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            SC.Connection = con;
                            sda.SelectCommand = SC;
                            using (DataSet ds = new DataSet())
                            {
                                sda.Fill(ds);

                                ds.Tables[0].TableName = Session["NomExprt"].ToString();
                                using (XLWorkbook wb = new XLWorkbook())
                                {
                                    foreach (DataTable dt in ds.Tables)
                                    {
                                        wb.Worksheets.Add(dt);
                                    }
                                    Response.Clear();
                                    Response.Buffer = true;
                                    Response.ContentType = "application/ms-excel";
                                    Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomRpt));
                                    Response.Charset = "";
                                    using (MemoryStream MyMemoryStream = new MemoryStream())
                                    {
                                        wb.SaveAs(MyMemoryStream);
                                        MyMemoryStream.WriteTo(Response.OutputStream);
                                        Response.Flush();
                                        Response.End();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                string VbcatUs = Session["C77U"].ToString(), VbcatNArc = ViewState["PFileName"].ToString(), VbcatVer = Session["77Version"].ToString(), VbcatAct = Session["77Act"].ToString();
                Cnx.UpdateErrorV2(VbcatUs, VbcatNArc, "Exportar Alerta Reservas nuevas", Ex.StackTrace.Substring(Ex.StackTrace.Length > 300 ? Ex.StackTrace.Length - 300 : 0, 300), Ex.Message, VbcatVer, VbcatAct);
            }
        }
    }
}
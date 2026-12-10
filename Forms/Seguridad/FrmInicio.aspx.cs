using _77NeoWeb.prg;
using _77NeoWeb.Prg;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace _77NeoWeb.Forms.Seguridad
{
    public partial class FrmInicio : System.Web.UI.Page
    {
        ClsConexion Cnx = new ClsConexion();
        AlertRvaNew Alrt = new AlertRvaNew();
        DataTable Idioma = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = string.Format("Inicio");
            if (Session["Login77"] == null)
            {
                if (Cnx.GetProduccion().Trim().Equals("Y")) { Response.Redirect("~/FrmAcceso.aspx"); }
            }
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
                LblVersion.Text = "Version " + Session["77Version"];
                if (Session["77IDM"].ToString() == "4")
                {
                    TitForm.Text = "Sistema Gestión Aeronáutico";
                }
                else { TitForm.Text = "Aeronautical Management System"; }
                //this.Master.AlrtNewRva();
                //01 Codigo para Abrir las alertas que se ejecuta solo al iniciar el sistema
                DataSet DSAlrta = new DataSet();
                string LtxtSql = string.Format("EXEC SP_Generar_Alertas 1000,'{0}','','','',0,0,0,{1},'01-12-00','02-10-00','03-10-00'", Session["C77U"], Session["!dC!@"]);
                DSAlrta = Cnx.DSET(LtxtSql);
                DSAlrta.Tables[0].TableName = "Alerta";
                var sb = new StringBuilder();
                string S_NomFrm;
                foreach (DataRow row in DSAlrta.Tables["Alerta"].Rows)
                {
                    S_NomFrm = row["Frm"].ToString();
                    string url = ResolveUrl(row["RutaFRM"].ToString().TrimEnd('/') + "/" + S_NomFrm);
                    string urlSegura = HttpUtility.JavaScriptStringEncode(url);
                    Session["Al3r7_" + S_NomFrm.ToLower()] = "ALERTA";   // una clave por formulario
                    sb.Append("window.open('" + urlSegura + "', '_blank');");
                    CerrarFrmExterno.CerrarVentana(S_NomFrm);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "abrirTodos", sb.ToString(), true);
                // Fin 01
            }
        }
    }
}
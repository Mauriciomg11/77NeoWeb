using _77NeoWeb.prg;
using _77NeoWeb.Prg.PrgIngenieria;
using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _77NeoWeb.Forms.InventariosCompras
{
    public partial class FrmReportesLogistica : System.Web.UI.Page
    {
        ClsConexion Cnx = new ClsConexion();
        DataSet DSTDdl = new DataSet();
        DataSet DSRepara = new DataSet();
        DataSet DSEstdComp = new DataSet();
        DataTable DTCncl = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Login77"] == null)
            {
                if (Cnx.GetProduccion().Trim().Equals("Y")) { Response.Redirect("~/FrmAcceso.aspx"); }
            }
            ViewState["PFileName"] = System.IO.Path.GetFileNameWithoutExtension(Request.PhysicalPath); // Nombre del archivo  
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
                MlVw.ActiveViewIndex = 0;
                TitForm.Text = "XXX";
                ViewState["NS"] = "77NEO-77NEO";
                string VbM = Convert.ToString(DateTime.UtcNow.Month);
                string VbY = Convert.ToString(DateTime.UtcNow.Year);
                string fecha = string.Format("{0}-{1}-{2}", VbY, VbM, "01");
                DateTime VbFecID = Convert.ToDateTime("01/01/1900");
                TxtFechI.Text = string.Format("{0:yyyy-MM-dd}", VbFecID);
                TxtFechF.Text = string.Format("{0:yyyy-MM-dd}", DateTime.UtcNow);
                TxtFechECI.Text = string.Format("{0:yyyy-MM-dd}", VbFecID);
                TxtFechECF.Text = string.Format("{0:yyyy-MM-dd}", DateTime.UtcNow);
                RdbRpAll.Checked = true;
                RdbECAll.Checked = true;
                ModSeguridad();
                BindDdl("UPD");
            }
            ScriptManager.RegisterClientScriptBlock(this, GetType(), "none", "<script>myFuncionddl();</script>", false);
        }
        protected void Page_Init(object sender, EventArgs e)
        { Context.Items["CodFExtra"] = new string[] { "0", "FrmReportesLogistica" }; }
        protected void ModSeguridad()
        {
            ViewState["VblIngMS"] = 1;
            ViewState["VblModMS"] = 1;
            ViewState["VblEliMS"] = 1;
            ViewState["VblImpMS"] = 1;
            ClsPermisos ClsP = new ClsPermisos();
            string VbPC = Cnx.GetIpPubl();
            ClsP.Acceder(Session["C77U"].ToString(), ViewState["PFileName"].ToString().Trim() + ".aspx", VbPC);
            if (ClsP.GetAccesoFrm() == 0)
            { Response.Redirect("~/Forms/Seguridad/FrmInicio.aspx"); }
            if (ClsP.GetIngresar() == 0) { ViewState["VblIngMS"] = 0; }
            if (ClsP.GetModificar() == 0) { ViewState["VblModMS"] = 0; BtnOrgnzPond.Visible = false; }
            if (ClsP.GetConsultar() == 0) { }
            if (ClsP.GetImprimir() == 0) { }
            if (ClsP.GetEliminar() == 0) { ViewState["VblEliMS"] = 0; }
            if (ClsP.GetCE1() == 0) { }
            if (ClsP.GetCE2() == 0) { }
            if (ClsP.GetCE3() == 0) { }
            if (ClsP.GetCE4() == 0) { }
            if (ClsP.GetCE5() == 0) { }
            if (ClsP.GetCE6() == 0) { }
            IdiomaControles();
        }
        protected void IdiomaControles()
        {
            Trdctr.Cargar(Session["77IDM"].ToString());
            Trdctr.Traducir(this, Trdctr.ListaCodF());
            ViewState["PageTit"] = Trdctr.Mensaje("Caption").Trim();
            Page.Title = Trdctr.Mensaje("Caption").Trim();
            TitForm.Text = Trdctr.Mensaje("Titulo").Trim();
            // ************************************************************ Cerrar ************************************************************
            IbtCerrarConcil.ToolTip = Trdctr.Mensaje("CerrarVentana").Trim();
            IbtCerrarCompPend.ToolTip = IbtCerrarConcil.ToolTip;
            IbtCerrarInvetr.ToolTip = IbtCerrarConcil.ToolTip;
            IbtCerrarEyS.ToolTip = IbtCerrarConcil.ToolTip;
            IbtCerrarImpr.ToolTip = IbtCerrarConcil.ToolTip;
            IbtCerrarOrgnzP.ToolTip = IbtCerrarConcil.ToolTip;
            // ************************************************************ placeholder ************************************************************
            string S_PH = Trdctr.Mensaje("placeholder").Trim();
            TxtECDocBusq.Attributes.Add("placeholder", S_PH);
            TxtRpDocBusq.Attributes.Add("placeholder", S_PH);
            // ************************************************************ Estado Compra ************************************************************
            RdbECAll.Text = RdbRpAll.Text;
            CkbECPend.Text = CkbRpPend.Text;
            IbtECBusqueda.ToolTip = Trdctr.Mensaje("BtnConsultarGral").Trim();

            LblFechECI.Text = Trdctr.Mensaje("LblFechI").Trim();
            LblFechECF.Text = Trdctr.Mensaje("LblFechF").Trim();
            GrdDetEstdComp.EmptyDataText = Trdctr.Mensaje("SinRegistros").Trim();
            string S_Cotiz = Trdctr.Mensaje("RdbECCot"); //Cotizacion
            var Gr_CCot = Trdctr.BuscarColumna(GrdDetEstdComp, "CCotiza"); if (Gr_CCot != null) Gr_CCot.HeaderText = S_Cotiz;
            string S_Comp = Trdctr.Mensaje("RdbECComp"); //Compra
            var Gr_CCom = Trdctr.BuscarColumna(GrdDetEstdComp, "CNumComp"); if (Gr_CCom != null) Gr_CCom.HeaderText = S_Comp;
            string S_UnMed = Trdctr.Mensaje("GrdUndMstr"); // Medida
            var Gr_CUM = Trdctr.BuscarColumna(GrdDetEstdComp, "CUM"); if (Gr_CUM != null) Gr_CUM.HeaderText = S_UnMed;
            string S_UnDesp = Trdctr.Mensaje("UndDesp"); // U Medida despach
            var Gr_CUMD = Trdctr.BuscarColumna(GrdDetEstdComp, "CUndDes"); if (Gr_CUMD != null) Gr_CUMD.HeaderText = S_UnDesp;
            string S_PPT = Trdctr.Mensaje("PPT"); // Propuesta
            var Gr_CPPT = Trdctr.BuscarColumna(GrdDetEstdComp, "CPPT"); if (Gr_CPPT != null) Gr_CPPT.HeaderText = S_PPT;
            // ************************************************************ Reparaciones ************************************************************
            RdbRpCot.Text = S_Cotiz;
            RdbRpCodRepa.Text = Trdctr.Mensaje("GrdDetRepa.RCodRp");
            RdbRpProv.Text = Trdctr.Mensaje("RdbECProv");
            IbtRpBusqueda.ToolTip = IbtECBusqueda.ToolTip;
            IbtExcelHisAlmaRepa.ToolTip = Trdctr.Mensaje("BtnReparaciones.ToolTip");
            GrdDetRepa.EmptyDataText = GrdDetEstdComp.EmptyDataText;
            string S_Ped = Trdctr.Mensaje("GrdDetEstdComp.CPedido"); //Pedido
            var Gr_RPed = Trdctr.BuscarColumna(GrdDetRepa, "RCodPdd"); if (Gr_RPed != null) Gr_RPed.HeaderText = S_Ped;
            string S_FPed = Trdctr.Mensaje("GrdDetEstdComp.CFPedido"); //Fec Pedido
            var Gr_RFP = Trdctr.BuscarColumna(GrdDetRepa, "RFPedd"); if (Gr_RFP != null) Gr_RFP.HeaderText = S_FPed;
            var Gr_RCot = Trdctr.BuscarColumna(GrdDetRepa, "RCot"); if (Gr_RCot != null) Gr_RCot.HeaderText = S_Cotiz;
            string S_Repa = Trdctr.Mensaje("GrdDetRepa.RCodRp"); //Reparacion
            var Gr_Rrepa = Trdctr.BuscarColumna(GrdDetRepa, "RCodRp"); if (Gr_Rrepa != null) Gr_Rrepa.HeaderText = S_Repa;
            string S_Tipo = Trdctr.Mensaje("GrdDetEstdComp.CTipo"); //Tipo
            var Gr_RTip = Trdctr.BuscarColumna(GrdDetRepa, "RTip"); if (Gr_RTip != null) Gr_RTip.HeaderText = S_Tipo;
            string S_CantE = Trdctr.Mensaje("GrdDetEstdComp.CCantEnt"); //Cant Entregada
            var Gr_RCantE = Trdctr.BuscarColumna(GrdDetRepa, "RCantE"); if (Gr_RCantE != null) Gr_RCantE.HeaderText = S_CantE;
            string S_Std = Trdctr.Mensaje("GrdDetEstdComp.CEstd"); //Estado
            var Gr_RStd = Trdctr.BuscarColumna(GrdDetRepa, "REstd"); if (Gr_RStd != null) Gr_RStd.HeaderText = S_Std;
            string S_Exp = Trdctr.Mensaje("GrdDetEstdComp.CExprt"); //Exportacion
            var Gr_RExp = Trdctr.BuscarColumna(GrdDetRepa, "RExpor"); if (Gr_RExp != null) Gr_RExp.HeaderText = S_Exp;
            string S_Imp = Trdctr.Mensaje("GrdDetEstdComp.CImprt"); //Importacion
            var Gr_RImp = Trdctr.BuscarColumna(GrdDetRepa, "RImpor"); if (Gr_RImp != null) Gr_RImp.HeaderText = S_Imp;
            string S_DocPr = Trdctr.Mensaje("GrdDetEstdComp.CDocPrv"); //Doc Proveedor
            var Gr_RDocP = Trdctr.BuscarColumna(GrdDetRepa, "RDocPrv"); if (Gr_RDocP != null) Gr_RDocP.HeaderText = S_DocPr;
            string S_Prov = Trdctr.Mensaje("GrdDetEstdComp.CNomPrv"); //Proveedor
            var Gr_RProv = Trdctr.BuscarColumna(GrdDetRepa, "RProv"); if (Gr_RProv != null) Gr_RProv.HeaderText = S_Prov;

            // ************************************************************ Entrada y salida ************************************************************
            LblTitEyS.Text = Trdctr.Mensaje("BtnEYS").Trim();
            LblAlmacenEyS.Text = Trdctr.Mensaje("AlmacenMstr").Trim();
            LblFechIEyS.Text = Trdctr.Mensaje("LblFechI").Trim();
            LblFechFEyS.Text = Trdctr.Mensaje("LblFechF").Trim();
            IbtExpEyS.ToolTip = Trdctr.Mensaje("BtnExportMstr").Trim();
            // ************************************************************ Inventario ************************************************************            
            LblAlmacenInv.Text = LblAlmacenEyS.Text;
            ViewState["SNm"] = RdbSrlzdInv.Text;
            ViewState["NS"] = RdbNoSrlzdInv.Text;
            IbtExprtrInvtr.OnClientClick = string.Format("return confirm('" + Trdctr.Mensaje("BtnOnCl1Invt").Trim() + "');");
            // ************************************************************ Conciliacion ************************************************************
            LblAlmacenCnc.Text = LblAlmacenEyS.Text;
            LblFechCorteCnc.Text = Trdctr.Mensaje("LblFechCorte").Trim();
            GrdConciliacion.EmptyDataText = Trdctr.Mensaje("SinRegistros").Trim();
            string S_Desc = Trdctr.Mensaje("Descripcion"); //Descripc
            var Gr_CCDsc = Trdctr.BuscarColumna(GrdConciliacion, "CCDesc"); if (Gr_CCDsc != null) Gr_CCDsc.HeaderText = S_Desc;
            // ************************************************************ Organizar el valor ************************************************************
            IbtConsulOrgnzP.ToolTip = IbtECBusqueda.ToolTip;
            LblFIOrgnzrPond.Text = LblFechIEyS.Text;
            string S_Alma = LblAlmacenEyS.Text;
            var Gr_VAlma = Trdctr.BuscarColumna(GrdOrgVlrs, "VAlma"); if (Gr_VAlma != null) Gr_VAlma.HeaderText = S_Alma;
            string S_Fec = Trdctr.Mensaje("FechaMstr").Trim();// Fecha
            var Gr_VFec = Trdctr.BuscarColumna(GrdOrgVlrs, "VFec"); if (Gr_VFec != null) Gr_VFec.HeaderText = S_Fec;
            string S_Ident = Trdctr.Mensaje("GrdDetEstdComp.CIdent").Trim();// Fecha
            var Gr_VIdnt = Trdctr.BuscarColumna(GrdOrgVlrs, "VIdentific"); if (Gr_VIdnt != null) Gr_VIdnt.HeaderText = S_Ident;
            string S_SnLt = Trdctr.Mensaje("GrdSN_LOTEMstr").Trim();// SnLote
            var Gr_VSnLt = Trdctr.BuscarColumna(GrdOrgVlrs, "VSNLOTE"); if (Gr_VSnLt != null) Gr_VSnLt.HeaderText = S_SnLt;
            var Gr_VDesc = Trdctr.BuscarColumna(GrdOrgVlrs, "VDesc"); if (Gr_VDesc != null) Gr_VDesc.HeaderText = S_Desc;
            string S_Cant = Trdctr.Mensaje("GrdDetEstdComp.CCant").Trim();// Cant
            var Gr_VCnt = Trdctr.BuscarColumna(GrdOrgVlrs, "VCant"); if (Gr_VCnt != null) Gr_VCnt.HeaderText = S_Cant;
            var Gr_VUM = Trdctr.BuscarColumna(GrdOrgVlrs, "VUndMed"); if (Gr_VUM != null) Gr_VUM.HeaderText = S_UnMed;
            IbtejecOrgnzP.OnClientClick = string.Format("return confirm('" + Trdctr.Mensaje("IbtejecOrgnzPOnClk").Trim() + "');");
        }
        protected void BindDdl(string Accion)
        {
            if (Accion.Equals("UPD"))
            {
                Cnx.SelecBD();
                using (SqlConnection sqlConB = new SqlConnection(Cnx.GetConex()))
                {
                    string VbTxtSql = "EXEC SP_PANTALLA_Informe_Logistica 11, @U,'','','',0,0,@Idm, @ICC,'01-1-2009','01-01-1900','01-01-1900'";
                    sqlConB.Open();
                    using (SqlCommand SC = new SqlCommand(VbTxtSql, sqlConB))
                    {
                        SC.Parameters.AddWithValue("@U", Session["C77U"]);
                        SC.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                        SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                        using (SqlDataAdapter SDA = new SqlDataAdapter())
                        {
                            using (DataSet DSTDdl = new DataSet())
                            {
                                SDA.SelectCommand = SC;
                                SDA.Fill(DSTDdl);
                                DSTDdl.Tables[0].TableName = "Almac";
                                DSTDdl.Tables[1].TableName = "Tipo";
                                DSTDdl.Tables[2].TableName = "PN";
                                ViewState["DSTDdl"] = DSTDdl;
                            }
                        }
                    }
                }
            }
            DSTDdl = (DataSet)ViewState["DSTDdl"];

            if (DSTDdl.Tables["Almac"].Rows.Count > 0)
            {
                DdlAlmacenInv.DataSource = DSTDdl.Tables["Almac"];
                DdlAlmacenInv.DataTextField = "NomAlmacen";
                DdlAlmacenInv.DataValueField = "CodIdAlmacen";
                DdlAlmacenInv.DataBind();
                DdlAlmacenCnc.DataSource = DSTDdl.Tables["Almac"];
                DdlAlmacenCnc.DataTextField = "NomAlmacen";
                DdlAlmacenCnc.DataValueField = "CodIdAlmacen";
                DdlAlmacenCnc.DataBind();
                DataTable DT = DSTDdl.Tables["Almac"].Copy();
                DT.Rows.Add(" - ", 0);
                DataView DV = DT.DefaultView;
                DV.Sort = "CodIdAlmacen";
                DT = DV.ToTable();
                DdlAlmacenEyS.DataSource = DT;
                DdlAlmacenEyS.DataTextField = "NomAlmacen";
                DdlAlmacenEyS.DataValueField = "CodIdAlmacen";
                DdlAlmacenEyS.DataBind();
            }
            if (DSTDdl.Tables["Tipo"].Rows.Count > 0)
            {
                DdlGrupoInv.DataSource = DSTDdl.Tables["Tipo"];
                DdlGrupoInv.DataTextField = "Tipo";
                DdlGrupoInv.DataValueField = "CodTipoElemento";
                DdlGrupoInv.DataBind();
            }
            if (DSTDdl.Tables["PN"].Rows.Count > 0)
            {
                DdlPnOrgzrPond.DataSource = DSTDdl.Tables["PN"];
                DdlPnOrgzrPond.DataTextField = "PN";
                DdlPnOrgzrPond.DataValueField = "Codigo";
                DdlPnOrgzrPond.DataBind();
            }
        }
        // ************************************************************ Reparaciones ************************************************************
        protected string AnchoGrid = "100%"; // Asignas width  dinámicamente al estilo CentrarGridV2
        protected string TopGrid = "1px"; // Asigna top  dinámicamente al estilo CentrarGridV2
        protected string AltoGrid = "400px"; // Asigna Alto de la Div
        protected void BindRepa()
        {
            try
            {
                if (TxtFechI.Text.Equals("") || TxtFechF.Text.Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje("MensCampoReq").Trim());

                    if (TxtFechF.Text.Equals("")) { TxtFechI.Focus(); }
                    if (TxtFechI.Text.Equals("")) { TxtFechI.Focus(); }
                    return;
                }
                Cnx.ValidarFechas(TxtFechI.Text.Trim(), TxtFechF.Text.Trim(), 2);
                var MensjF = Cnx.GetMensj();
                if (!MensjF.ToString().Trim().Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje(MensjF.ToString().Trim()));
                    Page.Title = ViewState["PageTit"].ToString();
                    return;
                }
                Cnx.SelecBD();
                using (SqlConnection sqlConB = new SqlConnection(Cnx.GetConex()))
                {
                    string VbTipoDoc = "";
                    string S_Pend = "";

                    if (RdbRpAll.Checked == true) { VbTipoDoc = ""; }
                    if (RdbRpCot.Checked == true) { VbTipoDoc = "COT"; }
                    if (RdbRpCodRepa.Checked == true) { VbTipoDoc = "REP"; }
                    if (RdbRpPN.Checked == true) { VbTipoDoc = "PN"; }
                    if (RdbRpSN.Checked == true) { VbTipoDoc = "SN"; }
                    if (RdbRpProv.Checked == true) { VbTipoDoc = "PROV"; }
                    if (CkbRpPend.Checked == true) { S_Pend = "PEND"; }
                    CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
                    CursorIdioma.Alimentar("CurExportLogstcRepa", Session["77IDM"].ToString().Trim());
                    string VbTxtSql = "EXEC PNTLL_Reparacion 10, @TD, @Doc, @Pend, @CID,'','',0,0,0,@Idm, @ICC, @FI, @FF,'03-01-01'";
                    sqlConB.Open();
                    using (SqlCommand SC = new SqlCommand(VbTxtSql, sqlConB))
                    {
                        SC.Parameters.AddWithValue("@TD", VbTipoDoc);
                        SC.Parameters.AddWithValue("@Doc", TxtRpDocBusq.Text.Trim());
                        SC.Parameters.AddWithValue("@Pend", S_Pend);
                        SC.Parameters.AddWithValue("@CID", "CurExportLogstcRepa");
                        SC.Parameters.AddWithValue("@FI", Convert.ToDateTime(TxtFechI.Text.Trim()));
                        SC.Parameters.AddWithValue("@FF", Convert.ToDateTime(TxtFechF.Text.Trim()));
                        SC.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                        SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                        using (SqlDataAdapter SDA = new SqlDataAdapter())
                        {
                            using (DataSet DSRepara = new DataSet())
                            {
                                SDA.SelectCommand = SC;
                                SDA.Fill(DSRepara);
                                DSRepara.Tables[0].TableName = "Consulta";
                                DSRepara.Tables[1].TableName = "Exportar";
                                ViewState["DSRepara"] = DSRepara;
                            }
                        }
                    }
                }
                DSRepara = (DataSet)ViewState["DSRepara"];
                if (DSRepara.Tables["Consulta"].Rows.Count > 0) { GrdDetRepa.DataSource = DSRepara.Tables["Consulta"]; }
                else
                { GrdDetRepa.DataSource = null; }
                GrdDetRepa.DataBind();
            }
            catch (Exception Ex)
            {
                String S_Ex = Ex.Message;
                this.Master.SetObjMensj(Trdctr.Mensaje("MensIncovCons").Trim());
            }
        }
        protected void BtnReparaciones_Click(object sender, EventArgs e)
        { MlVw.ActiveViewIndex = 1; TxtFechI.Focus(); }
        protected void IbtRpBusqueda_Click(object sender, ImageClickEventArgs e)
        { BindRepa(); }
        protected void IbtCerrarImpr_Click(object sender, ImageClickEventArgs e)
        { MlVw.ActiveViewIndex = 0; }
        protected void IbtExcelHisAlmaRepa_Click(object sender, ImageClickEventArgs e)
        {
            Page.Title = ViewState["PageTit"].ToString().Trim();
            if (TxtFechI.Text.Equals("") || TxtFechF.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("MensCampoReq").Trim());
                if (TxtFechF.Text.Equals("")) { TxtFechI.Focus(); }
                if (TxtFechI.Text.Equals("")) { TxtFechI.Focus(); }
                return;
            }
            Cnx.ValidarFechas(TxtFechI.Text.Trim(), TxtFechF.Text.Trim(), 2);
            var MensjF = Cnx.GetMensj();
            if (!MensjF.ToString().Trim().Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje(MensjF.ToString().Trim()));
                Page.Title = ViewState["PageTit"].ToString();
                return;
            }
            string VbNomArchivo = Trdctr.Mensaje("NomArcRepa").Trim(); ;

            CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
            CursorIdioma.Alimentar("CurExportLogstcRepa", Session["77IDM"].ToString().Trim());

            string Query = "EXEC SP_Mvto_Entrada_Repa @FI, @FF, '', @NA, @Idm, @ICC";

            Cnx.SelecBD();
            using (SqlConnection con = new SqlConnection(Cnx.GetConex()))
            {
                using (SqlCommand cmd = new SqlCommand(Query, con))
                {
                    cmd.CommandTimeout = 90000000;
                    cmd.Parameters.AddWithValue("@FI", Convert.ToDateTime(TxtFechI.Text.Trim()));
                    cmd.Parameters.AddWithValue("@FF", Convert.ToDateTime(TxtFechF.Text.Trim()));
                    cmd.Parameters.AddWithValue("@NA", "CurExportLogstcRepa");
                    cmd.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                    cmd.Parameters.AddWithValue("@ICC", Session["!dC!@"]);

                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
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
                                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomArchivo));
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
        protected void IbtExpRepaPend_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                Page.Title = ViewState["PageTit"].ToString().Trim();
                DSRepara = (DataSet)ViewState["DSRepara"];
                if (DSRepara == null)
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje("Mens02RptLog").Trim());
                    Page.Title = ViewState["PageTit"].ToString();
                    return;
                }
                /*if (DSRepara.Tables["Exportar"].Rows.Count > 0)
                {
                    Result = Idioma.Select("Objeto= 'Mens02RptLog'");
                    foreach (DataRow row in Result)
                    { ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "alert", "alert('" + row["Texto"].ToString().Trim() + "');", true); }
                    return;
                }*/
                string VbNomArchivo = Trdctr.Mensaje("NomArcRepaEstado").Trim();

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(DSRepara.Tables["Exportar"]);
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = "application/ms-excel";
                    Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomArchivo));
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
            catch (Exception)
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("Mens02RptLog").Trim());
            }
        }
        // ************************************************************ Inventario ************************************************************
        protected void BtnInventario_Click(object sender, EventArgs e)
        { MlVw.ActiveViewIndex = 2; TxtFechCorte.Focus(); }
        protected void IbtCerrarInvetr_Click(object sender, ImageClickEventArgs e)
        { MlVw.ActiveViewIndex = 0; }
        protected void IbtExprtrInvtr_Click(object sender, ImageClickEventArgs e)
        {
            Page.Title = ViewState["PageTit"].ToString().Trim();
            if (TxtFechCorte.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("Mens01RptLog").Trim());
                TxtFechCorte.Focus(); return;
            }
            string VbMnsj = Cnx.ValidarFechas2(TxtFechCorte.Text.Trim(), "", 1);
            if (!VbMnsj.ToString().Trim().Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje(VbMnsj.ToString().Trim()));
                Page.Title = ViewState["PageTit"].ToString(); TxtFechCorte.Focus();
                return;
            }

            string VbNomArchivo = BtnInventario.Text.Trim() + "_" + DdlAlmacenInv.SelectedItem.Text.Trim() + "_" + DdlGrupoInv.SelectedItem.Text.Trim();
            string Query, VbNomDT;

            switch (DdlGrupoInv.Text.Trim())
            {
                case "01": //Mat
                    if (RdbNoSrlzdInv.Checked == true)
                    {
                        VbNomArchivo = VbNomArchivo + "_" + ViewState["NS"];
                        if (!DdlAlmacenInv.Text.Equals("0"))
                        { VbNomDT = DdlAlmacenInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + ViewState["NS"].ToString().Trim().Substring(0, 6); }
                        else { VbNomDT = "ALL_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + ViewState["NS"].ToString().Trim().Substring(0, 6); }
                    }
                    else
                    {
                        VbNomArchivo = VbNomArchivo + "_" + ViewState["SNm"];
                        if (!DdlAlmacenInv.Text.Equals("0"))
                        { VbNomDT = DdlAlmacenInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + ViewState["SNm"].ToString().Trim().Substring(0, 6); }
                        else { VbNomDT = "ALL_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + ViewState["SNm"].ToString().Trim().Substring(0, 6); }

                    }

                    break;
                case "02"://Comp
                    if (!DdlAlmacenInv.Text.Equals("0")) { VbNomDT = DdlAlmacenInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3); }
                    else { VbNomDT = "ALL_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3); }

                    break;
                default:// Hta
                    if (!DdlAlmacenInv.Text.Equals("0")) { VbNomDT = DdlAlmacenInv.SelectedItem.Text.Trim().Substring(0, 3) + "_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3); }
                    else { VbNomDT = "ALL_" + DdlGrupoInv.SelectedItem.Text.Trim().Substring(0, 3); }

                    break;
            }
            CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
            CursorIdioma.Alimentar("CurExportInventarioNoSrlzd", Session["77IDM"].ToString().Trim());
            if (RdbNoSrlzdInv.Checked == true) { Query = "EXEC Sp_Inventarios @FC,@IdAlm, @Grp,'NO','01', @ICC,'CurExportInventarioNoSrlzd', @Idm"; }
            else { Query = "EXEC SP_Inventario_Componentes @FC, @Grp,'NO', @IdAlm,'01', @ICC,'CurExportInventarioNoSrlzd', @Idm"; }

            Cnx.SelecBD();
            using (SqlConnection con = new SqlConnection(Cnx.GetConex()))
            {
                using (SqlCommand cmd = new SqlCommand(Query, con))
                {
                    cmd.CommandTimeout = 90000000;
                    cmd.Parameters.AddWithValue("@FC", Convert.ToDateTime(TxtFechCorte.Text.Trim()));
                    cmd.Parameters.AddWithValue("@IdAlm", DdlAlmacenInv.Text.Trim());
                    cmd.Parameters.AddWithValue("@Grp", DdlGrupoInv.Text.Trim());
                    cmd.Parameters.AddWithValue("@NA", "CurExportLogstcRepa");
                    cmd.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                    cmd.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                    cmd.Parameters.AddWithValue("@U", Session["C77U"]);
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataSet ds = new DataSet())
                        {
                            sda.Fill(ds);
                            ds.Tables[0].TableName = VbNomDT;
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                foreach (DataTable DT in ds.Tables) { wb.Worksheets.Add(DT); }
                                Response.Clear();
                                Response.Buffer = true;
                                Response.ContentType = "application/ms-excel";
                                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomArchivo));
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
        protected void DdlGrupoInv_TextChanged(object sender, EventArgs e)
        {
            if (DdlGrupoInv.Text.Trim().Equals("01")) { RdbNoSrlzdInv.Enabled = true; RdbSrlzdInv.Checked = true; RdbSrlzdInv.Enabled = true; }
            else { RdbNoSrlzdInv.Enabled = false; RdbSrlzdInv.Enabled = false; RdbSrlzdInv.Checked = false; RdbNoSrlzdInv.Checked = false; }
        }
        // ************************************************************ Estado de la Compra ************************************************************
        protected string AnchoGridC = "100%"; // Asignas width  dinámicamente al estilo CentrarGridV2
        protected string TopGridC = "1px"; // Asigna top  dinámicamente al estilo CentrarGridV2
        protected string AltoGridC = "400px"; // Asigna Alto de la Div
        protected void BtnCompraPend_Click(object sender, EventArgs e)
        { MlVw.ActiveViewIndex = 3; TxtFechECI.Focus(); }
        protected void IbtCerrarCompPend_Click(object sender, ImageClickEventArgs e)
        { MlVw.ActiveViewIndex = 0; }
        protected void IbtECBusqueda_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (TxtFechECI.Text.Equals("") || TxtFechECF.Text.Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje("MensCampoReq").Trim());
                    if (TxtFechECF.Text.Equals("")) { TxtFechECI.Focus(); }
                    if (TxtFechECI.Text.Equals("")) { TxtFechECI.Focus(); }
                    return;
                }
                Cnx.ValidarFechas(TxtFechECI.Text.Trim(), TxtFechECF.Text.Trim(), 2);
                var MensjF = Cnx.GetMensj();
                if (!MensjF.ToString().Trim().Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje(MensjF.ToString().Trim()));
                    Page.Title = ViewState["PageTit"].ToString();
                    return;
                }
                Cnx.SelecBD();
                using (SqlConnection sqlConB = new SqlConnection(Cnx.GetConex()))
                {
                    string VbTipoDoc = "", S_Pend = "";
                    if (RdbECAll.Checked == true) { VbTipoDoc = ""; }
                    if (RdbECCot.Checked == true) { VbTipoDoc = "COT"; }
                    if (RdbECComp.Checked == true) { VbTipoDoc = "COM"; }
                    if (RdbECPN.Checked == true) { VbTipoDoc = "PN"; }
                    if (RdbECProv.Checked == true) { VbTipoDoc = "PROV"; }
                    if (CkbECPend.Checked == true) { S_Pend = "PEND"; }
                    CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
                    CursorIdioma.Alimentar("CURINFTODASLASSPOC", Session["77IDM"].ToString().Trim());
                    string VbTxtSql = "EXEC PNTLL_Reparacion 11, @TD, @Doc, @Pend, @CID,'','',0,0,0,@Idm, @ICC, @FI, @FF,'03-01-01'";
                    sqlConB.Open();
                    using (SqlCommand SC = new SqlCommand(VbTxtSql, sqlConB))
                    {
                        SC.Parameters.AddWithValue("@TD", VbTipoDoc);
                        SC.Parameters.AddWithValue("@Doc", TxtECDocBusq.Text.Trim());
                        SC.Parameters.AddWithValue("@Pend", S_Pend);
                        SC.Parameters.AddWithValue("@CID", "CURINFTODASLASSPOC");
                        SC.Parameters.AddWithValue("@FI", Convert.ToDateTime(TxtFechECI.Text.Trim()));
                        SC.Parameters.AddWithValue("@FF", Convert.ToDateTime(TxtFechECF.Text.Trim()));
                        SC.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                        SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                        using (SqlDataAdapter SDA = new SqlDataAdapter())
                        {
                            using (DataSet DSEstdComp = new DataSet())
                            {
                                SDA.SelectCommand = SC;
                                SDA.Fill(DSEstdComp);
                                DSEstdComp.Tables[0].TableName = "Consulta";
                                DSEstdComp.Tables[1].TableName = "Exportar";
                                ViewState["DSEstdComp"] = DSEstdComp;
                            }
                        }
                    }
                }
                DSEstdComp = (DataSet)ViewState["DSEstdComp"];
                if (DSEstdComp.Tables["Consulta"].Rows.Count > 0) { GrdDetEstdComp.DataSource = DSEstdComp.Tables["Consulta"]; }
                else
                { GrdDetEstdComp.DataSource = null; }
                GrdDetEstdComp.DataBind();
            }
            catch (Exception Ex)
            {
                String S_Ex = Ex.Message;
                this.Master.SetObjMensj(Trdctr.Mensaje("MensIncovCons").Trim());
            }
        }
        protected void IbtExpECompPend_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                Page.Title = ViewState["PageTit"].ToString().Trim();
                DSEstdComp = (DataSet)ViewState["DSEstdComp"];
                if (DSEstdComp == null)
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje("Mens03RptLog").Trim());//Debe realizar primero una consulta del estado de las compras.                   
                    return;
                }
                string VbNomArchivo = "";
                VbNomArchivo = Trdctr.Mensaje("NomArcEstadoComp").Trim();
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(DSEstdComp.Tables["Exportar"]);
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = "application/ms-excel";
                    Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomArchivo));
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
            catch (Exception)
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("Mens02RptLog").Trim());//               
            }
        }
        // ************************************************************ Conciliacion ************************************************************
        protected void BtnConciliacion_Click(object sender, EventArgs e)
        {
            MlVw.ActiveViewIndex = 4; TxtFechCorte.Focus();
        }
        protected void IbtCerrarConcil_Click(object sender, ImageClickEventArgs e)
        {
            MlVw.ActiveViewIndex = 0;
        }
        protected void IbtEjecutar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                Page.Title = ViewState["PageTit"].ToString().Trim();
                if (TxtFechCorteCnc.Text.Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje("Mens01RptLog").Trim());
                    TxtFechCorteCnc.Focus(); return;
                }
                string VbMnsj = Cnx.ValidarFechas2(TxtFechCorteCnc.Text.Trim(), "", 1);
                if (!VbMnsj.ToString().Trim().Equals(""))
                {
                    this.Master.SetObjMensj(Trdctr.Mensaje(VbMnsj.ToString().Trim()));
                    Page.Title = ViewState["PageTit"].ToString(); TxtFechCorteCnc.Focus();
                    return;
                }
                Cnx.SelecBD();
                using (SqlConnection sqlCon = new SqlConnection(Cnx.GetConex()))
                {
                    string VbTxtSql = "EXEC SP_Conciliacion @FC,@IdAlm,'01',@ICC,@IDM";
                    sqlCon.Open();
                    using (SqlCommand SC = new SqlCommand(VbTxtSql, sqlCon))
                    {
                        SC.Parameters.AddWithValue("@FC", Convert.ToDateTime(TxtFechCorteCnc.Text.Trim()));
                        SC.Parameters.AddWithValue("@IdAlm", DdlAlmacenCnc.Text.Trim());
                        SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                        SC.Parameters.AddWithValue("@IDM", Session["77IDM"]);
                        SqlDataAdapter SDA = new SqlDataAdapter();
                        SDA.SelectCommand = SC;
                        SDA.Fill(DTCncl);
                        ViewState["DTCncl"] = DTCncl;
                    }
                    DTCncl = (DataTable)ViewState["DTCncl"];
                    string S_MesT = DTCncl.Rows[0]["Asignacion"].ToString().Trim();
                    string S_MultLen = "", S_Entr = "", S_Sal = "", S_InvFinal = "";
                    S_MultLen = Trdctr.Mensaje(S_MesT).Trim();
                    S_Entr = Trdctr.Mensaje("Entr").Trim();
                    S_Sal = Trdctr.Mensaje("Slda").Trim();
                    S_InvFinal = Trdctr.Mensaje("InvFinal").Trim();

                    foreach (DataRow row in DTCncl.Rows)
                    {
                        if (row["Asignacion"].ToString().Equals(S_MesT))
                        {
                            row["Asignacion"] = S_MultLen;
                        }
                        if (row["Asignacion"].ToString().Equals("ENTRADA"))
                        {
                            row["Asignacion"] = S_Entr;
                        }
                        if (row["Asignacion"].ToString().Equals("SALIDA"))
                        {
                            row["Asignacion"] = S_Sal;
                        }
                        if (row["Asignacion"].ToString().Equals("IF"))
                        {
                            row["Asignacion"] = S_InvFinal;
                        }
                    }
                    GrdConciliacion.DataSource = DTCncl;
                    GrdConciliacion.DataBind();
                    this.Master.SetObjMensj(Trdctr.Mensaje("MstrMens33").Trim());//Acción exitosa.              
                }
            }
            catch (Exception Ex)
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("MensIncovCons").Trim());
                string VbcatUs = Session["C77U"].ToString(), VbcatNArc = ViewState["PFileName"].ToString(), VbcatVer = Session["77Version"].ToString(), VbcatAct = Session["77Act"].ToString();
                Cnx.UpdateErrorV2(VbcatUs, VbcatNArc, "Conciliacion Ejecutar", Ex.StackTrace.Substring(Ex.StackTrace.Length - 300, 300), Ex.Message, VbcatVer, VbcatAct);
            }
        }
        // ************************************************************ Entradas y Salidas ************************************************************
        protected void BtnEYS_Click(object sender, EventArgs e)
        {
            MlVw.ActiveViewIndex = 5; TxtFechCorte.Focus();
        }
        protected void IbtCerrarEyS_Click(object sender, ImageClickEventArgs e)
        {
            MlVw.ActiveViewIndex = 0;
        }
        protected void IbtExpEyS_Click(object sender, ImageClickEventArgs e)
        {
            Page.Title = ViewState["PageTit"].ToString().Trim();

            if (TxtFechIEyS.Text.Equals("") || TxtFechFEyS.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("MensCampoReq").Trim());
                if (TxtFechFEyS.Text.Equals("")) { TxtFechFEyS.Focus(); }
                if (TxtFechIEyS.Text.Equals("")) { TxtFechIEyS.Focus(); }
                return;
            }
            Cnx.ValidarFechas(TxtFechIEyS.Text.Trim(), TxtFechFEyS.Text.Trim(), 2);
            var MensjF = Cnx.GetMensj();
            if (!MensjF.ToString().Trim().Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje(MensjF.ToString().Trim()));
                Page.Title = ViewState["PageTit"].ToString();
                return;
            }

            string VbNomArchivo = Trdctr.Mensaje("NomArcEyS").Trim();

            CsTypExportarIdioma CursorIdioma = new CsTypExportarIdioma();
            CursorIdioma.Alimentar("CurExptrEyS", Session["77IDM"].ToString().Trim());

            string Query = " EXEC SP_Mvto_Entrada_Salida @FI, @FF,'',@Alm,'01', @ICC,  @Idm, @NA";
            Cnx.SelecBD();
            using (SqlConnection con = new SqlConnection(Cnx.GetConex()))
            {
                using (SqlCommand cmd = new SqlCommand(Query, con))
                {
                    cmd.CommandTimeout = 90000000;
                    cmd.Parameters.AddWithValue("@FI", Convert.ToDateTime(TxtFechIEyS.Text.Trim()));
                    cmd.Parameters.AddWithValue("@FF", Convert.ToDateTime(TxtFechFEyS.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Alm", DdlAlmacenEyS.Text.Trim());
                    cmd.Parameters.AddWithValue("@NA", "CurExptrEyS");
                    cmd.Parameters.AddWithValue("@Idm", Session["77IDM"]);
                    cmd.Parameters.AddWithValue("@ICC", Session["!dC!@"]);

                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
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
                                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xlsx", VbNomArchivo));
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
        // ************************************************************ Organizar Ponderado ************************************************************
        protected string AnchoGridP = "90%"; // Asignas width  dinámicamente al estilo CentrarGridV2
        protected string TopGridP = "15px"; // Asigna top  dinámicamente al estilo CentrarGridV2
        protected string AltoGridP = "200px"; // Asigna Alto de la Div

        protected void BtnOrgnzPond_Click(object sender, EventArgs e)
        { MlVw.SetActiveView(Vw5OrganzPond); }
        protected void EjecActVlr(string TipoAccion)
        {
            Cnx.SelecBD();
            using (SqlConnection sqlCon = new SqlConnection(Cnx.GetConex()))
            {
                sqlCon.Open();
                using (SqlTransaction Transac = sqlCon.BeginTransaction())
                {
                    //string VBQuery = string.Format("EXEC SP_TablasLogistica 1, @Rf, @Um, @Dsc, @Usu, @Pn,'','','','INSERT', @Id, @Cnt, @IdEP,0,0, @ICC,'01-01-1','02-01-1','03-01-1'");
                    string VBQuery = string.Format("EXEC AjustarValor @Acc, @PN,@Usu,@Fec, @ICC,@Idm");
                    using (SqlCommand SC = new SqlCommand(VBQuery, sqlCon, Transac))
                    {
                        try
                        {
                            string Mensj = "";
                            SC.Parameters.AddWithValue("@Acc", TipoAccion);
                            SC.Parameters.AddWithValue("@PN", DdlPnOrgzrPond.Text);
                            SC.Parameters.AddWithValue("@Usu", Session["C77U"].ToString());
                            SC.Parameters.AddWithValue("@Fec", Convert.ToDateTime(TxtFIOrgnzrPond.Text.Trim()));
                            SC.Parameters.AddWithValue("@ICC", Session["!dC!@"]);
                            SC.Parameters.AddWithValue("@Idm", Session["77IDM"].ToString().Trim());
                            using (SqlDataAdapter SDA = new SqlDataAdapter())
                            {
                                using (DataSet DSTVlr = new DataSet())
                                {
                                    SDA.SelectCommand = SC;
                                    SDA.Fill(DSTVlr);
                                    DSTVlr.Tables[0].TableName = "Movtos";
                                    DSTVlr.Tables[1].TableName = "Mensj";
                                    Mensj = DSTVlr.Tables["Mensj"].Rows[0]["Mensj"].ToString().Trim();

                                    if (!Mensj.ToString().Trim().Equals(""))
                                    {
                                        this.Master.SetObjMensj(Trdctr.Mensaje(Mensj.ToString().Trim()));
                                        Transac.Rollback();
                                        return;
                                    }
                                    Transac.Commit();
                                    if (DSTVlr.Tables["Movtos"].Rows.Count > 0) { GrdOrgVlrs.DataSource = DSTVlr.Tables["Movtos"]; }
                                    else
                                    { GrdOrgVlrs.DataSource = null; }
                                    GrdOrgVlrs.DataBind();
                                }
                            }
                        }
                        catch (Exception Ex)
                        {
                            Transac.Rollback();
                            this.Master.SetObjMensj(Trdctr.Mensaje("MensErrIng").Trim());
                            string VbcatUs = Session["C77U"].ToString(), VbcatNArc = ViewState["PFileName"].ToString(), VbcatVer = Session["77Version"].ToString(), VbcatAct = Session["77Act"].ToString();
                            Cnx.UpdateErrorV2(VbcatUs, VbcatNArc, "INSERT DetPedido Existente", Ex.StackTrace.Substring(Ex.StackTrace.Length > 300 ? Ex.StackTrace.Length - 300 : 0, 300), Ex.Message, VbcatVer, VbcatAct);
                        }
                    }
                }
            }
        }
        protected void IbtConsulOrgnzP_Click(object sender, ImageClickEventArgs e)
        {
            Page.Title = ViewState["PageTit"].ToString().Trim();
            if (DdlPnOrgzrPond.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("MstrMens16").Trim());
                DdlPnOrgzrPond.Focus(); return;
            }            
            if (TxtFIOrgnzrPond.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("Mens01RptLog").Trim());
                TxtFIOrgnzrPond.Focus(); return;
            }
            string VbMnsj = Cnx.ValidarFechas2(TxtFIOrgnzrPond.Text.Trim(), "", 1);
            if (!VbMnsj.ToString().Trim().Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje(VbMnsj.ToString().Trim()));
                Page.Title = ViewState["PageTit"].ToString(); TxtFIOrgnzrPond.Focus();
                return;
            }
            EjecActVlr("SELECT");
        }
        protected void IbtejecOrgnzP_Click(object sender, ImageClickEventArgs e)
        {
            Page.Title = ViewState["PageTit"].ToString().Trim();
            if (DdlPnOrgzrPond.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("MstrMens16").Trim());
                DdlPnOrgzrPond.Focus(); return;
            }
            if (TxtFIOrgnzrPond.Text.Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje("Mens01RptLog").Trim());
                TxtFIOrgnzrPond.Focus(); return;
            }
            string VbMnsj = Cnx.ValidarFechas2(TxtFIOrgnzrPond.Text.Trim(), "", 1);
            if (!VbMnsj.ToString().Trim().Equals(""))
            {
                this.Master.SetObjMensj(Trdctr.Mensaje(VbMnsj.ToString().Trim()));
                Page.Title = ViewState["PageTit"].ToString(); TxtFIOrgnzrPond.Focus();
                return;
            }
            EjecActVlr("UPDATE"); 
             this.Master.SetObjMensj(Trdctr.Mensaje("MstrMens33").Trim());//Acción exitosa.         
        }
        protected void IbtCerrarOrgnzP_Click(object sender, ImageClickEventArgs e)
        {
            MlVw.SetActiveView(Vw0Principal);
        }
    }
}
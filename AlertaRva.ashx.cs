using _77NeoWeb.prg;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace _77NeoWeb
{
    /// <summary>
    /// Descripción breve de AlertaRva
    /// </summary>
    public class AlertaItem
    {
        public int id { get; set; }      // IdAlerta
        public string frm { get; set; }  // nombre del formulario (sin .aspx)
        public string ruta { get; set; } // RutaFrm (puede venir vacía)
    }
    public class AlertaRva : IHttpHandler, IReadOnlySessionState
    {
        ClsConexion Cnx = new ClsConexion();
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.TrySkipIisCustomErrors = true;

            try
            {
                object sesion = context.Session["C77U"];
                object cia = context.Session["!dC!@"];
                if (sesion == null || cia == null)
                {
                    context.Response.StatusCode = 401;
                    context.Response.Write("{\"alertas\":[],\"error\":\"sesion\"}");
                    return;
                }

                string usuario = sesion.ToString();
                string idCia = cia.ToString();

                string cacheKey = "Alertas_" + idCia + "_" + usuario.ToUpperInvariant();
                var lista = context.Cache[cacheKey] as List<AlertaItem>;
                if (lista == null)
                {
                    lista = ObtenerAlertas(usuario, idCia);
                    context.Cache.Insert(cacheKey, lista, null,
                    DateTime.UtcNow.AddMinutes(1),
                    System.Web.Caching.Cache.NoSlidingExpiration);
                }

                context.Response.Write(new JavaScriptSerializer().Serialize(new { alertas = lista }));
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.Write(new JavaScriptSerializer().Serialize(new { alertas = new object[0], error = ex.ToString() }));
            }
        }
        private List<AlertaItem> ObtenerAlertas(string usuario, string idCia)
        {
            var lista = new List<AlertaItem>();
            const string sql = @"SELECT AU.IdAlerta, A.Frm, A.RutaFrm  FROM TblAlertaUsuario AU INNER JOIN TblAlertas A ON A.IdAlerta = AU.IdAlerta
                                    WHERE AU.CodUsuario = @Us AND AU.IdConfigCia = @IdCia";

            // Instancia local: con IsReusable = true la instancia se comparte entre hilos            
            Cnx.SelecBD();
            using (var cn = new SqlConnection(Cnx.GetConex()))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 15;
                cmd.Parameters.AddWithValue("@Us", usuario);
                cmd.Parameters.AddWithValue("@IdCia", idCia);
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new AlertaItem
                        {
                            id = Convert.ToInt32(rd["IdAlerta"]),
                            frm = rd["Frm"] == DBNull.Value ? "" : rd["Frm"].ToString().Trim(),
                            ruta = rd["RutaFrm"] == DBNull.Value ? "" : rd["RutaFrm"].ToString().Trim()
                        });
                    }
                }
            }
            return lista;
        }

        public bool IsReusable { get { return true; } }
    }
}
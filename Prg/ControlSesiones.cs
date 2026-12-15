using _77NeoWeb.prg;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

public static class ControlSesiones
{

    public const int TimeoutMin = 30;       // igual al timeout de sesión en web.config
    private const int IntervaloTouchMin = 2; // no golpear la BD en cada request

    public static bool Registrar(string empresaId, string usuarioId, int NumUsu)
    {
        string S_Msj;
        return Registrar(empresaId, usuarioId, NumUsu, out S_Msj);
    }

    public static bool Registrar(string empresaId, string usuarioId, int NumUsu, out string S_Msj)
    {
        ClsConexion Cnx = new ClsConexion();
        Cnx.SelecBD();
        var ctx = HttpContext.Current;
        using (var cn = new SqlConnection(Cnx.GetConex()))
        using (var cmd = new SqlCommand("usp_RegistrarSesion", cn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpresaId", empresaId);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@SessionId", ctx.Session.SessionID);
            cmd.Parameters.AddWithValue("@Ip", (object)ctx.Request.UserHostAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MaxUsuarios", NumUsu);
            cmd.Parameters.AddWithValue("@TimeoutMin", TimeoutMin);
            var p = new SqlParameter("@Permitido", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var pMsg = new SqlParameter("@CodMsj", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(p);
            cmd.Parameters.Add(pMsg);
            cn.Open();
            cmd.ExecuteNonQuery();
            //bool ok = (bool)p.Value;
            bool ok = p.Value != DBNull.Value && (bool)p.Value;
            S_Msj = pMsg.Value == DBNull.Value ? null : (string)pMsg.Value;
            if (ok) ctx.Session["UltimoTouch"] = DateTime.UtcNow;
            return ok;
        }
    }
    // Devuelve false si la sesión ya no existe en la BD (expirada o expulsada)
    public static bool Tocar()
    {
        ClsConexion Cnx = new ClsConexion();
        Cnx.SelecBD();
        var ses = HttpContext.Current.Session;
        var ultimo = ses["UltimoTouch"] as DateTime?;
        if (ultimo.HasValue && (DateTime.UtcNow - ultimo.Value).TotalMinutes < IntervaloTouchMin)
            return true;

        using (var cn = new SqlConnection(Cnx.GetConex()))
        using (var cmd = new SqlCommand("EXEC SPNEO_Upd_UltAct @sid", cn))
        {
            cmd.Parameters.AddWithValue("@sid", ses.SessionID);
            cn.Open();
            bool existe = cmd.ExecuteNonQuery() > 0;
            if (existe) ses["UltimoTouch"] = DateTime.UtcNow;
            return existe;
        }
    }

    public static void Cerrar(string sessionId)
    {
        ClsConexion Cnx = new ClsConexion();
        Cnx.SelecBD();
        using (var cn = new SqlConnection(Cnx.GetConex()))
        using (var cmd = new SqlCommand("DELETE FROM SesionesActivas WHERE SessionId = @sid", cn))
        {
            cmd.Parameters.AddWithValue("@sid", sessionId);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
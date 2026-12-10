using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace _77NeoWeb.Prg
{
    public class CerrarFrmExterno
    {
        public static void CerrarVentana(string NomFrm)
        {
            Page pagina = HttpContext.Current.CurrentHandler as Page;
            if (pagina == null) return;
            string nombre = NomFrm.Replace("'", "\\'");
            string script = "var c = new BroadcastChannel('canal_cerrar'); " +
                            "c.postMessage('" + nombre + "'); c.close();";

            ScriptManager.RegisterStartupScript(pagina, pagina.GetType(),
           Guid.NewGuid().ToString(), script, true);
        }
    }
}
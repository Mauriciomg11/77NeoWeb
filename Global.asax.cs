using _77NeoWeb.prg;
using _77NeoWeb.Prg;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Web.Security;
using System.Web.UI;

namespace _77NeoWeb
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            string JQueryVer = "1.11.3";
            ScriptManager.ScriptResourceMapping.AddDefinition("jquery", new ScriptResourceDefinition
            {
                Path = "~/js/jquery-" + JQueryVer + ".min.js",
                DebugPath = "~/js/jquery-" + JQueryVer + ".js",
                CdnPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-" + JQueryVer + ".min.js",
                CdnDebugPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-" + JQueryVer + ".js",
                CdnSupportsSecureConnection = true,
                LoadSuccessExpression = "window.jQuery"
            });
        }
        protected void Session_Start(object sender, EventArgs e)
        {
            /*
            10.02.05.49 |  /12/2026 | FrmEntradaCompraMat al guardar se envia un nuevo parametro al metodo BindDetCompra, el parametro EnviarMensj  | FrmReportesLogistica se crea opcion de actualizar valor historico inventario
            10.02.05.48 | 17/12/2026 | Mejoras en el diseño de los FrmInicio, FrmCotizacion, FrmSolicitudPedido retirando las barras horizontal con la clase MenuInicio 
            10.02.05.47 | 16/12/2026 | FrmTipoAeronave y FrmTaller realiza la validacion para que no se ingrese una descripcion existente | FrmCategoriaMel el DropDownList de la busqueda muestre la descripcion de modelo no el nombre | FrmReporte Numero de la OT principal corto WO-X
            10.02.05.46 | 15/12/2026 | FrmAcceso se agrega mensaje si un usuario ya tiene una sesion activa
            10.02.05.45 | 14/12/2026 | FrmAcceso se agrega mensaje cuando se supera el numero de usaurios permitidos
            10.02.05.44 | 10/12/2026 | FrmInicio Se implementa el codigo cuando inicie el sistema abra las alertas que se ejecuta solo al iniciar el sistema | MasterTransac el modal ModalAlertNewRva abrira cada 1 automaticamente en cualquier formulario por medio del archivo AlertaRva.ashx | Control numero usuarios
            10.02.05.43 | 22/11/2026 | FrmOrdenCompra el valor IVA debe ser Double y no int, porque sale error al asignar una SP a la nueva compra
            10.02.05.42 | 12/11/2026 | FrmPropuestaReciboElemV2 y CsInsertElementoAlmacen Enviar correo al recibir un elemento de otra compañia | FrmPropuesta Idioma - Correo Generar OT
            10.02.05.41 | 11/11/2026 | FrmPropuesta alerta por correo ASP.NET a logistica | Valorizacion exportar plantilla y correo
            10.02.05.40 | 04/11/2026 | FrmAeronaveVirtualNew llevar fecha de fabricacion 01/01/1900 por defecto en la creacion del elemnto| FrmMenu busqueda se corrige daña formato gridView | FrmEntradaRecuperacion se envia fechaShelfLife.
            10.02.05.39 | 01/11/2026 | Se crea la opcion de exportar todos los servicios en Servicio Mantenimiento| Se organiza el exportar para que el nombre de la pestaña no se XOM se crea Variable Session["NomExprt"] Global.
            10.02.05.38 | 29/10/2026 | Asignaciones y Incoming se cambia le mensaje de confirmacion al realizar el traslado.
            10.02.05.37 | 28/10/2026 | FrmLibroVueloAC Se agrega la tripulacion y cliente
            10.02.05.36 | 05/10/2026 | FrmWorkSheet se corrige el panel de los informes que no se veía el boton cerrar.
            10.02.05.35 | 30/09/2026 | FrmSolicitudPedido genera el consecutivo desde TblFconsecutivo y no del ID de la tabla TblEncPedido| se organiza panel carga masiva | FrmAcceso logo marca de agua |
            10.02.05.34 | 22/09/2026 | FormaPago mostrar el campo dias a un ancho 10%
            10.02.05.33 | 22/09/2026 | FrmAcceso y MasterTransac se realiza cambio del texto XOM por 77NEO se mejora el centrado de las gridView con la class CentrarGridV2 con parametros Width y top
            10.02.05.32 | 20/05/2026 | Se ajusta la MasterPage para que el modal del mensaje del sistema no se cierre al presionar la tecla  Esc| FrmAcceso Mejora acceso a Idioma | Creación de la Orden de Despacho.
            10.02.05.31 | 16/04/2026 | En el MasterPage se crea el modal para enviar los mensajes del sistema.
            10.02.05.30 | 13/04/2026 | Ajustes Orden de Embarque|Categoría Maestro de Artículo|Herramientas Próximos Vencimientos|Asignaciones|Referencias|Aeronave Virtual|Orden de Trabajo|Movimientos de Almacén|Status Report|Consulta Movimientos de Almacén.   
            10.02.05.29 | 30/03/2026 | Creacion del informe de logistica de entradas y salidas.   
            10.02.05.28 | 23/03/2026 | Creacion de conciliacion en informe de logistica y pasar de idioma el sistema.       
            10.02.05.27 | 12/03/2026 | Se crea el formulario de Salida Baja
            10.02.05.26 | 26/01/2026 | Se realiza ajuste en la pantlla Ajuste, bloquea el menu y al guardar sale error y se cambia el codigo del almacen por descripcion, Salida y entrada intercambio
            10.02.05.25 | 25/01/2026 | Activar orden de embarque en el menú y activar la entrada y salida de la reparación, mostrar el nombre del almacen y no el codigo
            10.02.05.24 | 08/12/2025 | Implemantación Entrada y Salida Reparación.
            10.02.05.23 | 18/11/2025 | Cambio de imagen en el frm de acceso.
            10.02.05.22 | 14/11/2025 | Semaforo en las alertas almacen e ingenieria.
            10.02.05.21 | 23/10/2025 | bajar campos de los informes de ingenieria
            10.02.05.21 | 04/02/2025 | corrección formularios Incoming y Movimientos Almacen, no se visualizaba el detalle
            10.02.05.21 | 28/01/2025 | implementacion Menu
             */
            Session["77Version"] = "10.02.05.49";
            Session["77Act"] = "1";
            Session["$VR"] = "";
            Session["Nit77Cia"] = ""; // Nita cia 811035879-1
            Session["VblCE1MS"] = 1;
            Session["VblCE2MS"] = 1;
            Session["VblCE3MS"] = 1;
            Session["VblCE4MS"] = 1;
            Session["VblCE5MS"] = 1;
            Session["VblCE6MS"] = 1;
            Session["V$U@"] = ""; // V$V@R¡0
            Session["VbNombFrmUsuario"] = "";
            Session["VbApellFrmUsuario"] = "";
            Session["P@$"] = ""; // login
            Session["IdForm"] = 0; //FrmConfigPantalla
            Session["IdGrupoRP"] = 0; // FrmPefil
            Session["IdUsuRP"] = ""; // FrmPefil
            Session["CodidUsrPerfil"] = 0; // FrmPefil
            Session["IdFormRP"] = 0; // FrmPefil
            Session["D[BX"] = ""; //
            Session["NomCiaPpal"] = "TwoGoWorking S.A.S."; // FrmPefil
            Session["SigCiaPpal"] = "";
            Session["SigCia"] = "";
            Session["CodTipoCodigoInicial"] = "01";
            Session["PllaSrvManto"] = "SERVICIO"; // "SERVICIO"  "REPARACION"
            Session["LogoPpal"] = "Logo77Neo.png";
            Session["77IDM"] = "ES";
            Session["!dC!@"] = 1; //id Cia
            Session["MonLcl"] = "COP"; // Moneda
            Session["PCodOT"] = "0"; // Para llamar el numero desde la reparación
            Session["FormatFecha"] = "103"; // 103 formato europeo dd/MM/yyyy | 101 formato EEUU M/dd/yyyyy
            Session["AlrtNewRva"] = "N";// prueba para llamar un metodo desde una clase para las alertas
            Session["TblIdmGrl"] = "";//Guarda la estructura y datos de la tabla idioma general
            Session["NomExprt"] = "77NEO";//Nombre que toma la pestaña del exportar
                                        
        }
        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {
            ControlSesiones.Cerrar(Session.SessionID);           
        }
        protected void Application_End(object sender, EventArgs e)
        {        
        }
    }
}
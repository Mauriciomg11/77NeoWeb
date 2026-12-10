<%@ Page Title="" Language="C#" MasterPageFile="~/MasterTransac.Master" AutoEventWireup="true" CodeBehind="FrmAlertaSolicitudNuevaRepa.aspx.cs" Inherits="_77NeoWeb.Forms.Almacen.FrmAlertaSolicitudNuevaRepa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .GridDivScroll {
            vertical-align: top;
            overflow: auto;
            width: 100%;
            height: 95%;
        }

        .heightCampo {
            height: 25px;
            width: 95%;
            font-size: 12px;
        }

        .TamanAlert {
            height: 400px;
            width: 95%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="EncScriptDdl" runat="server">
    <script type="text/javascript">  
        var originalTitle = document.title;
        var timer = null;

        // Función para iniciar el parpadeo
        function startFlash(TxtMensRecibo, color) {
            if (timer) return; // Ya está parpadeando

            timer = setInterval(function () {
                // Alternar título
                document.title = (document.title == originalTitle) ? TxtMensRecibo : originalTitle;

                // Cambiar color del texto (ej. en un elemento con ID 'alertText')
                var element = document.getElementById('alertText');
                if (element) {
                    element.style.color = (element.style.color == color) ? '' : color;
                }
            }, 1000); // Velocidad: 1 segundo
        }

        // Función para detener el parpadeo
        function stopFlash() {
            clearInterval(timer);
            document.title = originalTitle;
            timer = null;
            // Restaurar color original
            var element = document.getElementById('alertText');
            if (element) element.style.color = '';
        }

        // Detener parpadeo cuando el usuario vuelve a la pestaña
        window.onfocus = function () {
            stopFlash();
        };
        /*Cerrar la alerta desde otro formulario o clase*/
        var canalCerrar = new BroadcastChannel('canal_cerrar');
        canalCerrar.onmessage = function (e) {
            var actual = location.pathname.toLowerCase();
            var destino = (e.data || '').toString().toLowerCase();
            if (destino && actual.indexOf(destino) !== -1) {
                window.close();
            }
        };
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="TituloPagina" runat="server">
    <asp:Label ID="TitForm" runat="server" CssClass="CsTitulo" />
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CuerpoPagina" runat="server">
    <br />
    <br />
    <div class="container-fluid px-2">
        <div id="Botones" class="row justify-content-center  DisnFila mt-2" style="--tam-btn: 11px; --alt-btn: 24px; --pad-btn: 2px;">
            <div class="col-6 col-md-3 col-lg-2">
                <asp:Button ID="BtnVerificado" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnVerificado_Click" Text="Verificado" Width="100%" />
            </div>
            <div class="col-6 col-md-3 col-lg-2">
                <asp:Button ID="BtnExportar" runat="server" CssClass="DisnBotn btn btn-primary" OnClick="BtnExportar_Click" Text="Exportar" Width="100%" />
            </div>
        </div>
    </div>
    <div class="CentrarGridV2" style="--grid-top: <%= TopGrid %>; --grid-width: <%= AnchoGrid %>; --grid-height: <%= AltoGrid %>;">
        <asp:GridView ID="GrdAlrta" runat="server" EmptyDataText="No existen registros ..!" AutoGenerateColumns="false" CssClass="GridControl DiseñoGrid table-sm" GridLines="Both">
            <Columns>
                <asp:TemplateField HeaderText="pedido" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("CodPedido") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="referencia" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("CodReferencia") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="P/N" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Pn") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="S/N" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Sn") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="descripcion" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Descripcion") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="cant" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Cant") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="fecha" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("FechaCrea") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="fecha aprobac" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("FechaAprob") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="usuario" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Usu") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="propuesta" ItemStyle-CssClass="AutoColunmGV">
                    <ItemTemplate>
                        <asp:Label Text='<%# Eval("Propuesta") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <HeaderStyle CssClass="GridCabecera" />
            <RowStyle CssClass="GridRowStyle" />
            <AlternatingRowStyle CssClass="GridFilasIntercaladas" />
        </asp:GridView>
    </div>
</asp:Content>

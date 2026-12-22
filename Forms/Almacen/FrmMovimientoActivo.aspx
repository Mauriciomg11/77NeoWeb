<%@ Page Title="" Language="C#" MasterPageFile="~/MasterTransac.Master" AutoEventWireup="true" CodeBehind="FrmMovimientoActivo.aspx.cs" Inherits="_77NeoWeb.Forms.Almacen.FrmMovimientoActivo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
       
        .Interna {
            position: absolute;
            top: 15%;
            left: 50%;
            transform: translate(-50%, -50%);
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="EncScriptDdl" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="TituloPagina" runat="server">
    <asp:Label ID="TitForm" runat="server" CssClass="CsTitulo" />
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CuerpoPagina" runat="server">
    <asp:UpdatePanel ID="UplMvmtsAlmcn" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="CentrarContenedor">
                 <div id="Botones"class="container-fluid px-3 mt-3">
                    	 <div id="Titulo" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                        <div class="col-6 col-md-3 col-lg-4 ConLabel">
                            <h6 class="TextoSuperior">
                                <asp:Label ID="LblTitEntradas" runat="server" CssClass="DisnBotn" Text="movimientos de entrada"  />
                            </h6>
                        </div>
                       <div class="col-6 col-md-3 col-lg-4 ConLabel">
                            <h6 class="TextoSuperior">
                                <asp:Label ID="LblTitSalidas" runat="server" CssClass="DisnBotn" Text="movimientos de Salidas" />
                            </h6>
                        </div>
                    </div>
                    <div id="Rei-Consumo" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                        <div class="col-6 col-md-3 col-lg-4">
                            <asp:Button ID="BtnEntReintegro" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnEntReintegro_Click"  Text="reintegro" ToolTip="devolución al almacen items no usado de una reserva" />
                        </div>
                       <div class="col-6 col-md-3 col-lg-4">
                            <asp:Button ID="BtnSldConsumo" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnSldConsumo_Click" Text="consumo" ToolTip="entrega de los elementos a partir de una reserva" />
                        </div>
                    </div>
                    <div id="Compra" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                         <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnEntCompra" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnEntCompra_Click" Text="Compra" ToolTip="Entrada por Compra" />
                        </div>
                        <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnDevCompra" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnDevCompra_Click" Text="devolucion compra" ToolTip="devolución de la compra" Visible="true" />
                        </div>
                    </div>
                    <div id="Reparacion" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                         <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnEntReparacion" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnEntReparacion_Click" Width="100%" Text="entrada reparación" ToolTip="Entrada por Reparación" />
                        </div>
                         <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnSalReparacion" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnSalReparacion_Click" Width="100%" Text="Salida Reparación" ToolTip="Salida por Reparación" />
                        </div>
                    </div>
                     <div id="Intercambio" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                        <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnEntIntercambio" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnEntIntercambio_Click" Width="100%" Text="entrada intercambio" ToolTip="entrada por intercambio" />
                        </div>
                         <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnSalIntercambio" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnSalIntercambio_Click" Width="100%" Text="salida interc" ToolTip="salida por interc" />
                        </div>
                    </div>
                     <div id="Recup-Baja" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                        <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnEntRecuperacion" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnEntRecuperacion_Click" Width="100%" Text="entrada recuperacion" ToolTip="entrada por recuperacion de elementos removidos." />
                        </div>
                      <div class="col-6 col-md-3 col-lg-4">
                            <br />
                            <asp:Button ID="BtnSalBaja" runat="server" CssClass="DisnBotn btn btn-success" OnClick="BtnSalBaja_Click" Width="100%" Text="salida baja" ToolTip="salida por baja de elementos en mal estado." />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

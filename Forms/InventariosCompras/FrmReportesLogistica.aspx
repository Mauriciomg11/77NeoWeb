<%@ Page Title="" Language="C#" MasterPageFile="~/MasterTransac.Master" AutoEventWireup="true" CodeBehind="FrmReportesLogistica.aspx.cs" Inherits="_77NeoWeb.Forms.InventariosCompras.FrmReportesLogistica" %>

<%@ MasterType VirtualPath="~/MasterTransac.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .Interna {
            position: relative;
            top: 15%;
            left: 50%;
            transform: translate(-50%, -50%);
        }

        .heightCampo {
            height: 25px;
            width: 95%;
            font-size: 12px;
        }

        .CentarGrid {
            text-align: left;
            width: 100%;
            margin: auto;
            border: 1px solid black;
        }

        .wrp {
            width: 100%;
            text-align: center;
        }

        .frm {
            text-align: left;
            width: 80%;
            margin: auto;
            border: 1px solid black;
        }

        .fldLbl {
            white-space: nowrap;
        }

        .ScrollDet1 {
            vertical-align: top;
            overflow: auto;
            width: 100%;
            height: 480px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="EncScriptDdl" runat="server">
    <script type="text/javascript">  

        function myFuncionddl() {
            $('#<%=DdlAlmacenInv.ClientID%>').chosen();
            $('#<%=DdlGrupoInv.ClientID%>').chosen();
            $('#<%=DdlAlmacenCnc.ClientID%>').chosen();
            $('#<%=DdlAlmacenEyS.ClientID%>').chosen();
            $('#<%=DdlPnOrgzrPond.ClientID%>').chosen();

        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="TituloPagina" runat="server">
    <asp:Label ID="TitForm" runat="server" CssClass="CsTitulo" />
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="CuerpoPagina" runat="server">
    <asp:UpdatePanel ID="UplRteIngPpl" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:MultiView ID="MlVw" runat="server">
                <asp:View ID="Vw0Principal" runat="server">
                    <div class="CentrarContenedor">
                        <div id="Botones" class="container-fluid px-3 mt-3">
                            <div id="Compra-Repa" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnCompraPend" runat="server" CssClass="DisnBotn btn btn-primary" OnClick="BtnCompraPend_Click" OnClientClick="target ='_blank';" Text="compras" ToolTip="estado de las compras." />
                                </div>
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnReparaciones" runat="server" CssClass="btn btn-primary DisnBotn" OnClick="BtnReparaciones_Click" OnClientClick="target ='_blank';" Text="Reparaciones" ToolTip="Informe de reparaciones en un rango de fecha." />
                                </div>
                            </div>
                            <div id="EYS-Inv" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnEYS" runat="server" CssClass="btn btn-primary DisnBotn" OnClick="BtnEYS_Click" OnClientClick="target ='_blank';" Text="Entradas y Salidas" ToolTip="Informe de entradas y salidas en un rango de fecha." />
                                </div>
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnInventario" runat="server" CssClass="btn btn-primary DisnBotn" OnClick="BtnInventario_Click" OnClientClick="target ='_blank';" Text="inventario" ToolTip="Inventario por grupo." />
                                </div>
                            </div>
                            <div id="Concilia" class="row justify-content-center DisnFila mt-2" style="--tam-btn: 14px; --alt-btn: 24px; --pad-btn: 2px;">
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnConciliacion" runat="server" CssClass="btn btn-primary DisnBotn" OnClick="BtnConciliacion_Click" OnClientClick="target ='_blank';" Text="conciliacion" ToolTip="informe de la conciliacion del inventario con sus respectivas entradas y salidas." />
                                </div>
                                <div class="col-6 col-md-3 col-lg-3">
                                    <asp:Button ID="BtnOrgnzPond" runat="server" CssClass="btn btn-primary DisnBotn" OnClick="BtnOrgnzPond_Click" OnClientClick="target ='_blank';" Text="organizar ponderado" ToolTip="organiza el valor de un parte a partir de una fecha" />
                                </div>
                            </div>


                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw1Reparaciones" runat="server">
                    <h6 class="TextoSuperior">
                        <asp:Label ID="LblTitReparaciones" runat="server" Text="reparaciones" />
                    </h6>
                    <div class="CentrarContenedor">
                        <asp:ImageButton ID="IbtCerrarImpr" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarImpr_Click" />
                        <div class="row">
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechI" runat="server" CssClass="LblEtiquet" Text="Fecha Inicial" />
                                <asp:TextBox ID="TxtFechI" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechF" runat="server" CssClass="LblEtiquet" Text="Fecha Final" />
                                <asp:TextBox ID="TxtFechF" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-2">
                                <asp:ImageButton ID="IbtExpRepaPend" runat="server" ToolTip="exportar reparaciones" CssClass=" BtnExpExcel" Height="38px" Width="40px" ImageUrl="~/images/ExcelV1.png" OnClick="IbtExpRepaPend_Click" />
                                <asp:ImageButton ID="IbtExcelHisAlmaRepa" runat="server" ToolTip="Exportar reparaciones" CssClass=" BtnExpExcel" Height="38px" Width="40px" ImageUrl="~/images/ExcelV1.png" OnClick="IbtExcelHisAlmaRepa_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <table class="">
                                    <tr>
                                        <td>
                                            <asp:RadioButton ID="RdbRpAll" runat="server" CssClass="LblEtiquet" Text="&nbsp todos" GroupName="Repa" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbRpCot" runat="server" CssClass="LblEtiquet" Text="&nbsp cotizacion" GroupName="Repa" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbRpCodRepa" runat="server" CssClass="LblEtiquet" Text="&nbsp reparacion" GroupName="Repa" />&nbsp&nbsp&nbsp                               
                                            <asp:RadioButton ID="RdbRpPN" runat="server" CssClass="LblEtiquet" Text="&nbsp P/N" GroupName="Repa" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbRpSN" runat="server" CssClass="LblEtiquet" Text="&nbsp S/N" GroupName="Repa" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbRpProv" runat="server" CssClass="LblEtiquet" Text="&nbsp proveedor" GroupName="Repa" />&nbsp&nbsp&nbsp
                                            <asp:CheckBox ID="CkbRpPend" runat="server" CssClass="LblEtiquet" Text="&nbsp pendientes" Checked="false" Visible="false" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="TxtRpDocBusq" runat="server" Width="250px" Height="28px" CssClass=" heightCampo" placeholder="Ingrese el dato a consultar" />
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="IbtRpBusqueda" runat="server" ToolTip="Consultar" CssClass="BtnImagenBusqueda" ImageUrl="~/images/FindV2.png" OnClick="IbtRpBusqueda_Click" /></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div class="CentrarGridV2" style="--grid-top: <%= TopGrid %>; --grid-width: <%= AnchoGrid %>; --grid-height: <%= AltoGrid %>;">
                            <asp:GridView ID="GrdDetRepa" runat="server" EmptyDataText="No existen registros ..!" AutoGenerateColumns="False" AutoGenerateSelectButton="False" ShowFooter="true"
                                DataKeyNames=""
                                CssClass="GridControl DiseñoGrid table table-sm" GridLines="Both" Width="130%" AllowSorting="true">
                                <Columns>
                                    <asp:TemplateField AccessibleHeaderText="RCodPdd" HeaderText="pedido" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCodPed" Text='<%# Eval("CodPedido") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RFPedd" HeaderText="f. pedido" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblRpFcPed" Text='<%# Eval("Fechapedido") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RCot" HeaderText="cotizacion" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCodPCot" Text='<%# Eval("CodCotizacion") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RCodRp" HeaderText="reparacion" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCodRep" Text='<%# Eval("CodReparacion") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RFRep" HeaderText="f. reparacion" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblFchRepa" Text='<%# Eval("FechaReparacion") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RTip" HeaderText="tipo" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LbltipoRep" Text='<%# Eval("CodTipoOrdenRepa") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="P/N" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblPN" Text='<%# Eval("PN") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RSNP" HeaderText="sn pendiente" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblSNpend" Text='<%# Eval("SN_Ped") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="S/N" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblSNRepa" Text='<%# Eval("SN_Repa") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RCantR" HeaderText="cant repa" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCantRepa" Text='<%# Eval("CantRepa") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RCantS" HeaderText="cant salida" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCantSal" Text='<%# Eval("Cant_Salida") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RCantE" HeaderText="cant entrada" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCantEnt" Text='<%# Eval("Cant_Entrada") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="REstd" HeaderText="estado" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblEstd" Text='<%# Eval("Estado") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RExpor" HeaderText="exportacion" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblExpor" Text='<%# Eval("Exportacion") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RImpor" HeaderText="importac" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblImpor" Text='<%# Eval("Importacion") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RDocPrv" HeaderText="Doc proveedor" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblCodProv" Text='<%# Eval("CodProveedor") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField AccessibleHeaderText="RProv" HeaderText="proveedor" ItemStyle-CssClass="AutoColunmGV">
                                        <ItemTemplate>
                                            <asp:Label ID="LblProv" Text='<%# Eval("RazonSocial") %>' runat="server" Width="100%" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <FooterStyle CssClass="GridFooterStyle" />
                                <HeaderStyle CssClass="GridCabecera" />
                                <RowStyle CssClass="GridRowStyle" />
                                <AlternatingRowStyle CssClass="GridFilasIntercaladas" />
                            </asp:GridView>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw2Inventario" runat="server">
                    <h6 class="TextoSuperior">
                        <asp:Label ID="LblTitInventario" runat="server" Text="Inventario por grupo a partir de un corte de fecha" />
                    </h6>
                    <div class="CentrarContenedor DivMarco">
                        <asp:ImageButton ID="IbtCerrarInvetr" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarInvetr_Click" />
                        <div class="row">
                            <div class="col-sm-4">
                                <asp:Label ID="LblAlmacenInv" runat="server" CssClass="LblEtiquet" Text="almacen" />
                                <asp:DropDownList ID="DdlAlmacenInv" runat="server" CssClass="heightCampo" Width="100%" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblGrupoInv" runat="server" CssClass="LblEtiquet" Text="grupo" />
                                <asp:DropDownList ID="DdlGrupoInv" runat="server" CssClass="heightCampo" Width="100%" OnTextChanged="DdlGrupoInv_TextChanged" AutoPostBack="true" />
                            </div>
                            <div class="col-sm-3">
                                <br />
                                <asp:RadioButton ID="RdbSrlzdInv" runat="server" CssClass="LblEtiquet" GroupName="Grp" Checked="false" Text="serializado &nbsp" Enabled="false" />&nbsp&nbsp&nbsp
                                <asp:RadioButton ID="RdbNoSrlzdInv" runat="server" CssClass="LblEtiquet" GroupName="Grp" Checked="false" Text="no serializado &nbsp" Enabled="false" />&nbsp&nbsp&nbsp
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechCorte" runat="server" CssClass="LblEtiquet" Text="fecha corte" />
                                <asp:TextBox ID="TxtFechCorte" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-0">
                                <br />
                                <asp:ImageButton ID="IbtExprtrInvtr" runat="server" ToolTip="Exportar inventario" CssClass=" BtnExpExcel" Height="38px" Width="40px" ImageUrl="~/images/ExcelV1.png" OnClick="IbtExprtrInvtr_Click" />
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw3EstadoCompra" runat="server">
                    <h6 class="TextoSuperior">
                        <asp:Label ID="LblTitCompraPend" runat="server" Text="estado de las ordenes de compra" />
                    </h6>
                    <div class="CentrarContenedor">
                        <asp:ImageButton ID="IbtCerrarCompPend" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarCompPend_Click" />
                        <div class="row">
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechECI" runat="server" CssClass="LblEtiquet" Text="Fecha Inicial" />
                                <asp:TextBox ID="TxtFechECI" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechECF" runat="server" CssClass="LblEtiquet" Text="Fecha Final" />
                                <asp:TextBox ID="TxtFechECF" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-2">
                                <asp:ImageButton ID="IbtExpECompPend" runat="server" ToolTip="exportar estado compras" CssClass=" BtnExpExcel" Height="38px" Width="40px" ImageUrl="~/images/ExcelV1.png" OnClick="IbtExpECompPend_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <table class="">
                                    <tr>
                                        <td>
                                            <asp:RadioButton ID="RdbECAll" runat="server" CssClass="LblEtiquet" Text="&nbsp todos" GroupName="EstdComp" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbECCot" runat="server" CssClass="LblEtiquet" Text="&nbsp cotizacion" GroupName="EstdComp" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbECComp" runat="server" CssClass="LblEtiquet" Text="&nbsp Compra" GroupName="EstdComp" />&nbsp&nbsp&nbsp                               
                                            <asp:RadioButton ID="RdbECPN" runat="server" CssClass="LblEtiquet" Text="&nbsp P/N" GroupName="EstdComp" />&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="RdbECProv" runat="server" CssClass="LblEtiquet" Text="&nbsp proveedor" GroupName="EstdComp" />&nbsp&nbsp&nbsp
                                            <asp:CheckBox ID="CkbECPend" runat="server" CssClass="LblEtiquet" Text="&nbsp pendientes" Checked="true" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="TxtECDocBusq" runat="server" Width="250px" Height="28px" CssClass=" heightCampo" placeholder="Ingrese el dato a consultar" />
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="IbtECBusqueda" runat="server" ToolTip="consultar" CssClass="BtnImagenBusqueda" ImageUrl="~/images/FindV2.png" OnClick="IbtECBusqueda_Click" /></td>
                                    </tr>
                                </table>
                                <div class="CentrarGridV2" style="--grid-top: <%= TopGridC %>; --grid-width: <%= AnchoGridC %>; --grid-height: <%= AltoGridC %>;">
                                    <asp:GridView ID="GrdDetEstdComp" runat="server" EmptyDataText="No existen registros ..!" AutoGenerateColumns="False" AutoGenerateSelectButton="False" ShowFooter="true"
                                        DataKeyNames=""
                                        CssClass="GridControl DiseñoGrid table table-sm" GridLines="Both" Width="130%" AllowSorting="true">
                                        <Columns>
                                            <asp:TemplateField AccessibleHeaderText="CPedido" HeaderText="pedido" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCodPed" Text='<%# Eval("CodPedido") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CFPedido" HeaderText="f. pedido" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblRpFcPed" Text='<%# Eval("Fechapedido") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CCotiza" HeaderText="cotizacion" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCodPCot" Text='<%# Eval("CodCotizacion") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CNumComp" HeaderText="compra" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCodOC" Text='<%# Eval("CodOrdenCompra") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CFComp" HeaderText="f. reparacion" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblFchCom" Text='<%# Eval("FechaOC") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CTipo" HeaderText="tipo" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblTipo" Text='<%# Eval("Tipo") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CAprov" HeaderText="aprobad" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblAprob" Text='<%# Eval("Aprobado") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Pos." ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblPos" Text='<%# Eval("Posicion") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="P/N" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblPN" Text='<%# Eval("PN") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CIdent" HeaderText="identifi" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblIdntfc" Text='<%# Eval("Identificador") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CCant" HeaderText="cant" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCant" Text='<%# Eval("Cantidad") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CCantEnt" HeaderText="cant entrad" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCantEnt" Text='<%# Eval("Cant_Entrada") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CCantSal" HeaderText="cant salida" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCantSal" Text='<%# Eval("Cant_Salida") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CCantPend" HeaderText="cant pend" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCantPend" Text='<%# Eval("Cant_Pendiente") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CUM" HeaderText="und compra" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblundComp" Text='<%# Eval("UndCompra") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CUndDes" HeaderText="und despach" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblUndDesp" Text='<%# Eval("UndDespacho") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CEstd" HeaderText="estado" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblEstd" Text='<%# Eval("Estado") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CImprt" HeaderText="importac" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblImpor" Text='<%# Eval("Importacion") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CExprt" HeaderText="exportacion" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblExpor" Text='<%# Eval("Exportacion") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CPPT" HeaderText="propuesta" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblPPT" Text='<%# Eval("CodigoPPT") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CDocPrv" HeaderText="Doc proveedor" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCodProv" Text='<%# Eval("CodProveedor") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="CNomPrv" HeaderText="proveedor" ItemStyle-CssClass="AutoColunmGV">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblProv" Text='<%# Eval("RazonSocial") %>' runat="server" Width="100%" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <FooterStyle CssClass="GridFooterStyle" />
                                        <HeaderStyle CssClass="GridCabecera" />
                                        <RowStyle CssClass="GridRowStyle" />
                                        <AlternatingRowStyle CssClass="GridFilasIntercaladas" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw4Conciliacion" runat="server">
                    <h6 class="TextoSuperior">
                        <asp:Label ID="LblTitConciliacion" runat="server" Text="conciliacion entras y salidas" />
                    </h6>
                    <div class="CentrarContenedor">
                        <asp:ImageButton ID="IbtCerrarConcil" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarConcil_Click" />
                        <div class="row">
                            <div class="col-sm-4">
                                <asp:Label ID="LblAlmacenCnc" runat="server" CssClass="LblEtiquet" Text="almacen" />
                                <asp:DropDownList ID="DdlAlmacenCnc" runat="server" CssClass="heightCampo" Width="100%" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechCorteCnc" runat="server" CssClass="LblEtiquet" Text="fecha corte" />
                                <asp:TextBox ID="TxtFechCorteCnc" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-1">
                            </div>
                            <div class="col-sm-1">
                                <br />
                                <asp:ImageButton ID="IbtEjecutar" runat="server" ToolTip="ejecutar" Height="38px" Width="40px" ImageUrl="~/images/ReportsV2.png" OnClick="IbtEjecutar_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-8">
                                <asp:GridView ID="GrdConciliacion" runat="server" EmptyDataText="No existen registros ..!" AutoGenerateColumns="false"
                                    DataKeyNames=""
                                    CssClass="GridControl DiseñoGrid table-sm" GridLines="Both">
                                    <Columns>
                                        <asp:TemplateField AccessibleHeaderText="CCAsig" HeaderText="asignacion">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAsign" Text='<%# Eval("Asignacion") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="CCDesc" HeaderText="descripc">
                                            <ItemTemplate>
                                                <asp:Label ID="LblDesc" Text='<%# Eval("Descripcion") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="CCVlr" HeaderText="valores">
                                            <ItemTemplate>
                                                <asp:Label ID="Lblvalor" Text='<%# Eval("Valores") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="GridCabecera" />
                                    <RowStyle CssClass="GridRowStyle" />
                                    <AlternatingRowStyle CssClass="GridFilasIntercaladas" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw5EyS" runat="server">
                    <h6 class="TextoSuperior">
                        <asp:Label ID="LblTitEyS" runat="server" Text="entradas y salidas" />
                    </h6>
                    <div class="CentrarContenedor">
                        <asp:ImageButton ID="IbtCerrarEyS" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarEyS_Click" />
                        <div class="row">
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechIEyS" runat="server" CssClass="LblEtiquet" Text="Fecha Inicial" />
                                <asp:TextBox ID="TxtFechIEyS" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="LblFechFEyS" runat="server" CssClass="LblEtiquet" Text="Fecha Final" />
                                <asp:TextBox ID="TxtFechFEyS" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                            </div>
                            <div class="col-sm-4">
                                <asp:Label ID="LblAlmacenEyS" runat="server" CssClass="LblEtiquet" Text="almacen" />
                                <asp:DropDownList ID="DdlAlmacenEyS" runat="server" CssClass="heightCampo" Width="100%" />
                            </div>
                            <div class="col-sm-2">
                                <asp:ImageButton ID="IbtExpEyS" runat="server" ToolTip="exportar" CssClass=" BtnExpExcel" Height="38px" Width="40px" ImageUrl="~/images/ExcelV1.png" OnClick="IbtExpEyS_Click" />
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="Vw5OrganzPond" runat="server">
                    <div class="CentrarContenedor">
                        <h6 class="TextoSuperior">
                            <asp:Label ID="LblTitOrgnzrPond" runat="server" Text="organizar ponderado" />
                        </h6>
                        <asp:ImageButton ID="IbtCerrarOrgnzP" runat="server" ToolTip="Cerrar" CssClass="BtnCerrar" ImageAlign="Right" ImageUrl="~/images/CerrarV1.png" OnClick="IbtCerrarOrgnzP_Click" />
                        <div id="OrgnzrPond" class="container-fluid px-3 mt-3">
                            <div id="Boton" class="row DisnFila mt-2" style="--tam-btn: 10px; --alt-btn: 24px; --pad-btn: 2px;">
                                <div class="col-6 col-md-3 col-lg-3 ConLabel">
                                    <asp:Label ID="LblPnOrgzrPond" runat="server" CssClass="LblEtiquet" Text="P/N" />
                                    <asp:DropDownList ID="DdlPnOrgzrPond" runat="server" CssClass="heightCampo" />
                                </div>
                                <div class="col-6 col-md-3 col-lg-2 ConLabel">
                                    <asp:Label ID="LblFIOrgnzrPond" runat="server" CssClass="LblEtiquet" Text="fecha ini" />
                                    <asp:TextBox ID="TxtFIOrgnzrPond" runat="server" CssClass="form-control-sm heightCampo" Width="100%" TextMode="Date" MaxLength="10" />
                                </div>
                                <div class="col-6 col-md-3 col-lg-1 d-flex align-items-center gap-2">
                                    <asp:ImageButton ID="IbtConsulOrgnzP" runat="server" CssClass="flex-grow-1" Height="38px" Width="45px" ToolTip="consultar" ImageUrl="~/images/FindV3.png" OnClick="IbtConsulOrgnzP_Click" />
                                    <asp:ImageButton ID="IbtejecOrgnzP" runat="server" CssClass="flex-grow-1" Height="38px" Width="45px" ToolTip="actualizar" ImageUrl="~/images/Save.png" OnClick="IbtejecOrgnzP_Click" />
                                </div>
                            </div>
                            <div class="CentrarGridV2" style="--grid-top: <%= TopGridP %>; --grid-width: <%= AnchoGridP %>; --grid-height: <%= AltoGridP %>;">
                                <asp:GridView ID="GrdOrgVlrs" runat="server" EmptyDataText="No existen registros ..!" AutoGenerateColumns="False" AutoGenerateSelectButton="False" ShowFooter="false"
                                    DataKeyNames=""
                                    CssClass="GridControl DiseñoGrid table-sm" GridLines="Both" Width="130%" AllowSorting="true">
                                    <Columns>
                                        <asp:TemplateField AccessibleHeaderText="VAlma" HeaderText="almacen" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAlma" Text='<%# Eval("Almacen") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VNum" HeaderText="numero" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblNum" Text='<%# Eval("Numero") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField AccessibleHeaderText="VMov" HeaderText="movimiento" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblMov" Text='<%# Eval("Movimiento") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="VFec" HeaderText="fecha" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblFec" Text='<%# Eval("Fecha") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VIdentific" HeaderText="identif" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblIdent" Text='<%# Eval("Identf") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VSNLOTE" HeaderText="sn-lote" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblSnLot" Text='<%# Eval("SnLote") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VDesc" HeaderText="descripc" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblDesc" Text='<%# Eval("Descripcion") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VCant" HeaderText="cant" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblCant" Text='<%# Eval("Cant") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField AccessibleHeaderText="VUndMed" HeaderText="und med" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblUndMed" Text='<%# Eval("UndMed") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField AccessibleHeaderText="VVlrUnd" HeaderText="valor und" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblVU" Text='<%# Eval("VlrUnd") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField AccessibleHeaderText="VVlrT" HeaderText="valor ttal" ItemStyle-CssClass="AutoColunmGV">
                                            <ItemTemplate>
                                                <asp:Label ID="LblVlrT" Text='<%# Eval("VlrTtl") %>' runat="server" Width="100%" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle CssClass="GridFooterStyle" />
                                    <HeaderStyle CssClass="GridCabecera" />
                                    <RowStyle CssClass="GridRowStyle" />
                                    <AlternatingRowStyle CssClass="GridFilasIntercaladas" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="IbtExcelHisAlmaRepa" />
            <asp:PostBackTrigger ControlID="IbtExpRepaPend" />
            <asp:PostBackTrigger ControlID="IbtExprtrInvtr" />
            <asp:PostBackTrigger ControlID="IbtExpECompPend" />
            <asp:PostBackTrigger ControlID="IbtExpEyS" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

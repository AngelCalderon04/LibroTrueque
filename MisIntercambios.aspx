<%@ Page Title="Mis intercambios" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MisIntercambios.aspx.cs"
    Inherits="LibroTrueque.MisIntercambios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mt-4">Mis intercambios</h1>

    <div class="mb-3" role="status">
        <asp:Label ID="lblMensaje" runat="server" />
    </div>

    <h2 class="h4">Recibidos</h2>
    <div class="table-responsive mb-4">
        <asp:GridView ID="gvRecibidos" runat="server"
            AutoGenerateColumns="False" CssClass="table table-striped"
            OnRowCommand="gvRecibidos_RowCommand"
            EmptyDataText="Todavía no has recibido propuestas.">
            <Columns>
                <asp:BoundField DataField="OtraPersona" HeaderText="De" />
                <asp:BoundField DataField="LibroOfrecido" HeaderText="Te ofrecen" />
                <asp:BoundField DataField="LibroSolicitado" HeaderText="Te piden" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="Telefono" HeaderText="Teléfono"
                    NullDisplayText="—" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:Button runat="server" Text="Aceptar"
                            CssClass="btn btn-sm btn-success"
                            CommandName="AceptarPropuesta"
                            CommandArgument='<%# Eval("Id") %>'
                            Visible='<%# (bool)Eval("PuedeResponder") %>' />
                        <asp:Button runat="server" Text="Rechazar"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="RechazarPropuesta"
                            CommandArgument='<%# Eval("Id") %>'
                            Visible='<%# (bool)Eval("PuedeResponder") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <h2 class="h4">Enviados</h2>
    <div class="table-responsive">
        <asp:GridView ID="gvEnviados" runat="server"
            AutoGenerateColumns="False" CssClass="table table-striped"
            EmptyDataText="Todavía no has enviado propuestas.">
            <Columns>
                <asp:BoundField DataField="OtraPersona" HeaderText="Para" />
                <asp:BoundField DataField="LibroOfrecido" HeaderText="Ofreces" />
                <asp:BoundField DataField="LibroSolicitado" HeaderText="Solicitas" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="Telefono" HeaderText="Teléfono"
                    NullDisplayText="—" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
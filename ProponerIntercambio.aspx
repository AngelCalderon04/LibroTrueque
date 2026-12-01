<%@ Page Title="Proponer intercambio" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ProponerIntercambio.aspx.cs"
    Inherits="LibroTrueque.ProponerIntercambio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mt-4">Proponer intercambio</h1>

    <asp:Panel ID="pnlLibro" runat="server" Visible="False">
        <p>
            <strong>Libro que solicitas</strong><br />
            <asp:Literal ID="litTitulo" runat="server" Mode="Encode" />
        </p>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="ddlLibroOfrecido"
                CssClass="form-label" Text="¿Cuál de tus libros ofreces?" />

            <asp:DropDownList ID="ddlLibroOfrecido" runat="server"
                CssClass="form-select" />
        </div>

        <asp:Button ID="btnEnviar" runat="server" Text="Enviar propuesta"
            CssClass="btn btn-primary" OnClick="btnEnviar_Click" />
    </asp:Panel>

    <div class="mt-3" role="status">
        <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" />
    </div>

    <asp:HyperLink runat="server" NavigateUrl="~/Catalogo.aspx"
        CssClass="btn btn-outline-secondary mt-3" Text="Volver al catálogo" />
</asp:Content>
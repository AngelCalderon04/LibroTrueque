<%@ Page Title="Catálogo" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs"
    Inherits="LibroTrueque.Catalogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mt-4">Catálogo de libros</h1>

    <asp:Panel runat="server" DefaultButton="btnBuscar" CssClass="row g-3 mb-3">
        <div class="col-12 col-md-5">
            <asp:Label runat="server" AssociatedControlID="txtTitulo"
                Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server"
                CssClass="form-control" MaxLength="150" />
        </div>

        <div class="col-12 col-md-4">
            <asp:Label runat="server" AssociatedControlID="txtGrado"
                Text="Grado" />
            <asp:TextBox ID="txtGrado" runat="server"
                CssClass="form-control" MaxLength="30" />
        </div>

        <div class="col-12 col-md-3 d-flex align-items-end gap-2">
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                CssClass="btn btn-primary" OnClick="btnBuscar_Click" />
            <asp:HyperLink runat="server" Text="Limpiar"
                CssClass="btn btn-outline-secondary" NavigateUrl="~/Catalogo.aspx" />
        </div>
    </asp:Panel>

    <div role="status">
        <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" />
    </div>

    <div class="table-responsive">
        <asp:GridView ID="gvCatalogo" runat="server" AutoGenerateColumns="False"
            CssClass="table table-striped"
            EmptyDataText="No se encontraron libros disponibles.">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:BoundField DataField="Materia" HeaderText="Materia" />
                <asp:BoundField DataField="Grado" HeaderText="Grado" />
                <asp:BoundField DataField="Editorial" HeaderText="Editorial" />
                <asp:BoundField DataField="EstadoFisico" HeaderText="Estado físico" />

                <asp:TemplateField HeaderText="Acción">
    <ItemTemplate>
        <asp:HyperLink runat="server" Text="Proponer intercambio"
            CssClass="btn btn-sm btn-outline-primary"
            NavigateUrl='<%# Eval("Id", "~/ProponerIntercambio.aspx?libro={0}") %>' />
    </ItemTemplate>
</asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
<%@ Page Title="Libros que necesito" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="LibrosNecesitados.aspx.cs"
    Inherits="LibroTrueque.LibrosNecesitados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mt-4">Libros que necesito</h1>

    <div class="row g-3">
        <div class="col-12 col-md-4">
            <asp:Label runat="server" AssociatedControlID="txtTitulo" Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server"
                CssClass="form-control" MaxLength="150" />
        </div>

        <div class="col-12 col-md-4">
            <asp:Label runat="server" AssociatedControlID="txtMateria" Text="Materia" />
            <asp:TextBox ID="txtMateria" runat="server"
                CssClass="form-control" MaxLength="80" />
        </div>

        <div class="col-12 col-md-4">
            <asp:Label runat="server" AssociatedControlID="txtGrado" Text="Grado" />
            <asp:TextBox ID="txtGrado" runat="server"
                CssClass="form-control" MaxLength="30" />
        </div>
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Agregar a mi lista"
        CssClass="btn btn-primary mt-3" OnClick="btnGuardar_Click" />

    <div class="mt-2" role="status">
        <asp:Label ID="lblMensaje" runat="server" />
    </div>

    <h2 class="h4 mt-4">Mi lista de libros necesitados</h2>

    <div class="table-responsive">
        <asp:GridView ID="gvNecesitados" runat="server" AutoGenerateColumns="False"
            CssClass="table table-striped" OnRowCommand="gvNecesitados_RowCommand"
            EmptyDataText="Todavía no has agregado libros a esta lista.">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:BoundField DataField="Materia" HeaderText="Materia" />
                <asp:BoundField DataField="Grado" HeaderText="Grado" />

                <asp:TemplateField HeaderText="Acción">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" Text="Eliminar"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="EliminarNecesitado"
                            CommandArgument='<%# Eval("Id") %>'
                            CausesValidation="False"
                            OnClientClick="if (!confirm('¿Quitar este libro de tu lista?')) return false;" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
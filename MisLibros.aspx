<%@ Page Title="Mis libros" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs"
    Inherits="LibroTrueque.MisLibros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mt-4">Mis libros</h1>

    <h2 class="h4 mt-3">
        <asp:Literal ID="litModo" runat="server" Text="Agregar un libro" />
    </h2>

    <div class="row g-3">
        <div class="col-12 col-md-6">
            <asp:Label runat="server" AssociatedControlID="txtTitulo" Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server"
                CssClass="form-control" MaxLength="150" />
        </div>

        <div class="col-12 col-md-6">
            <asp:Label runat="server" AssociatedControlID="txtMateria" Text="Materia" />
            <asp:TextBox ID="txtMateria" runat="server"
                CssClass="form-control" MaxLength="80" />
        </div>

        <div class="col-12 col-md-6">
            <asp:Label runat="server" AssociatedControlID="txtGrado" Text="Grado" />
            <asp:TextBox ID="txtGrado" runat="server"
                CssClass="form-control" MaxLength="30" />
        </div>

        <div class="col-12 col-md-6">
            <asp:Label runat="server" AssociatedControlID="txtEditorial" Text="Editorial" />
            <asp:TextBox ID="txtEditorial" runat="server"
                CssClass="form-control" MaxLength="100" />
        </div>

        <div class="col-12 col-md-6">
            <asp:Label runat="server" AssociatedControlID="ddlEstado" Text="Estado físico" />
            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                <asp:ListItem Value="">Selecciona un estado</asp:ListItem>
                <asp:ListItem Value="Nuevo">Nuevo</asp:ListItem>
                <asp:ListItem Value="Bueno">Bueno</asp:ListItem>
                <asp:ListItem Value="Usado">Usado</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar libro"
        CssClass="btn btn-primary mt-3" OnClick="btnGuardar_Click" />

    <asp:HyperLink ID="lnkCancelar" runat="server"
        NavigateUrl="~/MisLibros.aspx" CssClass="btn btn-secondary mt-3"
        Text="Cancelar edición" Visible="False" />

    <div class="mt-2" role="status">
        <asp:Label ID="lblMensaje" runat="server" />
    </div>

    <h2 class="h4 mt-4">Libros registrados</h2>

    <div class="table-responsive">
        <asp:GridView ID="gvLibros" runat="server"
            AutoGenerateColumns="False" CssClass="table table-striped"
            OnRowCommand="gvLibros_RowCommand"
            EmptyDataText="Todavía no has registrado libros.">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:BoundField DataField="Materia" HeaderText="Materia" />
                <asp:BoundField DataField="Grado" HeaderText="Grado" />
                <asp:BoundField DataField="Editorial" HeaderText="Editorial" />
                <asp:BoundField DataField="EstadoFisico" HeaderText="Estado físico" />
                <asp:BoundField DataField="Disponibilidad" HeaderText="Disponibilidad" />

                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" Text="Editar"
                            CssClass="btn btn-sm btn-outline-primary"
                            NavigateUrl='<%# Eval("Id", "~/MisLibros.aspx?editar={0}") %>' />

                        <asp:LinkButton runat="server" Text="Eliminar"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="EliminarLibro"
                            CommandArgument='<%# Eval("Id") %>'
                            CausesValidation="False"
                            OnClientClick="if (!confirm('¿Eliminar este libro?')) return false;" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
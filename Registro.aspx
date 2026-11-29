<%@ Page Title="Crear cuenta" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Registro.aspx.cs"
    Inherits="LibroTrueque.Registro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-12 col-md-8 col-lg-6">
            <h1 class="mb-4">Crear cuenta</h1>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtNombre"
                    CssClass="form-label" Text="Nombre" />
                <asp:TextBox ID="txtNombre" runat="server"
                    CssClass="form-control" MaxLength="100" />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtCorreo"
                    CssClass="form-label" Text="Correo electrónico" />
                <asp:TextBox ID="txtCorreo" runat="server"
                    CssClass="form-control" TextMode="Email" MaxLength="254" />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtTelefono"
                    CssClass="form-label" Text="Teléfono" />
                <asp:TextBox ID="txtTelefono" runat="server"
                    CssClass="form-control" TextMode="Phone" MaxLength="25" />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtContrasena"
                    CssClass="form-label" Text="Contraseña" />
                <asp:TextBox ID="txtContrasena" runat="server"
                    CssClass="form-control" TextMode="Password" MaxLength="128" />
            </div>

            <asp:Button ID="btnRegistrar" runat="server"
                CssClass="btn btn-primary" Text="Registrarme"
                OnClick="btnRegistrar_Click" />

            <div class="mt-3" role="status">
                <asp:Label ID="lblMensaje" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>
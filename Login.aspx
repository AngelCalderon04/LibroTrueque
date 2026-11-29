<%@ Page Title="Iniciar sesión" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Login.aspx.cs"
    Inherits="LibroTrueque.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-12 col-md-8 col-lg-6">
            <h1 class="mb-4">Iniciar sesión</h1>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtCorreo"
                    CssClass="form-label" Text="Correo electrónico" />
                <asp:TextBox ID="txtCorreo" runat="server"
                    CssClass="form-control" TextMode="Email" MaxLength="254" />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="txtContrasena"
                    CssClass="form-label" Text="Contraseña" />
                <asp:TextBox ID="txtContrasena" runat="server"
                    CssClass="form-control" TextMode="Password" MaxLength="128" />
            </div>

            <asp:Button ID="btnEntrar" runat="server"
                CssClass="btn btn-primary" Text="Entrar"
                OnClick="btnEntrar_Click" />

            <div class="mt-3" role="status">
                <asp:Label ID="lblMensaje" runat="server" />
            </div>

            <asp:HyperLink runat="server" NavigateUrl="~/Registro.aspx"
                Text="Crear una cuenta" />
        </div>
    </div>
</asp:Content>
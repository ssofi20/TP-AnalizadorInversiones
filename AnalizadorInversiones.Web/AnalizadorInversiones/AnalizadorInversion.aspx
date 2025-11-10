<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AnalizadorInversion.aspx.cs" Inherits="AnalizadorInversiones.AnalizadorInversion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="es">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Analizador de Inversiones</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <style>
        body {
            background-color: #f8f9fa;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="container my-5">
            <div class="row justify-content-center">
                <div class="col-lg-10">

                    <div class="card shadow-lg border-0 rounded-4">
                        <div class="card-header bg-primary text-white p-4 rounded-top-4">
                            <h1 class="mb-0 h3"><i class="bi bi-graph-up-arrow me-2"></i>Analizador de Plazos Fijos</h1>
                        </div>

                        <div class="card-body p-4 p-md-5">
                            <h2 class="h5 mb-3 text-secondary">Monto de Inversión</h2>
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-currency-dollar"></i></span>
                                <asp:TextBox ID="txtCapital" runat="server" CssClass="form-control form-control-lg" placeholder="Ej: 850000.00" inputmode="decimal" aria-label="Monto del Capital a Invertir"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="ReqCapital" runat="server" ControlToValidate="txtCapital"
                                ErrorMessage="El monto de capital es requerido." Display="None"
                                CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                            <asp:CompareValidator ID="CompCapital" runat="server" ControlToValidate="txtCapital"
                                ErrorMessage="El capital debe ser un número válido." Display="None"
                                CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis"
                                Operator="DataTypeCheck" Type="Double" />
                            <asp:CompareValidator ID="CompCapitalPositivo" runat="server" ControlToValidate="txtCapital"
                                ErrorMessage="El capital debe ser mayor a cero." Display="None"
                                CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis"
                                Operator="GreaterThan" Type="Double" ValueToCompare="0" />

                            <hr class="my-4" />

                            <h2 class="h5 mb-3 text-secondary">Tasas Históricas Anuales (%)</h2>
                            <p class="mb-4">Ingrese las tasas de interés anuales de los últimos 3 años (ej: 50.5 para 50.5%).</p>

                            <div class="row g-4">

                                <div class="col-md-4">
                                    <h3 class="h6 fw-bold mb-3"><i class="bi bi-bank me-2"></i>Banco Provincia</h3>

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 1</span>
                                        <asp:TextBox ID="txtProv1" runat="server" CssClass="form-control" placeholder="Ej: 50.5" inputmode="decimal" aria-label="Tasa Provincia Año -1"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqProv1" runat="server" ControlToValidate="txtProv1" ErrorMessage="Tasa Provincia (Año -1) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompProv1" runat="server" ControlToValidate="txtProv1" ErrorMessage="Tasa Provincia (Año -1) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 2</span>
                                        <asp:TextBox ID="txtProv2" runat="server" CssClass="form-control" placeholder="Ej: 48.0" inputmode="decimal" aria-label="Tasa Provincia Año -2"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqProv2" runat="server" ControlToValidate="txtProv2" ErrorMessage="Tasa Provincia (Año -2) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompProv2" runat="server" ControlToValidate="txtProv2" ErrorMessage="Tasa Provincia (Año -2) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 3</span>
                                        <asp:TextBox ID="txtProv3" runat="server" CssClass="form-control" placeholder="Ej: 45.2" inputmode="decimal" aria-label="Tasa Provincia Año -3"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqProv3" runat="server" ControlToValidate="txtProv3" ErrorMessage="Tasa Provincia (Año -3) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompProv3" runat="server" ControlToValidate="txtProv3" ErrorMessage="Tasa Provincia (Año -3) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />
                                </div>

                                <div class="col-md-4">
                                    <h3 class="h6 fw-bold mb-3"><i class="bi bi-bank me-2"></i>Banco Nación</h3>

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 1</span>
                                        <asp:TextBox ID="txtNacion1" runat="server" CssClass="form-control" placeholder="Ej: 50.5" inputmode="decimal" aria-label="Tasa Nación Año -1"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqNacion1" runat="server" ControlToValidate="txtNacion1" ErrorMessage="Tasa Nación (Año -1) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompNacion1" runat="server" ControlToValidate="txtNacion1" ErrorMessage="Tasa Nación (Año -1) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 2</span>
                                        <asp:TextBox ID="txtNacion2" runat="server" CssClass="form-control" placeholder="Ej: 48.0" inputmode="decimal" aria-label="Tasa Nación Año -2"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqNacion2" runat="server" ControlToValidate="txtNacion2" ErrorMessage="Tasa Nación (Año -2) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompNacion2" runat="server" ControlToValidate="txtNacion2" ErrorMessage="Tasa Nación (Año -2) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 3</span>
                                        <asp:TextBox ID="txtNacion3" runat="server" CssClass="form-control" placeholder="Ej: 45.2" inputmode="decimal" aria-label="Tasa Nación Año -3"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqNacion3" runat="server" ControlToValidate="txtNacion3" ErrorMessage="Tasa Nación (Año -3) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompNacion3" runat="server" ControlToValidate="txtNacion3" ErrorMessage="Tasa Nación (Año -3) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />
                                </div>

                                <div class="col-md-4">
                                    <h3 class="h6 fw-bold mb-3"><i class="bi bi-bank me-2"></i>Banco Hipotecario</h3>

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 1</span>
                                        <asp:TextBox ID="txtHipo1" runat="server" CssClass="form-control" placeholder="Ej: 50.5" inputmode="decimal" aria-label="Tasa Hipotecario Año -1"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqHipo1" runat="server" ControlToValidate="txtHipo1" ErrorMessage="Tasa Hipotecario (Año -1) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompHipo1" runat="server" ControlToValidate="txtHipo1" ErrorMessage="Tasa Hipotecario (Año -1) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 2</span>
                                        <asp:TextBox ID="txtHipo2" runat="server" CssClass="form-control" placeholder="Ej: 48.0" inputmode="decimal" aria-label="Tasa Hipotecario Año -2"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqHipo2" runat="server" ControlToValidate="txtHipo2" ErrorMessage="Tasa Hipotecario (Año -2) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompHipo2" runat="server" ControlToValidate="txtHipo2" ErrorMessage="Tasa Hipotecario (Año -2) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />

                                    <div class="input-group mb-3">
                                        <span class="input-group-text" style="width: 80px;">Año 3</span>
                                        <asp:TextBox ID="txtHipo3" runat="server" CssClass="form-control" placeholder="Ej: 45.2" inputmode="decimal" aria-label="Tasa Hipotecario Año -3"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="ReqHipo3" runat="server" ControlToValidate="txtHipo3" ErrorMessage="Tasa Hipotecario (Año -3) es requerida." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" />
                                    <asp:CompareValidator ID="CompHipo3" runat="server" ControlToValidate="txtHipo3" ErrorMessage="Tasa Hipotecario (Año -3) debe ser un número." Display="None" CssClass="text-danger small d-block mb-2" ValidationGroup="Analisis" Operator="DataTypeCheck" Type="Double" />
                                </div>

                            </div>
                        </div>

                        <div class="card-footer p-4 bg-light border-top-0 rounded-bottom-4">
                            <div class="d-grid">
                                <asp:Button ID="btnCalcular" runat="server" Text="Analizar y Calcular Mejor Opción"
                                    CssClass="btn btn-primary btn-lg py-3" OnClick="btnCalcular_Click"
                                    ValidationGroup="Analisis" />
                            </div>
                        </div>
                    </div>

                    <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                        CssClass="alert alert-warning mt-4 p-4 rounded-3"
                        HeaderText="<h4 class='alert-heading'>Error en el formulario</h4><p>Por favor, corrija los siguientes errores:</p>"
                        DisplayMode="BulletList" ValidationGroup="Analisis" />

                    <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger mt-4 p-4 rounded-3"
                        Visible="false" role="alert" />

                    <div class="mt-5">
                        <asp:Literal ID="litResultados" runat="server"></asp:Literal>
                    </div>

                </div>
            </div>
        </div>

        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>

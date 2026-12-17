
Imports System.Data.OleDb
Imports System.IO
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports Janus.Windows.GridEX
Imports Logica.AccesoLogica


Public Class F0_ExpImpStockFisico
    Dim _Inter As Integer = 0

    Dim RutaGlobal As String = gs_CarpetaRaiz
#Region "Variables Globales"
    Dim precio As DataTable
    Public _nameButton As String
    Public _modulo As SideNavItem
    Public _tab As SuperTabItem
    Public InventarioImport As New DataTable

    Public resp1, resp2, resp3 As String

#End Region
#Region "MEtodos Privados"
    Private Sub _IniciarTodo()
        _prAsignarPermisos()
        ValidarControl()
        _prCargarComboDia(cbDia)
        Me.Text = "CONTEO  FÍSICO  DE  PRODUCTOS"
        tbFechaInv.Value = Now.Date
        Dim blah As New Bitmap(New Bitmap(My.Resources.hojaruta), 20, 20)
        Dim ico As Icon = Icon.FromHandle(blah.GetHicon())
        Me.Icon = ico
    End Sub
    Private Sub _prAsignarPermisos()

        Dim dtRolUsu As DataTable = L_prRolDetalleGeneral(gi_userRol, _nameButton)

        Dim show As Boolean = dtRolUsu.Rows(0).Item("ycshow")
        Dim add As Boolean = dtRolUsu.Rows(0).Item("ycadd")
        Dim modif As Boolean = dtRolUsu.Rows(0).Item("ycmod")
        Dim del As Boolean = dtRolUsu.Rows(0).Item("ycdel")

        If add = False Then
            btnNuevo.Visible = False
        End If
        If modif = False Then
            btnModificar.Visible = False
        End If
        If del = False Then
            btnEliminar.Visible = False
        End If
    End Sub

    Private Sub _prCargarComboDia(mCombo As Janus.Windows.GridEX.EditControls.MultiColumnCombo)
        Dim dt As New DataTable
        dt = L_fnControlMensual()

        With mCombo
            .DropDownList.Columns.Clear()
            .DropDownList.Columns.Add("Id").Width = 50
            .DropDownList.Columns("Id").Caption = "COD"
            .DropDownList.Columns.Add("descripcion").Width = 130
            .DropDownList.Columns("descripcion").Caption = "DESCRIPCION"
            .DropDownList.Columns.Add("dias").Width = 220
            .DropDownList.Columns("dias").Caption = "DIAS"
            .ValueMember = "descripcion"
            .DisplayMember = "descripcion"
            .DataSource = dt
            .Refresh()
        End With

    End Sub
    Public Sub _prCargarTabla(Usuario As String, fecha As String)

        Dim datos As DataTable

        If swTipo.Value = True Then
            datos = L_fnListarConteoUsuario(Usuario, fecha)
        Else
            _prValidarResponsable(resp1, resp2, resp3)
            datos = L_fnListarConteoUsuarioMensual(resp1, resp2, resp3)
        End If

        If datos.Rows.Count > 0 Then

            grDatos.BoundMode = Janus.Data.BoundMode.Bound
            grDatos.DataSource = datos
            grDatos.RetrieveStructure()

            With grDatos.RootTable.Columns("ordenacion")
                .Caption = "ORDEN"
                .Width = 70
                .Visible = True
            End With
            With grDatos.RootTable.Columns("codDynasys")
                .Caption = "COD DYNASYS"
                .Width = 100
                .Visible = True
            End With
            With grDatos.RootTable.Columns("codDelta")
                .Caption = "COD DELTA"
                .Width = 100
                .Visible = True
            End With
            With grDatos.RootTable.Columns("codBarra")
                .Caption = "COD BARRAS"
                .Width = 150
                .Visible = True
            End With
            With grDatos.RootTable.Columns("codProv")
                .Caption = "COD PROVEEDOR"
                .Width = 100
                .Visible = True
            End With
            With grDatos.RootTable.Columns("codVenc")
                .Caption = "COD VENC"
                .Width = 90
                .Visible = True
            End With
            With grDatos.RootTable.Columns("dato1")
                .Caption = "COLOR"
                .Width = 90
                .Visible = True
            End With
            With grDatos.RootTable.Columns("prod")
                .Caption = "PRODUCTO"
                .Width = 350
                .Visible = True
            End With
            With grDatos.RootTable.Columns("prov")
                .Caption = "PROVEEDOR"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("icental")
                .Caption = "ISLA CENTRAL"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("imedia")
                .Caption = "ISLA MEDIA"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("ifinal")
                .Caption = "ISLA FINAL"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("refri")
                .Caption = "REFRI"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("rack")
                .Caption = "RACK"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("estan")
                .Caption = "ESTAN"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("paq")
                .Caption = "PAQ"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("canttotal")
                .Caption = "TOTAL CANTIDAD"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("cant1")
                .Caption = "CANTIDAD1"
                .Width = 120
                .Visible = True
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("fecha1")
                .Caption = "FECHA1"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("cant2")
                .Caption = "CANTIDAD2"
                .Width = 120
                .Visible = False
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("fecha2")
                .Caption = "FECHA2"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("cant3")
                .Caption = "CANTIDAD3"
                .Width = 120
                .Visible = False
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("fecha3")
                .Caption = "FECHA3"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("cant4")
                .Caption = "CANTIDAD4"
                .Width = 120
                .Visible = False
                .FormatString = "0.00"
            End With
            With grDatos.RootTable.Columns("fecha4")
                .Caption = "FECHA4"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("responsable")
                .Caption = "RESPONSABLE"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("lado")
                .Caption = "LADO"
                .Width = 120
                .Visible = True
            End With
            With grDatos.RootTable.Columns("num")
                .Visible = False
            End With

            'Habilitar Filtradores
            With grDatos
                .GroupByBoxVisible = False
                '.FilterRowFormatStyle.BackColor = Color.Blue
                .DefaultFilterRowComparison = FilterConditionOperator.Contains
                '.FilterMode = FilterMode.Automatic
                .FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges
                .FilterMode = FilterMode.Automatic
                'Diseño de la tabla
                .VisualStyle = VisualStyle.Office2007
                .SelectionMode = SelectionMode.SingleSelection
                .AlternatingColors = True

                .RecordNavigator = True
                .RecordNavigatorText = "Datos"
            End With

        Else
            grDatos.ClearStructure()
            ToastNotification.Show(Me, "No existe datos de la fecha elegida para: ".ToUpper & L_Usuario,
                           My.Resources.WARNING, 5000, eToastGlowColor.Green, eToastPosition.TopCenter)
        End If
    End Sub

    Public Sub _prValidarResponsable(ByRef resp1 As String, ByRef resp2 As String, ByRef resp3 As String)
        If cbDia.Text = "PRIMER DIA" Then
            resp1 = L_Usuario + " LUN"
            resp2 = L_Usuario + " MAR"
            resp3 = L_Usuario + " MIE"
        Else cbDia.Text = "SEGUNDO DIA"
            resp1 = L_Usuario + " JUE"
            resp2 = L_Usuario + " VIE"
            resp3 = L_Usuario + " SAB"
        End If
    End Sub
    Private Sub _prInhabiliitar()

        btnModificar.Enabled = True
        btnGrabar.Enabled = False
        '_prCargarTabla(True)

    End Sub
    Private Sub _prhabilitar()
        btnGrabar.Enabled = True
    End Sub

    Public Function _fnAccesible()
        Return btnGrabar.Enabled = True
    End Function

    Public Function _fnSiguienteNumero(num As Integer)
        Return num + 1
    End Function


    Public Function P_ExportarExcel(_ruta As String, nombre As String) As Boolean
        Dim _ubicacion As String
        'Dim _directorio As New FolderBrowserDialog

        If (1 = 1) Then 'If(_directorio.ShowDialog = Windows.Forms.DialogResult.OK) Then
            '_ubicacion = _directorio.SelectedPath
            _ubicacion = _ruta
            Try
                grDatos.HeaderFormatStyle.IsReadOnly()
                Dim _stream As Stream
                Dim _escritor As StreamWriter
                Dim _fila As Integer = grDatos.GetRows.Length
                Dim _columna As Integer = grDatos.RootTable.Columns.Count
                Dim _archivo As String = _ubicacion & "\ListaConteo_" & nombre & "_" & Now.Date.Day &
                    "." & Now.Date.Month & "." & Now.Date.Year & "_" & Now.Hour & "." & Now.Minute & "." & Now.Second & ".csv"
                '"." & Now.Date.Month & "." & Now.Date.Year & "_" & Now.Hour & "." & Now.Minute & "." & Now.Second & ".csv"
                Dim _linea As String = ""
                Dim _filadata = 0, columndata As Int32 = 0
                File.Delete(_archivo)
                _stream = File.OpenWrite(_archivo)
                _escritor = New StreamWriter(_stream, System.Text.Encoding.UTF8)

                For Each _col As GridEXColumn In grDatos.RootTable.Columns
                    If (_col.Visible) Then
                        _linea = _linea & _col.Caption & ";"
                    End If
                Next
                _linea = Mid(CStr(_linea), 1, _linea.Length - 1)
                _escritor.WriteLine(_linea)
                _linea = Nothing

                For Each _fil As GridEXRow In grDatos.GetRows
                    For Each _col As GridEXColumn In grDatos.RootTable.Columns
                        If (_col.Visible) Then
                            Dim data As String = CStr(_fil.Cells(_col.Key).Value)
                            data = data.Replace(";", ",")
                            _linea = _linea & data & ";"
                        End If
                    Next
                    _linea = Mid(CStr(_linea), 1, _linea.Length - 1)
                    _escritor.WriteLine(_linea)
                    _linea = Nothing

                Next
                _escritor.Close()

                Try
                    Dim ef = New Efecto
                    ef._archivo = _archivo

                    ef.tipo = 1
                    ef.Context = "Su archivo ha sido Guardado en la ruta: " + _archivo + vbLf + "DESEA ABRIR EL ARCHIVO?"
                    ef.Header = "PREGUNTA"
                    ef.ShowDialog()
                    Dim bandera As Boolean = False
                    bandera = ef.band
                    If (bandera = True) Then
                        Process.Start(_archivo)
                    End If

                    Return True
                Catch ex As Exception
                    MsgBox(ex.Message)
                    Return False
                End Try
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try
        End If
        Return False
    End Function
    Private Sub _prCrearCarpetaReportes()

        Dim rutaDestino As String = RutaGlobal + "\Reporte\Reporte Precios\"

        If System.IO.Directory.Exists(RutaGlobal + "\Reporte\Reporte Precios\") = False Then
            If System.IO.Directory.Exists(RutaGlobal + "\Reporte") = False Then
                System.IO.Directory.CreateDirectory(RutaGlobal + "\Reporte")
                If System.IO.Directory.Exists(RutaGlobal + "\Reporte\Reporte Precios") = False Then
                    System.IO.Directory.CreateDirectory(RutaGlobal + "\Reporte\Reporte Precios")
                End If
            Else
                If System.IO.Directory.Exists(RutaGlobal + "\Reporte\Reporte Precios") = False Then
                    System.IO.Directory.CreateDirectory(RutaGlobal + "\Reporte\Reporte Precios")

                End If
            End If
        End If
    End Sub

    Private Sub Buscador()
        Try
            Dim dt As DataTable
            dt = L_fnMostrarUsuariosConteo()

            Dim listEstCeldas As New List(Of Modelo.Celda)
            listEstCeldas.Add(New Modelo.Celda("yduser", True, "RESPONSABLE", 250))

            Dim ef = New Efecto
            ef.tipo = 3
            ef.dt = dt
            ef.SeleclCol = 1
            ef.listEstCeldas = listEstCeldas
            ef.alto = 370
            ef.ancho = 200
            ef.Context = "Seleccione Responsable".ToUpper
            ef.SeleclCol = 1
            ef.ShowDialog()
            Dim bandera As Boolean = False
            bandera = ef.band
            If (bandera = True) Then
                Dim Row As Janus.Windows.GridEX.GridEXRow = ef.Row
                If (IsNothing(Row)) Then
                    tbUsuario.Focus()
                    Return
                End If

                tbUsuario.Text = Row.Cells("yduser").Value
                ''_prCargarTabla(tbUsuario.Text, tbFechaInv.Value.ToString("dd/MM/yyyy"))

            End If

        Catch ex As Exception
            MostrarMensajeError(ex.Message)
        End Try
    End Sub
    Private Sub MP_ImportarExcel()
        Try
            Dim folder As String = ""
            Dim doc As String = "Hoja1"
            Dim openfile1 As OpenFileDialog = New OpenFileDialog()

            'Dim xlw As Excel.Workbook
            'Dim xlsheet As Excel.Worksheets
            'Dim xl As New Excel.Application

            If openfile1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                folder = openfile1.FileName

                'doc = Mid(openfile1.SafeFileName, 1, 31)
                'xlw = xl.Workbooks.Open("f:\Documentos\Excel\JSanchez06-11-23.xls")
                'xlsheet = xlw.worksheet(1)
                ''doc = xlsheet.ToString
                'xlsheet.Name = "hoja1"
                'xlw.Save()
            End If

            If True Then
                Dim pathconn As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & folder & ";Extended Properties='Excel 12.0 Xml;HDR=Yes'"
                'Dim pathconn As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & folder & ";"
                'Dim pathconn As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & folder & ";Extended Properties=""Excel 8.0;HDR=YES;"""

                Dim con As OleDbConnection = New OleDbConnection(pathconn)
                Dim MyDataAdapter As OleDbDataAdapter = New OleDbDataAdapter("Select * from [" & doc & "$]", con)
                con.Open()

                MyDataAdapter.Fill(InventarioImport)
                con.Close()

                'Dim dt = InventarioImport.Copy
                'Dim fecha = dt.Rows(0).Item("Fecha1")

            End If

        Catch ex As Exception
            MostrarMensajeError(ex.Message)
        End Try
    End Sub

    Private Sub MP_PasarDatos()
        Try
            Dim TablaProductos As DataTable
            If InventarioImport.Rows.Count > 0 Then

                If InventarioImport.Columns.Count = 24 Then

                    If swTipo.Value = True Then
                        Dim resp = InventarioImport.Rows(0).Item("RESPONSABLE")
                        TablaProductos = L_fnMostrarProductosXresponsable(resp)
                    Else
                        _prValidarResponsable(resp1, resp2, resp3)
                        TablaProductos = L_fnListarConteoUsuarioMensual(resp1, resp2, resp3)
                    End If



                    '''Validación para comprobar que no existan dos o mas filas con el mismo codigo
                    'For k = 0 To InventarioImport.Rows.Count - 1
                    '    Dim aux = Tablaaux.Select("Codigo=" + InventarioImport.Rows(k).Item("Codigo").ToString)
                    '    If aux.Length > 1 Then
                    '        ToastNotification.Show(Me, "No se puede realizar la importación porque el codigo:  ".ToUpper & InventarioImport.Rows(k).Item("Codigo").ToString & " existe  ".ToUpper & aux.Length.ToString & " veces en la lista".ToUpper,
                    '                               My.Resources.WARNING, 5000, eToastGlowColor.Green, eToastPosition.BottomCenter)
                    '        Exit Sub
                    '    End If
                    'Next

                    If InventarioImport.Rows.Count = TablaProductos.Rows.Count Then

                        ''Validación para comprobar todos los campos de cantidades menos  el campo Total Cantidad
                        For i = 0 To InventarioImport.Rows.Count - 1
                            'Dim aux = IIf(InventarioImport.Rows(i).Item("ISLA CENTRAL").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("ISLA CENTRAL"))
                            'Tablaaux.Select("Codigo=" + InventarioImport.Rows(i).Item("Codigo").ToString)
                            If IsDBNull(InventarioImport.Rows(i).Item("ISLA CENTRAL")) Or (IIf(InventarioImport.Rows(i).Item("ISLA CENTRAL").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("ISLA CENTRAL")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("ISLA MEDIA")) Or (IIf(InventarioImport.Rows(i).Item("ISLA MEDIA").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("ISLA MEDIA")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("ISLA FINAL")) Or (IIf(InventarioImport.Rows(i).Item("ISLA FINAL").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("ISLA FINAL")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("REFRI")) Or (IIf(InventarioImport.Rows(i).Item("REFRI").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("REFRI")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("RACK")) Or (IIf(InventarioImport.Rows(i).Item("RACK").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("RACK")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("ESTAN")) Or (IIf(InventarioImport.Rows(i).Item("ESTAN").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("ESTAN")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("PAQ")) Or (IIf(InventarioImport.Rows(i).Item("PAQ").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("PAQ")) < 0) Or
                               IsDBNull(InventarioImport.Rows(i).Item("CANTIDAD1")) Or (IIf(InventarioImport.Rows(i).Item("CANTIDAD1").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("CANTIDAD1")) < 0) Then
                                ' Or IsDBNull(InventarioImport.Rows(i).Item("CANTIDAD2")) Or (IIf(InventarioImport.Rows(i).Item("CANTIDAD2").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("CANTIDAD2")) < 0) Or
                                'IsDBNull(InventarioImport.Rows(i).Item("CANTIDAD3")) Or (IIf(InventarioImport.Rows(i).Item("CANTIDAD3").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("CANTIDAD3")) < 0) Or
                                'IsDBNull(InventarioImport.Rows(i).Item("CANTIDAD4")) Or (IIf(InventarioImport.Rows(i).Item("CANTIDAD4").ToString = String.Empty, 0, InventarioImport.Rows(i).Item("CANTIDAD4")) < 0) Then
                                ToastNotification.Show(Me, "No se puede realizar la importación porque el codigo Dynasys: ".ToUpper & InventarioImport.Rows(i).Item("COD DYNASYS") & " tiene una de las cantidades con valor negativo, vacío o con letra, corrija por favor".ToUpper,
                                                       My.Resources.WARNING, 7500, eToastGlowColor.Green, eToastPosition.BottomCenter)
                                Exit Sub
                            End If
                        Next

                        ''Validación para comprobar fechas de vencimiento
                        For k = 0 To InventarioImport.Rows.Count - 1

                            If IsDBNull(InventarioImport.Rows(k).Item("FECHA1")) Or IsDBNull(InventarioImport.Rows(k).Item("FECHA2")) Or
                                IsDBNull(InventarioImport.Rows(k).Item("FECHA3")) Or IsDBNull(InventarioImport.Rows(k).Item("FECHA4")) Then
                                ToastNotification.Show(Me, "No se puede realizar la importación porque el codigo Dynasys: ".ToUpper & InventarioImport.Rows(k).Item("COD DYNASYS") &
                                " tiene una de las fechas de vencimimiento vacío o con un formato incorrecto, el formato es (dd/MM/aaaa) , corrija por favor".ToUpper,
                                                       My.Resources.WARNING, 8500, eToastGlowColor.Green, eToastPosition.BottomCenter)
                                Exit Sub
                            End If
                        Next

                        _prCargarTablaImport(InventarioImport)
                        btnGrabarImp.Visible = True

                    Else
                        ToastNotification.Show(Me, "No se puede realizar la importación porque la Lista tiene que tener ".ToUpper & TablaProductos.Rows.Count & " registros".ToUpper,
                                               My.Resources.WARNING, 5000, eToastGlowColor.Green, eToastPosition.TopCenter)
                        Exit Sub
                    End If

                Else
                    InventarioImport.Reset()
                    ToastNotification.Show(Me, "No puede importar porque el excel tiene que tener 24 columnas, usted modificó el excel, corrija por favor".ToUpper,
                                         My.Resources.WARNING, 7000, eToastGlowColor.Green, eToastPosition.TopCenter)
                End If
            Else

                ToastNotification.Show(Me, "No se logró importar el excel".ToUpper,
                                     My.Resources.WARNING, 2700, eToastGlowColor.Green, eToastPosition.TopCenter)
            End If

        Catch ex As Exception
            MostrarMensajeError(ex.Message)
        End Try
    End Sub

    Public Sub _prCargarTablaImport(dtImport As DataTable) ''Bandera = true si es que haiq cargar denuevo la tabla de Precio Bandera =false si solo cargar datos al Janus con el precio antepuesto

        grDatos.BoundMode = Janus.Data.BoundMode.Bound
        grDatos.DataSource = dtImport
        grDatos.RetrieveStructure()

        With grDatos.RootTable.Columns("ORDEN")
            .Caption = "ORDEN"
            .Width = 90
            .Visible = True
        End With
        With grDatos.RootTable.Columns("COD DYNASYS")
            .Caption = "COD DYNASYS"
            .Width = 100
            .Visible = True
        End With
        With grDatos.RootTable.Columns("COD DELTA")
            .Caption = "COD DELTA"
            .Width = 100
            .Visible = True
        End With
        With grDatos.RootTable.Columns("COD BARRAS")
            .Caption = "COD BARRAS"
            .Width = 150
            .Visible = True
        End With
        With grDatos.RootTable.Columns("COD PROVEEDOR")
            .Caption = "COD PROVEEDOR"
            .Width = 120
            .Visible = True
        End With
        With grDatos.RootTable.Columns("PRODUCTO")
            .Caption = "PRODUCTO"
            .Width = 350
            .Visible = True
        End With

        'Habilitar Filtradores
        With grDatos
            .GroupByBoxVisible = False
            '.FilterRowFormatStyle.BackColor = Color.Blue
            .DefaultFilterRowComparison = FilterConditionOperator.Contains
            '.FilterMode = FilterMode.Automatic
            .FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges
            .FilterMode = FilterMode.Automatic
            'Diseño de la tabla
            .VisualStyle = VisualStyle.Office2007
            .SelectionMode = SelectionMode.SingleSelection
            .AlternatingColors = True

            .RecordNavigator = True
            .RecordNavigatorText = "Productos"
        End With

    End Sub
    Private Sub MostrarMensajeError(mensaje As String)
        ToastNotification.Show(Me,
                               mensaje.ToUpper,
                               My.Resources.WARNING,
                               5500,
                               eToastGlowColor.Red,
                               eToastPosition.TopCenter)
    End Sub


#End Region


#Region "Métodos Formulario"
    Private Sub F0_Precios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _IniciarTodo()
        _prInhabiliitar()
    End Sub
    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        _prhabilitar()
        btnModificar.Enabled = False
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        If (_fnAccesible()) Then
            _prInhabiliitar()
        Else
            _modulo.Select()
            Me.Close()
        End If
    End Sub

#End Region


    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        If grDatos.RowCount > 0 Then
            _prCrearCarpetaReportes()
            Dim img As Bitmap = New Bitmap(My.Resources.checked, 50, 50)
            If (P_ExportarExcel(RutaGlobal + "\Reporte\Reporte Productos", tbUsuario.Text)) Then
                L_fnExcelConteoFisico(gs_VersionSistema, gs_IPMaquina, gs_UsuMaquina)
                ToastNotification.Show(Me, "EXPORTACIÓN DE LISTA DE PRODUCTOS EXITOSA..!!!",
                                       img, 2000,
                                       eToastGlowColor.Green,
                                       eToastPosition.BottomCenter)
            Else
                ToastNotification.Show(Me, "FALLO AL EXPORTACIÓN DE LISTA DE PRODUCTOS..!!!",
                                       My.Resources.WARNING, 2000,
                                       eToastGlowColor.Red,
                                       eToastPosition.BottomLeft)
            End If
        Else
            ToastNotification.Show(Me, "NO EXISTE DATOS PARA EXPORTAR",
                       My.Resources.WARNING, 2000,
                       eToastGlowColor.Red,
                       eToastPosition.TopCenter)
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        _Inter = _Inter + 1
        If _Inter = 1 Then
            Me.WindowState = FormWindowState.Normal
        Else
            Me.Opacity = 100
            Timer1.Enabled = False
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Buscador()
    End Sub

    Private Sub btnImportar_Click(sender As Object, e As EventArgs) Handles btnImportar.Click
        If swTipo.Value = False Then
            If cbDia.Text = String.Empty Then
                ToastNotification.Show(Me, "PRIMERO DEBE SELECCIONAR DIA",
                       My.Resources.WARNING, 2000,
                       eToastGlowColor.Red,
                       eToastPosition.TopCenter)
                Exit Sub
            End If

        End If

        InventarioImport.Reset()
        InventarioImport.Clear()
        MP_ImportarExcel()
        MP_PasarDatos()
    End Sub

    Private Sub btnGrabarImp_Click(sender As Object, e As EventArgs) Handles btnGrabarImp.Click
        If InventarioImport.Rows.Count > 0 Then

            Dim respons As String = InventarioImport.Rows(0).Item("RESPONSABLE").ToString
            Dim fecha As Date = Now.Date.ToString("dd/MM/yyyy")
            Dim dtVerificar = L_fnVerificarGrabadoConteo(respons, fecha)
            If dtVerificar.Rows.Count > 0 Then
                ToastNotification.Show(Me, "YA EXISTE EL CONTEO DE HOY, NO PUEDE GRABAR 2 VECES!!!",
              My.Resources.WARNING, 4000,
              eToastGlowColor.Red,
              eToastPosition.BottomCenter)
                btnGrabarImp.Visible = False
                grDatos.ClearStructure()
                Exit Sub
            Else
                Dim importar As Boolean = L_fnImportarInventarioFisico(InventarioImport, gs_VersionSistema, gs_IPMaquina, gs_UsuMaquina)
                If importar Then

                    ToastNotification.Show(Me, "IMPORTACIÓN DEL INVENTARIO FÍSICO EXITOSA!!! ",
                              My.Resources.OK, 5000,
                              eToastGlowColor.Green,
                              eToastPosition.BottomCenter)
                    btnGrabarImp.Visible = False
                    grDatos.ClearStructure()
                Else
                    ToastNotification.Show(Me, "FALLÓ LA IMPORTACIÓN DEL INVENTARIO FÍSICO!!!",
                              My.Resources.WARNING, 4000,
                              eToastGlowColor.Red,
                              eToastPosition.BottomCenter)
                End If
            End If

        Else
            ToastNotification.Show(Me, "NO PUEDE GRABAR SI NO HAY DATOS EN LA GRILLA!!!",
                             My.Resources.WARNING, 4000,
                             eToastGlowColor.Red,
                             eToastPosition.TopCenter)
        End If

    End Sub

    Private Sub grDatos_EditingCell(sender As Object, e As EditingCellEventArgs) Handles grDatos.EditingCell
        e.Cancel = True
    End Sub



    Private Sub swTipo_ValueChanged(sender As Object, e As EventArgs) Handles swTipo.ValueChanged
        ValidarControl()
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click

        If swTipo.Value = True Then
            If tbUsuario.Text = String.Empty Then
                ToastNotification.Show(Me, "DEBE SELECCIONAR EL RESPONSABLE!!!",
                             My.Resources.WARNING, 3000,
                             eToastGlowColor.Red,
                             eToastPosition.TopCenter)
                Exit Sub
            End If
        Else
            If cbDia.Value = String.Empty Then
                ToastNotification.Show(Me, "DEBE SELECCIONAR EL DIA!!!",
                             My.Resources.WARNING, 3000,
                             eToastGlowColor.Red,
                             eToastPosition.TopCenter)
                Exit Sub
            End If
        End If
        _prCargarTabla(tbUsuario.Text, tbFechaInv.Value.ToString("dd/MM/yyyy"))
    End Sub

    Private Sub ValidarControl()
        If swTipo.Value = False Then
            lbUsu.Visible = False
            tbUsuario.Visible = False
            btnSearch.Visible = False
            lbCtrlEnter.Visible = False

            lbDia.Visible = True
            cbDia.Visible = True
        Else
            lbUsu.Visible = True
            tbUsuario.Visible = True
            btnSearch.Visible = True
            lbCtrlEnter.Visible = True

            lbDia.Visible = False
            cbDia.Visible = False
        End If
    End Sub

    Private Sub cbDia_ValueChanged(sender As Object, e As EventArgs) Handles cbDia.ValueChanged
        '' _prCargarTabla(tbUsuario.Text, tbFechaInv.Value.ToString("dd/MM/yyyy"))
    End Sub
End Class
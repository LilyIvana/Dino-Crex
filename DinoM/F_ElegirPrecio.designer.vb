
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class F_ElegirPrecio
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ReflectionLabel1 = New DevComponents.DotNetBar.Controls.ReflectionLabel()
        Me.btnPrecioA = New DevComponents.DotNetBar.ButtonX()
        Me.MEP = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.MHighlighterFocus = New DevComponents.DotNetBar.Validator.Highlighter()
        Me.MFlyoutUsuario = New DevComponents.DotNetBar.Controls.Flyout(Me.components)
        Me.btnDescuento = New DevComponents.DotNetBar.ButtonX()
        Me.Panel1.SuspendLayout()
        CType(Me.MEP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DarkCyan
        Me.Panel1.Controls.Add(Me.ReflectionLabel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(20, 5, 0, 5)
        Me.Panel1.Size = New System.Drawing.Size(370, 48)
        Me.Panel1.TabIndex = 157
        '
        'ReflectionLabel1
        '
        '
        '
        '
        Me.ReflectionLabel1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ReflectionLabel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.ReflectionLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReflectionLabel1.ForeColor = System.Drawing.Color.White
        Me.ReflectionLabel1.Location = New System.Drawing.Point(20, 5)
        Me.ReflectionLabel1.Name = "ReflectionLabel1"
        Me.ReflectionLabel1.ReflectionEnabled = False
        Me.ReflectionLabel1.Size = New System.Drawing.Size(242, 38)
        Me.ReflectionLabel1.TabIndex = 0
        Me.ReflectionLabel1.Text = "<b><font size=""10""><font color=""#313b42"">GENERAR PROFORMA CON:</font></font></b>"
        '
        'btnPrecioA
        '
        Me.btnPrecioA.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnPrecioA.BackColor = System.Drawing.Color.Transparent
        Me.btnPrecioA.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground
        Me.btnPrecioA.FadeEffect = False
        Me.btnPrecioA.FocusCuesEnabled = False
        Me.btnPrecioA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrecioA.Image = Global.DinoM.My.Resources.Resources.precio
        Me.btnPrecioA.ImageFixedSize = New System.Drawing.Size(30, 30)
        Me.btnPrecioA.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right
        Me.btnPrecioA.Location = New System.Drawing.Point(206, 81)
        Me.btnPrecioA.Name = "btnPrecioA"
        Me.btnPrecioA.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.btnPrecioA.Shape = New DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2)
        Me.btnPrecioA.Size = New System.Drawing.Size(134, 51)
        Me.btnPrecioA.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnPrecioA.TabIndex = 4
        Me.btnPrecioA.Text = "PRECIO A"
        Me.btnPrecioA.TextColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(66, Byte), Integer))
        '
        'MEP
        '
        Me.MEP.ContainerControl = Me
        '
        'MHighlighterFocus
        '
        Me.MHighlighterFocus.ContainerControl = Me
        '
        'MFlyoutUsuario
        '
        Me.MFlyoutUsuario.DropShadow = False
        Me.MFlyoutUsuario.Parent = Me
        '
        'btnDescuento
        '
        Me.btnDescuento.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnDescuento.BackColor = System.Drawing.Color.Transparent
        Me.btnDescuento.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground
        Me.btnDescuento.FadeEffect = False
        Me.btnDescuento.FocusCuesEnabled = False
        Me.btnDescuento.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDescuento.Image = Global.DinoM.My.Resources.Resources.descuentos__1_
        Me.btnDescuento.ImageFixedSize = New System.Drawing.Size(30, 30)
        Me.btnDescuento.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right
        Me.btnDescuento.Location = New System.Drawing.Point(40, 81)
        Me.btnDescuento.Name = "btnDescuento"
        Me.btnDescuento.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.btnDescuento.Shape = New DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2)
        Me.btnDescuento.Size = New System.Drawing.Size(134, 51)
        Me.btnDescuento.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnDescuento.TabIndex = 164
        Me.btnDescuento.Text = "DESCUENTO"
        Me.btnDescuento.TextColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(66, Byte), Integer))
        '
        'F_ElegirPrecio
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.DarkOrange
        Me.ClientSize = New System.Drawing.Size(370, 178)
        Me.Controls.Add(Me.btnDescuento)
        Me.Controls.Add(Me.btnPrecioA)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "F_ElegirPrecio"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PROFORMA CON"
        Me.Panel1.ResumeLayout(False)
        CType(Me.MEP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ReflectionLabel1 As DevComponents.DotNetBar.Controls.ReflectionLabel
    Friend WithEvents btnPrecioA As DevComponents.DotNetBar.ButtonX
    Friend WithEvents MEP As System.Windows.Forms.ErrorProvider
    Friend WithEvents MHighlighterFocus As DevComponents.DotNetBar.Validator.Highlighter
    Friend WithEvents MFlyoutUsuario As DevComponents.DotNetBar.Controls.Flyout
    Friend WithEvents btnDescuento As DevComponents.DotNetBar.ButtonX
End Class

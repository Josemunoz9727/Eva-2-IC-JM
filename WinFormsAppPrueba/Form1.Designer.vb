<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtRUT = New TextBox()
        txtNombre = New TextBox()
        txtApellido = New TextBox()
        txtObservacion = New TextBox()
        txtCiudad = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        cboComuna = New ComboBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        rbtnMasculino = New RadioButton()
        rbtnFemenino = New RadioButton()
        rbtnNoEspecifica = New RadioButton()
        Label8 = New Label()
        Button1 = New Button()
        btnBuscar = New Button()
        btnActualizar = New Button()
        btnEliminar = New Button()
        SuspendLayout()
        ' 
        ' txtRUT
        ' 
        txtRUT.Location = New Point(114, 12)
        txtRUT.Name = "txtRUT"
        txtRUT.Size = New Size(125, 27)
        txtRUT.TabIndex = 0
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(114, 45)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(274, 27)
        txtNombre.TabIndex = 1
        ' 
        ' txtApellido
        ' 
        txtApellido.Location = New Point(114, 78)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(274, 27)
        txtApellido.TabIndex = 2
        ' 
        ' txtObservacion
        ' 
        txtObservacion.Location = New Point(114, 295)
        txtObservacion.Name = "txtObservacion"
        txtObservacion.Size = New Size(274, 27)
        txtObservacion.TabIndex = 4
        ' 
        ' txtCiudad
        ' 
        txtCiudad.Location = New Point(114, 253)
        txtCiudad.Name = "txtCiudad"
        txtCiudad.Size = New Size(274, 27)
        txtCiudad.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(9, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(31, 20)
        Label1.TabIndex = 6
        Label1.Text = "Rut"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(9, 48)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 20)
        Label2.TabIndex = 7
        Label2.Text = "Nombres"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(7, 81)
        Label3.Name = "Label3"
        Label3.Size = New Size(72, 20)
        Label3.TabIndex = 8
        Label3.Text = "Apellidos"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(245, 15)
        Label4.Name = "Label4"
        Label4.Size = New Size(143, 20)
        Label4.TabIndex = 9
        Label4.Text = "Ejemplo: 123456789"
        ' 
        ' cboComuna
        ' 
        cboComuna.FormattingEnabled = True
        cboComuna.Location = New Point(114, 208)
        cboComuna.Name = "cboComuna"
        cboComuna.Size = New Size(274, 28)
        cboComuna.TabIndex = 10
        cboComuna.Text = "(Seleccione una comuna)"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(9, 211)
        Label5.Name = "Label5"
        Label5.Size = New Size(64, 20)
        Label5.TabIndex = 11
        Label5.Text = "Comuna"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(7, 256)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 20)
        Label6.TabIndex = 12
        Label6.Text = "Cuidad"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(9, 298)
        Label7.Name = "Label7"
        Label7.Size = New Size(91, 20)
        Label7.TabIndex = 13
        Label7.Text = "Observacion"
        ' 
        ' rbtnMasculino
        ' 
        rbtnMasculino.AutoSize = True
        rbtnMasculino.Location = New Point(9, 165)
        rbtnMasculino.Name = "rbtnMasculino"
        rbtnMasculino.Size = New Size(97, 24)
        rbtnMasculino.TabIndex = 14
        rbtnMasculino.TabStop = True
        rbtnMasculino.Text = "Masculino"
        rbtnMasculino.UseVisualStyleBackColor = True
        ' 
        ' rbtnFemenino
        ' 
        rbtnFemenino.AutoSize = True
        rbtnFemenino.Location = New Point(144, 165)
        rbtnFemenino.Name = "rbtnFemenino"
        rbtnFemenino.Size = New Size(95, 24)
        rbtnFemenino.TabIndex = 15
        rbtnFemenino.TabStop = True
        rbtnFemenino.Text = "Femenino"
        rbtnFemenino.UseVisualStyleBackColor = True
        ' 
        ' rbtnNoEspecifica
        ' 
        rbtnNoEspecifica.AutoSize = True
        rbtnNoEspecifica.Location = New Point(268, 165)
        rbtnNoEspecifica.Name = "rbtnNoEspecifica"
        rbtnNoEspecifica.Size = New Size(120, 24)
        rbtnNoEspecifica.TabIndex = 16
        rbtnNoEspecifica.TabStop = True
        rbtnNoEspecifica.Text = "No especifica"
        rbtnNoEspecifica.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(9, 132)
        Label8.Name = "Label8"
        Label8.Size = New Size(44, 20)
        Label8.TabIndex = 17
        Label8.Text = "Sexo:"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(12, 331)
        Button1.Name = "Button1"
        Button1.Size = New Size(156, 29)
        Button1.TabIndex = 18
        Button1.Text = "Guardar en MySql"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' btnBuscar
        ' 
        btnBuscar.Location = New Point(232, 331)
        btnBuscar.Name = "btnBuscar"
        btnBuscar.Size = New Size(156, 29)
        btnBuscar.TabIndex = 20
        btnBuscar.Text = "Buscar Personas"
        btnBuscar.UseVisualStyleBackColor = True
        ' 
        ' btnActualizar
        ' 
        btnActualizar.Location = New Point(12, 375)
        btnActualizar.Name = "btnActualizar"
        btnActualizar.Size = New Size(156, 29)
        btnActualizar.TabIndex = 21
        btnActualizar.Text = "Actualizar en MySql"
        btnActualizar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(232, 375)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(156, 29)
        btnEliminar.TabIndex = 22
        btnEliminar.Text = "Eliminar en MySql"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(404, 432)
        Controls.Add(btnEliminar)
        Controls.Add(btnActualizar)
        Controls.Add(btnBuscar)
        Controls.Add(Button1)
        Controls.Add(Label8)
        Controls.Add(rbtnNoEspecifica)
        Controls.Add(rbtnFemenino)
        Controls.Add(rbtnMasculino)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(cboComuna)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtCiudad)
        Controls.Add(txtObservacion)
        Controls.Add(txtApellido)
        Controls.Add(txtNombre)
        Controls.Add(txtRUT)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtRUT As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtObservacion As TextBox
    Friend WithEvents txtCiudad As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cboComuna As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents rbtnMasculino As RadioButton
    Friend WithEvents rbtnFemenino As RadioButton
    Friend WithEvents rbtnNoEspecifica As RadioButton
    Friend WithEvents Label8 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents dgvPersonas As DataGridView
    Friend WithEvents btnBuscar As Button
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnEliminar As Button

End Class

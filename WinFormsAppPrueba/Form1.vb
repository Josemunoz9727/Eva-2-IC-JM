Imports MySql.Data.MySqlClient

Public Class Form1

    ' Cadena de conexión para MySQL
    Dim connectionString As String = "Server=localhost;Database=RegistroPersonas;User ID=root;Password=Nachop1234**;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim sql As String = "SELECT NombreComuna FROM Comunas ORDER BY NombreComuna"
                Dim cmd As New MySqlCommand(sql, conn)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    cboComuna.Items.Add(reader("NombreComuna").ToString())
                End While

            Catch ex As Exception
                MessageBox.Show("Error al cargar comunas: " & ex.Message)
            End Try
        End Using
    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim rut As String = txtRUT.Text
        Dim nombre As String = txtNombre.Text
        Dim apellido As String = txtApellido.Text
        Dim sexo As String

        ' Validar la selección del sexo
        If rbtnMasculino.Checked Then
            sexo = "Masculino"
        ElseIf rbtnFemenino.Checked Then
            sexo = "Femenino"
        ElseIf rbtnNoEspecifica.Checked Then
            sexo = "No especifica"
        Else
            MessageBox.Show("Por favor, seleccione el sexo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Obtener otros campos
        Dim comuna As String = cboComuna.SelectedItem?.ToString()
        Dim ciudad As String = txtCiudad.Text
        Dim observacion As String = txtObservacion.Text

        ' Validar campos obligatorios
        If String.IsNullOrWhiteSpace(rut) Or String.IsNullOrWhiteSpace(nombre) Or String.IsNullOrWhiteSpace(apellido) Or String.IsNullOrWhiteSpace(comuna) Then
            MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Guardar los datos en la base de datos
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()

                Dim sql As String = "INSERT INTO Personas (RUT, Nombre, Apellido, Sexo, Comuna, Ciudad, Observacion) " &
"VALUES (@rut, @nombre, @apellido, @sexo, @comuna, @ciudad, @observacion)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@rut", rut)
                    cmd.Parameters.AddWithValue("@nombre", nombre)
                    cmd.Parameters.AddWithValue("@apellido", apellido)
                    cmd.Parameters.AddWithValue("@sexo", sexo)
                    cmd.Parameters.AddWithValue("@comuna", comuna)
                    cmd.Parameters.AddWithValue("@ciudad", ciudad)
                    cmd.Parameters.AddWithValue("@observacion", observacion)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Datos guardados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Limpiar el formulario después de guardar
                    LimpiarFormulario()

                End Using

            Catch ex As Exception
                MessageBox.Show("Error al guardar los datos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Método para limpiar el formulario
    Private Sub LimpiarFormulario()
        txtRUT.Clear()
        txtNombre.Clear()
        txtApellido.Clear()
        txtCiudad.Clear()
        txtObservacion.Clear()
        rbtnMasculino.Checked = False
        rbtnFemenino.Checked = False
        rbtnNoEspecifica.Checked = False
        cboComuna.SelectedIndex = -1
        txtRUT.Focus()
    End Sub


    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Dim rut As String = txtRUT.Text

        If String.IsNullOrWhiteSpace(rut) Then
            MessageBox.Show("Ingrese un RUT para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()

                Dim sql As String = "SELECT * FROM Personas WHERE RUT = @rut"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@rut", rut)

                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then
                        txtNombre.Text = reader("Nombre").ToString()
                        txtApellido.Text = reader("Apellido").ToString()
                        txtCiudad.Text = reader("Ciudad").ToString()
                        txtObservacion.Text = reader("Observacion").ToString()
                        cboComuna.SelectedItem = reader("Comuna").ToString()

                        Dim sexo As String = reader("Sexo").ToString()
                        If sexo = "Masculino" Then
                            rbtnMasculino.Checked = True
                        ElseIf sexo = "Femenino" Then
                            rbtnFemenino.Checked = True
                        Else
                            rbtnNoEspecifica.Checked = True
                        End If
                    Else
                        MessageBox.Show("El RUT ingresado no existe en la base de datos.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        LimpiarFormulario()
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Error al buscar: " & ex.Message)
            End Try
        End Using
    End Sub


    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim sql = "UPDATE Personas SET Nombre=@nombre, Apellido=@apellido, Sexo=@sexo, Comuna=@comuna, Ciudad=@ciudad, Observacion=@observacion WHERE RUT=@rut"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@rut", txtRUT.Text)
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text)
                    cmd.Parameters.AddWithValue("@apellido", txtApellido.Text)
                    cmd.Parameters.AddWithValue("@sexo", If(rbtnMasculino.Checked, "Masculino", If(rbtnFemenino.Checked, "Femenino", "No especifica")))
                    cmd.Parameters.AddWithValue("@comuna", cboComuna.SelectedItem?.ToString)
                    cmd.Parameters.AddWithValue("@ciudad", txtCiudad.Text)
                    cmd.Parameters.AddWithValue("@observacion", txtObservacion.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Registro actualizado correctamente.")
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al actualizar: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtRUT.Text) Then
            MessageBox.Show("Ingrese el RUT del registro a eliminar.")
            Return
        End If

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim sql As String = "DELETE FROM Personas WHERE RUT=@rut"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@rut", txtRUT.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Registro eliminado correctamente.")
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al eliminar: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub txtRUT_TextChanged(sender As Object, e As EventArgs) Handles txtRUT.TextChanged

    End Sub
End Class
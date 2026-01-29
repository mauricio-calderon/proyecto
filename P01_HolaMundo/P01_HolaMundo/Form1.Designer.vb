<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Etiqueta = New System.Windows.Forms.Label()
        Me.Boton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Etiqueta
        '
        Me.Etiqueta.AutoSize = True
        Me.Etiqueta.Location = New System.Drawing.Point(382, 222)
        Me.Etiqueta.Name = "Etiqueta"
        Me.Etiqueta.Size = New System.Drawing.Size(0, 13)
        Me.Etiqueta.TabIndex = 0
        '
        'Boton
        '
        Me.Boton.Location = New System.Drawing.Point(340, 306)
        Me.Boton.Name = "Boton"
        Me.Boton.Size = New System.Drawing.Size(127, 32)
        Me.Boton.TabIndex = 1
        Me.Boton.Text = "Mostrar mensaje"
        Me.Boton.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Boton)
        Me.Controls.Add(Me.Etiqueta)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Etiqueta As Label
    Friend WithEvents Boton As Button
End Class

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
        picLuffy = New PictureBox()
        lblName = New Label()
        btnExit = New Button()
        CType(picLuffy, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' picLuffy
        ' 
        picLuffy.Image = My.Resources.Resources.luffy
        picLuffy.Location = New Point(102, 76)
        picLuffy.Name = "picLuffy"
        picLuffy.Size = New Size(111, 163)
        picLuffy.SizeMode = PictureBoxSizeMode.Zoom
        picLuffy.TabIndex = 0
        picLuffy.TabStop = False
        ' 
        ' lblName
        ' 
        lblName.BorderStyle = BorderStyle.Fixed3D
        lblName.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblName.Location = New Point(246, 139)
        lblName.Name = "lblName"
        lblName.Size = New Size(153, 47)
        lblName.TabIndex = 1
        lblName.TextAlign = ContentAlignment.MiddleCenter
        lblName.Visible = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = SystemColors.ActiveCaption
        btnExit.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = SystemColors.ButtonHighlight
        btnExit.Location = New Point(386, 316)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 34)
        btnExit.TabIndex = 2
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(485, 362)
        Controls.Add(btnExit)
        Controls.Add(lblName)
        Controls.Add(picLuffy)
        Name = "Form1"
        Text = "PicExample"
        CType(picLuffy, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents picLuffy As PictureBox
    Friend WithEvents lblName As Label
    Friend WithEvents btnExit As Button

End Class

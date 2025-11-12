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
        Label1 = New Label()
        ReceiptNo = New TextBox()
        dtpDate = New DateTimePicker()
        Label2 = New Label()
        cmbCustomer = New ComboBox()
        cmbEmployee = New ComboBox()
        Label3 = New Label()
        Label4 = New Label()
        nudQty = New NumericUpDown()
        cmbProduct = New ComboBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        lblUnitPrice = New Label()
        btnAddItem = New Button()
        dgvItems = New DataGridView()
        ItemNo = New DataGridViewTextBoxColumn()
        ProductID = New DataGridViewTextBoxColumn()
        ProductName = New DataGridViewTextBoxColumn()
        Qty = New DataGridViewTextBoxColumn()
        UnitPrice = New DataGridViewTextBoxColumn()
        LineTotal = New DataGridViewTextBoxColumn()
        Label8 = New Label()
        lblTotalAmount = New Label()
        btnSave = New Button()
        btnClear = New Button()
        btnPrint = New Button()
        CType(nudQty, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvItems, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(128, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(96, 15)
        Label1.TabIndex = 0
        Label1.Text = "Receipt Number:"
        ' 
        ' ReceiptNo
        ' 
        ReceiptNo.Enabled = False
        ReceiptNo.Location = New Point(128, 41)
        ReceiptNo.Margin = New Padding(3, 2, 3, 2)
        ReceiptNo.Name = "ReceiptNo"
        ReceiptNo.Size = New Size(231, 23)
        ReceiptNo.TabIndex = 1
        ' 
        ' dtpDate
        ' 
        dtpDate.Location = New Point(421, 41)
        dtpDate.Margin = New Padding(3, 2, 3, 2)
        dtpDate.Name = "dtpDate"
        dtpDate.Size = New Size(231, 23)
        dtpDate.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(421, 24)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 15)
        Label2.TabIndex = 3
        Label2.Text = "Date:"
        ' 
        ' cmbCustomer
        ' 
        cmbCustomer.FormattingEnabled = True
        cmbCustomer.Location = New Point(128, 97)
        cmbCustomer.Margin = New Padding(3, 2, 3, 2)
        cmbCustomer.Name = "cmbCustomer"
        cmbCustomer.Size = New Size(231, 23)
        cmbCustomer.TabIndex = 4
        ' 
        ' cmbEmployee
        ' 
        cmbEmployee.FormattingEnabled = True
        cmbEmployee.Location = New Point(421, 97)
        cmbEmployee.Margin = New Padding(3, 2, 3, 2)
        cmbEmployee.Name = "cmbEmployee"
        cmbEmployee.Size = New Size(231, 23)
        cmbEmployee.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(128, 80)
        Label3.Name = "Label3"
        Label3.Size = New Size(62, 15)
        Label3.TabIndex = 6
        Label3.Text = "Customer:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(421, 80)
        Label4.Name = "Label4"
        Label4.Size = New Size(49, 15)
        Label4.TabIndex = 7
        Label4.Text = "Cashier:"
        ' 
        ' nudQty
        ' 
        nudQty.Location = New Point(421, 160)
        nudQty.Margin = New Padding(3, 2, 3, 2)
        nudQty.Name = "nudQty"
        nudQty.Size = New Size(230, 23)
        nudQty.TabIndex = 8
        ' 
        ' cmbProduct
        ' 
        cmbProduct.FormattingEnabled = True
        cmbProduct.Location = New Point(128, 160)
        cmbProduct.Margin = New Padding(3, 2, 3, 2)
        cmbProduct.Name = "cmbProduct"
        cmbProduct.Size = New Size(231, 23)
        cmbProduct.TabIndex = 9
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(128, 143)
        Label5.Name = "Label5"
        Label5.Size = New Size(87, 15)
        Label5.TabIndex = 10
        Label5.Text = "Product Name:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(421, 143)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 15)
        Label6.TabIndex = 11
        Label6.Text = "Quantity:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(128, 207)
        Label7.Name = "Label7"
        Label7.Size = New Size(36, 15)
        Label7.TabIndex = 12
        Label7.Text = "Price:"
        ' 
        ' lblUnitPrice
        ' 
        lblUnitPrice.AutoSize = True
        lblUnitPrice.Location = New Point(312, 207)
        lblUnitPrice.Name = "lblUnitPrice"
        lblUnitPrice.Size = New Size(41, 15)
        lblUnitPrice.TabIndex = 13
        lblUnitPrice.Text = "Label8"
        ' 
        ' btnAddItem
        ' 
        btnAddItem.Location = New Point(533, 203)
        btnAddItem.Margin = New Padding(3, 2, 3, 2)
        btnAddItem.Name = "btnAddItem"
        btnAddItem.Size = New Size(118, 23)
        btnAddItem.TabIndex = 14
        btnAddItem.Text = "ADD"
        btnAddItem.UseVisualStyleBackColor = True
        ' 
        ' dgvItems
        ' 
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvItems.Columns.AddRange(New DataGridViewColumn() {ItemNo, ProductID, ProductName, Qty, UnitPrice, LineTotal})
        dgvItems.Location = New Point(40, 248)
        dgvItems.Margin = New Padding(3, 2, 3, 2)
        dgvItems.Name = "dgvItems"
        dgvItems.RowHeadersWidth = 51
        dgvItems.Size = New Size(703, 141)
        dgvItems.TabIndex = 15
        ' 
        ' ItemNo
        ' 
        ItemNo.HeaderText = "ItemNo"
        ItemNo.MinimumWidth = 6
        ItemNo.Name = "ItemNo"
        ItemNo.Width = 125
        ' 
        ' ProductID
        ' 
        ProductID.HeaderText = "ProductID"
        ProductID.MinimumWidth = 6
        ProductID.Name = "ProductID"
        ProductID.Width = 125
        ' 
        ' ProductName
        ' 
        ProductName.HeaderText = "ProductName"
        ProductName.MinimumWidth = 6
        ProductName.Name = "ProductName"
        ProductName.Width = 125
        ' 
        ' Qty
        ' 
        Qty.HeaderText = "Qty"
        Qty.MinimumWidth = 6
        Qty.Name = "Qty"
        Qty.Width = 125
        ' 
        ' UnitPrice
        ' 
        UnitPrice.HeaderText = "UnitPrice"
        UnitPrice.MinimumWidth = 6
        UnitPrice.Name = "UnitPrice"
        UnitPrice.Width = 125
        ' 
        ' LineTotal
        ' 
        LineTotal.HeaderText = "LineTotal"
        LineTotal.MinimumWidth = 6
        LineTotal.Name = "LineTotal"
        LineTotal.Width = 125
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(40, 411)
        Label8.Name = "Label8"
        Label8.Size = New Size(83, 15)
        Label8.TabIndex = 16
        Label8.Text = "Total Amount:"
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.Location = New Point(222, 411)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(46, 15)
        lblTotalAmount.TabIndex = 17
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(362, 407)
        btnSave.Margin = New Padding(3, 2, 3, 2)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(118, 23)
        btnSave.TabIndex = 18
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(494, 407)
        btnClear.Margin = New Padding(3, 2, 3, 2)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(118, 23)
        btnClear.TabIndex = 19
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnPrint
        ' 
        btnPrint.Location = New Point(662, 160)
        btnPrint.Margin = New Padding(3, 2, 3, 2)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(118, 23)
        btnPrint.TabIndex = 20
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(791, 442)
        Controls.Add(btnPrint)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(lblTotalAmount)
        Controls.Add(Label8)
        Controls.Add(dgvItems)
        Controls.Add(btnAddItem)
        Controls.Add(lblUnitPrice)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(cmbProduct)
        Controls.Add(nudQty)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(cmbEmployee)
        Controls.Add(cmbCustomer)
        Controls.Add(Label2)
        Controls.Add(dtpDate)
        Controls.Add(ReceiptNo)
        Controls.Add(Label1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        Text = "Form1"
        CType(nudQty, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvItems, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ReceiptNo As TextBox
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbCustomer As ComboBox
    Friend WithEvents cmbEmployee As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents nudQty As NumericUpDown
    Friend WithEvents cmbProduct As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblUnitPrice As Label
    Friend WithEvents btnAddItem As Button
    Friend WithEvents dgvItems As DataGridView
    Friend WithEvents ItemNo As DataGridViewTextBoxColumn
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents ProductName As DataGridViewTextBoxColumn
    Friend WithEvents Qty As DataGridViewTextBoxColumn
    Friend WithEvents UnitPrice As DataGridViewTextBoxColumn
    Friend WithEvents LineTotal As DataGridViewTextBoxColumn
    Friend WithEvents Label8 As Label
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPrint As Button

End Class

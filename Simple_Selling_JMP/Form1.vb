Imports MySql.Data.MySqlClient

Public Class Form1
    Private currentReceiptNo As String = ""

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLookups()
        Using con As New MySqlConnection(connString)
            con.Open()
            currentReceiptNo = GenerateReceiptNo(con)
        End Using
        ReceiptNo.Text = currentReceiptNo
    End Sub

    Private Sub LoadLookups()
        Using con As New MySqlConnection(connString)
            con.Open()

            ' Load products
            Dim daP As New MySqlDataAdapter("SELECT ProductID, Name, UnitPrice FROM product", con)
            Dim dtP As New DataTable
            daP.Fill(dtP)
            cmbProduct.DataSource = dtP
            cmbProduct.DisplayMember = "Name"
            cmbProduct.ValueMember = "ProductID"

            ' Customers
            Dim daC As New MySqlDataAdapter("SELECT CustomerID, Name FROM customer", con)
            Dim dtC As New DataTable
            daC.Fill(dtC)
            cmbCustomer.DataSource = dtC
            cmbCustomer.DisplayMember = "Name"
            cmbCustomer.ValueMember = "CustomerID"

            ' Employees
            Dim daE As New MySqlDataAdapter("SELECT EmployeeID, Name FROM employee", con)
            Dim dtE As New DataTable
            daE.Fill(dtE)
            cmbEmployee.DataSource = dtE
            cmbEmployee.DisplayMember = "Name"
            cmbEmployee.ValueMember = "EmployeeID"
        End Using
    End Sub

    Private Sub UpdateTotal()
        Dim tot As Decimal = 0
        For Each r As DataGridViewRow In dgvItems.Rows
            If r.Cells("LineTotal").Value IsNot Nothing Then
                tot += Convert.ToDecimal(r.Cells("LineTotal").Value)
            End If
        Next
        lblTotalAmount.Text = tot.ToString("N2")
    End Sub

    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        Dim pid As String = cmbProduct.SelectedValue.ToString()
        Dim pname As String = cmbProduct.Text
        Dim qty As Integer = CInt(nudQty.Value)
        Dim unit As Decimal = CDec(CType(cmbProduct.DataSource, DataTable).Select("ProductID='" & pid & "'")(0)("UnitPrice"))
        Dim lineTotal As Decimal = qty * unit

        Dim idx As Integer = dgvItems.Rows.Add()
        dgvItems.Rows(idx).Cells("ItemNo").Value = idx + 1
        dgvItems.Rows(idx).Cells("ProductID").Value = pid
        dgvItems.Rows(idx).Cells("ProductName").Value = pname
        dgvItems.Rows(idx).Cells("Qty").Value = qty
        dgvItems.Rows(idx).Cells("UnitPrice").Value = unit
        dgvItems.Rows(idx).Cells("LineTotal").Value = lineTotal

        UpdateTotal()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If dgvItems.Rows.Count = 0 Then
            MessageBox.Show("Add at least one item.")
            Return
        End If

        Dim dtSale As Date = dtpDate.Value.Date
        Dim custID As String = cmbCustomer.SelectedValue.ToString()
        Dim empID As String = cmbEmployee.SelectedValue.ToString()
        Dim totalAmount As Decimal = CDec(lblTotalAmount.Text)

        Using con As New MySqlConnection(connString)
            con.Open()

            ' Check if same customer already has a receipt for same day
            Dim checkCmd As New MySqlCommand("SELECT ReceiptNo FROM receipt WHERE CustomerID=@cid AND Date=@d", con)
            checkCmd.Parameters.AddWithValue("@cid", custID)
            checkCmd.Parameters.AddWithValue("@d", dtSale)
            Dim existingReceipt As Object = checkCmd.ExecuteScalar()

            If existingReceipt IsNot Nothing Then
                currentReceiptNo = existingReceipt.ToString()
            End If

            Using tr As MySqlTransaction = con.BeginTransaction()
                Try
                    If existingReceipt Is Nothing Then
                        Dim cmdR As New MySqlCommand("INSERT INTO receipt (ReceiptNo, Date, CustomerID, EmployeeID, TotalAmount) VALUES (@r,@d,@c,@e,@t)", con, tr)
                        cmdR.Parameters.AddWithValue("@r", currentReceiptNo)
                        cmdR.Parameters.AddWithValue("@d", dtSale)
                        cmdR.Parameters.AddWithValue("@c", custID)
                        cmdR.Parameters.AddWithValue("@e", empID)
                        cmdR.Parameters.AddWithValue("@t", totalAmount)
                        cmdR.ExecuteNonQuery()
                    Else
                        Dim updateTotalCmd As New MySqlCommand("UPDATE receipt SET TotalAmount=@t WHERE ReceiptNo=@r", con, tr)
                        updateTotalCmd.Parameters.AddWithValue("@r", currentReceiptNo)
                        updateTotalCmd.Parameters.AddWithValue("@t", totalAmount)
                        updateTotalCmd.ExecuteNonQuery()
                    End If

                    ' Insert items
                    Dim itemNo As Integer = 0
                    For Each row As DataGridViewRow In dgvItems.Rows
                        If row.Cells("ProductID").Value Is Nothing Then Continue For
                        itemNo += 1

                        Dim cmdI As New MySqlCommand("INSERT INTO receipt_item (ReceiptNo, ItemNo, ProductID, Qty, UnitPrice, LineTotal) VALUES (@r,@in,@pid,@q,@up,@lt)", con, tr)
                        cmdI.Parameters.AddWithValue("@r", currentReceiptNo)
                        cmdI.Parameters.AddWithValue("@in", itemNo)
                        cmdI.Parameters.AddWithValue("@pid", row.Cells("ProductID").Value.ToString())
                        cmdI.Parameters.AddWithValue("@q", Convert.ToInt32(row.Cells("Qty").Value))
                        cmdI.Parameters.AddWithValue("@up", Convert.ToDecimal(row.Cells("UnitPrice").Value))
                        cmdI.Parameters.AddWithValue("@lt", Convert.ToDecimal(row.Cells("LineTotal").Value))
                        cmdI.ExecuteNonQuery()

                        Dim cmdUpd As New MySqlCommand("UPDATE product SET StockQty = StockQty - @q WHERE ProductID = @pid", con, tr)
                        cmdUpd.Parameters.AddWithValue("@q", Convert.ToInt32(row.Cells("Qty").Value))
                        cmdUpd.Parameters.AddWithValue("@pid", row.Cells("ProductID").Value.ToString())
                        cmdUpd.ExecuteNonQuery()
                    Next

                    tr.Commit()
                    MessageBox.Show("Sale saved. Receipt No: " & currentReceiptNo)

                    ' 🔹 Increment for next receipt number
                    currentReceiptNo = GenerateReceiptNo(con)
                    ReceiptNo.Text = currentReceiptNo

                    ' 🔹 Clear for next customer/order
                    ClearSaleForm(False) ' False = do not reset receipt number
                Catch ex As Exception
                    tr.Rollback()
                    MessageBox.Show("Error saving sale: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' === Generate next ReceiptNo ===
    Private Function GenerateReceiptNo(Optional con As MySqlConnection = Nothing) As String
        Dim ownsConnection As Boolean = False
        If con Is Nothing Then
            con = New MySqlConnection(connString)
            con.Open()
            ownsConnection = True
        End If

        Dim cmd As New MySqlCommand("SELECT ReceiptNo FROM receipt ORDER BY ReceiptNo DESC LIMIT 1", con)
        Dim lastR As Object = cmd.ExecuteScalar()
        Dim nextNum As Integer = 1

        If lastR IsNot Nothing AndAlso lastR.ToString().StartsWith("R") Then
            Integer.TryParse(lastR.ToString().Substring(1), nextNum)
            nextNum += 1
        End If

        Dim newR As String = "R" & nextNum.ToString("000")

        If ownsConnection Then con.Close()
        Return newR
    End Function

    ' === Clear sale form ===
    ' Optional parameter: resetReceipt -> True if you want to clear receiptNo as well
    Private Sub ClearSaleForm(Optional resetReceipt As Boolean = False)
        dgvItems.Rows.Clear()
        lblTotalAmount.Text = "0.00"
        nudQty.Value = 1
        cmbProduct.SelectedIndex = 0
        cmbCustomer.SelectedIndex = 0
        cmbEmployee.SelectedIndex = 0
        dtpDate.Value = DateTime.Now

        If resetReceipt Then
            ReceiptNo.Text = ""
        End If
    End Sub

    ' === Clear/Cancel Button ===
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Dim confirm = MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            ClearSaleForm(False)
            MessageBox.Show("Order cleared. jas help")
        End If
    End Sub
End Class

<%@ Page Title="ניהול עובדים"
    Language="C#"
    MasterPageFile="~/AdminManage/AdminMaster.master"
    AutoEventWireup="true"
    CodeBehind="ManageEmployees.aspx.cs"
    Inherits="WorkersManaging.AdminManage.ManageEmployees" %>

<asp:Content ContentPlaceHolderID="MainCnt" runat="server">
  <div class="card shadow mb-4">
    <div class="card-body">

      <h5 class="mb-3">ניהול עובדים</h5>

      <div class="border rounded p-3 mb-4">
        <div class="row">
          <div class="col-md-3 mb-2">
            <label>תמונת עובד</label>
            <div class="d-flex align-items-center">
              <asp:Image ID="imgEmpAdd" runat="server"
                         CssClass="rounded border mr-2" Width="72" Height="72" />
              <div class="flex-grow-1">
                <asp:FileUpload ID="fuPicAdd" runat="server" CssClass="form-control-file" />
                <asp:HiddenField ID="hfPicAdd" runat="server" />
              </div>
            </div>
          </div>

          <div class="col-md-3 mb-2">
            <label>שם מלא</label>
            <asp:TextBox ID="FullName" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>טלפון</label>
            <asp:TextBox ID="Phone" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>כתובת</label>
            <asp:TextBox ID="Address" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>Role</label>
            <asp:TextBox ID="RoleTxt" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>תאריך לידה (YYYY-MM-DD)</label>
            <asp:TextBox ID="BirthDate" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>BaseSalary</label>
            <asp:TextBox ID="BaseSalary" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>WorkStandard</label>
            <asp:TextBox ID="WorkStandard" runat="server" CssClass="form-control" />
          </div>
          <div class="col-md-3 mb-2">
            <label>SalaryType</label>
            <asp:DropDownList ID="SalaryType" runat="server" CssClass="form-control">
              <asp:ListItem Text="Hourly" Value="Hourly" />
              <asp:ListItem Text="Monthly" Value="Monthly" />
              <asp:ListItem Text="Global" Value="Global" />
            </asp:DropDownList>
          </div>
          <div class="col-md-3 mb-2 d-flex align-items-end">
            <div class="form-check">
              <asp:CheckBox ID="IsActiveAdd" runat="server" CssClass="form-check-input" />
              <label class="form-check-label">Active</label>
            </div>
          </div>
        </div>

        <asp:Button ID="AddBtn" runat="server" CssClass="btn btn-primary mt-2"
                    Text="הוסף עובד" OnClick="AddBtn_Click" />
        <asp:Label ID="Msg" runat="server" CssClass="ml-3 text-danger"></asp:Label>
      </div>

      <div style="overflow-x:auto;">
        <asp:GridView ID="EmployeesTable" runat="server"
          CssClass="table table-striped"
          AutoGenerateColumns="False"
          DataKeyNames="Eid"
          OnRowDeleting="EmployeesTable_RowDeleting">

          <Columns>

            <asp:TemplateField HeaderText="תמונה">
              <ItemTemplate>
                <img class="rounded border" style="height:48px;width:48px;"
                     src='<%# EmpPic(Eval("Eid")) %>' />
              </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="Eid" HeaderText="Eid" ReadOnly="True" />
            <asp:BoundField DataField="FullName" HeaderText="שם מלא" />
            <asp:BoundField DataField="Phone" HeaderText="טלפון" />
            <asp:BoundField DataField="Address" HeaderText="כתובת" />
            <asp:BoundField DataField="Role" HeaderText="Role" />
            <asp:BoundField DataField="BirthDate" HeaderText="תאריך לידה"
                            DataFormatString="{0:yyyy-MM-dd}" HtmlEncode="False" />
            <asp:BoundField DataField="BaseSalary" HeaderText="BaseSalary"
                            DataFormatString="{0:0.##}" HtmlEncode="False" />
            <asp:BoundField DataField="WorkStandard" HeaderText="WorkStandard" />
            <asp:BoundField DataField="SalaryType" HeaderText="SalaryType" />
            <asp:CheckBoxField DataField="IsActive" HeaderText="Active" />

            <asp:TemplateField HeaderText="עריכה">
              <ItemTemplate>
                <a class="btn btn-sm btn-primary"
                   href='<%# "EmployeeEdit.aspx?eid=" + Eval("Eid") %>'>ערוך</a>
              </ItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowDeleteButton="True" DeleteText="מחק" />
          </Columns>
        </asp:GridView>
      </div>

    </div>
  </div>
</asp:Content>

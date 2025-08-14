<%@ Page Title="עריכת עובד" Language="C#"
    MasterPageFile="~/AdminManage/AdminMaster.master"
    AutoEventWireup="true"
    CodeBehind="EmployeeEdit.aspx.cs"
    Inherits="WorkersManaging.AdminManage.EmployeeEdit" %>

<asp:Content ContentPlaceHolderID="MainCnt" runat="server">
  <div class="card shadow mb-3">
    <div class="card-header d-flex align-items-center py-2">
      <span class="fe fe-user fe-16 mr-2"></span>
      <strong>עריכת עובד</strong>
    </div>
      <div class="form-row">
      <div class="form-group col-md-3">
        <label>תמונת עובד</label>
        <div class="d-flex align-items-center">
          <asp:Image ID="imgEmp" runat="server"
                     CssClass="rounded border mr-2" Width="72" Height="72"
                     ImageUrl="~/assets/img/placeholder-user.png" />
          <div class="flex-grow-1">
            <asp:FileUpload ID="fuPic" runat="server" CssClass="form-control-file" />
            <asp:CheckBox ID="chkRemovePic" runat="server" CssClass="mt-1" Text="הסר תמונה" />
            <asp:HiddenField ID="hfPic" runat="server" />
            <small class="text-muted d-block"></small>
          </div>
        </div>
      </div>
    </div>
    <div class="card-body">
      <asp:HiddenField ID="hfEid" runat="server" />
        <div class="form-row">
          <div class="form-group col-md-6">
            <label>שם מלא</label>
            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
          </div>
          <div class="form-group col-md-3">
            <label>טלפון</label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
          </div>
          <div class="form-group col-md-3">
            <label>כתובת</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" />
          </div>
        </div>

        <div class="form-row">
          <div class="form-group col-md-3">
            <label>תפקיד</label>
            <asp:TextBox ID="txtRole" runat="server" CssClass="form-control" />
          </div>
          <div class="form-group col-md-3">
            <label>תאריך לידה</label>
            <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" />
          </div>
          <div class="form-group col-md-3 d-flex align-items-end">
            <div class="form-check">
              <asp:CheckBox ID="chkActive" runat="server" CssClass="form-check-input" />
              <asp:Label runat="server" AssociatedControlID="chkActive" CssClass="form-check-label">פעיל</asp:Label>
            </div>
          </div>
        </div>

      <div class="mt-2">
        <asp:Button ID="btnSave" runat="server" Text="שמור" CssClass="btn btn-primary"
                    OnClick="BtnSave_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="מחק" CssClass="btn btn-danger ml-2"
                    OnClick="BtnDelete_Click"
                    OnClientClick="return confirm('למחוק את העובד הזה וכל המידע התלוי בו');" />
        <a href="<%= ResolveUrl("~/AdminManage/ManageEmployees.aspx") %>" class="btn btn-light ml-2">חזרה</a>

        <asp:Label ID="lblMsg" runat="server" CssClass="ml-3"></asp:Label>
      </div>
    </div>
  </div>

  <!-- שעות העובד (חודש נוכחי) -->
  <div class="card shadow mb-3">
    <div class="card-header d-flex align-items-center py-2">
      <span class="fe fe-clock fe-16 mr-2"></span>
      <strong>שעות העובד (חודש נוכחי)</strong>
    </div>
    <div class="card-body">
      <asp:Label ID="lblHoursMsg" runat="server" CssClass="mb-2 d-block"></asp:Label>

      <asp:GridView ID="EmpHoursGrid" runat="server"
          AutoGenerateColumns="False"
          CssClass="table table-sm mb-0"
          GridLines="None"
          DataKeyNames="Date"
          OnRowEditing="EmpHoursGrid_RowEditing"
          OnRowCancelingEdit="EmpHoursGrid_RowCancelingEdit"
          OnRowUpdating="EmpHoursGrid_RowUpdating"
          OnRowDeleting="EmpHoursGrid_RowDeleting">

        <Columns>
          <asp:BoundField DataField="Date" HeaderText="תאריך"
              DataFormatString="{0:dddd, dd/MM/yyyy}" HtmlEncode="False" ReadOnly="True" />

          <asp:TemplateField HeaderText="שעות">
            <ItemTemplate>
              <%# Eval("Hours", "{0:0.##}") %>
            </ItemTemplate>
            <EditItemTemplate>
              <asp:TextBox ID="txtH" runat="server"
                           CssClass="form-control form-control-sm"
                           Text='<%# Eval("Hours", "{0:0.##}") %>' />
            </EditItemTemplate>
          </asp:TemplateField>

          <asp:CommandField ShowEditButton="True" EditText="ערוך" UpdateText="שמור" CancelText="בטל" />
          <asp:CommandField ShowDeleteButton="True" DeleteText="מחק" />
        </Columns>

        <EmptyDataTemplate>
          <div class="text-muted small">אין שעות לחודש זה.</div>
        </EmptyDataTemplate>
      </asp:GridView>
    </div>
  </div>
</asp:Content>
<%@ Page Title="Dashboard"
    Language="C#"
    MasterPageFile="~/AdminManage/AdminMaster.master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="WorkersManaging.AdminManage.Default" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
  <h2 class="mb-3">לוח בקרה</h2>
  <div class="mt-3">
    <a class="btn btn-primary" href="Employee.aspx">ניהול עובדים</a>
    <a class="btn btn-secondary" href="EmployeeEdit.aspx">הוספת עובד</a>
    <a class="btn btn-info" href="WorkHours.aspx">רישום שעות</a>
    <a class="btn btn-success" href="SalaryReport.aspx">דו״ח שכר/שעות</a>
  </div>
</asp:Content>

<asp:Content ID="cFoot" ContentPlaceHolderID="FooterCnt" runat="server">
</asp:Content>

<asp:Content ID="cUnder" ContentPlaceHolderID="underFooterCnt" runat="server">
</asp:Content>

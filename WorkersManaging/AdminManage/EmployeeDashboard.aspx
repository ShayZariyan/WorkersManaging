<%@ Page Title="אזור עובד" Language="C#" MasterPageFile="~/AdminManage/AdminMaster.master"
    AutoEventWireup="true" CodeBehind="EmployeeDashboard.aspx.cs"
    Inherits="WorkersManaging.AdminManage.EmployeeDashboard" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="MainCnt" runat="server">
  <div class="row">
    <!-- אזור תוכן ראשי -->
    <div class="col-lg-9">
      <div class="card shadow mb-3">
        <div class="card-body d-flex flex-column flex-md-row align-items-md-center justify-content-between">
          <div class="mb-2 mb-md-0">
            <div class="h4 mb-1">
              שלום, <asp:Literal ID="litEmployeeName" runat="server" />
            </div>
            <div class="text-muted">
              <span class="fe fe-calendar mr-1"></span>
              <asp:Literal ID="litToday" runat="server" />
            </div>
          </div>
        </div>
      </div>

      <div class="row">
        <!-- סיכום חודשי -->
        <div class="col-md-6 d-flex">
          <div class="card shadow mb-3 h-100 w-100">
            <div class="card-header d-flex align-items-center py-2">
              <span class="fe fe-activity fe-16 mr-2"></span>
              <strong>סיכום חודש</strong>
            </div>
            <div class="card-body py-3">
              <div class="form-row mb-2">
                <div class="form-group col-4 mb-2">
                  <label class="mb-1 small">שנה</label>
                  <asp:TextBox ID="txtYear" runat="server" CssClass="form-control form-control-sm" TextMode="Number" />
                </div>
                <div class="form-group col-4 mb-2">
                  <label class="mb-1 small">חודש</label>
                  <asp:TextBox ID="txtMonth" runat="server" CssClass="form-control form-control-sm" TextMode="Number" />
                </div>
                <div class="form-group col-4 d-flex align-items-end mb-2">
                  <asp:Button ID="btnCalc" runat="server" Text="חשב" CssClass="btn btn-info btn-sm btn-block" OnClick="BtnCalc_Click" />
                </div>
              </div>

              <div class="row text-center">
                <div class="col-6 mb-2">
                  <div class="small text-muted">שעות החודש</div>
                  <div class="h5 mb-0"><asp:Literal ID="litHours" runat="server" /></div>
                </div>
                <div class="col-6 mb-2">
                  <div class="small text-muted">תקן</div>
                  <div class="h5 mb-0"><asp:Literal ID="litStd" runat="server" /></div>
                </div>
                <div class="col-6 mb-2">
                  <div class="small text-muted">שכר לשעה</div>
                  <div class="h5 mb-0"><asp:Literal ID="litHourly" runat="server" /></div>
                </div>
                <div class="col-6 mb-2">
                  <div class="small text-muted">שעות נוספות</div>
                  <div class="h5 mb-0"><asp:Literal ID="litOver" runat="server" /></div>
                </div>
              </div>

              <div class="alert alert-success mb-0 mt-2 py-2">
                צפי שכר: <strong><asp:Literal ID="litTotal" runat="server" /></strong>
              </div>
            </div>
          </div>
        </div>

        <!-- רישום שעות -->
        <div class="col-md-6 d-flex">
          <div class="card shadow mb-3 h-100 w-100">
            <div class="card-header d-flex align-items-center py-2">
              <span class="fe fe-clock fe-16 mr-2"></span>
              <strong>רישום שעות</strong>
            </div>
            <div class="card-body py-3">
              <div class="form-row">
                <div class="form-group col-sm-6 mb-2">
                  <label class="mb-1 small">תאריך</label>
                  <asp:TextBox ID="txtDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                </div>
                <div class="form-group col-sm-6 mb-2">
                  <label class="mb-1 small">שעות (ידני)</label>
                  <div class="input-group input-group-sm">
                    <asp:TextBox ID="txtHours" runat="server" CssClass="form-control" TextMode="Number" />
                    <div class="input-group-append"><span class="input-group-text">ש״ע</span></div>
                  </div>
                </div>
              </div>

              <div class="form-row">
                <div class="form-group col-sm-6 mb-2">
                  <label class="mb-1 small">שעת כניסה</label>
                  <asp:TextBox ID="txtStart" runat="server" CssClass="form-control form-control-sm" TextMode="Time" />
                </div>
                <div class="form-group col-sm-6 mb-2">
                  <label class="mb-1 small">שעת יציאה</label>
                  <asp:TextBox ID="txtEnd" runat="server" CssClass="form-control form-control-sm" TextMode="Time" />
                </div>
              </div>
              <div class="text-muted small mb-2">אם הוזנו כניסה ויציאה — המערכת תחשב שעות אוטומטית ותשמור.</div>

              <asp:Button ID="btnSave" runat="server" Text="שמור" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_Click" />
              <asp:Label ID="lblSaveMsg" runat="server" CssClass="ml-2 text-success"></asp:Label>
            </div>
          </div>
        </div>

        <!-- סיכום שעות -->
        <div class="col-12">
          <div class="card shadow mb-3">
            <div class="card-body py-3">
              <div class="d-flex">
                <div class="mr-3 d-flex align-items-center">
                  <span class="fe fe-clock fe-24"></span>
                </div>
                <div class="flex-grow-1">
                  <div class="h6 mb-1">סיכום שעות</div>
                  <div class="text-muted small">סקירת שעות עבודה לפי חודש/עובד, ייצוא ודו"חות.</div>
                  <div class="mt-2">
                    <asp:Literal ID="HoursText" runat="server" />
                  </div>
                  <div class="mt-2">
                    <asp:GridView ID="HoursGrid" runat="server"
                      AutoGenerateColumns="False"
                      CssClass="table table-sm mb-0"
                      GridLines="None">
                      <Columns>
                        <asp:BoundField DataField="Date" HeaderText="תאריך"
                          DataFormatString="{0:dddd, dd/MM/yyyy}" HtmlEncode="False" />
                        <asp:BoundField DataField="Hours" HeaderText="שעות"
                          DataFormatString="{0:0.##}" HtmlEncode="False" />
                      </Columns>
                    </asp:GridView>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ימי הולדת + ברכה -->
        <div class="col-12">
          <div class="card shadow mb-3">
            <div class="card-header d-flex align-items-center py-2">
              <span class="fe fe-gift fe-16 mr-2"></span>
              <strong class="small">ימי הולדת בחודש</strong>
              <span class="badge badge-primary ml-2"><asp:Literal ID="litBCount" runat="server" /></span>
            </div>
            <div class="card-body py-2">
              <asp:PlaceHolder ID="phNoBirthdays" runat="server" Visible="false">
                <div class="text-muted small">אין ימי הולדת החודש.</div>
              </asp:PlaceHolder>

              <asp:Repeater ID="rptBirthdays" runat="server">
                <HeaderTemplate><ul class="list-group list-group-flush"></HeaderTemplate>
                <ItemTemplate>
                  <li class="list-group-item d-flex flex-column flex-md-row align-items-md-center">
                    <div class="flex-grow-1 mb-2 mb-md-0">
                      <span class="fe fe-user mr-1"></span>
                      <b><%# Eval("FullName") %></b>
                      <span class="badge badge-light badge-pill mr-2">
                        <%# ((DateTime)Eval("BirthDate")).ToString("dd/MM") %>
                      </span>
                    </div>
                    <div class="d-flex align-items-center w-100">
                      <asp:TextBox ID="txtGreeting" runat="server" TextMode="MultiLine"
                                   CssClass="greet-editor w-100" Rows="3"
                                   ValidateRequestMode="Disabled" />
                      <asp:Button ID="btnSaveGreeting" runat="server"
                                  Text="שמור" CssClass="btn btn-success btn-sm ml-2"
                                  OnClick="BtnSaveGreeting_Click"
                                  CommandArgument='<%# Eval("Eid") %>'
                                  OnClientClick="tinymce.triggerSave();" />
                    </div>
                  </li>
                </ItemTemplate>
                <FooterTemplate></ul></FooterTemplate>
              </asp:Repeater>
            </div>
          </div>
        </div>

        <!-- ברכות שקיבלתי החודש -->
        <div class="col-12">
          <asp:Panel ID="pnlMyGreetings" runat="server" Visible="false" CssClass="card shadow mb-3 small">
            <div class="card-header d-flex align-items-center py-2">
              <span class="fe fe-message-square fe-16 mr-2"></span>
              <strong class="small">ברכות שקיבלת החודש</strong>
              <span class="badge badge-primary ml-2"><asp:Literal ID="litMyGreetCount" runat="server" /></span>
            </div>
            <div class="card-body py-2">
              <asp:PlaceHolder ID="phMyGreetList" runat="server" />
            </div>
          </asp:Panel>
        </div>
      </div>
    </div>
  </div>

  <!-- TinyMCE -->
  <script>
      window.addEventListener('load', function () {
          try { if (window.tinymce) tinymce.remove(); } catch (e) { }
          if (!window.tinymce) { alert('TinyMCE לא נטען – בדוק את הנתיב במאסטר'); return; }

          tinymce.init({
              selector: 'textarea.greet-editor',
              height: 240,
              menubar: true,
              statusbar: true,
              promotion: false,
              branding: false,
              directionality: 'rtl',
              plugins: 'advlist autolink lists link image charmap preview anchor ' +
                  'searchreplace visualblocks code fullscreen insertdatetime ' +
                  'media table help wordcount',
              toolbar: 'undo redo | blocks fontfamily fontsize | ' +
                  'bold italic underline forecolor backcolor | ' +
                  'alignright aligncenter alignleft alignjustify | ' +
                  'bullist numlist outdent indent | link image media table | ' +
                  'removeformat | preview code fullscreen | help'
          });
      });
  </script>
</asp:Content>

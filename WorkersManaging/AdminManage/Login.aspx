<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WorkersManaging.Login" %>
<!DOCTYPE html>
<html dir="rtl">
<head runat="server">
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
  <title>התחברות</title>

  <!-- אותם קבצי CSS כמו במאסטר -->
  <link rel="stylesheet" href="css/simplebar.css" />
  <link href="https://fonts.googleapis.com/css2?family=Overpass:wght@300;400;600;800&display=swap" rel="stylesheet" />
  <link rel="stylesheet" href="css/feather.css" />
  <link rel="stylesheet" href="css/select2.css" />
  <link rel="stylesheet" href="css/dropzone.css" />
  <link rel="stylesheet" href="css/uppy.min.css" />
  <link rel="stylesheet" href="css/jquery.steps.css" />
  <link rel="stylesheet" href="css/jquery.timepicker.css" />
  <link rel="stylesheet" href="css/quill.snow.css" />
  <link rel="stylesheet" href="css/daterangepicker.css" />
  <link rel="stylesheet" href="css/app-light.css" id="lightTheme" />
  <style>
    .login-wrapper { min-height: 100vh; display: flex; align-items: center; justify-content: center; }
    .login-card { width: 100%; max-width: 420px; border-radius: 16px; }
  </style>
</head>

<body class="vertical light rtl">
  <div class="wrapper login-wrapper">
    <main role="main" class="main-content w-100">
      <div class="container">
        <div class="row justify-content-center">
          <div class="col-12">
            <form id="form1" runat="server" class="card shadow login-card">
              <div class="card-body p-4">
                <h4 class="card-title text-center mb-4">התחברות</h4>

                <div class="form-group">
                  <label>מספר עובד (ID)</label>
                  <asp:TextBox ID="txtID" runat="server" CssClass="form-control" TextMode="Number" />
                </div>

                <div class="form-group">
                  <label>טלפון</label>
                  <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group">
                  <label>תאריך לידה</label>
                  <asp:TextBox ID="txtBirth" runat="server" CssClass="form-control" TextMode="Date" />
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="התחבר" CssClass="btn btn-primary btn-block" OnClick="BtnLogin_Click" />
                <asp:Label ID="lblMsg" runat="server" CssClass="text-danger d-block mt-2"></asp:Label>
              </div>
            </form>
          </div>
        </div>
      </div>
    </main>
  </div>

  <!-- אותם סקריפטים כמו במאסטר -->
  <script src="js/jquery.min.js"></script>
  <script src="js/popper.min.js"></script>
  <script src="js/moment.min.js"></script>
  <script src="js/bootstrap.min.js"></script>
  <script src="js/simplebar.min.js"></script>
  <script src="js/daterangepicker.js"></script>
  <script src="js/jquery.stickOnScroll.js"></script>
  <script src="js/tinycolor-min.js"></script>
  <script src="js/config.js"></script>
  <script src="js/apps.js"></script>
</body>
</html>

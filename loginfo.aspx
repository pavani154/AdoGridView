<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="loginfo.aspx.cs" Inherits="loginAdo.Net.loginfo" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Info</title>
</head>
<body>
<form id="form1" runat="server">
<div>

    <h3>Manage Users</h3>


    <asp:TextBox ID="txtUsername" runat="server" Placeholder="Enter Username"></asp:TextBox>
    <asp:TextBox ID="txtPassword" runat="server" Placeholder="Enter Password"></asp:TextBox>

    <br /><br />

    <asp:Button ID="btnSubmit" runat="server" Text="Insert" OnClick="btnSubmit_Click" />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />

    <br /><br />

 
    <asp:GridView ID="grdData" runat="server"
        AutoGenerateColumns="false"
        DataKeyNames="uid"
        AllowPaging="true"
        PageSize="5">

     <%--   OnPageIndexChanging="grdData_PageIndexChanging"
        OnRowEditing="grdData_RowEditing"
        OnRowCancelingEdit="grdData_RowCancelingEdit"
        OnRowUpdating="grdData_RowUpdating"
        OnRowDeleting="grdData_RowDeleting">   --%>

        <Columns>

           
            <asp:TemplateField HeaderText="Username">
                <ItemTemplate>
                    <asp:Label ID="lblUsername" runat="server"
                        Text='<%# Eval("Username") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtUsername" runat="server"
                        Text='<%# Eval("Username") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

           
            <asp:TemplateField HeaderText="Password">
                <ItemTemplate>
                    <asp:Label ID="lblPassword" runat="server"
                        Text='<%# Eval("Password") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtPassword" runat="server"
                        Text='<%# Eval("Password") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            
            <asp:TemplateField HeaderText="Actions">

              
                <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server"
                        Text="Edit" CommandName="Edit" />

                    <asp:Button ID="btnDeleteRow" runat="server"
                        Text="Delete" CommandName="Delete" />
                </ItemTemplate>

               
                <EditItemTemplate>
                    <asp:Button ID="btnUpdateRow" runat="server"
                        Text="Update" CommandName="Update" />

                    <asp:Button ID="btnCancel" runat="server"
                        Text="Cancel" CommandName="Cancel" />

                    <asp:Button ID="btnDeleteEdit" runat="server"
                        Text="Delete" CommandName="Delete" />
                </EditItemTemplate>

            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</div>
</form>
</body>
</html>
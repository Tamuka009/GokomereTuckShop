using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace GokomereTuckShop
{
    public partial class Form1 : Form
    {
        private readonly string connString = ("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\ACER\\Documents\\PracticesProgramming\\C# work\\PROJECTS\\GokomereTuckShop\\GokomereTuckShop\\SchoolTuckShop.mdf\";Integrated Security=True;Connect Timeout=30");
       public static string TillUser = "testUser";
        //Customer Details ------------
        string custName;
        int custSchoolID;
        int custCraditCode;
        float custAmount;
        //------------------------------

        //Purchases Details ------------
        string purchProductName;
        string purchCategory;
        int purchQuatinty_packs;
        int purchUnitsInPack;
        float purchStockPrice;
        float purchSalePrice;
        DateTime purchDateOfPurchase;
        //-------------------------------

        //Sales Details------------------
        string salesCategory;
        string salesProductName;
        int salesQuantity_units;
        float salesUnitPrice;
        float salesMassPrice;
       
        List<string> slsCategory = new List<string>();
        List<string> slsProductName = new List<string>();
        List<int> slsQuantity_units = new List<int>();
        List<float> slsMassPrice = new List<float>();

        float salesTax; 
        float salesTaxRate = 0.08f;
        float salesDiscount;
        float salesSubTotal;
        float salesTotal;
        float salesAmountPaid;
        float salesChange;
        float salesChangePaid;

        string transactionType;
        //-------------------------------
        bool isTextChangedBySelection=false;



        public Form1()
        {
            InitializeComponent();
        }

        private void ClearFields()
        {

        }

        private void BtnSalesTab_Click(object sender, EventArgs e)
        {
            {
                BtnSalesTab.BackColor = Color.WhiteSmoke;
                BtnPurchasesTab.BackColor = Color.Maroon;
                BtnCustomerAccTab.BackColor = Color.Maroon;
                BtnSalesTab.ForeColor = Color.Maroon;
                BtnPurchasesTab.ForeColor = Color.Gainsboro;
                BtnCustomerAccTab.ForeColor = Color.Gainsboro;
                PnlSalesTab.BringToFront();
            }

        }

        private void BtnPurchasesTab_Click(object sender, EventArgs e)
        {
            {
                BtnSalesTab.BackColor = Color.Maroon;
                BtnPurchasesTab.BackColor = Color.WhiteSmoke;
                BtnCustomerAccTab.BackColor = Color.Maroon;
                BtnSalesTab.ForeColor = Color.Gainsboro;
                BtnPurchasesTab.ForeColor = Color.Maroon;
                BtnCustomerAccTab.ForeColor = Color.Gainsboro;
                PnlPurchasesTab.BringToFront();
            }
        }

        private void BtnCustomerAccTab_Click(object sender, EventArgs e)
        {
            {
                BtnSalesTab.BackColor = Color.Maroon;
                BtnPurchasesTab.BackColor = Color.Maroon;
                BtnCustomerAccTab.BackColor = Color.WhiteSmoke;
                BtnSalesTab.ForeColor = Color.Gainsboro;
                BtnPurchasesTab.ForeColor = Color.Gainsboro;
                BtnCustomerAccTab.ForeColor = Color.Maroon;
                PnlCustomerAccTab.BringToFront();
            }
        }

        private void LnkLstSales_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlSalesTab.BringToFront();
        }

        private void LnkLstManageSales_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlManageSalesTab.BringToFront();
        }

        private void LnkLblManagePurchases_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlManagePurchasesTab.BringToFront();
        }
        private void LinkLblSales_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlPurchasesTab.BringToFront();
        }

        private void LnkLstViewStock_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlStokeTab.BringToFront();
        }
        private void LogoPic_Click(object sender, EventArgs e)
        {
            PnlDashboardTab.BringToFront();
        }
        private void BtnTransact_Click(object sender, EventArgs e)
        {
            if(!(TxtCustDtName.Text==""|TxtCustDtSchoolID.Text==""|TxtCustDtCreaditCode.Text==""))
            {
                custName = TxtCustDtName.Text;
                custSchoolID = int.Parse(TxtCustDtSchoolID.Text);
                custCraditCode = int.Parse(TxtCustDtCreaditCode.Text);
                if (transactionType == "DEPOSITE")
                {
                    custAmount = salesChange - salesChangePaid;
                    DepositeToCustAccount();
                    AddAllToSales();
                    PnlSalesTab.BringToFront();

                }
                else if (transactionType == "WITHDRAW")
                {
                    bool checkAccExistence = DoesCustAccountExist();
                    if (checkAccExistence)
                    {
                        custAmount = salesSubTotal;
                          WithdrawFrmCustAccount();
                        AddAllToSales();
                        PnlSalesTab.BringToFront();
                    }
                    else
                    {
                        MessageBox.Show("This account is not Found \n" +
                            "Check you details", "Missing Information");
                    }
                   
                }
            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }
            
        }

        private void LnklstPurchases_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlPurchasesTab.BringToFront();
        }

        private void LnklstSalesExpenses_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlSaleExpensesTab.BringToFront();
        }

        private void LnklstSale_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlSalesTab.BringToFront();
        }
        private void LblExitCustDt_Click(object sender, EventArgs e)
        {
            PnlSalesTab.BringToFront();
            transactionType = null;
        }

        private void PopulateCustAccount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from CustomerAccount";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    DGVCustAccTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void PopulateSales()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from Sales";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    DGVSalesTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulatePurchases()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from Purchases";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    DGVPurcharsesTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateExpenses()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from SalesExpenses";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    DGVExpensesTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateStoke()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "select * from Stocks";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    DGVStokeTable.DataSource = dt;
                    con.Close();
                    PopulateLowStock();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillCmbSalesCategory()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Category FROM Stocks", con);
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                CmbSalesCategory.DataSource= null;
                CmbSalesCategory.Items.Clear();

                if (table.Columns.Count > 0 && table.Rows.Count>0)
                {
                    CmbSalesCategory.DataSource = table;
                    CmbSalesCategory.DisplayMember = table.Columns[0].ColumnName;
                    CmbSalesCategory.ValueMember = table.Columns[0].ColumnName;
                }
            }
        }
        private void FillCmbPurchasesCategoy()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Category FROM Stocks", con);
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                CmbPurchasesCategoy.DataSource = null;
                CmbPurchasesCategoy.Items.Clear();

                if (table.Columns.Count > 0 && table.Rows.Count > 0)
                {                   
                    CmbPurchasesCategoy.DataSource = table;
                    CmbPurchasesCategoy.DisplayMember = table.Columns[0].ColumnName;
                    CmbPurchasesCategoy.ValueMember = table.Columns[0].ColumnName;
                }
            }
        }
        private void FillCmbExpenseCategory()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Category FROM Stocks", con);
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                CmbExpenseCategory.DataSource = null;
                CmbExpenseCategory.Items.Clear();

                if (table.Columns.Count > 0 && table.Rows.Count > 0)
                {
                    CmbExpenseCategory.DataSource = table;
                    CmbExpenseCategory.DisplayMember = table.Columns[0].ColumnName;
                    CmbExpenseCategory.ValueMember = table.Columns[0].ColumnName;
                }
            }
        }
        private void FillCmbSalesProducts()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Name " +
                    "FROM Stocks " +
                    "WHERE Category = @Category ", con);
                Command.Parameters.Add("@Category", SqlDbType.VarChar).Value = salesCategory;
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                CmbSalesProducts.DataSource = null;
                CmbSalesProducts.Items.Clear();

                if (table.Columns.Count > 0 && table.Rows.Count > 0)
                {
                    CmbSalesProducts.DataSource = table;
                    CmbSalesProducts.DisplayMember = table.Columns[0].ColumnName;
                    CmbSalesProducts.ValueMember = table.Columns[0].ColumnName;
                }
            }
        }

        private void FillCmbExpenseProduct()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Name " +
                    "FROM Stocks " +
                    "WHERE Category = @Category ", con);
                Command.Parameters.Add("@Category", SqlDbType.VarChar).Value = salesCategory;
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                CmbExpenseProduct.DataSource = null;
                CmbExpenseProduct.Items.Clear();

                if (table.Columns.Count > 0 && table.Rows.Count > 0)
                {
                    CmbExpenseProduct.DataSource = table;
                    CmbExpenseProduct.DisplayMember = table.Columns[0].ColumnName;
                    CmbExpenseProduct.ValueMember = table.Columns[0].ColumnName;

                }
            }
        }
        private void FillCmbGrpCategory()
        { 
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand Command = new SqlCommand("SELECT DISTINCT Category FROM Stocks", con);
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                CmbGrpCategory.DataSource = null;
                CmbGrpCategory.Items.Clear();
                if (table.Columns.Count > 0 && table.Rows.Count > 0)
                {
                    CmbGrpCategory.DataSource = table;
                    CmbGrpCategory.DisplayMember = table.Columns[0].ColumnName;
                    CmbGrpCategory.ValueMember = table.Columns[0].ColumnName;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CmbTopSellingsDue.SelectedIndex = 0;
            CmbSalesSummaryDue.SelectedIndex = 0;
            PopulateSales();
            PopulatePurchases();
            PopulateExpenses();
            PopulateCustAccount();
            PopulateStoke();
            RefillAllCmb();
           

        }
        private void RefillAllCmb()
        {
            FillCmbSalesCategory();
            FillCmbPurchasesCategoy();
            FillCmbExpenseCategory();
            FillCmbGrpCategory();
            CmbSalesCategory.SelectedIndex = -1;
            CmbPurchasesCategoy.SelectedIndex = -1;
            CmbGrpCategory.SelectedIndex = -1;
            CmbExpenseCategory.SelectedIndex = -1;
        }
        private void ClearCustDetails()
        {
            TxtCustName.Text = "";
            TxtCustSchlD.Text = "";
            TxtCustCrdtCode.Text = "";
            TxtCustAmount.Text = "";
        }
        private void BtnCstAccDeposite_Click(object sender, EventArgs e)
        {
            if (!(TxtCustName.Text == "" | TxtCustSchlD.Text == "" | TxtCustCrdtCode.Text == "" | TxtCustAmount.Text == ""))
            {
                custName = TxtCustName.Text;
                custSchoolID = int.Parse(TxtCustSchlD.Text);
                custCraditCode = int.Parse(TxtCustCrdtCode.Text);
                custAmount = float.Parse(TxtCustAmount.Text);

                DepositeToCustAccount();
            }
            else
            {
                MessageBox.Show("Enter all cridentials","Missing Information");
            }
        }

        private void BtnCstAccWithdraw_Click(object sender, EventArgs e)
        {
            if (!(TxtCustName.Text == "" | TxtCustSchlD.Text == "" | TxtCustCrdtCode.Text == "" | TxtCustAmount.Text == ""))
            {
                custName = TxtCustName.Text;
                custSchoolID = int.Parse(TxtCustSchlD.Text);
                custCraditCode = int.Parse(TxtCustCrdtCode.Text);
                custAmount = float.Parse(TxtCustAmount.Text);

                WithdrawFrmCustAccount();
            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }
            
        }

        private float GetSalePrice()
        {
            float saleprize;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT SalePrice " +
                    "FROM Purchases " +
                    "WHERE Name = @Name", conn);
                cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = salesProductName;
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                saleprize = float.Parse(row["SalePrice"].ToString());
            }
            return saleprize;
        }
        private float GetOldBalance()
        {
            float oldBalance;
            // ************ Geting Old Account balance *******************
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT Balance " +
                    "FROM CustomerAccount " +
                    "WHERE SchoolID = @id", conn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = custSchoolID;
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                oldBalance = float.Parse(row["Balance"].ToString());
            }
            return oldBalance;
        }

        private int GetCreditCode()
        {
            int craditCode;
            // ************ Geting Old Account balance *******************
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT CreditCode " +
                    "FROM CustomerAccount " +
                    "WHERE SchoolID = @id", conn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = custSchoolID;
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                 craditCode = int.Parse(row["CreditCode"].ToString());
            }
            return craditCode; 
        }
        private void UpdateBalance(float newBalance)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE CustomerAccount " +
                        "SET  Balance = @Balance " +
                        "WHERE SchoolID = @SchoolID AND CreditCode = @CreditCode", conn);

                    cmd.Parameters.AddWithValue("@SchoolID", custSchoolID);
                    cmd.Parameters.AddWithValue("@CreditCode", custCraditCode);
                    cmd.Parameters.AddWithValue("@Balance", newBalance);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Account balance updated successfuly");


                }

                PopulateCustAccount();
                ClearCustDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteAccount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM CustomerAccount " +
                        "WHERE  SchoolID = @SchoolID ", conn);

                    cmd.Parameters.AddWithValue("@SchoolID", custSchoolID);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Account Deleted successfuly");
                }

                PopulateCustAccount();
                ClearCustDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddNewCustAccount()
        {
            // *********** Adding a new Customer Account into CustomersAccount[Table] ***********
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO CustomerAccount (SchoolID, Name, CreditCode, Balance) " +
                        "VALUES (@SchoolID, @Name, @CreditCode, @Balance)", conn);

                    cmd.Parameters.AddWithValue("@SchoolID", custSchoolID);
                    cmd.Parameters.AddWithValue("@Name", custName);
                    cmd.Parameters.AddWithValue("@CreditCode", custCraditCode);
                    cmd.Parameters.AddWithValue("@Balance", custAmount);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Account added successfuly");
                }

                PopulateCustAccount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool DoesCustAccountExist()
        {
            // *********** Searching in CustomerAccount[Table] if the Customer already Exist ***********
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("SELECT * FROM CustomerAccount WHERE SchoolID = @search", con);
                command.Parameters.AddWithValue("@search",custSchoolID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                con.Close();
                if (table.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
               
            }
        }
        private void DepositeToCustAccount()
        {
           bool checkExistance = DoesCustAccountExist();
            // ********** If Customer Account is Not found Then Add ************
            if (checkExistance == false)
            {
                AddNewCustAccount();
            }
            else
            {
                float oldBalance = GetOldBalance();
                float newBalance;
                int craditCode = GetCreditCode();


                if (craditCode == custCraditCode)
                {
                    newBalance = oldBalance + custAmount;
                    UpdateBalance(newBalance);
                }
                else
                {
                    MessageBox.Show("The code does not match for the account \n" +
                        "please enter the correct code for your account", "Wrong Code");
                }

            }

        }
        private void WithdrawFrmCustAccount()
        {

            float oldBalance = GetOldBalance();
            float newBalance;
            int craditCode = GetCreditCode();


            if (craditCode == custCraditCode)
            {
                newBalance = oldBalance - custAmount;
                if (newBalance > 0)
                { 
                UpdateBalance(newBalance);
                }
                else if (newBalance < 0) 
                {
                    MessageBox.Show("You have insufficient balance to make this withdrawal");
                }
                else
                {
                    DeleteAccount();
                    MessageBox.Show("We have deleted this account \n" +
                        "because it onlonger have any credits");
                }
                
            }
            else
            {
                MessageBox.Show("The code does not match for the account \n" +
                    "please enter the correct code for your account", "Wrong Code");
            }
        }
        private void TxtCustSearchBar_TextChanged(object sender, EventArgs e)
        {
            SearchCustomerAccount();
        }
        private void BtnCustSearch_Click(object sender, EventArgs e)
        {
            TxtCustSearchBar.Text = "";
        }
        private void DGVCustAccTable_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewRow row = DGVCustAccTable.Rows[e.RowIndex];

            TxtCustSchlD.Text = row.Cells[0].Value.ToString();
            TxtCustName.Text = row.Cells[1].Value.ToString();
            TxtCustCrdtCode.Text = row.Cells[2].Value.ToString();
            TxtCustAmount.Text = row.Cells[3].Value.ToString();
           // DtpVaccDate.Value = Convert.ToDateTime(row.Cells[5].Value.ToString());

        }
        private void SearchCustomerAccount()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand command = new SqlCommand(
                    "SELECT * " +
                    "FROM CustomerAccount " +
                    "WHERE " +
                    "SchoolID LIKE @search " +
                    "OR " +
                    "Name LIKE @search", con);
                command.Parameters.AddWithValue("@search", "%" + TxtCustSearchBar.Text + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                con.Close();
                DGVCustAccTable.DataSource = table;
            }
        }
        private void AddPurchases()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Purchases ( Category, Name, Quantity_Packs, UnitsinPack, StockPrice, SalePrice, DateofPurchase) " +
                        "VALUES (@Category , @Name, @Quantity_Packs, @UnitsinPack, @StockPrice, @SalePrice, @DateofPurchase)", conn);

                    cmd.Parameters.AddWithValue("@Category", purchCategory);
                    cmd.Parameters.AddWithValue("@Name", purchProductName);
                    cmd.Parameters.AddWithValue("@Quantity_Packs", purchQuatinty_packs);
                    cmd.Parameters.AddWithValue("@UnitsinPack", purchUnitsInPack);
                    cmd.Parameters.AddWithValue("@StockPrice", purchStockPrice);
                    cmd.Parameters.AddWithValue("@SalePrice", purchSalePrice);
                    cmd.Parameters.AddWithValue("@DateofPurchase",purchDateOfPurchase);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Puchases added successfuly");
                }

                PopulatePurchases();
                RefillAllCmb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void EditePurchases()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE  Purchases " +
                        "SET Category = @Category, Name = @Name, Quantity_Packs = @Quantity_Packs, UnitsinPack = @UnitsinPack, StockPrice = @StockPrice, SalePrice = @SalePrice, DateofPurchase = @DateofPurchase " +
                        "WHERE ProductID = @ProductID", conn);

                    cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = DGVPurcharsesTable.SelectedRows[0].Cells["ProductID"].Value;
                    cmd.Parameters.Add("@Category", SqlDbType.VarChar).Value = DGVPurcharsesTable.SelectedRows[0].Cells["Category"].Value;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = DGVPurcharsesTable.SelectedRows[0].Cells["Name"].Value;
                    cmd.Parameters.Add("@Quantity_Packs", SqlDbType.Int).Value = DGVPurcharsesTable.SelectedRows[0].Cells["Quantity_Packs"].Value;
                    cmd.Parameters.Add("@UnitsinPack", SqlDbType.Int).Value = DGVPurcharsesTable.SelectedRows[0].Cells["UnitsinPack"].Value;
                    cmd.Parameters.Add("@StockPrice", SqlDbType.Float).Value = DGVPurcharsesTable.SelectedRows[0].Cells["StockPrice"].Value;
                    cmd.Parameters.Add("@SalePrice", SqlDbType.Float).Value = DGVPurcharsesTable.SelectedRows[0].Cells["SalePrice"].Value;
                    cmd.Parameters.Add("@DateofPurchase", SqlDbType.DateTime).Value = DGVPurcharsesTable.SelectedRows[0].Cells["DateofPurchase"].Value;

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Puchases Edited successfuly");

                }

                PopulatePurchases();
                RefillAllCmb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeletePurchases()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Purchases " +
                        "WHERE ProductID = @ProductID", conn);

                    cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = DGVPurcharsesTable.SelectedRows[0].Cells["ProductID"].Value;

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Puchases Deleted successfuly");
                    
                }

                PopulatePurchases();
                RefillAllCmb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int GetPurchProducts(int ProdId)
        {
            int TStoke;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT UnitsinPack,Quantity_Packs " +
                    "FROM Purchases " +
                    "WHERE ProductID = @ProductID", conn);

                cmd.Parameters.AddWithValue("@ProductID", ProdId);

                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                int units = int.Parse(row["UnitsinPack"].ToString());
                int packs = int.Parse(row["Quantity_Packs"].ToString());
                TStoke = units * packs;
            }
            return TStoke;
        }
        private void ClearPurchasesDetails()
        {
            purchProductName ="";
            purchCategory = "";
            purchQuatinty_packs = 0;
            purchUnitsInPack = 0; 
            purchStockPrice = 0;
            purchSalePrice = 0;

            TxtPurchaseProductName.Text = "";
            CmbPurchasesCategoy.Text = "";
            NUDPurchasesQuantity.Value = 1;
            NUDPurchasesUnitsInPack.Value = 1;
            TxtPurchasesStockPrice.Text = "";
            TxtPurchasesSalePrice.Text = "";
            DTPPurchaseDate.Value = DateTime.Now;
        }
        private void BtnAddToStock_Click(object sender, EventArgs e)
        {
            if (!( TxtPurchaseProductName.Text == "" | CmbPurchasesCategoy.Text == "" | TxtPurchasesSalePrice.Text == "" | TxtPurchasesStockPrice.Text ==""))
            {
                purchProductName = TxtPurchaseProductName.Text;
                purchCategory = CmbPurchasesCategoy.Text;
                purchQuatinty_packs = int.Parse(NUDPurchasesQuantity.Value.ToString());
                purchUnitsInPack = int.Parse(NUDPurchasesUnitsInPack.Value.ToString());
                purchStockPrice =float.Parse(TxtPurchasesStockPrice.Text);
                purchSalePrice = float.Parse(TxtPurchasesSalePrice.Text);
                purchDateOfPurchase = DateTime.Parse(DTPPurchaseDate.Text);

                AddPurchases();
                bool InStock = IsInStock(purchCategory, purchProductName);
                if (InStock)
                {
                    int OldStoke = GetOldStock(purchCategory, purchProductName);
                    int NewStoke = (purchQuatinty_packs * purchUnitsInPack) + OldStoke;
                    UpdateStock(purchCategory, purchProductName, NewStoke);
                }
                else
                {
                    AddStock(purchCategory, purchProductName, (purchQuatinty_packs * purchUnitsInPack));
                }
                ClearPurchasesDetails();
            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }
        }

        private void BtnPURCHASES_Delete_Click(object sender, EventArgs e)
        {
            int newStoke;
            int oldStoke;
            purchQuatinty_packs = int.Parse((DGVPurcharsesTable.SelectedRows[0].Cells["Quantity_Packs"].Value).ToString());
            purchUnitsInPack = int.Parse((DGVPurcharsesTable.SelectedRows[0].Cells["UnitsinPack"].Value).ToString());
            purchCategory = (DGVPurcharsesTable.SelectedRows[0].Cells["Category"].Value).ToString(); 
            purchProductName = (DGVPurcharsesTable.SelectedRows[0].Cells["Name"].Value).ToString();
            oldStoke = GetOldStock(purchCategory, purchProductName);
            newStoke = oldStoke -(purchQuatinty_packs* purchUnitsInPack);
            if (newStoke > 0)
            { 
                 UpdateStock(purchCategory, purchProductName, newStoke);
            }
            else if (newStoke == 0)
            {
                MessageBox.Show("Stock for this product is now empty \n" +
                        "Please consider restocking soon", "Empty Stock");
                DeleteStock(purchCategory, purchProductName);
            }
            else
            {
                MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
            }
            DeletePurchases();
            ClearPurchasesDetails();
        }

        private void BtnPURCHASES_Edit_Click(object sender, EventArgs e)
        {
            int newStoke;
            int oldStoke;
            purchQuatinty_packs = int.Parse((DGVPurcharsesTable.SelectedRows[0].Cells["Quantity_Packs"].Value).ToString());
            purchUnitsInPack = int.Parse((DGVPurcharsesTable.SelectedRows[0].Cells["UnitsinPack"].Value).ToString());
            purchCategory = (DGVPurcharsesTable.SelectedRows[0].Cells["Category"].Value).ToString();
            purchProductName = (DGVPurcharsesTable.SelectedRows[0].Cells["Name"].Value).ToString();
            oldStoke = GetOldStock(purchCategory, purchProductName);
            int ProdId = int.Parse((DGVPurcharsesTable.SelectedRows[0].Cells["ProductID"].Value).ToString());
            int totalPurchUnit = GetPurchProducts(ProdId);
            newStoke = oldStoke + ((purchQuatinty_packs * purchUnitsInPack) - totalPurchUnit);
            if (newStoke > 0)
            {
                UpdateStock(purchCategory, purchProductName, newStoke);
            }
            else if (newStoke == 0)
            {
                MessageBox.Show("Stock for this product is now empty \n" +
                        "Please consider restocking soon", "Empty Stock");
                DeleteStock(purchCategory, purchProductName);
            }
            else
            {
                MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
            }
            EditePurchases();
            ClearPurchasesDetails();
        }
        private void AddStock(string category, string prodName, int units)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Stocks (Category, Name,Quantity_Units) " +
                        "VALUES (@Category , @Name, @Quantity_Units)", conn);

                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Name", prodName);
                    cmd.Parameters.AddWithValue("@Quantity_Units", units);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Stock added successfuly");
                    ClearProductDetails();
                    ClearSalesDetails();
                    ClearPaymentDetailes();
                }

                PopulateStoke();
                RefillAllCmb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }
        private void UpdateStock(string category, string prodName, int units)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE  Stocks " +
                        "SET  Quantity_Units = @Quantity_Units " +
                        "WHERE Category = @Category AND Name = @Name", conn);

                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Name", prodName);
                    cmd.Parameters.AddWithValue("@Quantity_Units", units);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Stock Edited successfuly");

                }

                PopulateStoke();
                RefillAllCmb();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DeleteStock(string category, string prodName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Stocks " +
                        "WHERE Category = @Category AND Name = @Name", conn);

                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Name", prodName);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Stock Deleted successfuly");

                }

                PopulateStoke();
                RefillAllCmb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int GetOldStock(string category, string prodName)
        {
            int Stoke;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT Quantity_Units " +
                    "FROM Stocks " +
                    "WHERE Category = @Category AND Name = @Name", conn);

                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Name", prodName);

                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                Stoke = int.Parse(row["Quantity_Units"].ToString());
            }
            return Stoke;
        }

        private bool IsInStock(string category, string prodName)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand command = new SqlCommand(
                    "SELECT * " +
                    "FROM " +
                    "Stocks " +
                    "WHERE " +
                    "Category = @Category AND Name = @Name", con);

                command.Parameters.AddWithValue("@Category", category);
                command.Parameters.AddWithValue("@Name", prodName);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                con.Close();
                if (table.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
        private void SearchStoke(string searchText)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Stocks " +
                        "WHERE Category LIKE @searchText + '%' " +
                        "OR Name LIKE @searchText + '%'", con);
                    cmd.Parameters.AddWithValue("@searchText", searchText);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGVStokeTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GroupByCategory(string selectedCategory)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * " +
                        "FROM Stocks " +
                        "WHERE Category = @Category", con);
                    cmd.Parameters.AddWithValue("@Category", selectedCategory);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGVStokeTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void EditeSales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE  Sales " +
                        "SET Category = @Category, Name = @Name, Quantity_Units = @Quantity_Units, Price = @Price,  Datesold = @Datesold " +
                        "WHERE ProductID = @ProductID", conn);

                    cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = DGVSalesTable.SelectedRows[0].Cells["ProductID"].Value;
                    cmd.Parameters.Add("@Category", SqlDbType.VarChar).Value = DGVSalesTable.SelectedRows[0].Cells["Category"].Value;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = DGVSalesTable.SelectedRows[0].Cells["Name"].Value;
                    cmd.Parameters.Add("@Quantity_Units", SqlDbType.Int).Value = DGVSalesTable.SelectedRows[0].Cells["Quantity_Units"].Value;
                    cmd.Parameters.Add("@Price", SqlDbType.Float).Value = DGVSalesTable.SelectedRows[0].Cells["Price"].Value;
                    cmd.Parameters.Add("@Datesold", SqlDbType.DateTime).Value = DGVSalesTable.SelectedRows[0].Cells["Datesold"].Value;

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Sales Edited successfuly");

                }

                PopulatePurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteSales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Sales " +
                        "WHERE ProductID = @ProductID", conn);

                    cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = DGVSalesTable.SelectedRows[0].Cells["ProductID"].Value;

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Sales Deleted successfuly");

                }

                PopulateSales();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void AddSales(string category, string prodName,int units, float price)
        {
            try 
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Sales (Category, Name, Quantity_Units, Price, Datesold, Cashier) " +
                        "VALUES (@Category , @Name, @Quantity_Units, @Price, @Datesold, @Cashier)", conn);

                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Name", prodName);
                    cmd.Parameters.AddWithValue("@Quantity_Units", units);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Datesold", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Cashier", TillUser);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    // Message
                    MessageBox.Show("Sales added successfuly");
                    ClearProductDetails();
                    ClearSalesDetails();
                    ClearPaymentDetailes();
                }

                PopulateSales();
                PopulateTopSellingsChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private int GetSalesProductsUnits(int ProdId)
        {
            int TStoke;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT Quantity_Units " +
                    "FROM Sales " +
                    "WHERE ProductID = @ProductID", conn);

                cmd.Parameters.AddWithValue("@ProductID", ProdId);

                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable tbl = new DataTable();
                adpt.Fill(tbl);

                DataRow row = tbl.Rows[0];
                int units = int.Parse(row["Quantity_Units"].ToString());
                TStoke = units;
            }
            return TStoke;
        }
        private void BtnSalesAddToChart_Click(object sender, EventArgs e)
        {
            if (!(CmbSalesCategory.Text ==""| CmbSalesProducts.Text == "" ))
            {
                salesCategory = CmbSalesCategory.Text;
                salesProductName = CmbSalesProducts.Text;
                salesQuantity_units = int.Parse(NUDSalesQuality.Value.ToString());

                slsCategory.Add(salesCategory);
                slsProductName.Add(salesProductName);
                slsQuantity_units.Add(salesQuantity_units);
                slsMassPrice.Add(salesMassPrice);
                //Subracting the quantity of the product sold from the stock
                {
                    int OldStoke = GetOldStock(salesCategory, salesProductName);
                    int NewStoke = OldStoke - salesQuantity_units;
                    if (NewStoke < 15)
                    {
                        MessageBox.Show("Warning: Stock for this product is low \n" +
                            "Please consider restocking soon \n" +
                             (NewStoke).ToString() +" " + salesProductName +"(S) left", "Low Stock");
                    }
                    if (NewStoke > 0)
                    {
                        UpdateStock(salesCategory, salesProductName, NewStoke);
                    }
                    else if (NewStoke == 0)
                    {
                        MessageBox.Show("Stock for this product is now empty \n" +
                                "Please consider restocking soon", "Empty Stock");
                        DeleteStock(salesCategory, salesProductName);
                    }
                    else
                    {
                        MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
                    }
                }

                LstBxShopChart.Items.Add(salesProductName + "\t" + "× " + salesQuantity_units +"\t"+ "$ "+salesMassPrice );

                salesSubTotal += salesMassPrice;
                salesTax = salesTaxRate * salesSubTotal;
                salesDiscount += SalesDiscuont(salesQuantity_units, salesMassPrice); 
                salesTotal = salesSubTotal + salesTax - salesDiscount;

                LinklblSalesSubTotal.Text = "$ "+salesSubTotal.ToString();
                LinklblSalesTax.Text  = "$ " + salesTax.ToString();    
                LinklblSalesDiscount.Text = "$ " + salesDiscount.ToString();
                LinklblSalesTotal.Text = "$ " + salesTotal.ToString();

                ClearProductDetails();
            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }

        }
        private void BtnShpChtRemoveItems_Click(object sender, EventArgs e)
        {
            int index = LstBxShopChart.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Select a product");
            }
            else
            {


                salesSubTotal -= slsMassPrice[index];
                salesTax = salesTaxRate * salesSubTotal;
                salesDiscount -= SalesDiscuont(slsQuantity_units[index], slsMassPrice[index]);
                salesTotal = salesSubTotal + salesTax - salesDiscount;

                LinklblSalesSubTotal.Text = "$ " + salesSubTotal.ToString();
                LinklblSalesTax.Text = "$ " + salesTax.ToString();
                LinklblSalesDiscount.Text = "$ " + salesDiscount.ToString();
                LinklblSalesTotal.Text = "$ " + salesTotal.ToString();

                // Restoring the quantity of the product removed from the stock
                {
                    int OldStoke = GetOldStock(slsCategory[index], slsProductName[index]);
                    int NewStoke = OldStoke + slsQuantity_units[index];
                    UpdateStock(slsCategory[index], slsProductName[index], NewStoke);
                }

                LstBxShopChart.Items.RemoveAt(index);
                slsCategory.RemoveAt(index);
                slsProductName.RemoveAt(index);
                slsQuantity_units.RemoveAt(index);
                slsMassPrice.RemoveAt(index);
            }
        }
        private float SalesDiscuont(int units, float mprice)
        {
            float DiscountRate;
            float discount;
            if (units == 1)
            {
                DiscountRate = 0.00f;
            }
            else if (units > 9)
            {
                DiscountRate = 0.05f;
            }
            else if (units > 14)
            {
                DiscountRate = 0.10f;
            }
            else if (units > 25)
            {
                DiscountRate = 0.15f;
            }
            else
            {  DiscountRate = 0;}
               
                discount = DiscountRate * mprice;
            return discount;
            
        }
        private void ClearProductDetails()
        {
            CmbSalesCategory.Text = "";
            CmbSalesProducts.Text = "";
            NUDSalesQuality.Value = 1;
            LinklblSalesUnitPrice.Text = "$ 0.0";
            LinklblSalesMassPrice.Text = "$ 0.0";

             salesCategory = null;
             salesProductName =null;
             salesQuantity_units=0;
             salesUnitPrice=0;
             salesMassPrice=0;
        }
        private void ClearSalesDetails()
        {
            LinklblSalesSubTotal.Text = "$ 0.0";
            LinklblSalesTax.Text = "$ 0.0";
            LinklblSalesTotal.Text = "$ 0.0";
            LinklblSalesDiscount.Text = "$ 0.0";

             salesTax=0;
             salesTaxRate = 0.08f;
             salesDiscount=0;
             salesSubTotal=0;
             salesTotal=0;
          
        }
        private void ClearPaymentDetailes()
        {
            TxtSalesAmountPaid.Text = "0";
            TxtSalesChange.Text = "0";
            TxtSalesChangePaid.Text = "0";

             salesAmountPaid=0;
             salesChange=0;
             salesChangePaid=0;
        }
        private void LnkLstViewChart_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlSALES_ShopChart.BringToFront();
        }

        private void LnkLstProductDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PnlSALES_ProductDetailes.BringToFront();
        }
      
        private void CmbSalesProducts_SelectionChangeCommitted(object sender, EventArgs e)
        {
              isTextChangedBySelection = true;
        }
        private void CmbSalesProducts_TextChanged(object sender, EventArgs e)
        {
           if (isTextChangedBySelection)
            {
                salesProductName = CmbSalesProducts.Text;
                salesUnitPrice = GetSalePrice();
                salesMassPrice = salesUnitPrice;
                LinklblSalesUnitPrice.Text = "$ " + salesUnitPrice.ToString();
                LinklblSalesMassPrice.Text = "$ " + salesMassPrice.ToString();
                isTextChangedBySelection = false;
            }
        }
       
        private void NUDSalesQuality_ValueChanged(object sender, EventArgs e)
        {
            salesMassPrice= salesUnitPrice * float.Parse(NUDSalesQuality.Value.ToString());
            LinklblSalesMassPrice.Text = "$ " + salesMassPrice.ToString();
        }
       

        private void TxtSalesAmountPaid_TextChanged(object sender, EventArgs e)
        {
            TxtSalesChange.Text = (float.Parse(TxtSalesAmountPaid.Text) - salesTotal).ToString();
        }
        private void AddAllToSales()
        {

            int index = slsProductName.Count;

            for (int i = 0; i < index; i++)
            {
                AddSales(slsCategory[i], slsProductName[i], slsQuantity_units[i], slsMassPrice[i]);
            }

            slsCategory.Clear();
            slsProductName.Clear();
            slsQuantity_units.Clear();
            slsMassPrice.Clear();
        }
        private void BtnPayCash_Click(object sender, EventArgs e)
        {

            if(!(TxtSalesAmountPaid.Text==""|TxtSalesChange.Text==""|TxtSalesChangePaid.Text=="" | salesTotal > float.Parse(TxtSalesAmountPaid.Text)))
            {
                salesChangePaid = float.Parse(TxtSalesChangePaid.Text);
                salesChange = float.Parse(TxtSalesChange.Text);
                salesAmountPaid = float.Parse(TxtSalesAmountPaid.Text);
                if (salesChangePaid < salesChange)
                {
                    MessageBox.Show("Enter the following details to Deposite your change");
                    transactionType = "DEPOSITE";
                    PnlCustomerDetails.BringToFront();
                }
                else if (salesChangePaid > salesChange)
                {
                    MessageBox.Show("Change is too much");
                }
                else
                {
                    AddAllToSales();
                }

            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }
        }
        private void BtnPayWithdraw_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enter the following details to Withdraw from your Account");
            transactionType = "WITHDRAW";
            PnlCustomerDetails.BringToFront();
        }
        private void TxtSalesChange_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void TxtSalesChangePaid_Leave(object sender, EventArgs e)
        {
            
        }

        private void CmbSalesCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isTextChangedBySelection = true;
        }

        private void CmbSalesCategory_TextChanged(object sender, EventArgs e)
        {
            if (isTextChangedBySelection) 
                {
                isTextChangedBySelection = false;
                salesCategory = CmbSalesCategory.Text;
                FillCmbSalesProducts();
                CmbSalesProducts.SelectedIndex = -1;
            }
        }

        private void BtnSALES_Edit_Click(object sender, EventArgs e)
        {

            int newStoke;
            int oldStoke;
            salesQuantity_units = int.Parse((DGVSalesTable.SelectedRows[0].Cells["Quantity_Units"].Value).ToString());
            salesCategory = (DGVSalesTable.SelectedRows[0].Cells["Category"].Value).ToString();
            salesProductName = (DGVSalesTable.SelectedRows[0].Cells["Name"].Value).ToString();

            oldStoke = GetOldStock(salesCategory, salesProductName);
            int ProdId = int.Parse((DGVSalesTable.SelectedRows[0].Cells["ProductID"].Value).ToString());
            int totalSalesUnit = GetSalesProductsUnits(ProdId);
            newStoke = oldStoke - ((salesQuantity_units) - totalSalesUnit);
            if (newStoke > 0)
            {
                UpdateStock(salesCategory, salesProductName, newStoke);
            }
            else if (newStoke == 0)
            {
                MessageBox.Show("Stock for this product is now empty \n" +
                        "Please consider restocking soon", "Empty Stock");
                DeleteStock(salesCategory, salesProductName);
            }
            else
            {
                MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
            }

            EditeSales();
        }
        
        private void BtnSALES_Delete_Click(object sender, EventArgs e)
        {
            int newStoke;
            int oldStoke;

            salesQuantity_units = int.Parse((DGVSalesTable.SelectedRows[0].Cells["Quantity_Units"].Value).ToString());
            salesCategory = (DGVSalesTable.SelectedRows[0].Cells["Category"].Value).ToString();
            salesProductName = (DGVSalesTable.SelectedRows[0].Cells["Name"].Value).ToString();
            oldStoke = GetOldStock(salesCategory, salesProductName);
            newStoke = oldStoke + (salesQuantity_units);
            if (newStoke > 0)
            {
                UpdateStock(salesCategory,salesProductName, newStoke);
            }
            else if (newStoke == 0)
            {
                MessageBox.Show("Stock for this product is now empty \n" +
                        "Please consider restocking soon", "Empty Stock");
                DeleteStock(salesCategory, salesProductName);
            }
            else
            {
                MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
            }

            DeleteSales();
            ClearSalesDetails();
        }

        private void CmbPurchasesCategoy_TextChanged(object sender, EventArgs e)
        {
            if (isTextChangedBySelection)
            {
                isTextChangedBySelection = false;

            }
        }

        private void CmbPurchasesCategoy_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isTextChangedBySelection = true;
        }

        private void CmbGrpCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isTextChangedBySelection = true;
        }

        private void CmbGrpCategory_TextChanged(object sender, EventArgs e)
        {
            if(isTextChangedBySelection)
            {     
                isTextChangedBySelection = false;
                GroupByCategory(CmbGrpCategory.Text);
            }
        }

        private void TxtSrchName_TextChanged(object sender, EventArgs e)
        {
            SearchStoke(TxtSrchName.Text);
        }

        private void CmbExpenseCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isTextChangedBySelection = true;
        }

        private void CmbExpenseCategory_TextChanged(object sender, EventArgs e)
        {
            if (isTextChangedBySelection)
            {
                isTextChangedBySelection = false;
                salesCategory = CmbExpenseCategory.Text;
                FillCmbExpenseProduct();
                CmbExpenseProduct.SelectedIndex = -1;
            }
        }

        private void CmbExpenseProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isTextChangedBySelection = true;
        }

        private void CmbExpenseProduct_TextChanged(object sender, EventArgs e)
        {
            if(isTextChangedBySelection)
            {
                isTextChangedBySelection = false;
                salesProductName = CmbExpenseProduct.Text;
                salesUnitPrice = GetSalePrice();

            }
        }
        private void ClearExpenseDetails()
        {
            CmbExpenseCategory.Text = "";
            CmbExpenseProduct.Text = "";
            TxtExpenseDescription.Text = "";
            salesCategory = null;
            salesProductName = null;
            salesUnitPrice = 0;
        }
        private void AddExpense(string category, string prodName,String Discription, float price)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO SalesExpenses (Category, Product, Discription, ExpenseDate, ExpCost, Cashier) " +
                        "VALUES (@Category , @Product, @Discription, @ExpenseDate, @ExpCost, @Cashier)", conn);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Product", prodName);
                    cmd.Parameters.AddWithValue("@Discription",Discription );
                    cmd.Parameters.AddWithValue("@ExpenseDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ExpCost", price);
                    cmd.Parameters.AddWithValue("@Cashier", TillUser);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    // Message
                    MessageBox.Show("Expense added successfuly");
                    ClearProductDetails();
                    ClearSalesDetails();
                    ClearPaymentDetailes();
                }
                PopulateExpenses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BtnSubmitExpense_Click(object sender, EventArgs e)
        {
            if (!(salesCategory == null | salesProductName == null | salesUnitPrice == 0| TxtExpenseDescription.Text==null))
            {
               
                int oldStoke = GetOldStock(salesCategory, salesProductName);
                int newStoke = oldStoke - 1;
                if (newStoke > 0)
                {
                    UpdateStock(salesCategory, salesProductName, newStoke);
                    AddExpense(salesCategory, salesProductName, TxtExpenseDescription.Text, salesUnitPrice);
                }
                else if (newStoke == 0)
                 {
                    MessageBox.Show("Stock for this product is now empty \n" +
                            "Please consider restocking soon", "Empty Stock");
                    DeleteStock(salesCategory, salesProductName);
                    AddExpense(salesCategory, salesProductName, TxtExpenseDescription.Text, salesUnitPrice);
                }
                else
                {
                    MessageBox.Show("Request is Greater than avillabe Stock", "Over query");
                }

                ClearExpenseDetails();
            }
            else
            {
                MessageBox.Show("Enter all cridentials", "Missing Information");
            }
           
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void BtnSeeFullStockListing_Click(object sender, EventArgs e)
        {
            PnlStokeTab.BringToFront();
        }

        private void PopulateLowStock()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Stocks " +
                        "WHERE Quantity_Units < 15 ", con);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    DGVLowStockTable.DataSource = dt;
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        private void PopulateTopSellingsChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql ="";
                    if (CmbTopSellingsDue.SelectedIndex == 0)
                    {
                        sql =
                    "SELECT TOP 10 " +
                    "Name, " +
                    "SUM(Quantity_Units) AS TotalUnitsSold " +
                    "FROM Sales " +
                    "WHERE CAST(Datesold AS DATE) = CAST(GETDATE() AS DATE) " +
                    "GROUP BY Name " +
                    "ORDER BY TotalUnitsSold DESC;";
                    }
                    else if (CmbTopSellingsDue.SelectedIndex == 1)
                    {
                        sql =
                      "SELECT TOP 10 " +
                      "Name, " +
                      "SUM(Quantity_Units) AS TotalUnitsSold " +
                      "FROM Sales " +
                      "WHERE DATEPART(WEEK, Datesold) = DATEPART(WEEK, GETDATE()) " +
                      "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) " +
                      "GROUP BY Name " +
                      "ORDER BY TotalUnitsSold DESC;";
                    }
                    else if (CmbTopSellingsDue.SelectedIndex == 2)
                    {
                        sql =
                      "SELECT TOP 10 " +
                      "Name, " +
                      "SUM(Quantity_Units) AS TotalUnitsSold " +
                      "FROM Sales " +
                      "WHERE DATEPART(MONTH, Datesold) = DATEPART(MONTH, GETDATE()) " +
                      "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) " +
                      "GROUP BY Name " +
                      "ORDER BY TotalUnitsSold DESC;";
                    }
                    else if (CmbTopSellingsDue.SelectedIndex == 3)
                    {
                        sql =
                       "SELECT TOP 10 " +
                       "Name, " +
                       "SUM(Quantity_Units) AS TotalUnitsSold " +
                       "FROM Sales " +
                       "WHERE DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) " +
                       "GROUP BY Name " +
                       "ORDER BY TotalUnitsSold DESC;";
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Clear old series
                    ChrtTopSellings.Series.Clear();

                    // Create a new series
                    Series series = new Series("Product");
                    series.ChartType = SeriesChartType.Column; // vertical bars
                    series.Color = System.Drawing.Color.DarkRed;
                    series.ToolTip = "#VALY";

                    // Bind DataTable rows to chart
                    foreach (DataRow row in dt.Rows)
                    {
                        string productName = row["Name"].ToString();
                        int totalUnits = Convert.ToInt32(row["TotalUnitsSold"]);
                        series.Points.AddXY(productName, totalUnits);
                    }

                    // Add series to chart
                    ChrtTopSellings.Series.Add(series);

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateSalesSummaryChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "";
                    string Tsqt = "";
                    if (CmbSalesSummaryDue.SelectedIndex == 0)
                    {
                        sql =
                    "SELECT " +
                    "CAST(Datesold AS DATE) AS SaleDate, " +
                    "SUM(Price) AS TotalSales, " +
                    "COUNT(*) AS NumberOfTransactions " +
                    "FROM Sales " +
                    "WHERE DATEPART(WEEK, Datesold) = DATEPART(WEEK, GETDATE()) " +
                    "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) " +
                    "GROUP BY CAST(Datesold AS DATE) " +
                    "ORDER BY SaleDate;";
                        Tsqt =
                    "SELECT " +
                    "SUM(Price) AS TotalSales, " +
                    "FROM Sales " +
                    "WHERE DATEPART(WEEK, Datesold) = DATEPART(WEEK, GETDATE()) " +
                    "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) ";
                    }
                    else if (CmbSalesSummaryDue.SelectedIndex == 1)
                    {
                        sql =
                     "SELECT " +
                     "DATEPART(WEEK, Datesold) AS WeekNumber, " +
                     "SUM(Price) AS TotalSales, " +
                     "COUNT(*) AS NumberOfTransactions " +
                     "FROM Sales " +
                     "WHERE DATEPART(MONTH, Datesold) = DATEPART(MONTH, GETDATE()) " +
                     "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) " +
                     "GROUP BY DATEPART(WEEK, Datesold) " +
                     "ORDER BY WeekNumber;";

                        Tsqt =
                     "SELECT " +
                     "SUM(Price) AS TotalSales, " +
                     "FROM Sales " +
                     "WHERE DATEPART(MONTH, Datesold) = DATEPART(MONTH, GETDATE()) " +
                     "AND DATEPART(YEAR, Datesold) = DATEPART(YEAR, GETDATE()) ";
                    }
                    else if (CmbSalesSummaryDue.SelectedIndex == 2)
                    {
                        sql =
                     "SELECT " +
                     "DATEPART(MONTH, Datesold) AS MonthNumber, " +
                     "DATENAME(MONTH, Datesold) AS MonthName, " +
                     "SUM(Price) AS TotalSales, " +
                     "COUNT(*) AS NumberOfTransactions " +
                     "FROM Sales " +
                     "WHERE DATEPART(YEAR, Datesold) = DATEPART(YEAR, " +
                     "GETDATE()) " +
                     "GROUP BY DATEPART(MONTH, Datesold), " +
                     "DATENAME(MONTH, Datesold) " +
                     "ORDER BY MonthNumber;";

                        Tsqt =
                     "SELECT " +
                     "SUM(Price) AS TotalSales, " +
                     "FROM Sales " +
                     "WHERE DATEPART(YEAR, Datesold) = DATEPART(YEAR, " +
                     "GETDATE()) ";
                    }
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    SqlDataAdapter Tadapter = new SqlDataAdapter(Tsqt, con);
                    DataTable Tdt = new DataTable();
                    adapter.Fill(Tdt);

                    float TotalSales = 0;
                    foreach (DataRow Trow in Tdt.Rows)
                    {
                       TotalSales += float.Parse(Trow["TotalSales"].ToString());
                    }
                    LinkLblTotalSales.Text = TotalSales.ToString();

                    // Clear old series
                    ChrtSalesSummaryDue.Series.Clear(); 

                    // Create two series
                    Series salesSeries = new Series("TotalSales");
                    salesSeries.ChartType = SeriesChartType.Column;
                    salesSeries.ChartArea = "ChartArea1";
                    salesSeries.Color = System.Drawing.Color.DarkRed;
                    salesSeries.ToolTip = "#VALY";

                    Series transactionsSeries = new Series("NumberOfTransactions");
                    transactionsSeries.ChartType = SeriesChartType.Column;
                    transactionsSeries.ChartArea = "ChartArea1";
                    transactionsSeries.Color = System.Drawing.Color.Gold;
                    transactionsSeries.ToolTip = "#VALY";
                    // Bind data
                    foreach (DataRow row in dt.Rows)
                    {
                        string xValue ="";
                        if (CmbSalesSummaryDue.SelectedIndex == 0)
                            xValue = Convert.ToDateTime(row["SaleDate"]).ToShortDateString();
                        else if (CmbSalesSummaryDue.SelectedIndex == 1)
                            xValue = "Week " + row["WeekNumber"].ToString();
                        else if (CmbSalesSummaryDue.SelectedIndex == 2)
                            xValue = row["MonthName"].ToString();

                        salesSeries.Points.AddXY(xValue, Convert.ToDecimal(row["TotalSales"]));
                        transactionsSeries.Points.AddXY(xValue, Convert.ToInt32(row["NumberOfTransactions"]));
                    }

                    ChrtSalesSummaryDue.ChartAreas[0].AxisX.Interval = 1; 
                    ChrtSalesSummaryDue.ChartAreas[0].AxisX.IsMarginVisible = true; 
                    ChrtSalesSummaryDue.ChartAreas[0].Area3DStyle.Enable3D = false; // optional

                    // This property ensures columns are grouped instead of overlapping
                    ChrtSalesSummaryDue.ChartAreas[0].AxisX.MajorGrid.Enabled = false; 
                    ChrtSalesSummaryDue.ChartAreas[0].AxisY.MajorGrid.Enabled = false; 
                    
                   

                    // Add series to chart
                    ChrtSalesSummaryDue.Series.Add(salesSeries);
                    ChrtSalesSummaryDue.Series.Add(transactionsSeries);

                    //ChrtSalesSummaryDue.ChartAreas[0].AxisX.Title = "Period"; // Day, Week, or Month
                    //ChrtSalesSummaryDue.ChartAreas[0].AxisX.Interval = 1;

                    // After binding your series
                    var area = ChrtSalesSummaryDue.ChartAreas[0];

                    // Let the chart auto-scale based on data
                    area.RecalculateAxesScale();

                    //// OR explicitly set the max based on your dataset
                    //decimal maxSales = dt.AsEnumerable().Max(r => r.Field<decimal>("TotalSales"));
                    //int maxTransactions = dt.AsEnumerable().Max(r => r.Field<int>("NumberOfTransactions"));

                    //// Pick the larger of the two for a shared axis
                    //double maxValue = Math.Max((double)maxSales, maxTransactions);

                    //// Add a margin so bars don’t touch the top
                    //area.AxisY.Maximum = maxValue * 1.2;
                    //area.AxisY.Minimum = 0;


                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateFinance()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    int year = TxtGrphYear.Text == "" ? DateTime.Now.Year : int.Parse(TxtGrphYear.Text);
                    string sql =
                       "TRUNCATE TABLE Finance; " +
                       "DECLARE @Year INT = "+year+"; " +
                    "INSERT INTO Finance(Profit, ProjectedProfit, Expenses, [NetProfit(%)], [Date]) " +
                    "SELECT " +
                       //-- Profit
                       "SUM(s.Price) " +
                         "- SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack)) AS Profit, " +

                       //--Projected Profit
                       " (SUM(s.Price) + ISNULL(SUM(se.ExpCost), 0)) " +
                         " - SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack)) AS ProjectedProfit, " +

                        //--Expenses
                        "ISNULL(SUM(se.ExpCost), 0) AS Expenses, " +


                        //--Net Profit Percentage
                        "( " +
                          "(SUM(s.Price) " +
                            "-SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack))) " +
                          "/ NULLIF(SUM(p.StockPrice), 0) " +
                        ") *100 AS NetProfitPercentage, " +

                       //--Date(weekly interval)
                       "DATEADD(WEEK, DATEDIFF(WEEK, 0, s.Datesold), 0) AS[Date] " +
                    "FROM Sales s " +
                    "JOIN Purchases p ON s.Name = p.Name " +
                    "LEFT JOIN SalesExpenses se ON s.Name = se.Product " +
                    "WHERE DATEPART(YEAR, s.Datesold) = @Year " +
                    "GROUP BY DATEADD(WEEK, DATEDIFF(WEEK, 0, s.Datesold), 0) ";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void PopulateFinanceViewChart()
        {
            try
            {
                PopulateFinance(); // ensures Finance table is up-to-date

                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();
                    string sql = "SELECT * FROM Finance ORDER BY Date;";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // --- Chart 1: Financial Overview ---
                    ChrtFinancialView.Series.Clear();

                    Series profitSeries = new Series("Profit");
                    profitSeries.ChartType = SeriesChartType.Line;
                    profitSeries.Color = System.Drawing.Color.DarkRed;
                    profitSeries.ToolTip = "Profit: #VALY"; 

                    Series expenseSeries = new Series("Expense");
                    expenseSeries.ChartType = SeriesChartType.Line;
                    expenseSeries.Color = System.Drawing.Color.Goldenrod;
                    expenseSeries.ToolTip = "Expense: #VALY"; 

                    Series projectedSeries = new Series("Projected Profit");
                    projectedSeries.ChartType = SeriesChartType.Line;
                    projectedSeries.Color = System.Drawing.Color.Gray;
                    projectedSeries.ToolTip = "Projected: #VALY"; 


                    foreach (DataRow row in dt.Rows)
                    {
                        string weekLabel = Convert.ToDateTime(row["Date"]).ToShortDateString();

                        profitSeries.Points.AddXY(weekLabel, Convert.ToDecimal(row["Profit"]));
                        expenseSeries.Points.AddXY(weekLabel, Convert.ToDecimal(row["Expenses"]));
                        projectedSeries.Points.AddXY(weekLabel, Convert.ToDecimal(row["ProjectedProfit"]));
                    }

                    ChrtFinancialView.Series.Add(profitSeries);
                    ChrtFinancialView.Series.Add(expenseSeries);
                    ChrtFinancialView.Series.Add(projectedSeries);

                    // --- Chart 2: Net Profit % ---
                    ChrtNetProfitView.Series.Clear();

                    Series netProfitSeries = new Series("NetProfit%");
                    netProfitSeries.ChartType = SeriesChartType.Spline;
                    netProfitSeries.Color = System.Drawing.Color.Blue;
                    netProfitSeries.ToolTip = "Net Profit %: #VALY%";

                    foreach (DataRow row in dt.Rows)
                    {
                        string weekLabel = Convert.ToDateTime(row["Date"]).ToShortDateString();
                        netProfitSeries.Points.AddXY(weekLabel, Convert.ToDecimal(row["NetProfit(%)"]));
                    }

                    ChrtNetProfitView.Series.Add(netProfitSeries);

                    // Axis formatting
                    ChrtFinancialView.ChartAreas[0].AxisX.Title = "Week (Monday)";
                    ChrtFinancialView.ChartAreas[0].AxisY.Title = "Amount ($)";
                    ChrtFinancialView.ChartAreas[0].AxisY.LabelStyle.Format = "C0";

                    ChrtNetProfitView.ChartAreas[0].AxisX.Title = "Week (Monday)";
                    ChrtNetProfitView.ChartAreas[0].AxisY.Title = "Net Profit %";


                    // After binding your series
                    var area = ChrtFinancialView.ChartAreas[0];

                    // chart auto-scale 
                    area.RecalculateAxesScale();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbTopSellingsDue_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateTopSellingsChart();
        }

        private void CmbSalesSummaryDue_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateSalesSummaryChart();
        }

        private void BtnPlotFinancialGraph_Click(object sender, EventArgs e)
        {
            PopulateFinanceViewChart();
        }

        private void PnlDashboardTab_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}
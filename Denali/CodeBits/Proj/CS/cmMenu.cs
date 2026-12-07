/*****************************************************************************
 *
 *  (C) Copyright 2003-2026 Cougar Mountain Software
 *  All Rights reserved.
 *
 *  This program is an unpublished copyrighted work which is proprietary to
 *  Cougar Mountain Software and contains confidential information that is not
 *  to be reproduced or disclosed to any other person or entity without prior
 *  written consent from Cougar Mountain Software in each and every instance.
 *
 *  WARNING:  Unauthorized reproduction of this program as well as
 *  unauthorized preparation of derivative works based upon the program or
 *  distribution of copies by sale, rental, lease or lending are violations
 *  of federal copyright laws and state trade secret laws, punishable by
 *  civil and criminal penalties.
 *
 * initial code - bknuff
 ******************************************************************************/

// Ignore Spelling: rmib Finc

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.AlternateMaximizingMDI;
using CMCommon.Enumerators;
using CMCommon.Interfaces;
using CMCommon.Utilities;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.UI;
//RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR
using System.Data;
using System.IO;

namespace CMCommon.BaseForms
{
    /// <summary>
    /// Helper objects to create global menu items
    /// </summary>
    public class cmMenu
        : IDisposable
    {
        #region Construction/Destruction =========================================

        /// <summary>
        /// cmMenu Constructor
        /// </summary>
        /// <param name="baseMain">The base main.</param>
        /// <param name="mainMenu">The main menu.</param>
        public cmMenu(
            AltMaxDock baseMain,
            RadMenu mainMenu)
        {
            BaseMain = baseMain;
            MainMenu = mainMenu;
            si.ApplicationSettings.CultureChanged += UpdateUI;
        }

        /// <summary>
        /// Releases unmanaged resources and performs other cleanup operations before the
        /// <see cref="cmMenu"/> is reclaimed by garbage collection.
        /// </summary>
        ~cmMenu()
        {
            if (!si.IsDisposed)
                si.ApplicationSettings.CultureChanged -= UpdateUI;
        }

        #endregion

        #region Public Methods ===================================================

        /// <summary>
        /// Build File, Window, Help and Developer menus and insert global items into Options menu
        /// </summary>
        /// <param name="radObject_ModuleDropDownOpening">The RAD object_ drop down opening.</param>
        /// <param name="radObject_MouseClick">The RAD object_ mouse click.</param>
        public void BuildGlobalMenus(
            EventHandler radObject_ModuleDropDownOpening,
            EventHandler radObject_MouseClick)
        {
            // build main menu items File, Window, Help and Developer
            CompleteMainMenu();            
            try
            {
                foreach (RadMenuItemBase rmib in MainMenu.Items)
                {
                    RadMenuItem mnu = rmib as RadMenuItem;
                    if (mnu != null)
                    {
                        switch (mnu.Name)
                        {
                            case "mnuFile": BuildFileMenu(mnu, radObject_ModuleDropDownOpening, radObject_MouseClick); break;
                            case "mnuOptions": BuildOptionsMenu(mnu); break;
                            case "mnuWindow": BuildWindowMenu(mnu); break;
                            case "mnuHelp": BuildHelpMenu(mnu); break;                            
                            case "mnuDeveloper": BuildDeveloperMenu(mnu); break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
        }

        /// <summary>
        /// initialize main menu
        /// </summary>
        /// <param name="radObject_MouseEnter">The RAD object_ mouse enter.</param>
        /// <param name="radObject_MouseLeave">The RAD object_ mouse leave.</param>
        /// <param name="radObject_MouseClick">The RAD object_ mouse click.</param>
        public void InitializeUI(
            EventHandler radObject_MouseEnter,
            EventHandler radObject_MouseLeave,
            EventHandler radObject_MouseClick)
        {
            try
            {
                CMUIHelper.UpdateMenuItemText(MainMenu, _menuSizeIcon);

                foreach (RadMenuItemBase rmiTopLevel in MainMenu.Items)
                {
                    RadMenuItem topLevel = rmiTopLevel as RadMenuItem;
                    topLevel.Font = new Font("Arial", 8.25f, FontStyle.Regular);

                    // wire up the mouse enter and mouse leave for the menu item
                    topLevel.MouseEnter += new EventHandler(radObject_MouseEnter);
                    topLevel.MouseLeave += new EventHandler(radObject_MouseLeave);

                    // individual events and menu text for the entire menu will be processed here
                    // this is a recursive call function so sub levels are handled
                    UpdateMenuInformation(rmiTopLevel, radObject_MouseEnter, radObject_MouseLeave, radObject_MouseClick);
                }
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Update menu when company selected or user is changed
        /// </summary>
        public void UpdateMenuAtLogin()
        {
            try
            {
                mnuAP.Enabled = si.UserRight.AP.ModuleEnabled;
                mnuAR.Enabled = si.UserRight.AR.ModuleEnabled;
                mnuBR.Enabled = si.UserRight.BR.ModuleEnabled;
                mnuGL.Enabled = si.UserRight.GL.ModuleEnabled;
                mnuIN.Enabled = si.UserRight.IN.ModuleEnabled;
                // PBI 29724 jhicks 08/20/2015 added module level security for job cost
                mnuJC.Enabled = si.UserRight.JC.ModuleEnabled;
                mnuPO.Enabled = si.UserRight.PO.ModuleEnabled;
                mnuSA.Enabled = si.UserRight.SA.ModuleEnabled;
                mnuPR.Enabled = si.UserRight.PR.ModuleEnabled;
                mnuCT.Enabled = si.UserRight.CT.ModuleEnabled;
                mnuDtails.Enabled = si.UserRight.Dtails.ModuleEnabled;
                //DD - 06/30/2026 - Bug 66634 - Fixed CougarDtails dashboard menu and icon be disabled
                mnuFincDash.Enabled = si.ModulesInstalled.GeneralLedger.IsUsable && si.UserRight.Dtails.FinancialDashboard;
                mnuSaleDash.Enabled = si.ModulesInstalled.SalesEntry.IsUsable && si.UserRight.Dtails.SalesDashboard;

                // show/hide module menu items based on installation & licensing
                UpdateMenusModuleInstalled();
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Returns toggle state (checked/unchecked state) of a DisplayToolbar or StatusBar menuitem
        /// </summary>
        /// <param name="tagID">The tag ID.</param>
        /// <returns></returns>
        public ToggleState GetMenuItemCheckedState(string tagID)
        {
            switch (tagID)
            {
                case "IDS_STAY_IN_ADDMODE":
                    return mnuStayInAddMode.ToggleState;
                case "IDS_DISPLAY_TOOLBAR":
                    return mnuDisplayToolbar.ToggleState;
                case "IDS_DISPLAY_STATUSBAR":
                    return mnuDisplayStatusBar.ToggleState;
            }
            return ToggleState.Indeterminate;
        }

        #endregion

        #region Private Methods ==================================================

        #region Main MenuItems ===================================================

        /// <summary>
        /// Completes the main menu by adding Window, Help and Developer main menus
        /// </summary>
        private void CompleteMainMenu()
        {
            mnuFile = new RadMenuItem("mnuFile", "IDS_FILE_MNU");
            mnuWindow = new RadMenuItem("mnuWindow", "IDS_WINDOW");
            mnuHelp = new RadMenuItem("mnuHelp", "IDS_HELP_MENU");
            mnuDeveloper = new RadMenuItem("mnuDeveloper", "IDS_DEVELOPER");
            //RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR
            mnuCustomMenu = new RadMenuItem("mnuCustomMenu", "IDS_CUSTOM_OPTIONS");
            
            AddMenu(mnuFile);
            AddMenu(mnuWindow);
            AddMenu(mnuHelp);
            if (si.ApplicationSettings.DeveloperMode)
                AddMenu(mnuDeveloper);
            //RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR
            AddMenu(mnuCustomMenu);
            mnuCustomMenu.Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            
            mnuWindow.MdiList = true;
        }

        #endregion

        #region File Menu ========================================================

        /// <summary>
        /// Builds the file menu.
        /// </summary>
        /// <param name="mnuItemFile">The mnu file.</param>
        /// <param name="radObject_ModuleDropDownOpening">The RAD object_ drop down opening.</param>
        /// <param name="radObject_MouseClick">The RAD object_ mouse click.</param>
        private void BuildFileMenu(
            RadMenuItem mnuItemFile,
            EventHandler radObject_ModuleDropDownOpening,
            EventHandler radObject_MouseClick)
        {
            mnuAP = new RadMenuItem("AP", "IDS_MODULE_AP | IDS_MODULE_AP");
            mnuAR = new RadMenuItem("AR", "IDS_MODULE_AR | IDS_MODULE_AR");
            mnuBR = new RadMenuItem("BR", "IDS_MODULE_BR | IDS_MODULE_BR");
            mnuGL = new RadMenuItem("GL", "IDS_MODULE_GL | IDS_MODULE_GL");
            mnuIN = new RadMenuItem("IN", "IDS_MODULE_IN | IDS_MODULE_IN");
            mnuJC = new RadMenuItem("JC", "IDS_MODULE_JC | IDS_MODULE_JC");
            mnuPO = new RadMenuItem("PO", "IDS_MODULE_PO | IDS_MODULE_PO");
            mnuSA = new RadMenuItem("SA", "IDS_MODULE_SA | IDS_MODULE_SA");
            mnuPR = new RadMenuItem("PR", "IDS_MODULE_PR | IDS_MODULE_PR");
            mnuCT = new RadMenuItem("CT", "IDS_MODULE_CT | IDS_MODULE_CT");
            mnuDenaliBI = new RadMenuItem("DenaliBI", "IDS_MENU_DENALIBI | IDS_DENALI_BI");
            mnuDtails = new RadMenuItem("Dtails", "IDS_MODULE_DTAILS | IDS_MODULE_DTAILS");
            mnuFincDash = new RadMenuItem("FDash", "IDS_FINANCIAL_DASHBOARD | IDS_FINANCIAL_DASHBOARD");
            mnuSaleDash = new RadMenuItem("SDash", "IDS_SALES_DASHBOARD | IDS_SALES_DASHBOARD");
            mnuExit = new RadMenuItem("Exit", "IDS_EXIT | IDS_EXIT");
            mnuSeparator1 = new RadMenuSeparatorItem();
            mnuSeparator2 = new RadMenuSeparatorItem();

            AddMenuItem(mnuItemFile, mnuAP, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuAR, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuBR, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuGL, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuIN, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuJC, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuPO, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuPR, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuSA, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuCT, radObject_ModuleDropDownOpening);
            mnuItemFile.Items.Add(mnuSeparator1);
            AddMenuItem(mnuItemFile, mnuDenaliBI, radObject_ModuleDropDownOpening);
            AddMenuItem(mnuItemFile, mnuDtails);
            AddMenuItem(mnuDtails, mnuFincDash);
            AddMenuItem(mnuDtails, mnuSaleDash);
            mnuItemFile.Items.Add(mnuSeparator2);
            AddMenuItem(mnuItemFile, mnuExit);
            mnuCT.Click += new EventHandler(radObject_MouseClick);
            mnuDenaliBI.Click += new EventHandler(radObject_MouseClick);
            mnuExit.Click += new EventHandler(radObject_MouseClick);
        }

        #endregion

        #region Options Menu =====================================================

        /// <summary>
        /// Builds the options menu.
        /// </summary>
        /// <param name="mnuOptions">The mnu options.</param>
        private void BuildOptionsMenu(
            RadMenuItem mnuOptions)
        {
            mnuStayInAddMode = new RadMenuItem("mnuStayInAddMode", "IDS_STAY_IN_ADDMODE | IDS_STAY_IN_ADDMODE");
            mnuDisplayToolbar = new RadMenuItem("mnuDisplayToolbar", "IDS_DISPLAY_TOOLBAR | IDS_DISPLAY_TOOLBAR");
            mnuDisplayStatusBar = new RadMenuItem("mnuDisplayStatusBar", "IDS_DISPLAY_STATUSBAR | IDS_DISPLAY_STATUSBAR");
            mnuSeparator3 = new RadMenuSeparatorItem();

            InsertCheckboxMenuItem(mnuOptions, mnuStayInAddMode, 1, true);
            InsertCheckboxMenuItem(mnuOptions, mnuDisplayToolbar, 2, true);
            InsertCheckboxMenuItem(mnuOptions, mnuDisplayStatusBar, 3, true);
            mnuOptions.Items.Insert(4, mnuSeparator3);
        }

        #endregion

        #region Window Menu ======================================================

        /// <summary>
        /// Builds the window menu.
        /// </summary>
        /// <param name="mnuItemWindow">The mnu window.</param>
        private void BuildWindowMenu(
            RadMenuItem mnuItemWindow)
        {
            mnuTileHorizontal = new RadMenuItem("mnuTile", "IDS_TILE_HORIZONTALLY");
            mnuTileVertical = new RadMenuItem("mnuTile", "IDS_TILE_VERTICALLY");
            mnuCascade = new RadMenuItem("mnuCascade", "IDS_CASCADE");
            mnuArrangeIcons = new RadMenuItem("mnuArrangeIcons", "IDS_ARRANGEICONS");
            mnuCloseAll = new RadMenuItem("mnuCloseAll", "IDS_CLOSEALL");
            mnuSeparator4 = new RadMenuSeparatorItem();
            AddMenuItem(mnuItemWindow, mnuTileHorizontal);
            AddMenuItem(mnuItemWindow, mnuTileVertical);
            AddMenuItem(mnuItemWindow, mnuCascade);
            AddMenuItem(mnuItemWindow, mnuArrangeIcons);
            mnuItemWindow.Items.Add(mnuSeparator4);
            AddMenuItem(mnuItemWindow, mnuCloseAll);
            mnuItemWindow.DropDownOpened += new System.EventHandler(mnuWindow_DropDownOpened);
        }

        #endregion

        #region Help Menu ========================================================

        /// <summary>
        /// Builds the help menu.
        /// </summary>
        /// <param name="mnuItemHelp">The mnu help.</param>
        private void BuildHelpMenu(
            RadMenuItem mnuItemHelp)
        {
            mnuContents = new RadMenuItem("mnuContents", "IDS_CONTENTS | IDS_CONTENTS_STATUS");
            mnuCougarOnTheWeb = new RadMenuItem("mnuCougarOnTheWeb", "IDS_COUGAR_ON_THE_WEB | IDS_CMS_WEBSITE_STATUS");
            mnuOnlineSupport = new RadMenuItem("mnuOnlineSupport", "IDS_ONLINESUPPORT | IDS_ONLINE_SUPPORT_STATUS");
            mnuOrderCougarForms = new RadMenuItem("mnuOrderCougarForms", "IDS_ORDER_COUGAR_FORMS | IDS_ORDER_CMS_FORMS_STATUS");
            mnuMerchantTranServices = new RadMenuItem("mnuMerchantTranServices", "IDS_MERCHANT_TRANSACTION_SERVICES | IDS_MERCHANT_SERVICES_STATUS");
            mnuAboutCMS = new RadMenuItem("mnuAboutCMS", "IDS_ABOUTCMS | IDS_ABOUT_CMS_STATUS");
            mnuSeparator5 = new RadMenuSeparatorItem();
            mnuSeparator6 = new RadMenuSeparatorItem();
            mnuSeparator7 = new RadMenuSeparatorItem();

            AddMenuItem(mnuItemHelp, mnuContents);
            mnuItemHelp.Items.Add(mnuSeparator5);
            AddMenuItem(mnuItemHelp, mnuCougarOnTheWeb);
            AddMenuItem(mnuItemHelp, mnuOnlineSupport);
            mnuItemHelp.Items.Add(mnuSeparator6);
            AddMenuItem(mnuItemHelp, mnuOrderCougarForms);
            AddMenuItem(mnuItemHelp, mnuMerchantTranServices);
            mnuItemHelp.Items.Add(mnuSeparator7);
            AddMenuItem(mnuItemHelp, mnuAboutCMS);
        }

        #endregion

        #region Custom Menu ===================================================

        /// <summary>
        /// Builds the custom menu.
        /// </summary>        
        /// <param name="radObject_ModuleDropDownOpening">The RAD object_ drop down opening.</param>
        /// <param name="radObject_MouseClick">The RAD object_ mouse click.</param>
        /// <remarks>RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR</remarks>
        public void BuildCustomMenu(            
            EventHandler radObject_ModuleDropDownOpening,
            EventHandler radObject_MouseClick)
        {
            
            DataTable dt = null;
            ServerCall sc = null;
            try
            {
                sc = ServerCall.New(si);
                if (sc != null)
                {
                    sc.Command = ServerCommand.GET;
                    sc.Module = Module.Controller;
                    sc.Object = "CMS_CUSTOMMENUS";
                    sc.IncludeCompanyInfo = true;
                    sc.IncludeServerInfo = true;
                    sc.ConnectionType = ConnectionType.Primary;

                    string strModule = string.Empty;
                    if (si.ApplicationSettings.Module == Module.Payroll)
                        strModule = "PR";
                    else
                        strModule = "JC";

                    var root = sc.DataRoot;
                    var table = new XElement("TABLE");
                    var record = new XElement("RECORD",
                        new XElement("strModule", strModule),
                        new XElement("TENANTID", si.ApplicationSettings.TenantID),
                        new XElement("CompanyCode", si.CompanySettings.ID));

                    table.Add(record);
                    Xml.Add(root, table);

                    if (si.CompanySettings.ID != string.Empty)
                        si.net.DoXMLCommand(ref sc, false);
                   
                    String szMenuName;
                    String szCategory;
                    String szFileHash;
                    String szFilePath;
                    string szFileName;
                    bool bolIsUrl;
                    //string fullPath;
                    string path;
                    //DD - 08/06/2026 - 65707-65708 - Corrected catagories based custom menus
                    RadMenuItem itemCategory = null;
                    RadMenuItem itemMenuName = null;
                    HashSet<string> categoryList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    if (!sc.Errors.HasErrors && si.CompanySettings.ID != string.Empty)
                    {
                        foreach (RadMenuItemBase rmib in MainMenu.Items)
                        {
                            RadMenuItem mnu = rmib as RadMenuItem;
                            
                            if (mnu.Name == "mnuCustomMenu")
                            {
                                var ds = Xml.XMLToDataset(sc.Return);
                                if (ds != null && ds.Tables.Count > 0 && ds.Tables["Table"]?.Rows.Count > 0 && !ds.Tables["Table"].Columns.Contains("NODATA"))
                                    dt = ds.Tables["Table"];

                                if (dt != null)
                                {
                                    mnuCustomMenu.Visibility = Telerik.WinControls.ElementVisibility.Visible;
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        szCategory = dr["strCategory"].ToString();
                                        szMenuName = dr["strMenuName"].ToString();
                                        szFileHash = dr["strFileHash"].ToString();
                                        bolIsUrl = Convert.ToBoolean(dr["bolURL"]);
                                        szFilePath = dr["strPath"].ToString();
                                        szFileName = dr["strFileName"].ToString();

                                        string File_path_name = System.IO.Path.Combine(szFilePath, szFileName);
                                        if (string.Equals(szCategory, "None", StringComparison.OrdinalIgnoreCase))
                                        {
                                            mnuCustomMenu = new RadMenuItem(szMenuName, "IDS_TEST_GRID_HEIRARCHY");
                                            mnuCustomMenu.Tag = File_path_name;
                                            mnuCustomMenu.Click += (s, e) =>
                                            {
                                                path = (s as RadMenuItem)?.Tag.ToString();
                                                if (!string.IsNullOrEmpty(path))
                                                {
                                                    try
                                                    {
                                                        System.Diagnostics.Process.Start(path);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        MessageBox.Show("unable to open file" + ex.Message);
                                                    }
                                                }
                                            };
                                            AddMenuItem(mnu, mnuCustomMenu);

                                            mnuCustomMenu.Click += new System.EventHandler(mnuCustomMenuAssist_Click); 
                                        }
                                        //DD - 08/06/2026 - 65707-65708 - Corrected catagories based custom menus
                                        else
                                        {
                                            if (categoryList.Add(szCategory))
                                            {
                                                itemCategory = new RadMenuItem(szCategory);

                                                foreach (DataRow dr1 in dt.Rows)
                                                {
                                                    szFilePath = dr1["strPath"].ToString();
                                                    szFileName = dr1["strFileName"].ToString();
                                                    szFileHash = dr1["strFileHash"].ToString();
                                                    bolIsUrl = Convert.ToBoolean(dr1["bolURL"]);
                                                    string File_path_name1 = System.IO.Path.Combine(szFilePath, szFileName);

                                                    if (szCategory == dr1["strCategory"].ToString() && itemCategory.AccessibleName.Equals(szCategory))
                                                    {
                                                        itemMenuName = new RadMenuItem(dr1["strMenuName"].ToString());
                                                        itemCategory.Items.Add(itemMenuName);
                                                        itemMenuName.Tag = File_path_name1;
                                                        itemMenuName.Click += (s, e) =>
                                                        {
                                                            path = (s as RadMenuItem)?.Tag.ToString();
                                                            if (!string.IsNullOrEmpty(path))
                                                            {
                                                                try
                                                                {
                                                                    System.Diagnostics.Process.Start(path);
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    MessageBox.Show("unable to open file" + ex.Message);
                                                                }
                                                            }
                                                        };
                                                    }
                                                }
                                            }
                                            
                                            mnuCustomMenu = itemCategory;
                                            
                                            AddMenuItem(mnu, mnuCustomMenu);

                                            itemMenuName.Click += new System.EventHandler(mnuCustomMenuAssist_Click);
                                        }
                                                                              
                                    }
                                }
                                ds.Dispose();
                                ds = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
            finally
            {
                if (sc != null)
                    sc.Dispose();
            }
        }

        /// <summary>
        /// Developer menu - show xml viewer, show viewer on error, &amp; assert on error (toggle on/off)
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        /// <remarks>RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR</remarks>
        private void mnuCustomMenuAssist_Click(
            object sender,
            EventArgs e)
        {
            DataTable dt = null;
            ServerCall sc = null;
            try
            {
                sc = ServerCall.New(si);
                if (sc != null)
                {
                    sc.Command = ServerCommand.GET;
                    sc.Module = Module.Controller;
                    sc.Object = "CMS_CUSTOMMENUS";
                    sc.IncludeCompanyInfo = true;
                    sc.IncludeServerInfo = true;
                    sc.ConnectionType = ConnectionType.Primary;

                    string strModule = string.Empty;
                    if (si.ApplicationSettings.Module == Module.Payroll)
                        strModule = "PR";
                    else
                        strModule = "JC";

                    var root = sc.DataRoot;
                    var table = new XElement("TABLE");
                    var record = new XElement("RECORD",
                        new XElement("strModule", strModule),
                        new XElement("TENANTID", si.ApplicationSettings.TenantID),
                        new XElement("CompanyCode", si.CompanySettings.ID));

                    table.Add(record);
                    Xml.Add(root, table);

                    if (si.CompanySettings.ID != string.Empty)
                        si.net.DoXMLCommand(ref sc, false);

                    String szMenuName;
                    String szCategory;
                    String szFileHash;
                    String szFilePath;
                    string szFileName;
                    bool bolIsUrl;
                    string fullPath;                    

                    if (!sc.Errors.HasErrors && si.CompanySettings.ID != string.Empty)
                    {
                        foreach (RadMenuItemBase rmib in MainMenu.Items)
                        {
                            RadMenuItem mnu = rmib as RadMenuItem;

                            if (mnu.Name == "mnuCustomMenu")
                            {
                                var ds = Xml.XMLToDataset(sc.Return);
                                if (ds != null && ds.Tables.Count > 0 && ds.Tables["Table"]?.Rows.Count > 0 && !ds.Tables["Table"].Columns.Contains("NODATA"))
                                    dt = ds.Tables["Table"];

                                if (dt != null)
                                {
                                    mnuCustomMenu.Visibility = Telerik.WinControls.ElementVisibility.Visible;
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        szCategory = dr["strCategory"].ToString();
                                        szMenuName = dr["strMenuName"].ToString();
                                        szFileHash = dr["strFileHash"].ToString();
                                        bolIsUrl = Convert.ToBoolean(dr["bolURL"]);
                                        szFilePath = dr["strPath"].ToString();
                                        szFileName = dr["strFileName"].ToString();

                                        string File_path_name = System.IO.Path.Combine(szFilePath, szFileName);
                                       RadMenuItem mnuSelected = sender as RadMenuItem;
                                        if (mnuSelected.Name == szMenuName)
                                        {
                                            if (string.IsNullOrEmpty(szFileHash))
                                            {
                                                fullPath = szFilePath + Path.DirectorySeparatorChar + szFileName;
                                            }
                                            else
                                            {
                                                int recordID = (int)dr["intRecordID"];
                                                fullPath = GetPublishedPath(recordID);
                                            }
                                        }
                                    }
                                }
                                ds.Dispose();
                                ds = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
            finally
            {
                if (sc != null)
                    sc.Dispose();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="recordID"></param>
        /// <remarks>RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR</remarks>
        private string GetPublishedPath(int recordID)
        {
            string returnPath = "";
            string strModule = string.Empty;
            if (si.ApplicationSettings.Module == Module.Payroll)
                strModule = "PR";
            else
                strModule = "JC";

            try
            {
                XElement XMLCommandXe = new XElement("XMLCOMMAND",
                        new XElement("ROOT",
                            new XElement("COMMAND", "RETRIEVEPUBLISHFILE"),
                            new XElement("MODULE", strModule),
                            new XElement("OBJECT", "CMS_CUSTOMREPORTS")
                        )
                    );
                XElement XMLDataXe = new XElement("ROOT");
                si.CompanySettings.AppendInfo(ref XMLDataXe);
                si.Servers.AppendServerInfo(ref XMLDataXe);

                XElement xe =
                    new XElement("ROOT",
                        new XElement("COMMAND", "RETRIEVEFILE"),
                        new XElement("MODULE", strModule),
                        new XElement("intRecordID", recordID),
                        new XElement("bolMenu", 1),
                        new XElement("XMLCOMMAND",
                            new XElement("ROOT",
                                new XElement("COMMAND", "RETRIEVEPUBLISHFILE"),
                                new XElement("MODULE", strModule),
                                new XElement("OBJECT", "CMS_CustomMenus")
                            ).ToString()
                        ),
                        new XElement("XMLDATA", XMLDataXe.ToString())
                    );

                returnPath = CMCommon.NetDLLConnector.Instance.DoSpecialCommand(xe.ToString(), false);
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }

            return returnPath;
        }

        #endregion

        #region Developer Menu ===================================================

        /// <summary>
        /// Builds the developer menu.
        /// </summary>
        /// <param name="mnuItemDeveloper">The mnu developer.</param>
        private void BuildDeveloperMenu(
            RadMenuItem mnuItemDeveloper)
        {
            mnuSelectDifferentCompany = new RadMenuItem(
                "mnuSelectDifferentCompany", "IDS_SELECT_DIFFERENT_COMPANY | IDS_SELECTDIFFCOMPANY_STATUS | Storefront Configure.ico");
            mnuDenaliAdminUtilities = new RadMenuItem("mnuDenaliAdminUtilities", "IDS_DENALI_ADMIN_UTILITIES");
            mnuDenaliClientUtilities = new RadMenuItem("mnuDenaliClientUtilities", "IDS_DENALI_CLIENT_UTILITIES");
            mnuDenaliServerUtilities = new RadMenuItem("mnuDenaliServerUtilities", "IDS_DENALI_SERVER_UTILITIES");
            mnuDenaliLicenseUtilities = new RadMenuItem("mnuDenaliLicenseUtilities", "IDS_DENALI_LICENSE_UTILITIES");
            mnuShowXMLViewer = new RadMenuItem("mnuShowXMLViewer", "IDS_SHOW_XML_VIEWER");
            mnuShowXMLViewerOnError = new RadMenuItem("mnuShowXMLViewerOnError", "IDS_SHOW_XML_VIEWER_ON_ERROR");
            mnuAssertOnErrorDialog = new RadMenuItem("mnuAssertOnErrorDialog", "IDS_ASSERT_ON_ERROR_DIALOG");
            mnuShowTestControlDialog = new RadMenuItem("mnuShowTestControlDialog", "IDS_TEST_CONTROL_DIALOG");
            mnuShowTestControlManagerForm = new RadMenuItem("mnuShowTestControlManagerForm", "IDS_TEST_CONTROLMANAGER_FORM");
            mnuShowTestCodeForm = new RadMenuItem("mnuShowTestCodeForm", "IDS_TEST_CODEFORM");
            mnuShowTestGridForm = new RadMenuItem("mnuShowTestGridForm", "IDS_TEST_GRID_FORM");
            mnuShowGridExample = new RadMenuItem("mnuShowGridExample", "IDS_GRID_EXAMPLE");
            mnuShowGridExample = new RadMenuItem("mnuShowHierarchyGrid", "IDS_TEST_GRID_HEIRARCHY");
            mnuSeparator8 = new RadMenuSeparatorItem();
            mnuSeparator9 = new RadMenuSeparatorItem();

            AddMenuItem(mnuItemDeveloper, mnuSelectDifferentCompany);
            AddMenuItem(mnuItemDeveloper, mnuDenaliAdminUtilities);
            AddMenuItem(mnuItemDeveloper, mnuDenaliClientUtilities);
            AddMenuItem(mnuItemDeveloper, mnuDenaliServerUtilities);
            AddMenuItem(mnuItemDeveloper, mnuDenaliLicenseUtilities);
            mnuItemDeveloper.Items.Add(mnuSeparator8);
            AddMenuItem(mnuItemDeveloper, mnuShowXMLViewer, null, true, false);
            AddMenuItem(mnuItemDeveloper, mnuShowXMLViewerOnError, null, true, false);
            AddMenuItem(mnuItemDeveloper, mnuAssertOnErrorDialog, null, true, false);
            mnuItemDeveloper.Items.Add(mnuSeparator9);
            AddMenuItem(mnuItemDeveloper, mnuShowTestControlDialog);
            AddMenuItem(mnuItemDeveloper, mnuShowTestControlManagerForm);
            AddMenuItem(mnuItemDeveloper, mnuShowTestCodeForm);
            AddMenuItem(mnuItemDeveloper, mnuShowTestGridForm);
            AddMenuItem(mnuItemDeveloper, mnuShowGridExample);

            // set default checked/unchecked based on si setting
            mnuShowXMLViewer.IsChecked = si.ApplicationSettings.ShowXMLViewer;
            mnuShowXMLViewerOnError.IsChecked = si.ApplicationSettings.ShowXMLViewerOnError;
            mnuAssertOnErrorDialog.IsChecked = si.CommandLineSettings.PO_AssertOnError;

            mnuShowXMLViewer.Click += new System.EventHandler(mnuDeveloperAssist_Click);
            mnuShowXMLViewerOnError.Click += new System.EventHandler(mnuDeveloperAssist_Click);
            mnuAssertOnErrorDialog.Click += new System.EventHandler(mnuDeveloperAssist_Click);
        }

        #endregion

        #endregion

        #region Batch Menus including Recent Batches =============================

        /// <summary>
        /// Add recently selected batches, last 8 batches called from Dropdown event
        /// </summary>
        /// <param name="mnuBatchControl"></param>
        /// <param name="batchType"></param>
        /// <param name="module"></param>
        private void MenuAddLast8Batches(
            RadMenuItem mnuBatchControl,
            string batchType,
            Module module = Module.Current)
        {
            // PBI 29724 jhicks 08/14/2015 added menu batch type for when the menu tag does not match the batch type
            string mnuBatchType = batchType;

            // PBI 28073 jhicks 07/01/2015 added module
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            // PBI 28073 jhicks 08/12/2015 added code to modify module and batch type based on menu selection
            if (module == Module.JobCost)
            {
                switch (batchType)
                {
                    case "2": // AP Enter Bills
                        module = Module.AccountsPayable;
                        batchType = "3";
                        // PBI 29724 jhicks 08/14/2015 set the menu batch type back to 2 for AP Enter Bills
                        mnuBatchType = "2";
                        break;
                    case "3": // Make To Order (Invoicing)
                        module = Module.Sales;
                        batchType = "3";
                        break;
                }
            }

            // clear batches from menu
            if (mnuBatchControl.Items.Count > 3)
            {
                int itemsCount = mnuBatchControl.Items.Count;
                for (int n = itemsCount - 1; n >= 3; n--)
                    mnuBatchControl.Items.RemoveAt(n);
            }
            // PBI 28073 jhicks 07/01/2015 added module
            IEnumerable<XElement> elements = ServerCall_CMSLastBatchTable(Convert.ToUInt16(batchType), "RECENTBATCHES", module);

            if (elements.Count() == 0)
                // PBI 29724 jhicks 08/14/2015 changed to use the menu batch type
                mnuBatchControl.Items.Add(AddBatchMenu("IDS_NO_HISTORY", "IDS_NO_HISTORY".ResString(), mnuBatchType, false));
            else
            {
                foreach (XElement xe in elements)
                {
                    string batchCode = Xml.String(xe, "BATCHCODE");
                    string batchDesc = Xml.String(xe, "DESCRIPTION");
                    bool enableMenu = Xml.Boolean(xe, "ENABLED");
                    if (batchDesc == String.Empty && !enableMenu)
                        batchDesc = "IDS_POSTED_OR_DELETED".ResString();
                    batchDesc = $"{batchCode} - {batchDesc}";
                    // begbert 08-21-2015 Bug 30035 : The first item in the menu is assumed to be 'Select Batch', and if it's disabled so are all recent batches.
                    if (!mnuBatchControl.Items[0].Enabled)
                        enableMenu = false;
                    // PBI 28073 jhicks 08/12/2015 exclude single batches added for JC___ for Make to Order (Invoicing)
                    if (!batchCode.Contains("___"))
                    {
                        // PBI 29724 jhicks 08/14/2015 changed to use the menu batch type
                        mnuBatchControl.Items.Add(AddBatchMenu(batchCode, batchDesc, mnuBatchType, enableMenu));
                    }
                }
            }
        }

        /// <summary>
        /// Add newly selected batch to CMSLastBatch table and reorder batches
        /// if selected batch is not special batch including "___", "OERET", "OEBOT", "POOPN", etc.
        /// </summary>
        public void UpdateRecentlySelectedBatchList(int batchType = -1, Module module = Module.Current)
        {
            // PBI 28073 jhicks 07/01/2015 added module
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            if (batchType == -1) batchType = si.CurrentBatch.BatchType;

            if (!si.CurrentBatch.IsSpecialBatchSelected && si.CurrentBatch.BatchCode != "")
                ServerCall_CMSLastBatchTable(batchType, "REORDERBATCHES", module);
        }

        /// <summary>
        /// Server call to get last 8 most recent batches, or to update table and reorder batches
        /// </summary>
        /// <param name="batchType"></param>
        /// <param name="xmlObject"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        private IEnumerable<XElement> ServerCall_CMSLastBatchTable(
            int batchType,
            string xmlObject,
            Module module = Module.Current)
        {
            // PBI 28073 jhicks 07/01/2015 added module
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            if (batchType == -1) batchType = si.CurrentBatch.BatchType;

            ServerCall sc = null;
            try
            {
                sc = ServerCall.New();
                if (sc != null)
                {
                    sc.Command = ServerCommand.SPECIALPROCESS;
                    sc.Module = Module.Global;
                    sc.Object = xmlObject;
                    sc.ConnectionType = CMCommon.Enumerators.ConnectionType.Primary;

                    // PBI 28073 jhicks 07/01/2015 modified to use the passed in module
                    Xml.Add(sc.DataRoot,
                        new XElement("TABLE",
                            new XElement("strCompany", si.CompanySettings.ID),
                            new XElement("strLocation", si.CompanySettings.DefaultLocation),
                            new XElement("strModule", module.Code()),
                            new XElement("strUser", si.UserInformation.ID),
                            new XElement("shtBatchType", batchType),
                            new XElement("strBatchCode", si.CurrentBatch.BatchCode)));

                    NetDLLConnector.Instance.DoXMLCommand(ref sc, false);
                    if (!sc.Errors.HasErrors)
                    {
                        XElement xeResult = XElement.Parse(sc.Return);
                        return Xml.Children(xeResult, "BATCH");
                    }
                }
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
            finally
            {
                if (sc != null)
                    sc.Dispose();
                sc = null;
            }
            return null;
        }

        /// <summary>Add each most recent batch menu item</summary>
        /// <param name="batchCode">The batch code.</param>
        /// <param name="batchDesc">The batch description.</param>
        /// <param name="batchType">Type of the batch.</param>
        /// <param name="enableMenuitem">if set to <c>true</c> enable the menu item.</param>
        /// <returns></returns>
        private RadMenuItem AddBatchMenu(
            string batchCode,
            string batchDesc,
            string batchType,
            bool enableMenuitem)
        {
            RadMenuItem mnu = new RadMenuItem();
            mnu.Font = new Font("Arial", 8.25f, FontStyle.Regular);

            mnu.Name = batchCode;
            mnu.Text = batchDesc;
            mnu.Tag = batchType;
            mnu.Enabled = enableMenuitem;
            mnu.CanFocus = enableMenuitem;
            mnu.Visibility = ElementVisibility.Visible;
            mnu.Click += new EventHandler(radObject_BatchMouseClick);
            return mnu;
        }

        /// <summary>
        /// Update batch controls hide when in single batch mode, show when in multi-batch mode
        /// </summary>
        public void UpdateBatchControlMenus()
        {
            if (mnuBatchControl0 != null)
                ShowHideBatchControls(mnuBatchControl0);

            if (mnuBatchControl1 != null)
                ShowHideBatchControls(mnuBatchControl1);
        }

        /// <summary>
        /// Show/hide each batch control passed in for single or multi-batch mode
        /// </summary>
        /// <param name="mnuBatchControl"></param>
        private void ShowHideBatchControls(RadMenuItem mnuBatchControl)
        {
            if (si.ApplicationSettings.IsMultiBatch)
            {
                if (mnuBatchControl.Visibility == ElementVisibility.Collapsed)
                    mnuBatchControl.Visibility = ElementVisibility.Visible;
            }
            else if (mnuBatchControl.Visibility == ElementVisibility.Visible)
                mnuBatchControl.Visibility = ElementVisibility.Collapsed;
        }

        #endregion

        #region UDF Lookup Codes Menu Items ======================================

        /// <summary>
        /// Add UDF Lookup code forms to the Codes menu; called from Dropdown event
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        /// <param name="mnuBatchControl"></param>
        /// <param name="batchType"></param>
        private void MenuAddUDFLookupCodes(
            RadMenuItem mnuBatchControl,
            string batchType)
        {
            for (int i = mnuCodes.Items.Count - 1; i >= 0; i--)
            {
                var mnu = mnuCodes.Items[i] as RadMenuItemBase;
                if (mnu != null && mnu.Name.Substring(0, 4) == "UDF_")
                    mnuCodes.Items.RemoveAt(i);
            }

            bool bTheSeparatorHasBeenAdded = false;

            // PBI 59 BK 6/10/14 changed udf back into an array
            // foreach (var udf in si.ModuleSettings.UserDefinedFields)
            var udf = si.ModuleSettings.UserDefinedFields;
            for (int n = 0; n < si.ModuleSettings.UserDefinedFields.Length; n++)
            {
                if (!udf[n].Lookup) continue;
                if (!bTheSeparatorHasBeenAdded)
                {
                    var sep = new RadMenuSeparatorItem();
                    sep.Name = "UDF_Separator";
                    mnuCodes.Items.Add(sep);

                    bTheSeparatorHasBeenAdded = true;
                }

                RadMenuItem mnu = new RadMenuItem();
                mnu.Font = new Font("Arial", 8.25f, FontStyle.Regular);

                mnu.Name = $"UDF_{udf[n].UDF_ID}";
                mnu.Text = $"{udf[n].Caption}...";
                mnu.Tag = udf[n].UDF_ID;
                mnu.Enabled = true;
                mnu.CanFocus = true;
                mnu.Visibility = ElementVisibility.Visible;
                mnu.Enabled = si.UserRight.PR.Options.Codes.UdfCodes; // 6/17/2014 JEPK PBI 32 PR_Employee Management - User-Defined Fields Employee Management
                mnu.Click += new EventHandler(radObject_UDFMouseClick);

                mnuCodes.Items.Add(mnu);
            }
        }

        #endregion

        #region Manipulate Menus =================================================

        /// <summary>
        /// Add main menu item
        /// </summary>
        /// <param name="mnu"></param>
        private void AddMenu(RadMenuItem mnu)
        {
            mnu.Name = mnu.Text;
            if (mnu.Name == "mnuFile")
                MainMenu.Items.Insert(0, mnu);
            else
                MainMenu.Items.Add(mnu);
        }

        /// <summary>
        /// Adds the menu item.
        /// </summary>
        /// <param name="mnuParent">The mnu parent.</param>
        /// <param name="mnu">The mnu.</param>
        /// <param name="radObject_ModuleDropDownOpening">The RAD object_ drop down opening.</param>
        /// <param name="addCheckBox">if set to <c>true</c> [add check box].</param>
        /// <param name="isChecked">if set to <c>true</c> [is checked].</param>
        private void AddMenuItem(
            RadMenuItem mnuParent,
            RadMenuItem mnu,
            EventHandler radObject_ModuleDropDownOpening = null,
            bool addCheckBox = false,
            bool isChecked = false)
        {
            if (mnuParent == null || mnu == null) return;

            mnu.Name = mnu.Text;
            if (addCheckBox)
            {
                mnu.ToggleState = ToggleState.On;
                mnu.CheckOnClick = true;
                mnu.IsChecked = isChecked;
            }
            if (radObject_ModuleDropDownOpening != null)
                mnu.DropDownOpening += new CancelEventHandler(radObject_ModuleDropDownOpening);
            mnuParent.Items.Add(mnu);
        }

        /// <summary>
        /// Inserts the checkbox menu item.
        /// </summary>
        /// <param name="mnuParent">The mnu parent.</param>
        /// <param name="mnu">The mnu.</param>
        /// <param name="index">The index.</param>
        /// <param name="isChecked">if set to <c>true</c> [is checked].</param>
        private void InsertCheckboxMenuItem(
            RadMenuItem mnuParent,
            RadMenuItem mnu,
            int index,
            bool isChecked = false)
        {
            if (mnuParent == null || mnu == null) return;

            mnu.Name = mnu.AccessibleDescription;
            mnu.ToggleState = ToggleState.On;
            mnu.CheckOnClick = true;
            mnu.IsChecked = isChecked;
            mnuParent.Items.Insert(index, mnu);
        }

        /// <summary>
        /// show/hide module menu items based on Module being installed/unstalled
        /// </summary>
        private void UpdateMenusModuleInstalled()
        {
            ShowHideModule(mnuAP, si.ModulesInstalled.AccountsPayable.IsUsable);
            ShowHideModule(mnuAR, si.ModulesInstalled.AccountsReceivable.IsUsable);
            ShowHideModule(mnuBR, si.ModulesInstalled.BankReconciliation.IsUsable);
            ShowHideModule(mnuGL, si.ModulesInstalled.GeneralLedger.IsUsable);
            ShowHideModule(mnuIN, si.ModulesInstalled.Inventory.IsUsable);
            ShowHideModule(mnuJC, si.ModulesInstalled.JobCost.IsUsable);
            ShowHideModule(mnuPO, si.ModulesInstalled.PurchaseOrder.IsUsable);
            ShowHideModule(mnuPR, si.ModulesInstalled.Payroll.IsUsable);
            ShowHideModule(mnuSA, si.ModulesInstalled.SalesEntry.IsUsable);
            //DD - 06/30/2026 - Bug 66634 - Fixed CougarDtails dashboard menu and icon be disabled
            if (mnuFincDash.Enabled == false && mnuSaleDash.Enabled == false)
               ShowHideModule(mnuDtails, true);

            mnuDenaliBI.Visibility = si.ModulesInstalled.DenaliBI.Licensed ? ElementVisibility.Visible : ElementVisibility.Collapsed;
        }

        /// <summary>
        /// show/hide menu items based on installation and licensing
        /// </summary>
        /// <param name="mnu">The mnu.</param>
        /// <param name="isInstalled">if set to <c>true</c> [is installed].</param>
        private void ShowHideModule(
            RadMenuItem mnu,
            bool isInstalled)
        {
            if (isInstalled)
            {
                mnu.Visibility = ElementVisibility.Visible;

                // build NewInstance default menu
                IBaseMain obj = (IBaseMain)si.ApplicationMainFrame;
                if (obj != null && mnu.Tag != null)
                    obj.BuildMenuNewInstance(mnu.Items, mnu.Tag.ToString(), true);
            }
            else
                mnu.Visibility = ElementVisibility.Collapsed;
        }

        /// <summary>
        /// Walk through all the menus in whatever top level menu is passed, is recursive
        /// </summary>
        /// <param name="rmiTopLevel">The rmi top level.</param>
        /// <param name="radObject_MouseEnter">The RAD object_ mouse enter.</param>
        /// <param name="radObject_MouseLeave">The RAD object_ mouse leave.</param>
        /// <param name="radObject_MouseClick">The RAD object_ mouse click.</param>
        private void UpdateMenuInformation(
            RadMenuItemBase rmiTopLevel,
            EventHandler radObject_MouseEnter,
            EventHandler radObject_MouseLeave,
            EventHandler radObject_MouseClick)
        {
            foreach (RadMenuItemBase rmib in rmiTopLevel.Items)
            {
                RadMenuItem rmi = rmib as RadMenuItem;

                // necessary because the items that can exist in a rad menu are not just menu items,
                // could be a separator, text box, button, etc.
                if (rmi != null)
                {
                    // wire up the mouse enter and mouse leave for the menu item
                    rmi.MouseEnter += new EventHandler(radObject_MouseEnter);
                    rmi.MouseLeave += new EventHandler(radObject_MouseLeave);
                    if (rmiTopLevel.Name != "mnuFile")
                        rmi.Click += new EventHandler(radObject_MouseClick);

                    // here's the recursion call
                    if (rmi.Items.Count > 0)
                        UpdateMenuInformation(rmib, radObject_MouseEnter, radObject_MouseLeave, radObject_MouseClick);
                }
            }
        }

        #endregion

        #region Event Management ==================================================

        /// <summary>
        /// Update UI event handler that is called when the Culture Changes
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void UpdateUI(object sender, EventArgs e)
        {
            CMUIHelper.UpdateMenuItemText(MainMenu, _menuSizeIcon);
            UpdateMenusModuleInstalled();
        }

        /// <summary>
        /// User clicked on one of the recent batches from the batch control menu
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radObject_BatchMouseClick(
            object sender,
            EventArgs e)
        {
            if (sender == null) return;

            RadMenuItem mnu = sender as RadMenuItem;
            if (mnu != null && mnu.Tag != null)
            {
                // PBI 28073 jhicks 08/12/2015 added code to modify module and batch type based on menu selection
                int _batchType = Convert.ToInt16(mnu.Tag);
                if (_module == Module.Current || _module == Module.Invalid) _module = si.ApplicationSettings.Module;
                if (_module == Module.JobCost)
                {
                    switch (_batchType)
                    {
                        case 2: // AP Enter Bills
                            _module = Module.AccountsPayable;
                            _batchType = 3;
                            break;
                        case 3: // Make to Order (Invoicing)
                            _module = Module.Sales;
                            _batchType = 3;
                            break;
                    }
                }
                //Bug 5559 jhicks 02/04/2014 Added SelectBatch to create the lock when user selects a batch from list
                //Lock the batch record
                // PBI 28073 jhicks 07/01/2015 added module and changed to use the batch type from the menu tag
                if (si.CurrentBatch.SelectBatch((string)mnu.Name, _batchType, _module))
                {
                    // Set current batch
                    si.CurrentBatch.BatchCode = mnu.Name;
                    si.CurrentBatch.BatchType = _batchType;

                    // Update status bar information
                    IBaseMain obj = (IBaseMain)si.ApplicationMainFrame;
                    if (obj != null)
                        obj.UpdateBatchStatus(_batchType, _module);
                }
            }
        }
        /// <summary>
        /// Drop down opening triggered when batch control(s) menu is opened
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radObject_BatchDropDownOpening(
            object sender,
            EventArgs e)
        {
            if (sender == null) return;

            // PBI 28073 jhicks 07/01/2015 reset module to current module
            ModuleType = si.ApplicationSettings.Module;

            RadMenuItem mnu = sender as RadMenuItem;
            if (mnu != null && mnu.Tag != null) // PBI 28073 jhicks 07/01/2015 added module
                MenuAddLast8Batches(mnu, mnu.Tag.ToString(), ModuleType);
        }

        /// <summary>
        /// User clicked on one of the UDF Codes in the Codes menu
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radObject_UDFMouseClick(
            object sender,
            EventArgs e)
        {
            if (sender == null) return;

            IBaseMain obj = (IBaseMain)si.ApplicationMainFrame;
            if (obj == null) return;    // If we don't have an IBaseMain there's nothing we can do.

            RadMenuItem mnu = sender as RadMenuItem;
            if (mnu != null && mnu.Tag != null)
            {
                for (int n = 0; n < si.ModuleSettings.UserDefinedFields.Length; n++)
                {
                    if (si.ModuleSettings.UserDefinedFields[n].UDF_ID == mnu.Tag.ToString())
                        obj.ShowUDFCodeForm(si.ModuleSettings.UserDefinedFields[n]);
                }
            }
        }

        /// <summary>
        /// Add the UDF Codes to the codes menu
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void radObject_CodesDropDownOpening(
            object sender,
            EventArgs e)
        {
            if (sender == null) return;

            RadMenuItem mnu = sender as RadMenuItem;
            if (mnu != null && mnu.Tag != null)
                MenuAddUDFLookupCodes(mnu, mnu.Tag.ToString());
        }

        /// <summary>
        /// Window menu - enable/disable window menu items based on any forms
        /// being opened/closed or minimized
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuWindow_DropDownOpened(object sender, EventArgs e)
        {
            RadMenuItem mnuItemWindow = sender as RadMenuItem;
            if (mnuItemWindow == null) return;

            bool formMinimized = false;
            bool formOpened = false;
            foreach (Form form in BaseMain.MDIForms)
            {
                if (form.WindowState == FormWindowState.Minimized)
                    formMinimized = true;
                AltMaxForm altForm = form as AltMaxForm;
                if (altForm == null || !altForm.IsBackground)
                    formOpened = true;
            }
            mnuTileHorizontal.Enabled = formOpened;
            mnuTileVertical.Enabled = formOpened;
            mnuCascade.Enabled = formOpened;
            mnuArrangeIcons.Enabled = formMinimized;
            mnuCloseAll.Enabled = formOpened;
        }

        /// <summary>
        /// Developer menu - show xml viewer, show viewer on error, &amp; assert on error (toggle on/off)
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void mnuDeveloperAssist_Click(
            object sender,
            EventArgs e)
        {
            si.ApplicationSettings.ShowXMLViewer = mnuShowXMLViewer.IsChecked;
            si.ApplicationSettings.ShowXMLViewerOnError = mnuShowXMLViewerOnError.IsChecked;
            si.CommandLineSettings.PO_AssertOnError = mnuAssertOnErrorDialog.IsChecked;
        }

        #endregion

        #region Public Properties ================================================

        /// <summary>
        /// Batch Control menu used with batch type 0
        /// </summary>
        public RadMenuItem mnuBatchControl_Type0
        {
            get { return mnuBatchControl0; }
            set
            {
                mnuBatchControl0 = value;
                mnuBatchControl0.Name = "mnuBatchControl0";
                mnuBatchControl0.Tag = "0";
                mnuBatchControl0.DropDownOpening += new CancelEventHandler(radObject_BatchDropDownOpening);
            }
        }

        /// <summary>
        /// Batch Control menu used with batch type 1
        /// </summary>
        public RadMenuItem mnuBatchControl_Type1
        {
            get { return mnuBatchControl1; }
            set
            {
                mnuBatchControl1 = value;
                mnuBatchControl1.Name = "mnuBatchControl1";
                mnuBatchControl1.Tag = "1";
                mnuBatchControl1.DropDownOpening += new CancelEventHandler(radObject_BatchDropDownOpening);
            }
        }

        /// <summary>
        /// Batch Control menu used with batch type 2
        /// </summary>
        public RadMenuItem mnuBatchControl_Type2
        {
            get { return mnuBatchControl2; }
            set
            {
                mnuBatchControl2 = value;
                mnuBatchControl2.Name = "mnuBatchControl2";
                mnuBatchControl2.Tag = "2";
                mnuBatchControl2.DropDownOpening += new CancelEventHandler(radObject_BatchDropDownOpening);
            }
        }

        /// <summary>
        /// Batch Control menu used with batch type 1
        /// </summary>
        public RadMenuItem mnuBatchControl_Type3
        {
            get { return mnuBatchControl3; }
            set
            {
                mnuBatchControl3 = value;
                mnuBatchControl3.Name = "mnuBatchControl3";
                mnuBatchControl3.Tag = "3";
                mnuBatchControl3.DropDownOpening += new CancelEventHandler(radObject_BatchDropDownOpening);
            }
        }

        /// <summary>
        /// Codes menu, used with lookup UDF codes
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        public RadMenuItem CodesMenu
        {
            get { return mnuCodes; }
            set
            {
                if (mnuCodes != null)
                    mnuCodes.DropDownOpening -= new CancelEventHandler(radObject_CodesDropDownOpening);
                mnuCodes = value;
                mnuCodes.DropDownOpening += new CancelEventHandler(radObject_CodesDropDownOpening);
            }
        }

        /// <summary>
        /// reference to the System Information Class
        /// </summary>
        public CMCommon.Settings.SystemInformation si
        {
            get
            {
                return CMCommon.Settings.SystemInformation.si;
            }
        }

        /// <summary>
        /// Module Type
        /// </summary>
        /// <remarks>PBI 28073 jhicks 07/01/2015 added Module Type</remarks>
        public Module ModuleType
        {
            get
            {
                return _module;
            }
            set
            {
                _module = value;
            }
        }

        #endregion

        #region Private Data =====================================================

        private Module _module = Module.Current;
        private readonly Size _menuSizeIcon = new Size(16, 16);
        private readonly RadMenu MainMenu;
        private readonly AltMaxDock BaseMain;

        // File menu
        private RadMenuItem mnuFile;
        private RadMenuItem mnuAP;
        private RadMenuItem mnuAR;
        private RadMenuItem mnuBR;
        private RadMenuItem mnuGL;
        private RadMenuItem mnuIN;
        private RadMenuItem mnuJC;
        private RadMenuItem mnuPO;
        private RadMenuItem mnuSA;
        private RadMenuItem mnuPR;
        private RadMenuItem mnuCT;
        private RadMenuItem mnuDenaliBI;
        private RadMenuItem mnuDtails;
        private RadMenuItem mnuFincDash;
        private RadMenuItem mnuSaleDash;
        private RadMenuItem mnuExit;

        // Batch Control menu
        private RadMenuItem mnuBatchControl0;
        private RadMenuItem mnuBatchControl1;
        private RadMenuItem mnuBatchControl2;
        private RadMenuItem mnuBatchControl3;

        // Options menu
        private RadMenuItem mnuStayInAddMode;
        private RadMenuItem mnuDisplayToolbar;
        private RadMenuItem mnuDisplayStatusBar;

        // Codes menu
        private RadMenuItem mnuCodes;   // begbert 06-09-2014 PBI 85 : Added this; used by UDF code forms

        // Windows menu
        private RadMenuItem mnuWindow;
        private RadMenuItem mnuTileHorizontal;
        private RadMenuItem mnuTileVertical;
        private RadMenuItem mnuCascade;
        private RadMenuItem mnuArrangeIcons;
        private RadMenuItem mnuCloseAll;

        // Help menu
        private RadMenuItem mnuHelp;
        private RadMenuItem mnuContents;
        private RadMenuItem mnuCougarOnTheWeb;
        private RadMenuItem mnuOnlineSupport;
        private RadMenuItem mnuOrderCougarForms;
        private RadMenuItem mnuMerchantTranServices;
        private RadMenuItem mnuAboutCMS;

        //Custom menu
        private RadMenuItem mnuCustomMenu;

        // Developer menu
        private RadMenuItem mnuDeveloper;
        private RadMenuItem mnuSelectDifferentCompany;
        private RadMenuItem mnuDenaliAdminUtilities;
        private RadMenuItem mnuDenaliClientUtilities;
        private RadMenuItem mnuDenaliServerUtilities;
        private RadMenuItem mnuDenaliLicenseUtilities;
        private RadMenuItem mnuShowXMLViewer;
        private RadMenuItem mnuShowXMLViewerOnError;
        private RadMenuItem mnuAssertOnErrorDialog;
        private RadMenuItem mnuShowTestControlDialog;
        private RadMenuItem mnuShowTestControlManagerForm;
        private RadMenuItem mnuShowTestCodeForm;
        private RadMenuItem mnuShowTestGridForm;
        private RadMenuItem mnuShowGridExample;

        // separators
        private RadMenuSeparatorItem mnuSeparator1;
        private RadMenuSeparatorItem mnuSeparator2;
        private RadMenuSeparatorItem mnuSeparator3;
        private RadMenuSeparatorItem mnuSeparator4;
        private RadMenuSeparatorItem mnuSeparator5;
        private RadMenuSeparatorItem mnuSeparator6;
        private RadMenuSeparatorItem mnuSeparator7;
        private RadMenuSeparatorItem mnuSeparator8;
        private RadMenuSeparatorItem mnuSeparator9;

        #endregion

        #region IDisposable Members ==============================================

        // Track whether Dispose has been called.
        private bool disposed = false;

        /// <summary>Disposal Routine</summary>
        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        /// <summary>internal Disposal routine</summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(
            bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if (disposing)
                {
                    // Dispose managed resources.
                    // File menu
                    if (mnuFile != null)
                        mnuFile.Dispose();
                    mnuFile = null;
                    if (mnuAP != null)
                        mnuAP.Dispose();
                    mnuAP = null;
                    if (mnuAR != null)
                        mnuAR.Dispose();
                    mnuAR = null;
                    if (mnuBR != null)
                        mnuBR.Dispose();
                    mnuBR = null;
                    if (mnuGL != null)
                        mnuGL.Dispose();
                    mnuGL = null;
                    if (mnuIN != null)
                        mnuIN.Dispose();
                    mnuIN = null;
                    if (mnuJC != null)
                        mnuJC.Dispose();
                    mnuJC = null;
                    if (mnuPO != null)
                        mnuPO.Dispose();
                    mnuPO = null;
                    if (mnuSA != null)
                        mnuSA.Dispose();
                    mnuSA = null;
                    if (mnuPR != null)
                        mnuPR.Dispose();
                    mnuPR = null;
                    if (mnuCT != null)
                        mnuCT.Dispose();
                    mnuCT = null;
                    if (mnuDenaliBI != null)
                        mnuDenaliBI.Dispose();
                    mnuDenaliBI = null;
                    if (mnuDtails != null)
                        mnuDtails.Dispose();
                    mnuDtails = null;
                    if (mnuFincDash != null)
                        mnuFincDash.Dispose();
                    mnuFincDash = null;
                    if (mnuSaleDash != null)
                        mnuSaleDash.Dispose();
                    mnuSaleDash = null;
                    if (mnuExit != null)
                        mnuExit.Dispose();
                    mnuExit = null;

                    // Batch Control menu
                    if (mnuBatchControl0 != null)
                        mnuBatchControl0.Dispose();
                    mnuBatchControl0 = null;
                    if (mnuBatchControl1 != null)
                        mnuBatchControl1.Dispose();
                    mnuBatchControl1 = null;

                    // Options menu
                    if (mnuStayInAddMode != null)
                        mnuStayInAddMode.Dispose();
                    mnuStayInAddMode = null;
                    if (mnuDisplayToolbar != null)
                        mnuDisplayToolbar.Dispose();
                    mnuDisplayToolbar = null;
                    if (mnuDisplayStatusBar != null)
                        mnuDisplayStatusBar.Dispose();
                    mnuDisplayStatusBar = null;

                    // Windows menu
                    if (mnuWindow != null)
                        mnuWindow.Dispose();
                    mnuWindow = null;
                    if (mnuTileHorizontal != null)
                        mnuTileHorizontal.Dispose();
                    mnuTileHorizontal = null;
                    if (mnuTileVertical != null)
                        mnuTileVertical.Dispose();
                    mnuTileVertical = null;
                    if (mnuCascade != null)
                        mnuCascade.Dispose();
                    mnuCascade = null;
                    if (mnuArrangeIcons != null)
                        mnuArrangeIcons.Dispose();
                    mnuArrangeIcons = null;
                    if (mnuCloseAll != null)
                        mnuCloseAll.Dispose();
                    mnuCloseAll = null;

                    // Help menu
                    if (mnuHelp != null)
                        mnuHelp.Dispose();
                    mnuHelp = null;
                    if (mnuContents != null)
                        mnuContents.Dispose();
                    mnuContents = null;
                    if (mnuCougarOnTheWeb != null)
                        mnuCougarOnTheWeb.Dispose();
                    mnuCougarOnTheWeb = null;
                    if (mnuOnlineSupport != null)
                        mnuOnlineSupport.Dispose();
                    mnuOnlineSupport = null;
                    if (mnuOrderCougarForms != null)
                        mnuOrderCougarForms.Dispose();
                    mnuOrderCougarForms = null;
                    if (mnuMerchantTranServices != null)
                        mnuMerchantTranServices.Dispose();
                    mnuMerchantTranServices = null;
                    if (mnuAboutCMS != null)
                        mnuAboutCMS.Dispose();
                    mnuAboutCMS = null;

                    //Custom Menu
                    if (mnuCustomMenu != null)
                        mnuCustomMenu.Dispose();
                    mnuCustomMenu = null;

                    // Developer menu
                    if (mnuDeveloper != null)
                        mnuDeveloper.Dispose();
                    mnuDeveloper = null;
                    if (mnuSelectDifferentCompany != null)
                        mnuSelectDifferentCompany.Dispose();
                    mnuSelectDifferentCompany = null;
                    if (mnuDenaliAdminUtilities != null)
                        mnuDenaliAdminUtilities.Dispose();
                    mnuDenaliAdminUtilities = null;
                    if (mnuDenaliClientUtilities != null)
                        mnuDenaliClientUtilities.Dispose();
                    mnuDenaliClientUtilities = null;
                    if (mnuDenaliServerUtilities != null)
                        mnuDenaliServerUtilities.Dispose();
                    mnuDenaliServerUtilities = null;
                    if (mnuDenaliLicenseUtilities != null)
                        mnuDenaliLicenseUtilities.Dispose();
                    mnuDenaliLicenseUtilities = null;
                    if (mnuShowXMLViewer != null)
                        mnuShowXMLViewer.Dispose();
                    mnuShowXMLViewer = null;
                    if (mnuShowXMLViewerOnError != null)
                        mnuShowXMLViewerOnError.Dispose();
                    mnuShowXMLViewerOnError = null;
                    if (mnuAssertOnErrorDialog != null)
                        mnuAssertOnErrorDialog.Dispose();
                    mnuAssertOnErrorDialog = null;
                    if (mnuShowTestControlDialog != null)
                        mnuShowTestControlDialog.Dispose();
                    mnuShowTestControlDialog = null;
                    if (mnuShowTestControlManagerForm != null)
                        mnuShowTestControlManagerForm.Dispose();
                    mnuShowTestControlManagerForm = null;
                    if (mnuShowTestCodeForm != null)
                        mnuShowTestCodeForm.Dispose();
                    mnuShowTestCodeForm = null;
                    if (mnuShowTestGridForm != null)
                        mnuShowTestGridForm.Dispose();
                    mnuShowTestGridForm = null;
                    if (mnuShowGridExample != null)
                        mnuShowGridExample.Dispose();
                    mnuShowGridExample = null;

                    // separators
                    if (mnuSeparator1 != null)
                        mnuSeparator1.Dispose();
                    mnuSeparator1 = null;
                    if (mnuSeparator2 != null)
                        mnuSeparator2.Dispose();
                    mnuSeparator2 = null;
                    if (mnuSeparator3 != null)
                        mnuSeparator3.Dispose();
                    mnuSeparator3 = null;
                    if (mnuSeparator4 != null)
                        mnuSeparator4.Dispose();
                    mnuSeparator4 = null;
                    if (mnuSeparator5 != null)
                        mnuSeparator5.Dispose();
                    mnuSeparator5 = null;
                    if (mnuSeparator6 != null)
                        mnuSeparator6.Dispose();
                    mnuSeparator6 = null;
                    if (mnuSeparator7 != null)
                        mnuSeparator7.Dispose();
                    mnuSeparator7 = null;
                    if (mnuSeparator8 != null)
                        mnuSeparator8.Dispose();
                    mnuSeparator8 = null;
                    if (mnuSeparator9 != null)
                        mnuSeparator9.Dispose();
                    mnuSeparator9 = null;
                }

                // Call the appropriate methods to clean up
                // unmanaged resources here.
                // If disposing is false,
                // only the following code is executed.
                //CloseHandle(handle);
                //handle = IntPtr.Zero;

                // Note disposing has been done.
                disposed = true;
            }
        }

        #endregion
    }
}

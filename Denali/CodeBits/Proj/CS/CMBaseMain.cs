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

// Ignore Spelling: nav szhtm cbb cbsb Navigations

using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.AlternateMaximizingMDI;
using CMCommon.CMEventArgs;
using CMCommon.Enumerators;
using CMCommon.GlobalForms;
using CMCommon.Interfaces;
using CMCommon.Settings;
using CMCommon.TestForms;
using CMCommon.UDFs;
using CMCommon.Utilities;
using CMGraphics;
using CMRESX;
using CmsDenaliCommon.TestSupport;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.UI;

namespace CMCommon.BaseForms
{
    /// <summary>
    /// This class exists to be the base code for the main form (MDI)
    /// It contains functionality relevant to menus, toolbars, &amp; status bar
    /// </summary>
    public partial class CMBaseMain
        : AltMaxRadDock, IBaseMain
    {
        #region Construction/Destruction =========================================

        /// <summary>
        /// Parameterless Constructor
        /// </summary>
        public CMBaseMain()
        {
            si.ApplicationSettings.CultureChanged += UpdateUI;
            si.CompanySettings.CompanyIDChanged += CompanyIDChanged;

            // begbert 04-24-2013 Bug 3768 : The main form should start maximized.
            WindowState = FormWindowState.Maximized;

            FormClosed += new FormClosedEventHandler(CMBaseMain_FormClosed);
            MdiChildActivate += new System.EventHandler(CMBaseMain_MdiChildActivate);
            KeyDown += new KeyEventHandler(CMBaseMain_KeyDown);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                si.ApplicationSettings.CultureChanged -= UpdateUI;
                si.CompanySettings.CompanyIDChanged -= CompanyIDChanged;
                if (mnuHelper != null)
                    mnuHelper.Dispose();
                mnuHelper = null;
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Menu & Toolbar Button Commands ===================================

        /// <summary>
        /// get menu selection (main menu) from resourceID passed in.
        /// </summary>
        /// <param name="resourceID">The resource ID.</param>
        /// <param name="UICommand">The UI command.</param>
        private void GetMainMenuSelection(
            string resourceID,
            UICommandArgs UICommand = null)
        {
            int hWnd;

            if (string.IsNullOrEmpty(resourceID))
                return;

            switch (resourceID)
            {
                #region Global Forms =====================================================

                case "IDS_CHANGE_LOCAL_TRAN_DATE":
                    var formChangeDate = new GBLChangeLocalTransDate();
                    ShowDialog(formChangeDate);
                    break;

                case "IDS_DISPLAY_TABLEINFO":
                    var formTableInfo = new GBLTableInformation();
                    ShowForm(formTableInfo);
                    break;

                // A batch is selected from the navigation item
                case "IDS_NAV_SELECT_BATCH":
                    NavSelectBatch(UICommand);
                    break;
                case "IDS_NAV_EDIT_BATCH":
                    NavEditBatch(UICommand);
                    break;
                case "IDS_NAV_CLEAR_BATCH":
                    NavClearBatch(UICommand);
                    break;
                case "IDS_NAV_DELETE_BATCH":
                    NavDeleteBatch(UICommand);
                    break;
                case "IDS_NAV_POST_BATCH":
                    NavPostBatch(UICommand);
                    break;
                case "IDS_NAV_CREATE_BATCH":
                    NavCreateBatch(UICommand);
                    break;
                case "IDS_NAV_EDIT_UDF":
                    NavEditUDF(UICommand);
                    break;
                case "IDS_NAV_CREATE_UDF":
                    NavCreateUDF(UICommand);
                    break;
                case "IDS_NAV_DELETE_UDF":
                    NavDeleteUDF(UICommand);
                    break;

                #endregion

                #region Toolbar Buttons ==================================================

                case "IDS_PRINT":
                    activeForm.PrintButton.PerformClick();
                    break;
                case "IDS_SAVE":
                    activeForm.SaveButton.PerformClick();
                    break;

                #endregion

                #region File Menu ========================================================

                case "IDS_MODULE_AP":
                    LaunchModuleProcess("AP", "CMSAP.exe");
                    break;
                case "IDS_MODULE_AR":
                    LaunchModuleProcess("AR", "CMSAR.exe");
                    break;
                case "IDS_MODULE_BR":
                    LaunchModuleProcess("BR", "CMSBR.exe");
                    break;
                case "IDS_MODULE_GL":
                    LaunchModuleProcess("GL", "CMSGL.exe");
                    break;
                case "IDS_MODULE_IN":
                    LaunchModuleProcess("IN", "CMSIN.exe");
                    break;
                case "IDS_MODULE_JC":
                    LaunchModuleProcess("JC", "CMSJC.exe");
                    break;
                case "IDS_MODULE_PO":
                    LaunchModuleProcess("PO", "CMSPO.exe");
                    break;
                case "IDS_MODULE_PR":
                    LaunchModuleProcess("PR", "CMSPR.exe");
                    break;
                case "IDS_MODULE_SA":
                    LaunchModuleProcess("SA", "CMSMA.exe");
                    break;
                case "IDS_MODULE_CT":
                    // begbert 12-10-2014 PBI 7976 : If there's already an instance of CT open then don't launch another one.
                    hWnd = modTracker.ShowOpenInstance("CT");
                    if (hWnd == 0)
                        CMCommonShared.LaunchModule("CMSCT.exe");
                    else
                        modTracker.ShowModule(hWnd);
                    break;
                case "IDS_FINANCIAL_DASHBOARD":
                    CMCommonShared.LaunchModule("CMSDtails.exe", "", "", true);
                    break;
                case "IDS_SALES_DASHBOARD":
                    CMCommonShared.LaunchModule("CMSSDtails.exe", "", "", true);
                    break;
                case "IDS_MENU_DENALIBI":
                    if (si.ModuleSettings.CTSettings.SisenseURL != "")
                    {
                        // Sisense lives in the same place as the license server, which is fine.  However sisense can't handle it if you refer to
                        //   the license server by name while on it, which is dumb, and also a problem.  So, when the local machine is the same
                        //   as the server, call it 'localhost' instead.

                        var szLocalName = Environment.MachineName;

                        var szServerName = si.Servers.PrimaryServer.Server.ToString();
                        var pos = szServerName.IndexOf('\\');
                        if (pos > -1) szServerName = szServerName.Substring(0, pos);

                        if (szLocalName == szServerName)
                            szServerName = "localhost";

                        Help.ShowHelp(this, $"http://{szServerName}:8081{si.ModuleSettings.CTSettings.SisenseURL}");
                    }
                    else
                        CMMessageBox.ShowCriticalError(si.ApplicationMainFrame, "To access Denali BI, you must enter the required information in the Denali Business Intelligence window in the Controller module.", "IDS_ERROR");
                    //Show some kind of message?

                    //hWnd = modTracker.ShowOpenInstance("BI");
                    //if (hWnd == 0)
                    //    CMCommon.CMCommonShared.LaunchModule("DenaliBI.exe");
                    //else
                    //    modTracker.ShowModule(hWnd);
                    break;
                case "IDS_EXIT":
                    Application.Exit();
                    break;

                #endregion

                #region Options Menu =====================================================

                case "IDS_STAY_IN_ADDMODE":
                    si.ApplicationSettings.StayInAddModeOnSave = mnuHelper.GetMenuItemCheckedState("IDS_STAY_IN_ADDMODE") == ToggleState.On;
                    break;

                case "IDS_DISPLAY_TOOLBAR":
                    if (mnuHelper.GetMenuItemCheckedState("IDS_DISPLAY_TOOLBAR") == ToggleState.On)
                        ControlSupport.Show(Toolbar);
                    else
                        ControlSupport.Hide(Toolbar);
                    break;

                case "IDS_DISPLAY_STATUSBAR":
                    if (mnuHelper.GetMenuItemCheckedState("IDS_DISPLAY_STATUSBAR") == ToggleState.On)
                        ControlSupport.Show(StatusStrip);
                    else
                        ControlSupport.Hide(StatusStrip);
                    break;

                #endregion

                #region Window Menu ======================================================

                case "IDS_TILE_HORIZONTALLY":
                    LayoutMdi(MdiLayout.TileHorizontal);
                    break;
                case "IDS_TILE_VERTICALLY":
                    LayoutMdi(MdiLayout.TileVertical);
                    break;
                case "IDS_CASCADE":
                    LayoutMdi(MdiLayout.Cascade);
                    break;
                case "IDS_ARRANGEICONS":
                    LayoutMdi(MdiLayout.ArrangeIcons);
                    break;
                case "IDS_CLOSEALL":
                    foreach (var form in MDIForms)
                    {
                        var altForm = form as AltMaxForm;
                        if (altForm == null || !altForm.IsBackground)
                            form.Close();
                    }
                    break;

                #endregion

                #region Help Menu ========================================================

                case "IDS_HELP_MENU":
                case "IDS_CONTENTS":
                    // TODO BK: temp this help looks same as C++ but si.HelpSettings is set to a different file
                    //02/21/2019 CJB - PBI 47292 - Changed Help to access Web Help.
                    var helpPath = si.HelpSettings.HelpFilePath;    // C:\\TFS\\Denali\\Code\\Dev\\Build\\Debug\\Help\\
                    var helpFile = si.CompanySettings.IsFund ? "Fund\\FundMaster.chm" : "Accounting\\DenaliMaster.chm";
                    helpPath += helpFile;

                    bool bolNetIsConnected = InternetConnectionStatus.Connected();

                    if (bolNetIsConnected)
                    {
                        Help.ShowHelp(this, "https://cougarmtnservice.com/help");
                    }
                    else
                    {
                        Process.Start(helpPath);
                    }
                    break;
                case "IDS_COUGAR_ON_THE_WEB":
                    Help.ShowHelp(this, "http://www.cougarmtn.com");
                    break;
                case "IDS_ONLINESUPPORT":
                    Help.ShowHelp(this, "http://www.cougarmtn.com/support");
                    break;
                case "IDS_ORDER_COUGAR_FORMS":
                    Help.ShowHelp(this, "http://www.cougarmtn.com/forms-cms/");
                    break;
                case "IDS_MERCHANT_TRANSACTION_SERVICES":
                    Help.ShowHelp(this, "http://www.cougarmtn.com/merchant-services/denali-services.asp");
                    break;
                case "IDS_ABOUTCMS":
                    // InTimeTec: 01/31/2014: HS: 527: PR_Help Menu > About Window
                    var formAboutCMS = new GBLAboutBox();
                    ShowForm(formAboutCMS);
                    // InTimeTec: End
                    break;

                #endregion

                #region Developer Menu ===================================================

                case "IDS_SELECT_DIFFERENT_COMPANY":
                    var formSelectOrg = new GBLSelectOrganization();
                    ShowForm(formSelectOrg);
                    break;
                case "IDS_DENALI_ADMIN_UTILITIES":
                    CMCommonShared.LaunchModule("AdminUtil.exe");
                    break;
                case "IDS_DENALI_CLIENT_UTILITIES":
                    CMCommonShared.LaunchModule("ClientUtil.exe");
                    break;
                case "IDS_DENALI_SERVER_UTILITIES":
                    CMCommonShared.LaunchModule("ServerUtil.exe");
                    break;
                case "IDS_DENALI_LICENSE_UTILITIES":
                    CMCommonShared.LaunchModule("LicSvrUtil.exe");
                    break;
                case "IDS_TEST_CONTROL_DIALOG":
                    var formTestDialog = new GBLTestControlDialog();
                    ShowForm(formTestDialog);
                    break;
                case "IDS_TEST_CONTROLMANAGER_FORM":
                    var formTestControlManagerForm = new GBLTestControlManagerForm();
                    ShowForm(formTestControlManagerForm);
                    break;
                case "IDS_TEST_CODEFORM":
                    var formTestCodeForm = new GBLTestCodeForm();
                    ShowForm(formTestCodeForm);
                    break;
                case "IDS_TEST_GRID_FORM":
                    var formTestGridForm = new GBLTestGridForm();
                    ShowForm(formTestGridForm);
                    break;
                case "IDS_GRID_EXAMPLE":
                    var formGridExample = new GBLTestGridExample();
                    ShowForm(formGridExample);
                    break;
                case "IDS_TEST_GRID_HEIRARCHY":
                    var formGridHeir = new GBLTestGridHierarchy();
                    ShowForm(formGridHeir);
                    break;

                #endregion

                default:
                    // call overridden function in CMMain if module specific form is called
                    GetMenuSelection(resourceID, UICommand);
                    break;
            }
        }

        #endregion

        #region Initialization / Misc ============================================

        /// <summary>
        /// Initialize base class, by setting main menu, toolbar and status strip
        /// </summary>
        /// <param name="mainMenu">The main menu.</param>
        /// <param name="toolBar">The tool bar.</param>
        /// <param name="statusStrip">The status strip.</param>
        public void InitializeBase(
            RadMenu mainMenu,
            cmToolbar toolBar,
            cmStatusStrip statusStrip)
        {
            //Debug.WriteLine("Starting - BaseForms.CMBaseMain.InitializeBase");
            try
            {
                MainMenu = mainMenu;
                Toolbar = toolBar;
                StatusStrip = statusStrip;
                StatusStrip.changeBatch += new Action<string>(StatusStrip_changeBatch);

                // build global menus
                mnuHelper = new cmMenu(this, mainMenu);
                mnuHelper.BuildGlobalMenus(radObject_ModuleDropDownOpening, radObject_MouseClick);

                // remove any invalid window handle keys from registry
                modTracker = new ModuleTracker(Handle);
                modTracker.CleanupRegistry();
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
            //Debug.WriteLine("Ending - BaseForms.CMBaseMain.InitializeBase");
        }

        /// <summary>
        /// Initialize the User Interface with the information that matches the string
        /// </summary>
        /// <param name="moduleResourceID">The module resource ID.</param>
        /// <param name="currentModuleIcon">The current module icon.</param>
        public void InitializeUI(
            string moduleResourceID,
            string currentModuleIcon)
        {
            try
            {
                //Debug.WriteLine("Starting - BaseForms.CMBaseMain.InitializeUI");
                // initialize main
                moduleIcon = currentModuleIcon;
                moduleResID = moduleResourceID;
                mnuHelper.InitializeUI(radObject_MouseEnter, radObject_MouseLeave, radObject_MouseClick);
                Icon = CMSharedMethods.IconFromImage(ResourceRoutine.ResourceIconAsBitmap(currentModuleIcon, new Size(64, 64)));    // This icon is also used for the taskbar, so make it sufficiently big.
                SetMenuForAltMaxMDI(MainMenu);
                UpdateMainTitle();

                // initialize toolbar
                Toolbar.InitializeUI(radObject_MouseEnter, radObject_MouseLeave, radObject_MouseClick,
                    radToolbar_MouseClick, radObject_ModuleDropDownOpening);

                // set text 'ready' into status message
                radObject_MouseLeave(this, EventArgs.Empty);

                // initialize background and hide, also hide toolbar
                ControlSupport.Hide(Toolbar);

                // hide splash screen
                GBLSplashDialog.Instance.Hide();
                //Debug.WriteLine("Ending - BaseForms.CMBaseMain.InitializeUI");
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Set the file to use for the background screen to show.
        /// </summary>
        /// <param name="xmlFileForNavigations">The XML file for office style background</param>
        public bool SetBackgroundFile(
            string xmlFileForNavigations)
        {
            var loaded = false;
            xmlFileForNavigation = xmlFileForNavigations;
            if (navigation != null && !navigationInitializing)
                try
                {
                    loaded = ((GBLCmsOfficeHostForm)navigation).SetXmlFile(xmlFileForNavigations, !DisplayClassicBackground(si.ApplicationSettings.Module));
                }
                catch (Exception ex)
                {
                    Errors.LogException(ex);
                }
            return loaded;
        }

        /// <summary>
        /// Background has sent a command.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void background_CommandSent(
            object sender,
            UICommandArgs e)
        {
            try
            {
                switch (e.Type)
                {
                    case UICommandType.HELP:
                        // begbert 11-08-2010 1-35035 : massage the help file information to
                        //   meet CGBLHelp::ShowHelpTopic()'s requirements.
                        var szHelpFile = e.HelpFile;
                        var szHelpTopic = e.HelpTopic;
                        var szHelpTopic_lower = szHelpTopic;
                        szHelpTopic_lower = szHelpTopic_lower.ToLower();

                        // begbert 01-11-2011 : Altered to account for Fund.
                        var szDirectory = si.CompanySettings.IsFund ? "FUND\\" : "Accounting\\";
                        var szMasterCHM = si.CompanySettings.IsFund ? "FUNDMaster" : "DenaliMaster";
                        var szhtm = ".htm";
                        var szHelpDir = $"{szDirectory}{szMasterCHM}.chm";

                        // If the 'Accounting' string isn't already prefixed, then ensure all the necessary CHMs and such are there.
                        if (szHelpFile.Contains(szHelpDir))
                        {
                            // begbert 11-18-2010 1-35144 : prefix the Master CHM if it's not there already.
                            if (!szHelpFile.Contains(szMasterCHM))
                                szHelpFile = $"{szMasterCHM}::/{szHelpFile}";

                            szHelpFile = $"{szDirectory}{szHelpFile}";
                        }

                        if (!szHelpTopic_lower.EndsWith(szhtm))
                            szHelpTopic = $"{szHelpTopic}{szhtm}";

                        var szHelpURL = $"{szHelpFile}::/{szHelpTopic}";
                        // InTimeTec: 02/04/2014: HS: 7595 PR_Workflow and new Navigation
                        // The commented out server call was just running the HelpManager.exe as a background process.
                        // The Help Manager window was not getting displayed. I used the same code which works with Help menu item
                        // Also leaving the above code intact, in case that one is required.
                        //CMHelp.Instance.Display(szHelpURL);
                        var helpPath = si.HelpSettings.HelpFilePath;
                        var szActFund = si.CompanySettings.IsFund ? "Fund\\FundMaster.chm" : "Accounting\\DenaliMaster.chm";
                        helpPath += szActFund;

                        //02/21/2019 CJB - PBI 47292 - Changed Help to access Web Help.
                        bool bolNetIsConnected = InternetConnectionStatus.Connected();

                        if (bolNetIsConnected)
                            Help.ShowHelp(this, "https://cougarmtnservice.com/help");
                        else
                            Process.Start(helpPath);
                        // InTimeTec: End
                        break;
                    case UICommandType.COMMAND:
                        var menuCommand = TranslateCommand(e.Command);  // translate the command to a menu call
                        if (string.IsNullOrEmpty(menuCommand))
                            CMDebug.Fail($"Translation of command, {e.Command}, has not been coded.");
                        else
                            GetMainMenuSelection(menuCommand, e);  // call the menu call routine and pass it the command args object.
                        break;
                    case UICommandType.REQUESTDATA:
                        // InTimeTec: 02/10/2014: HS: 7595 PR_Workflow and new Navigation
                        // Process the UI request for the server data
                        ProcessServerDataRequest(e);
                        break;
                    default:
                        CMDebug.Fail("A UI command type was not handled.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Startups the specified nav act XML.
        /// </summary>
        /// <param name="navActXML">The nav act XML.</param>
        /// <param name="navFundXML">The nav fund XML.</param>
        /// <returns></returns>
        public bool Startup(string navActXML, string navFundXML)
        {
            try
            {
                // PBI 18078 jhicks 03/28/2014 disable during startup
                Enabled = false;

                // PBI 18882 BK 4/3/14 if login failed return false, don't try to exit app here but from the calling code
                // begbert 06-06-2013 PBI 1505 : Send in a parent for the windows opened during startup.
                if (!CMStartup.PerformLoginRoutineAtStartup(this))
                    //Application.Exit();
                    return false; // begbert 10-09-2013 Bug 8380 : the above Application.Exit() doesn't exit immediately, so return now before the background window starts another thread.
                // PBI 17541 BK 3/25/14 if not using classic background, load navigation background when
                if (!DisplayClassicBackground(si.ApplicationSettings.Module))
                    if (si.CompanySettings.IsFund)
                        SetBackgroundFile(navFundXML);
                    else
                        SetBackgroundFile(navActXML);

                //RS - 06/22/2026 - PBI 65707/65708 - Add custom menus to JC and PR
                mnuHelper.BuildCustomMenu(radObject_ModuleDropDownOpening, radObject_MouseClick);

                return true;
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
            finally
            {
                // PBI 18078 jhicks 03/28/2014 enable after startup finishes
                Enabled = true;

            }
            return true;
        }

        /// <summary>
        ///
        /// </summary>
        public void CheckDatePrompt()
        {
            // PBI 17616 jhicks 03/07/2014 Added temporary logic to display the Change Local Transaction Date Form
            // NOTE: (TEMP / TODO) This code should be modified and moved to a global location after 1st release of payroll
            var bPrompt = si.ApplicationSettings.DatePrompt == DatePrompt.CMSDatePrompt || si.ApplicationSettings.DatePrompt == DatePrompt.SystemPrompt;

            // Display the Change Local Transaction Date Form if applicable
            if (bPrompt)
            {
                var formChangeDate = new GBLChangeLocalTransDate();
                ShowDialog(formChangeDate);
            }
            // End of PBI 17616

        }

        /// <summary>
        /// Set user rights on toolbar and global menu items, also update the Status bar
        /// </summary>
        public virtual void SetMainUserRights()
        {
            try
            {
                // run only once unless company or user changes
                if (companyUser == si.ApplicationSettings.CompanyID + si.UserInformation.ID)
                    return;
                companyUser = $"{si.ApplicationSettings.CompanyID}{si.UserInformation.ID}";

                // PBI 17541 BK 3/25/14 if not using classic background, load navigation background when
                if (!DisplayClassicBackground(si.ApplicationSettings.Module))
                    CreateNavigation(true);
                else
                {
                    // use the classic background.
                    BackgroundImageLayout = ImageLayout.Center;
                    SetUpClassicBG();
                    BackgroundImage = DrawBackground();
                }
                
                if (Toolbar != null)
                {
                    Toolbar.UpdateToolbarAtLogin();
                    ControlSupport.Show(Toolbar);
                }
                if (mnuHelper != null)
                    mnuHelper.UpdateMenuAtLogin();
                if (StatusStrip != null)
                    StatusStrip.UpdateStatusBar();

                // write current process to registry
                LaunchModuleProcess(si.ApplicationSettings.Module.Code());

                // Update the background with security changes
                if (navigation != null)
                    ((GBLCmsOfficeHostForm)navigation).UpdateNavigatorCompanyUserIDInformation();
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Build New Instance sub-menus on toolbar module buttons and menus (Ex: New instance for company DMOACT)
        /// </summary>
        /// <param name="items">The items.</param>
        /// <param name="tag">The tag.</param>
        /// <param name="clearItems">if set to <c>true</c> the menu items will be cleared.</param>
        public void BuildMenuNewInstance(
            RadItemOwnerCollection items,
            string tag,
            bool clearItems)
        {
            try
            {
                if (clearItems)
                    items.Clear();

                var mnu = new RadMenuItem
                {
                    Font = new Font("Arial", 8.25f, FontStyle.Regular),
                    Name = "mnuNewInstance",
                    Text = string.Format("IDS_NEW_INSTANCE".ResString(), si.CompanySettings.ID),
                    Tag = tag,
                    Visibility = ElementVisibility.Visible,  
                    CanFocus = true
                };
                //DD - 06/30/2026 - Bug 66634 - Fixed CougarDtails dashboard menu 
                if (tag == "IDS_MODULE_DTAILS | IDS_MODULE_DTAILS")
                    mnu.Enabled = false;
                mnu.Click += new EventHandler(radObject_MouseClick);
                items.Add(mnu);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Open form within the mdi window
        /// </summary>
        /// <param name="form">The form.</param>
        public void ShowForm(
            CMBaseForm form)
        {
            form.FormIcon = moduleIcon;
            form.MdiParent = this;
            form.StartPosition = FormStartPosition.CenterParent;
            form.Show();
        }

        /// <summary>
        /// Open form as a modal Dialog
        /// </summary>
        /// <param name="form">The form.</param>
        /// <returns></returns>
        public DialogResult ShowDialog(
            CMBaseForm form)
        {
            // begbert 06-06-2013 PBI 1505 : Moved most of the functionality into CMBaseForm.ShowDialog().
            form.FormIcon = moduleIcon;
            // begbert 06-11-2014 Bug 18273 : removed the parameter telling it to show the form as topmost.
            return form.ShowDialog(this);
        }

        /// <summary>
        /// Update status bar information, date, user, and batch in status strip
        /// </summary>
        public void UpdateStatusBar()
        {
            StatusStrip.UpdateStatusBar();
        }

        /// <summary>
        /// Update status bar mode (Add, Edit, View only)  Look discontinued 2/5/14 PBI 3735
        /// </summary>
        public void UpdateStatusBarMode(CodeFormState mode)
        {
            StatusStrip.UpdateMode(mode);
        }

        /// <summary>
        /// Updates the status bar message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>
        /// the value that was in the string before this was called.
        /// </returns>
        public string UpdateStatusBarMessage(string message)
        {
            return StatusStrip.UpdateMessage(message);
        }

        /// <summary>
        /// Update CMSLastBatch table and status bar whenever user selects or creates a batch
        /// </summary>
        public void UpdateBatchStatus(int batchType = -1,
                                      Module module = Module.Current)
        {
            // PBI 28073 jhicks 07/01/2015 added module and batch
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            if (batchType == -1) batchType = si.CurrentBatch.BatchType;

            var bolMultiBatch = si.ApplicationSettings.IsMultiBatch;

            switch (module)
            {
                case Module.AccountsPayable:
                    bolMultiBatch = si.ModuleSettings.APSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.JobCost:
                    bolMultiBatch = si.ModuleSettings.JCSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.Payroll:
                    bolMultiBatch = si.ModuleSettings.PRSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.Sales:
                    bolMultiBatch = si.ModuleSettings.OESettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                default:
                    bolMultiBatch = si.ApplicationSettings.IsMultiBatch;
                    break;
            }

            // update CMSLastBatch table adding this batch and reordering batches
            if (bolMultiBatch)
                mnuHelper.UpdateRecentlySelectedBatchList(batchType, module);

            // display selected batch in status bar
            StatusStrip.UpdateStatusBar();
        }

        /// <summary>
        /// Show/hide Batch Control menu items when batch mode is changed from/to
        /// multi-batch or single
        /// </summary>
        public void BatchModeChanged()
        {
            mnuHelper.UpdateBatchControlMenus();
        }

        /// <summary>
        /// Show the UDF code form for the given udf.
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        public void ShowUDFCodeForm(CMCommon.Settings.UserDefinedFields udf)
        {
            if (udf == null)
                return;
            var form = new UDFCodeForm(udf);
            ShowForm(form);
        }

        /// <summary>
        /// Menu selection virtual
        /// </summary>
        /// <param name="resourceID">The resource ID.</param>
        /// <param name="UICommand">The UI command object.</param>
        public virtual void GetMenuSelection(
            string resourceID,
            UICommandArgs UICommand = null)
        {
        }

        /// <summary>
        /// Shows the string viewer.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="FormatXML">if set to <c>true</c> then format the XML.</param>
        public void ShowStringViewer(
            string value,
            bool FormatXML)
        {
            // TODO: Implement this method
            throw new NotImplementedException();
        }

        /// <summary>
        /// Displays the errors.
        /// </summary>
        /// <param name="errorData">The error data.</param>
        /// <returns></returns>
        public int DisplayErrors(
            ErrorsList errorData)
        {
            var ev = new GBLErrorViewer(errorData)
            {
                Icon = Icon
            };
            ShowDialog(ev);
            return ev.CurrentRecord;
        }

        /// <summary>
        /// Updates the navigation screen.
        /// </summary>
        public void UpdateNavigation()
        {
            if (navigation != null)
            {
                ((GBLCmsOfficeHostForm)navigation).UpdateNavigatorIntegrationInformation();
            }
            else
            {
                UpdateClassicIntegrationInformation();
                BackgroundImage = DrawBackground();
            }
        }

        #endregion

        #region Validation Methods ===============================================

        /// <summary>
        /// Check if batch is empty before posting begins
        /// </summary>
        /// <returns></returns>
        public bool IsBatchFileEmpty(Module p_module = Module.Current)
        {
            // PBI 27595 jhicks 08/10/2015 added p_module
            if (p_module == Module.Current || p_module == Module.Invalid) p_module = si.ApplicationSettings.Module;

            ServerCall sc = null;
            try
            {
                sc = ServerCall.New();
                if (sc != null)
                {
                    // PBI 27595 jhicks 08/10/2015 modified to use the passed in module
                    sc.Command = ServerCommand.SPECIALPROCESS;
                    sc.Module = p_module;
                    sc.Object = "ISBATCHFILEEMPTY";

                    Xml.Add(sc.DataRoot, new XElement("Location", si.CompanySettings.DefaultLocation));
                    Xml.Add(sc.DataRoot, new XElement("Batch", si.CurrentBatch.BatchCode));
                    Xml.Add(sc.DataRoot, new XElement("BatchType", si.CurrentBatch.BatchType));
                    NetDLLConnector.Instance.DoXMLCommand(ref sc, false);
                    if (!sc.Errors.HasErrors)
                    {
                        var xeResult = XElement.Parse(sc.Return);
                        if (xeResult == null || Xml.Exists(xeResult, "NODATA"))
                        {
                            CMMessageBox.ShowValidationError(null, "IDS_TRANSACTION_FILE_EMPTY_MSG", "IDS_TRANSACTION_FILE_EMPTY");
                            return true;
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
                sc = null;
            }
            return false;
        }

        /// <summary>
        /// Handles all pre-posting (client-side) validation
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        /// <remarks>PBI 5222 BK 6/7/13 called from CMMain</remarks>
        public bool PrePostingValidation(Module module)
        {
            if (!ValidModuleIntegration(module))
                return false;
            if (!ValidGLBalanceForward(module))
                return false;

            return true;
        }

        // PBI 5222 BK 6/7/13 Validate if any module integration is in the failed state
        private bool ValidModuleIntegration(Module module)
        {
            var failedIntegration = false;
            switch (module)
            {
                // PBI 27595 jhicks 08/10/2015 added AP Settings validation
                case Module.AccountsPayable:
                    if (si.ModuleSettings.APSettings.GLIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.APSettings.INIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.APSettings.BRIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }

                    break;

                case Module.JobCost:
                    if (si.ModuleSettings.JCSettings.APIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.JCSettings.ARIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.JCSettings.GLIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.JCSettings.INIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.POSettings.POIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    break;

                case Module.Payroll:
                    if (si.ModuleSettings.PRSettings.APIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.PRSettings.BRIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.PRSettings.GLIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    // PBI 27594 jhicks 08/10/2015 added JC validation
                    if (si.ModuleSettings.PRSettings.JCIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    break;

                case Module.Sales:
                    // PBI 27594 jhicks 08/10/2015 added SA validation
                    if (si.ModuleSettings.OESettings.GLIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.OESettings.ARIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.OESettings.INIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }
                    if (si.ModuleSettings.OESettings.APIntegration > 99)
                    {
                        failedIntegration = true;
                        break;
                    }

                    break;
            }
            if (failedIntegration)
            {
                CMMessageBox.ShowValidationError(this, "IDS_POST_INTEG_FAILED_MSG", "IDS_POST_INTEG_FAILED");
                return false;
            }
            return true;
        }

        // PBI 5222 BK 6/7/13 GL balance forward is completed
        private bool ValidGLBalanceForward(Module module)
        {
            if (!si.ModuleSettings.GLSettings.BalanceForward &&
                si.ModuleSettings.CurrentSettings.GLIntegration > 0 &&
                (si.ModuleSettings.CurrentSettings.GLIntegration < 10 || si.ModuleSettings.CurrentSettings.GLIntegration > 99))
            {
                if (module == Module.GeneralLedger)
                    CMMessageBox.ShowValidationError(this, "IDS_NO_GL_BALANCE_FOWARD_MSG_GL", "IDS_NO_GL_BALANCE_FOWARD");
                else
                    CMMessageBox.ShowValidationError(this, "IDS_NO_GL_BALANCE_FOWARD_MSG", "IDS_NO_GL_BALANCE_FOWARD", module, module.GetResourceID());
                return false;
            }
            return true;
        }

        #endregion

        #region Batch Routines ===================================================

        /// <summary>
        /// Determines whether a batch is selected and if it isn't uses the specified
        /// resource ID to re-run the process needed after a batch is selected.
        /// </summary>
        /// <param name="resourceID">The resource ID.</param>
        /// <param name="setupBatchSecuritySetting">if set to <c>true</c> user is allowed to open setup batch.</param>
        /// <param name="BatchType">Type of the batch.</param>
        /// <param name="module">Module</param>
        /// <returns>
        ///   <c>true</c> if a batch is selected; otherwise, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// begbert 08-18-2015 PBI 29350 : removed the 'AllowNonExclusiveLock' parameter which did nothing.
        /// </remarks>
        protected bool IsBatchSelected(
            string resourceID,
            bool setupBatchSecuritySetting,
            byte BatchType = 0,
            Module module = Module.Current)
        {
            // PBI 28073 jhicks 07/01/2015 added module
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;

            var bSingleBatch = si.ApplicationSettings.IsSingleBatch;

            // PBI 3920 jhicks 04/01/2013 Uncommented code to work with multi batch
            // commented out because causes forms under Enter Payroll to crash see PBI 2409
            var bolLocked = false;
            // If the batch type is changing from one batch type to another then unlock the old batch
            if (si.CurrentBatch.BatchType != BatchType || si.CurrentBatch.ModuleType != module)
            {
                // Unlock the batch record
                si.CurrentBatch.UnlockBatch(si.CurrentBatch.ModuleType);

                // PBI 28073 jhicks 07/07/2015 clear the batch code and set the batch type
                si.CurrentBatch.BatchCode = string.Empty;
                si.CurrentBatch.BatchType = BatchType;
            }

            // Set the batch type and module to the passed in one.
            si.CurrentBatch.BatchType = BatchType;
            si.CurrentBatch.ModuleType = module;

            // If the current batch is not a special batch and is not a valid batch then select a batch
            if (!si.CurrentBatch.IsSpecialBatchSelected &&
                !si.CurrentBatch.IsValidBatchCode(si.CurrentBatch.BatchCode, si.CurrentBatch.BatchType, bSingleBatch))
            {
                // Let the system know what to run once a batch is selected
                si.CurrentBatch.ProcessNext = resourceID;
                // Go and select a batch
                // PBI 28073 jhicks 07/01/2015 added module and batch type
                bolLocked = SelectBatch(resourceID, setupBatchSecuritySetting, module, BatchType);
            }
            else
            {
                // PBI 17892 jhicks 03/11/2014 Verify if single batch record exists and insert new one if not found
                si.ApplicationSettings.CreateSingleBatchRecord(module);

                // If the current batch is the single batch then lock it, otherwise it is already locked by the time you get here.
                bolLocked = (bSingleBatch ? si.CurrentBatch.LockBatch() : true);
            }

            return bolLocked;

        }

        /// <summary>
        /// Selects the batch.
        /// </summary>
        /// <param name="resourceID">The resource ID.</param>
        /// <param name="setupBatchSecuritySetting">if set to <c>true</c> user is allowed to open setup batch.</param>
        /// <param name="module">Module</param>
        /// <param name="batchType">batchType</param>
        /// <returns>
        /// If <c>true</c> the batch was locked.
        /// </returns>
        /// <remarks>
        /// begbert 08-18-2015 PBI 29350 : removed the 'AllowNonExclusiveLock' parameter which did nothing.
        /// </remarks>
        protected bool SelectBatch(
            string resourceID,
            bool setupBatchSecuritySetting,
            Module module = Module.Current,
            int batchType = 0)
        {
            // PBI 28073 jhicks 07/01/2015 added module and batch type
            // begbert 04-04-2016 Bug 31193 : Finished implementing the use of the given batch type
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            var bolLocked = false;
            var bolCanceled = false;
            if (BatchInfo.BatchCount(batchType, module) > 0)
            {
                var result = GBLSelectBatch.GetBatch(setupBatchSecuritySetting, this, module, batchType);

                if (!string.IsNullOrEmpty(si.CurrentBatch.ProcessNext))
                {
                    if (si.CurrentBatch.ProcessNext != si.CurrentBatch.SetupBatchID)
                        bolLocked = true; // If we are not going to Setup Batch then the batch is locked
                }
                else // Two ways to get here, one is to cancel and the other is the user clicked on Select Batch.
                {
                    if (result == DialogResult.OK)
                        bolLocked = true;
                    else
                        bolCanceled = true;
                }
            }

            if (!bolLocked && !bolCanceled) // IF we did not lock a record and we have not canceled then
            {
                if (setupBatchSecuritySetting) // If the user has the right to setup a batch then
                {
                    si.CurrentBatch.ProcessNext = resourceID; // If we are bring up Setup Batch then we need to tell Setup Batch to start this process.
                    GetMenuSelection(si.CurrentBatch.SetupBatchID); // Call the menu item again to run the item needed.
                }
                else // If the user does not have the right to setup a batch then
                {
                    CMMessageBox.ShowCriticalError(si.ApplicationMainFrame, "IDS_SELECT_BATCH_SECURITY", "IDS_SELECTBATCH");
                }
            }

            return bolLocked;
        }

        /// <summary>
        ///  Get the batch list from the server and set the detail in the command result xml.
        /// </summary>
        /// <param name="e"></param>
        /// <param name="module"></param>
        /// <param name="batchType"></param>
        protected void GetBatchListForUI(
            UICommandArgs e,
            Module module = Module.Current,
            int batchType = 0)
        {
            // PBI 28073 jhicks 07/01/2015 added module and batch type
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;
            var eleOutRoot = new XElement("CodesBatches");

            // PBI 28073 jhicks 07/01/2015 added bMultiBatch
            var bMultiBatch = si.ApplicationSettings.IsMultiBatch;

            switch (module)
            {
                case Module.AccountsPayable:
                    //bMultiBatch = si.ModuleSettings.APSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.JobCost:
                    bMultiBatch = si.ModuleSettings.JCSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.Payroll:
                    bMultiBatch = si.ModuleSettings.PRSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
                case Module.Sales:
                    //bMultiBatch = si.ModuleSettings.OESettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    break;
            }

            // Set the Single Batch String if this is specified in module preferences.
            if (!bMultiBatch)
            {
                var szReturn = "<CodesBatches><CodeBatch><Code>Single</Code><Description>Single Batch</Description><ExtraData/><KeyFields>Single Batch</KeyFields></CodeBatch></CodesBatches>";
                e.ResultXML = szReturn;
                return;
            }
            var sc = ServerCall.New();
            DataSet ds = null;
            string szCode, szDescription;
            try
            {
                // PBI 28073 jhicks 07/01/2015 modified to use the passed in module and batch type
                sc.Command = ServerCommand.GET;
                sc.Module = module;
                sc.Object = "BATCHLIST";

                Xml.Add(sc.DataRoot,
                    new XElement("TABLE",
                        new XElement("RECORD",
                            new XElement("strLocation", si.CompanySettings.DefaultLocation),
                            new XElement("bytBatchType", batchType))));

                NetDLLConnector.Instance.DoXMLCommand(ref sc, false);

                if (!sc.Errors.HasErrors)
                {
                    ds = Xml.XMLToDataset(sc.Return);
                    if (ds != null &&
                        ds.Tables.Count > 0 &&
                        ds.Tables[0].Rows.Count > 0 &&
                        !ds.Tables[0].Columns.Contains("NODATA"))
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            szCode = Data.String(dr, "strBatchCode");
                            szDescription = Data.String(dr, "strDescription");
                            var eleItem = new XElement("CodeBatch",
                                new XElement("Code", szCode),
                                new XElement("Description", szDescription),
                                new XElement("ExtraData", ""),
                                new XElement("KeyFields",
                                    new XElement("strBatchCode", szCode)));

                            Xml.Add(eleOutRoot, eleItem);
                        }
                    }
                }
            }
            catch
            {
            }
            e.ResultXML = eleOutRoot.ToString();
        }

        #endregion

        #region Navigation Initialization ========================================

        /// <summary>
        /// Translates the command ID to a Menu ID.
        /// </summary>
        /// <param name="commandID">The command ID.</param>
        /// <returns></returns>
        /// <remarks>
        /// this routine is expected to be overridden in the main form to
        /// process commands specific to the module and this routine will be
        /// used for global names.  Call the base version of this routine in
        /// the overriding version.
        /// </remarks>
        protected virtual string TranslateCommand(
            string commandID)
        {
            // Check the global commands (Ones that could be used by all modules).
            switch (commandID)
            {
                case "GBL00001":
                    return "IDS_ABOUTCMS";
                case "GBL00002":
                    return "IDS_FINANCIAL_DASHBOARD";
                case "GBL00003":
                    return "IDS_SALES_DASHBOARD";
                // InTimeTec: 02/10/2014: HS: 7595 PR_Workflow and new Navigation
                // A batch is selected from navigation item
                case "GBLB00001":
                    return "IDS_NAV_SELECT_BATCH";
                case "GBLB00002":
                    return "IDS_NAV_EDIT_BATCH";
                case "GBLB00003":
                    return "IDS_NAV_CLEAR_BATCH";
                case "GBLB00004":
                    return "IDS_NAV_DELETE_BATCH";
                case "GBLB00005":
                    return "IDS_NAV_POST_BATCH";
                case "GBLB00006":
                    return "IDS_NAV_CREATE_BATCH";
                case "GBLC00001":
                    return "IDS_NAV_EDIT_UDF";
                case "GBLC00002":
                    return "IDS_NAV_CREATE_UDF";
                case "GBLC00003":
                    return "IDS_NAV_DELETE_UDF";
                default:
                    // Return an empty string if the command is not one that is processed here.
                    return string.Empty;
            }
        }

        /// <summary>
        /// Get the list of UDFs from the server and set the detail in the command result xml.
        /// </summary>
        /// <param name="e"></param>
        /// <param name="lookup"></param>
        protected void GetUserDefinedFieldsForUI(UICommandArgs e, string lookup)
        {
            int i;

            var udfs = Array.FindAll(si.ModuleSettings.UserDefinedFields.GetArray(), u => u.Lookup);

            var xeUDFItems = new XElement("UDFItems");
            var xeUDFs = new XElement[udfs.Length];

            // Create the elements for each lookup udf
            for (i = 0; i < udfs.Length; i++)
            {
                xeUDFs[i] = new XElement("UDFItem");
                xeUDFs[i].SetAttributeValue("id", udfs[i].Caption);
                xeUDFs[i].SetAttributeValue("ExtraData", "");
                xeUDFItems.Add(xeUDFs[i]);
            }

            // Get the udf code records and assign them to the udf elements
            var sc = ServerCall.New();
            DataSet ds = null;
            string udf_id, code, description, keyFields;
            try
            {
                sc.Command = ServerCommand.LOOKUP;
                sc.Module = si.ApplicationSettings.Module;
                sc.Object = lookup;

                Xml.Add(sc.DataRoot, new XElement("SORTBY", new XElement("UDF_ID", 0)));
                Xml.Add(sc.DataRoot, new XElement("ROWCOUNT", 9999999));

                NetDLLConnector.Instance.DoXMLCommand(ref sc, false);

                if (!sc.Errors.HasErrors)
                {
                    ds = Xml.XMLToDataset(sc.Return);
                    if (ds != null &&
                        ds.Tables.Count > 0 &&
                        ds.Tables[0].Rows.Count > 0 &&
                        !ds.Tables[0].Columns.Contains("NODATA"))
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            code = Data.String(dr, "strCode");
                            udf_id = Data.String(dr, "UDF_ID");
                            description = Data.String(dr, "strDescription");

                            i = Array.FindIndex(udfs, u => u.UDF_ID == udf_id);
                            if (i == -1)
                                continue;

                            keyFields = new XElement("UDF_ID", udf_id).ToString() +
                                        new XElement("strModule", udfs[i].Module).ToString() +
                                        new XElement("strCode", code).ToString();

                            xeUDFs[i].Add(new XElement("Code",
                                            new XElement("Id", code),
                                            new XElement("Description", description),
                                            new XElement("KeyFields", keyFields)));
                        }
                    }
                }
            }
            catch
            {
            }
            e.ResultXML = xeUDFItems.ToString();
        }

        // InTimeTec: 02/10/2014: HS: 7595 PR_Workflow and new Navigation
        /// <summary>
        /// Override in the Main Form class to process the data from server
        /// </summary>
        /// <param name="e"></param>
        protected virtual void ProcessServerDataRequest(
            UICommandArgs e)
        {
        }

        ///// <summary>
        ///// Override in the Main Form class to select the batch as specified in the UI Command
        ///// </summary>
        ///// <param name="e"></param>
        //public virtual void NavSelectBatch(
        //    UICommandArgs e)
        //{
        //}
        /// <summary>
        /// Set the batch sent in the command from UI
        /// </summary>
        /// <param name="e"></param>
        public void NavSelectBatch(
            UICommandArgs e)
        {
            // PBI 28073 jhicks 07/06/2015 modified navigation select batch to work for job cost
            var module = si.ApplicationSettings.Module;
            var batchType = si.CurrentBatch.BatchType;
            var batchCode = e.Value2;
            var bMultiBatch = si.ApplicationSettings.IsMultiBatch;

            switch (e.DataType)
            {
                // JC Cost Activity
                case CmsDenaliCommon.DataType.JobCostActivityBatches:
                    {
                        if (si.ModulesInstalled.Payroll.IsUsable)
                            si.LoadPRSystemSettings();

                        // Get the batch list from server and set to result xml of the command
                        module = Module.JobCost;
                        batchType = 0;
                        bMultiBatch = si.ModuleSettings.JCSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    }
                    break;

                // JC Make To Stock
                case CmsDenaliCommon.DataType.JobCostMakeToStockBatches:
                    {
                        if (si.ModulesInstalled.Payroll.IsUsable)
                            si.LoadPRSystemSettings();

                        module = Module.JobCost;
                        batchType = 1;
                        bMultiBatch = si.ModuleSettings.JCSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    }
                    break;

                // AP Enter Bills
                case CmsDenaliCommon.DataType.APEnterBillsBatches:
                    {
                        if (si.ModulesInstalled.AccountsPayable.IsUsable)
                            si.LoadAPSystemSettings();
                        else
                            return;

                        module = Module.AccountsPayable;
                        batchType = 3;
                        bMultiBatch = si.ModuleSettings.APSettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    }
                    break;

                // SA Make To Order
                case CmsDenaliCommon.DataType.SAMakeToOrderBatches:
                    {
                        if (si.ModulesInstalled.SalesEntry.IsUsable)
                            si.LoadSASystemSettings();
                        else
                            return;

                        module = Module.Sales;
                        batchType = 3;
                        bMultiBatch = si.ModuleSettings.OESettings.MultiBatchMode == MultiBatch.Multi ? true : false;
                    }
                    break;
            }

            if (bMultiBatch)
            {
                if (BatchInfo.BatchCount(batchType, module) > 0)
                {
                    // Lock the batch Record
                    if (si.CurrentBatch.SelectBatch(batchCode, batchType, module))
                    {
                        //set the current batch
                        si.CurrentBatch.BatchCode = batchCode;
                        si.CurrentBatch.BatchType = batchType;

                        // Update status bar information
                        UpdateBatchStatus(batchType, module);
                    }
                }
            }
        }

        /// <summary>
        /// Override in the Main Form class to edit the batch as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavEditBatch(
            UICommandArgs e)
        {
        }

        /// <summary>
        /// Override in the Main Form class to clear the batch as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavClearBatch(
            UICommandArgs e)
        {
        }

        /// <summary>
        /// Override in the Main Form class to delete the batch as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavDeleteBatch(
            UICommandArgs e)
        {
        }

        /// <summary>
        /// Override in the Main Form class to post the batch as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavPostBatch(
            UICommandArgs e)
        {
        }

        /// <summary>
        /// Override in the Main Form class to create the batch as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavCreateBatch(
            UICommandArgs e)
        {
        }

        /// <summary>
        /// Edits the UDF as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavEditUDF(
            UICommandArgs e)
        {
            var udf = NavGetUDF(e);
            if (udf == null)
                return;
            var form = new UDFCodeForm(udf);
            form.PreloadCode(XElement.Parse("<RECORD>" + e.KeyFields + "</RECORD>"), CodeFormState.Edit);
            ShowForm(form);
        }

        /// <summary>
        /// Creates the UDF as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavCreateUDF(
            UICommandArgs e)
        {
            var udf = NavGetUDF(e);
            if (udf == null)
                return;
            var form = new UDFCodeForm(udf);
            ShowForm(form);
        }

        /// <summary>
        /// Deletes the UDF as specified in the UI Command
        /// </summary>
        /// <param name="e"></param>
        public virtual void NavDeleteUDF(
            UICommandArgs e)
        {
            var udf = NavGetUDF(e);
            if (udf == null)
                return;
            var form = new UDFCodeForm(udf);
            form.PreloadCode(XElement.Parse(new XElement("RECORD", e.KeyFields).ToString()), CodeFormState.Edit);
            ShowForm(form);
            form.btnEdit_Click(null, null); // Fake-click the Edit/Del button to do the delete.
        }

        /// <summary>
        /// A Helper function for the NavUDF functions.
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        protected UserDefinedFields NavGetUDF(UICommandArgs e)
        {
            try
            {
                var xe = XElement.Parse("<ROOT>" + e.KeyFields + "</ROOT>");
                xe = xe.Element("UDF_ID");
                if (xe != null)
                    return Array.Find(si.ModuleSettings.UserDefinedFields.GetArray(), u => u.UDF_ID == xe.Value);
            }
            catch (Exception)
            {
            }
            return null;
        }

        #endregion

        #region Private Methods ==================================================

        /// <summary>
        /// Run another module from within the current module and register current app by creating registry key
        /// </summary>
        /// <param name="module">module code</param>
        /// <param name="filename">filename of module other that the current module</param>
        private void LaunchModuleProcess(string module, string filename = "")
        {
            // no filename when running current app but still need to register module
            if (!string.IsNullOrEmpty(filename))
            {
                CMCommonShared.LaunchModule(filename);
                return;
            }

            // register this module in the registry
            instance = modTracker.RegisterModule(module, si.CompanySettings.ID);
            if (instance != "0")
                UpdateMainTitle();
        }

        /// <summary>
        /// Update title on main form (ex:  Module - Company Name (CompanyID) - Number of Instances )
        /// </summary>
        private void UpdateMainTitle()
        {
            var cmsName = "IDS_COUGAR_MOUNTAIN".ResString();
            var moduleName = moduleResID.ResString();

            // before login
            if (string.IsNullOrEmpty(si.CompanySettings.ID))
            {
                if (si.ApplicationSettings.Module == Module.Controller)
                    Text = $" {cmsName} - {moduleName}";
                else
                    Text = $" {moduleName}";
                return;
            }

            // after login
            if (si.ApplicationSettings.Module == Module.Controller)
                Text = $" {cmsName} - {moduleName} ({si.CompanySettings.ID}) - {instance}";
            else
                Text = $" {moduleName} - {si.CompanySettings.Name} ({si.CompanySettings.ID}) - {instance}";
        }

        /// <summary>
        /// Rather than write a handler for each object we'll just come through
        /// here to process everything
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="tagNumber">The tag number.</param>
        /// <returns></returns>
        private string GetResourceID(
            object sender,
            int tagNumber)
        {
            if (sender == null)
                return string.Empty;
            var resourceID = string.Empty;

            var tags = new string[] { };

            var menu = sender as RadMenuItem;
            if (menu != null && menu.Tag != null)
                tags = TagHelper.TagInfo(menu);
            else
            {
                var cbb = sender as CommandBarButton;
                if (cbb != null && cbb.Tag != null)
                    tags = TagHelper.TagInfo(cbb);
                else
                {
                    var cbsb = sender as CommandBarSplitButton;
                    if (cbsb != null && cbsb.Tag != null)
                        tags = TagHelper.TagInfo(cbsb);
                }
            }
            if (tagNumber == 0 && tags.Length > 0)
                return tags[0];
            if (tagNumber == 1 && tags.Length >= 2)
                return tags[1];
            return resourceID;
        }

        /// <summary>
        /// Display Classic Background based on settings from Controller
        /// </summary>
        /// <param name="module">The module.</param>
        /// <returns></returns>
        protected bool DisplayClassicBackground(
            Module module)
        {
            switch (module)
            {
                case Module.AccountsPayable:
                    return si.ModuleSettings.CTSettings.UseAPClassic;
                case Module.AccountsReceivable:
                    return si.ModuleSettings.CTSettings.UseARClassic;
                case Module.BankReconciliation:
                    return si.ModuleSettings.CTSettings.UseBRClassic;
                case Module.Controller:
                    return si.ModuleSettings.CTSettings.UseCTClassic;
                case Module.GeneralLedger:
                    return si.ModuleSettings.CTSettings.UseGLClassic;
                case Module.Inventory:
                    return si.ModuleSettings.CTSettings.UseINClassic;
                case Module.PurchaseOrder:
                    return si.ModuleSettings.CTSettings.UsePOClassic;
                case Module.Payroll:
                    return si.ModuleSettings.CTSettings.UsePRClassic;
                case Module.Sales:
                    return si.ModuleSettings.CTSettings.UseSAClassic;
                case Module.JobCost: //PBI JEPK 6/9/2015 26582:JC_Navigation Screen
                    return si.ModuleSettings.CTSettings.UseJCClassic;
            }
            return true;
        }

        private void CreateNavigation(bool show = false)
        {
            if (!navigationInitializing && navigation == null)
            {
                navigationInitializing = true;
                navigation = new GBLCmsOfficeHostForm();
                var nav = (GBLCmsOfficeHostForm)navigation;
                nav.MdiParent = this;
                nav.CommandSent += background_CommandSent;
                if (xmlFileForNavigation != "")
                    nav.SetXmlFile(xmlFileForNavigation, show);
                navigationInitializing = false;
            }
        }

        #endregion

        #region Event Management =================================================

        /// <summary>
        /// Update UI event handler that is called when the Culture Changes
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void UpdateUI(
            object sender,
            EventArgs e)
        {
            UpdateMainTitle();
            StatusStrip.UpdateStatusBarUI("IDS_READY".ResString());
        }

        /// <summary>
        /// the Company's ID changed
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void CompanyIDChanged(
            object sender,
            EventArgs e)
        {
            // set user rights for this module
            SetMainUserRights();
            StatusStrip.UpdateStatusBar();
            SetMenuItemProperties();
        }

        /// <summary>
        /// Set menu item properties after SI has been loaded
        /// </summary>
        public virtual void SetMenuItemProperties()
        {

        }

        /// <summary>
        /// Delete registry entry when form is closing
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.FormClosedEventArgs"/> instance containing the event data.</param>
        /// Bug 7991 JK 10/14/2013 Changed this from the form closing event to the form closed event.
        private void CMBaseMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            // PBI 19124 BK 4/16/14 module closed, remove the record from CMSModule table
            if (si.ApplicationSettings.ModuleRefresh != null)
                si.ApplicationSettings.ModuleRefresh.TerminateRefreshModule();

            modTracker.RemoveCurrentRegisterKey();
        }

        /// <summary>
        /// user clicked on menuitem
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radObject_MouseClick(
            object sender,
            EventArgs e)
        {
            if (sender == null)
                return;
            var resourceID = GetResourceID(sender, 0);

            // pass the first tag into function that opens the forms
            GetMainMenuSelection(resourceID);
        }

        /// <summary>
        /// user clicked on one of the module instances already open
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radNewInstanceMenu_MouseClick(
            object sender,
            EventArgs e)
        {
            if (sender == null)
                return;

            var menu = sender as RadMenuItem;
            if (menu != null)
            {
                // get window handle from menu name
                var hWnd = Convert.ToInt32(menu.Name);
                modTracker.ShowModule(hWnd);
            }
        }

        /// <summary>
        /// user clicked on toolbar button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radToolbar_MouseClick(
            object sender,
            EventArgs e)
        {
            if (sender == null)
                return;

            // when tool button is clicked open a new instance, otherwise call the last instance opened
            if (si.ModuleSettings.CTSettings.OpenNewInstance)
                radObject_MouseClick(sender, e);
            else
            {
                var cbsb = sender as CommandBarSplitButton;
                if (cbsb != null)
                {
                    var module = cbsb.Text;
                    var hWnd = modTracker.ShowOpenInstance(module);
                    if (hWnd == 0)
                        radObject_MouseClick(sender, e);
                }
            }
        }

        /// <summary>
        /// Display the status message for the object that currently has focus
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radObject_MouseEnter(
            object sender,
            EventArgs e)
        {
            if (sender == null)
                return;

            // status bar message resourceID is in position 1
            var resourceID = GetResourceID(sender, 1);

            if (!string.IsNullOrEmpty(resourceID))
                StatusStrip.UpdateMessage(resourceID.ResString());
            else
                radObject_MouseLeave(sender, e);
        }

        /// <summary>
        /// When the user leaves the object in question this triggers
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        public void radObject_MouseLeave(
            object sender,
            EventArgs e)
        {
            //Debug.WriteLine("Starting - BaseForms.CMBaseMain.radObject_MouseLeave");
            StatusStrip.UpdateMessage("IDS_READY".ResString());
            //Debug.WriteLine("Ending - BaseForms.CMBaseMain.radObject_MouseLeave");
        }

        /// <summary>
        /// Drop down opening triggered from module toolbar arrow or file menu,
        /// build submenu that lists instances of modules that are open
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        public void radObject_ModuleDropDownOpening(
            object sender,
            EventArgs e)
        {
            if (sender == null)
                return;
            var module = string.Empty;
            var tag = string.Empty;
            RadItemOwnerCollection items = null;

            // module toolbar button arrow was clicked
            var arrow = sender as RadCommandBarArrowButton;
            if (arrow != null && arrow.Tag != null)
            {
                module = arrow.Tag.ToString();
                var cbsb = arrow.Parent as CommandBarSplitButton;
                if (cbsb != null)
                {
                    items = cbsb.Items;
                    tag = cbsb.Tag.ToString();
                }
            }
            // module file menu mouse caused drop down to open
            var mnu = sender as RadMenuItem;
            if (mnu != null && mnu.Tag != null)
            {
                items = mnu.Items;
                module = mnu.Name;
                tag = mnu.Tag.ToString();
            }
            if (string.IsNullOrEmpty(module) || string.IsNullOrEmpty(tag))
                return;
            modTracker.BuildSubmenu(items, module, tag, radNewInstanceMenu_MouseClick);
        }

        /// <summary>
        /// Enable/disable print and save toolbar buttons based on child code form activation
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void CMBaseMain_MdiChildActivate(
            object sender,
            EventArgs e)
        {
            var form = ActiveMdiChild as CMCodeForm;
            if (activeForm != null)
            {
                activeForm.SaveButton.EnabledChanged -= new EventHandler(SaveButton_EnabledChanged);
                activeForm.EditModeChanged -= new EventHandler<EventArgs>(form_EditModeChanged);
            }
            activeForm = form;
            if (form != null)
            {
                Toolbar.ActivateSavePrintButtons(true, form.SaveButton.Enabled);
                form.SaveButton.EnabledChanged += new EventHandler(SaveButton_EnabledChanged);
                form.EditModeChanged += new EventHandler<EventArgs>(form_EditModeChanged);
                StatusStrip.UpdateMode(activeForm.EditMode);
            }
            else
            {
                Toolbar.ActivateSavePrintButtons(false, false);
                StatusStrip.UpdateMode(CodeFormState.None);
            }
        }

        /// <summary>
        /// Receive message that form mode has changed
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void form_EditModeChanged(
            object sender,
            EventArgs e)
        {
            if (activeForm != null)
                StatusStrip.UpdateMode(activeForm.EditMode);
        }

        /// <summary>
        /// Receive message if save button has been enabled or disabled
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void SaveButton_EnabledChanged(
            object sender,
            EventArgs e)
        {
            Toolbar.ActivateSavePrintButtons(true, activeForm.SaveButton.Enabled);
        }

        /// <summary>
        /// Receive message from status bar to display batch selection form
        /// </summary>
        /// <param name="resourceID">The resource ID.</param>
        public void StatusStrip_changeBatch(
            string resourceID)
        {
            if (resourceID != null)
                GetMainMenuSelection(resourceID);
        }

        /// <summary>
        /// Receive message that key was pressed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CMBaseMain_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.NumLock)
                StatusStrip.UpdateNumLock(true);

            if (e.KeyCode == Keys.CapsLock)
                StatusStrip.UpdateCapsLock();
        }

        #endregion

        #region Public Properties ================================================

        /// <summary>
        /// Set Batch Control menu used with batch type 0
        /// </summary>
        public RadMenuItem BatchControl_BatchType0
        {
            get
            {
                if (mnuHelper == null)
                    return null;
                return mnuHelper.mnuBatchControl_Type0;
            }
            set
            {
                if (mnuHelper != null)
                    mnuHelper.mnuBatchControl_Type0 = value;
            }
        }

        /// <summary>
        /// Set Batch Control menu used with batch type 1
        /// </summary>
        public RadMenuItem BatchControl_BatchType1
        {
            get
            {
                if (mnuHelper == null)
                    return null;
                return mnuHelper.mnuBatchControl_Type1;
            }
            set
            {
                if (mnuHelper != null)
                    mnuHelper.mnuBatchControl_Type1 = value;
            }
        }

        /// <summary>
        /// Set Batch Control menu used with batch type 2
        /// </summary>
        public RadMenuItem BatchControl_BatchType2
        {
            get
            {
                if (mnuHelper == null)
                    return null;
                return mnuHelper.mnuBatchControl_Type2;
            }
            set
            {
                if (mnuHelper != null)
                    mnuHelper.mnuBatchControl_Type2 = value;
            }
        }

        /// <summary>
        /// Set Batch Control menu used with batch type 3
        /// </summary>
        public RadMenuItem BatchControl_BatchType3
        {
            get
            {
                if (mnuHelper == null)
                    return null;
                return mnuHelper.mnuBatchControl_Type3;
            }
            set
            {
                if (mnuHelper != null)
                    mnuHelper.mnuBatchControl_Type3 = value;
            }
        }

        /// <summary>
        /// Codes menu, to be used with UDFs
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this
        /// </remarks>
        public RadMenuItem CodesMenu
        {
            get
            {
                if (mnuHelper == null)
                    return null;
                return mnuHelper.CodesMenu;
            }
            set
            {
                if (mnuHelper != null)
                    mnuHelper.CodesMenu = value;
            }
        }

        /// <summary>
        /// reference to the System Information Class
        /// </summary>
        public CMCommon.Settings.SystemInformation si
        {
            get { return Settings.SystemInformation.si; }
        }

        /// <summary>
        /// Returns the form icon (module initials)
        /// </summary>
        public string FormIcon
        {
            get { return moduleIcon; }
        }

        /// <summary>
        /// Returns the mode (add, view, edit) of the form that was opened prior to the current form
        /// </summary>
        public CodeFormState PriorFormMode
        {
            get { return StatusStrip.Mode; }
        }

        #endregion

        #region Private Data =====================================================

        private cmToolbar Toolbar = null;
        private RadMenu MainMenu = null;
        private cmStatusStrip StatusStrip = null;
        private cmMenu mnuHelper = null;        
        private CMCodeForm activeForm = null;
        private ModuleTracker modTracker = null;
        private string companyUser = string.Empty;
        private string instance = "1";
        private string moduleResID = string.Empty;
        private string moduleIcon = string.Empty;
        private readonly Size _menuSizeIcon = new Size(16, 16);
        private readonly IntPtr WM_CMS_FIND_APP_SUCCESS = new IntPtr(166645642);
        private string xmlFileForNavigation = "";
        /// <summary>
        /// Flag to know if we are in the process of initializing the background
        /// </summary>
        private bool navigationInitializing = false;

        #endregion

        #region WndProc Messages =================================================

        /// <summary>
        /// The existing C++ application needs to communicate with this application to see if it's running.
        /// This functions receives a registered message from C++ code (ON_REGISTERED_MESSAGE)
        /// </summary>
        /// <param name="m">The message.</param>
        protected override void WndProc(ref Message m)
        {
            // begbert 12-10-2014 PBI 7976 : WM_CMS_PING_APP and WM_CMS_ENSURE_APP_VISIBLE aren't constants, but instead
            //   are registered messages that may/may not vary depending on your OS's whim.  This means we need to get
            //   their values from ModuleTracker and (since they're not constant) they must be handled in 'if' statements
            //   instead of inside the switch.

            // If receive registered message (WM_CMS_PING_APP) sent from C++
            if (m.Msg == ModuleTracker.WM_CMS_PING_APP)
            {
                // return message (WM_CMS_FIND_APP_SUCCESS) so C++ knows this app is running
                m.Result = WM_CMS_FIND_APP_SUCCESS;
                return;
            }

            // If receive registered message (WM_CMS_PING_APP) sent from C++
            if (m.Msg == ModuleTracker.WM_CMS_CLOSE_MODULE)
            {
                // return message (WM_CMS_FIND_APP_SUCCESS) so C++ knows this app is running
                Close();
                m.Result = (IntPtr)1;
                return;
            }

            // When receive registered message (WM_CMS_ENSURE_APP_VISIBLE) sent from C++
            // Restore the window from the taskbar if it's minimized
            if (m.Msg == ModuleTracker.WM_CMS_ENSURE_APP_VISIBLE)
            {
                Activate();
                if (WindowState == FormWindowState.Minimized)
                    WindowState = FormWindowState.Normal;

                // return message (WM_CMS_FIND_APP_SUCCESS) so C++ knows this app is running
                m.Result = WM_CMS_FIND_APP_SUCCESS;
                return;
            }

            switch (m.Msg)
            {
                // continue receiving all other windows messages
                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        #endregion
    }
}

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
 ******************************************************************************
 *  initial code - dgalligher
 *
 *****************************************************************************/

// Ignore Spelling: tmp img ret sfd rnd sizef gfrx lgb tsmi

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using CMGraphics;
using CMGraphics.Enumerators;
using CmsDenaliCommon;
using CmsDenaliUIControls.Events;
using CmsDenaliUIControls.ExplorerBar;
using CmsDenaliUIControls.Popups;
using CmsDenaliUIControls.Publishing;
using CmsDenaliUIControls.Settings;

// Ignore Spelling: Workflow

namespace CmsDenaliUIControls
{
    /// <summary>
    ///
    /// </summary>
    [ToolboxItem(true)]
    public partial class CmsExplorerBar
        : Panel, ISupportInitialize
    {
        #region Event Handlers ===================================================

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ExplorerBarFocusedItemChangedEventArgs> CurrentFocusedItemChanged;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ReportCommandEventArgs> ReportPreview;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ReportCommandEventArgs> ReportCommand;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<CmsGenericNavigateToMapEventArgs> NavigateToMap;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler ShowDefaultView;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler ShowDefaultControls;

        /// <summary>
        /// Show the report controls
        /// </summary>
        public event EventHandler ShowReportControls;

        /// <summary>
        /// Show the workflow controls (process map control)
        /// </summary>
        public event EventHandler ShowWorkflowControls;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ExplorerBarCommandEventArgs> InternalCommand;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<HelplinkCommandEventArgs> NavigateToHelpTopic;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ExBCompressionEventArgs> IsCompressed;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<NavigationExternalShellEventArgs> ExternalShellCommand;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<NavigationGenericEventArgs> MapLoaded;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<EventArgs> InternalInformationChanged;

        /// <summary>
        /// fires off a request to request batches or codes from the system
        /// </summary>
        public event EventHandler<ServerDataEventArgs> RequestServerData;

        /// <summary>
        ///
        /// </summary>
        public event EventHandler<LookupEventArgs> RequestLookup;

        /// <summary>
        /// Message to say the user does not have access rights to a particular feature they
        /// are trying to access.
        /// </summary>
        public event EventHandler<ExplorerBarGenericEventArgs> NoAccessRights;

        /// <summary>
        /// Feature is currently unavailable, could be due to module not being installed, etc.
        /// </summary>
        public event EventHandler<ExplorerBarGenericEventArgs> FeatureUnavailable;

        #endregion

        #region ISupportInitialize Members =======================================

        /// <summary>
        ///
        /// </summary>
        public void BeginInit()
        {
            //throw new NotImplementedException();
        }

        /// <summary>
        ///
        /// </summary>
        public void EndInit()
        {
            //throw new NotImplementedException();
        }

        #endregion

        #region CTOR =============================================================

        /// <summary>
        /// Primary constructor for the object
        /// </summary>
        public CmsExplorerBar()
        {
            InitializeComponent();
            InitializeSettings();
        }

        #region Initialize Control ===============================================

        /// <summary>
        /// Initializes the settings.
        /// </summary>
        private void InitializeSettings()
        {
            initializing = true;

            internalControlLayout = new InternalControlLayout();
            currentButtonState = new ExplorerBarCurrentButtonState();

            // set control styles
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);

            LGMode = LinearGradientMode.Vertical;
            Color1 = SystemColors.GradientActiveCaption;
            Color2 = SystemColors.ActiveCaption;
            RecalculateLayoutOnResize = true;
            SigmaBell = .025f;

            #region Context Menu the Control =====================================

            contextMenuStrip = InitializeContextMenu();

            #endregion

            #region Progress Circle Variables ====================================

            // This area is to creates a progress circle gauge similar to what is seen
            // in Firefox when loading a page that takes a lot of extra time.
            lc = new CmsProgressCircle
            {
                Size = new Size(48, 48),
                NumberSpokes = Constants.NUMBERSPOKES,
                SpokeThickness = Constants.SPOKETHICKNESS,
                InnerCircleRadius = Constants.INNERCIRCLERADIUS,
                OuterCircleRadius = Constants.OUTERCIRCLERADIUS,
                RotationSpeed = Constants.ROTATIONSPEED,
                Color = Color.WhiteSmoke,
                BackColor = Color.Transparent,
                Visible = false
            };

            lcCaption = "No settings interface loaded. Specify one and then initiate the load sequence!";
            lcFont = new Font(Constants.DEFAULT_FONT_NAME, 8.0f, FontStyle.Regular);
            lcSF = CMSharedMethods.StringRequirements(CaptionAlign.TopCenter);

            #endregion

            #region Collection Managers ==========================================

            buttons = new List<CmsExplorerBarButton>();
            hosts = new List<CmsExplorerBarSectionHost>();
            contextMenuList = new Collection<CmsExplorerBarXmlContextMenu>();

            #endregion

            // new interface for 2007 look and feel
            #region Other Supporting Controls ====================================

            titleBar = new CmsTitleBar
            {
                Caption = "Denali 3.x",
                Font = new Font("Arial", 10.0f, FontStyle.Bold),                               // DG.handles issue found by Lori
                Color1 = SystemColors.InactiveCaption,
                Color2 = SystemColors.ActiveCaption,
                CaptionColor = SystemColors.InactiveCaptionText,
                Dock = DockStyle.Top,
                AllowCompressExpand = true
            };

            if (HostingControl == null)
                titleBar.EnableRefresh = false;

            titleBar.CompressExpand += new EventHandler(titleBar_CompressExpand);
            titleBar.RefreshControl += new EventHandler(titleBar_RefreshControl);                   // keyword: RefreshData
            titleBar.DoubleClicked += new EventHandler(titleBar_DoubleClicked);

            // initialize the navigation pane, this is the control the user clicks on when the explorerbar is
            // compressed to display the popup section hosting control
            navigationPane = new CmsNavigationPane
            {
                Caption = "Navigation Pane",
                Visible = false
            };
            navigationPane.PaneClicked += new EventHandler(navigationPane_PaneClicked);

            // slider control that pops out when the user clicks on a navigation pane object
            peh = new PopupEmptyHost();                     // popup empty host is used to contain whatever section host is sent it.

            ppvNodeSlide = new CmsPopup(peh)
            {
                UseFadeEffect = true,
                FocusOnOpen = false
            };               // create a popup window to host the peh control
            //ppvNodeSlide.Resizable = true;

            #endregion

            #region Button Initialization ========================================

            settings = new CmsExplorerBarSettings();
            Settings.LoadErrorDetected = false;

            navButton = new CmsExplorerBarButton(this, ButtonType.Navigator)
            {
                Dock = DockStyle.Bottom,
                Visible = true
            };
            navButton.ShowExplorerContextMenu += new EventHandler(navButton_ShowExplorerContextMenu);
            navButton.ButtonClicked += new EventHandler<GenericExplorerBarButtonEventArgs>(navButton_ButtonClicked);
            navButton.ButtonSelected += new EventHandler<GenericExplorerBarButtonEventArgs>(navButton_ButtonSelected);

            sepButton = new CmsExplorerBarButton(this, ButtonType.Separator);
            sepButton.SeparatorPointChanged += new EventHandler<ExplorerBarPointChangedEventArgs>(sepButton_SeparatorPointChanged);
            sepButton.RequestServerData += new EventHandler<ServerDataEventArgs>(sepButton_RequestServerData);

            #endregion

            ResetControl();                                 // force the control to reset
            GetCurrentButtonState();
            initializing = false;
        }

        /// <summary>
        /// Make the context menu
        /// </summary>
        /// <returns></returns>
        private ContextMenuStrip InitializeContextMenu()
        {
            ContextMenuStrip ms = null;
            ContextMenuStrip msResult = null;
            try
            {
                ms = new ContextMenuStrip();
                ms.Closed += new ToolStripDropDownClosedEventHandler(contextMenuStrip_Closed);

                var mnuShowMore = InitializeShowMoreMenu();
                var mnuShowFewer = InitializeShowFewerMenu();
                var mnuForceControlRefresh = InitializeRefreshMenu();
                var Sep = MakeToolStripSeparator();

                if (mnuShowMore != null)
                    ms.Items.Add(mnuShowMore);
                if (mnuShowFewer != null)
                    ms.Items.Add(mnuShowFewer);
                if (Sep != null)
                    ms.Items.Add(Sep);
                if (mnuForceControlRefresh != null)
                    ms.Items.Add(mnuForceControlRefresh);
                msResult = ms;
                ms = null;
            }
            finally
            {
                ms?.Dispose();
            }
            return msResult;
        }

        /// <summary>
        /// Make the Show More Menu Item
        /// </summary>
        /// <returns></returns>
        private ToolStripMenuItem InitializeShowMoreMenu()
        {
            var a = Assembly.GetExecutingAssembly();

            ToolStripMenuItem tmpMenu1 = null;
            ToolStripMenuItem mnuShowMore = null;
            Stream imgStreamMoreIcons = null;
            CMMultiSizedIcon mi = null;
            Bitmap bmpMoreIconsImage = null;
            try
            {
                tmpMenu1 = new ToolStripMenuItem
                {
                    Name = "mnuShowMore",
                    Text = "Show &More Buttons"
                };
                //  PBI 47270   10/10/2018  mvt - Changed Arrow Up icon
                //Stream imgStream = a.GetManifestResourceStream("CmsDenaliUIControls.Resources.arrow_up.png");
                //tmpMenu1.Image = Image.FromStream(imgStream);
                imgStreamMoreIcons = a.GetManifestResourceStream("CmsDenaliUIControls.Resources.Arrow Up.ico");
                mi = new CMMultiSizedIcon(imgStreamMoreIcons);
                bmpMoreIconsImage = mi.BuildIcon(new Size(16, 16)).ToBitmap();
                tmpMenu1.Image = bmpMoreIconsImage;
                tmpMenu1.Click += new EventHandler(mnuShowMore_Click);
                mnuShowMore = tmpMenu1;
                tmpMenu1 = null;
            }
            finally
            {
                tmpMenu1?.Dispose();
            }
            return mnuShowMore;
        }

        /// <summary>
        /// make the Show Less Menu Item
        /// </summary>
        /// <returns></returns>
        private ToolStripMenuItem InitializeShowFewerMenu()
        {
            var a = Assembly.GetExecutingAssembly();

            ToolStripMenuItem tmpMenu2 = null;
            ToolStripMenuItem mnuShowFewer = null;
            Stream imgStreamFewerIcons = null;
            CMMultiSizedIcon mi = null;
            Bitmap bmpFewerIconsImage = null;
            try
            {
                tmpMenu2 = new ToolStripMenuItem
                {
                    Name = "mnuShowFewer",
                    Text = "Show &Fewer Buttons"
                };
                //  PBI 47270   10/10/2018  mvt - Changed Arrow Down icon
                //tmpMenu2.Image = Image.FromStream(a.GetManifestResourceStream("CmsDenaliUIControls.Resources.arrow_down.png"));
                //tmpMenu2.Image = Image.FromStream(imgStream);
                imgStreamFewerIcons = a.GetManifestResourceStream("CmsDenaliUIControls.Resources.Arrow Down.ico");
                mi = new CMMultiSizedIcon(imgStreamFewerIcons);
                bmpFewerIconsImage = mi.BuildIcon(new Size(16, 16)).ToBitmap();
                tmpMenu2.Image = bmpFewerIconsImage;
                tmpMenu2.Click += new EventHandler(mnuShowFewer_Click);
                mnuShowFewer = tmpMenu2;
                tmpMenu2 = null;
            }
            finally
            {
                tmpMenu2?.Dispose();
            }
            return mnuShowFewer;
        }

        /// <summary>
        /// Make the Force Refresh menu item
        /// </summary>
        /// <returns></returns>
        private ToolStripMenuItem InitializeRefreshMenu()
        {
            var a = Assembly.GetExecutingAssembly();

            ToolStripMenuItem tmpMenu3 = null;
            ToolStripMenuItem mnuForceControlRefresh = null;
            Stream imgStreamRestart = null;
            CMMultiSizedIcon mi = null;
            Bitmap bmpRefreshImage = null;
            try
            {
                tmpMenu3 = new ToolStripMenuItem
                {
                    Name = "mnuForceControlRefresh",
                    Text = "&Force Refresh"
                };
                tmpMenu3.Click += new EventHandler(mnuForceControlRefresh_Click);
                //  PBI 47270   10/10/2018  mvt - Changed default refresh icon
                //imgStreamRestart = a.GetManifestResourceStream("CmsDenaliUIControls.Resources.Restart.ico");
                imgStreamRestart = a.GetManifestResourceStream("CmsDenaliUIControls.Resources.Refresh.ico");
                mi = new CMMultiSizedIcon(imgStreamRestart);
                bmpRefreshImage = mi.BuildIcon(new Size(16, 16)).ToBitmap();
                tmpMenu3.Image = bmpRefreshImage;
                bmpRefreshImage = null;
                mnuForceControlRefresh = tmpMenu3;
                tmpMenu3 = null;
            }
            finally
            {
                if (mi != null)
                    mi.Dispose();
                else
                    if (imgStreamRestart != null)
                    imgStreamRestart.Close();
                mi = null;
                imgStreamRestart = null;

                bmpRefreshImage?.Dispose();
                bmpRefreshImage = null;

                tmpMenu3?.Dispose();
                tmpMenu3 = null;
            }
            return mnuForceControlRefresh;
        }

        /// <summary>
        /// Initializes the popups.
        /// </summary>
        private void InitializePopups()
        {
            // popup interface picker to allow the user to select an interface from the sql server.
            // this is only called when the user wants to load an interface through the TestDenaliInterface

            popupSqlPicker = new PopupSqlPicker
            {
                SqlDataType = SqlDataType.UIDefinitions,
                Size = new Size(570, 525),
                FilteredUIInterface = FilterUIInterface.EnhancedExplorerBar
            };

            popupSqlLoader = new CmsPopup(popupSqlPicker)
            {
                Resizable = true,
                AutoClose = true
            };
            popupSqlLoader.Closed += new ToolStripDropDownClosedEventHandler(popupSqlLoader_Closed);
        }

        #endregion

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// Allow the controls to fake data. Necessary for testing when data is not connected to
        /// server.
        /// </summary>
        public bool FakeCompanyServerData
        {
            get
            {
                return fakeCompanyServerData;
            }
            set
            {
                fakeCompanyServerData = value;

            }
        }

        /// <summary>
        /// Get/set method to allow the user to refresh data contained within the control
        /// </summary>
        public bool AllowRefreshData
        {
            get
            {
                return titleBar.AllowRefreshData;
            }
            set
            {
                if (titleBar != null)
                    titleBar.AllowRefreshData = value;
            }
        }

        /// <summary>
        /// Get/set method that allows compression of the control
        /// </summary>
        public bool AllowCompressExpand
        {
            get
            {
                return titleBar.AllowCompressExpand;
            }
            set
            {
                if (titleBar != null)
                    titleBar.AllowCompressExpand = value;
            }
        }

        /// <summary>
        /// Get/Set method for caption at top of control
        /// </summary>
        public string Caption
        {
            get
            {
                return titleBar.Caption;
            }
            set
            {
                if (titleBar != null)
                    titleBar.Caption = value;
            }
        }

        private string _CompanyId;
        /// <summary>
        /// Current company interface is currently running in - six character code that must match
        /// what is on file for Denali - if objects are not found specific to the company
        /// system will automatically default to default company code from file - @@@@@@
        /// </summary>
        public string CompanyId
        {
            get
            {
                return _CompanyId;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    value = Constants.DEFAULTCOMPANYCODE;
                if (_CompanyId != value)
                {
                    _CompanyId = value;
                    if (settings != null)
                        settings.CompanyId = _CompanyId;
                }
            }
        }

        /// <summary>
        /// Gets or sets the dui mode.
        /// </summary>
        /// <value>
        /// The dui mode.
        /// </value>
        public DUIMode DUIMode { get; set; }

        /// <summary>
        /// Get/set property to control how wide should the explorer bar be when
        /// it is opened in the CMSOfficeHost control
        /// </summary>
        /// <seealso cref="HostingControl"/>
        [Browsable(true)]
        public short DefaultStartupSize { get; set; }

        /// <summary>
        /// Settings object that contains information as to how the control is to be shown
        /// </summary>
        [Browsable(false)]
        public CmsExplorerBarSettings Settings
        {
            get
            {
                settings = settings ?? new CmsExplorerBarSettings();
                return settings;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether pane is opened.
        /// </summary>
        /// <value>
        ///   <c>true</c> if pane is opened; otherwise, <c>false</c>.
        /// </value>
        [Browsable(false)]
        public bool PaneOpened { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string DataPath { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string UIFileName { get; set; }

        /// <summary>
        /// Get/set property for description of the explorer bar
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Get/set property for background of control - highlight position
        /// of the control
        /// </summary>
        public float SigmaBell { get; set; }

        /// <summary>
        /// Color1 value for the gradient on the background
        /// </summary>
        public Color Color1
        {
            get
            {
                return color1;
            }
            set
            {
                color1 = value;
                Update();
                Refresh();
            }
        }

        /// <summary>
        /// Color2 value for the gradient on the background
        /// </summary>
        public Color Color2
        {
            get
            {
                return color2;
            }
            set
            {
                color2 = value;
                Refresh();
            }
        }

        /// <summary>
        ///
        /// </summary>
        public Color ButtonColor1
        {
            get
            {
                return buttonColor1;
            }
            set
            {
                buttonColor1 = value;
            }
        }

        /// <summary>
        ///
        /// </summary>
        public Color ButtonColor2
        {
            get
            {
                return buttonColor2;
            }
            set
            {
                buttonColor2 = value;
            }
        }

        /// <summary>
        /// Was there a load error detected when the settings object was loaded
        /// </summary>
        public bool LoadErrorDetected { get; set; }

        /// <summary>
        /// Linear gradient mode for the control
        /// </summary>
        public LinearGradientMode LGMode
        {
            get
            {
                return lgMode;
            }
            set
            {
                lgMode = value;
                Refresh();
            }
        }

        /// <summary>
        /// Collapse the control to save space on the user interface.
        /// </summary>
        /// <remarks>
        /// This was added to mimic Office 2007 interface
        /// </remarks>
        public bool Compressed
        {
            get
            {
                return compressed;
            }
            set
            {
                if (value != compressed)
                {
                    compressed = value;

                    // since we know the state has changed, let's just raise an event to any control
                    // that is listening and let it know that we have changed
                    var exBCompression = new ExBCompressionEventArgs(Compressed);
                    OnIsCompressed(exBCompression);

                    titleBar.CompressedState = value;
                    if (compressed)
                    {
                        currentWidth = Width;
                        Width = Constants.EBCOLLAPSEDWIDTH;
                        MoveHiddenButtonsToContextMenu();
                        navButton.HideNavigationInset();
                    }
                    else
                    {
                        Width = currentWidth;
                        RemoveButtonContextMenu();
                        navButton.ShowNavigationInsets();
                    }
                }
            }
        }

        /// <summary>
        /// Don't recalculate the section panes on resize the control.
        /// </summary>
        /// <remarks>
        /// We still need to recalculate the layout of the control - just not the section
        /// panes if this value is true - see DoLayout code to graphicsHandle the coding
        /// </remarks>
        public bool RecalculateLayoutOnResize { get; set; }

        /// <summary>
        /// Warn the user before an external command is executed that something is trying
        /// to access a program outside of the application.
        /// </summary>
        /// <remarks>
        /// This is one area where some repetitious code could not be helped. If the
        /// ExternalShell command is not mapped then whatever settings are specified here
        /// will be used to execute the command. This property is not visible through
        /// the navProxy
        /// </remarks>
        [Category("Behavior"),
         DefaultValue(true)]
        public bool WarnOnExternalShellCommand { get; set; }

        /// <summary>
        /// Hosting control that the map is integrated into
        /// </summary>
        public CmsOfficeHost HostingControl { get; set; }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Update data in a individual control with information coming from the server.
        /// </summary>
        /// <param name="xml"></param>
        /// <param name="dataType"></param>
        /// <param name="controlID"></param>
        /// <param name="nodeID"></param>
        /// <param name="expandNode"></param>
        /// <param name="nbrRecords"></param>
        public void UpdateServerData(
            string xml,
            DataType dataType,
            string controlID,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            // we checked this on the office host control, but let's check it here one more
            // time because we may have a process that calls this without going through
            // the office host control -- on the designer maybe?
            if (string.IsNullOrEmpty(xml) || string.IsNullOrEmpty(controlID))
                return;

            CmsExplorerBarSectionPane targetPane = null;
            // loop through each sectionHost and determine if it houses the pane that is in mentioned
            foreach (var sectionHost in hosts)
            {
                foreach (var pane in sectionHost.Panes)
                {
                    if (pane.ID.ToString() == controlID)
                    {
                        // we found the node we are looking for,
                        targetPane = pane;
                        break;
                    }
                }

                if (targetPane != null)
                    break;
            }

            // hand off the data to the pane and let it process
            if (targetPane != null)
                targetPane.UpdateServerData(dataType, xml, nodeID, expandNode, nbrRecords);
        }

        /// <summary>
        ///
        /// </summary>
        public void SynchronizeExternalInterfaces()
        {
            if (settings != null)
            {
                settings.SynchronizeExternalInterfaces();

                if (hosts != null || hosts.Count > 0)
                {
                    foreach (var sectionHost in hosts)
                        sectionHost.SynchronizeExternalInterfaces();
                }

                Refresh();
            }
        }

        /// <summary>
        /// Synchronize the current settings object with values gleaned from the
        /// security settings.
        /// </summary>
        public void SynchronizeSecuritySettingsWithCurrentSettings()
        {
            settings?.SynchronizeSecuritySettingsWithCurrentSettings();

            if (hosts != null || hosts.Count > 0)
            {
                foreach (var sectionHost in hosts)
                    sectionHost.SynchronizeSecuritySettingsWithCurrentSettings();
            }

            Refresh();
        }

        /// <summary>
        /// Resets the control to empty.
        /// </summary>
        public void Reset()
        {
            ShowProgressCircle = true;
            settings = new CmsExplorerBarSettings();
            LoadSettings(Settings);
            ShowProgressCircle = false;
        }

        #region Public methods to aid with control loading and saving ============

        // these methods have been added to handle the user wanting to load something
        // from the TestDenaliInterface form. They are accessed through the CmsOfficeHost
        // control.

        /// <summary>
        /// Loads a file from whatever is specified
        /// </summary>
        /// <seealso cref="SaveFileFromDepository"/>
        /// <param name="fileDepository"></param>
        public void LoadFileFromDepository(
            MapFileManagement fileDepository)
        {
            switch (fileDepository)
            {
                case MapFileManagement.LocalOrNetworkedDrive:
                    var oldFileName = DataPath;
                    var fileName = CmsSharedMethods.PickObjectFromHardDrive(
                        oldFileName,
                        CmsSharedMethods.FilterNAVXmlFiles(),
                        "Load file from local or networked drive",
                        ".xml");

                    // TODO: Populate filename and initiate the load sequence
                    if (oldFileName != fileName)
                    {
                        LoadSettings(fileName);
                        var navGEA =
                            new NavigationGenericEventArgs((int)FilterUIInterface.EnhancedExplorerBar, fileName)
                            {
                                Description = ""
                            };
                        OnMapLoaded(navGEA);
                    }
                    break;
                case MapFileManagement.SqlServer:
                    {
                        if (popupSqlPicker == null)
                            InitializePopups();

                        popupSqlPicker.LoadData();
                        popupSqlLoader.Show(PointToScreen(new Point(0, 0)));
                    }
                    break;
            }
        }

        #region LoadSettings =====================================================

        /// <summary>
        /// Load the control when all you have is a fileName.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public bool LoadSettings(
            string fileName)
        {
            var retValue = false;
            settings = null;
            try
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    settings = CmsExplorerBarSettings.LoadFromFile(fileName, true, CompanyId, DUIMode);
                    if (settings != null)
                    {
                        LoadSettings(Settings);
                        LoadErrorDetected = false;
                    }
                    else
                    {
                        // give the user some visual feedback something went wrong
                        LoadErrorDetected = true;
                        Refresh();
                    }
                    retValue = !LoadErrorDetected;
                }
            }
            catch (NullReferenceException ex)
            {
                Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return retValue;
        }

        /// <summary>
        /// Load the control when you already have a settings object populated.
        /// </summary>
        /// <param name="settingsValue"></param>
        /// <returns></returns>
        public bool LoadSettings(
            CmsExplorerBarSettings settingsValue)
        {
            ShowProgressCircle = true;
            Cursor = Cursors.WaitCursor;
            var retValue = false;

            if (settings == null &&
                settingsValue != null ||
                settingsValue != null &&
                (settings.Loaded != settingsValue.Loaded ||
                 settingsValue.Loaded))
            {
                settings = settingsValue;

                if (!settings.LoadErrorDetected)
                {
                    ResetControl();

                    UpdateInternalControlLayout();
                    contextMenuList = settings.ContextMenuList;

                    AllowRefreshData = settings.AllowRefreshData;
                    AllowCompressExpand = settings.AllowCompressExpand;
                    DefaultStartupSize = settings.DefaultStartupSize;

                    // walk through the collection of buttons that is in the settings object.
                    foreach (var button in Settings.ButtonList)
                    {
                        var newButton = CreateButton(button);
                        var sectionHost = MakeSectionHost(newButton);
                        if (sectionHost != null)
                        {
                            sectionHost.CorporateImage = string.IsNullOrEmpty(button.ImagePath) ? Settings.CorporateImage : button.ImagePath;
                            sectionHost.SetPanes(newButton.XmlButtonDefinition.Panes);
                            sectionHost.CreatePanesFromXml();

                            hosts.Add(sectionHost);
                        }

                    }

                    navButton.ResetNavigationInset();
                    SelectFirstButton();
                    GetCurrentButtonState();

                    if (HostingControl != null)
                    {
                        SynchronizeSecuritySettingsWithCurrentSettings();
                        // DWP - 08/02/2011 - 1-36013
                        // The data for the panes were getting loaded into the pane during the
                        // loading of the pane and the new nodes were not always getting into
                        // the TreeViews before the initial loading of the tree and it was
                        // causing issues with getting nodes to load their initial data.
                        var maxWidth = 0;
                        var paneWidth = 0;
                        if (hosts != null &&
                            hosts.Count > 0)
                        {
                            foreach (var host in hosts)
                            {
                                if (host.Panes != null &&
                                    host.Panes.Count > 0)
                                {
                                    foreach (var pane in host.Panes)
                                    {
                                        paneWidth = pane.WidestRequiredText();
                                        if (paneWidth > maxWidth)
                                            maxWidth = paneWidth;
                                        if (pane.AllowRefreshData)
                                            pane.RefreshData();
                                    }
                                }
                            }
                        }
                        if (Settings.StartupSizeAutomatic)
                            HostingControl.ExplorerBarWidth = maxWidth;
                    }

                    retValue = true;
                }
            }
            else if (settingsValue == null)
                Reset();

            Cursor = Cursors.Default;
            ShowProgressCircle = false;

            return retValue;
        }

        ///// <summary>
        ///// Only use this when we know in advance the securitySettings for the user.
        ///// </summary>
        ///// <param name="settingsValue"></param>
        ///// <param name="securitySettings"></param>
        ///// <returns></returns>
        //public bool LoadSettings(
        //    CmsExplorerBarSettings settingsValue,
        //    string securitySettings)
        //{
        //    // just set the xml security string with the value, we don't use the property here
        //    // because that would fire off a synchronization before we are ready.
        //    ModuleSettings.Instance.SecuritySettings = securitySettings;
        //    return (LoadSettings(settingsValue));
        //}

        ///// <summary>
        ///// Load the control via a memory stream that matches an CmsExplorerBarSettings object.
        ///// </summary>
        ///// <param name="ms"></param>
        ///// <returns></returns>
        //public static bool LoadSettings(
        //    MemoryStream ms)
        //{
        //    bool retValue = false;
        //    return retValue;
        //}

        #endregion

        /// <summary>
        /// Saves the file to whatever is specified
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <seealso cref="LoadFileFromDepository"/>
        /// <param name="fileDepository"></param>
        public void SaveFileFromDepository(
            MapFileManagement fileDepository)
        {
            GetSettings();

            switch (fileDepository)
            {
                case MapFileManagement.LocalOrNetworkedDrive:
                    SaveFileDialog sfd = null;
                    try
                    {
                        sfd = new SaveFileDialog
                        {
                            Title = "Save to local or networked drive",
                            Filter = CmsSharedMethods.FileFilterString(CmsSharedMethods.FilterNAVXmlFiles()),
                            FileName = DataPath,
                            FilterIndex = 1
                        };

                        // handle the save event
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {

                        }
                    }
                    finally
                    {
                        sfd?.Dispose();
                    }
                    break;
                case MapFileManagement.SqlServer:
                    {
                        // popupSqlPublisher.UIFileName = this.UIFileName;
                        // popupSqlPublisher.Description = this.Settings.Description;
                        // popupSqlPublisher.ExplorerBarSettings = Settings;
                        // popupSqlWriter.Show(PointToScreen(new Point(0, 0)));
                    }
                    break;
            }
        }

        #endregion

        #region Button Procedures ================================================

        /// <summary>
        /// Returns an actual button that represents whatever our demand is.
        /// </summary>
        /// <remarks>
        /// Originally this was in three functions but code was so similar moved everything into one. This is coded
        /// so we can add additional enumerators to this.
        /// </remarks>
        /// <param name="buttonVisibility"></param>
        /// <returns></returns>
        public CmsExplorerBarButton GetButtonVisibility(
            ExplorerBarButtonVisibility buttonVisibility)
        {
            // if there is nothing in the buttons list then just return null
            if (buttons.Count == 0)
                return null;

            CmsExplorerBarButton button = null;
            var starting = 0;
            var ending = 0;

            if (buttonVisibility == ExplorerBarButtonVisibility.FirstVisibleButton || buttonVisibility == ExplorerBarButtonVisibility.FirstInvisibleButton)
            {
                starting = 0;
                ending = buttons.Count - 1;
            }
            else if (buttonVisibility == ExplorerBarButtonVisibility.LastVisibleButton)
            {
                starting = buttons.Count - 1;
                ending = 0;
            }

            if (starting <= ending && buttonVisibility != ExplorerBarButtonVisibility.LastVisibleButton)
            {
                for (var loop = starting; loop <= ending; loop++)
                {
                    if (buttons[loop].ButtonType == ButtonType.Standard)
                    {
                        if (buttonVisibility == ExplorerBarButtonVisibility.FirstVisibleButton)
                        {
                            if (!buttons[loop].Collapsed)
                            {
                                button = buttons[loop];
                                break;
                            }
                        }
                        else if (buttonVisibility == ExplorerBarButtonVisibility.FirstInvisibleButton)
                        {
                            if (buttons[loop].Collapsed)
                            {
                                button = buttons[loop];
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                // walk from the end to the beginning
                for (var loop = starting; loop >= ending; loop--)
                {
                    if (buttons[loop].ButtonType == ButtonType.Standard)
                    {
                        if (buttonVisibility == ExplorerBarButtonVisibility.LastVisibleButton)
                        {
                            if (!buttons[loop].Collapsed)
                            {
                                button = buttons[loop];
                                break;
                            }
                        }
                    }
                }
            }

            return button;
        }

        #endregion

        #region Load Server Data =================================================

        // these methods are called from the pane to populate information in the control

        /// <summary>
        ///
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public DataTable LoadServerData(
            DataType dataType)
        {
            DataTable dt = null;
            DataTable dtResult = null;
            try
            {
                dt = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dt.Columns.Add("Code");
                dt.Columns.Add("Description");

                var rnd = new Random();
                var seedValue = rnd.Next(1, 20);
                for (var x = 1; x <= seedValue; x++)
                {
                    dt.Rows.Add(string.Format(CultureInfo.CurrentCulture, "{0}{1}", dataType.ToString(), x),
                        string.Format(CultureInfo.CurrentCulture, "Lorem ipsum {0} desc.", dataType.ToString()));
                }
                dtResult = dt;
                dt = null;
            }
            finally
            {
                dt?.Dispose();
            }

            return dtResult;
        }

        #endregion

        #endregion

        #region Protected Overridden Method ======================================

        /// <summary>
        /// Paint the background
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
        /// <exception cref="ArgumentNullException">e</exception>
        protected override void OnPaintBackground(
            PaintEventArgs e)
        {
            if (initializing)
                return;
            if (e == null)
                throw new ArgumentNullException("e");
            base.OnPaintBackground(e);

            if ((settings != null && settings.LoadErrorDetected) || LoadErrorDetected)
            {
                // set the color settings directly to the variable, otherwise it will
                // slow down the UI big time.
                color1 = Color.DarkRed;
                color2 = Color.Red;
                lgMode = LinearGradientMode.Vertical;

                if (string.IsNullOrEmpty(DataPath))
                    lcCaption = "Error detected loading interface file";
                else
                {
                    lcCaption = string.Format(CultureInfo.CurrentCulture,
                        "Error detected loading interface file: {0}",
                        DataPath);
                }
            }
            else
            {
                color1 = SystemColors.GradientActiveCaption;
                color2 = SystemColors.ActiveCaption;
                lgMode = LinearGradientMode.Vertical;
            }

            using (var lgb =
                new LinearGradientBrush(ClientRectangle, Color1, Color2, LGMode))
            {
                e.Graphics.Clear(Color.Transparent);
                lgb.SetSigmaBellShape(SigmaBell);
                e.Graphics.FillRectangle(lgb, ClientRectangle);
            }

            CMSharedMethods.RenderBorder(e.Graphics, ClientRectangle, Color1);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(
            PaintEventArgs e)
        {
            if (initializing)
                return;
            if (e == null)
                throw new ArgumentNullException("e");

            var rc1 = Rectangle.Empty;
            var caption = string.Empty;
            var graphicsHandle = e.Graphics;

            if (!Compressed)
            {
                caption = lcCaption;
                if (settings == null)
                {
                    // just let the user know there is nothing loaded
                    // caption = "No settings interface loaded!";

                    rc1 = LCMessageRectangle(graphicsHandle, caption);
                    graphicsHandle.DrawString(caption, lcFont, Brushes.Snow, rc1, lcSF);
                }
                else
                {
                    //caption = lcCaption;
#if DEBUG
                    if (settings.LoadErrorDetected)
                    {
                        // only if we are in debug mode should we display this error message
                        if (settings != null)
                            caption = string.Format("Error Detected loading {0} - {1}", DataPath, settings.LoadErrorMessage);
                        else
                            caption = "There was an error loading the control.";
                    }
#endif
                    rc1 = LCMessageRectangle(graphicsHandle, caption);
                    if (ShowProgressCircle)
                    {
                        lc.Location = LCOffset();
                        rc1 = LCMessageRectangle(graphicsHandle, lcCaption);
                    }
                    graphicsHandle.DrawString(caption, lcFont, Brushes.Snow, rc1, lcSF);
                }
            }

            base.OnPaint(e);
        }

        /// <summary>
        /// Raises the <see cref="E:Resize" /> event.
        /// </summary>
        /// <param name="eventArgs">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected override void OnResize(
            EventArgs eventArgs)
        {
            base.OnResize(eventArgs);
            ppvNodeSlide.Height = Height - navButton.Height - 2;
            DoLayout();
        }

        #endregion

        #region On_XXX methods ===================================================

        /// <summary>
        /// Message to say the user does not have access rights to a particular feature they
        /// are trying to access.
        /// </summary>
        /// <param name="e"></param>
        private void OnNoAccessRights(
            ExplorerBarGenericEventArgs e)
        {
            if (NoAccessRights != null)
                NoAccessRights(this, e);
        }

        /// <summary>
        /// Feature is currently unavailable, could be due to module not being installed, etc.
        /// </summary>
        /// <param name="e"></param>
        private void OnFeatureUnavailable(
            ExplorerBarGenericEventArgs e)
        {
            if (FeatureUnavailable != null)
                FeatureUnavailable(this, e);
        }

        /// <summary>
        /// Raise and event up to the system that the user wants to update data on the control
        /// </summary>
        /// <param name="e"></param>
        private void OnRequestServerData(
            ServerDataEventArgs e)
        {
            if (RequestServerData != null)
                RequestServerData(this, e);
        }

        /// <summary>
        /// Raise an event to show a lookup.
        /// </summary>
        /// <param name="e"></param>
        private void OnRequestLookup(
            LookupEventArgs e)
        {
            if (RequestLookup != null)
                RequestLookup(this, e);
        }

        /// <summary>
        /// Raise a message to the operating system that something changed
        /// </summary>
        private void OnInternalInformationChanged()
        {
            if (InternalInformationChanged != null)
                InternalInformationChanged(this, EventArgs.Empty);
        }

        /// <summary>
        /// Current focused item changed method.
        /// </summary>
        /// <param name="e"></param>
        private void OnCurrentFocusedItemChanged(
            ExplorerBarFocusedItemChangedEventArgs e)
        {
            if (CurrentFocusedItemChanged != null)
                CurrentFocusedItemChanged(this, e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="e"></param>
        private void OnReportCommand(
            ReportCommandEventArgs e)
        {
            if (ReportCommand != null)
                ReportCommand(this, e);
        }

        /// <summary>
        /// User wants to preview a report on screen
        /// </summary>
        /// <param name="e"></param>
        private void OnReportPreview(
            ReportCommandEventArgs e)
        {
            if (ReportPreview != null)
                ReportPreview(this, e);
        }

        /// <summary>
        /// User wants to show a navigation map in the hosting control
        /// </summary>
        /// <param name="e"></param>
        private void OnNavigationToMap(
            CmsGenericNavigateToMapEventArgs e)
        {
            if (NavigateToMap != null)
                NavigateToMap(this, e);
        }

        /// <summary>
        /// Shows the default view for the explorer bar
        /// </summary>
        private void OnShowDefaultView()
        {
            if (ShowDefaultView != null)
                ShowDefaultView(this, EventArgs.Empty);
        }

        /// <summary>
        /// Shows the default controls for the office host without changing
        /// a map or integration view
        /// </summary>
        /// <seealso cref="OnReportPreview"/>
        private void OnShowDefaultControls()
        {
            if (ShowDefaultControls != null)
                ShowDefaultControls(this, EventArgs.Empty);
        }

        /// <summary>
        /// Raise an internal command event
        /// </summary>
        /// <param name="e"></param>
        private void OnInternalCommand(
            ExplorerBarCommandEventArgs e)
        {
            if (InternalCommand != null)
                InternalCommand(this, e);
        }

        /// <summary>
        /// User would like to see whatever help topic is defined.
        /// </summary>
        /// <param name="e"></param>
        private void OnNavigateToHelpTopic(
            HelplinkCommandEventArgs e)
        {
            if (NavigateToHelpTopic != null)
                NavigateToHelpTopic(this, e);
        }

        /// <summary>
        /// Execute an external shell command and pass it on to the environment
        /// </summary>
        /// <param name="e"></param>
        private void OnExternalShellCommand(
            NavigationExternalShellEventArgs e)
        {
            if (ExternalShellCommand != null)
                ExternalShellCommand(this, e);
            else
            {
                if (string.IsNullOrEmpty(e.ShellProcess.ShellExecutablePath))
                    return;

                if (WarnOnExternalShellCommand)
                {
                    if (MessageBox.Show(
                        string.Format(CultureInfo.CurrentCulture, "An external process '{0}' has been requested to start, do you want to start it?",
                            e.ShellProcess.ShellExecutablePath),
                        "Run External Shell Command",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.ServiceNotification
                        ) == DialogResult.No)
                    {
                        return;
                    }
                }

                // process the shell command
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = e.ShellProcess.ShellExecutablePath,
                    WindowStyle = e.ShellProcess.ShellProcessWindowStyle
                };
                System.Diagnostics.Process.Start(psi);
            }
        }

        /// <summary>
        /// We just loaded a map into the interface
        /// </summary>
        /// <remarks>
        /// This became necessary to handle a single event of a map being loaded into the
        /// control. Necessary for integration to the CmsOfficeHost.
        /// </remarks>
        /// <param name="e"></param>
        private void OnMapLoaded(
            NavigationGenericEventArgs e)
        {
            if (MapLoaded != null)
                MapLoaded(this, e);
        }

        /// <summary>
        /// Raise a message up the office host to show the report controls
        /// this will include the CmsReportPreview and CmsReportPreviewDescription
        /// </summary>
        private void OnShowReportControls()
        {
            if (ShowReportControls != null)
                ShowReportControls(this, EventArgs.Empty);
        }

        /// <summary>
        /// Raise a message up to the office host control to show the workflow controls
        /// this will include the CMSProcessMapInterface and the ModulePreferences
        /// </summary>
        private void OnShowWorkflowControls()
        {
            if (ShowWorkflowControls != null)
                ShowWorkflowControls(this, EventArgs.Empty);
        }

        #endregion

        #region Properties =======================================================

        private int lcEnabledCount = 0;
        /// <summary>
        /// Display the progress circle
        /// </summary>
        /// <remarks>
        /// A property made more sense for this object
        /// </remarks>
        [Browsable(false)]
        private bool ShowProgressCircle
        {
            get
            {
                return showProgressCircle;
            }
            set
            {
                if (HostingControl == null)
                {
                    showProgressCircle = false;
                }
                else
                {
                    if (value)
                        lcEnabledCount++;
                    else
                        lcEnabledCount--;
                    if (lcEnabledCount < 0)
                        lcEnabledCount = 0;
                    showProgressCircle = lcEnabledCount != 0;
                    if (lc != null)
                    {
                        lc.Visible = showProgressCircle;
                        lc.Active = showProgressCircle;
                        if (showProgressCircle)
                        {
                            lc.Location = LCOffset();
                            lc.BringToFront();

                            // we only need to draw the lcMessage if the value is true
                            lcCaption = "Loading control, please wait...";
                            var graphicsHandle = Graphics.FromHwnd(Handle);
                            var rc1 = LCMessageRectangle(graphicsHandle, lcCaption);
                            graphicsHandle.DrawString(lcCaption, lcFont, Brushes.Snow, rc1, lcSF);
                            Refresh();
                        }
                        else
                        {
                            lcCaption = "No settings interface loaded. Specify one and then initiate the load sequence!";
                            var graphicsHandle = Graphics.FromHwnd(Handle);
                            var rc1 = LCMessageRectangle(graphicsHandle, lcCaption);
                            graphicsHandle.DrawString(lcCaption, lcFont, Brushes.Snow, rc1, lcSF);
                            Refresh();
                        }
                    }
                }
            }
        }

        #endregion

        #region Separator Events - Adds and removes buttons in context menu ======

        /// <summary>
        /// Request server data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sepButton_RequestServerData(
            object sender,
            ServerDataEventArgs e)
        {
            OnRequestServerData(e);
        }

        private bool ProcessingSeparator = false;
        /// <summary>
        /// User is moving the separator bar - triggering hiding or showing
        /// buttons on the control
        /// </summary>
        /// <remarks>
        /// Since the control can be hosted in inside of an officeHost control
        /// changing the slider up and down can be
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sepButton_SeparatorPointChanged(
            object sender,
            ExplorerBarPointChangedEventArgs e)
        {
            if (ProcessingSeparator)
                return;
            ProcessingSeparator = true;
            var refreshLayout = false;                     // do we need to refresh the layout of controls
            GetCurrentButtonState();

            if (currentButtonState.FirstVisibleButton != null)
            {
                if (e.TopCoordinate >= sepButton.Location.Y + Constants.STANDARDHEIGHT)
                {
                    // user is moving the separator down so let's hide the last button
                    HideButton(currentButtonState.LastVisibleButton, true);
                    refreshLayout = true;
                }
                else if (e.TopCoordinate <= (sepButton.Location.Y - Constants.STANDARDHEIGHT))
                {

                    if (ButtonsHidden())
                    {
                        // user is moving the separator up so let's show the first invisible button
                        HideButton(currentButtonState.FirstInvisibleButton, false);
                        refreshLayout = true;
                    }
                }
            }
            else
            {
                // there are no buttons visible so let's just show the first invisible button
                if (currentButtonState.FirstInvisibleButton != null)
                {
                    if (e.TopCoordinate <= sepButton.Location.Y - Constants.STANDARDHEIGHT)
                    {
                        HideButton(currentButtonState.FirstInvisibleButton, false);
                        refreshLayout = true;
                    }
                }
            }
            if (refreshLayout)
                DoLayout();
            ProcessingSeparator = false;
        }

        /// <summary>
        /// When the control is compressed, move the hidden buttons to the context menu.
        /// </summary>
        /// <remarks>
        /// This only performs this action if the explorer bar is compressed.
        /// </remarks>
        private void MoveHiddenButtonsToContextMenu()
        {
            // are there any buttons that are invisible? If not just return
            if (currentButtonState.FirstInvisibleButton == null)
                return;

            if (SeparatorForButtonsExists() == 0)
                AddSeparatorForButtons();

            // we need to reverse the walk to add the button into the context menu
            for (var x = buttons.Count - 1; x >= 0; x--)
            {
                var button = buttons[x];
                if (button.Collapsed)
                    MoveHiddenButtonsToContextMenu(button);
            }
        }

        /// <summary>
        /// Moves a single button to the context menu
        /// </summary>
        /// <remarks>
        /// Regardless of what method we go through, all buttons get added to the menu here.
        /// </remarks>
        /// <param name="button"></param>
        private void MoveHiddenButtonsToContextMenu(
            CmsExplorerBarButton button)
        {
            if (!Compressed)
                return;

            if (button != null)
            {
                var separatorPosition = SeparatorForButtonsExists();
                if (separatorPosition == 0)
                    separatorPosition = AddSeparatorForButtons();

                if (!DoesContextMenuButtonExists(button))
                {
                    var item = MakeContextMenuItem(button);

                    // each button needs to be wired to an event processor, all buttons
                    // use the same processor click event below.
                    if (item != null)
                        contextMenuStrip.Items.Insert(separatorPosition + 1, item);
                }
            }
        }

        /// <summary>
        /// Force an item into the context menu
        /// </summary>
        /// <param name="button"></param>
        private void ForceButtonToContextMenu(
            CmsExplorerBarButton button)
        {
            if (button != null)
            {
                var separatorPosition = SeparatorForButtonsExists();
                if (separatorPosition == 0)
                    separatorPosition = AddSeparatorForButtons();

                if (!DoesContextMenuButtonExists(button))
                {
                    var item = MakeContextMenuItem(button);
                    // each button needs to be wired to an event processor, all buttons
                    // use the same processor click event below.
                    if (item != null)
                        contextMenuStrip.Items.Insert(separatorPosition + 1, item);
                }
            }
        }

        /// <summary>
        /// Make the context menu item needed for a button.
        /// </summary>
        /// <param name="button">Explorer Bar Button to get the menu item information from.</param>
        /// <returns>returns either a valid ToolStripMenuItem or a null.</returns>
        /// <remarks>
        /// This function was made to fix a CA2000 error.
        /// </remarks>
        private ToolStripMenuItem MakeContextMenuItem(
            CmsExplorerBarButton button)
        {
            ToolStripMenuItem item = null;
            ToolStripMenuItem tmpItem = null;
            try
            {
                tmpItem = new ToolStripMenuItem(button.Caption);

                // update the Image on the menu only if we an Image assigned to the control
                if (!string.IsNullOrEmpty(button.ImagePath))
                {
                    tmpItem.Image = CmsSharedMethods.ThumbnailImage(button.ImagePath, 24, 24);
                    tmpItem.ImageAlign = ContentAlignment.MiddleLeft;
                }
                tmpItem.TextAlign = ContentAlignment.MiddleRight;
                tmpItem.Tag = button.Id;
                tmpItem.Click += new EventHandler(menuItem_Click);

                item = tmpItem;
                tmpItem = null;
            }
            finally
            {
                tmpItem?.Dispose();
            }
            return item;
        }

        /// <summary>
        /// The user has clicked on a context menu for a button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItem_Click(
            object sender,
            EventArgs e)
        {
            var buttonID = ((ToolStripMenuItem)sender).Tag.ToString();
            var button = GetButton(buttonID);
            if (button != null)
            {
                UnselectAllButThisOne(button);
                PositionNavigationPanePlacement();
                navButton.UnselectAllButThisOne(buttonID);
            }
        }

        /// <summary>
        /// Method that determines if a separator line exists on the control
        /// </summary>
        /// <returns></returns>
        private int SeparatorForButtonsExists()
        {
            var retValue = 0;
            for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
            {
                if (contextMenuStrip.Items[x] is ToolStripSeparator)
                {
                    var separator = (ToolStripSeparator)contextMenuStrip.Items[x];
                    if (separator.Tag != null && !string.IsNullOrEmpty(separator.Tag.ToString()))
                    {
                        retValue = x;
                        // there is only one separator for this stuff so just exit the loop
                        // once we reach here...
                        break;
                    }
                }
            }
            return retValue;
        }

        /// <summary>
        /// Does a particular button already exist
        /// </summary>
        /// <param name="button"></param>
        /// <returns></returns>
        private bool DoesContextMenuButtonExists(
            CmsExplorerBarButton button)
        {
            var retValue = false;
            if (button != null)
            {
                for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
                {
                    if (contextMenuStrip.Items[x] is ToolStripMenuItem)
                    {
                        var menuItem = (ToolStripMenuItem)contextMenuStrip.Items[x];
                        if (menuItem.Tag != null && !string.IsNullOrEmpty(menuItem.Tag.ToString()))
                        {
                            if (menuItem.Tag.ToString() == button.Id.ToString())
                                retValue = true;
                        }
                    }
                }
            }

            return retValue;
        }

        /// <summary>
        /// Add a separator line to the context menu
        /// </summary>
        private int AddSeparatorForButtons()
        {
            ToolStripSeparator sep = null;
            ToolStripSeparator tmpSep = null;
            try
            {
                tmpSep = new ToolStripSeparator
                {
                    Tag = Guid.NewGuid()
                };
                sep = tmpSep;
                tmpSep = null;
                contextMenuStrip.Items.Add(sep);
            }
            finally
            {
                tmpSep?.Dispose();
            }

            return (contextMenuStrip.Items.Count - 1);
        }

        /// <summary>
        /// Remove the context menu separator - required when the last button is removed
        /// </summary>
        private void RemoveContextMenuSeparatorForButtons()
        {
            for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
            {
                if (contextMenuStrip.Items[x] is ToolStripSeparator)
                {
                    var separator = (ToolStripSeparator)contextMenuStrip.Items[x];
                    if (separator.Tag != null && !string.IsNullOrEmpty(separator.Tag.ToString()))
                    {
                        contextMenuStrip.Items.Remove(separator);
                        // there is only one separator for this stuff so just exit the loop
                        // once we reach here...
                        break;
                    }

                }
            }
        }

        /// <summary>
        /// Are there context menu buttons on the context menu
        /// </summary>
        /// <returns></returns>
        private int ContextMenuButtonsExist()
        {
            var counter = 0;
            for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
            {
                if (contextMenuStrip.Items[x] is ToolStripMenuItem)
                {
                    var menuItem = (ToolStripMenuItem)contextMenuStrip.Items[x];
                    if (menuItem.Tag != null && !string.IsNullOrEmpty(menuItem.Tag.ToString()))
                        counter++;
                }
            }
            return counter;
        }

        /// <summary>
        /// Removes a button from the context menu
        /// </summary>
        /// <param name="button"></param>
        private void RemoveButtonContextMenu(
            CmsExplorerBarButton button)
        {
            if (button != null)
            {
                var buttonRemoved = false;

                for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
                {
                    if (contextMenuStrip.Items[x] is ToolStripMenuItem)
                    {
                        var menuItem = (ToolStripMenuItem)contextMenuStrip.Items[x];
                        if (menuItem.Tag != null && !string.IsNullOrEmpty(menuItem.Tag.ToString()))
                        {
                            if (menuItem.Tag.ToString() == button.Id.ToString())
                            {
                                contextMenuStrip.Items.Remove(menuItem);
                                buttonRemoved = true;
                            }
                        }
                    }
                }

                if (buttonRemoved)
                {
                    // an additional check in case we removed the last button.
                    if (ContextMenuButtonsExist() == 0)
                        RemoveContextMenuSeparatorForButtons();
                }
            }
        }

        /// <summary>
        /// Remove button context menu items - this will be called when the user
        /// changes the compressionState of this control
        /// </summary>
        private void RemoveButtonContextMenu()
        {
            for (var x = contextMenuStrip.Items.Count - 1; x >= 0; x--)
            {
                if (contextMenuStrip.Items[x] is ToolStripSeparator)
                {
                    var separator = (ToolStripSeparator)contextMenuStrip.Items[x];
                    if (separator.Tag != null && !string.IsNullOrEmpty(separator.Tag.ToString()))
                    {
                        contextMenuStrip.Items.Remove(separator);
                        // there is only one separator for this stuff so just exit the loop
                        // once we reach here...
                        break;
                    }

                }
                else if (contextMenuStrip.Items[x] is ToolStripMenuItem)
                {
                    var menuItem = (ToolStripMenuItem)contextMenuStrip.Items[x];
                    if (menuItem.Tag != null && !string.IsNullOrEmpty(menuItem.Tag.ToString()))
                        contextMenuStrip.Items.Remove(menuItem);
                }
            }
        }

        #endregion

        #region Dynamic Context Menu Event Handlers ==============================

        /// <summary>
        /// Called when the context menu closes to unselect the context menu button on
        /// the navigator button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void contextMenuStrip_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            if (navButton != null)
                navButton.UnselectContextMenu();
        }

        // These events are wired up in the CreateItemNodeContextMenu routine

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dynamicContextMenuStrip_MouseLeave(
            object sender,
            EventArgs e)
        {
            ppvNodeSlide.AutoClose = true;
        }

        /// <summary>
        /// Called when the context menu is opened from a slider
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dynamicContextMenuStrip_Opening(
            object sender,
            CancelEventArgs e)
        {
            Debug.WriteObject("Setting ppvNodeSlide.AutoClose=false");
            ppvNodeSlide.AutoClose = false;

        }

        /// <summary>
        /// Called when the context menu closes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dynamicContextMenuStrip_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            // reset the slider autoClose back to true, we could have set it to false
            // if a context menu was activated from the popup
            Debug.WriteObject("Setting ppvNodeSlide.AutoClose=true");
            ppvNodeSlide.AutoClose = true;
        }

        /// <summary>
        /// Event that is raised when the user clicks on an item in the dynamic context menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mi_Click(
            object sender,
            EventArgs e)
        {
            // create an event handler for a command object
            var cEA = new ExplorerBarCommandEventArgs(
                Convert.ToString(((ToolStripMenuItem)sender).Tag, CultureInfo.InvariantCulture));

            if (cEA.CommandId != "REFRESH")
            {
                // raise the internal command up through the system.
                OnInternalCommand(cEA);
                ppvNodeSlide.Close();                           // this closes the slider
                PaneOpened = false;
            }
            else
            {
                // send the message back to the pane that called it - this is a refresh
                // event for an individual tree node
                if (activeSectionPane != null)
                {
                    activeSectionPane.RefreshDataForNode(cEA.NodeId);
                    activeSectionPane = null;
                }
            }
        }

        #endregion

        #region Load Circle Supporting ===========================================

        /// <summary>
        /// Returns the offset for the ProgressCircle
        /// </summary>
        /// <returns></returns>
        private Point LCOffset()
        {
            var ptCenterX = ClientRectangle.Width / 2;
            var ptCenterY = ClientRectangle.Height / 2;

            var ptOffset = new Point(
                        (ptCenterX - lc.Width / 2),
                        (ptCenterY - lc.Height / 2));

            return ptOffset;
        }

        /// <summary>
        /// Returns the text rectangle for the message displayed to user during loading
        /// process or error process.
        /// </summary>
        /// <param name="graphicsHandle"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        private Rectangle LCMessageRectangle(
            Graphics graphicsHandle,
            string caption)
        {
            // y (TOP) location for rectangle - basically the height of the progress circle +
            // the offset of where it is located + 2 pixels for additional spacing.
            var y = LCOffset().Y + lc.Height + 2;

            var size = graphicsHandle.MeasureString(caption, lcFont,
                        ClientRectangle.Width - 4, lcSF);
            var rc1 = new Rectangle(2, y, ClientRectangle.Width - 4, (int)size.Height);

            return rc1;
        }

        #endregion

        #region TitleBar Event Handling ==========================================

        /// <summary>
        /// User wants to auto size the width of the control based on text that is in the control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void titleBar_DoubleClicked(
            object sender,
            EventArgs e)
        {
            if (initializing)
                return;

            if (Compressed)
                Compressed = false;

            var button = GetSelectedButton();
            if (button != null)
                Caption = button.Caption;

            PositionNavigationPanePlacement();

            if (HostingControl != null)
            {
                HostingControl.ExplorerBarWidth = MaximumRequiredWidth();
                ppvNodeSlide.Width = HostingControl.ExplorerBarWidth;
            }

            DoLayout();
            Refresh();
        }

        /// <summary>
        /// Compress or Expand the control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void titleBar_CompressExpand(
            object sender,
            EventArgs e)
        {
            if (initializing)
                return;

            var button = GetSelectedButton();
            Compressed = (!compressed);                        // whatever the reversal of the current state
            // change this
            if (button != null)
            {
                if (!Compressed)
                    Caption = button.Caption;
                else
                {
                    peh.Caption = button.Caption;
                    peh.ImagePath = button.ImagePath;
                    Caption = string.Empty;
                }

                DoLayout();
                PositionNavigationPanePlacement();
            }

            DoLayout();
            Refresh();
        }

        /// <summary>
        /// Refresh all of the associated controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void titleBar_RefreshControl(
            object sender,
            EventArgs e)
        {
            titleBar.Invalidate();

            if (HostingControl != null)
                titleBar.ActivateLC = true;

            foreach (var sectionHost in hosts)
                sectionHost.RefreshPanes();

            if (HostingControl != null)
                titleBar.ActivateLC = false;
        }

        /// <summary>
        /// Event triggered when user expands or compresses Explorer bar
        /// by clicking on button on TitleBar.
        /// </summary>
        /// <param name="e"></param>
        private void OnIsCompressed(
            ExBCompressionEventArgs e)
        {
            if (IsCompressed != null)
                IsCompressed(this, e);
        }

        #endregion

        #region Standard Buttons Support =========================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ButtonSelected(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ButtonClicked(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
            UnselectAllButThisOne(e.Button);
            Caption = compressed ? string.Empty : e.Button.Caption;
            navButton.UnselectAll();
            PositionNavigationPanePlacement();

            // DG.11.10.2010 Modification made to handle the click action for the button clicked on
            if (e.ClickAction == 0)
                OnShowWorkflowControls();
            else if (e.ClickAction == 1)
                OnShowReportControls();
        }

        #endregion

        #region Navigator Buttons ================================================

        /// <summary>
        /// User wants to show the context menu for the control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void navButton_ShowExplorerContextMenu(
            object sender,
            EventArgs e)
        {
            var pt = new Point(DisplayRectangle.Right, navButton.Top);
            ShowContextMenu(pt);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void navButton_ButtonSelected(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
            if (e.Button.ButtonType == ButtonType.SmallNavigationInset)
            {
                foreach (var button in buttons)
                {
                    if (button.Id == e.Button.Id)
                        button.Selected = e.Button.Selected;
                    else
                        button.Selected = !e.Button.Selected;
                }
            }
        }

        /// <summary>
        /// User clicked on the iconized button and wants to execute what
        /// the button represents
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void navButton_ButtonClicked(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
            if (e.Button.ButtonType == ButtonType.SmallNavigationInset)
            {
                navButton.UnselectAllButThisOne(e.Button);
                Caption = e.Button.Caption;

                var button = GetButton(e.Button.Id.ToString());
                if (button != null)
                {
                    UnselectAllButThisOne(button);
                    PositionNavigationPanePlacement();
                }
            }
        }

        #endregion

        #region Navigation Pane ==================================================

        /// <summary>
        /// User has clicked on the navigation pane to show the node slider
        /// </summary>
        /// <remarks>
        /// Notice that we don't move any control here. Movement is taken care
        /// of when the user compresses or expands the control via the
        /// PositionNavigationPanePlacement() function.
        /// </remarks>
        /// <!--
        /// User can close the slider as well as open it by clicking on the navigationPane control.
        /// -->
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void navigationPane_PaneClicked(
            object sender,
            EventArgs e)
        {
            // calculate the location of the popup
            var pt = Parent.PointToScreen(Location);
            pt.X = pt.X + Constants.EBCOLLAPSEDWIDTH;

            peh.Caption = GetSelectedButton().Caption;
            peh.TitleBarFont = titleBar.Font;
            peh.TitleBarColor1 = titleBar.Color1;
            peh.TitleBarColor2 = titleBar.Color2;
            peh.TitleBarLGMode = titleBar.LGMode;
            peh.TitleBarMargin = titleBar.Margin;
            peh.TitleBarForeColor = titleBar.ForeColor;
            ppvNodeSlide.AutoClose = true;

            if (!PaneOpened)
            {
                ppvNodeSlide.Show(this, PointToClient(pt));
                PaneOpened = true;
            }
            else
            {
                ppvNodeSlide.Close();
                PaneOpened = false;
            }
        }

        #endregion

        #region Control Layout ===================================================

        /// <summary>
        /// Maximum width of the required.
        /// </summary>
        /// <returns></returns>
        internal int MaximumRequiredWidth()
        {
            var maxPaneWidth = activeHost.MaximumRequiredPaneWidth();
            var maxButtonWidth = MaximumRequiredButtonWidth();

            return maxPaneWidth > maxButtonWidth ? maxPaneWidth : maxButtonWidth;
        }

        /// <summary>
        /// Returns the maximum width required for all buttons on the control.
        /// </summary>
        /// <returns></returns>
        private int MaximumRequiredButtonWidth()
        {
            var maxWidth = 0;
            foreach (var button in buttons)
            {
                var gfrx = Graphics.FromHwndInternal(button.Handle);

                var sizef = gfrx.MeasureString(button.Caption, button.Font);
                if (maxWidth < (sizef.Width + 16))
                    maxWidth = (int)sizef.Width + 16;
            }
            return maxWidth;
        }

        /// <summary>
        /// Returns the calculated inner height of the client area of the control
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void UpdateInternalControlLayout()
        {
            try
            {
                internalControlLayout.Width = Width - 2;
                internalControlLayout.Location = HostedControlTopOffset();
                internalControlLayout.Height = CalculateHeight(internalControlLayout.Location, HostControlBottomOffset());
            }
            catch (NullReferenceException ex)
            {
                Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Position whatever control is required within the
        /// </summary>
        private void PositionNavigationPanePlacement()
        {
            // update the internalControlLayout structure with information relating to
            // what space is available
            UpdateInternalControlLayout();

            var button = GetSelectedButton();
            if (button != null)
            {
                activeHost = GetSectionHost(button.Id);

                if (activeHost == null)
                {
                    Cursor = Cursors.WaitCursor;
                    var sectionHost = MakeSectionHost(button);
                    if (sectionHost != null)
                    {
                        sectionHost.CorporateImage = string.IsNullOrEmpty(button.ImagePath) ? Settings.CorporateImage : button.ImagePath;

                        hosts.Add(sectionHost);

                        // DG.09.08.2010 - moved here so data get's populate properly after
                        // the node is loaded.
                        sectionHost.SetPanes(button.XmlButtonDefinition.Panes);
                        sectionHost.CreatePanesFromXml();

                        activeHost = sectionHost;
                    }
                    Cursor = Cursors.Default;
                }

                if (Compressed)
                {
                    navigationPane.Location = internalControlLayout.Location;
                    navigationPane.Width = internalControlLayout.Width;
                    navigationPane.Height = internalControlLayout.Height;

                    if (!navigationPane.Visible)
                    {
                        RemoveAllSectionHostControls();                 // this just removes any existing hosts from the control
                        // so there is room for the navigation pane
                        navigationPane.Visible = true;
                    }

                    // update the peh control with the settings from the button

                    peh.RemoveAllSectionHostControls();

                    peh.AddControl(activeHost);                           // additional checking on backside to not add control twice
                    peh.Caption = button.Caption;
                    peh.ImagePath = button.ImagePath;

                    activeHost.IsHostedInSlider = true;
                    activeHost.SliderHost = ppvNodeSlide;

                    peh.Refresh();
                }
                else
                {
                    peh.RemoveAllSectionHostControls();                 // disassociate any hosting controls from the popup
                    RemoveAllSectionHostControls();

                    navigationPane.Visible = false;

                    activeHost.Location = internalControlLayout.Location;
                    activeHost.Height = internalControlLayout.Height;
                    activeHost.Width = internalControlLayout.Width;

                    activeHost.Visible = true;
                    activeHost.Refresh();

                    activeHost.IsHostedInSlider = false;
                    activeHost.SliderHost = null;

                    if (!Controls.Contains(activeHost))
                        Controls.Add(activeHost);
                }
            }
        }

        /// <summary>
        /// Removes all section hosts from the controls collection
        /// </summary>
        /// <remarks>
        /// There is always one section host control in the controls collection,
        /// therefore this works... if there were more we need to walk through the
        /// controls collection backwards using the _index value.
        /// </remarks>
        private void RemoveAllSectionHostControls()
        {
            try
            {
                foreach (Control control in Controls)
                {
                    var sectionHost = control as CmsExplorerBarSectionHost;
                    if (sectionHost != null)
                    {
                        sectionHost.IsCompressing = Compressed;
                        Controls.Remove(control);
                    }
                }
            }
            catch (InvalidProgramException ex)
            {
                Debug.WriteObject(ex);
            }
        }

        /// <summary>
        /// Return whatever section host matches the id what is passed
        /// to the routine.
        /// </summary>
        /// <remarks>
        /// Each button has a section host attached
        /// </remarks>
        /// <param name="id"></param>
        /// <returns></returns>
        private CmsExplorerBarSectionHost GetSectionHost(
            Guid id)
        {
            CmsExplorerBarSectionHost retHost = null;
            if (hosts.Count == 0)
                return retHost;

            foreach (var host in hosts)
            {
                if (host.Id == id)
                {
                    retHost = host;
                    break;
                }
            }

            return retHost;
        }

        /// <summary>
        /// Makes a new whatever section host matches the id what is passed
        /// to the routine.
        /// </summary>
        /// <remarks>
        /// Each button has a section host attached
        /// </remarks>
        /// <param name="button"></param>
        /// <returns></returns>
        private CmsExplorerBarSectionHost MakeSectionHost(
            CmsExplorerBarButton button)
        {
            CmsExplorerBarSectionHost sectionHost = null;
            CmsExplorerBarSectionHost returnSection = null;
            try
            {
                sectionHost = new CmsExplorerBarSectionHost();
                // wire up the events
                sectionHost.CurrentFocusedItemChanged += new EventHandler<ExplorerBarFocusedItemChangedEventArgs>(sectionHost_CurrentFocusedItemChanged);
                sectionHost.ReportCommand += new EventHandler<ReportCommandEventArgs>(sectionHost_ReportCommand);
                sectionHost.ReportPreview += new EventHandler<ReportCommandEventArgs>(sectionHost_ReportPreview);
                sectionHost.NavigationMapShow += new EventHandler<CmsGenericNavigateToMapEventArgs>(sectionHost_NavigationMapShow);
                sectionHost.ShowDefaultView += new EventHandler(sectionHost_ShowDefaultView);
                sectionHost.ShowDefaultControls += new EventHandler(sectionHost_ShowDefaultControls);

                sectionHost.InternalCommand += new EventHandler<ExplorerBarCommandEventArgs>(sectionHost_InternalCommand);
                sectionHost.NavigateToHelpTopic += new EventHandler<HelplinkCommandEventArgs>(sectionHost_NavigateToHelpTopic);
                sectionHost.ShowContextMenu += new EventHandler<ExBShowContextMenuEventArgs>(sectionHost_ShowContextMenu);
                sectionHost.ExecuteDefaultContextMenu += new EventHandler<ExBShowContextMenuEventArgs>(sectionHost_ExecuteDefaultContextMenu);
                sectionHost.ExternalShellCommand += new EventHandler<NavigationExternalShellEventArgs>(sectionHost_ExternalShellCommand);
                sectionHost.RequestServerData += new EventHandler<ServerDataEventArgs>(sectionHost_RequestServerData);
                sectionHost.RequestLookup += new EventHandler<LookupEventArgs>(sectionHost_RequestLookup);

                sectionHost.NoAccessRights += new EventHandler<ExplorerBarGenericEventArgs>(sectionHost_NoAccessRights);
                sectionHost.FeatureUnavailable += new EventHandler<ExplorerBarGenericEventArgs>(sectionHost_FeatureUnavailable);

                sectionHost.Parent = this;
                sectionHost.Id = button.Id;

                // 01.12.2010.DG - Code to manage drawing the section panes properly if we are in a
                // control such as the CmsOfficeHost that manages the size of the control based on a
                // splitter control -- OnResize() and Resize
                sectionHost.RecalculateLayoutOnResize = RecalculateLayoutOnResize;

                if (string.IsNullOrEmpty(button.ImagePath))
                    sectionHost.CorporateImage = Settings.CorporateImage;
                else
                    sectionHost.CorporateImage = button.ImagePath;
                returnSection = sectionHost;
                sectionHost = null;
            }
            finally
            {
                sectionHost?.Dispose();
            }
            return returnSection;
        }

        /// <summary>
        /// Returns a point that represents the top offset for the contained control
        /// </summary>
        /// <returns>A point representing the location directly below the titlebar</returns>
        private Point HostedControlTopOffset()
        {
            var retValue = new Point(1, 0)
            {
                Y = titleBar.Bottom
            };
            return retValue;
        }

        /// <summary>
        /// Calculate the ending position of any control that is drawn in the hosted area
        /// </summary>
        /// <returns></returns>
        private Point HostControlBottomOffset()
        {
            var retValue = new Point(0, 0);
            retValue = sepButton.Location;
            return retValue;
        }

        /// <summary>
        /// Calculate the height of whatever hosted control is to be required
        /// </summary>
        /// <param name="top"></param>
        /// <param name="bottom"></param>
        /// <returns></returns>
        private static int CalculateHeight(
            Point top,
            Point bottom)
        {
            return bottom.Y - top.Y;
        }

        /// <summary>
        /// Resets the controls.
        /// </summary>
        /// <remarks>
        /// Nav button and separator buttons are not part of the button list, this is intentional
        /// so we don't accidentally delete those buttons from the control.
        /// </remarks>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void ResetControl()
        {
            try
            {
                Controls.Clear();

                // remove all of the buttons on the control
                if (buttons.Count > 0)
                    foreach (var button in buttons)
                        button.Dispose();
                buttons.Clear();
                if (hosts.Count > 0)
                    foreach (var host in hosts)
                        host.Dispose();
                hosts.Clear();

                // add the internal controls that will be on all of the explorer bars
                Controls.Add(titleBar);
                Controls.Add(sepButton);
                Controls.Add(navButton);
                Controls.Add(lc);
                Controls.Add(navigationPane);
                DoLayout();
            }
            catch (NullReferenceException ex)
            {
                Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Handles positioning of the controls that are in the control
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void DoLayout()
        {
            try
            {
                SuspendLayout();

                var pt = new Point(0, 0);
                //int y = this.ClientRectangle.Bottom;
                var width = ClientRectangle.Width;                     // shorthand to the width of the control
                var cumHeight = 0;                                          // cumulative button height
                var ptOffset = navButton.Location;                        // offset for the bottom of the stack

                for (var loop = buttons.Count - 1; loop >= 0; loop--)
                {
                    // only draw the specialized standard buttons
                    if (buttons[loop].ButtonType == ButtonType.Standard)
                    {
                        pt.X = 0;
                        cumHeight += buttons[loop].Height;
                        pt.Y = ptOffset.Y - cumHeight;
                        buttons[loop].Location = pt;
                        buttons[loop].Width = width;

                        // if the button is not in the button collection it will not be shown
                        if (!Controls.Contains(buttons[loop]))
                            Controls.Add(buttons[loop]);
                    }
                    if (ModuleSettings.Instance.UseDoEvents)
                        CmsDenaliCommon.CmsUtility.DoEvents("CmsExplorerBar.DoLayout #1");
                }

                if (sepButton != null)
                {
                    cumHeight += sepButton.Height;
                    pt.Y = ptOffset.Y - cumHeight;
                    sepButton.Location = pt;
                    sepButton.Width = width;
                }

                if (navButton == null)
                    return;
                navButton.DoLayout();

                #region Synchronization of Buttons with Context Menu =================

                var navSyncIds = navButton.ForcedContextButtons();
                if (navButton.ForceToContextMenuButtons())
                {
                    foreach (var guid in navSyncIds)
                    {
                        var button = GetButton(guid.ToString());
                        if (button != null)
                        {
                            button.ForceToContextMenu = true;

                            // this moves the button into the context menu regardless of
                            // the collapsed state of the control
                            ForceButtonToContextMenu(button);
                        }
                        if (ModuleSettings.Instance.UseDoEvents)
                            CmsDenaliCommon.CmsUtility.DoEvents("CmsExplorerBar.DoLayout #2");
                    }
                }

                // we need to rescan the buttons on the collection now so that we
                // can remove buttons that are not slated for moving to context menu.

                // this basically can happen as the user is resizing the control and originally
                // there were two buttons hidden and now there only needs to be one.
                var syncEBIDs = new List<Guid>();
                foreach (var button in buttons)
                {
                    if (button.ForceToContextMenu)
                        syncEBIDs.Add(button.Id);
                    if (ModuleSettings.Instance.UseDoEvents)
                        CmsDenaliCommon.CmsUtility.DoEvents("CmsExplorerBar.DoLayout #3");
                }

                foreach (var guid in syncEBIDs)
                {
                    // remove this object from the context menu
                    if (!navSyncIds.Contains(guid))
                    {
                        var button = GetButton(guid.ToString());
                        if (button != null)
                        {
                            RemoveButtonContextMenu(button);
                            button.ForceToContextMenu = false;
                        }
                    }
                    if (ModuleSettings.Instance.UseDoEvents)
                        CmsDenaliCommon.CmsUtility.DoEvents("CmsExplorerBar.DoLayout #4");
                }

                #endregion

                ResumeLayout();
                PositionNavigationPanePlacement();
            }
            catch (NullReferenceException ex)
            {
                Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Select the first button in the stack
        /// </summary>
        private void SelectFirstButton()
        {
            if (buttons.Count <= 0)
                return;

            buttons[0].Selected = true;
            Caption = buttons[0].Caption;
            DoLayout();
        }

        /// <summary>
        /// Are there any buttons hidden on the control?
        /// </summary>
        /// <remarks>
        /// This allows us not to have to refresh the control when the separator
        /// bar is moved above the highest position possible.
        /// </remarks>
        /// <returns></returns>
        private bool ButtonsHidden()
        {
            var retValue = false;
            foreach (var button in buttons)
            {
                if (button.Collapsed)
                {
                    retValue = true;
                    break;
                }
            }
            return retValue;
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private CmsExplorerBarButton GetSelectedButton()
        {
            if (buttons.Count == 0)
                return null;

            CmsExplorerBarButton retValue = null;

            foreach (var button in buttons)
            {
                if (button.Selected)
                {
                    retValue = button;
                    break;
                }
            }
            return retValue;
        }

        /// <summary>
        /// Returns whatever button is in question. If button can not be found,
        /// value will be null.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private CmsExplorerBarButton GetButton(
            string id)
        {
            CmsExplorerBarButton retValue = null;
            foreach (var button in buttons)
            {
                if (button.Id.ToString() == id)
                {
                    retValue = button;
                    break;
                }
            }
            return retValue;
        }

        /// <summary>
        /// Unselect all the buttons on the control, except this one
        /// </summary>
        /// <param name="btn"></param>
        private void UnselectAllButThisOne(
            CmsExplorerBarButton btn)
        {
            foreach (var button in buttons)
            {
                if (button == btn)
                {
                    button.Selected = true;
                    ShowSectionHost(button.Id);
                }
                else
                    button.Selected = false;
            }
        }

        /// <summary>
        /// Creates a button and wires up the click events
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///
        /// </remarks>
        private CmsExplorerBarButton MakeExplorerBarButton(
            string caption,
            string imagePath,
            string id,
            CmsExplorerBarXmlColorFontButtonSettings colorSettings,
            int clickAction)
        {
            CmsExplorerBarButton button = null;
            CmsExplorerBarButton tmpButton = null;
            try
            {
                tmpButton = new CmsExplorerBarButton(this, ButtonType.Standard, caption)
                {
                    ImagePath = imagePath,
                    ClickAction = clickAction,            // DG.11.10.2010 Modification to handle user needing to update the cmsOffice host

                    // 05.12.2010.DG Modified to allow user to change color settings
                    ColorFontSettings = colorSettings
                };

                if (colorSettings.ApplyColorSettingsToSystem)
                {
                    ButtonColor1 = colorSettings.Color1;
                    ButtonColor2 = colorSettings.Color2;

                    // these are reversed intentionally to give contrast to the user
                    titleBar.Color1 = colorSettings.Color2;
                    titleBar.Color2 = colorSettings.Color1;
                    titleBar.CaptionColor = colorSettings.SelectedFontColor;

                    sepButton.Color1 = colorSettings.Color2;
                    sepButton.Color2 = colorSettings.Color1;

                    navButton.Color1 = colorSettings.Color2;
                    navButton.Color2 = colorSettings.Color1;

                    Color1 = colorSettings.Color1;
                    Color2 = colorSettings.Color2;
                }

                if (!string.IsNullOrEmpty(id))
                    tmpButton.Id = new Guid(id);

                // wire up the buttons
                tmpButton.ButtonClicked += new EventHandler<GenericExplorerBarButtonEventArgs>(button_ButtonClicked);
                tmpButton.ButtonSelected += new EventHandler<GenericExplorerBarButtonEventArgs>(button_ButtonSelected);

                button = tmpButton;
                tmpButton = null;
            }
            catch (NullReferenceException ex)
            {
                Debug.WriteObject(ex);
            }
            finally
            {
                tmpButton?.Dispose();
            }
            return button;
        }

        /// <summary>
        /// Creates a button and wires up the click events
        /// </summary>
        /// <param name="caption"></param>
        /// <param name="imagePath"></param>
        /// <param name="id"></param>
        /// <param name="colorSettings"></param>
        /// <param name="clickAction"></param>
        /// <returns></returns>
        /// <remarks>
        ///
        /// </remarks>
        private CmsExplorerBarButton CreateButton(
            string caption,
            string imagePath,
            string id,
            CmsExplorerBarXmlColorFontButtonSettings colorSettings,
            int clickAction)
        {
            var button = MakeExplorerBarButton(caption, imagePath, id, colorSettings, clickAction);

            if (button != null)
            {
                buttons.Insert(buttons.Count, button);
                Controls.Add(button);
            }

            return button;
        }

        /// <summary>
        /// Creates a button from an Xml object.
        /// </summary>
        /// <param name="xmlButton"></param>
        /// <returns></returns>
        private CmsExplorerBarButton CreateButton(
            CmsExplorerBarXmlButton xmlButton)
        {
            var button = CreateButton(
                xmlButton.Caption,
                xmlButton.ImagePath,
                xmlButton.Id,
                xmlButton.XmlColorFontButtonSettings,
                xmlButton.ClickAction);  // This also adds the button to the containers.

            if (button != null)
            {
                // since we only create sections when we actually need them, we'll
                // save the individual settings for the button here - see:
                // PositionNavigationPanePlacement routine for creation of the pane
                button.XmlButtonDefinition = xmlButton;

                button.SetVisibleModules(xmlButton.VisibleModules);
                button.VisibilityLimiter = xmlButton.VisibilityLimiter;
                button.VisibilityLogic = xmlButton.VisibilityLogic;
                button.VisibilityExpression = xmlButton.VisibilityExpression;
                button.VisibilityBatch = xmlButton.VisibilityBatch;
            }
            return button;
        }

        /// <summary>
        /// One method to determine the button visibility state for the control
        /// </summary>
        /// <returns></returns>
        private ExplorerBarCurrentButtonState GetCurrentButtonState()
        {
            currentButtonState.FirstVisibleButton = GetButtonVisibility(ExplorerBarButtonVisibility.FirstVisibleButton);
            currentButtonState.LastVisibleButton = GetButtonVisibility(ExplorerBarButtonVisibility.LastVisibleButton);
            currentButtonState.FirstInvisibleButton = GetButtonVisibility(ExplorerBarButtonVisibility.FirstInvisibleButton);

            // update the context menu if required.
            if (currentButtonState.FirstInvisibleButton == null)
                EnableContextMenuStripItem("mnuShowMore", false);
            else
                EnableContextMenuStripItem("mnuShowMore", true);

            if (currentButtonState.FirstVisibleButton == null)
                EnableContextMenuStripItem("mnuShowFewer", false);
            else
                EnableContextMenuStripItem("mnuShowFewer", true);

            return currentButtonState;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="name"></param>
        /// <param name="enabled"></param>
        private void EnableContextMenuStripItem(
            string name,
            bool enabled)
        {
            foreach (ToolStripMenuItem tsmi in contextMenuStrip.Items)
            {
                if (tsmi.Name == name)
                {
                    tsmi.Enabled = enabled;
                    break;
                }
            }
        }

        /// <summary>
        /// Hide or show whatever button is required.
        /// </summary>
        /// <param name="button"></param>
        /// <param name="hide">True - hides the button, False-Shows it</param>
        private bool HideButton(
            CmsExplorerBarButton button,
            bool hide)
        {
            if (button == null)
                return false;
            button.Collapsed = hide;
            // we need to update the navInset button with whatever we doing here
            // remember: as a button is hidden an entry point get's created/deleted on
            // the navigation button

            if (hide)
            {
                navButton.AddNavigationInset(button, Compressed);
                MoveHiddenButtonsToContextMenu(button);
            }
            else
            {
                navButton.RemoveNavigationInset(button);
                RemoveButtonContextMenu(button);
            }
            DoLayout();
            return true;
        }

        /// <summary>
        /// Get settings from the control
        /// </summary>
        private void GetSettings()
        {
            Settings.LastModifiedBy = SystemInformation.UserName;
            Settings.LastModifiedDate = DateTime.Now;
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Format("Caption = '{0}', Buttons = {1}", Caption, buttons.Count);
        }

        #endregion

        #region Navigation Inset Button ==========================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="pt"></param>
        private void ShowContextMenu(Point pt)
        {
            contextMenuStrip.Show(PointToScreen(pt));
        }

        #endregion

        #region Section Host Procedures ==========================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="id"></param>
        private void ShowSectionHost(
            Guid id)
        {
            if (!Compressed)
            {
                // show the section host in the control

            }
        }

        #region Section Host Event Handling ======================================

        /// <summary>
        /// Returns a menu type that matches whatever is defined in the itemNode
        /// </summary>
        /// <param name="itemNode"></param>
        /// <returns></returns>
        private CmsExplorerBarXmlContextMenu GetCmsEBXMLContextMenu(
            CmsExplorerBarXmlItemNode itemNode)
        {
            CmsExplorerBarXmlContextMenu contextMenuDefinition = null;

            foreach (var contextMenu in contextMenuList)
            {
                if (contextMenu.MenuType == itemNode.NodeType)
                {
                    contextMenuDefinition = contextMenu;
                    break;
                }
            }
            return contextMenuDefinition;
        }

        /// <summary>
        /// Create the context menu for the node in question
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="contextMenuDefinition"></param>
        /// <param name="pt"></param>
        /// <param name="itemNode"></param>
        /// <param name="disableAutoClose"></param>
        /// <remarks>
        /// This method is triggered from ShowContextMenu event and is dynamic based on context menu
        /// items that are defined by the toolbar
        /// </remarks>
        private void CreateItemNodeContextMenu(
            object sender,
            CmsExplorerBarXmlContextMenu contextMenuDefinition,
            Point pt,
            CmsExplorerBarXmlItemNode itemNode,
            bool disableAutoClose)
        {
            if (contextMenuDefinition == null || contextMenuDefinition.MenuItems.Count == 0)
                return;
            // record the active pane

            activeSectionPane = sender as CmsExplorerBarSectionPane;
            ContextMenuStrip dynamicContextMenuStrip = MakeMenuStrip(contextMenuDefinition, itemNode, disableAutoClose);

            var ptOffset = activeSectionPane.Location;
            ptOffset.X += pt.X;
            ptOffset.Y += pt.Y;
            ptOffset.Y += titleBar.Height;

            // finally show the menu we just built
            if (dynamicContextMenuStrip != null)
                dynamicContextMenuStrip.Show(this, ptOffset);
        }

        /// <summary>
        /// Make a ContextMenuStrip to display
        /// </summary>
        /// <param name="contextMenuDefinition"></param>
        /// <param name="itemNode"></param>
        /// <param name="disableAutoClose"></param>
        /// <returns></returns>
        private ContextMenuStrip MakeMenuStrip(
            CmsExplorerBarXmlContextMenu contextMenuDefinition,
            CmsExplorerBarXmlItemNode itemNode,
            bool disableAutoClose)
        {
            ContextMenuStrip dynamicContextMenuStrip = null;
            ContextMenuStrip tmpMenuStrip = null;
            try
            {
                tmpMenuStrip = new ContextMenuStrip();
                tmpMenuStrip.Closed += new ToolStripDropDownClosedEventHandler(dynamicContextMenuStrip_Closed);
                if (disableAutoClose)
                {
                    tmpMenuStrip.Opening += new CancelEventHandler(dynamicContextMenuStrip_Opening);
                    tmpMenuStrip.MouseLeave += new EventHandler(dynamicContextMenuStrip_MouseLeave);
                }

                foreach (var menuItem in contextMenuDefinition.MenuItems)
                {
                    var item = MakeToolStripItem(menuItem, itemNode);
                    if (item != null)
                        tmpMenuStrip.Items.Add(item);
                }
                dynamicContextMenuStrip = tmpMenuStrip;
                tmpMenuStrip = null;
            }
            finally
            {
                tmpMenuStrip?.Dispose();
            }
            return dynamicContextMenuStrip;
        }

        /// <summary>
        /// make a tool strip menu item
        /// </summary>
        /// <param name="menuItem">Menu Item to make</param>
        /// <param name="itemNode">Item node the user clicked on</param>
        /// <returns>a tool strip item</returns>
        private ToolStripItem MakeToolStripItem(
            CmsExplorerBarXmlMenuItem menuItem,
            CmsExplorerBarXmlItemNode itemNode)
        {
            ToolStripItem result = null;
            ToolStripMenuItem tmpMi = null;
            try
            {
                if (menuItem.Caption != "-")
                {
                    tmpMi = new ToolStripMenuItem();
                    if (menuItem.Caption.Contains("<%REPLACEMENTTEXT%>"))
                    {
                        var replacementText = itemNode.Caption;
                        var correctedString = menuItem.Caption.Replace("<%REPLACEMENTTEXT%>", replacementText);
                        tmpMi.Text = correctedString;
                    }
                    else
                        tmpMi.Text = menuItem.Caption;

                    var tagValue = string.Empty;
                    if (itemNode.NodeType == NodeType.Group)
                    {
                        tagValue = string.Format(CultureInfo.InvariantCulture, "{0}!@!REFRESH!@!{1}!@!{2}",
                            itemNode.NodeId.ToString(),
                            itemNode.DataType.ToString(),
                            Convert.ToString(itemNode.InternalSysData, CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        // this information get's parsed out when we create an event argument
                        // that will be fired up through the InternalCommand event. Notice that we
                        // use the !@! symbol as a separator - unlikely someone will use this in
                        // a menu.
                        // Parsing happens on creation of ExplorerBarCommandEventArgs when user clicks
                        // on the context menu from the explorer bar
                        // begbert 10-18-2010 : Added KeyFields
                        tagValue = string.Format(CultureInfo.InvariantCulture, "{0}!@!{1}!@!{2}!@!{3}!@!{4}",
                            itemNode.NodeId.ToString(),
                            Convert.ToString(menuItem.CommandId, CultureInfo.InvariantCulture),
                            Convert.ToString(itemNode.DataType, CultureInfo.InvariantCulture),
                            Convert.ToString(itemNode.InternalSysData, CultureInfo.InvariantCulture),
                            Convert.ToString(itemNode.KeyFields, CultureInfo.InvariantCulture)
                            );
                    }
                    tmpMi.Tag = tagValue;

                    // make the default menu selection bold - this is what will run when the user
                    // double-clicks on the item.
                    if (menuItem.DefaultMenuItem)
                        tmpMi.Font = new Font(Constants.DEFAULT_FONT_NAME, 8.25f, FontStyle.Bold);
                    else
                        tmpMi.Font = new Font(Constants.DEFAULT_FONT_NAME, 8.25f, FontStyle.Regular);

                    tmpMi.Click += new EventHandler(mi_Click);
                    result = tmpMi;
                    tmpMi = null;
                }
                else
                {
                    result = MakeToolStripSeparator();
                }
            }
            finally
            {
                tmpMi?.Dispose();
            }
            return result;
        }

        /// <summary>
        /// Make a Tool Strip Item that is a separator
        /// </summary>
        /// <returns></returns>
        private ToolStripItem MakeToolStripSeparator()
        {
            ToolStripItem result = null;
            ToolStripSeparator sep = null;
            try
            {
                sep = new ToolStripSeparator();
                result = sep;
                sep = null;
            }
            finally
            {
                sep?.Dispose();
            }
            return result;
        }

        #endregion

        #endregion

        #region Hosted Control Events ============================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_FeatureUnavailable(
            object sender,
            ExplorerBarGenericEventArgs e)
        {
            OnFeatureUnavailable(e);

        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_NoAccessRights(
            object sender,
            ExplorerBarGenericEventArgs e)
        {
            OnNoAccessRights(e);
        }

        /// <summary>
        /// Called when the user request data from a node, event originates at the pane level
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_RequestServerData(
            object sender,
            ServerDataEventArgs e)
        {
            // pay it forward
            OnRequestServerData(e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_RequestLookup(
            object sender,
            LookupEventArgs e)
        {
            // pay it forward
            OnRequestLookup(e);
        }

        /// <summary>
        /// External Shell command raised from object
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ExternalShellCommand(
            object sender,
            NavigationExternalShellEventArgs e)
        {
            OnExternalShellCommand(e);
        }

        /// <summary>
        /// Event that comes from a control hosted in a section pane that tells us what item
        /// the user is currently on.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_CurrentFocusedItemChanged(
            object sender,
            ExplorerBarFocusedItemChangedEventArgs e)
        {
            OnCurrentFocusedItemChanged(e);
        }

        /// <summary>
        /// User wants to execute a report from one of the nodes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ReportCommand(
            object sender,
            ReportCommandEventArgs e)
        {
            OnReportCommand(e);
        }

        /// <summary>
        /// User wants to preview a report
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ReportPreview(
            object sender,
            ReportCommandEventArgs e)
        {
            OnReportPreview(e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_NavigationMapShow(
            object sender,
            CmsGenericNavigateToMapEventArgs e)
        {
            OnNavigationToMap(e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_InternalCommand(
            object sender,
            ExplorerBarCommandEventArgs e)
        {
            OnInternalCommand(e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_NavigateToHelpTopic(
            object sender,
            HelplinkCommandEventArgs e)
        {
            OnNavigateToHelpTopic(e);
        }

        /// <summary>
        /// Difference between this and the show default controls is that this event could trigger
        /// the map to change, default controls does not.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ShowDefaultView(
            object sender,
            EventArgs e)
        {
            OnShowDefaultView();
        }

        /// <summary>
        /// Shows the default controls on the office host control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ShowDefaultControls(
            object sender,
            EventArgs e)
        {
            OnShowDefaultControls();
        }

        /// <summary>
        /// Show the context menu for whatever item is required
        /// </summary>
        /// <remarks>
        /// Unlike other events from the host->pane->(event string) this one
        /// stops within this control and is not bubbled up to the hosting container
        /// - there is no ShowContextMenu event on this control.
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ShowContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e)
        {
            if (e == null || contextMenuList.Count == 0)
                return;

            // this get's the context menu that matches the node that we are processing
            var contextMenuDefinition = GetCmsEBXMLContextMenu(e.ItemNode);

            // create the context menu for the node in question if we found something
            // that matches the node type
            if (contextMenuDefinition != null)
                CreateItemNodeContextMenu(sender, contextMenuDefinition, e.Point, e.ItemNode, e.DisableAutoClose);
        }

        /// <summary>
        /// Execute the default context menu for whatever item is specified.
        /// </summary>
        /// <remarks>
        /// Unlike other events from the host->pane->(event string) this one
        /// stops within this control and is not bubbled up to the hosting container
        /// - there is no ShowContextMenu event on this control.
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void sectionHost_ExecuteDefaultContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e)
        {
            if (e == null || contextMenuList.Count == 0)
                return;
            var contextMenuDefinition = GetCmsEBXMLContextMenu(e.ItemNode);

            // it's possible there may not be a menu for the item the user wants to see.
            if (contextMenuDefinition != null)
            {
                // there is a possibility there could only be one menu item - we can later go back
                // and code this so if there is one that is what gets executed.
                foreach (var xmlMenuItem in contextMenuDefinition.MenuItems)
                {
                    // as soon as we find the first item just process it.
                    if (xmlMenuItem.DefaultMenuItem)
                    {
                        // begbert 10-12-2010 : added KeyFields to aid Denali in identifying the code/batch
                        var tagValue = string.Format(CultureInfo.InvariantCulture,
                            "{0}!@!{1}!@!{2}!@!{3}!@!{4}", e.ItemNode.NodeId, xmlMenuItem.CommandId, e.ItemNode.DataType.ToString(), e.ItemNode.InternalSysData.ToString(), e.ItemNode.KeyFields.ToString());
                        // create an event handler for a command object
                        var cEA = new ExplorerBarCommandEventArgs(tagValue);
                        // raise the event
                        OnInternalCommand(cEA);
                        break;
                    }
                }
            }
        }

        #endregion

        #region Other Control Events =============================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void popupSqlWriter_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            //if (popupSqlPublisher.UIInterface == FilterUIInterface.EnhancedExplorerBar)
            {
                //this.UIFileName = popupSqlPublisher.UIFileName;
                //Settings.Description = popupSqlPublisher.Description;
            }
        }

        /// <summary>
        /// This loads the information from the server.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void popupSqlLoader_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            if (popupSqlPicker.SqlDataType == SqlDataType.UIDefinitions && popupSqlPicker.OKToPublish)
            {
                CmsSharedMethods.CreateSystemDirectories(string.Empty);
                var publishSupportingFiles = popupSqlPicker.PublishSupportingFiles;
                UIFileName = popupSqlPicker.FileName;
                Description = popupSqlPicker.Description;

                Reset();
                settings = CmsExplorerBarSettings.LoadFromFile(UIFileName, publishSupportingFiles, CompanyId, DUIMode);
                LoadSettings(settings);
                var navigationPath = Path.Combine(SystemSettings.DefaultPublishFromServerDirectory, UIFileName);

                // raise an event to the hosting control that we just loaded something from the server
                var navGEA =
                            new NavigationGenericEventArgs((int)FilterUIInterface.EnhancedExplorerBar, navigationPath)
                            {
                                Name = UIFileName,
                                Description = Settings.Description
                            };
                OnMapLoaded(navGEA);
                OnInternalInformationChanged();
            }
        }

        #endregion

        #region Default Context Menu Commands ====================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuForceControlRefresh_Click(
            object sender,
            EventArgs e)
        {
            titleBar_RefreshControl(this, EventArgs.Empty);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuShowFewer_Click(
            object sender,
            EventArgs e)
        {
            var refreshLayout = false;
            GetCurrentButtonState();

            if (currentButtonState.LastVisibleButton != null)
            {
                // user is moving the separator down so let's hide the last button
                HideButton(currentButtonState.LastVisibleButton, true);
                refreshLayout = true;
            }

            if (refreshLayout)
                DoLayout();
            GetCurrentButtonState();

        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mnuShowMore_Click(
            object sender,
            EventArgs e)
        {
            var refreshLayout = false;
            GetCurrentButtonState();

            if (currentButtonState.FirstVisibleButton != null)
            {
                if (ButtonsHidden())
                {
                    // user is moving the separator up so let's show the first invisible button
                    HideButton(currentButtonState.FirstInvisibleButton, false);
                    refreshLayout = true;
                }
            }
            else if (currentButtonState.FirstInvisibleButton != null)
            {
                HideButton(currentButtonState.FirstInvisibleButton, false);
                refreshLayout = true;

            }
            if (refreshLayout)
                DoLayout();

            GetCurrentButtonState();
        }

        #endregion

        #region Internal Class Data ==============================================

        private ExplorerBarCurrentButtonState currentButtonState;       // what is the current button state - specifically what
        // button is currently first and last visible buttons and
        // the first invisible button; used in moving button information
        // to the controls context menu control

        private bool compressed;                                        // is the control currently compressed
        private bool showProgressCircle;                                // show the progress circle

        private int currentWidth = 0;                                   // used for calculating width of control when compressed or expanded
        private InternalControlLayout internalControlLayout;            // internal control layout for positioning of internal controls
        private CmsExplorerBarSettings settings;                        // settings object to determine what is to be included
        private bool initializing;                                      // is the control initializing

        // load circle variables - these are necessary to show the status of a pending load event
        private CmsProgressCircle lc;                                   // loading circle
        private StringFormat lcSF;                                      // string format for loading information
        private string lcCaption;                                       // caption for loading information
        private Font lcFont;                                            // font for loading

        private CmsTitleBar titleBar;                                   // title bar
        private CmsPopup ppvNodeSlide;                                  // popup to graphicsHandle display when explorer bar is compressed
        private CmsNavigationPane navigationPane;                       // navigation pane
        private CmsExplorerBarSectionPane activeSectionPane;            // active section host - used to process refresh event on a single node
        // in a tree control.

        private CmsExplorerBarSectionHost activeHost;                   // active host control based on button clicked, this will
        // placed into the ppvNodeSlide

        private PopupEmptyHost peh;                                     // section host for popup
        private ContextMenuStrip contextMenuStrip;                      // context menu to display when user clicks on button

        // each button creates a section host that matches
        private List<CmsExplorerBarButton> buttons;                     // list of buttons used by the control
        private List<CmsExplorerBarSectionHost> hosts;                  // list of hosts that match buttons
        private Collection<CmsExplorerBarXmlContextMenu> contextMenuList;// context menu list
        private CmsExplorerBarButton navButton;                         // navigation button
        private CmsExplorerBarButton sepButton;                         // separator button

        // allow the user to select a file from the server
        private PopupSqlPicker popupSqlPicker;                          // popup picker
        private CmsPopup popupSqlLoader;                                // Image picker

        private Color color1;                                           // color1 for work area of the control
        private Color color2;

        private Color buttonColor1;                                     // if user opts to override the button color
        private Color buttonColor2;                                     // if user opts to override the button color

        private LinearGradientMode lgMode;
        private bool fakeCompanyServerData;                              // do we create false records

        #endregion
    }
}

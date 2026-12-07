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

// Ignore Spelling: ret lgb

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Serialization;
using CMGraphics;
using CmsDenaliCommon;
using CmsDenaliUIControls.Events;
using CmsDenaliUIControls.Popups;
using CmsDenaliUIControls.Publishing;
using CmsDenaliUIControls.Settings;

namespace CmsDenaliUIControls
{
    /// <summary>
    /// CMS Office Host Control
    /// </summary>
    public partial class CmsOfficeHost
        : UserControl
    {
        #region Bubble-Up Events =================================================

        /// <summary>
        /// event to graphicsHandle message to environment what now has focus
        /// </summary>
        public event EventHandler<ExplorerBarFocusedItemChangedEventArgs> CurrentFocusedItemChanged;

        /// <summary>
        /// process an internal command
        /// </summary>
        public event EventHandler<ExplorerBarCommandEventArgs> InternalCommand;

        /// <summary>
        /// Occurs when navigator process map internal command.
        /// </summary>
        public event EventHandler<InterfaceMapCommandEventArgs> NavigatorProcessMapInternalCommand;

        /// <summary>
        /// Occurs when map loaded.
        /// </summary>
        public event EventHandler<NavigationGenericEventArgs> MapLoaded;

        /// <summary>
        /// navigate to whatever help topic is specified
        /// </summary>
        public event EventHandler<HelplinkCommandEventArgs> NavigateToHelpTopic;

        // shared event between the process interface map control and the explorer bar
        /// <summary>
        /// execute the report
        /// </summary>
        public event EventHandler<ReportCommandEventArgs> ReportCommand;

        // fires off a request to request batches from the system
        /// <summary>
        /// user is requesting data from server
        /// </summary>
        public event EventHandler<ServerDataEventArgs> RequestServerData;

        /// <summary>
        /// user is requesting to see a lookup for a specific data type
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

        #region CTOR =============================================================

        /// <summary>
        /// Constructor for the office host
        /// </summary>
        public CmsOfficeHost()
        {
            InitializeComponent();

            SecondaryColor1 = Color.DarkKhaki;
            SecondaryColor2 = Color.WhiteSmoke;
            SecondaryLGMode = LinearGradientMode.ForwardDiagonal;
            SecondarySigmaBell = 0.45f;
            InitializeSettings();
        }

        /// <summary>
        /// Initialize various control settings
        /// </summary>
        private void InitializeSettings()
        {
            Settings = new CmsOfficeHostSettings();

            // initialize the page navigation stack.
            pageNavigationStack = new Collection<string>();
        }

        /// <summary>
        /// Only initialize the popups one time
        /// </summary>
        private void InitializeSqlPicker()
        {
            // popup interface picker to allow the user to assign an Image to the node
            popupSqlPicker = new PopupSqlPicker
            {
                SqlDataType = SqlDataType.UIDefinitions,
                Size = new Size(570, 525),
                FilteredUIInterface = FilterUIInterface.ProcessMapInterface
            };

            popupSqlLoader = new CmsPopup(popupSqlPicker)
            {
                Resizable = true,
                AutoClose = false
            };
            popupSqlLoader.Closed += new ToolStripDropDownClosedEventHandler(popupSqlLoader_Closed);
        }

        /// <summary>
        /// Initializes the SQL publisher.
        /// </summary>
        private void InitializeSqlPublisher()
        {
            // allow the user to save their UI definition to the SQL server
            popupSqlPublisher = new PopupSqlPublisher
            {
                UIInterface = FilterUIInterface.ProcessMapInterface
            };
            popupSqlWriter = new CmsPopup(popupSqlPublisher)
            {
                AutoClose = true,
                Resizable = true
            };
            popupSqlWriter.Closed += new ToolStripDropDownClosedEventHandler(popupSqlWriter_Closed);
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// Gets or sets the data path.
        /// </summary>
        /// <value>
        /// The data path.
        /// </value>
        public string DataPath { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Current company interface is currently running in - six character code
        /// that must match what is on file for Denali - if objects are not found
        /// specific to the company system will automatically default to default
        /// company code from file - @@@@@@
        /// </summary>
        /// <value>
        /// The company ID.
        /// </value>
        [Browsable(false)]
        public string CompanyID
        {
            get => companyID;
            set
            {
                companyID = value;
                ReportPreview.CompanyId = companyID;
                ReportDescription.CompanyId = companyID;

                ExplorerBar.CompanyId = companyID;
                ProcessMapInterface.CompanyId = companyID;
            }
        }

        /// <summary>
        /// Allow the controls to fake data. Necessary for testing when data is
        /// not connected to server.
        /// </summary>
        /// <value>
        ///   <c>true</c> if fake company server data; otherwise, <c>false</c>.
        /// </value>
        [Browsable(false)]
        public bool FakeCompanyServerData
        {
            get => fakeCompanyServerData;
            set
            {
                fakeCompanyServerData = value;
                ExplorerBar.FakeCompanyServerData = value;
            }
        }

        /// <summary>
        /// Disable the Synchronization on each call of SecuritySettings,
        /// IsSupervisor, IsMLIActivate, etc. Be sure to call ResumeSecurityUpdate()
        /// to complete the security update after multiple properties have been
        /// passed
        /// </summary>
        /// <seealso cref="ResumeSecurityUpdate()" />
        public void SuspendSecurityUpdate()
        {
            // it's already off, so just exit
            if (_suspendSecurityUpdate) return;

            _suspendSecurityUpdate = true;
        }

        /// <summary>
        /// Enables the call for each of the security and Is Methods on the
        /// control. This call will force a synchronization of the security
        /// settings with in the office host.
        /// </summary>
        /// <seealso cref="SuspendSecurityUpdate" />
        public void ResumeSecurityUpdate()
        {
            try
            {
                // set the update to false, so we can reset later, or if the user just wants to update one
                // property without forcing a Suspend/Resume method
                _suspendSecurityUpdate = false;
                SynchronizeSecuritySettingsWithCurrentSettings();
            }
            catch (ArgumentException ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Security settings for the application.
        /// </summary>
        /// <value>
        /// The security settings.
        /// </value>
        /// <remarks>
        /// Entry point to other controls we need to set this here to get the
        /// values up to the other
        /// controls
        /// </remarks>
        [XmlIgnore()]
        [Browsable(false)]
        public string SecuritySettings
        {
            get => ModuleSettings.Instance.SecuritySettings;
            set
            {
                ModuleSettings.Instance.SecuritySettings = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Is the currently logged in user a Supervisor?
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is supervisor; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// this bool is set to true if the user is a supervisor because
        /// the Security settings in the XML are not consistently made
        /// for a supervisor and so depending on them to turn on or off
        /// stuff is a problem.
        /// </remarks>
        [XmlIgnore()]
        [Browsable(false)]
        public bool IsSupervisor
        {
            private get => ModuleSettings.Instance.IsSupervisor;
            set
            {
                ModuleSettings.Instance.IsSupervisor = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Is Multi-Location Inventory activated for the user
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mli activated; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// DG.11.08.2010 - #1-35051
        /// set when the system loads up information in the mainline application
        /// to tell the control if MLI components should be displayed to the user
        /// </remarks>
        [Browsable(false)]
        public bool IsMLIActivated
        {
            private get => ModuleSettings.Instance.IsMLIActivated;
            set
            {
                ModuleSettings.Instance.IsMLIActivated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Is Specialty Shop activated for the user
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is ss activated; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// DG.11.08.2010 - #1-35051
        /// set when the system loads up information in the mainline application
        /// to tell the control if SS components should be displayed to the user
        /// </remarks>
        [Browsable(false)]
        public bool IsSSActivated
        {
            private get => ModuleSettings.Instance.IsSSActivated;
            set
            {
                ModuleSettings.Instance.IsSSActivated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is interface
        /// codes activated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is interface codes activated;
        ///   otherwise, <c>false</c>.
        /// </value>
        public bool IsInterfaceCodesActivated
        {
            private get => ModuleSettings.Instance.IsInterfaceCodesActivated;
            set
            {
                ModuleSettings.Instance.IsInterfaceCodesActivated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Has the user activate gift cards in the module
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is gift cards activated;
        ///   otherwise, <c>false</c>.
        /// </value>
        public bool IsGiftCardsActivated
        {
            private get => ModuleSettings.Instance.IsGiftCardsActivated;
            set
            {
                ModuleSettings.Instance.IsGiftCardsActivated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Has the user activated Layaway
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is layaway activated;
        ///   otherwise, <c>false</c>.
        /// </value>
        public bool IsLayawayActivated
        {
            private get => ModuleSettings.Instance.IsLayawayActivated;
            set
            {

                ModuleSettings.Instance.IsLayawayActivated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether yodlee usable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if yodlee usable; otherwise, <c>false</c>.
        /// </value>
        public bool YodleeUsable
        {
            private get => ModuleSettings.Instance.YodleeUsable;
            set
            {
                ModuleSettings.Instance.YodleeUsable = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether arc bill usable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if arc bill usable; otherwise, <c>false</c>.
        /// </value>
        public bool ArcBillUsable
        {
            private get => ModuleSettings.Instance.ArcBillUsable;
            set
            {

                ModuleSettings.Instance.ArcBillUsable = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Has user integrated with Accounts Payable
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is AP integrated;
        ///   otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// JEPK 8/17/15 PBI 27400 Add Security To Job Cost
        /// </remarks>
        public bool IsAPIntegrated
        {
            private get => ModuleSettings.Instance.IsAPIntegrated;
            set
            {
                ModuleSettings.Instance.IsAPIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is AR integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is AR integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsARIntegrated
        {
            private get => ModuleSettings.Instance.IsARIntegrated;
            set
            {
                ModuleSettings.Instance.IsARIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is BR integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is BR integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsBRIntegrated
        {
            private get => ModuleSettings.Instance.IsBRIntegrated;
            set
            {
                ModuleSettings.Instance.IsBRIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is GL integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is GL integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsGLIntegrated
        {
            private get => ModuleSettings.Instance.IsGLIntegrated;
            set
            {
                ModuleSettings.Instance.IsGLIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Has the user integrated with Inventory
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is IN integrated; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// JEPK 8/17/15 PBI 27400 Add Security To Job Cost
        /// </remarks>
        public bool IsINIntegrated
        {
            private get => ModuleSettings.Instance.IsINIntegrated;
            set
            {
                ModuleSettings.Instance.IsINIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is JC integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is JC integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsJCIntegrated
        {
            private get => ModuleSettings.Instance.IsJCIntegrated;
            set
            {
                ModuleSettings.Instance.IsJCIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is OE integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is OE integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsOEIntegrated
        {
            private get => ModuleSettings.Instance.IsOEIntegrated;
            set
            {
                ModuleSettings.Instance.IsOEIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Has the user integrated with Purchase order
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is PO integrated; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// JEPK 8/17/15 PBI 27400 Add Security To Job Cost
        /// </remarks>
        public bool IsPOIntegrated
        {
            private get => ModuleSettings.Instance.IsPOIntegrated;
            set
            {
                ModuleSettings.Instance.IsPOIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is PR integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is PR integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsPRIntegrated
        {
            private get => ModuleSettings.Instance.IsPRIntegrated;
            set
            {
                ModuleSettings.Instance.IsPRIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is PS integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is PS integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsPSIntegrated
        {
            private get => ModuleSettings.Instance.IsPSIntegrated;
            set
            {
                ModuleSettings.Instance.IsPSIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Sets a value indicating whether this instance is SA integrated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is SA integrated; otherwise, <c>false</c>.
        /// </value>
        public bool IsSAIntegrated
        {
            private get => ModuleSettings.Instance.IsSAIntegrated;
            set
            {
                ModuleSettings.Instance.IsSAIntegrated = value;
                if (!_suspendSecurityUpdate)
                    SynchronizeSecuritySettingsWithCurrentSettings();
            }
        }

        /// <summary>
        /// Ignore the Gradient Setting in the XML and just show the Color 1 color.
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ignore gradient setting]; otherwise, <c>false</c>.
        /// </value>
        public bool IgnoreGradientSetting
        {
            get => _IgnoreGradientSetting;
            set
            {
                _IgnoreGradientSetting = value;
                if (cmsModuleIntegration != null)
                    ModuleIntegrationControl.IgnoreGradientSetting = _IgnoreGradientSetting;
                if (cmsProcessMapInterface != null)
                    ProcessMapInterface.IgnoreGradientSetting = _IgnoreGradientSetting;
            }
        }

        /// <summary>
        /// XML string that contains a breakdown of modules that are integrated.
        /// </summary>
        /// <value>
        /// The module integration.
        /// </value>
        [Browsable(false)]
        public string ModuleIntegration
        {
            private get => xmlModuleIntegration;
            set
            {
                xmlModuleIntegration = value;
                ModuleIntegrationControl.ModuleIntegration = value;
            }
        }

        #region ModuleIntegeration Properties ====================================

        /// <summary>
        /// Gets or sets the size of the module integration canvas.
        /// </summary>
        /// <value>
        /// The size of the module integration canvas.
        /// </value>
        [Category("Module Integration")]
        [DefaultValue(typeof(Size), "855, 150")]
        public Size ModuleIntegrationCanvasSize
        {
            get => ModuleIntegrationControl.AutoScrollMinSize;
            set
            {
                if (ModuleIntegrationControl.AutoScrollMinSize != value)
                {
                    ModuleIntegrationControl.AutoScrollMinSize = value;
                    ModuleIntegrationControl.Refresh();
                }
            }
        }

        #region Gradient Values ==================================================

        /// <summary>
        /// Gets or sets the module integration color1.
        /// </summary>
        /// <value>
        /// The module integration color1.
        /// </value>
        [Category("Module Integration")]
        [Description("Background color 1 or solid background if no gradient is specified.")]
        [DefaultValue(typeof(Color), "DarkKhaki")]
        public Color ModuleIntegrationColor1
        {
            get => ModuleIntegrationControl.Color1;
            set => ModuleIntegrationControl.Color1 = value;
        }

        /// <summary>
        /// Gets or sets the module integration color2.
        /// </summary>
        /// <value>
        /// The module integration color2.
        /// </value>
        [Category("Module Integration")]
        [Description("Background color 2 of gradient, if BackgroundUseGradient is false, this settingsValue will be ignored.")]
        [DefaultValue(typeof(Color), "WhiteSmoke")]
        public Color ModuleIntegrationColor2
        {
            get => ModuleIntegrationControl.Color2;
            set => ModuleIntegrationControl.Color2 = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether [module integration use gradient].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [module integration use gradient]; otherwise, <c>false</c>.
        /// </value>
        [Category("Module Integration")]
        [Description("Use a gradient color pattern for the background, if this is false BackgroundColor1 will be used.")]
        [DefaultValue(true)]
        public bool ModuleIntegrationUseGradient
        {
            get => ModuleIntegrationControl.UseGradient;
            set => ModuleIntegrationControl.UseGradient = value;
        }

        /// <summary>
        /// Gets or sets the module integration gradient lg mode.
        /// </summary>
        /// <value>
        /// The module integration gradient lg mode.
        /// </value>
        [Category("Module Integration")]
        [Description("LinearGradientMode pattern to use if gradient is specified for background")]
        [DefaultValue(LinearGradientMode.ForwardDiagonal)]
        public LinearGradientMode ModuleIntegrationGradientLGMode
        {
            get => ModuleIntegrationControl.GradientLGMode;
            set => ModuleIntegrationControl.GradientLGMode = value;
        }

        /// <summary>
        /// Gets or sets the module integration sigma bell.
        /// </summary>
        /// <value>
        /// The module integration sigma bell.
        /// </value>
        [Category("Module Integration")]
        [Description("Highlight position settingsValue for gradient pattern when use gradient for background is true.")]
        [DefaultValue(typeof(float), "0.45")]
        public float ModuleIntegrationSigmaBell
        {
            get => ModuleIntegrationControl.SigmaBell;
            set => ModuleIntegrationControl.SigmaBell = value;
        }

        /// <summary>
        /// Gets or sets the module integration opacity.
        /// </summary>
        /// <value>
        /// The module integration opacity.
        /// </value>
        [Category("Module Integration")]
        [Description("Opacity level of highlight - range 0 to 255")]
        [DefaultValue(255)]
        public int ModuleIntegrationOpacity
        {
            get => ModuleIntegrationControl.Opacity;
            set => ModuleIntegrationControl.Opacity = value;
        }

        #endregion

        #region Watermark Values =================================================

        /// <summary>
        /// Module Integration pane's Watermark Image Layout
        /// </summary>
        /// <value>
        /// The module integration watermark image layout.
        /// </value>
        [Category("Module Integration")]
        [DefaultValue(CmsImageLayout.Center)]
        public CmsImageLayout ModuleIntegrationWatermarkImageLayout
        {
            get => ModuleIntegrationControl.WatermarkImageLayout;
            set => ModuleIntegrationControl.WatermarkImageLayout = value;
        }

        /// <summary>
        /// Module Integration pane's Use Default Image as Watermark
        /// </summary>
        /// <value>
        ///   <c>true</c> if [module integration use default image as watermark]; otherwise, <c>false</c>.
        /// </value>
        [Category("Module Integration")]
        [Description("If value is set to true, image will be Resources\\deanli5405Black.png")]
        [DefaultValue(true)]
        public bool ModuleIntegrationUseDefaultImageAsWatermark
        {
            get => ModuleIntegrationControl.UseDefaultImageAsWatermark;
            set => ModuleIntegrationControl.UseDefaultImageAsWatermark = value;
        }

        /// <summary>
        /// Module Integration pane's Use Watermark flag
        /// </summary>
        /// <value>
        ///   <c>true</c> if module integration use watermark; otherwise, <c>false</c>.
        /// </value>
        [Category("Module Integration")]
        [DefaultValue(true)]
        public bool ModuleIntegrationUseWatermark
        {
            get => ModuleIntegrationControl.UseWatermark;
            set => ModuleIntegrationControl.UseWatermark = value;
        }

        /// <summary>
        /// Module Integration pane's Watermark Image Opacity Setting
        /// </summary>
        /// <value>
        /// The module integration watermark image opacity.
        /// </value>
        [Category("Module Integration")]
        [Description("Image opacity for the watermark, 0-1")]
        [DefaultValue(typeof(float), "0.05")]
        public float ModuleIntegrationWatermarkImageOpacity
        {
            get => ModuleIntegrationControl.WatermarkImageOpacity;
            set => ModuleIntegrationControl.WatermarkImageOpacity = value;
        }

        /// <summary>
        /// Filename of the Module Integration Watermark Image File
        /// </summary>
        /// <value>
        /// The module integration watermark image file.
        /// </value>
        [Category("Module Integration")]
        [DefaultValue("")]
        public string ModuleIntegrationWatermarkImageFile
        {
            get => ModuleIntegrationControl.WatermarkImageFile;
            set => ModuleIntegrationControl.WatermarkImageFile = value;
        }

        /// <summary>
        /// Keep the watermark in the module integration screen proportional
        /// </summary>
        /// <value>
        ///   <c>true</c> if module integration keep watermark proportional; otherwise, <c>false</c>.
        /// </value>
        [Category("Module Integration")]
        [Description("Keep the watermark in the module integration screen proportional.")]
        [DefaultValue(true)]
        public bool ModuleIntegrationKeepWatermarkProportional
        {
            get => ModuleIntegrationControl.KeepWatermarkProportional;
            set => ModuleIntegrationControl.KeepWatermarkProportional = value;
        }

        #endregion

        #endregion

        #region TitleBar Properties ==============================================

        /// <summary>
        /// Allow a refresh button to appear on the title bar
        /// </summary>
        /// <value>
        ///   <c>true</c> if title bar allow refresh data; otherwise, <c>false</c>.
        /// </value>
        [Category("Title Bar")]
        public bool TitleBarAllowRefreshData
        {
            get => cmsTitleBar1.AllowRefreshData;
            set => cmsTitleBar1.AllowRefreshData = value;
        }

        /// <summary>
        /// Caption for the title bar
        /// </summary>
        /// <value>
        /// The title bar caption.
        /// </value>
        [Category("Title Bar")]
        public string TitleBarCaption
        {
            get => cmsTitleBar1.Caption;
            set => cmsTitleBar1.Caption = value;
        }

        /// <summary>
        /// Gets or sets the title bar color1.
        /// </summary>
        /// <value>
        /// The title bar color1.
        /// </value>
        [Category("Title Bar")]
        public Color TitleBarColor1
        {
            get => cmsTitleBar1.Color1;
            set => cmsTitleBar1.Color1 = value;
        }

        /// <summary>
        /// Gets or sets the title bar color2.
        /// </summary>
        /// <value>
        /// The title bar color2.
        /// </value>
        [Category("Title Bar")]
        public Color TitleBarColor2
        {
            get => cmsTitleBar1.Color2;
            set => cmsTitleBar1.Color2 = value;
        }

        /// <summary>
        /// Gets or sets the color of the title bar caption.
        /// </summary>
        /// <value>
        /// The color of the title bar caption.
        /// </value>
        [Category("Title Bar")]
        public Color TitleBarCaptionColor
        {
            get => cmsTitleBar1.CaptionColor;
            set => cmsTitleBar1.CaptionColor = value;
        }

        /// <summary>
        /// Gets or sets the title bar caption font.
        /// </summary>
        /// <value>
        /// The title bar caption font.
        /// </value>
        [Category("Title Bar")]
        public Font TitleBarCaptionFont
        {
            get => cmsTitleBar1.Font;
            set => cmsTitleBar1.Font = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether title bar visible.
        /// </summary>
        /// <value>
        ///   <c>true</c> if title bar visible; otherwise, <c>false</c>.
        /// </value>
        [Category("Title Bar")]
        public bool TitleBarVisible
        {
            get => cmsTitleBar1.Visible;
            set => cmsTitleBar1.Visible = value;
        }

        /// <summary>
        /// Start/stop the Progress circle while loading.
        /// </summary>
        /// <value>
        ///   <c>true</c> if title bar activate load circle; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// Originally I would have liked to do simple properties here, but
        /// unfortunately we need to invalidate the control whenever a value
        /// is set. Hence we had to this the long way.
        /// </remarks>
        [Browsable(false)]
        public bool TitleBarActivateLC
        {
            get => cmsTitleBar1.ActivateLC;
            set => cmsTitleBar1.ActivateLC = value;
        }

        #endregion

        /// <summary>
        /// Process Map Interface file
        /// </summary>
        /// <value>
        /// The process map interface file.
        /// </value>
        [Category("Behavior")]
        [DefaultValue("")]
        public string ProcessMapInterfaceFile
        {
            get => ProcessMapInterface.DataPath;
            set
            {
                if (string.IsNullOrEmpty(value))
                    ProcessMapInterface.Reset();
                else
                    ProcessMapInterface.LoadControlFile(MapFileManagement.LocalOrNetworkedDrive, value);

                cmsPrimaryEB_ShowWorkflowControls(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Explorer Bar Interface file
        /// </summary>
        /// <value>
        /// The explorer bar interface file.
        /// </value>
        [Category("Behavior")]
        [DefaultValue("")]
        public string ExplorerBarInterfaceFile
        {
            get => ExplorerBar.DataPath;
            set
            {
                if (string.IsNullOrEmpty(value))
                    ExplorerBar.Reset();
                else
                {
                    var loaded = ExplorerBar.LoadSettings(value);
                    if (loaded)
                        ExplorerBar.DataPath = value;
                }

                cmsPrimaryEB_ShowWorkflowControls(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Set the width of the explorer bar width
        /// </summary>
        /// <value>
        /// The width of the explorer bar.
        /// </value>
        public int ExplorerBarWidth
        {
            get => pnlExplorerBar.Width;
            set => pnlExplorerBar.Width = value;
        }

        /// <summary>
        /// UI Interface file, contains two references
        /// </summary>
        /// <value>
        /// The UI interface file.
        /// </value>
        [Category("Behavior")]
        [DefaultValue("")]
        public string UIInterfaceFile
        {
            get => officeHostInterfaceFile;
            set
            {
                if (value != officeHostInterfaceFile)
                {
                    officeHostInterfaceFile = value;
                    settings.OfficeHostInterfaceFile = officeHostInterfaceFile;
                }
            }
        }

        /// <summary>
        /// When the home page loads, should we use the color scheme from the page
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use home color scheme]; otherwise, <c>false</c>.
        /// </value>
        [Category("Behavior")]
        [DefaultValue(true)]
        public bool UseHomeColorScheme
        {
            get => useHomeColorScheme;
            set
            {
                useHomeColorScheme = value;
                if (useHomeColorScheme)
                {
                    ModuleIntegrationControl.Color1 = ProcessMapInterface.Color1;
                    ModuleIntegrationControl.Color2 = ProcessMapInterface.Color2;
                    ModuleIntegrationControl.GradientLGMode = ProcessMapInterface.GradientLGMode;
                    ModuleIntegrationControl.Opacity = ProcessMapInterface.Opacity;
                    ModuleIntegrationControl.SigmaBell = ProcessMapInterface.SigmaBell;
                    ModuleIntegrationControl.UseGradient = ProcessMapInterface.UseGradient;
                }
            }
        }

        /// <summary>
        /// Get/Set the office control from a settings object
        /// </summary>
        /// <value>
        /// The settings.
        /// </value>
        [Browsable(false)]
        public CmsOfficeHostSettings Settings
        {
            get => settings;
            set
            {
                settings = value;
                if (settings != null)
                {
                    ProcessMapInterfaceFile = settings.ProcessMapInterfaceFile;
                    ExplorerBarInterfaceFile = settings.ExplorerBarInterfaceFile;

                    // gradient settings
                    ModuleIntegrationCanvasSize = Settings.CanvasSize;
                    ModuleIntegrationColor1 = Settings.Color1;
                    ModuleIntegrationColor2 = Settings.Color2;
                    ModuleIntegrationUseGradient = Settings.UseGradient;
                    ModuleIntegrationGradientLGMode = Settings.GradientLGMode;
                    ModuleIntegrationSigmaBell = Settings.SigmaBell;
                    ModuleIntegrationOpacity = Settings.Opacity;

                    // watermark settings
                    ModuleIntegrationWatermarkImageLayout = Settings.WatermarkImageLayout;
                    ModuleIntegrationUseDefaultImageAsWatermark = Settings.UseDefaultImageAsWatermark;
                    ModuleIntegrationUseWatermark = Settings.UseWatermark;
                    ModuleIntegrationWatermarkImageOpacity = Settings.WatermarkImageOpacity;
                    ModuleIntegrationWatermarkImageFile = Settings.WatermarkImageFile;

                    UseHomeColorScheme = Settings.UseHomeColorScheme;
                }
            }
        }

        /// <summary>
        /// The path to the default view of the office host (aka home)
        /// </summary>
        /// <value>
        /// The default view.
        /// </value>
        [Category("Behavior")]
        [DefaultValue("")]
        public string DefaultView { get; set; }

        /// <summary>
        /// Allow context menus on the on the process map interface control.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow context menu; otherwise, <c>false</c>.
        /// </value>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool AllowContextMenu
        {
            get => cmsProcessMapInterface.AllowContextMenu;
            set => cmsProcessMapInterface.AllowContextMenu = value;
        }

        /// <summary>
        /// Allow the user to change the mode at runtime.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow mode change at runtime; otherwise, <c>false</c>.
        /// </value>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool AllowModeChangeAtRuntime
        {
            get => cmsProcessMapInterface.AllowModeChangeAtRuntime;
            set => cmsProcessMapInterface.AllowModeChangeAtRuntime = value;
        }

        /// <summary>
        /// Map mode the control operates in - User or Designer
        /// </summary>
        /// <value>
        /// The map mode.
        /// </value>
        /// <remarks>
        /// Since the control is hosted in the CmsOfficeHost control in the primary
        /// use the map is going to be set to User mode - we don't want to give
        /// the user access to the design interface unless their is a property
        /// grid in place to edit various components.
        /// </remarks>
        [Category("Behavior")]
        [DefaultValue(MapMode.UserRuntime)]
        public MapMode MapMode
        {
            get => cmsProcessMapInterface.MapMode;
            set => cmsProcessMapInterface.MapMode = value;
        }

        /// <summary>
        /// Warn the user before an external command is executed that something is trying
        /// to access a program outside of the application.
        /// </summary>
        /// <value>
        ///   <c>true</c> if warn on external shell command; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// Both controls now raise events that are processed here for execution of shell commands.
        /// </remarks>
        [Category("Behavior")]
        [DefaultValue(true)]
        public bool WarnOnExternalShellCommand { get; set; }

        #endregion

        #region Extended Properties ==============================================

        /// <summary>
        /// Panel that contains the controls that make up the primary portion of the control
        /// </summary>
        /// <value>
        /// The primary panel.
        /// </value>
        private Panel PrimaryPanel
        {
            get
            {
                if (pnlPrimary == null)
                    CreatePrimaryPanel();
                return pnlPrimary;
            }
        }

        /// <summary>
        /// Panel that controls the wait control
        /// </summary>
        /// <value>
        /// The secondary panel.
        /// </value>
        private Panel SecondaryPanel
        {
            get
            {
                if (pnlSecondary == null)
                    CreateSecondaryPanel();
                return pnlSecondary;
            }
        }

        /// <summary>
        /// Gets the wait control.
        /// </summary>
        /// <value>
        /// The wait control.
        /// </value>
        private CMSWaitControl WaitControl
        {
            get
            {
                if (waitControl == null)
                {
                    waitControl = new CMSWaitControl
                    {
                        Dock = DockStyle.Fill,
                        WaitRotationSpeed = 80,
                        WaitColor = SystemColors.GradientActiveCaption,
                        WaitBackColor = Color.Transparent
                    };
                }
                return waitControl;
            }
        }

        /// <summary>
        /// Gets or sets the secondary color1.
        /// </summary>
        /// <value>
        /// The secondary color1.
        /// </value>
        private Color SecondaryColor1
        {
            get => _secondaryColor1;
            set
            {
                _secondaryColor1 = value;
                if (pnlSecondary != null)
                    pnlSecondary.Refresh();
            }
        }

        /// <summary>
        /// Gets or sets the secondary color2.
        /// </summary>
        /// <value>
        /// The secondary color2.
        /// </value>
        private Color SecondaryColor2
        {
            get => _secondaryColor2;
            set
            {
                _secondaryColor2 = value;
                if (pnlSecondary != null)
                    pnlSecondary.Refresh();
            }
        }

        /// <summary>
        /// Gets or sets the secondary lg mode.
        /// </summary>
        /// <value>
        /// The secondary lg mode.
        /// </value>
        private LinearGradientMode SecondaryLGMode
        {
            get => _secondaryLGMode;
            set
            {
                _secondaryLGMode = value;
                if (pnlSecondary != null)
                    pnlSecondary.Refresh();
            }
        }

        /// <summary>
        /// Gets or sets the secondary sigma bell.
        /// </summary>
        /// <value>
        /// The secondary sigma bell.
        /// </value>
        private float SecondarySigmaBell
        {
            get => _secondarySigmaBell;
            set
            {
                _secondarySigmaBell = value;
                if (pnlSecondary != null)
                    pnlSecondary.Refresh();
            }
        }

        /// <summary>
        /// Caption to display when the application loads
        /// </summary>
        /// <value>
        /// The wait caption.
        /// </value>
        public string WaitCaption
        {
            get => WaitControl.Caption;
            set => WaitControl.Caption = value;
        }

        /// <summary>
        /// Module name to use to build the wait message when the control is loading
        /// </summary>
        /// <value>
        /// The name of the module.
        /// </value>
        public string ModuleName
        {
            get => WaitControl.ModuleName;
            set => WaitControl.ModuleName = value;
        }

        #endregion

        #region Page Navigation Properties =======================================

        /// <summary>
        /// What page are we currently on
        /// </summary>
        /// <value>
        /// The current page key.
        /// </value>
        [Category("Navigation")]
        public string CurrentPageKey
        {
            get => currentPageKey;
            set
            {
                currentPageKey = value;
                var caption = ProcessMapInterface.Caption;

                TitleBarCaption = !string.IsNullOrEmpty(caption) ? caption : "Cougar Mountain Software - Denali";
                TitleBarCaptionColor = ProcessMapInterface.Settings.TitleBarProps.CaptionColor;
                TitleBarCaptionFont = ProcessMapInterface.Settings.TitleBarProps.Font;
                TitleBarColor1 = ProcessMapInterface.Settings.TitleBarProps.Color1;
                TitleBarColor2 = ProcessMapInterface.Settings.TitleBarProps.Color2;
                TitleBarVisible = ProcessMapInterface.Settings.TitleBarProps.DisplayTitleBar;
            }
        }

        /// <summary>
        /// How many pages in the navigation stack exists
        /// </summary>
        /// <value>
        /// The page navigation stack count.
        /// </value>
        [Category("Navigation")]
        public int PageNavigationStackCount
        {
            get => pageNavigationStack.Count;
        }

        /// <summary>
        /// Return the page navigation stack for page forward and page back
        /// </summary>
        /// <value>
        /// The page navigation stack.
        /// </value>
        [Category("Navigation")]
        public Collection<string> PageNavigationStack
        {
            get
            {
                pageNavigationStack = pageNavigationStack ?? new Collection<string>();
                return pageNavigationStack;
            }
        }

        /// <summary>
        /// Gets the page description stack.
        /// </summary>
        /// <value>
        /// The page description stack.
        /// </value>
        [Category("Navigation")]
        public Dictionary<string, string> PageDescriptionStack
        {
            get
            {
                pageDescriptionStack = pageDescriptionStack ?? new Dictionary<string, string>();
                return pageDescriptionStack;
            }
        }

        /// <summary>
        /// Returns current page index of where we are in the page stack
        /// </summary>
        /// <value>
        /// The index of the current page.
        /// </value>
        [Category("Navigation")]
        public int CurrentPageIndex
        {
            get => currentPageIndex;
        }

        /// <summary>
        /// Performs the logic if there is a previous page allowed, determines
        /// enabled property of pop up menu
        /// </summary>
        /// <value>
        ///   <c>true</c> if [previous page allowed]; otherwise, <c>false</c>.
        /// </value>
        [Browsable(false)]
        public bool PreviousPageAllowed
        {
            get
            {
                var retValue = false;
                if (PageCount > 1 && currentPageIndex != 0)
                    retValue = true;

                return retValue;
            }
        }

        /// <summary>
        /// Performs the logic if the next page is allowed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if forward page allowed; otherwise, <c>false</c>.
        /// </value>
        [Browsable(false)]
        public bool ForwardPageAllowed
        {
            get
            {
                var retValue = false;

                if (PageCount > 1 && currentPageIndex < PageCount)
                    retValue = true;

                return retValue;
            }
        }

        /// <summary>
        /// Is history information allowed
        /// </summary>
        /// <value>
        ///   <c>true</c> if history allowed; otherwise, <c>false</c>.
        /// </value>
        [Category("Navigation")]
        public bool HistoryAllowed =>
            PageCount > 1;

        /// <summary>
        /// Is navigation to the home page allowed
        /// </summary>
        /// <value>
        ///   <c>true</c> if [home allowed]; otherwise, <c>false</c>.
        /// </value>
        [Category("Navigation")]
        public bool HomeAllowed =>
            PageCount >= 1;

        /// <summary>
        /// Quick way to get the page count for the page navigation stack
        /// </summary>
        /// <value>
        /// The page count.
        /// </value>
        [Browsable(false)]
        public int PageCount =>
            pageNavigationStack.Count;

        #endregion

        #region Extended Methods =================================================

        /// <summary>
        /// Hide the title bar when we are switching between process maps on the control.
        /// </summary>
        /// <param name="show">if set to <c>true</c> [show].</param>
        public void HideTitleBar(
            bool show)
        {
            try
            {
                cmsTitleBar1.Visible = show;
                cmsTitleBar1.Refresh();

                Update();
                Refresh();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Shows the wait panel.
        /// </summary>
        /// <param name="show">if set to <c>true</c> [show].</param>
        public void ShowWaitPanel(
            bool show)
        {
            try
            {
                SecondaryPanel.Size = PrimaryPanel.Size;
                PrimaryPanel.Visible = !show;
                if (!show)
                    PrimaryPanel.Refresh();
                SecondaryPanel.Visible = show;
                if (show)
                    SecondaryPanel.Refresh();
                WaitControl.WaitActive = show;

                // Tell the controls to use or not use DoEvents.  Only do this is they are already made.
                ModuleSettings.Instance.UseDoEvents = WaitControl.WaitActive;
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Shows the primary panel.
        /// </summary>
        /// <param name="show">if set to <c>true</c> show the primary panel.</param>
        public void ShowPrimaryPanel(
            bool show)
        {
            try
            {
                PrimaryPanel.Size = SecondaryPanel.Size;
                SecondaryPanel.Visible = !show;
                if (!show)
                    SecondaryPanel.Refresh();
                PrimaryPanel.Visible = show;
                if (show)
                    PrimaryPanel.Refresh();

                WaitControl.WaitActive = !show;
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Creates the primary panel.
        /// </summary>
        private void CreatePrimaryPanel()
        {
            pnlPrimary = new Panel
            {
                Dock = DockStyle.Fill
            };
            pnlPrimary.Paint += new PaintEventHandler(pnlPrimary_Paint);

            pnlExplorerBar = new Panel
            {
                Dock = DockStyle.Left,
                BackColor = SystemColors.Control
            };

            pnlModuleInformation = new Panel
            {
                BackColor = SystemColors.Control,
                Dock = DockStyle.Bottom
            };

            pnlProcessMap = new Panel
            {
                BackColor = SystemColors.Control,
                Dock = DockStyle.Fill
            };

            cmsTitleBar1 = new CmsTitleBar
            {
                Caption = "Cougar Mountain Software Denali",
                Dock = DockStyle.Top,
                Font = new Font("Arial", 11.0f, FontStyle.Bold),
                CaptionColor = Color.White,
                Color1 = SystemColors.InactiveCaption,
                Color2 = SystemColors.ActiveCaption,
                MinHeight = 28
            };

            splitterVertical = new Splitter
            {
                Dock = DockStyle.Left,
                Cursor = Cursors.VSplit,
                BackColor = SystemColors.ControlDarkDark,
                MinSize = Constants.EBCOLLAPSEDWIDTH + 3
            };

            splitterHorizontal = new Splitter
            {
                Dock = DockStyle.Bottom,
                BackColor = SystemColors.ControlDarkDark,
                Cursor = Cursors.HSplit
            };

            // finally now that the controls are created, let's add the controls to the primary panel
            // these will later get populated with process maps, explorer bar, module information, report preview and report description
            pnlPrimary.Controls.Add(pnlProcessMap);
            pnlPrimary.Controls.Add(cmsTitleBar1);
            pnlPrimary.Controls.Add(splitterHorizontal);
            pnlPrimary.Controls.Add(pnlModuleInformation);
            pnlPrimary.Controls.Add(splitterVertical);
            pnlPrimary.Controls.Add(pnlExplorerBar);

            pnlPrimary.BackColor = Color.Transparent;
            //pnlPrimary.Visible = false;
            Controls.Add(pnlPrimary);
        }

        /// <summary>
        /// Handles the Paint event of the pnlPrimary control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PaintEventArgs" /> instance containing the event data.</param>
        private void pnlPrimary_Paint(
            object sender,
            PaintEventArgs e) =>
            // create a consistent look between the various panels
            CMSharedMethods.RenderBorder(e.Graphics, ClientRectangle, SecondaryColor1);

        /// <summary>
        /// Creates the secondary panel.
        /// </summary>
        private void CreateSecondaryPanel()
        {
            try
            {
                pnlSecondary = new Panel
                {
                    Dock = DockStyle.Fill
                };
                //pnlSecondary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                pnlSecondary.Controls.Add(WaitControl);

                // plumb the paint event on the panel
                pnlSecondary.Paint += new PaintEventHandler(pnlSecondary_Paint);
                Controls.Add(pnlSecondary);
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Handles the Paint event of the pnlSecondary control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PaintEventArgs" /> instance containing the event data.</param>
        private void pnlSecondary_Paint(
            object sender,
            PaintEventArgs e)
        {
            if (IgnoreGradientSetting)
            {
                using (var sb = new SolidBrush(SecondaryColor1))
                {
                    e.Graphics.Clear(Color.Transparent);
                    e.Graphics.FillRectangle(sb, ClientRectangle);
                }
            }
            else
            {
                using (var lgb =
                    new LinearGradientBrush(ClientRectangle, SecondaryColor1, SecondaryColor2, SecondaryLGMode))
                {
                    e.Graphics.Clear(Color.Transparent);
                    lgb.SetSigmaBellShape(SecondarySigmaBell);
                    e.Graphics.FillRectangle(lgb, ClientRectangle);
                }
            }

            CMSharedMethods.RenderBorder(e.Graphics, ClientRectangle, SecondaryColor1);
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Update the control with server data. You must know the controlId to use this properly, otherwise the data
        /// will be ignored
        /// </summary>
        /// <param name="xml">The data that get's written to the control</param>
        /// <param name="dataType">Type of data we are processing</param>
        /// <param name="controlID">The id of the control to update - eventually this is translated to a sectionPane</param>
        /// <param name="nodeID">ItemNode in the treeview control, will be blank if request of data came from listview</param>
        /// <param name="expandNode">Expand the node when the control get's data, only applicable if treeview node.</param>
        /// <param name="nbrRecords">The NBR records.</param>
        public void UpdateServerData(
            string xml,
            DataType dataType,
            string controlID,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            // pass the information up to the appropriate node from the server
            if (string.IsNullOrEmpty(xml) ||
                string.IsNullOrEmpty(controlID)) return;

            // data only goes to explorer bar
            ExplorerBar.UpdateServerData(xml, dataType, controlID, nodeID, expandNode, nbrRecords);
            ExplorerBar.Refresh();
        }

        /// <summary>
        /// Set the security settings for this control
        /// </summary>
        /// <param name="securitySettings">security settings xml</param>
        /// <param name="supervisor">is the user a supervisor?</param>
        public void SetSecurity(
            string securitySettings,
            bool supervisor)
        {
            try
            {
                ModuleSettings.Instance.SecuritySettings = securitySettings;
                ModuleSettings.Instance.IsSupervisor = supervisor;

                SynchronizeSecuritySettingsWithCurrentSettings();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Synchronize the embedded controls with current security settings.
        /// </summary>
        public void SynchronizeSecuritySettingsWithCurrentSettings()
        {
            try
            {
                ProcessMapInterface.SynchronizeSecuritySettingsWithCurrentSettings();
                //ProcessMapInterface.SynchronizeExternalInterfaces();

                ExplorerBar.SynchronizeSecuritySettingsWithCurrentSettings();
                Refresh();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Resets the hosted controls in the office host control
        /// </summary>
        public void Reset()
        {
            try
            {
                Settings = new CmsOfficeHostSettings();
                cmsTitleBar1.Reset();

                pageNavigationStack.Clear();
                if (pageDescriptionStack != null)
                    pageDescriptionStack.Clear();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Navigates to whatever map is specified by the user.
        /// </summary>
        /// <param name="navigationMapDestination">The navigation map destination.</param>
        /// <param name="buttonCaption">The button caption.</param>
        /// <remarks>
        /// Called from a variety of places in the application.
        /// </remarks>
        public void NavigateToMap(
            string navigationMapDestination,
            string buttonCaption)
        {
            try
            {
                ProcessMapInterface.WaitCaption = string.Format("Loading workflow for: {0}, wait please...", buttonCaption);
                ProcessMapInterface.DataPath = navigationMapDestination;
                ProcessMapInterface.MapMode = MapMode.UserRuntime;

                cmsPrimaryEB_ShowWorkflowControls(this, EventArgs.Empty);

                // handle resetting the page stack
                // are we currently on current page
                if (currentPageKey == PageNavigateHome() && PageCount > 1)
                {
                    // if we are on the home page and navigating
                    var peekNextPage = PageNavigateNext();
                    if (peekNextPage != navigationMapDestination)
                    {
                        PageNavigationClearForward(1);
                        currentPageIndex = 0;
                    }
                }

                if (!PageNavigationStack.Contains(navigationMapDestination))
                    PageNavigationStack.Add(navigationMapDestination);

                if (!PageDescriptionStack.ContainsKey(navigationMapDestination))
                {
                    // update page description stack, this is used on BuildHistoryMenu in the CMSProcessMapInterface control
                    if (!string.IsNullOrEmpty(cmsProcessMapInterface.Caption))
                        PageDescriptionStack.Add(navigationMapDestination, ProcessMapInterface.Caption);
                    else
                        PageDescriptionStack.Add(navigationMapDestination,
                            $"Unspecified description: {ProcessMapInterface.DataPath}");
                }

                CurrentPageKey = navigationMapDestination;
                currentPageIndex++;
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Loads a control file into the explorer bar portion of the officeHost
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns></returns>
        public bool LoadControlFileCmsExplorerBar(
            string fileName)
        {
            var loadSuccess = false;
            try
            {
                ExplorerBar.DUIMode = DUIMode.Runtime;                         // DG.1-35053 - Fixes problem with NavBar not being downloaded.
                ExplorerBarInterfaceFile = fileName;
                loadSuccess = !string.IsNullOrEmpty(ExplorerBar.DataPath);

                ExplorerBar.SynchronizeSecuritySettingsWithCurrentSettings();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return loadSuccess;
        }

        /// <summary>
        /// Loads a control file into the ProcessMapInterface control
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns></returns>
        public bool LoadControlFileCmsFromProcessMapInterface(
            string fileName)
        {
            var loadSuccess = false;
            try
            {
                loadSuccess = ProcessMapInterface.LoadControlFile(MapFileManagement.LocalOrNetworkedDrive, fileName);
                if (loadSuccess)
                {
                    UIInterfaceFile = fileName;
                    pageNavigationStack = pageNavigationStack ?? new Collection<string>();

                    ProcessMapInterface.AllowContextMenu = true;
                    ProcessMapInterface.MapMode = MapMode.UserRuntime;

                    ProcessMapInterface.AllowModeChangeAtRuntime = false;

                    pageNavigationStack.Add(fileName);
                }

                ProcessMapInterface.SynchronizeSecuritySettingsWithCurrentSettings();
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return loadSuccess;
        }

        /// <summary>
        /// Loads the state of the control file for wait.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns></returns>
        public bool LoadControlFileForWaitState(
            string fileName)
        {
            var loadSuccess = false;
            try
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    var officeHostSettings = CmsSharedMethods.SmartLoadInterface(fileName, FilterUIInterface.OfficeHost,
                        true, false, null, companyID, DUIMode.Runtime) as CmsOfficeHostSettings;

                    if (officeHostSettings != null)
                    {
                        if (!string.IsNullOrEmpty(officeHostSettings.ProcessMapInterfaceFile))
                        {
                            var processMapSettings = CmsSharedMethods.SmartLoadInterface(officeHostSettings.ProcessMapInterfaceFile,
                                FilterUIInterface.ProcessMapInterface, true, false, null, companyID, DUIMode.Runtime) as CmsProcessMapInterfaceSettings;

                            if (processMapSettings != null)
                            {
                                SecondaryColor1 = processMapSettings.BackgroundColor1;
                                SecondaryColor2 = processMapSettings.BackgroundColor2;
                                SecondaryLGMode = processMapSettings.BackgroundGradientLGMode;
                                SecondarySigmaBell = processMapSettings.SigmaBell;

                                // re-establish the colors
                                ReportPreview.Color1 = processMapSettings.BackgroundColor1;
                                ReportPreview.Color2 = processMapSettings.BackgroundColor2;
                                ReportPreview.LGMode = processMapSettings.BackgroundGradientLGMode;

                                var contrastingColor = CustomBorderColor.GetContrastingColor(SecondaryColor2);
                                WaitControl.TextColor = contrastingColor;
                            }
                            else
                            {
                                SecondaryColor1 = Color.DarkKhaki;
                                SecondaryColor2 = Color.WhiteSmoke;
                                SecondaryLGMode = LinearGradientMode.ForwardDiagonal;
                                SecondarySigmaBell = 0.45f;
                            }

                            cmsProcessMapInterface.SecondaryColor1 = SecondaryColor1;
                            cmsProcessMapInterface.SecondaryColor2 = SecondaryColor2;
                            cmsProcessMapInterface.SecondaryLGMode = SecondaryLGMode;
                            cmsProcessMapInterface.SecondarySigmaBell = SecondarySigmaBell;

                            processMapSettings = null;

                            if (string.IsNullOrEmpty(ModuleName))
                                WaitCaption = "Loading Denali by Cougar Mountain Software. Please wait.";
                            else
                                WaitControl.ModuleName = ModuleName;

                            ShowWaitPanel(true);
                            SecondaryPanel.Refresh();
                            //this.Refresh();

                            loadSuccess = true;
                        }

                        officeHostSettings = null;
                    }
                    else
                    {
                        ShowWaitPanel(false);
                    }
                }
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return loadSuccess;
        }

        /// <summary>
        /// Loads a control file into the ProcessMapInterface control
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns></returns>
        public bool LoadControlFileCmsOfficeHostSettings(
            string fileName)
        {
            var loadSuccess = false;
            try
            {
                cmsProcessMapInterface.ShowSecondaryWaitPanel = false;
                if (!string.IsNullOrEmpty(fileName))
                {
                    Cursor = Cursors.WaitCursor;

                    // if we made it here then we are good
                    Settings = CmsSharedMethods.SmartLoadInterface(fileName, FilterUIInterface.OfficeHost, true, true, null, companyID, DUIMode.Runtime) as CmsOfficeHostSettings;

                    ShowPrimaryPanel(true);
                    Refresh();

                    Settings.OfficeHostInterfaceFile = fileName;

                    if (Settings != null)
                        loadSuccess = true;

                    Cursor = Cursors.Default;
                }

                SynchronizeSecuritySettingsWithCurrentSettings();
                //SynchronizeExternalInterfaces();
                cmsProcessMapInterface.ShowSecondaryWaitPanel = true;
            }
            catch (NullReferenceException ex)
            {
                CmsDenaliCommon.Debug.WriteObject(ex);
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return loadSuccess;
        }

        #endregion

        #region PageNavigation Methods ===========================================

        /// <summary>
        /// Look ups the description.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public string LookupDescription(
            string key)
        {
            var retValue = string.Empty;
            if (pageDescriptionStack.ContainsKey(key))
                retValue = pageDescriptionStack[key];

            return retValue;
        }

        /// <summary>
        /// Returns the home page string
        /// </summary>
        /// <returns></returns>
        public string PageNavigateHome()
        {
            var navigationPage = string.Empty;
            if (pageNavigationStack.Count > 0)
                navigationPage = pageNavigationStack[0];

            return navigationPage;
        }

        /// <summary>
        /// Get the page name for the page at the end of the stack
        /// </summary>
        /// <returns></returns>
        public string PageNavigateEnd()
        {
            var navigationPage = string.Empty;
            if (pageNavigationStack.Count > 0)
                navigationPage = pageNavigationStack[pageNavigationStack.Count - 1];
            return navigationPage;
        }

        /// <summary>
        /// Return the next page in front of our current position
        /// </summary>
        /// <returns></returns>
        public string PageNavigateNext()
        {
            var pageValue = currentPageIndex + 1;
            var navigationPage = string.Empty;

            if (pageValue <= pageNavigationStack.Count - 1)
                navigationPage = pageNavigationStack[pageValue];

            return navigationPage;
        }

        /// <summary>
        /// Returns the name of the previous page based on our current position
        /// </summary>
        /// <returns></returns>
        public string PageNavigatePrevious()
        {
            var pageValue = currentPageIndex - 1;
            var navigationPage = string.Empty;

            if (pageValue < pageNavigationStack.Count - 1)
                navigationPage = pageNavigationStack[pageValue];

            return navigationPage;
        }

        /// <summary>
        /// Clears out the entire pageNavigation stack
        /// </summary>
        public void ClearPageNavigation() =>
            pageNavigationStack.Clear();

        /// <summary>
        /// Clears all of the pages forward from whatever page value is specified
        /// </summary>
        /// <param name="pageValue">The page value.</param>
        /// <remarks>
        /// Useful for clearing page forward links when the user navigates back to a home page
        /// </remarks>
        public void PageNavigationClearForward(
            int pageValue)
        {
            if (pageValue == 0)
            {
                PageNavigationStack.Clear();
                PageDescriptionStack.Clear();
            }
            else
            {

                for (var x = PageNavigationStack.Count - 1; x >= pageValue; x--)
                {
                    var page = PageNavigationStack[x];
                    PageNavigationStack.RemoveAt(x);

                    if (PageDescriptionStack.ContainsKey(page))
                        PageDescriptionStack.Remove(page);
                }
            }
        }

        /// <summary>
        /// Goes to a specific page when we only know the index value
        /// </summary>
        /// <param name="pageValue">The page value.</param>
        public void NavigateToPageNumber(
            int pageValue)
        {
            if (pageValue > pageNavigationStack.Count - 1 ||
                pageValue < 0) return;
        }

        #endregion

        #region Control Methods ==================================================

        /// <summary>
        /// Loads the file from depository.
        /// </summary>
        /// <param name="fileDepository">The file depository.</param>
        public void LoadFileFromDepository(
            MapFileManagement fileDepository)
        {
            switch (fileDepository)
            {
                case MapFileManagement.LocalOrNetworkedDrive:
                    break;
                case MapFileManagement.SqlServer:
                    break;
            }
        }

        /// <summary>
        /// Saves the file to depository.
        /// </summary>
        /// <param name="fileDepository">The file depository.</param>
        public void SaveFileToDepository(
            MapFileManagement fileDepository)
        {
            switch (fileDepository)
            {
                case MapFileManagement.LocalOrNetworkedDrive:
                    var currentFileName = DataPath;
                    var fileName = CmsSharedMethods.PickObjectFromHardDrive(
                        currentFileName,
                        CmsSharedMethods.FilterComboXmlFiles(),
                        "Load file from local or networked drive",
                        ".xml");

                    if (currentFileName != fileName)
                    {
                        DataPath = fileName;

                        // raise an event back to the system to let the user know we just loaded a file
                        var navigationGeneric = new NavigationGenericEventArgs(
                            (int)FilterUIInterface.OfficeHost, fileName)
                        {
                            Description = Description
                        };

                    }
                    break;
                case MapFileManagement.SqlServer:
                    PopupSqlPublisher.UIFileName = UIInterfaceFile;
                    PopupSqlPublisher.Description = Description;
                    PopupSqlPublisher.CmsOfficeHostSettings = Settings;
                    break;
            }
        }

        /// <summary>
        /// Loads the CMS explorer bar from depository.
        /// </summary>
        /// <param name="fileDepository">The file depository.</param>
        public void LoadCmsExplorerBarFromDepository(
            MapFileManagement fileDepository) =>
            ExplorerBar.LoadFileFromDepository(fileDepository);

        /// <summary>
        /// Calls the LoadFileFromDepository on the ProcessMapInterface control.
        /// </summary>
        /// <param name="fileDepository">The file depository.</param>
        public void LoadCmsProcessMapFromDepository(
            MapFileManagement fileDepository)
        {
            ProcessMapInterface.LoadFileFromDepository(fileDepository);

            ProcessMapInterface.MapMode = MapMode.UserRuntime;
            ProcessMapInterface.AllowContextMenu = true;
            ProcessMapInterface.AllowModeChangeAtRuntime = false;

            if (!string.IsNullOrEmpty(ProcessMapInterface.DataPath))
            {
                TitleBarCaption = ProcessMapInterface.Caption;
                TitleBarCaptionFont = new Font(Constants.DEFAULT_FONT_NAME, 11.0f, FontStyle.Regular);

                PageNavigationClearForward(0);
                PageNavigationStack.Add(ProcessMapInterface.DataPath);
                currentPageIndex = pageNavigationStack.Count - 1;

                if (!PageDescriptionStack.ContainsKey(ProcessMapInterface.DataPath))
                {
                    // update page description stack, this is used on BuildHistoryMenu in the CMSProcessMapInterface control
                    if (!string.IsNullOrEmpty(ProcessMapInterface.Caption))
                        PageDescriptionStack.Add(ProcessMapInterface.DataPath, ProcessMapInterface.Caption);
                    else
                        PageDescriptionStack.Add(ProcessMapInterface.DataPath,
                            string.Format(CultureInfo.CurrentCulture,
                            "Unspecified description: {0}", ProcessMapInterface.DataPath));

                    currentPageKey = ProcessMapInterface.DataPath;
                }
            }

            if (UseHomeColorScheme)
            {
                ModuleIntegrationControl.Color1 = ProcessMapInterface.Color1;
                ModuleIntegrationControl.Color2 = ProcessMapInterface.Color2;
                ModuleIntegrationControl.GradientLGMode = ProcessMapInterface.GradientLGMode;
                ModuleIntegrationControl.Opacity = ProcessMapInterface.Opacity;
                ModuleIntegrationControl.SigmaBell = ProcessMapInterface.SigmaBell;
                ModuleIntegrationControl.UseGradient = ProcessMapInterface.UseGradient;
            }
            ModuleIntegrationControl.Refresh();
        }

        #endregion

        #region On_XXXX Events ===================================================

        /// <summary>
        /// Message to say the user does not have access rights to a particular feature
        /// they are trying to access.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs" /> instance containing the event data.</param>
        private void OnNoAccessRights(
            ExplorerBarGenericEventArgs e)
        {
            if (NoAccessRights != null)
                NoAccessRights(this, e);
        }

        /// <summary>
        /// Feature is currently unavailable, could be due to module not being
        /// installed, etc.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs" /> instance containing the event data.</param>
        private void OnFeatureUnavailable(
            ExplorerBarGenericEventArgs e)
        {
            if (FeatureUnavailable != null)
                FeatureUnavailable(this, e);
        }

        ///// <summary>
        /////
        ///// </summary>
        ///// <param name="e"></param>
        //protected override void OnMouseWheel(
        //    MouseEventArgs e)
        //{
        //    base.OnMouseWheel(e);
        //}

        /// <summary>
        /// Request server data.
        /// </summary>
        /// <param name="e">The <see cref="ServerDataEventArgs" /> instance containing the event data.</param>
        private void OnRequestServerData(
            ServerDataEventArgs e)
        {
            if (RequestServerData != null)
                RequestServerData(this, e);
        }

        /// <summary>
        /// User is requesting a lookup to appear
        /// </summary>
        /// <param name="e">The <see cref="LookupEventArgs" /> instance containing the event data.</param>
        private void OnRequestLookup(
            LookupEventArgs e)
        {
            if (RequestLookup != null)
                RequestLookup(this, e);
        }

        /// <summary>
        /// Current focused item changed method.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarFocusedItemChangedEventArgs" /> instance containing the event data.</param>
        private void OnCurrentFocusedItemChanged(
            ExplorerBarFocusedItemChangedEventArgs e)
        {
            if (CurrentFocusedItemChanged != null)
                CurrentFocusedItemChanged(this, e);
        }

        /// <summary>
        /// Raise an internal command event but keep it separate from the
        /// EnhancedExplorerBar
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="InterfaceMapCommandEventArgs" /> instance containing the event data.</param>
        private void OnProcessMapInternalCommand(
            object sender,
            InterfaceMapCommandEventArgs e)
        {
            if (NavigatorProcessMapInternalCommand != null)
                NavigatorProcessMapInternalCommand(this, e);
        }

        /// <summary>
        /// Raise an internal command event
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarCommandEventArgs" /> instance containing the event data.</param>
        private void OnInternalCommand(
            ExplorerBarCommandEventArgs e)
        {
            if (InternalCommand != null)
                InternalCommand(this, e);
        }

        /// <summary>
        /// Raise a report execute out to the system
        /// </summary>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        private void OnReportCommand(
            ReportCommandEventArgs e)
        {
            if (ReportCommand != null)
                ReportCommand(this, e);
        }

        /// <summary>
        /// Generic method that displays an interface map
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="CmsGenericNavigateToMapEventArgs" /> instance containing the event data.</param>
        private void NavigateToProcessInterfaceMap(
            object sender,
            CmsGenericNavigateToMapEventArgs e) =>
            NavigateToMap(e.NavigationMapDestination, e.ButtonCaption);

        /// <summary>
        /// Raise a command back to the environment
        /// </summary>
        /// <param name="e">The <see cref="NavigationGenericEventArgs" /> instance containing the event data.</param>
        private void OnMapLoaded(
            NavigationGenericEventArgs e)
        {
            if (MapLoaded != null)
                MapLoaded(this, e);
        }

        /// <summary>
        /// Raise a request back to the hosting environment that user would like to
        /// see a help topic.
        /// </summary>
        /// <param name="e">The <see cref="HelplinkCommandEventArgs" /> instance containing the event data.</param>
        private void OnNavigateToHelpTopic(
            HelplinkCommandEventArgs e)
        {
            if (NavigateToHelpTopic != null)
                NavigateToHelpTopic(this, e);
        }

        #endregion

        #region Shared Event Handlers ============================================

        /// <summary>
        /// Central location to execute all external commands from maps and explorer bar
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationExternalShellEventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// The commands are shared between the different controls.
        /// </remarks>
        private void CmsShared_ExternalShellCommand(
            object sender,
            NavigationExternalShellEventArgs e)
        {
            if (string.IsNullOrEmpty(e.ShellProcess.ShellExecutablePath))
                return;

            if (WarnOnExternalShellCommand)
            {
                if (MessageBox.Show(
                    $"An external process '{e.ShellProcess.ShellExecutablePath}' has been requested to start, do you want to start it?",
                    "Run External Shell Command",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.ServiceNotification) == DialogResult.No)
                {
                    return;
                }
            }

            // process the shell command
            var psi = new ProcessStartInfo
            {
                FileName = e.ShellProcess.ShellExecutablePath,
                WindowStyle = e.ShellProcess.ShellProcessWindowStyle
            };
            Process.Start(psi);
        }

        #endregion

        #region AutoScrollEvents =================================================

        /// <summary>
        /// Handles the MouseEnter event of the CmsOfficeHost control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void CmsOfficeHost_MouseEnter(
            object sender,
            EventArgs e)
        {
            filter = new ScrollPanelMessageFilter(ProcessMapInterface);
            Application.AddMessageFilter(filter);
        }

        /// <summary>
        /// Handles the MouseLeave event of the CmsOfficeHost control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void CmsOfficeHost_MouseLeave(
            object sender,
            EventArgs e) =>
            Application.RemoveMessageFilter(filter);

        #endregion

        #region Cms PrimaryEB Events =============================================

        /// <summary>
        /// Handles the FeatureUnavailable event of the cmsExplorerBar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs" /> instance containing the event data.</param>
        private void cmsExplorerBar_FeatureUnavailable(
            object sender,
            ExplorerBarGenericEventArgs e) =>
            OnFeatureUnavailable(e);

        /// <summary>
        /// Handles the NoAccessRights event of the cmsExplorerBar control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs" /> instance containing the event data.</param>
        private void cmsExplorerBar_NoAccessRights(
            object sender,
            ExplorerBarGenericEventArgs e) =>
            OnNoAccessRights(e);

        /// <summary>
        /// Handles the RequestServerData event of the cmsPrimaryEB control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ServerDataEventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_RequestServerData(
            object sender,
            ServerDataEventArgs e) =>
            OnRequestServerData(e);

        /// <summary>
        /// user is requesting a lookup
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="LookupEventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_RequestLookup(
            object sender,
            LookupEventArgs e) =>
            OnRequestLookup(e);

        /// <summary>
        /// Reposition the splitter bar in relative location of the size of the explorer bar
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExBCompressionEventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// Unlike other events in this control this compression event stops at the host control
        /// </remarks>
        private void CmsPrimaryEB_IsCompressed(
            object sender,
            ExBCompressionEventArgs e)
        {
            if (e.Compressed)
            {
                //oldSplitPosition = splitter1.SplitPosition;
                forcedMovement = true;
                oldSplitPosition = splitterVertical.SplitPosition;
                splitterVertical.SplitPosition = Constants.EBCOLLAPSEDWIDTH + 3;
            }
            else
            {
                forcedMovement = true;
                splitterVertical.SplitPosition = oldSplitPosition == 0 ? Constants.EBCOLLAPSEDWIDTH + 40 : oldSplitPosition;
            }
            forcedMovement = false;
        }

        /// <summary>
        /// User wants to execute a report, this now uses the same function that the process interface map uses
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_ReportCommand(
            object sender,
            ReportCommandEventArgs e)
        {
            if (ReportCommand != null)
                OnReportCommand(e);
        }

        /// <summary>
        /// Handles the CurrentFocusedItemChanged event of the CmsPrimaryEB control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarFocusedItemChangedEventArgs" /> instance containing the event data.</param>
        private void CmsPrimaryEB_CurrentFocusedItemChanged(
            object sender,
            ExplorerBarFocusedItemChangedEventArgs e) =>
            OnCurrentFocusedItemChanged(e);

        /// <summary>
        /// Load whatever is defined as the default view for the explorer bar -
        /// this also translates to the home property of the control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// This where the merging of the sections come into play here.
        /// </remarks>
        private void CmsPrimaryEB_ShowDefaultView(
            object sender,
            EventArgs e)
        {
            cmsPrimaryEB_ShowWorkflowControls(this, e);

            // DG.11.10.2010 - commenting this out because when we are showing the default view
            // we just want to show what the user was last looking at.
            /*

            // single mouse move on the control triggers this
            if (!string.IsNullOrEmpty(cmsPrimaryEB.Settings.DefaultView))
                LoadControlFileCmsFromProcessMapInterface(cmsPrimaryEB.Settings.DefaultView);
            else
            {
                // see you can go home again - but only if you know where to go
                // and you don't need ruby slippers.
                string navigationPage = string.Empty;
                navigationPage = this.HomePage;                                 // home page is the first page that was loaded.
                currentPageIndex = 0;                                           // set the current page index back to zero so page nav works properly

                if (!string.IsNullOrEmpty(navigationPage))
                {
                    cmsProcessMapInterface.DataPath = navigationPage;
                    cmsProcessMapInterface.MapMode = MapMode.UserRuntime;
                    CurrentPageKey = cmsProcessMapInterface.DataPath;
                }
                else
                {

                }
            }
             */
        }

        /// <summary>
        /// User wants to process an internal command that will be executed in the
        /// Denali application
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarCommandEventArgs" /> instance containing the event data.</param>
        private void CmsPrimaryEB_InternalCommand(
            object sender,
            ExplorerBarCommandEventArgs e) =>
            OnInternalCommand(e);

        /// <summary>
        /// Goes through the same channels as the process interface map
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="HelplinkCommandEventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_NavigateToHelpTopic(
            object sender,
            HelplinkCommandEventArgs e) =>
            OnNavigateToHelpTopic(e);

        /// <summary>
        /// We just completed loading the definition information for the user in the map
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationGenericEventArgs"/> instance containing the event data.</param>
        private void CmsPrimaryEB_MapLoaded(
            object sender,
            NavigationGenericEventArgs e)
        {
            if (ExplorerBar.Settings != null && !ExplorerBar.Settings.LoadErrorDetected)
                pnlExplorerBar.Width = ExplorerBar.Settings.StartupSizeAutomatic ? ExplorerBar.MaximumRequiredWidth() : ExplorerBar.Settings.DefaultStartupSize;

            DefaultView = ExplorerBar.Settings.DefaultView;
            OnMapLoaded(e);
        }

        /// <summary>
        /// User wants to preview the report, the actual report data comes from the
        /// Report Gallery
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_ReportPreview(
            object sender,
            ReportCommandEventArgs e)
        {
            // no sense in trying to preview anything if there is nothing to preview
            var singleReports = CmsLinqServer.GetSingleReport(e.ReportId);
            if (singleReports == null)
                return;

            var caption = string.Empty;                                  // caption for the report title
            var description = string.Empty;                              // description that appears in the report description section
            var imageFile = string.Empty;                                // image that will appear in reportPreview section
            var fileName = string.Empty;                                 // the actual report information stored in the report gallery

            foreach (var report in singleReports)
            {
                caption = report.Caption;
                description = report.Description;
                imageFile = report.ImageFile;
                fileName = report.FileName;
            }

            // DG.11.18.2010 - 1-35149 - Caption Saving Error as Shift Work states
            _reportPreviewCaption = caption;
            TitleBarCaption = caption;

            ReportPreview.Caption = caption;
            ReportPreview.ImageFile = imageFile;
            ReportPreview.CompanyId = CompanyID;
            ReportPreview.ReportID = e.ReportId;

            var securityPath = CmsLinqServer.CommandIDXPath(ReportPreview.CommandId.ToUpper().TrimEnd());
            var buttonEnabledState = CmsSharedMethods.DetermineSecurityRight(SecuritySettings, false, securityPath, IsSupervisor);
            ReportPreview.Clickable = buttonEnabledState;

            ReportDescription.CompanyId = CompanyID;
            ReportDescription.Description = description;
            ReportDescription.ReportID = e.ReportId;
            ReportDescription.Clickable = buttonEnabledState;

            cmsPrimaryEB_ShowReportControls(this, e);
        }

        /// <summary>
        /// raised when the user double clicks on a report in the report
        /// description
        /// window
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        /// The <see cref="ReportCommandEventArgs" /> instance containing the event data.
        /// </param>
        /// <remarks>
        /// DG.11.03.2010 - 1-34986
        /// </remarks>
        private void ReportPreviewDescription_ReportCommand(
            object sender,
            ReportCommandEventArgs e) =>
            OnReportCommand(e);

        /// <summary>
        /// raised when the user double clicks on a report in the report preview window
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// DG.11.03.2010 - 1-34986
        /// </remarks>
        private void ReportPreview_ReportCommand(
            object sender,
            ReportCommandEventArgs e) =>
            OnReportCommand(e);

        /// <summary>
        /// Shows the process map interface and module integration. Basically the
        /// inverse of  cmsPrimaryEB_ReportPreview
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// This only shows the control, does not change the page.
        /// </remarks>
        /// <seealso cref="cmsPrimaryEB_ShowWorkflowControls" />
        private void cmsPrimaryEB_ShowDefaultControls(
            object sender,
            EventArgs e) =>
            cmsPrimaryEB_ShowWorkflowControls(this, e);

        /// <summary>
        /// Handles the ShowWorkflowControls event of the cmsPrimaryEB control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_ShowWorkflowControls(
            object sender,
            EventArgs e)
        {
            ReportPreview.Visible = false;
            ReportDescription.Visible = false;

            ProcessMapInterface.Visible = true;
            ModuleIntegrationControl.Visible = true;

            cmsTitleBar1.Caption = _processMapCaption;
        }

        /// <summary>
        /// Handles the ShowReportControls event of the cmsPrimaryEB control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void cmsPrimaryEB_ShowReportControls(
            object sender,
            EventArgs e)
        {
            ProcessMapInterface.Visible = false;
            ModuleIntegrationControl.Visible = false;

            ReportPreview.Visible = true;
            ReportDescription.Visible = true;

            cmsTitleBar1.Caption = _reportPreviewCaption;
        }

        #endregion

        #region Process Map Event Handlers =======================================

        /// <summary>
        /// Handles the NavigateToHelpTopic event of the cmsProcessMapInterface control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="HelplinkCommandEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_NavigateToHelpTopic(
            object sender,
            HelplinkCommandEventArgs e) =>
            OnNavigateToHelpTopic(e);

        /// <summary>
        /// Use just loaded up a process map interface into the office control
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationGenericEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_MapLoaded(
            object sender,
            NavigationGenericEventArgs e) =>
            OnMapLoaded(e);

        /// <summary>
        /// Process the page request
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationPageLinkEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_PageRequest(
            object sender,
            NavigationPageLinkEventArgs e)
        {
            var navigationPage = string.Empty;

            switch (e.PageLink)
            {
                case PageLink.Back:
                    navigationPage = PageNavigatePrevious();
                    if (!string.IsNullOrEmpty(navigationPage))
                        currentPageIndex--;
                    break;
                case PageLink.Forward:
                    navigationPage = PageNavigateNext();
                    if (!string.IsNullOrEmpty(navigationPage))
                        currentPageIndex++;
                    break;
                case PageLink.Home:
                    navigationPage = HomePage;
                    currentPageIndex = 0;
                    break;
            }

            if (!string.IsNullOrEmpty(navigationPage))
            {
                cmsProcessMapInterface.DataPath = navigationPage;
                cmsProcessMapInterface.MapMode = MapMode.UserRuntime;
                CurrentPageKey = cmsProcessMapInterface.DataPath;
            }
        }

        /// <summary>
        /// Caption update for the caption
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationTitleEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_TitleUpdate(
            object sender,
            NavigationTitleEventArgs e)
        {
            // DG.11.18.2010 - 1-35149 - Caption Saving Error as Shift Work states
            _processMapCaption = e.Caption;

            TitleBarCaption = e.Caption;
            TitleBarAllowRefreshData = e.AllowRefreshData;
            TitleBarColor1 = e.Color1;
            TitleBarColor2 = e.Color2;
            TitleBarVisible = e.DisplayTitleBar;
            TitleBarCaptionFont = e.Font;
            TitleBarCaptionColor = e.CaptionColor;
            TitleBarVisible = e.DisplayTitleBar;
        }

        /// <summary>
        /// Event raised when command comes from process map
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="InterfaceMapCommandEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_InternalCommand(
            object sender,
            InterfaceMapCommandEventArgs e) =>
            OnProcessMapInternalCommand(this, e);

        /// <summary>
        /// Handles the ReportCommand event of the cmsProcessMapInterface control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        private void cmsProcessMapInterface_ReportCommand(
            object sender,
            ReportCommandEventArgs e) =>
            OnReportCommand(e);

        #endregion

        #region Splitter Control =================================================

        /// <summary>
        /// Handles the SplitterMoving event of the splitterVertical control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SplitterEventArgs" /> instance containing the event data.</param>
        private void splitterVertical_SplitterMoving(
            object sender,
            SplitterEventArgs e)
        {
            if (e.X < oldSplitX)
            {
                // user is moving the splitter to the left
                if (splitterVertical.SplitPosition <= Constants.EBCOLLAPSEDWIDTH + 3)
                {
                    forcedMovement = true;
                    ExplorerBar.Compressed = true;
                }
            }
            else if (e.X > oldSplitX && ExplorerBar.Compressed)
                // user is moving the splitter to the right
                ExplorerBar.Compressed = false;
            else
                forcedMovement = false;

            oldSplitX = e.X;
        }

        /// <summary>
        /// Called when the user stops moving the splitter
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SplitterEventArgs" /> instance containing the event data.</param>
        private void splitterVertical_SplitterMoved(
            object sender,
            SplitterEventArgs e)
        {
            if (forcedMovement) return;

            // if the width of the splitter stops at something less than
            // the minimum size requirements of the control for it to make
            // sense to the user just compress the control
            ExplorerBar.Compressed = splitterVertical.SplitPosition <= Constants.EBCOLLAPSEDWIDTH + 35;
            oldSplitX = e.X;
        }

        /// <summary>
        /// Handles the SplitterMoved event of the splitterHorizontal control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SplitterEventArgs" /> instance containing the event data.</param>
        private void splitterHorizontal_SplitterMoved(
            object sender,
            SplitterEventArgs e) =>
            ModuleIntegrationControl.ContainerSize = pnlModuleInformation.Size;

        /// <summary>
        /// Handles the Resize event of the pnlModuleInformation control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void pnlModuleInformation_Resize(
            object sender,
            EventArgs e) =>
            ModuleIntegrationControl.ContainerSize = pnlModuleInformation.Size;

        #endregion

        #region Page Properties ==================================================

        /// <summary>
        /// Returns whatever page is at the home location, basically this is the first item in the stack
        /// </summary>
        /// <value>
        /// The home page.
        /// </value>
        private string HomePage
        {
            get
            {
                return pageNavigationStack.Count >= 1 ? pageNavigationStack[0] : string.Empty;
            }
        }

        /// <summary>
        /// Returns the last page in the stack
        /// </summary>
        /// <value>
        /// The last page.
        /// </value>
        private string LastPage
        {
            get
            {
                return pageNavigationStack.Count >= 1 ? pageNavigationStack[pageNavigationStack.Count - 1] : string.Empty;
            }
        }

        #endregion

        #region Popup Management =================================================

        /// <summary>
        /// Gets the popup SQL picker.
        /// </summary>
        /// <value>
        /// The popup SQL picker.
        /// </value>
        private PopupSqlPicker PopupSqlPicker
        {
            get
            {
                if (PopupSqlPicker == null)
                    InitializeSqlPicker();

                return popupSqlPicker;
            }
        }

        /// <summary>
        /// Gets the popup SQL publisher.
        /// </summary>
        /// <value>
        /// The popup SQL publisher.
        /// </value>
        private PopupSqlPublisher PopupSqlPublisher
        {
            get
            {
                if (popupSqlPublisher == null)
                    InitializeSqlPublisher();

                return popupSqlPublisher;
            }
        }

        /// <summary>
        /// Handles the Closed event of the popupSqlWriter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ToolStripDropDownClosedEventArgs" /> instance containing the event data.</param>
        /// <exception cref="NotImplementedException"></exception>
        private void popupSqlWriter_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e) =>
            throw new NotImplementedException();

        /// <summary>
        /// Handles the Closed event of the popupSqlLoader control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ToolStripDropDownClosedEventArgs" /> instance containing the event data.</param>
        /// <exception cref="NotImplementedException"></exception>
        private void popupSqlLoader_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e) =>
            throw new NotImplementedException();

        #endregion

        #region Control Object Properties ========================================

        /// <summary>
        /// returns a valid report preview object
        /// </summary>
        /// <value>
        /// The report preview.
        /// </value>
        private CmsReportPreview ReportPreview
        {
            get
            {
                if (cmsReportPreview == null)
                {
                    cmsReportPreview = new CmsReportPreview
                    {
                        Visible = false,
                        Dock = DockStyle.Fill
                    };
                    cmsReportPreview.ReportCommand += new EventHandler<ReportCommandEventArgs>(ReportPreview_ReportCommand);
                    cmsReportPreview.Color1 = SecondaryColor1;
                    cmsReportPreview.Color2 = SecondaryColor2;
                    cmsReportPreview.LGMode = SecondaryLGMode;

                    if (pnlProcessMap == null)
                        CreatePrimaryPanel();

                    pnlProcessMap.Controls.Add(cmsReportPreview);
                }

                return cmsReportPreview;
            }
        }

        /// <summary>
        /// Return a valid report description object
        /// </summary>
        /// <value>
        /// The report description.
        /// </value>
        private CmsReportDescription ReportDescription
        {
            get
            {
                if (cmsReportDescription == null)
                {
                    cmsReportDescription = new CmsReportDescription
                    {
                        Visible = false,
                        Dock = DockStyle.Fill
                    };
                    cmsReportDescription.ReportCommand += new EventHandler<ReportCommandEventArgs>(ReportPreviewDescription_ReportCommand);

                    if (pnlModuleInformation == null)
                        CreatePrimaryPanel();

                    pnlModuleInformation.Controls.Add(cmsReportDescription);
                }
                return cmsReportDescription;
            }
        }

        /// <summary>
        /// Returns a valid process map interface object
        /// </summary>
        /// <value>
        /// The process map interface.
        /// </value>
        private CmsProcessMapInterface ProcessMapInterface
        {
            get
            {
                if (cmsProcessMapInterface == null)
                {
                    cmsProcessMapInterface = new CmsProcessMapInterface
                    {
                        Visible = false,
                        DUIMode = DUIMode.Runtime,
                        Dock = DockStyle.Fill,
                        IgnoreGradientSetting = IgnoreGradientSetting
                    };

                    #region Events that are forwarded outside of control from CmsProcessMapInterface

                    cmsProcessMapInterface.TitleUpdate += new EventHandler<NavigationTitleEventArgs>(cmsProcessMapInterface_TitleUpdate);
                    cmsProcessMapInterface.NavigateToHelpTopic += new EventHandler<HelplinkCommandEventArgs>(cmsProcessMapInterface_NavigateToHelpTopic);

                    cmsProcessMapInterface.ExternalShellCommand += new EventHandler<NavigationExternalShellEventArgs>(CmsShared_ExternalShellCommand);

                    // notice we use two different internal command event handlers, that is because the individual CommandEventArgs that
                    // come from the InterfaceMaps and ExplorerBars contain different information
                    cmsProcessMapInterface.InternalCommand += new EventHandler<InterfaceMapCommandEventArgs>(cmsProcessMapInterface_InternalCommand);
                    cmsProcessMapInterface.ReportCommand += new EventHandler<ReportCommandEventArgs>(cmsProcessMapInterface_ReportCommand);

                    cmsProcessMapInterface.MapLoaded += new EventHandler<NavigationGenericEventArgs>(cmsProcessMapInterface_MapLoaded);
                    cmsProcessMapInterface.PageRequest += new EventHandler<NavigationPageLinkEventArgs>(cmsProcessMapInterface_PageRequest);

                    // shared method with explorer bar
                    cmsProcessMapInterface.NavigateToMap += new EventHandler<CmsGenericNavigateToMapEventArgs>(NavigateToProcessInterfaceMap);

                    cmsProcessMapInterface.HostingControl = this;

                    #endregion

                    if (pnlProcessMap == null)
                        CreatePrimaryPanel();

                    pnlProcessMap.Controls.Add(cmsProcessMapInterface);
                    ModuleSettings.Instance.UseDoEvents = WaitControl.WaitActive;
                }
                return cmsProcessMapInterface;
            }
        }

        /// <summary>
        /// Returns a module integration object
        /// </summary>
        /// <value>
        /// The module integration control.
        /// </value>
        private CmsModuleIntegration ModuleIntegrationControl
        {
            get
            {
                if (cmsModuleIntegration == null)
                {
                    cmsModuleIntegration = new CmsModuleIntegration
                    {
                        Visible = false,
                        Dock = DockStyle.Fill,
                        IgnoreGradientSetting = IgnoreGradientSetting
                    };

                    pnlModuleInformation.Controls.Add(cmsModuleIntegration);
                }

                if (pnlModuleInformation == null)
                    CreatePrimaryPanel();

                return cmsModuleIntegration;
            }
        }

        /// <summary>
        /// Explorer Bar we want to show
        /// </summary>
        /// <value>
        /// The explorer bar.
        /// </value>
        private CmsExplorerBar ExplorerBar
        {
            get
            {
                if (cmsExplorerBar == null)
                {
                    cmsExplorerBar = new CmsExplorerBar
                    {
                        Visible = true,
                        Dock = DockStyle.Fill,
                        DUIMode = DUIMode.Runtime,

                        RecalculateLayoutOnResize = false
                    };

                    #region Events that don't go outside of OfficeHost ===========

                    cmsExplorerBar.IsCompressed += new EventHandler<ExBCompressionEventArgs>(CmsPrimaryEB_IsCompressed);
                    cmsExplorerBar.ShowReportControls += new EventHandler(cmsPrimaryEB_ShowReportControls);
                    cmsExplorerBar.ShowWorkflowControls += new EventHandler(cmsPrimaryEB_ShowWorkflowControls);
                    cmsExplorerBar.ReportPreview += new EventHandler<ReportCommandEventArgs>(cmsPrimaryEB_ReportPreview);

                    #endregion

                    #region Events that are forwarded outside of Control =========

                    cmsExplorerBar.CurrentFocusedItemChanged += new EventHandler<ExplorerBarFocusedItemChangedEventArgs>(CmsPrimaryEB_CurrentFocusedItemChanged);
                    cmsExplorerBar.ReportCommand += new EventHandler<ReportCommandEventArgs>(cmsPrimaryEB_ReportCommand);
                    cmsExplorerBar.NavigateToHelpTopic += new EventHandler<HelplinkCommandEventArgs>(cmsPrimaryEB_NavigateToHelpTopic);
                    cmsExplorerBar.InternalCommand += new EventHandler<ExplorerBarCommandEventArgs>(CmsPrimaryEB_InternalCommand);
                    cmsExplorerBar.ShowDefaultView += new EventHandler(CmsPrimaryEB_ShowDefaultView);
                    cmsExplorerBar.ShowDefaultControls += new EventHandler(cmsPrimaryEB_ShowDefaultControls);
                    cmsExplorerBar.ExternalShellCommand += new EventHandler<NavigationExternalShellEventArgs>(CmsShared_ExternalShellCommand);
                    cmsExplorerBar.MapLoaded += new EventHandler<NavigationGenericEventArgs>(CmsPrimaryEB_MapLoaded);
                    cmsExplorerBar.NavigateToMap += new EventHandler<CmsGenericNavigateToMapEventArgs>(NavigateToProcessInterfaceMap);
                    cmsExplorerBar.RequestServerData += new EventHandler<ServerDataEventArgs>(cmsPrimaryEB_RequestServerData);
                    cmsExplorerBar.RequestLookup += new EventHandler<LookupEventArgs>(cmsPrimaryEB_RequestLookup);

                    cmsExplorerBar.NoAccessRights += new EventHandler<ExplorerBarGenericEventArgs>(cmsExplorerBar_NoAccessRights);
                    cmsExplorerBar.FeatureUnavailable += new EventHandler<ExplorerBarGenericEventArgs>(cmsExplorerBar_FeatureUnavailable);
                    cmsExplorerBar.HostingControl = this;

                    #endregion

                    if (pnlExplorerBar == null)
                        CreatePrimaryPanel();

                    pnlExplorerBar.Controls.Add(cmsExplorerBar);
                    ModuleSettings.Instance.UseDoEvents = WaitControl.WaitActive;
                }
                return cmsExplorerBar;
            }
        }

        #endregion

        #region Extended Internal Data ===========================================

        private Panel pnlPrimary;
        private Panel pnlSecondary;

        private Panel pnlExplorerBar;
        private Panel pnlModuleInformation;
        private Panel pnlProcessMap;
        private CMSWaitControl waitControl;
        private CmsTitleBar cmsTitleBar1;

        private Splitter splitterHorizontal;
        private Splitter splitterVertical;

        private Color _secondaryColor1;
        private Color _secondaryColor2;
        private LinearGradientMode _secondaryLGMode;
        private float _secondarySigmaBell;

        #endregion

        #region Internal Property Data ===========================================

        private string xmlModuleIntegration;                        // xml module integration
        private ScrollPanelMessageFilter filter;                    // filter to capture mouse scroll wheel.
        private CmsOfficeHostSettings settings;                     // settings object
        private string officeHostInterfaceFile;                     // file name of settings object

        private Collection<string> pageNavigationStack;             // page navigation stack for forward and back of page events.
        private Dictionary<string, string> pageDescriptionStack;    // page description stack
        private int currentPageIndex;                               // current page index
        private string currentPageKey;                              // current page key name
        private string companyID;                                   // companyID

        #endregion

        #region Internal Data ====================================================

        // allow the user to select a file from the server
        private CmsPopup popupSqlLoader;                                            // Image picker
        private PopupSqlPicker popupSqlPicker;                                      // popup picker

        // allow the user to save the information to the server
        private CmsPopup popupSqlWriter;
        private PopupSqlPublisher popupSqlPublisher;

        private static int oldSplitX = 0;
        private int oldSplitPosition;                                               // original split position
        private bool fakeCompanyServerData = false;                                 // allow fake data in the control, useful for codes and batches
        private bool forcedMovement = false;                                        // forced movement
        private bool useHomeColorScheme = false;                                    // use the home color scheme

        private bool _IgnoreGradientSetting = Screen.PrimaryScreen.BitsPerPixel == 8 ||
                                              SystemInformation.TerminalServerSession;

        // DG.11.10.2010
        // controls responsible for user interaction - these have all been transferred to PRIVATE properties now
        private CmsReportPreview cmsReportPreview = null;
        private CmsReportDescription cmsReportDescription = null;
        private CmsExplorerBar cmsExplorerBar = null;
        private CmsModuleIntegration cmsModuleIntegration = null;

        private string _reportPreviewCaption = string.Empty;
        private string _processMapCaption = string.Empty;

        private bool _suspendSecurityUpdate;                                        // are we currently in a suspension state - this way only one synchronization fires

        #endregion
    }
}

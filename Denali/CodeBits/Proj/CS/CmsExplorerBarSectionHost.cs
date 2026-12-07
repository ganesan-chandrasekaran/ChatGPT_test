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

// Ignore Spelling: tmp lgb Ret

using CmsDenaliCommon;
using CmsDenaliUIControls.Events;
using CmsDenaliUIControls.Settings;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CmsDenaliUIControls.ExplorerBar
{
    /// <summary>
    /// This control is the hosting container for panes required for individual
    /// sections. Also includes splitter bars to manage individual areas.
    /// </summary>
    /// <remarks>
    /// 12.28.2009.DG - Too match the look and feel of Microsoft Office 2007
    /// this control is sent to a popup window when the explorer bar is in a
    /// compressed state
    /// </remarks>
    [ToolboxItem(false)]
    public partial class CmsExplorerBarSectionHost
        : Panel
    {
        #region Events ===========================================================

        /// <summary>
        /// Occurs when current focused item changed.
        /// </summary>
        public event EventHandler<ExplorerBarFocusedItemChangedEventArgs> CurrentFocusedItemChanged;
        /// <summary>
        /// Occurs when report preview.
        /// </summary>
        public event EventHandler<ReportCommandEventArgs> ReportPreview;
        /// <summary>
        /// Occurs when report command.
        /// </summary>
        public event EventHandler<ReportCommandEventArgs> ReportCommand;

        /// <summary>
        /// Occurs when navigation map show.
        /// </summary>
        public event EventHandler<CmsGenericNavigateToMapEventArgs> NavigationMapShow;
        /// <summary>
        /// Occurs when show default view.
        /// </summary>
        public event EventHandler ShowDefaultView;
        /// <summary>
        /// Occurs when show default controls.
        /// </summary>
        public event EventHandler ShowDefaultControls;
        /// <summary>
        /// Occurs when internal command.
        /// </summary>
        public event EventHandler<ExplorerBarCommandEventArgs> InternalCommand;
        /// <summary>
        /// Occurs when navigate to help topic.
        /// </summary>
        public event EventHandler<HelplinkCommandEventArgs> NavigateToHelpTopic;
        /// <summary>
        /// Occurs when show context menu.
        /// </summary>
        public event EventHandler<ExBShowContextMenuEventArgs> ShowContextMenu;
        /// <summary>
        /// Occurs when execute default context menu.
        /// </summary>
        public event EventHandler<ExBShowContextMenuEventArgs> ExecuteDefaultContextMenu;
        /// <summary>
        /// Occurs when external shell command.
        /// </summary>
        public event EventHandler<NavigationExternalShellEventArgs> ExternalShellCommand;

        // fires off a request batches, codes, or master items from the system
        /// <summary>
        /// Occurs when request server data.
        /// </summary>
        public event EventHandler<ServerDataEventArgs> RequestServerData;
        /// <summary>
        /// Occurs when request lookup.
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
        /// Primary constructor for the object
        /// </summary>
        public CmsExplorerBarSectionHost()
        {
            //InitializeComponent();

            // set control styles
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);

            // on the first instance of the control coming up we need to graphicsHandle setting the height
            // of the panes regardless of what the setting is - this get's set to false after the first
            // resizing of the host control.
            overrideRecalculateLayoutOnResize = true;

            // collection management
            panes = new Collection<CmsExplorerBarSectionPane>();
            sizeDefault = new Size(48, 48);
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.Control" />
        /// and its child controls and optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing">
        /// <see langword="true" /> to release both managed and unmanaged resources;
        /// <see langword="false" /> to release only unmanaged resources.
        /// </param>
        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                if (panes != null && panes.Count > 0)
                {
                    foreach (var pane in panes)
                    {
                        pane.Dispose();
                    }
                }
                //if (xmlPanes != null && xmlPanes.Count > 0)
                //{
                //    foreach (CmsExplorerBarXmlPane xmlPane in xmlPanes)
                //    {
                //       xmlPane.Dispose();
                //    }
                //}

                xmlPanes = null;

                explorerBar = null;
                corporateImage = null;

                if (bmpDefault != null)
                {
                    bmpDefault.Dispose();
                    bmpDefault = null;
                }
            }

            base.Dispose(disposing);
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// If no controls exist in the pane, just draw the Image that is provided in
        /// the center of the control
        /// </summary>
        /// <value>
        /// The corporate image.
        /// </value>
        public string CorporateImage
        {
            get => corporateImage;
            set
            {
                corporateImage = value;
                Invalidate();
            }
        }

        /// <summary>
        /// CompanyID value
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public string CompanyId { get; set; }

        /// <summary>
        /// The root parent control that contains the section host
        /// </summary>
        /// <value>
        /// The explorer bar.
        /// </value>
        public CmsExplorerBar ExplorerBar
        {
            get => explorerBar;
            set
            {
                if (value != explorerBar)
                    explorerBar = value;
            }
        }

        /// <summary>
        /// One id for the section host that matches the id for each button in
        /// the explorer bar
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public Guid Id
        {
            get
            {
                if (id == null)
                    id = Guid.NewGuid();

                return id;
            }
            set => id = value;
        }

        /// <summary>
        /// Creates the panes that are required
        /// </summary>
        /// <value>
        /// The XML panes.
        /// </value>
        public Collection<CmsExplorerBarXmlPane> XmlPanes =>
            xmlPanes;

        /// <summary>
        /// a collection of panes that has been created
        /// </summary>
        public Collection<CmsExplorerBarSectionPane> Panes =>
            panes;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is compressing.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is compressing; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompressing { get; set; }

        /// <summary>
        /// Parent control so we can get back to the primary parent that is hosting
        /// everything - this is necessary so we can load data from the server
        /// </summary>
        public new CmsExplorerBar Parent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [recalculate layout on resize].
        /// </summary>
        /// <value>
        ///   <c>true</c> if recalculate layout on resize; otherwise, <c>false</c>.
        /// </value>
        public bool RecalculateLayoutOnResize { get; set; }

        /// <summary>
        /// Is the host to be shown in a slider.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is hosted in slider; otherwise, <c>false</c>.
        /// </value>
        public bool IsHostedInSlider { get; set; }

        /// <summary>
        /// The popup window to use to host the section in if the user has collapsed
        /// the explorer bar.
        /// </summary>
        /// <value>
        /// The slider host.
        /// </value>
        public CmsPopup SliderHost { get; set; }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Send a message through the Explorer bar to whatever node is specified
        /// with the node id in question.
        /// </summary>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <remarks>
        /// Message forwarded by CmsOfficeHost
        /// </remarks>
        public void UpdateBatches(
            string xml,
            string nodeID)
        {
            // locate the pane that has the node
            // if pane found send the information to the pane
        }

        /// <summary>
        /// Send a message through the Explorer bar to whatever node is specified
        /// with the nodeID in question
        /// </summary>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <remarks>
        /// Message forwarded by CmsOfficeHost
        /// </remarks>
        public void UpdateCodes(
            string xml,
            string nodeID)
        {
            // locate the node that has the information
            // parse out the information
        }

        /// <summary>
        /// Synchronizes the external interfaces.
        /// </summary>
        public void SynchronizeExternalInterfaces()
        {
            if (Panes != null && Panes.Count > 0)
                foreach (var pane in Panes)
                    pane.SynchronizeExternalInterfaces();
        }

        /// <summary>
        /// Synchronize elements with values from the security settings
        /// </summary>
        public void SynchronizeSecuritySettingsWithCurrentSettings()
        {
            if (Panes != null && Panes.Count > 0)
                foreach (var pane in Panes)
                    pane.SynchronizeSecuritySettingsWithCurrentSettings();
        }

        /// <summary>
        /// Add a pane to the collection
        /// </summary>
        /// <param name="pane">The pane.</param>
        private void AddPane(
            CmsExplorerBarSectionPane pane)
        {
            panes.Add(pane);
            UpdatePanePlacement();
        }

        /// <summary>
        /// Sets the collection of xmlPanes equal to whatever is passed
        /// </summary>
        /// <param name="value">Panes to add to control</param>
        /// <remarks>
        /// This function is required to avoid error CA2227 from fxCop. Collections should
        /// be read-only.
        /// </remarks>
        public void SetPanes(
            Collection<CmsExplorerBarXmlPane> value) =>
            xmlPanes = value;

        /// <summary>
        /// Refresh all of the panes that are control by this sectionHost.
        /// </summary>
        public void RefreshPanes()
        {
            // walk through each pane individually and access it's refreshData method.
            foreach (var pane in panes)
                pane.RefreshData();
        }

        /// <summary>
        /// Creates the panes from whatever is stored in the XmlPanes _property
        /// </summary>
        public void CreatePanesFromXml()
        {
            foreach (var xmlPane in xmlPanes)
            {
                var pane = CreatePanesFromXml(xmlPane);
                if (pane != null)
                {
                    AddPane(pane);
                    pane.RefreshData();
                }
            }
        }

        /// <summary>
        /// Creates the panes from whatever is stored in the XmlPanes _property
        /// </summary>
        /// <param name="xmlPane">The XML pane.</param>
        /// <returns></returns>
        public CmsExplorerBarSectionPane CreatePanesFromXml(
            CmsExplorerBarXmlPane xmlPane)
        {
            CmsExplorerBarSectionPane pane = null;
            CmsExplorerBarSectionPane tmpPane = null;
            try
            {
                tmpPane = new CmsExplorerBarSectionPane();
                // wire up the events coming from the pane
                tmpPane.CurrentFocusedItemChanged += new EventHandler<ExplorerBarFocusedItemChangedEventArgs>(pane_CurrentFocusedItemChanged);
                tmpPane.ReportPreview += new EventHandler<ReportCommandEventArgs>(pane_ReportPreview);
                tmpPane.ReportCommand += new EventHandler<ReportCommandEventArgs>(pane_ReportCommand);
                tmpPane.NavigateToMap += new EventHandler<CmsGenericNavigateToMapEventArgs>(pane_NavigationMapShow);
                tmpPane.ShowDefaultView += new EventHandler(pane_ShowDefaultView);
                tmpPane.ShowDefaultControls += new EventHandler(pane_ShowDefaultControls);
                tmpPane.InternalCommand += new EventHandler<ExplorerBarCommandEventArgs>(pane_InternalCommand);
                tmpPane.NavigateToHelpTopic += new EventHandler<HelplinkCommandEventArgs>(pane_NavigateToHelpTopic);
                tmpPane.ShowContextMenu += new EventHandler<ExBShowContextMenuEventArgs>(pane_ShowContextMenu);
                tmpPane.ExecuteDefaultContextMenu += new EventHandler<ExBShowContextMenuEventArgs>(pane_ExecuteDefaultContextMenu);
                tmpPane.ExternalShellCommand += new EventHandler<NavigationExternalShellEventArgs>(pane_ExternalShellCommand);
                tmpPane.RequestServerData += new EventHandler<ServerDataEventArgs>(pane_RequestServerData);
                tmpPane.RequestLookup += new EventHandler<LookupEventArgs>(pane_RequestLookup);

                tmpPane.FeatureUnavailable += new EventHandler<ExplorerBarGenericEventArgs>(pane_FeatureUnavailable);
                tmpPane.NoAccessRights += new EventHandler<ExplorerBarGenericEventArgs>(pane_NoAccessRights);

                tmpPane.Parent = Parent;
                tmpPane.Caption = xmlPane.Caption;
                tmpPane.CaptionFont = xmlPane.CaptionFont;
                tmpPane.PaneType = xmlPane.PaneType;
                tmpPane.DataType = xmlPane.DataType;
                tmpPane.PaneAutoFill = xmlPane.PaneAutoFill;

                if ((xmlPane.PaneType == PaneType.ListView ||
                        xmlPane.PaneType == PaneType.ListBox ||
                        xmlPane.PaneType == PaneType.RichTextBox)
                        && (xmlPane.PaneAutoFill != PaneAutofill.Server))
                {
                    // OVERRIDE THE REFRESH BUTTON, IT JUST DOESN'T MAKE SENSE to have it on no matter what the user said
                    tmpPane.AllowRefreshData = false;
                }
                else
                    tmpPane.AllowRefreshData = xmlPane.AllowRefresh;

                tmpPane.AutoExpandChildren = xmlPane.AutoExpandChildren;                       // if datatype is a server type, autoExpand the node.

                if (xmlPane.Color1.Name == "0" && xmlPane.Color2.Name == "0" && xmlPane.ColorFont.Name == "0")
                {
                    xmlPane.Color1 = SystemColors.ActiveCaption;
                    xmlPane.Color2 = SystemColors.InactiveCaption;
                    xmlPane.ColorFont = SystemColors.ActiveCaptionText;
                }

                tmpPane.Color1 = xmlPane.Color1;
                tmpPane.Color2 = xmlPane.Color2;
                tmpPane.CaptionColor = xmlPane.ColorFont;
                tmpPane.ParentNodeCaption = xmlPane.ParentNodeCaption;
                tmpPane.DefaultImage = xmlPane.DefaultImage;
                tmpPane.DefaultSelectedImage = xmlPane.DefaultSelectedImage;
                tmpPane.SetItemNodeList(xmlPane.ItemNodeList);

                pane = tmpPane;
                tmpPane = null;
            }
            finally
            {
                tmpPane?.Dispose();
            }
            return pane;
        }

        /// <summary>
        /// Reset the control back to an empty state
        /// </summary>
        public void ResetControl()
        {
            Controls.Clear();
            panes.Clear();
        }

        /// <summary>
        /// Returns the maximum text width required for text in the control.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        /// Only applicable for ListViews and tree controls
        /// </remarks>
        public int MaximumRequiredPaneWidth()
        {
            var maxWidth = 0;
            foreach (var pane in panes)
            {
                var width = pane.WidestRequiredText();
                if (width > maxWidth)
                    maxWidth = width;
            }
            return maxWidth;
        }

        /// <summary>
        /// Converts to string.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString() =>
            $"Panes = {Panes.Count}, Id = '{Id}'";

        #endregion

        #region Protected Overrides ==============================================

        /// <summary>
        /// Paint the background
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
        /// <exception cref="System.ArgumentNullException">e</exception>
        protected override void OnPaintBackground(
            PaintEventArgs e)
        {
            if (e == null) throw new ArgumentNullException("e");
            base.OnPaintBackground(e);
            var graphicsHandle = e.Graphics;
            var rect = ClientRectangle;

            using (var lgb = new LinearGradientBrush(ClientRectangle,
                    SystemColors.ActiveCaption, SystemColors.InactiveCaption, LinearGradientMode.ForwardDiagonal))
            {
                graphicsHandle.FillRectangle(lgb, rect);

                if (bmpDefault == null && !string.IsNullOrEmpty(CorporateImage))
                    bmpDefault = CmsSharedMethods.ThumbnailImage(CorporateImage, sizeDefault);

                if (bmpDefault != null)
                    graphicsHandle.DrawImage(bmpDefault, GetCorporateImageOffset());
            }
        }

        /// <summary>
        /// Paint the control
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
        protected override void OnPaint(
            PaintEventArgs e)
        {
#if DEBUG && MYTEST
            Rectangle rc1 = this.ClientRectangle;
            Graphics graphicsHandle = e.Graphics;
            StringFormat sf = CMSharedMethods.StringRequirements(CaptionAlign.TopCenter);

            string caption = ID.ToString();
            graphicsHandle.DrawString(caption,
                new Font(DEFAULT_FONT_NAME, 9.25f, FontStyle.Regular),
                Brushes.Snow,
                rc1,
                sf);
#endif
            base.OnPaint(e);
        }

        /// <summary>
        /// Resize the window
        /// </summary>
        /// <param name="eventArgs">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected override void OnResize(
            EventArgs eventArgs)
        {
            ResizePanes();
            base.OnResize(eventArgs);
        }

        #endregion

        #region ON_XXX events ====================================================

        /// <summary>
        /// Message to say the user does not have access rights to a particular feature they
        /// are trying to access.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs"/> instance containing the event data.</param>
        private void OnNoAccessRights(
            ExplorerBarGenericEventArgs e)
        {
            if (NoAccessRights != null)
                NoAccessRights(this, e);
        }

        /// <summary>
        /// Feature is currently unavailable, could be due to module not being installed, etc.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs"/> instance containing the event data.</param>
        private void OnFeatureUnavailable(
            ExplorerBarGenericEventArgs e)
        {
            if (FeatureUnavailable != null)
                FeatureUnavailable(this, e);
        }

        /// <summary>
        /// Raises the <see cref="E:RequestServerData" /> event.
        /// </summary>
        /// <param name="e">The <see cref="ServerDataEventArgs"/> instance containing the event data.</param>
        private void OnRequestServerData(
            ServerDataEventArgs e)
        {
            if (RequestServerData != null)
                RequestServerData(this, e);
        }

        /// <summary>
        /// Request a lookup from the user.
        /// </summary>
        /// <param name="e">The <see cref="LookupEventArgs"/> instance containing the event data.</param>
        private void OnRequestLookup(
            LookupEventArgs e)
        {
            if (RequestLookup != null)
                RequestLookup(this, e);
        }

        /// <summary>
        /// Raises the <see cref="E:ExternalShellCommand" /> event.
        /// </summary>
        /// <param name="e">The <see cref="NavigationExternalShellEventArgs"/> instance containing the event data.</param>
        private void OnExternalShellCommand(
            NavigationExternalShellEventArgs e)
        {
            if (ExternalShellCommand != null)
                ExternalShellCommand(this, e);
        }

        /// <summary>
        /// Current focused item changed method.
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarFocusedItemChangedEventArgs"/> instance containing the event data.</param>
        private void OnCurrentFocusedItemChanged(
            ExplorerBarFocusedItemChangedEventArgs e)
        {
            if (CurrentFocusedItemChanged != null)
                CurrentFocusedItemChanged(this, e);
        }

        /// <summary>
        /// User wants to preview a report on screen
        /// </summary>
        /// <param name="e">The <see cref="ReportCommandEventArgs"/> instance containing the event data.</param>
        private void OnReportPreview(
            ReportCommandEventArgs e)
        {
            if (ReportPreview != null)
                ReportPreview(this, e);
        }

        /// <summary>
        /// User wants to execute a report
        /// </summary>
        /// <param name="e">The <see cref="ReportCommandEventArgs"/> instance containing the event data.</param>
        private void OnReportCommand(
            ReportCommandEventArgs e)
        {
            if (ReportCommand != null)
                ReportCommand(this, e);
        }

        /// <summary>
        /// User wants to show a navigation map in the hosting control
        /// </summary>
        /// <param name="e">The <see cref="CmsGenericNavigateToMapEventArgs"/> instance containing the event data.</param>
        private void OnNavigationMapShow(
            CmsGenericNavigateToMapEventArgs e)
        {
            if (NavigationMapShow != null)
                NavigationMapShow(this, e);
        }

        /// <summary>
        /// Shows the default view for the explorer bar
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnShowDefaultView(
            EventArgs e)
        {
            if (ShowDefaultView != null)
                ShowDefaultView(this, e);
        }

        /// <summary>
        /// Show the default controls on the computer
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void OnShowDefaultControls(
            EventArgs e)
        {
            if (ShowDefaultControls != null)
                ShowDefaultControls(this, e);
        }

        /// <summary>
        /// Raise an internal command event
        /// </summary>
        /// <param name="e">The <see cref="ExplorerBarCommandEventArgs"/> instance containing the event data.</param>
        private void OnInternalCommand(
            ExplorerBarCommandEventArgs e)
        {
            if (InternalCommand != null)
                InternalCommand(this, e);
        }

        /// <summary>
        /// User would like to see whatever help topic is defined.
        /// </summary>
        /// <param name="e">The <see cref="HelplinkCommandEventArgs"/> instance containing the event data.</param>
        private void OnNavigateToHelpTopic(
            HelplinkCommandEventArgs e)
        {
            if (NavigateToHelpTopic != null)
                NavigateToHelpTopic(this, e);
        }

        /// <summary>
        /// Show a context menu for an individual node in the pane.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs"/> instance containing the event data.</param>
        /// <remarks>
        /// We need to maintain the sender that got us here, that way we can calculate
        /// the offset coordinates for an object.
        /// </remarks>
        private void OnShowContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e)
        {
            if (ShowContextMenu != null)
                ShowContextMenu(sender, e);
        }

        /// <summary>
        /// If a node is clicked that has a context menu attached to it,
        /// this will cause the system to scan through the context menu
        /// attached to the type of node and execute.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs"/> instance containing the event data.</param>
        private void OnExecuteDefaultContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e)
        {
            if (ExecuteDefaultContextMenu != null)
                ExecuteDefaultContextMenu(sender, e);
        }

        #endregion

        #region Bubble Up Events =================================================

        /// <summary>
        /// Forward the NoAccessRights up through the system
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs"/> instance containing the event data.</param>
        private void pane_NoAccessRights(
            object sender,
            ExplorerBarGenericEventArgs e) =>
            OnNoAccessRights(e);

        /// <summary>
        /// Forward the FeatureUnavailable up through the system
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarGenericEventArgs"/> instance containing the event data.</param>
        private void pane_FeatureUnavailable(
            object sender,
            ExplorerBarGenericEventArgs e) =>
            OnFeatureUnavailable(e);

        /// <summary>
        /// Handles the RequestServerData event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ServerDataEventArgs" /> instance containing the event data.</param>
        /// <remarks>
        /// These events come from the pane - we don't do anything here to graphicsHandle the event only
        /// forward them up to the hosting control - next in the queue is the CmsExplorerBar
        /// </remarks>
        private void pane_RequestServerData(
            object sender,
            ServerDataEventArgs e) =>
            OnRequestServerData(e);

        /// <summary>
        /// Handles the RequestLookup event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="LookupEventArgs" /> instance containing the event data.</param>
        private void pane_RequestLookup(
            object sender,
            LookupEventArgs e) =>
            OnRequestLookup(e);

        /// <summary>
        /// Handles the ExternalShellCommand event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="NavigationExternalShellEventArgs" /> instance containing the event data.</param>
        private void pane_ExternalShellCommand(
            object sender,
            NavigationExternalShellEventArgs e) =>
            OnExternalShellCommand(e);

        /// <summary>
        /// An item received focus on one of the hosted controls within the pane.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarFocusedItemChangedEventArgs" /> instance containing the event data.</param>
        private void pane_CurrentFocusedItemChanged(
            object sender,
            ExplorerBarFocusedItemChangedEventArgs e) =>
            OnCurrentFocusedItemChanged(e);

        /// <summary>
        /// User wants to create a report, we really only have report idle information here to process it from
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs"/> instance containing the event data.</param>
        private void pane_ReportCommand(
            object sender,
            ReportCommandEventArgs e) =>
            OnReportCommand(e);

        /// <summary>
        /// Handles the ReportPreview event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ReportCommandEventArgs" /> instance containing the event data.</param>
        private void pane_ReportPreview(
            object sender,
            ReportCommandEventArgs e) =>
            OnReportPreview(e);

        /// <summary>
        /// Handles the NavigationMapShow event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CmsGenericNavigateToMapEventArgs" /> instance containing the event data.</param>
        private void pane_NavigationMapShow(
            object sender,
            CmsGenericNavigateToMapEventArgs e) =>
            OnNavigationMapShow(e);

        /// <summary>
        /// Handles the InternalCommand event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExplorerBarCommandEventArgs" /> instance containing the event data.</param>
        private void pane_InternalCommand(
            object sender,
            ExplorerBarCommandEventArgs e) =>
            OnInternalCommand(e);

        /// <summary>
        /// Handles the NavigateToHelpTopic event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="HelplinkCommandEventArgs" /> instance containing the event data.</param>
        private void pane_NavigateToHelpTopic(
            object sender,
            HelplinkCommandEventArgs e) =>
            OnNavigateToHelpTopic(e);

        /// <summary>
        /// Handles the ShowDefaultView event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void pane_ShowDefaultView(
            object sender,
            EventArgs e) =>
            OnShowDefaultView(e);

        /// <summary>
        /// Show the default controls
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void pane_ShowDefaultControls(
            object sender,
            EventArgs e) =>
            OnShowDefaultControls(e);

        /// <summary>
        /// Show the context menu for a particular node
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs" /> instance containing the event data.</param>
        private void pane_ShowContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e)
        {
            // if the host control is in a slider then turn off the AutoClose functionality
            // of the slider so the user can click on a context menu item without closing
            // the slider prematurely - by default this value is false.
            if (IsHostedInSlider && SliderHost != null)
                e.DisableAutoClose = true;

            OnShowContextMenu(sender, e);
        }

        /// <summary>
        /// Handles the ExecuteDefaultContextMenu event of the pane control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs" /> instance containing the event data.</param>
        private void pane_ExecuteDefaultContextMenu(
            object sender,
            ExBShowContextMenuEventArgs e) =>
            OnExecuteDefaultContextMenu(sender, e);

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Initializes the settings for the host
        /// </summary>
        private void InitializeSettings() =>
            Id = Guid.NewGuid();

        /// <summary>
        /// Resize the panes based on the optimum height of the control.
        /// </summary>
        private void ResizePanes()
        {
            // if this code is not ran the docking nature of the controls in the section
            // host will take care of resizing the
            if (RecalculateLayoutOnResize ||
                overrideRecalculateLayoutOnResize)
            {
                var optimumHeight = GetOptimumHeight();
                foreach (var pane in panes)
                    pane.Height = optimumHeight;

                // just in case - make sure there is not an instance where the window get's
                // resized before the panes are created.
                if (panes.Count > 0)
                    overrideRecalculateLayoutOnResize = false;
            }
        }

        /// <summary>
        /// Update the pane placement for the controls.
        /// </summary>
        /// <remarks>
        /// When panes are placed into the control we also include splitter bars
        /// so the user can size the individual pane according to their own requirements
        /// </remarks>
        private void UpdatePanePlacement()
        {
            // this resets the dock style of all the pane controls
            // and resets the dock style
            for (var x = Controls.Count - 1; x >= 0; x--)
            {
                var control = Controls[x];
                if (control is CmsExplorerBarSectionPane)
                {
                    control.Dock = DockStyle.None;
                    Controls.Remove(control);
                }

                if (control is Splitter)
                    Controls.Remove(control);
            }

            // finally walk through the panes collection and add the pane into the
            // controls collection as required.
            var paneCount = panes.Count;
            if (paneCount == 1)
            {
                panes[0].Dock = DockStyle.Fill;
                Controls.Add(panes[0]);
            }
            else
            {
                // walk through the individual controls in reverse order
                // so everything is drawn proper
                for (var x = panes.Count - 1; x >= 0; x--)
                {
                    var pane = panes[x];
                    if (x != paneCount - 1)
                    {
                        Splitter splitter = null;
                        Splitter tmpSplitter = null;
                        try
                        {
                            tmpSplitter = new Splitter
                            {
                                //splitter.BackColor = SystemColors.MenuHighlight;
                                // 06.21.10 DG - Modified so splitter color is updated to match what user has specified
                                BackColor = pane.Color1,

                                Dock = DockStyle.Top,
                                Height = Constants.SPLITTERHEIGHT
                            };

                            splitter = tmpSplitter;
                            tmpSplitter = null;
                        }
                        finally
                        {
                            tmpSplitter?.Dispose();
                        }
                        if (splitter != null)
                            Controls.Add(splitter);

                        // just add the pane in and place it at the top
                        pane.Dock = DockStyle.Top;
                        pane.Height = GetOptimumHeight();
                        Controls.Add(pane);
                    }
                    else
                    {
                        pane.Dock = DockStyle.Fill;
                        Controls.Add(pane);
                    }
                }
            }
        }

        /// <summary>
        /// Returns the Image offset for the control
        /// </summary>
        /// <returns></returns>
        private Point GetCorporateImageOffset()
        {
            var ptRetValue = new Point(0, 0)
            {
                X = Convert.ToInt16(Width / 2 - sizeDefault.Width / 2),
                Y = Convert.ToInt16(Height / 2 - sizeDefault.Height / 2)
            };

            return ptRetValue;
        }

        /// <summary>
        /// Returns the optimum height of a pane based on the available space in the control
        /// </summary>
        /// <returns></returns>
        private int GetOptimumHeight()
        {
            var retValue = 0;
            if (panes.Count == 0)
                return retValue;

            try
            {
                var splitterHeight = (panes.Count - 1) * Constants.SPLITTERHEIGHT;
                retValue = Convert.ToInt16((ClientRectangle.Height - splitterHeight) / panes.Count);

                // the minimum number of pixels required for height manipulation - titlebar height
                if (retValue < 26)
                    retValue = 26;

            }
            catch (InvalidProgramException ex)
            {
                Debug.WriteObject(ex);
            }

            return retValue;
        }

        #endregion

        #region Internal Data ====================================================

        private CmsExplorerBar explorerBar = null;                              // the parent that hosts the control
        private string corporateImage;                                          // if there are no panes - draw this instead
        private Collection<CmsExplorerBarSectionPane> panes;                    // pane collection
        private Collection<CmsExplorerBarXmlPane> xmlPanes;                     // XMP Panes

        private bool overrideRecalculateLayoutOnResize;
        private Bitmap bmpDefault;                                              // bitmap for the section host
        private Size sizeDefault;                                               // default size for the icon
        private Guid id;

        #endregion
    }
}

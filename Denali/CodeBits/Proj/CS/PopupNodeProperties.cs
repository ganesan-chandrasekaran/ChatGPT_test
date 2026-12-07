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
 ******************************************************************************/

// Ignore Spelling: Popups tmp enu

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Windows.Forms;
using CMGraphics;
using CmsDenaliCommon;
using CmsDenaliUIControls.Publishing;
using CmsDenaliUIControls.Settings;

namespace CmsDenaliUIControls.Popups
{
    /// <summary>
    /// Popup that allows the user to edit the properties of a node
    /// </summary>
    [ToolboxItem(false)]
    public partial class PopupNodeProperties
        : UserControl
    {
        #region Properties =======================================================

        /// <summary>
        /// The object that is being edited
        /// </summary>
        /// <value>
        /// The item node.
        /// </value>
        public CmsExplorerBarXmlItemNode ItemNode
        {
            get => itemNode;
            set
            {
                itemNode = value;
                SetFormFromNode();
            }
        }

        #endregion

        #region CTOR =============================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupNodeProperties"/> class.
        /// </summary>
        public PopupNodeProperties()
        {
            InitializeComponent();
            InitializeSettings();
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Disable controls and force the user to only allow grouped node settings
        /// </summary>
        /// <param name="enabled">if set to <c>true</c> enabled.</param>
        public void EnableGroupControls(
            bool enabled)
        {
            cboNodeType.Enabled = enabled;
            pnlGroup.Enabled = enabled;
            cboNodeType.Enabled = enabled;

            NodeType nodeType = ItemNode.NodeType;
            if (nodeType == NodeType.NoAction)
                cboNodeType.Text = NodeType.NoAction.ToString();
        }

        #endregion

        #region Overridden Methods ===============================================

        /// <summary>
        /// Processes Windows messages.
        /// </summary>
        /// <param name="m">The Windows <see cref="T:System.Windows.Forms.Message" /> to process.</param>
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
        protected override void WndProc(
            ref Message m)
        {
            if (Parent != null)
                if ((Parent as CmsPopup).ProcessResizing(m))
                    return;

            base.WndProc(ref m);
        }

        #endregion

        #region Object Manipulation ==============================================

        /// <summary>
        /// Load up whatever url path is specified.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnTestLink_Click(
            object sender,
            EventArgs e) =>
            CmsSharedMethods.LoadUrlPath(txtUrl.Text);

        /// <summary>
        /// User says ok, save the form
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnOK_Click(
            object sender,
            EventArgs e)
        {
            SetNodeFromForm();
            CloseForm();
        }

        /// <summary>
        /// just cancel the form, save NO changes
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnCancel_Click(
            object sender,
            EventArgs e) =>
            CloseForm();

        /// <summary>
        /// just cancel the form, save NO changes
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnClose_Click(
            object sender,
            EventArgs e) =>
            CloseForm();

        /// <summary>
        /// Handles the Click event of the btnDefaultImage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnDefaultImage_Click(
            object sender,
            EventArgs e)
        {
            fieldID = enuFieldID.DefaultImage;
            if (rdoDefaultImageDrive.Checked)
                SelectImageFileFromHarddrive(txtDefaultImage.Text);
            else
                ShowPopupImagePicker(txtDefaultImage.Text);
        }

        /// <summary>
        /// Handles the Click event of the btnSelectedDefault control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnSelectedDefault_Click(
            object sender,
            EventArgs e)
        {
            fieldID = enuFieldID.SelectedImage;

            if (rdoSelectedImageDrive.Checked)
                SelectImageFileFromHarddrive(txtSelectedDefaultImage.Text);
            else
                ShowPopupImagePicker(txtSelectedDefaultImage.Text);
        }

        /// <summary>
        /// Handles the Click event of the btnShellEB control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnShellEB_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string oldFileName = txtShellEP.Text;
                string fileName = CmsSharedMethods.PickObjectFromHardDrive(
                    oldFileName,
                    CmsLinqServer.FilteredFileExtensions(CmsFileObjectType.Other, true),
                    "Select a file to execute on click event",
                    ".exe");

                txtShellEP.Text = fileName;
                UpdateShellImage();
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteObject(ex);
            }
        }

        /// <summary>
        /// Handles the Leave event of the txtUrl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void txtUrl_Leave(
            object sender,
            EventArgs e) =>
            ValidateWebSiteStatus(txtUrl.Text);

        /// <summary>
        /// Populate the text field with whatever value the user wants to be assigned
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ToolStripDropDownClosedEventArgs"/> instance containing the event data.</param>
        private void popupImagePicker_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            if (fieldID == enuFieldID.DefaultImage)
            {
                _iiDefault = PopupSqlPicker.ImageInfo;
                txtDefaultImage.Text = PopupSqlPicker.FileName;
            }
            else
            {
                _iiSelected = PopupSqlPicker.ImageInfo;
                txtSelectedDefaultImage.Text = PopupSqlPicker.FileName;
            }
            SetPreviewImage();
        }

        /// <summary>
        /// Node Type combo box selection changed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cboNodeType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            NodeType nt = (NodeType)Enum.Parse(typeof(NodeType), cboNodeType.Text);

            // for simplicity on coding just hide everything, it happens so fast between
            // the time we hide and the time we show - this works fine.
            pnlHelplink.Visible = false;
            pnlHyperlink.Visible = false;
            pnlGroup.Visible = false;
            pnlCmsInternalCommand.Visible = false;
            pnlDefaultView.Visible = false;
            pnlNavigatorMap.Visible = false;
            pnlNoAction.Visible = false;
            pnlReport.Visible = false;
            pnlShellCommand.Visible = false;
            lblGroupNodeWarning.Visible = false;

            Panel pnl = null;
            switch (nt)
            {
                case NodeType.CmsInternalCommand:
                    pnl = pnlCmsInternalCommand;
                    break;
                case NodeType.DefaultView:
                    pnl = pnlDefaultView;
                    break;
                case NodeType.Group:
                    pnl = pnlGroup;
                    lblGroupNodeWarning.Visible = true;
                    break;
                case NodeType.ProcessInterfaceMap:
                    pnl = pnlNavigatorMap;
                    break;
                case NodeType.NoAction:
                    pnl = pnlNoAction;
                    break;
                case NodeType.Report:
                    cboReport_SelectedIndexChanged(this, EventArgs.Empty);
                    pnl = pnlReport;
                    break;
                case NodeType.ShellCommand:
                    pnl = pnlShellCommand;
                    break;
                case NodeType.Hyperlink:
                    pnl = pnlHyperlink;
                    break;
                case NodeType.Helplink:
                    pnl = pnlHelplink;
                    break;
            }

            // graphicsHandle the placement of the pane into the proper positioning
            Point pt = new Point(0, 47);
            if (pnl != null)
            {
                pnl.Parent = tpNodeType;
                pnl.Visible = true;
                pnl.Location = pt;
                pnl.Size = new Size(604, 325);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cboFilterCommandSet control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cboFilterCommandSet_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            PopulateCommandInfo(cboFilterCommandSet.Text);

        /// <summary>
        /// User wants to populate the node with data coming from the server.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void chkPopulateWithServerData_CheckedChanged(
            object sender,
            EventArgs e)
        {
            bool enabled = chkPopulateWithServerData.Checked;

            lblDataType.Enabled = enabled;
            cboDataType.Enabled = enabled;
            chkAllowRefreshAtNode.Enabled = enabled;
        }

        /// <summary>
        /// Handles the Click event of the btnProcessMapSelect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnProcessMapSelect_Click(
            object sender,
            EventArgs e)
        {
            if (rdoProcessInterfaceMapDrive.Checked)
            {
                // show harddrive navigation
                string fileName = CmsSharedMethods.PickObjectFromHardDrive(
                    txtProcessMapInterface.Text,
                    CmsSharedMethods.FilterMapXmlFiles(),
                    "Select Process Interface Map",
                    ".xml");
                txtProcessMapInterface.Text = fileName;
            }
            else
            {
                // popup sql picker here.
            }
        }

        /// <summary>
        /// check all the modules
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnCheckAll_Click(
            object sender,
            EventArgs e) =>
            CmsSharedMethods.CheckAllCheckedListBoxItems(checkedListModules);

        /// <summary>
        /// Handles the Click event of the btnUncheckAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnUncheckAll_Click(
            object sender,
            EventArgs e) =>
            CmsSharedMethods.ResetCheckedListBox(checkedListModules);

        /// <summary>
        /// update the Image for the object.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rdoUseShellIcon_CheckedChanged(
            object sender,
            EventArgs e)
        {
            // reposition the picture box to the proper location based on what user opted
            pctShellImage.Top = rdoUseShellIcon.Checked ? rdoUseShellIcon.Top : rdoShellUDI.Top;

            UpdateShellImage();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cboReport control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cboReport_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            DenaliUIObject dui = null;
            try
            {
                Reports selectedReport = cboReport.SelectedItem as Reports;
                if (selectedReport != null)
                {
                    lblReportDescription.Text = selectedReport.Description;
                    if (!string.IsNullOrEmpty(selectedReport.ImageFile) && (selectedReport.ImageFile != "<not defined>"))
                    {
                        dui = new DenaliUIObject(selectedReport.ImageFile, CmsFileObjectType.ReportImage, "", DUIMode.PublishDesign);
                        dui.PublishToLocalOrNetworked(false);
                        var directory = SystemSettings.DefaultPublishFromServerDirectory;
                        var fileName = Path.Combine(directory, selectedReport.ImageFile);
                        var bmp = CmsSharedMethods.ThumbnailImage(fileName, pbReportPreview.Size);
                        pbReportPreview.Image = bmp;
                    }
                    else
                        pbReportPreview.Image = CmsSharedMethods.ImageNotDefined(
                                pbReportPreview.Size,
                                selectedReport.DisplayValue,
                                SystemColors.WindowText,
                                SystemColors.WindowText,
                                LinearGradientMode.BackwardDiagonal);
                }
            }
            finally
            {
                dui?.Dispose();
            }
        }

        /// <summary>
        /// Update the shell image when the user leaves the field
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void txtShellEP_Leave(
            object sender,
            EventArgs e) =>
            UpdateShellImage();

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Handles the CheckedChanged event of the chkHTUseDefaultSystemIcon control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void chkHTUseDefaultSystemIcon_CheckedChanged(
            object sender,
            EventArgs e) =>
            //  PBI 47270   10/03/2018  mvt - Changed icons to new black and orange versions
            //pctHelpLink.Image = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Symbol Help 2.ico", new Size(32, 32));
            pctHelpLink.Image = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(),
                                                                      "CmsDenaliUIControls.Resources.Question Mark.ico",
                                                                      new Size(32, 32));

        /// <summary>
        /// Update the shell image for whatever object is specified
        /// </summary>
        private void UpdateShellImage()
        {
            CmsExplorerBarXmlShellProcess shellProcess = null;
            try
            {
                pctShellImage.Image = null;

                if (rdoUseShellIcon.Checked && !string.IsNullOrEmpty(txtShellEP.Text))
                {
                    shellProcess = new CmsExplorerBarXmlShellProcess();
                    shellProcess.ShellExecutablePath = txtShellEP.Text;
                    shellProcess.ShellIconPath = txtShellEP.Text;
                    shellProcess.ShellUseAppIcon = true;
                    pctShellImage.Image = CmsSharedMethods.DetermineShellProcessImage(
                        shellProcess, new Size(16, 16));
                }
                else
                    if (!string.IsNullOrEmpty(txtDefaultImage.Text))
                    pctShellImage.Image = pctDI.Image;
            }
            finally
            {
                shellProcess?.Dispose();
            }
        }

        #region Key Methods that Set and Save ====================================

        /// <summary>
        /// Set the properties of the node that user is editing with values from the form
        /// </summary>
        private void SetNodeFromForm()
        {
            CmsExplorerBarXmlReport cmsExplorerBarReport = null;
            CmsExplorerBarXmlShellProcess shellProcess = null;
            try
            {
                if (itemNode != null)
                {
                    itemNode.Caption = txtNodeCaption.Text;

                    #region Image Attributes =========================================

                    itemNode.ImagePath = txtDefaultImage.Text;
                    itemNode.DefaultImageBytes = _iiDefault;
                    itemNode.DefaultImageLocation = rdoDefaultImageDrive.Checked ?
                                                        MapFileManagement.LocalOrNetworkedDrive :
                                                        MapFileManagement.SqlServer;

                    SetTreeImages(_iiDefault, enuFieldID.DefaultImage);

                    itemNode.SelectedImagePath = txtSelectedDefaultImage.Text;
                    itemNode.SelectedImageBytes = _iiSelected;
                    itemNode.SelectedImageLocation = rdoSelectedImageDrive.Checked ?
                                                        MapFileManagement.LocalOrNetworkedDrive :
                                                        MapFileManagement.SqlServer;

                    SetTreeImages(_iiSelected, enuFieldID.SelectedImage);

                    #endregion

                    #region Node Type ================================================

                    // reset individual properties that are on the data type tab
                    // we need to do this otherwise we will be saving data that
                    // is not applicable to the users final select

                    // pnlGroup
                    itemNode.PopulateWithServerData = false;
                    itemNode.DataType = DataType.None;
                    itemNode.AllowRefreshAtNodeLevel = false;
                    itemNode.ForceRefreshButton = false;
                    itemNode.ExpandNode = false;
                    itemNode.AllowLookup = false;
                    itemNode.MaxItems = 0;

                    // pnlCmsInternalCommand
                    itemNode.CommandId = string.Empty;

                    // pnlShellCommand
                    itemNode.ShellProcess = new CmsExplorerBarXmlShellProcess();

                    // pnlProcessMapInterface
                    itemNode.ProcessMapInterfacePath = string.Empty;

                    // pnlReport
                    cmsExplorerBarReport = CmsExplorerBarXmlReport.Make();
                    if (itemNode.Report != null)
                        itemNode.Report.Dispose();
                    itemNode.Report = null;
                    itemNode.Report = cmsExplorerBarReport;
                    cmsExplorerBarReport = null;

                    // finally set the values with settings from individual panels
                    itemNode.NodeType = (NodeType)Enum.Parse(typeof(NodeType), cboNodeType.Text);
                    switch (itemNode.NodeType)
                    {
                        case NodeType.Group:
                            // item node group settings
                            itemNode.DataType = (DataType)Enum.Parse(typeof(DataType), cboDataType.Text);
                            itemNode.PopulateWithServerData = chkPopulateWithServerData.Checked;
                            itemNode.AllowRefreshAtNodeLevel = chkAllowRefreshAtNode.Checked;
                            itemNode.ExpandNode = chkAutoExpand.Checked;
                            itemNode.ForceRefreshButton = chkForceRefreshOnParent.Checked;
                            itemNode.MaxItems = (int)numMaxItems.Value;
                            itemNode.AllowLookup = chkAllowLookup.Checked;
                            break;
                        case NodeType.ProcessInterfaceMap:
                            itemNode.ProcessMapInterfacePath = txtProcessMapInterface.Text;
                            break;
                        case NodeType.CmsInternalCommand:
                            itemNode.CommandId = cboCommands.Text;
                            break;
                        case NodeType.ShellCommand:
                            shellProcess = CmsExplorerBarXmlShellProcess.Make();
                            shellProcess.ShellExecutablePath = txtShellEP.Text;
                            shellProcess.ShellParameters = txtShellParams.Text;

                            shellProcess.ShellUseAppIcon = rdoUseShellIcon.Checked;
                            if (!shellProcess.ShellUseAppIcon)
                                shellProcess.ShellIconPath = txtDefaultImage.Text;
                            shellProcess.ShellProcessWindowStyle = (System.Diagnostics.ProcessWindowStyle)
                                Enum.Parse(typeof(System.Diagnostics.ProcessWindowStyle), cboShellWS.Text);

                            shellProcess.PublishToServer = chkPublishToServer.Checked;
                            if (itemNode.ShellProcess != null)
                                itemNode.ShellProcess.Dispose();
                            itemNode.ShellProcess = null;
                            itemNode.ShellProcess = shellProcess;
                            shellProcess = null;
                            break;
                        case NodeType.Hyperlink:
                            itemNode.Hyperlink = txtUrl.Text;
                            break;
                        case NodeType.Helplink:
                            itemNode.HelplinkProps.HelpFile = txtHelpFile.Text;
                            itemNode.HelplinkProps.HelpTopic = txtHelpTopic.Text;
                            itemNode.HelplinkProps.UseDefaultSystemIcon = chkHTUseDefaultSystemIcon.Checked;
                            break;
                        case NodeType.Report:
                            if (cmsExplorerBarReport != null)
                                cmsExplorerBarReport.Dispose();
                            cmsExplorerBarReport = null;
                            cmsExplorerBarReport = CmsExplorerBarXmlReport.Make();
                            Reports selectedReport = cboReport.SelectedItem as Reports;
                            if (selectedReport != null)
                            {
                                cmsExplorerBarReport.ReportId = selectedReport.ReportID;
                                cmsExplorerBarReport.Report = selectedReport.DisplayValue;
                            }
                            if (itemNode.Report != null)
                                itemNode.Report.Dispose();
                            itemNode.Report = null;
                            itemNode.Report = cmsExplorerBarReport;
                            cmsExplorerBarReport = null;
                            break;
                    }

                    #endregion

                    #region Visibility Settings ======================================

                    if (rdoVisibilitySettingNone.Checked)
                        itemNode.VisibilityLimiter = VisibilityLimiter.None;
                    else if (rdoVisibilityByBatch.Checked)
                    {
                        itemNode.VisibilityLimiter = VisibilityLimiter.Batch;
                        itemNode.VisibilityBatch = (BatchType)Enum.Parse(typeof(BatchType), cboVisibilityBatch.Text);
                    }
                    else if (rdoVisibilityByExpression.Checked)
                    {
                        itemNode.VisibilityLimiter = VisibilityLimiter.Expression;
                        itemNode.VisibilityExpression = txtExpression.Text;
                    }
                    else if (rdoVisibilityModuleLevel.Checked)
                    {
                        itemNode.VisibilityLimiter = VisibilityLimiter.Module;
                        itemNode.VisibleModules.Clear();

                        // walk through the collection of items checked and set
                        foreach (object itemChecked in checkedListModules.CheckedItems)
                        {
                            string moduleName = itemChecked.ToString();
                            string codename = CmsSharedMethods.ConvertModuleToCode(moduleName);
                            itemNode.VisibleModules.Add((ModuleId)Enum.Parse(typeof(ModuleId), codename));
                        }
                    }

                    #endregion
                }
            }
            finally
            {
                cmsExplorerBarReport?.Dispose();
                shellProcess?.Dispose();
            }
        }

        /// <summary>
        /// Set the form properties with values from the node, there is a lot of resetting various controls
        /// here because we don't have any idea what the user is coming from.
        /// </summary>
        /// <remarks>
        /// Each region in this routine represents one tab on the popup
        /// </remarks>
        private void SetFormFromNode()
        {
            ResetForm();

            if (itemNode != null)
            {
                txtNodeCaption.Text = itemNode.Caption;

                #region Image Attributes =========================================

                // default image information
                txtDefaultImage.Text = itemNode.ImagePath;
                if (itemNode.DefaultImageLocation == MapFileManagement.LocalOrNetworkedDrive)
                    rdoDefaultImageDrive.Checked = true;
                else
                    rdoDefaultImageSql.Checked = true;
                fieldID = enuFieldID.DefaultImage;
                _iiDefault = itemNode.DefaultImageBytes;

                SetPreviewImage();

                // selected image information
                txtSelectedDefaultImage.Text = itemNode.SelectedImagePath;
                if (itemNode.SelectedImageLocation == MapFileManagement.LocalOrNetworkedDrive)
                    rdoSelectedImageDrive.Checked = true;
                else
                    rdoSelectedImageSql.Checked = true;
                _iiSelected = itemNode.SelectedImageBytes;
                fieldID = enuFieldID.SelectedImage;
                SetPreviewImage();

                if (itemNode.NodeType == NodeType.ShellCommand && itemNode.ShellProcess.ShellUseAppIcon == false)
                    pctShellImage.Image = itemNode.DefaultImageBitmap;

                #endregion

                #region Node Type ================================================

                #region DataType Settings ========================================

                // GROUP Options for the Node data type value
                cboDataType.Text = itemNode.DataType.ToString();
                cboNodeType.Text = itemNode.NodeType.ToString();
                chkPopulateWithServerData.Checked = itemNode.PopulateWithServerData;

                chkAutoExpand.Checked = itemNode.ExpandNode;
                chkForceRefreshOnParent.Checked = itemNode.ForceRefreshButton;
                chkAllowRefreshAtNode.Checked = itemNode.AllowRefreshAtNodeLevel;

                chkAllowLookup.Checked = itemNode.AllowLookup;
                numMaxItems.Value = itemNode.MaxItems;

                #endregion

                #region Cms Internal Command =====================================

                if (itemNode.NodeType == NodeType.CmsInternalCommand)
                {
                    EnsureCommandExists(itemNode.CommandId.ToString());
                    cboCommands.Text = itemNode.CommandId.ToString();
                }

                #endregion

                #region Shell Command ============================================

                if (itemNode.NodeType == NodeType.ShellCommand)
                {
                    txtShellEP.Text = itemNode.ShellProcess.ShellExecutablePath;
                    txtShellParams.Text = itemNode.ShellProcess.ShellParameters;
                    rdoUseShellIcon.Checked = itemNode.ShellProcess.ShellUseAppIcon;
                    cboShellWS.Text = itemNode.ShellProcess.ShellProcessWindowStyle.ToString();
                    chkPublishToServer.Checked = itemNode.ShellProcess.PublishToServer;
                }

                #endregion

                #region Hyperlink Command ========================================

                txtUrl.Text = string.IsNullOrEmpty(itemNode.Hyperlink) ?
                                "http://www.cougarmtn.com" :
                                itemNode.Hyperlink;

                ValidateWebSiteStatus(txtUrl.Text);

                // validate the url on the load
                txtUrl_Leave(this, EventArgs.Empty);

                #endregion

                #region Helplink Command =========================================

                if (itemNode.NodeType == NodeType.Helplink)
                {
                    txtHelpFile.Text = itemNode.HelplinkProps.HelpFile;
                    txtHelpTopic.Text = itemNode.HelplinkProps.HelpTopic;
                    chkHTUseDefaultSystemIcon.Checked = itemNode.HelplinkProps.UseDefaultSystemIcon;
                }

                #endregion

                #region Report ===================================================

                if (itemNode.NodeType == NodeType.Report)
                    cboReport.Text = itemNode.Report.Report;
                //pbReportPreview.Image = itemNode.Report.ImageFile;

                #endregion

                #region Process Interface Map ====================================

                if (itemNode.NodeType == NodeType.ProcessInterfaceMap)
                    txtProcessMapInterface.Text = itemNode.ProcessMapInterfacePath;

                #endregion

                #endregion

                #region Visibility ===============================================

                switch (itemNode.VisibilityLimiter)
                {
                    case VisibilityLimiter.None:
                        rdoVisibilitySettingNone.Checked = true;
                        break;
                    case VisibilityLimiter.Module:
                        rdoVisibilityModuleLevel.Checked = true;
                        SelectModules(itemNode.VisibleModules);
                        break;
                    case VisibilityLimiter.Batch:
                        rdoVisibilityModuleLevel.Checked = true;
                        cboVisibilityBatch.Text = itemNode.VisibilityBatch.ToString();
                        break;
                    case VisibilityLimiter.Expression:
                        rdoVisibilityByExpression.Checked = true;
                        txtExpression.Text = itemNode.VisibilityExpression;
                        break;
                }

                #endregion
            }
        }

        #endregion

        #region Hyperlink Methods ================================================

        /// <summary>
        /// Validates the web site status according to what is specified.
        /// </summary>
        /// <param name="URL">The URL.</param>
        private void ValidateWebSiteStatus(
            string URL)
        {
            // TODO: This does not validate properly for websites like http://www.cougarmtn.com/support
            // until this is fixed don't use the routine -- too many of the links in the spec's have this
            // subpage command.
            lblWebsiteStatus.Text = string.Empty;
            return;

            //if (string.IsNullOrEmpty(URL))
            //    lblWebsiteStatus.Text = string.Empty;
            //else
            //{
            //    try
            //    {
            //        // set up the comparison operator so it performs correctly no matter where the users box is
            //        CompareInfo cmpUrl = CultureInfo.InvariantCulture.CompareInfo;
            //        if (cmpUrl.IsPrefix(URL, "http://") == false)
            //            URL = "http://" + URL;

            //        // create a request object for the URL
            //        WebRequest request = WebRequest.Create(URL);
            //        request.Proxy = null;

            //        // HttpWebResponse is obsolete, WebResponse is the replacement.
            //        // get the response from the Http channel
            //        HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //        if (response.StatusDescription == "OK")
            //            lblWebsiteStatus.Text = "URL Status: Site exists";
            //        else
            //            lblWebsiteStatus.Text = "URL Status: Site does not exist";
            //    }
            //    catch (WebException ex)
            //    {
            //        lblWebsiteStatus.Text = "URL Status: Website could not be resolved.";
            //        Debug.WriteObject(ex.GetType().FullName);
            //        Debug.WriteObject(ex.Message);
            //    }
            //}
        }

        /// <summary>
        /// Sets the button with the image of whatever browser the user is using.
        /// </summary>
        /// <remarks>
        /// Called from various places, mainly InitializeSettings and ResetForm
        /// </remarks>
        private void SetImageOnTestLinkButton()
        {
            string browserName = CMSharedMethods.DefaultWebBrowser();
            if (!string.IsNullOrEmpty(browserName))
            {
                Bitmap tmpBitmap = CMSharedMethods.UserDefaultWebBrowserImage();
                btnNavigateToLink.Image = tmpBitmap;
            }
        }

        #endregion

        /// <summary>
        /// Close the hosting form of the parent node
        /// </summary>
        private void CloseForm() =>
            ((CmsPopup)Parent).Close();

        /// <summary>
        /// Reset the form and make ready for load of new item node
        /// </summary>
        /// <remarks>
        /// Each region in this routine represents one tab on the popup
        /// </remarks>
        private void ResetForm()
        {
            // caption section at the top of the popup
            txtNodeCaption.Text = string.Empty;

            #region Image Attributes =============================================

            txtDefaultImage.Text = string.Empty;
            rdoDefaultImageDrive.Checked = true;
            pctDI.Image = null;

            txtSelectedDefaultImage.Text = string.Empty;
            rdoSelectedImageDrive.Checked = true;
            pctSDI.Image = null;

            #endregion

            #region Node Type ====================================================

            cboNodeType.Text = NodeType.NoAction.ToString();

            #region pnlGroup =====================================================

            chkPopulateWithServerData.Checked = false;
            cboDataType.Text = DataType.None.ToString();
            chkAllowRefreshAtNode.Checked = false;
            chkForceRefreshOnParent.Checked = false;
            chkAutoExpand.Checked = false;
            chkAllowLookup.Checked = false;
            numMaxItems.Value = 0;

            #endregion

            #region pnlCmsInternalCommands =======================================

            cboCommands.Text = "0000000 - Unknown or No Command Specified";

            #endregion

            #region pnlShellCommand ==============================================

            txtShellEP.Text = "";
            txtShellParams.Text = "";
            rdoUseShellIcon.Checked = true;
            cboShellWS.Text = System.Diagnostics.ProcessWindowStyle.Normal.ToString();
            chkPublishToServer.Checked = false;

            #endregion

            #region pnlHyperlink =================================================

            txtUrl.Text = "";
            SetImageOnTestLinkButton();
            lblWebsiteStatus.Text = "";

            #endregion

            #region pnlHelplink ==================================================

            txtHelpTopic.Text = "";
            txtHelpFile.Text = "";
            chkHTUseDefaultSystemIcon.Checked = true;

            #endregion

            #region pnlReports ===================================================

            if (cboReport.Items.Count > 0)
            {
                cboReport.SelectedIndex = 0;
                pbReportPreview.Image = null;
            }

            #endregion

            #endregion

            #region Visibility ===================================================

            rdoVisibilitySettingNone.Checked = true;
            CmsSharedMethods.ResetCheckedListBox(checkedListModules);

            cboVisibilityBatch.Text = BatchType.NotSpecified.ToString();
            txtExpression.Text = string.Empty;

            #endregion

            tabMaster.SelectedIndex = 0;
        }

        /// <summary>
        /// Select whatever modules are required in the listbox
        /// </summary>
        /// <param name="modules">The modules.</param>
        private void SelectModules(
            Collection<ModuleId> modules)
        {
            // uncheck everything
            CmsSharedMethods.ResetCheckedListBox(checkedListModules);

            foreach (ModuleId moduleId in modules)
            {
                string longModule = CmsSharedMethods.ConvertCodeToModule(moduleId.ToString());
                int location = checkedListModules.FindStringExact(longModule);
                if (location >= 0)
                    checkedListModules.SetItemCheckState(location, CheckState.Checked);
            }
        }

        /// <summary>
        /// Set the preview image information
        /// </summary>
        private void SetPreviewImage()
        {
            ImageInfo ii = null;
            PictureBox pb = null;

            try
            {
                Size objectSize = new Size(16, 16);

                if (fieldID == enuFieldID.DefaultImage)
                {
                    ii = _iiDefault;
                    pb = pctDI;
                }
                else
                {
                    ii = _iiSelected;
                    pb = pctSDI;
                }

                if (ii != null && ii.IsValid())
                {
                    pb.Image = CMMultiSizedIcon.GetIcon(ii, objectSize);

                    // this just synchronizes the images based on what the user has selected.
                    NodeType nt = (NodeType)Enum.Parse(typeof(NodeType), cboNodeType.Text);
                    if (nt == NodeType.ShellCommand &&
                        rdoShellUDI.Checked &&
                        fieldID == enuFieldID.DefaultImage)
                        pctShellImage.Image = pb.Image;
                }
            }
            finally
            {
                pb = null;
            }
        }

        /// <summary>
        /// Set the tree image, this is basically the same of SetPreviewImage
        /// </summary>
        /// <param name="ii">The ImageInfo.</param>
        /// <param name="fieldsID">The fields identifier.</param>
        private void SetTreeImages(
            ImageInfo ii,
            enuFieldID fieldsID)
        {
            Bitmap tmpBitmap = null;

            try
            {
                Size objectSize = new Size(16, 16);
                if (ii != null &&
                    ii.IsValid())
                {
                    tmpBitmap = CMMultiSizedIcon.GetIcon(ii, objectSize);
                    if (fieldsID == enuFieldID.DefaultImage)
                        itemNode.DefaultImageBitmap = tmpBitmap;
                    else
                        itemNode.SelectedDefaultImageBitmap = tmpBitmap;
                    tmpBitmap = null;
                }
            }
            finally
            {
                tmpBitmap?.Dispose();
            }
        }

        /// <summary>
        /// Shows the popup Image picker to allow user to select a file from the harddrive
        /// </summary>
        /// <param name="path">The path.</param>
        private void ShowPopupImagePicker(
            string path)
        {
            // this will auto create the sql picker if it has not been initialized
            PopupSqlPicker.FileName = path;
            PopupSqlPicker.LoadData();
            PopupSqlPicker.RequiredSize = new Size(16, 16);

            // show the popup for whatever field the user is editing
            switch (fieldID)
            {
                case enuFieldID.DefaultImage:
                    popupImagePicker.Show(txtDefaultImage);
                    PopupSqlPicker.FindFileString(txtDefaultImage.Text, 0);
                    break;
                case enuFieldID.SelectedImage:
                    popupImagePicker.Show(txtSelectedDefaultImage);
                    PopupSqlPicker.FindFileString(txtSelectedDefaultImage.Text, 0);
                    break;
            }
        }

        /// <summary>
        /// Select an Image file from the harddrive
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        private void SelectImageFileFromHarddrive(
            string fileName)
        {
            FileStream fs = null;
            try
            {
                string oldFileName = fileName;
                fileName = CmsSharedMethods.PickObjectFromHardDrive(
                    fileName,
                    CmsSharedMethods.FilterImages(),
                    "Select image from hard drive",
                    ".ico");

                // DG.07.08.10 - Added additional handler to make sure that the user
                // didn't select the cancel button on the dialog popup form, if they did
                // this creates a problem when we try to read bytes from a zero length
                // file
                if (!string.IsNullOrEmpty(fileName) && oldFileName != fileName)
                {
                    ImageInfo ii = new ImageInfo();
                    ii.FileName = fileName;
                    fs = File.OpenRead(fileName);
                    byte[] data = new byte[fs.Length];
                    CmsSharedMethods.ReadWholeArray(fs, data);
                    if (data.Length > 0)
                        ii.Bytes.AddRange(data);

                    // set the appropriate information to the proper object
                    if (fieldID == enuFieldID.DefaultImage)
                    {
                        _iiDefault = ii;
                        txtDefaultImage.Text = fileName;
                    }
                    else if (fieldID == enuFieldID.SelectedImage)
                    {
                        _iiSelected = ii;
                        txtSelectedDefaultImage.Text = fileName;
                    }
                    SetPreviewImage();
                }
            }
            finally
            {
                fs?.Close();
            }
        }

        #region Visibility Options ===============================================

        /// <summary>
        /// Sets the visibility options.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetVisibilityOptions(
            object sender,
            EventArgs e)
        {
            if (rdoVisibilitySettingNone.Checked)
            {
                // all sections are disabled
                SetVisibleModule(false);
                SetVisibleBatch(false);
                SetVisibleExpression(false);
            }
            else if (rdoVisibilityModuleLevel.Checked)
            {
                SetVisibleModule(true);
                SetVisibleBatch(false);
                SetVisibleExpression(false);
            }
            else if (rdoVisibilityByBatch.Checked)
            {
                SetVisibleModule(false);
                SetVisibleBatch(true);
                SetVisibleExpression(false);
            }
            else if (rdoVisibilityByExpression.Checked)
            {
                SetVisibleModule(false);
                SetVisibleBatch(false);
                SetVisibleExpression(true);
            }
        }

        /// <summary>
        /// Sets the visibility expression level for the section
        /// </summary>
        /// <param name="enable">Specifies enabled settings for controls in group</param>
        private void SetVisibleExpression(
            bool enable)
        {
            txtExpression.Enabled = enable;
            lblExpression.Enabled = enable;
        }

        /// <summary>
        /// Sets the module level controls required based on the visibility radio buttons
        /// being clicked on
        /// </summary>
        /// <param name="enable">Specifies enabled settings for controls in group</param>
        private void SetVisibleModule(
            bool enable)
        {
            //lvModules.Enabled = enable;
            checkedListModules.Enabled = enable;
            btnCheckAll.Enabled = enable;
            btnUncheckAll.Enabled = enable;
            lblNodeVisExample.Enabled = enable;
        }

        /// <summary>
        /// Sets the batch level controls required based on the visibility radio buttons
        /// being clicked on
        /// </summary>
        /// <param name="enable">Specifies enabled settings for controls in group</param>
        private void SetVisibleBatch(
            bool enable)
        {
            cboVisibilityBatch.Enabled = enable;
            lblVisibleBatch.Enabled = enable;
        }

        /// <summary>
        /// Ensure that a particular command exists in the command info box
        /// </summary>
        /// <param name="commandId">The command identifier.</param>
        private void EnsureCommandExists(
            string commandId)
        {
            if (commandId == "Not Specified")
                commandId = "0000000 - Unknown or No Command Specified";

            string classification = CmsLinqServer.CommandIdClassification(commandId);
            PopulateCommandInfo(classification);

            if (classification == null && cboFilterCommandSet.Items.Count > 0)
                cboFilterCommandSet.SelectedIndex = 0;
            else
                cboFilterCommandSet.Text = classification;
        }

        /// <summary>
        /// Populates the command information.
        /// </summary>
        /// <param name="filterCommand">The filter command.</param>
        private void PopulateCommandInfo(
            string filterCommand)
        {
            // populate commands
            IQueryable<Commands> commands = CmsLinqServer.AllDenaliCommandsOfClassification(filterCommand);
            if (commands != null)
            {
                List<Commands> userCommands = commands.ToList();

                // bind the combo box to the list collection
                cboCommands.DataSource = userCommands;
                cboCommands.DisplayMember = "DisplayValue";
                cboCommands.ValueMember = "CommandID";
                if (cboCommands.Items.Count > 0)
                    cboCommands.SelectedIndex = 0;

                lblTotalCommands.Text = $"Total Number of Commands: {userCommands.Count}";
            }
        }

        #endregion

        /// <summary>
        /// Initialize individual control settings on the form.
        /// </summary>
        private void InitializeSettings()
        {
            // just in case we need to call this twice
            cboDataType.Items.Clear();
            // Put None in First
            cboDataType.Items.Add(DataType.None.ToString());
            // Sort the values from the enum, remove None and add them to the Combobox
            cboDataType.Items.AddRange(CmsSharedMethods.RemoveItem(CmsSharedMethods.SortedEnum(typeof(DataType)), DataType.None.ToString()));

            // update the shell options for the executable
            cboShellWS.Items.Clear();
            cboShellWS.Items.AddRange(CmsSharedMethods.SortedEnum(typeof(System.Diagnostics.ProcessWindowStyle)));
            cboShellWS.Text = "Normal";

            // update the node type settings
            cboNodeType.Items.Clear();
            foreach (var enuValue in CmsSharedMethods.SortedEnum(typeof(NodeType)))
            {
                if (enuValue != "AutoGenerated" && enuValue != "Batch" && enuValue != "Code")
                    cboNodeType.Items.Add(enuValue);
            }
            cboNodeType.Text = "Group";

            // Image assignment to buttons.
            a = Assembly.GetExecutingAssembly();
            btnClose.Image = Image.FromStream(a.GetManifestResourceStream("CmsDenaliUIControls.Resources.cross.png"));

            btnDefaultImage.Image = Image.FromStream(
                a.GetManifestResourceStream("CmsDenaliUIControls.Resources.magnifier.png"));
            btnSelectedDefault.Image = Image.FromStream(
                a.GetManifestResourceStream("CmsDenaliUIControls.Resources.magnifier.png"));

            // this button will only allow the user to specify a file on their box
            btnShellEB.Image = Image.FromStream(
                a.GetManifestResourceStream("CmsDenaliUIControls.Resources.magnifier.png"));

            // this button allows the user to select a process map to display when the user
            // clicks on it.
            btnProcessMapSelect.Image = Image.FromStream(
                a.GetManifestResourceStream("CmsDenaliUIControls.Resources.magnifier.png"));

            // this button allows the user to refresh the image from the server
            btnRefreshImage.Image = Image.FromStream(
                a.GetManifestResourceStream("CmsDenaliUIControls.Resources.cog_go.png"));

            // visibility settings
            checkedListModules.Items.Clear();
            checkedListModules.Items.AddRange(CmsSharedMethods.GetAllModulesLongName());
            checkedListModules.CheckOnClick = true;

            cboVisibilityBatch.Items.Clear();
            cboVisibilityBatch.Items.AddRange(Enum.GetNames(typeof(BatchType)));
            if (cboVisibilityBatch.Items.Count > 0)
                cboVisibilityBatch.SelectedIndex = 0;

            PopulateCommandInfo("");
            var commandFilters = CmsLinqServer.UniqueCommandClassification().ToList();
            commandFilters.Insert(0, "No filter applied");
            cboFilterCommandSet.DataSource = commandFilters;

            // update the report command - we need to bind it like this so we don't have to parse it later
            Table<Reports> reports = CmsLinqServer.AllReports();
            if (reports != null)
            {
                var userReports = reports.ToList();
                cboReport.DataSource = userReports;
                cboReport.DisplayMember = "DisplayValue";
                cboReport.ValueMember = "ReportID";
                if (cboReport.Items.Count > 0)
                    cboReport.SelectedIndex = 0;

                cboReport_SelectedIndexChanged(this, EventArgs.Empty);
            }

            // set the image on the hyperlink button to match whatever the user's current browser is.
            SetImageOnTestLinkButton();

            //  PBI 47270   10/03/2018  mvt - Changed icons to new black and orange versions
            //pctHelpLink.Image = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Symbol Help 2.ico", new Size(32, 32));
            pctHelpLink.Image = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Question Mark.ico", new Size(32, 32));
            pctReportIcon.Image = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Transaction.ico", new Size(32, 32));
        }

        #endregion

        #region Internal Variables ===============================================

        /// <summary>
        /// Field IDs for various image fields
        /// </summary>
        private enum enuFieldID
        {
            /// <summary>
            /// The default image
            /// </summary>
            DefaultImage,
            /// <summary>
            /// The root image
            /// </summary>
            RootImage,
            /// <summary>
            /// The selected image
            /// </summary>
            SelectedImage,
        }

        /// <summary>
        /// popup Image picker to allow the user to assign an Image to the node
        /// </summary>
        /// <value>
        /// The popup SQL picker.
        /// </value>
        private PopupSqlPicker PopupSqlPicker
        {
            get
            {
                if (popupSqlPicker == null)
                {
                    popupSqlPicker = new PopupSqlPicker();
                    popupSqlPicker.Size = new Size(570, 525);
                    popupSqlPicker.SqlDataType = SqlDataType.Images;

                    popupImagePicker = new CmsPopup(popupSqlPicker);
                    popupImagePicker.Resizable = true;
                    popupImagePicker.Closed += new ToolStripDropDownClosedEventHandler(popupImagePicker_Closed);
                    popupImagePicker.AutoClose = false;
                }
                return popupSqlPicker;
            }
        }

        private CmsExplorerBarXmlItemNode itemNode;                         // item node we are editing
        private Assembly a;                                                 // used for icon management

        private PopupSqlPicker popupSqlPicker;
        private CmsPopup popupImagePicker;
        private enuFieldID fieldID;                                         // what field is the user editing

        // design time images
        ImageInfo _iiDefault;                                               // default image
        ImageInfo _iiSelected;

        #endregion
    }
}

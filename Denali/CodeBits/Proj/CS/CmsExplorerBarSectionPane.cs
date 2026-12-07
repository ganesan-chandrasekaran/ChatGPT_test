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

// NOTES: Node is used synonymously for listview item, treeview or listbox item. This
// is because individual settings of these types of controls come from an xml
// based item called CmsExplorerBarXmlItemNode - functions in this file use node in their
// names (i.e. ProcessNode) essentially they all are processing the same thing.

// Ignore Spelling: gfrx sizef tmp ret CCM SETVERSION tvea scm hl

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.XPath;
using CMGraphics;
using CmsDenaliCommon;
using CmsDenaliUIControls.Events;
using CmsDenaliUIControls.Settings;

namespace CmsDenaliUIControls.ExplorerBar
{
    /// <summary>
    ///
    /// </summary>
    /// <remarks>
    /// This control is responsible for hosting listview and treeview controls that
    /// displays data in the explorer bar
    /// </remarks>
    [ToolboxItem(false)]
    [SecuritySafeCritical()]
    public partial class CmsExplorerBarSectionPane
        : Panel
    {
        #region Originating Bubble Up Events =====================================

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
        ///
        /// </summary>
        public event EventHandler<ExplorerBarCommandEventArgs> InternalCommand;
        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ExBShowContextMenuEventArgs> ShowContextMenu;
        /// <summary>
        ///
        /// </summary>
        public event EventHandler<ExBShowContextMenuEventArgs> ExecuteDefaultContextMenu;
        /// <summary>
        ///
        /// </summary>
        public event EventHandler<NavigationExternalShellEventArgs> ExternalShellCommand;
        /// <summary>
        ///
        /// </summary>
        public event EventHandler<HelplinkCommandEventArgs> NavigateToHelpTopic;

        /// <summary>
        ///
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

        #region CTOR =============================================================

        /// <summary>
        ///
        /// </summary>
        public CmsExplorerBarSectionPane()
        {
            //InitializeComponent();
            // set control styles
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            ID = Guid.NewGuid();

            InitializeSettings();
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// Should we allow the user to refresh data by clicking on a button on the titlebar
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow refresh data; otherwise, <c>false</c>.
        /// </value>
        public bool AllowRefreshData
        {
            get => titleBar.AllowRefreshData;
            set => titleBar.AllowRefreshData = value;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public Guid ID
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
        /// CompanyID value
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public string CompanyID { get; set; }

        /// <summary>
        /// What mode is the control operating in, in most cases this would be RunTime
        /// </summary>
        /// <value>
        /// The dui mode.
        /// </value>
        public Publishing.DUIMode DUIMode { get; set; }

        /// <summary>
        /// Caption that appears in the pane
        /// </summary>
        /// <value>
        /// The caption.
        /// </value>
        public string Caption
        {
            get => titleBar.Caption;
            set
            {
                if (value != titleBar.Caption)
                    titleBar.Caption = value;
            }
        }

        /// <summary>
        /// Sets the caption font.
        /// </summary>
        /// <value>
        /// The caption font.
        /// </value>
        public Font CaptionFont
        {
            set => titleBar.Font = value;
        }

        /// <summary>
        /// Gets or sets the color1.
        /// </summary>
        /// <value>
        /// The color1.
        /// </value>
        public Color Color1
        {
            get => titleBar.Color1;
            set => titleBar.Color1 = value;
        }

        /// <summary>
        /// Gets or sets the color2.
        /// </summary>
        /// <value>
        /// The color2.
        /// </value>
        public Color Color2
        {
            get => titleBar.Color2;
            set => titleBar.Color2 = value;
        }

        /// <summary>
        /// Gets or sets the color of the caption.
        /// </summary>
        /// <value>
        /// The color of the caption.
        /// </value>
        public Color CaptionColor
        {
            get => titleBar.CaptionColor;
            set => titleBar.CaptionColor = value;
        }

        /// <summary>
        /// What control should we use to display information
        /// </summary>
        /// <value>
        /// The type of the pane.
        /// </value>
        public PaneType PaneType
        {
            get => paneType;
            set
            {
                if (paneType != value)
                {
                    paneType = value;

                    // when this changes we need to remove the existing control from
                    // the control collection - there should only be a max of two controls
                    foreach (Control control in Controls)
                        if (!(control is CmsTitleBar))
                            Controls.Remove(control);

                    RequiredControlsValid(true);
                }
            }
        }

        /// <summary>
        /// Datatype for the node if this is set to none
        /// </summary>
        /// <value>
        /// The type of the data.
        /// </value>
        public DataType DataType { get; set; }

        /// <summary>
        /// How is the data in the pane filled...
        /// </summary>
        /// <value>
        /// The pane automatic fill.
        /// </value>
        public PaneAutofill PaneAutoFill { get; set; }

        /// <summary>
        /// Parent node caption to display when we have a tree control
        /// </summary>
        /// <value>
        /// The parent node caption.
        /// </value>
        public string ParentNodeCaption { get; set; }

        /// <summary>
        /// If the entire pane is filled information and a tree control should we
        /// automatically expand the children of the node
        /// </summary>
        /// <value>
        ///   <c>true</c> if [automatic expand children]; otherwise, <c>false</c>.
        /// </value>
        public bool AutoExpandChildren { get; set; }

        /// <summary>
        /// Maximum number of items to display when we load data from the server
        /// </summary>
        /// <value>
        /// The maximum items.
        /// </value>
        public int MaxItems
        {
            get => _maxItems;
            set
            {
                if (value != _maxItems)
                {
                    if (value > 255)
                        value = 255;
                    else if (value < 0)
                        value = 0;

                    _maxItems = value;
                }
            }
        }

        /// <summary>
        /// Allow the user to display a lookup
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow lookup; otherwise, <c>false</c>.
        /// </value>
        public bool AllowLookup { get; set; }

        /// <summary>
        /// Data to display in the control.
        /// </summary>
        /// <value>
        /// The item node list.
        /// </value>
        public Collection<CmsExplorerBarXmlItemNode> ItemNodeList
        {
            get
            {
                itemNodeList = itemNodeList ?? new Collection<CmsExplorerBarXmlItemNode>();
                return itemNodeList;
            }
        }

        /// <summary>
        /// Default Image for an item, if there is not one already defined for each node item.
        /// </summary>
        /// <value>
        /// The default image.
        /// </value>
        public string DefaultImage
        {
            get => defaultImage;
            set
            {
                defaultImage = value;
                var bmp = DefaultImageCreator(defaultImage, Color.LightSteelBlue, Color.Black);
                if (bmp != null)
                {
                    if (!string.IsNullOrEmpty(defaultImage))
                        defaultImageKey = ImageKeyMaker(defaultImage, true);
                    else
                        defaultImageKey = string.Format(CultureInfo.InvariantCulture, "DI{0}", Guid.NewGuid().ToString());

                    UpdateImageListTreeView(defaultImageKey, bmp);

                    // 07.30.2010 - DG
                    // new code added to handle drawing a disabled image - required for security settings
                    defaultImageKeyDisabled = string.Format("{0}_DISABLED", defaultImageKey);
                    var bmpDisabled = CMSharedMethods.DisabledImage(bmp);
                    UpdateImageListTreeView(defaultImageKeyDisabled, bmpDisabled);
                }

                if (bmp != null)
                {
                    GC.SuppressFinalize(bmp);
                    bmp.Dispose();
                }
                bmp = null;
            }
        }

        /// <summary>
        /// Default selected Image for an item, if there is not one already defined.
        /// </summary>
        /// <value>
        /// The default selected image.
        /// </value>
        public string DefaultSelectedImage
        {
            get => defaultSelectedImage;
            set
            {
                defaultSelectedImage = value;
                var bmp = DefaultImageCreator(defaultSelectedImage, Color.SteelBlue, Color.Black);
                if (bmp != null)
                {
                    if (!string.IsNullOrEmpty(defaultSelectedImage))
                        defaultSelectedImageKey = ImageKeyMaker(defaultSelectedImage, true);
                    else
                        defaultSelectedImageKey = $"SDI{Guid.NewGuid()}";

                    // add the bitmap into the key
                    UpdateImageListTreeView(defaultSelectedImageKey, bmp);

                    // 07.30.2010 - DG
                    // new code added to handle drawing a disabled image - required for security settings
                    defaultSelectedImageKeyDisabled = $"{defaultSelectedImageKey}_DISABLED";
                    var bmpDisabled = CMSharedMethods.DisabledImage(bmp);
                    UpdateImageListTreeView(defaultSelectedImageKeyDisabled, bmpDisabled);
                }

                if (bmp != null)
                {
                    GC.SuppressFinalize(bmp);
                    bmp.Dispose();
                }
                bmp = null;
            }
        }

        /// <summary>
        /// Parent control so we can get back to the primary parent that is hosting
        /// everything - this is necessary so we can load data from the server
        /// </summary>
        public new CmsExplorerBar Parent { get; set; }

        #endregion

        #region Methods ==========================================================

        #region Security Settings ================================================

        /// <summary>
        /// Synchronizes the external interfaces.
        /// </summary>
        public void SynchronizeExternalInterfaces()
        {
            if (ItemNodeList != null && ItemNodeList.Count > 0)
                foreach (var xmlItemNode in ItemNodeList)
                    xmlItemNode.SynchronizeSecuritySettingsWithCurrentSettings();
            //xmlItemNode.SynchronizeExternalInterfaces();

            // re-populate the treeview
            PopulateHostedControl();
            RefreshData();  // begbert 11-03-2011 1-36353 : Generated tree nodes need to be refreshed to show.
        }

        /// <summary>
        /// Synchronize the security settings of the object with whatever is passed.
        /// </summary>
        public void SynchronizeSecuritySettingsWithCurrentSettings()
        {
            if (ItemNodeList != null && ItemNodeList.Count > 0)
                foreach (var xmlItemNode in ItemNodeList)
                    xmlItemNode.SynchronizeSecuritySettingsWithCurrentSettings();

            // re-populate the treeview
            PopulateHostedControl();
            RefreshData();  // begbert 11-03-2011 1-36353 : Generated tree nodes need to be refreshed to show.
        }

        #endregion

        #region AutoSizing Methods ===============================================

        /// <summary>
        /// Return the widest required text based on the paneType specified
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        /// Methods are public so we can get the values outside the control
        /// </remarks>
        public int WidestRequiredText()
        {
            return paneType == PaneType.TreeView ?
                        WidestTextInTreeView() :
                        paneType == PaneType.ListView ?
                            WidestTextInListView() : -1;
        }

        /// <summary>
        /// Return the largest required width in the treeview control
        /// </summary>
        /// <returns></returns>
        public int WidestTextInTreeView()
        {
            var gfrx = Graphics.FromHwndInternal(treeView.Handle);

            var style = SafeNativeMethods.GetWindowLong(treeView.Handle, Constants.GWL_STYLE);
            var hasVScroll = (style & Constants.WS_VSCROLL) != 0;

            var maxWidth = 0;
            foreach (TreeNode tnNode in treeView.Nodes)
            {
                var sizef = gfrx.MeasureString(tnNode.Text, treeView.Font);
                if (maxWidth < sizef.Width + tnNode.Bounds.Left + 32)
                    maxWidth = (int)sizef.Width + tnNode.Bounds.Left + 32;
            }

            // additional sizing if the scroll bar is visible on the treeview control
            if (hasVScroll)
                maxWidth += 16;

            gfrx = null;

            return maxWidth;
        }

        /// <summary>
        /// Returns the largest required text in the object
        /// </summary>
        /// <returns></returns>
        public int WidestTextInListView()
        {
            var gfrx = Graphics.FromHwndInternal(listView.Handle);

            var style = SafeNativeMethods.GetWindowLong(treeView.Handle, Constants.GWL_STYLE);
            var hasVScroll = (style & Constants.WS_VSCROLL) != 0;

            var maxWidth = 0;
            foreach (ListViewItem lvi in listView.Items)
            {
                var sizef = gfrx.MeasureString(lvi.Text, listView.Font);
                if (maxWidth < sizef.Width + lvi.Bounds.Left + 16)
                    maxWidth = (int)sizef.Width + lvi.Bounds.Left + 16;
            }

            if (hasVScroll)
                maxWidth += 16;

            return maxWidth;
        }

        #endregion

        #region Public Methods for Updating the Control ==========================

        /// <summary>
        /// Parse the data from the XML file and add it to the node that has id
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <param name="expandNode">if set to <c>true</c> expand node.</param>
        /// <param name="nbrRecords">The number of records.</param>
        public void UpdateServerData(
            DataType dataType,
            string xml,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            if (string.IsNullOrEmpty(xml)) return;
            var guidInfo = Guid.Parse(nodeID);

            // if the nodeId is null then we are dealing with
            if (string.IsNullOrEmpty(nodeID) ||
                guidInfo == Guid.Empty)
            {
                switch (dataType)
                {
                    case DataType.UserDefinedAccountsPayable:
                    case DataType.UserDefinedAccountsReceivable:
                    case DataType.UserDefinedBankReconciliation:
                    case DataType.UserDefinedInventory:
                    case DataType.UserDefinedGeneralLedger:
                    case DataType.UserDefinedPayroll:
                    case DataType.UserDefinedPurchaseOrder:
                    case DataType.UserDefinedSales:
                        PopTheUDFXMLData(null, dataType, xml, nodeID, expandNode, nbrRecords);
                        break;
                    default:
                        PopTheXMLData(null, dataType, xml, nodeID, expandNode, nbrRecords);
                        break;
                }
            }
            else
                // look for the individual node in tree control
                UpdateTreeViewServerData(dataType, xml, nodeID, expandNode, nbrRecords);
        }

        /// <summary>
        /// Recursive function possible
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <param name="expandNode">if set to <c>true</c> expand node.</param>
        /// <param name="nbrRecords">The number of records.</param>
        public void UpdateTreeViewServerData(
            DataType dataType,
            string xml,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            if (treeView == null) return;
            var nodeFound = false;
            foreach (TreeNode tnNode in treeView.Nodes)
            {
                nodeFound = UpdateTreeViewServerData(tnNode, dataType, xml, nodeID, expandNode, nbrRecords);
                if (nodeFound)
                    break;
            }
            treeView.Refresh();
        }

        /// <summary>
        /// Updates the TreeView server data.
        /// </summary>
        /// <param name="tnNode">The tn node.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <param name="expandNode">if set to <c>true</c> [expand node].</param>
        /// <param name="nbrRecords">The number of records.</param>
        /// <returns></returns>
        public bool UpdateTreeViewServerData(
            TreeNode tnNode,
            DataType dataType,
            string xml,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            var nodeFound = false;
            var xmlIN = tnNode.Tag as CmsExplorerBarXmlItemNode;
            if (xmlIN != null)
            {
                if (xmlIN.NodeId.ToString() == nodeID)
                {
                    // we found the node, clean it out and start writing the data to it.
                    switch (dataType)
                    {
                        case DataType.UserDefinedAccountsPayable:
                        case DataType.UserDefinedAccountsReceivable:
                        case DataType.UserDefinedBankReconciliation:
                        case DataType.UserDefinedGeneralLedger:
                        case DataType.UserDefinedInventory:     // begbert 11-01-2010 : Added this
                        case DataType.UserDefinedPayroll:
                        case DataType.UserDefinedPurchaseOrder:
                        case DataType.UserDefinedSales:
                            PopTheUDFXMLData(tnNode, dataType, xml, nodeID, expandNode, nbrRecords);
                            break;
                        default:
                            PopTheXMLData(tnNode, dataType, xml, nodeID, expandNode, nbrRecords);
                            break;
                    }

                    //PopTheXMLData(tnNode, dataType, xml, nodeID, expandNode, nbrRecords);
                    nodeFound = true;
                }
            }

            if (!nodeFound && tnNode.Nodes.Count > 0)
                foreach (TreeNode tnSubNode in tnNode.Nodes)
                {
                    nodeFound = UpdateTreeViewServerData(tnSubNode, dataType, xml, nodeID, expandNode, nbrRecords);
                    if (nodeFound)
                        break;
                }

            return nodeFound;
        }

        /// <summary>
        /// The primary function that is the end of the road when we have data from the server.
        /// </summary>
        /// <param name="tnNode">The tn node.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <param name="expandNode">if set to <c>true</c> expand node.</param>
        /// <param name="nbrRecords">The number of records.</param>
        /// <remarks>
        /// Data is in a different format then the code or batch data... see XML sample region in code
        /// below to get an idea of what the XML data will look like.
        /// </remarks>
        /// <seealso cref="PopTheUDFXMLData" />
        public void PopTheXMLData(
            TreeNode tnNode,
            DataType dataType,
            string xml,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            #region XML Sample ===================================================

            // xml data looks like this
            /*
            <CodeBatches>
                <CodeBatch><Code>AccountsPayableCodes-0</Code><Description>Lorem ipsum ...</Description><Extra></Extra></CodeBatch>
                <CodeBatch><Code>AccountsPayableCodes-1</Code><Description>Lorem ipsum ...</Description><Extra></Extra></CodeBatch>
            </CMSDENALI>
            */

            #endregion

            // take the xml and convert it into something we can deal with
            var xmlItems = XElement.Parse(@xml);
            var items =
                (from xmlItem in xmlItems.Elements("CodeBatch")
                 select new CodeBatchItem
                 {
                     Code = xmlItem.Element("Code").Value,
                     Description = xmlItem.Element("Description").Value ?? "no description",
                     ExtraData = xmlItem.Element("ExtraData").Value ?? "",
                     KeyFields = xmlItem.Element("KeyFields").Value ?? ""    // begbert 10-12-2010 : added this
                 }).ToList();

            var cancelProgressCircle = false;
            if (RequiredControlsValid(true))
            {
                switch (PaneType)
                {
                    case PaneType.TreeView:
                        if (PaneAutoFill == PaneAutofill.Server)
                        {
                            TreeNode parentNode = null;
                            if (!string.IsNullOrEmpty(ParentNodeCaption))
                            {
                                var isExpanded = false;
                                if (treeView.Nodes.Count > 0)
                                {
                                    parentNode = treeView.Nodes[0];
                                    isExpanded = parentNode.IsExpanded;
                                    parentNode.Nodes.Clear();

                                }
                                else
                                {
                                    parentNode = new TreeNode(ParentNodeCaption);
                                    isExpanded = true;
                                    CmsExplorerBarXmlItemNode xmlIN = null;
                                    CmsExplorerBarXmlItemNode tmpXmlIN = null;
                                    try
                                    {
                                        tmpXmlIN = new CmsExplorerBarXmlItemNode(CompanyID)
                                        {
                                            Caption = ParentNodeCaption,
                                            DataType = dataType
                                        };

                                        xmlIN = tmpXmlIN;
                                        tmpXmlIN = null;
                                    }
                                    finally
                                    {
                                        tmpXmlIN?.Dispose();
                                    }
                                    parentNode.Tag = xmlIN;
                                    treeView.Nodes.Add(parentNode);
                                }

                                if (parentNode != null)
                                {
                                    foreach (var codeBatchItem in items)
                                    {
                                        var node = CreateTreeNodeFromXMLData(codeBatchItem, dataType);
                                        if (node != null)
                                            parentNode.Nodes.Add(node);
                                    }

                                    if (isExpanded)
                                        parentNode.Expand();

                                    var xmlIN = parentNode.Tag as CmsExplorerBarXmlItemNode;
                                    if (xmlIN != null)
                                        parentNode.Text = $"{xmlIN.Caption} [{parentNode.Nodes.Count}]";
                                }
                                else
                                {
                                    // oops, something went wrong -- just write the data to the entire pane
                                    // so we don't hold up things
                                    ClearControlData();
                                    foreach (var codeBatchItem in items)
                                    {
                                        var node = CreateTreeNodeFromXMLData(codeBatchItem, dataType);
                                        if (node != null)
                                            treeView.Nodes.Add(node);
                                    }
                                }
                            }
                            else
                            {
                                ClearControlData();
                                foreach (var codeBatchItem in items)
                                {
                                    var node = CreateTreeNodeFromXMLData(codeBatchItem, dataType);
                                    if (node != null)
                                        treeView.Nodes.Add(node);
                                }
                            }
                            // if we are updating the entire node then just turn off progress gauge
                            cancelProgressCircle = true;
                        }
                        else
                        {
                            tnNode.Nodes.Clear();
                            foreach (var codeBatchItem in items)
                            {
                                var node = CreateTreeNodeFromXMLData(codeBatchItem, dataType);
                                if (node != null)
                                    tnNode.Nodes.Add(node);
                            }

                            var xmlIN = tnNode.Tag as CmsExplorerBarXmlItemNode;
                            if (xmlIN != null)
                                tnNode.Text = $"{xmlIN.Caption} [{tnNode.Nodes.Count}]";

                            NodesWaitingUpdate.Remove(nodeID);
                        }
                        break;
                    case PaneType.ListView:
                        ClearControlData();
                        cancelProgressCircle = true;
                        foreach (var codeBatchItem in items)
                        {
                            var node = CreateListViewItemFromXMLData(codeBatchItem, dataType);
                            if (node != null)
                                listView.Items.Add(node);
                        }

                        break;
                    case PaneType.ListBox:
                        ClearControlData();
                        break;
                    case PaneType.RichTextBox:
                        ClearControlData();
                        break;
                }
            }

            // remove the node from the list that we are updating
            if (cancelProgressCircle || NodesWaitingUpdate.Count == 0)
                titleBar.ActivateLC = false;
        }

        /// <summary>
        /// Responsible for parsing UDF code data from an xml string passed to us from the server.
        /// </summary>
        /// <param name="tnNode">The tn node.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="xml">The XML.</param>
        /// <param name="nodeID">The node identifier.</param>
        /// <param name="expandNode">if set to <c>true</c> expand node.</param>
        /// <param name="nbrRecords">The number of records.</param>
        /// <remarks>
        /// Data is in a different format then the code or batch data... see XML sample region in
        /// code below to get an idea of what the XML data will look like.
        /// </remarks>
        /// <seealso cref="PopTheXMLData" />
        public void PopTheUDFXMLData(
            TreeNode tnNode,
            DataType dataType,
            string xml,
            string nodeID,
            bool expandNode,
            long nbrRecords)
        {
            #region XML Sample ===================================================

            /* XML looks like this
             <UDFItems>
                <UDFItem id="Configuration 1" ExtraData=" ">
                    <Code>
                        <Id>Item 1a</Id>
                        <Description>description1</Description>
                    </Code>
                    <Code>
                        <Id>Item 2a</Id>
                        <Description>description2</Description>
                    </Code>
                    <Code>
                        <Id>Item 3a</Id>
                        <Description>description3</Description>
                    </Code>
                </UDFItem>
                <UDFItem id="Configuration 2" ExtraData=" ">
                    <Code>
                        <Id>Item 1b</Id>
                        <Description>description1</Description>
                    </Code>
                    <Code>
                        <Id>Item 2b</Id>
                        <Description>description2</Description>
                    </Code>
                    <Code>
                        <Id>Item 3b</Id>
                        <Description>description3</Description>
                    </Code>
                </UDFItem>
                <UDFItem id="Configuration 3" ExtraData=" ">
                    <Code>
                        <Id>Item 1c</Id>
                        <Description>description1</Description>
                    </Code>
                    <Code>
                        <Id>Item 2c</Id>
                        <Description>description2</Description>
                    </Code>
                    <Code>
                        <Id>Item 3c</Id>
                        <Description>description3</Description>
                    </Code>
                    <Code>
                        <Id>Item 4c</Id>
                        <Description>description4</Description>
                    </Code>
                    <Code>
                        <Id>Item 5c</Id>
                        <Description>description5</Description>
                    </Code>
                    <Code>
                        <Id>Item 6c</Id>
                        <Description>description6</Description>
                    </Code>
                </UDFItem>
            </UDFItems>
             */

            #endregion

            var xmlItems = XElement.Parse(@xml);

            var cancelProgressCircle = false;
            var passCount = 0;                                      // required so clear events work properly
            TreeNode parentNode = null;                             // this will be a false required variable if not a treeview but it can't be helped

            if (RequiredControlsValid(true))
            {
                // discover the unique set of categories from the xml
                var udfCategories =
                    from xmlItem in xmlItems.XPathSelectElements("//UDFItem")
                    select xmlItem;

                // walk through the categories and get the elements
                foreach (var udfCategory in udfCategories)
                {
                    var id = udfCategory.Attribute("id").Value.ToString();
                    var extraData = udfCategory.Attribute("ExtraData").Value.ToString();

                    var udfItems =
                        from xmlItem in xmlItems.Descendants("UDFItem")
                        where xmlItem.Attribute("id").Value == id
                        select xmlItem;

                    // create a collection of objects that came from the file that
                    // match the category in question
                    var items =
                        (from e in udfItems.Elements("Code")
                         select new CodeBatchItem
                         {
                             //RCG - 08/09/2016 - Bug 34107 - Added formatting to handle ampersands. First replace function is for XML coming from C++ modules and second is for XML coming from C# modules.
                             Code = e.Element("Id").Value.ToString().Replace("&amp;", "&").Replace("&", "&&"),
                             Description = e.Element("Description").Value.ToString(),
                             KeyFields = e.Element("KeyFields").Value.ToString() // begbert 11-01-2010 : added this
                         }).ToList<CodeBatchItem>();

                    //RCG - 08/09/2016 - Bug 34107 - Added formatting to handle ampersands. First replace function is for XML coming from C++ modules and second is for XML coming from C# modules.
                    var subParentNode = new TreeNode(
                        $"{id.Replace("&amp;", "&").Replace("&", "&&")} [{items.Count}]");
                    subParentNode.Expand();

                    #region Handle SubParentNode (category header) ===============

                    // now that we have our collection of items and a node that matches
                    // what we want let's populate the information to the node in question
                    switch (PaneType)
                    {
                        case PaneType.TreeView:
                            if (PaneAutoFill == PaneAutofill.Server)
                            {
                                if (!string.IsNullOrEmpty(ParentNodeCaption))
                                {
                                    var isExpanded = false;
                                    if (treeView.Nodes.Count > 0)
                                    {
                                        parentNode = treeView.Nodes[0];
                                        isExpanded = parentNode.IsExpanded;

                                        if (passCount == 0)
                                            parentNode.Nodes.Clear();
                                    }
                                    else
                                    {
                                        parentNode = new TreeNode(ParentNodeCaption);
                                        isExpanded = true;
                                        CmsExplorerBarXmlItemNode xmlIN = null;
                                        CmsExplorerBarXmlItemNode tmpXmlIN = null;
                                        try
                                        {
                                            tmpXmlIN = new CmsExplorerBarXmlItemNode(CompanyID)
                                            {
                                                Caption = ParentNodeCaption,
                                                DataType = dataType
                                            };

                                            xmlIN = tmpXmlIN;
                                            tmpXmlIN = null;
                                        }
                                        finally
                                        {
                                            if (tmpXmlIN != null)
                                                tmpXmlIN.Dispose();
                                            tmpXmlIN = null;
                                        }
                                        parentNode.Tag = xmlIN;
                                        treeView.Nodes.Add(parentNode);
                                    }

                                    // ok, we have the parent node now, let's stick the sub-parent node into
                                    // the parent node nodes collection
                                    parentNode.Nodes.Add(subParentNode);
                                }
                                else
                                {
                                    if (passCount == 0)
                                        ClearControlData();

                                    treeView.Nodes.Add(subParentNode);
                                }
                            }
                            else if (PaneAutoFill == PaneAutofill.None && tnNode != null)
                            {
                                if (passCount == 0)
                                    tnNode.Nodes.Clear();

                                tnNode.Nodes.Add(subParentNode);
                            }
                            break;
                        case PaneType.ListBox:
                            break;
                        case PaneType.ListView:
                            break;
                        case PaneType.RichTextBox:
                            break;
                    }

                    #endregion

                    // always make the ID node, even if there are no children - the absence of information
                    // is information

                    #region Block in the Codes we discovered =====================

                    // if there are children (aka. items.count > 0) there are going to be sub-nodes
                    if (items.Count() > 0)
                    {
                        switch (PaneType)
                        {
                            case PaneType.TreeView:
                                var Enabled = false;
                                if (tnNode.Tag != null)
                                    Enabled = ((CmsExplorerBarXmlItemNode)tnNode.Tag).Enabled;
                                if (subParentNode != null)
                                {
                                    foreach (var codeBatchItem in items)
                                    {
                                        codeBatchItem.Enabled = Enabled;
                                        var node = CreateTreeNodeFromXMLData(codeBatchItem, dataType);
                                        if (node != null)
                                            subParentNode.Nodes.Add(node);
                                    }
                                }
                                break;
                            case PaneType.ListBox:
                                break;
                            case PaneType.ListView:
                                break;
                            case PaneType.RichTextBox:
                                break;
                        }
                    }

                    #endregion

                    passCount++;
                }   // end of foreach
            }

            cancelProgressCircle = true;

            // remove the node from the list that we are updating
            if (Parent != null && Parent.HostingControl != null)
                if (cancelProgressCircle || NodesWaitingUpdate.Count == 0)
                    titleBar.ActivateLC = false;

        }

        /// <summary>
        /// Translate UDF to specific UDF
        /// </summary>
        /// <param name="dt">The data type.</param>
        /// <param name="KeyFields">The key fields.</param>
        /// <returns></returns>
        private bool GetUDFSecurityRight(
            DataType dt,
            string KeyFields)
        {
            var xmlItems = XElement.Parse(@"<ROOT>" + @KeyFields + @"</ROOT>");

            var CurUDF = Convert.ToInt32(xmlItems.Element("nCurUDF"));

            var bolReturn = false;

            var NewDT = dt;

            switch (dt)
            {
                case DataType.UserDefinedAccountsPayable:
                    NewDT = CurUDF == 0 ? DataType.UserDefined1AccountsPayable : DataType.UserDefined2AccountsPayable;
                    break;
                case DataType.UserDefinedAccountsReceivable:
                    NewDT = CurUDF == 0 ? DataType.UserDefined1AccountsReceivable : DataType.UserDefined2AccountsReceivable;
                    break;
                case DataType.UserDefinedInventory:
                    NewDT = CurUDF == 0 ? DataType.UserDefined1Inventory : DataType.UserDefined2Inventory;
                    break;
            }

            var securityPath = CmsUtility.GetSecurityPath(DataType);
            bolReturn = ModuleSettings.Instance.DetermineSecurityRight(securityPath);
            return bolReturn;
        }

        /// <summary>
        /// Allows updating the hosting control from an outside influence; such as user
        /// clicking primary title bar on primary hosting control - thus triggering
        /// a refresh all event to occur at the local level to the explorer bar
        /// </summary>
        public void RefreshControl()
        {
            // update the control
            if (titleBar.AllowRefreshData)
                titleBar_RefreshControl(this, EventArgs.Empty);
        }

        /// <summary>
        /// Function called when the user opts to refresh the data for the current
        /// pane.
        /// </summary>
        /// <remarks>
        /// Request for data from the pane level will originate here.
        /// </remarks>
        /// <seealso cref="PopTheXMLData" />
        public void RefreshData()
        {
            switch (PaneType)
            {
                case PaneType.TreeView:
                    // determine if the pane we are working is nothing more than a treeview
                    // with a parent node and data attached.
                    if (DataType != DataType.None &&
                        PaneAutoFill == PaneAutofill.Server)
                        OnRequestServerData(DataType, ID.ToString(), "", MaxItems, false);
                    else
                        WalkTreeNodes();
                    break;
                case PaneType.ListBox:
                case PaneType.ListView:
                case PaneType.RichTextBox:
                    if (DataType != DataType.None &&
                        Parent != null)
                        OnRequestServerData(DataType, ID.ToString(), "", MaxItems, false);
                    break;
            }
            if (titleBar != null)
                titleBar.ActivateLC = false;
        }

        /// <summary>
        /// Refresh information for one node.
        /// </summary>
        /// <param name="nodeId">The node identifier.</param>
        public void RefreshDataForNode(
            Guid nodeId)
        {
            Cursor = Cursors.WaitCursor;
            var tnNode = FindTreeNodeWithNodeId(nodeId);
            if (tnNode != null)
            {
                tnNode.ForeColor = Color.DarkGray;
                var itemNode = (CmsExplorerBarXmlItemNode)tnNode.Tag;
                treeView.SelectedNode = tnNode;
            }
            Cursor = Cursors.Default;
        }

        /// <summary>
        /// Finds a node in the treeview with a node that matches
        /// </summary>
        /// <param name="nodeId">The node identifier.</param>
        /// <returns></returns>
        public TreeNode FindTreeNodeWithNodeId(
            Guid nodeId)
        {
            TreeNode tnNode = null;
            foreach (TreeNode tn in treeView.Nodes)
            {
                var node = (CmsExplorerBarXmlItemNode)tn.Tag;
                if (node.NodeId == nodeId)
                {
                    tnNode = tn;
                    break;
                }
            }
            return tnNode;
        }

        /// <summary>
        /// Returns the proper type of node type that matches a datatype; ultimately
        /// used to determine the type of context menu to display when the user
        /// right clicks on an object.
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <returns></returns>
        public static NodeType GetProperNodeTypeFromDataType(
            DataType dataType)
        {
            var retValue = NodeType.NoAction;
            switch (dataType)
            {
                case DataType.AccountsPayableEnterBillsBatches:
                case DataType.AccountsPayablePayBillsBatches:
                case DataType.AccountsReceivableBatches:
                case DataType.BankReconciliationActivityBatches:
                case DataType.BankReconciliationBatches:
                case DataType.GeneralLedgerBatches:
                case DataType.InventoryBatches:
                case DataType.JobCostActivityBatches:
                case DataType.APEnterBillsBatches:
                // JEPK 7/6/2015: PBI 26582:JC_Navigation Screen batches
                case DataType.SAMakeToOrderBatches:
                case DataType.JobCostMakeToStockBatches:
                case DataType.OrderEntryBatches:
                case DataType.PurchaseOrderEntryBatches:
                case DataType.PurchaseOrderReceiveBatches:
                // InTimeTec: 02/04/2014: HS: 7595 PR_Workflow and new Navigation
                case DataType.PayrollBatches:
                    retValue = NodeType.Batch;
                    break;
                case DataType.None:
                    break;
                default:
                    retValue = NodeType.Code;
                    break;
            }
            return retValue;
        }

        #endregion

        /// <summary>
        /// Returns the shortened name used for the Image key
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="enabled">if set to <c>true</c> enabled.</param>
        /// <returns></returns>
        public static string ImageKeyMaker(
            string path,
            bool enabled)
        {
            var imageKey = string.Empty;

            if (!string.IsNullOrEmpty(path))
            {
                imageKey = new FileInfo(path).Name;
                if (!enabled)
                    imageKey = $"{imageKey}_DISABLED";
            }
            return imageKey;
        }

        #region Process Node =====================================================

        /// <summary>
        /// Determine if the node in question could possibly have an action attached to it.
        /// </summary>
        /// <param name="itemNode">The item node.</param>
        /// <returns></returns>
        public static bool NodeIsActionItem(
            CmsExplorerBarXmlItemNode itemNode)
        {
            var retValue = false;
            if (itemNode == null) return retValue;

            if (itemNode.NodeType == NodeType.Batch ||
                itemNode.NodeType == NodeType.Code ||
                itemNode.NodeType == NodeType.DefaultView ||
                itemNode.NodeType == NodeType.ProcessInterfaceMap ||
                itemNode.NodeType == NodeType.Report ||
                itemNode.NodeType == NodeType.ShellCommand ||
                itemNode.NodeType == NodeType.Helplink ||
                itemNode.NodeType == NodeType.Hyperlink)
                retValue = true;
            else if (itemNode.NodeType == NodeType.CmsInternalCommand)
                retValue = itemNode.Enabled;
            return retValue;
        }

        /// <summary>
        /// Creates an event argument from an Xml object, used for various methods
        /// and events
        /// </summary>
        /// <param name="xmlReport">The XML report.</param>
        /// <returns></returns>
        /// <remarks>
        /// Notice that this really execute anything, it just creates the argument that is passed
        /// through the delegate/event stack up to other controls. There are currently multiple
        /// events associated with reports: ReportExecute and ReportPreview
        /// </remarks>
        public static ExplorerBarReportMapEventArgs ProcessReportRequest(
            CmsExplorerBarXmlReport xmlReport)
        {
            if (xmlReport == null) return null;
            var rmEA = new ExplorerBarReportMapEventArgs(xmlReport.Report)
            {
                ReportId = xmlReport.ReportId
            };
            return rmEA;
        }

        #endregion

        #endregion

        #region Overridden Methods ===============================================

        ///// <summary>
        /////
        ///// </summary>
        ///// <param name="e"></param>
        //protected override void OnPaintBackground(
        //    PaintEventArgs e)
        //{
        //    base.OnPaintBackground(e);
        //}

        ///// <summary>
        /////
        ///// </summary>
        ///// <param name="e"></param>
        //protected override void OnPaint(
        //    PaintEventArgs e)
        //{
        //    base.OnPaint(e);
        //}

        ///// <summary>
        /////
        ///// </summary>
        ///// <param name="eventArgs"></param>
        //protected override void OnResize(
        //    EventArgs eventArgs)
        //{
        //    base.OnResize(eventArgs);
        //}

        #endregion

        #region Event Management =================================================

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
        /// Called when request server data.
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="controlId">The control identifier.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="maxItems">The maximum items.</param>
        /// <param name="expandNode">if set to <c>true</c> expand node.</param>
        private void OnRequestServerData(
            DataType dataType,
            string controlId,
            string nodeId,
            int maxItems,
            bool expandNode)
        {
            if (RequestServerData != null)
            {
                if (Parent != null && Parent.HostingControl != null)
                    titleBar.ActivateLC = true;

                RequestServerData(this, new ServerDataEventArgs(dataType, controlId, nodeId, maxItems, expandNode));

                // append the node id to the nodes waiting update whenever we request data
                if (Parent != null && Parent.HostingControl != null)
                    if (!string.IsNullOrEmpty(nodeId))
                        NodesWaitingUpdate.Add(nodeId);
            }
        }

        /// <summary>
        /// Request a lookup from the system
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="seedValue">The seed value.</param>
        private void OnRequestLookup(
            DataType dataType,
            string seedValue)
        {
            if (RequestLookup != null)
                RequestLookup(this, new LookupEventArgs(dataType, seedValue));
        }

        /// <summary>
        /// user wants to execute an external command -- see click method of this class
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
        /// Raise an event to execute the report
        /// </summary>
        /// <param name="reportArgs">The <see cref="ReportCommandEventArgs"/> instance containing the event data.</param>
        private void OnReportCommand(
            ReportCommandEventArgs reportArgs)
        {
            if (ReportCommand != null)
                ReportCommand(this, reportArgs);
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

        /*
        /// <summary>
        /// User wants to execute a report
        /// </summary>
        /// <param name="e"></param>
        private void OnReportExecute(ExplorerBarReportMapEventArgs e)
        {
            if (ReportExecute != null)
                ReportExecute(this, e);
        }
         */

        /// <summary>
        /// User wants to show a navigation map in the hosting control
        /// </summary>
        /// <param name="e">The <see cref="CmsGenericNavigateToMapEventArgs"/> instance containing the event data.</param>
        private void OnNavigateToMap(
            CmsGenericNavigateToMapEventArgs e)
        {
            if (NavigateToMap != null)
                NavigateToMap(this, e);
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
        /// Show the default controls for whatever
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
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs"/> instance containing the event data.</param>
        private void OnShowContextMenu(
            ExBShowContextMenuEventArgs e)
        {
            if (ShowContextMenu != null)
                ShowContextMenu(this, e);
        }

        /// <summary>
        /// If a node is clicked that has a context menu attached to it,
        /// this will cause the system to scan through the context menu
        /// attached to the type of node and execute.
        /// </summary>
        /// <param name="e">The <see cref="ExBShowContextMenuEventArgs"/> instance containing the event data.</param>
        private void OnExecuteDefaultContextMenu(
            ExBShowContextMenuEventArgs e)
        {
            if (ExecuteDefaultContextMenu != null)
                ExecuteDefaultContextMenu(this, e);
        }

        #endregion

        #region TitleBar Event Management ========================================

        /// <summary>
        /// Called when the user chooses to refresh the control
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void titleBar_RefreshControl(
            object sender,
            EventArgs e) =>
            RefreshData();

        /// <summary>
        /// User has clicked on the titlebar - focus on the proper
        /// control based on the type
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void titleBar_Clicked(
            object sender,
            EventArgs e)
        {
            switch (paneType)
            {
                case PaneType.ListBox:
                    if (listBox != null)
                        listBox.Focus();
                    break;
                case PaneType.ListView:
                    if (listView != null)
                        listView.Focus();
                    break;
                case PaneType.None:
                    break;
                case PaneType.RichTextBox:
                    if (richTextbox != null)
                        richTextbox.Focus();
                    break;
                case PaneType.TreeView:
                    if (treeView != null)
                        treeView.Focus();
                    break;
            }
        }

        #endregion

        #region Control Initialization && Mouse Events ===========================

        #region TreeView =========================================================

        /// <summary>
        /// Initialize the treeview control
        /// </summary>
        [SecuritySafeCritical()]
        private void InitializeTreeView()
        {
            // set the version of the treeview to 5.7 see - Microsoft Bug
            // http://forums.microsoft.com/MSDN/ShowPost.aspx?PostID=51330&SiteID=1
            const int CCM_FIRST = 0x2000;
            const int CCM_SETVERSION = (CCM_FIRST + 0x0007);

            Controls.Remove(titleBar);
            treeView = new TreeView
            {
                ShowNodeToolTips = true,
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window,
                ImageList = imageList,
                DrawMode = TreeViewDrawMode.OwnerDrawText,                             // allows us to change the font color for the node

                ItemHeight = 18,                                                       // added to allow height for bitmaps (16x16)
                HideSelection = false
            };

            var msg = Message.Create(treeView.Handle, CCM_SETVERSION, new IntPtr(5), new IntPtr(0));
            DefWndProc(ref msg);

            treeView.DrawNode += new DrawTreeNodeEventHandler(treeView_DrawNode);
            treeView.MouseClick += new MouseEventHandler(treeView_MouseClick);
            treeView.AfterSelect += new TreeViewEventHandler(treeView_AfterSelect);
            treeView.DoubleClick += new EventHandler(treeView_DoubleClick);
            treeView.GotFocus += new EventHandler(treeView_GotFocus);
            treeView.MouseMove += new MouseEventHandler(treeView_MouseMove);
            treeView.MouseHover += new EventHandler(treeView_MouseHover);
            treeView.MouseDown += new MouseEventHandler(treeView_MouseDown);
            treeView.MouseUp += new MouseEventHandler(treeView_MouseUp);

#if (DEBUG && MYTEST)
            for (int x = 0; x <= 10; x++)
            {
                TreeNode tnNode = new TreeNode($"Test Node {x}");
                tnNode.NodeFont = nodeFontRegular;
                treeView.Nodes.Add(tnNode);
            }
#endif

            Controls.Add(treeView);
            Controls.Add(titleBar);
            treeView.Refresh();
        }

        /// <summary>
        /// Handles the MouseUp event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void treeView_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            TrackMouseButton(e);
            base.OnMouseUp(e);
        }

        /// <summary>
        /// Handles the MouseDown event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void treeView_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            TrackMouseButton(e);
            base.OnMouseMove(e);
        }

        /// <summary>
        /// Handles the DrawNode event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DrawTreeNodeEventArgs" /> instance containing the event data.</param>
        private void treeView_DrawNode(
            object sender,
            DrawTreeNodeEventArgs e)
        {
            var node = e.Node.Tag as CmsExplorerBarXmlItemNode;

            // don't call the base or it will goof up the display!
            // capture the selected/focused states.
            var isFocused = (e.State & TreeNodeStates.Focused) != 0;
            var isSelected = (e.State & TreeNodeStates.Selected) != 0;

            // set up default colors
            var color = SystemColors.WindowText;
            var backColor = treeView.BackColor;                       // default value for the backColor, if
                                                                      // this starts acting up again, define
                                                                      // the backColor in the initialization
                                                                      // of the tree view control

            if (isFocused && isRightMouseDown)
            {
                // right click on a node
                color = SystemColors.HighlightText;
                backColor = SystemColors.Highlight;
            }
            else if (isSelected && !isRightMouseDown)
            {
                // if the node is selected and we're not right clicking on another node
                color = SystemColors.HighlightText;
                backColor = SystemColors.Highlight;
            }

            // DG.11.19.2010 Modified to handle disabled items, text color was wrong when the item was
            // disabled - was checking against the enabled state of the pane, not the enabled state of the control
            // adjust the color of the text
            if (node != null && !node.Enabled && !isSelected && !isRightMouseDown)
                color = SystemColors.GrayText;
            else if (node != null && !node.Enabled && isSelected && !isRightMouseDown)
                color = SystemColors.InactiveCaptionText;

            using (Brush sb = new SolidBrush(backColor))
                e.Graphics.FillRectangle(sb, e.Bounds);

            var flags = TextFormatFlags.Left |
                        TextFormatFlags.SingleLine |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis;

            var normalFont = e.Node.TreeView.Font;
            TextRenderer.DrawText(e.Graphics, e.Node.Text, normalFont, e.Bounds, color, backColor, flags);
        }

        /// <summary>
        /// Handles the MouseClick event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void treeView_MouseClick(
            object sender,
            MouseEventArgs e)
        {
            var tnNode = treeView.GetNodeAt(e.X, e.Y);
            if (tnNode == null) return;

            if (tnNode.Tag is CmsExplorerBarXmlItemNode)
            {
                var itemNode = (CmsExplorerBarXmlItemNode)tnNode.Tag;
                // Sanity check code to diagnose enabled state, uncomment this block if you need to check the enabled state
                // of a node
                /*
                if (e.Button == MouseButtons.Right)
                {
                    MessageBox.Show(string.Format("Enabled State: {0}", itemNode.Enabled.ToString()),
                        "Enabled State", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else
                 */
                {
                    // raise an event and let the world know we just changed focus item
                    var args = new ExplorerBarFocusedItemChangedEventArgs(
                        tnNode.Text,
                        (CmsExplorerBarXmlItemNode)tnNode.Tag);
                    OnCurrentFocusedItemChanged(args);

                    if (e.Button == MouseButtons.Left && tnNode != lastTreeNode)
                    {
                        if (tnNode.Nodes.Count == 0)
                        {
                            lastTreeNode = tnNode;
                            ProcessItemNode(itemNode, false);
                        }
                    }
                    else if (e.Button == MouseButtons.Right)
                    {
                        // DG.11.21.2010 - #1-35084 - Do not allow the user to access context menus
                        // if they don't have access rights
                        if (itemNode.Enabled && itemNode.Activated)
                        {
                            var pt = new Point(e.X, e.Y);
                            DisplayContextMenuForItemNode(itemNode, pt);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the AfterSelect event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TreeViewEventArgs" /> instance containing the event data.</param>
        private void treeView_AfterSelect(
            object sender,
            TreeViewEventArgs e)
        {
            if (e.Node == null ||
                (lastTreeNode != null &&
                 e.Node == lastTreeNode))
                return;

            // raise an event and let the world know we just changed focus item
            var args = new ExplorerBarFocusedItemChangedEventArgs(
                e.Node.Text,
                (CmsExplorerBarXmlItemNode)e.Node.Tag);
            OnCurrentFocusedItemChanged(args);

            // if this is at the end of the function then it never get's set properly
            // if the processItemNode function forces the control to lose focus such as
            // through message box or whatever - GotFocus forces the AfterSelect method
            // to be processed.
            lastTreeNode = e.Node;

            var itemNode = (CmsExplorerBarXmlItemNode)e.Node.Tag;
            ProcessItemNode(itemNode, false);
            lastTreeNode = e.Node;
        }

        /// <summary>
        /// Handles the DoubleClick event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void treeView_DoubleClick(
            object sender,
            EventArgs e)
        {
            var tnNode = ((TreeView)sender).SelectedNode;
            if (tnNode == null) return;

            // raise an event and let the world know we just changed focus item
            var args = new ExplorerBarFocusedItemChangedEventArgs(
                tnNode.Text,
                (CmsExplorerBarXmlItemNode)tnNode.Tag);
            OnCurrentFocusedItemChanged(args);

            // what we came here for
            var itemNode = (CmsExplorerBarXmlItemNode)tnNode.Tag;
            ProcessItemNode(itemNode, true);
            lastTreeNode = tnNode;
        }

        /// <summary>
        /// The control get's focus
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void treeView_GotFocus(
            object sender,
            EventArgs e)
        {
            // JEPK 12/16/2014 PBI 25674:ALL_Review first chance exceptions. unexpectedly we got here and treeView was null, but an exception could cause even more unexpected results here.
            if (treeView == null) return;
            var tnNode = treeView.SelectedNode;
            if (lastTreeNode != tnNode)
            {
                var tvea = new TreeViewEventArgs(tnNode);
                treeView_AfterSelect(treeView, tvea);
            }
        }

        /// <summary>
        /// User is moving the mouse down the control, change the mousePointer
        /// to a hand based on if the item is an action item.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void treeView_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            TrackMouseButton(e);
            base.OnMouseMove(e);

            /*
            TreeNode tnNode = treeView.GetNodeAt(e.X, e.Y);
            if (tnNode != null)
            {
                CmsExplorerBarXmlItemNode itemNode = (CmsExplorerBarXmlItemNode)tnNode.Tag;
                if (NodeIsActionItem(itemNode))
                    Cursor = Cursors.Hand;
                else
                    Cursor = Cursors.Default;

            }
            else
            {
                Cursor = Cursors.Default;
            }*/
        }

        /// <summary>
        /// Handles the MouseHover event of the treeView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void treeView_MouseHover(
            object sender,
            EventArgs e)
        {
            //toolTip.SetToolTip(treeView, "mouse hover");
        }

        /// <summary>
        /// Tracks the mouse button.
        /// </summary>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void TrackMouseButton(
            MouseEventArgs e)
        {
            isLeftMouseDown = e.Button == MouseButtons.Left;
            isRightMouseDown = e.Button == MouseButtons.Right;
        }

        #endregion

        #region ListView Control =================================================

        /// <summary>
        /// Initialize the listview control
        /// </summary>
        private void InitializeListView()
        {
            // we need to remove the titleBar control from the control
            // collection so placement of the control falls into line properly
            Controls.Remove(titleBar);
            imageList.Images.Clear();

            listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                SmallImageList = imageList,
                LargeImageList = imageList
            };
            //listView.View = View.List;
            //listView.HideSelection = false;
            //listView.ShowItemToolTips = true;

            // since the listview control's view is set to View.Detail we require columnHeader information
            ColumnHeader ch1 = null;
            ColumnHeader tmpCh1 = null;
            try
            {
                tmpCh1 = new ColumnHeader
                {
                    Text = "Item",
                    Width = -2                                                         // this forces the column width to be whatever space is available
                };

                ch1 = tmpCh1;
                tmpCh1 = null;
            }
            finally
            {
                tmpCh1?.Dispose();
            }
            listView.Columns.Add(ch1);

            listView.MouseClick += new MouseEventHandler(listView_MouseClick);
            listView.DoubleClick += new EventHandler(listView_DoubleClick);
            listView.GotFocus += new EventHandler(listView_GotFocus);
            listView.MouseMove += new MouseEventHandler(listView_MouseMove);
            listView.KeyUp += new KeyEventHandler(listView_KeyUp);

            Controls.Add(listView);
            Controls.Add(titleBar);

#if (DEBUG && MYTEST)
            for (int x = 0; x <= 10; x++)
            {
                ListViewItem lvi = new ListViewItem($"Listview item: {x}");
                lvi.Font = nodeFontRegular;
                listView.Items.Add(lvi);
            }
#endif
            listView.Refresh();
        }

        /// <summary>
        /// Handles the KeyUp event of the listView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs" /> instance containing the event data.</param>
        private void listView_KeyUp(
            object sender,
            KeyEventArgs e)
        {
        }

        /// <summary>
        /// User is clicking on the listview item
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void listView_MouseClick(
            object sender,
            MouseEventArgs e)
        {
        }

        /// <summary>
        /// Handles the DoubleClick event of the listView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void listView_DoubleClick(
            object sender,
            EventArgs e)
        {
        }

        /// <summary>
        /// Handles the GotFocus event of the listView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void listView_GotFocus(
            object sender,
            EventArgs e)
        {
        }

        /// <summary>
        /// Handles the MouseMove event of the listView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void listView_MouseMove(
            object sender,
            MouseEventArgs e)
        {

            var lvi = listView.GetItemAt(e.X, e.Y);
            if (lvi != null)
            {
                var itemNode = (CmsExplorerBarXmlItemNode)lvi.Tag;
                Cursor = NodeIsActionItem(itemNode) ? Cursors.Hand : Cursors.Default;

                if (lvi != currentListViewItem)
                    toolTip.SetToolTip(listView, lvi.Text);
            }
            else
                Cursor = Cursors.Default;

            currentListViewItem = lvi;
        }

        #endregion

        #region ListBox Control Management =======================================

        /// <summary>
        /// Initializes the list box control
        /// </summary>
        private void InitializeListBox()
        {
            Controls.Remove(titleBar);
            imageList.Images.Clear();
            listBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = nodeFontRegular
            };

            listBox.MouseDown += new MouseEventHandler(listBox_MouseDown);
            listBox.MouseClick += new MouseEventHandler(listBox_MouseClick);
            listBox.DoubleClick += new EventHandler(listBox_DoubleClick);
            listBox.GotFocus += new EventHandler(listBox_GotFocus);
            listBox.MouseMove += new MouseEventHandler(listBox_MouseMove);
            listBox.KeyUp += new KeyEventHandler(listBox_KeyUp);

#if (DEBUG && MYTEST)
            for (int x = 0; x <= 10; x++)
            {
                listBox.Items.Add(string.Format("Test Listbox Item {0}", x));
            }
#endif
            Controls.Add(listBox);
            Controls.Add(titleBar);
        }

        /// <summary>
        /// HACK: This is necessary to capture the right mouse button, for some reason it is
        /// not captured on the mouse click command in the listbox
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void listBox_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            var itemNode = (CmsExplorerBarXmlItemNode)listBox.SelectedItem;
            if (e.Button == MouseButtons.Right &&
                itemNode != null)
            {
                SafeNativeMethods.MessageBeep(4);
                var pt = new Point(e.X, e.Y);
                DisplayContextMenuForItemNode(itemNode, pt);
            }
        }

        /// <summary>
        /// Handles the KeyUp event of the listBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs" /> instance containing the event data.</param>
        private void listBox_KeyUp(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down ||
                e.KeyCode == Keys.Up)
            {
                var itemNode = (CmsExplorerBarXmlItemNode)listBox.SelectedItem;

                // raise an event and let the world know we just changed focus item
                var args = new ExplorerBarFocusedItemChangedEventArgs(
                    itemNode.Caption,
                    itemNode);
                OnCurrentFocusedItemChanged(args);
            }
        }

        /// <summary>
        /// Handles the MouseClick event of the listBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void listBox_MouseClick(
            object sender,
            MouseEventArgs e)
        {
            var itemNode = (CmsExplorerBarXmlItemNode)listBox.SelectedItem;
            if (itemNode != null)
            {
                // raise an event and let the world know we just changed focus item
                var args = new ExplorerBarFocusedItemChangedEventArgs(
                    itemNode.Caption,
                    itemNode);
                OnCurrentFocusedItemChanged(args);

                if (e.Button == MouseButtons.Left)
                    // what we came here for
                    ProcessItemNode(itemNode, false);
            }
        }

        /// <summary>
        /// Handles the DoubleClick event of the listBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void listBox_DoubleClick(
            object sender,
            EventArgs e)
        {
            var itemNode = (CmsExplorerBarXmlItemNode)listBox.SelectedItem;

            // raise an event and let the world know we just changed focus item
            var args = new ExplorerBarFocusedItemChangedEventArgs(
                itemNode.Caption,
                itemNode);
            OnCurrentFocusedItemChanged(args);

            // what we came here for
            ProcessItemNode(itemNode, true);
        }

        /// <summary>
        /// Handles the GotFocus event of the listBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void listBox_GotFocus(
            object sender,
            EventArgs e)
        {
            if (listBox.Items.Count == 0) return;

            if (listBox.SelectedIndex == -1)
                listBox.SelectedIndex = 0;

            var itemNode = (CmsExplorerBarXmlItemNode)listBox.SelectedItem;

            // raise an event and let the world know we just changed focus item
            var args = new ExplorerBarFocusedItemChangedEventArgs(
                itemNode.Caption,
                itemNode);
            OnCurrentFocusedItemChanged(args);
        }

        /// <summary>
        /// Display a tool tip for the item that the user is currently focused on
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs" /> instance containing the event data.</param>
        private void listBox_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            var pt = new Point(e.X, e.Y);
            var index = listBox.IndexFromPoint(pt);
            if (index != -1)
            {
                var itemNode = (CmsExplorerBarXmlItemNode)listBox.Items[index];
                if (itemNode != null)
                {
                    Cursor = NodeIsActionItem(itemNode) ? Cursors.Hand : Cursors.Default;
                    toolTip.SetToolTip(listBox, itemNode.Caption);
                }
            }
        }

        #endregion

        #region RichTextBox Control Management ===================================

        /// <summary>
        /// Initializes the rich text box
        /// </summary>
        private void InitializeRichTextBox()
        {
            Controls.Remove(titleBar);
            imageList.Images.Clear();

            richTextbox = new RichTextBox();
            richTextbox.Dock = DockStyle.Fill;
            richTextbox.Font = nodeFontRegular;
#if DEBUG
            richTextbox.Text = "Rich text box text...";
#endif
            Controls.Add(richTextbox);
            Controls.Add(titleBar);
        }

        #endregion

        #endregion

        #region Control Population Methods =======================================

        /// <summary>
        /// This function is necessary to populate information in the control
        /// with data that is assigned the function.
        /// </summary>
        /// <remarks>
        /// Since various controls have different population methods we use this
        /// one main routine to be the switching cop for the data
        /// </remarks>
        private void PopulateHostedControl()
        {
            if (itemNodeList == null ||
                paneType == PaneType.None)
                return;

            if (!RequiredControlsValid(true)) return;

            if (Parent.HostingControl == null)
                titleBar.EnableRefresh = false;

            switch (paneType)
            {
                case PaneType.ListBox:
                    PopulateListboxControl();
                    break;
                case PaneType.ListView:
                    PopulateListViewControl();
                    break;
                case PaneType.RichTextBox:
                    PopulateRichTextBoxControl();
                    break;
                case PaneType.TreeView:
                    PopulateTreeViewControl();
                    break;
            }
        }

        #region Node Creation for different types ================================

        /// <summary>
        /// Required for data coming in from the server. Additional data
        /// required for proper processing when the user is Refresh'ing'
        /// Data on the pane. We don't require a lot of information when
        /// we make the request from the server so we need to build up
        /// the ItemNode data like it was predefined so we can make a
        /// node.
        /// </summary>
        /// <param name="codeBatchItem">The code batch item.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <returns></returns>
        /// <seealso cref="PopTheXMLData" />
        private CmsExplorerBarXmlItemNode CreateXmlItemNode(
            CodeBatchItem codeBatchItem,
            DataType dataType)
        {
            CmsExplorerBarXmlItemNode xmlItemNode = null;
            CmsExplorerBarXmlItemNode tmpXmlItemNode = null;
            try
            {
                tmpXmlItemNode = new CmsExplorerBarXmlItemNode(CompanyID)
                {
                    Caption = codeBatchItem.Code,
                    Description = codeBatchItem.Description,

                    DataType = dataType,
                    NodeType = GetProperNodeTypeFromDataType(dataType),
                    InternalSysData = codeBatchItem.Code,
                    KeyFields = codeBatchItem.KeyFields    // begbert 10-12-2010 : added this
                };

                tmpXmlItemNode.SynchronizeSecuritySettingsWithCurrentSettings();

                xmlItemNode = tmpXmlItemNode;
                tmpXmlItemNode = null;
            }
            finally
            {
                tmpXmlItemNode?.Dispose();
            }

            return xmlItemNode;
        }

        /// <summary>
        /// Creates a tree node from data coming from XML
        /// </summary>
        /// <param name="codeBatchItem">The code batch item.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <returns></returns>
        /// <seealso cref="CreateTreeNodeFromDefinition" />
        private TreeNode CreateTreeNodeFromXMLData(
            CodeBatchItem codeBatchItem,
            DataType dataType)
        {
            var xmlItemNode = CreateXmlItemNode(codeBatchItem, dataType);
            return CreateTreeNodeFromDefinition(xmlItemNode);
        }

        /// <summary>
        /// Creates a listview item from data coming in from XML
        /// </summary>
        /// <param name="codeBatchItem">The code batch item.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <returns></returns>
        private ListViewItem CreateListViewItemFromXMLData(
            CodeBatchItem codeBatchItem,
            DataType dataType)
        {
            var xmlItemNode = CreateXmlItemNode(codeBatchItem, dataType);
            return CreateListViewItemFromDefinition(xmlItemNode);
        }

        /// <summary>
        /// Default method to create a tree node in the treeview control
        /// </summary>
        /// <param name="xmlItemNode">The XML item node.</param>
        /// <returns></returns>
        /// <remarks>
        /// Any time that we a see a TreeNode - it goes through this method -
        /// even on creation of nodes coming from the server. DO NOT USE ANY
        /// OTHER METHOD TO DO THE ACTUAL GRUNT WORK OF BUILDING THE NODE - IF
        /// YOU DO, YOU WILL REPEAT A LOT OF CODE
        /// </remarks>
        /// <seealso cref="CreateTreeNodeFromXMLData" />
        private TreeNode CreateTreeNodeFromDefinition(
            CmsExplorerBarXmlItemNode xmlItemNode)
        {
            var tnNode = new TreeNode
            {
                NodeFont = nodeFontRegular,
                Tag = xmlItemNode                       // store the xml information
            };

            if (!xmlItemNode.Visible) return null;

            // synchronize the security settings for the node
            xmlItemNode.SynchronizeSecuritySettingsWithCurrentSettings();

            // graphicsHandle setting the caption for the node.
            if (string.IsNullOrEmpty(xmlItemNode.Caption) && xmlItemNode.ItemNodeList.Count > 0)
                tnNode.Text = ParentNodeCaption;
            else
                tnNode.Text = xmlItemNode.Caption;

            tnNode.ToolTipText = xmlItemNode.Description;
            if (xmlItemNode.ExpandNode)
                tnNode.Expand();

            #region Image Manipulation ===========================================

            Bitmap tmpBitmap = null;
            var imageKey = string.Empty;
            var commonKeys = false;

            switch (xmlItemNode.NodeType)
            {
                case NodeType.ShellCommand:
                    tmpBitmap = CmsSharedMethods.DetermineShellProcessImage(xmlItemNode.ShellProcess, new Size(16, 16));
                    imageKey = CmsSharedMethods.DetermineShellProcessImageKey(xmlItemNode.ShellProcess);
                    commonKeys = true;
                    break;
                case NodeType.Hyperlink:
                    //RCG - 09/12/2019 - Bug 50087 - Use generic icon
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(),
                                                                      "CmsDenaliUIControls.Resources.Globe Refresh.ico",
                                                                      new Size(16, 16));
                    imageKey = HyperlinkKey;
                    commonKeys = true;
                    break;
                case NodeType.Helplink:
                    // always use the ? in the square
                    //  PBI 47270   10/03/2018  mvt - Changed icons to new black and orange versions
                    //tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Symbol Help 2.ico", new Size(16, 16));
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(),
                                                                      "CmsDenaliUIControls.Resources.Question Mark.ico",
                                                                      new Size(16, 16));
                    imageKey = HelpKey;
                    commonKeys = true;
                    break;
                case NodeType.Report:
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(),
                                                                      "CmsDenaliUIControls.Resources.Transaction.ico",
                                                                      new Size(16, 16));
                    if (string.IsNullOrEmpty(xmlItemNode.ImagePath))
                    {
                        if (xmlItemNode.Enabled)
                        {
                            tnNode.ImageKey = ReportKey;
                            tnNode.SelectedImageKey = ReportKey;

                            UpdateImageListTreeView(tnNode.ImageKey, tmpBitmap);
                        }
                        else
                        {
                            // create a disabled report in the image
                            tnNode.ImageKey = ReportKeyDisabled;
                            tnNode.SelectedImageKey = ReportKeyDisabled;

                            // create the disabled image if we need to
                            var bmpDisabled = CMSharedMethods.DisabledImage(tmpBitmap);
                            UpdateImageListTreeView(ReportKeyDisabled, bmpDisabled);
                        }
                    }
                    else
                    {
                        // DG.11.21.2010 - 1-35109 - Issue to handle user overriding the image
                        if (LoadImageKey(xmlItemNode.ImagePath, false))
                            tnNode.ImageKey = ImageKeyMaker(xmlItemNode.ImagePath, xmlItemNode.Enabled);
                        else
                            tnNode.ImageKey = xmlItemNode.Enabled ? defaultImageKey : defaultImageKeyDisabled;

                        if (string.IsNullOrEmpty(xmlItemNode.SelectedImagePath))
                        {
                            if (!string.IsNullOrEmpty(tnNode.ImageKey))
                                tnNode.SelectedImageKey = tnNode.ImageKey;
                            else
                                tnNode.SelectedImageKey = xmlItemNode.Enabled ? defaultSelectedImageKey : defaultSelectedImageKeyDisabled;
                        }
                        else
                        {
                            if (LoadImageKey(xmlItemNode.SelectedImagePath, false))
                                tnNode.SelectedImageKey = ImageKeyMaker(xmlItemNode.SelectedImagePath, xmlItemNode.Enabled);
                            else
                                tnNode.SelectedImageKey = xmlItemNode.Enabled ? defaultSelectedImageKey : defaultSelectedImageKeyDisabled;
                        }
                    }
                    commonKeys = false;
                    break;
                default:
                    // modifications made to handle disabled state of images.
                    commonKeys = false;
                    if (string.IsNullOrEmpty(xmlItemNode.ImagePath))
                        tnNode.ImageKey = xmlItemNode.Enabled ? defaultImageKey : defaultImageKeyDisabled;
                    else
                    {
                        if (LoadImageKey(xmlItemNode.ImagePath, false))
                            tnNode.ImageKey = ImageKeyMaker(xmlItemNode.ImagePath, xmlItemNode.Enabled);
                        else
                            tnNode.ImageKey = xmlItemNode.Enabled ? defaultImageKey : defaultImageKeyDisabled;
                    }

                    if (string.IsNullOrEmpty(xmlItemNode.SelectedImagePath))
                    {
                        if (!string.IsNullOrEmpty(tnNode.ImageKey))
                            tnNode.SelectedImageKey = tnNode.ImageKey;
                        else
                            tnNode.SelectedImageKey = xmlItemNode.Enabled ? defaultSelectedImageKey : defaultSelectedImageKeyDisabled;
                    }
                    else
                    {
                        if (LoadImageKey(xmlItemNode.SelectedImagePath, false))
                            tnNode.SelectedImageKey = ImageKeyMaker(xmlItemNode.SelectedImagePath, xmlItemNode.Enabled);
                        else
                            tnNode.SelectedImageKey = xmlItemNode.Enabled ? defaultSelectedImageKey : defaultSelectedImageKeyDisabled;
                    }
                    break;
            }

            // common method for adding images to the control
            if (commonKeys)
            {
                UpdateImageListTreeView(imageKey, tmpBitmap);
                tnNode.ImageKey = imageKey;
                tnNode.SelectedImageKey = imageKey;
            }

            #endregion

            return tnNode;
        }

        /// <summary>
        /// Creates a listview item from whatever itemNode data is sent.
        /// </summary>
        /// <param name="xmlItemNode">The XML item node.</param>
        /// <returns></returns>
        private ListViewItem CreateListViewItemFromDefinition(
            CmsExplorerBarXmlItemNode xmlItemNode)
        {
            if (xmlItemNode == null) return null;

            if (!xmlItemNode.Visible) return null;

            var lvi = new ListViewItem(xmlItemNode.Caption)
            {
                Font = nodeFontRegular,
                Tag = xmlItemNode,
                ToolTipText = xmlItemNode.Caption
            };

            #region Image Manipulation ===========================================

            Bitmap tmpBitmap = null;
            var imageKey = string.Empty;
            var commonKeys = false;

            switch (xmlItemNode.NodeType)
            {
                case NodeType.ShellCommand:
                    tmpBitmap = CmsSharedMethods.DetermineShellProcessImage(xmlItemNode.ShellProcess, new Size(16, 16));
                    imageKey = CmsSharedMethods.DetermineShellProcessImageKey(xmlItemNode.ShellProcess);
                    commonKeys = true;
                    break;
                case NodeType.Hyperlink:
                    //RCG - 09/12/2019 - Bug 50087 - Use generic icon
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Globe Refresh.ico", new Size(16, 16));
                    imageKey = HyperlinkKey;
                    commonKeys = true;
                    break;
                case NodeType.Helplink:
                    // always use the ? in the square
                    //  PBI 47270   10/03/2018  mvt - Changed icons to new black and orange versions
                    //tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Symbol Help 2.ico", new Size(16, 16));
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Question Mark.ico", new Size(16, 16));
                    imageKey = HelpKey;
                    commonKeys = true;
                    break;
                case NodeType.Report:
                    tmpBitmap = CMSharedMethods.ThumbnailFromAssembly(Assembly.GetExecutingAssembly(), "CmsDenaliUIControls.Resources.Transaction.ico", new Size(16, 16));
                    imageKey = ReportKey;
                    commonKeys = true;
                    break;
                default:
                    // modifications made to handle disabled state of images.
                    commonKeys = false;
                    if (string.IsNullOrEmpty(xmlItemNode.ImagePath))
                    {
                        lvi.ImageKey = xmlItemNode.Enabled ? defaultImageKey : defaultImageKeyDisabled;
                    }
                    else
                    {
                        if (LoadImageKey(xmlItemNode.ImagePath, false))
                            lvi.ImageKey = ImageKeyMaker(xmlItemNode.ImagePath, xmlItemNode.Enabled);
                        else
                            lvi.ImageKey = xmlItemNode.Enabled ? defaultImageKey : defaultImageKeyDisabled;
                    }
                    break;
            }

            // common method for adding images to the control
            if (commonKeys)
            {
                UpdateImageListTreeView(imageKey, tmpBitmap);
                lvi.ImageKey = imageKey;
            }

            #endregion

            return lvi;
        }

        /// <summary>
        /// Updates the imageList for the treeview control on the form.
        /// </summary>
        /// <param name="imageKey">The image key.</param>
        /// <param name="image">The image.</param>
        /// <exception cref="ArgumentException">UpdateImageListTreeView: Image for imageKey: {imageKey} can not be null!</exception>
        /// <remarks>
        /// Image will only be added if it doesn't currently exists in the list
        /// </remarks>
        private void UpdateImageListTreeView(
            string imageKey,
            Bitmap image)
        {
            if (image != null)
            {
                if (imageList == null)
                {
                    imageList = new ImageList
                    {
                        ColorDepth = ColorDepth.Depth32Bit
                    };
                    treeView.ImageList = imageList;
                }
                if (!imageList.Images.ContainsKey(imageKey))
                    imageList.Images.Add(imageKey, image);
            }
            else
                throw new ArgumentException($"UpdateImageListTreeView: Image for imageKey: {imageKey} can not be null!");
        }

        /// <summary>
        /// Create a default Image based on whatever
        /// </summary>
        /// <param name="imagePath">The image path.</param>
        /// <param name="colorFill">The color fill.</param>
        /// <param name="colorOutline">The color outline.</param>
        /// <returns></returns>
        private Bitmap DefaultImageCreator(
            string imagePath,
            Color colorFill,
            Color colorOutline)
        {
            Bitmap bmp = null;
            CMMultiSizedIcon multiIcon = null;
            try
            {
                if (string.IsNullOrEmpty(imagePath))
                    bmp = CMSharedMethods.CreateDefaultImage(bmpSize);
                else
                {
                    if (!LoadImageKey(imagePath, false))
                        // recursive call to ourselves if we couldn't find the Image
                        bmp = DefaultImageCreator("", colorFill, colorOutline);
                }
            }
            finally
            {
                multiIcon?.Dispose();
            }

            return bmp;
        }

        /// <summary>
        /// Load up the image key for whatever we are looking for.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="loadImageFromExecutable">if set to <c>true</c> [load image from executable].</param>
        /// <returns></returns>
        /// <remarks>
        /// Don't let the name of the routine throw you, it's possible we could be looking for an
        /// document or something else that we need an icon from.
        /// </remarks>
        private bool LoadImageKey(
            string path,
            bool loadImageFromExecutable)
        {
            var retValue = false;
            if (string.IsNullOrEmpty(path)) return retValue;

            var fi = new FileInfo(path);
            try
            {
                var objectExists = false;
                var imageKey = fi.Name;
                var completedPath = string.Empty;

                // we need these values for later
                var directory = SystemSettings.DefaultPublishFromServerDirectory;
                var fileName = path;

                // #1: Does the object exist in it's native form?
                completedPath = fileName;
                objectExists = File.Exists(fileName);

                // an additional check here to allow the system to possibly load from an image
                // that was already downloaded to the users hard drive
                if (!objectExists)
                {
                    // #2: Didn't exist, so let's try again in the publish directory
                    fileName = Path.Combine(directory, fi.Name);
                    fi = new FileInfo(fileName);
                    objectExists = File.Exists(fileName);
                    completedPath = fileName;
                }

                // one last try, we are going to look on the server for the object
                if (!objectExists && !loadImageFromExecutable)
                {
                    // #3b: Last try, maybe the image is on the server.
                    if (Publishing.CmsLinqServer.ObjectOnFile(fi.Name, CmsFileObjectType.InterfaceImage, CompanyID, DUIMode))
                    {
                        Publishing.DenaliUIObject duiObject = null;
                        try
                        {
                            duiObject = new Publishing.DenaliUIObject(fi.Name, CmsFileObjectType.InterfaceImage, CompanyID, DUIMode);
                            duiObject.PublishToLocalOrNetworked(false);
                        }
                        finally
                        {
                            duiObject?.Dispose();
                        }
                    }
                }
                else if (!objectExists && loadImageFromExecutable)
                {
                    // it's possible user could be using the application to distribute word, excel documents, or
                    // any other variety of objects to the users computer - hence we need to query the other
                    // table that will store objects other than images

                    // 3b: We are going to assume other
                    if (Publishing.CmsLinqServer.ObjectOnFile(fi.Name, CmsFileObjectType.Other, CompanyID, DUIMode))
                    {
                        Publishing.DenaliUIObject duiObject = null;
                        try
                        {
                            duiObject = new Publishing.DenaliUIObject(fi.Name, CmsFileObjectType.Other, CompanyID, DUIMode);
                            duiObject.PublishToLocalOrNetworked(false);
                        }
                        finally
                        {
                            duiObject?.Dispose();
                        }
                    }
                }

                // finally we can create the image that we need from what is passed
                if (objectExists)
                {
                    Bitmap tmpBitmap = null;

                    if (!loadImageFromExecutable)
                    {
                        if (fi.Extension == ".ico")
                        {
                            var multiIcon = new CMMultiSizedIcon(completedPath);
                            if (multiIcon != null)
                            {
                                tmpBitmap = multiIcon.BuildIcon(bmpSize).ToBitmap();
                                multiIcon.Dispose();
                            }
                        }
                        else
                            tmpBitmap = CmsSharedMethods.ThumbnailImage(completedPath, bmpSize);
                    }
                    else
                    {
                        // get whatever icon is associated with the executable that was passed to the function
                        Icon ico = null;
                        ico = Icon.ExtractAssociatedIcon(completedPath);
                        tmpBitmap = ico.ToBitmap();
                    }

                    if (tmpBitmap != null)
                    {
                        UpdateImageListTreeView(imageKey, tmpBitmap);

                        // 07.30.2010 - DG
                        // new code added to handle drawing a disabled image - required for security settings
                        var disabledImageKey = string.Format("{0}_DISABLED", imageKey);
                        var bmpDisabled = CMSharedMethods.DisabledImage(tmpBitmap);
                        UpdateImageListTreeView(disabledImageKey, bmpDisabled);

                        retValue = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }

            return retValue;
        }

        /// <summary>
        /// Populate the treeview control with data from the ItemNodeList _property.
        /// </summary>
        /// <remarks>
        /// Nodes get added to the root level of the treeview control
        /// </remarks>
        private void PopulateTreeViewControl()
        {
            if (treeView == null) return;
            try
            {
                treeView.Nodes.Clear();
                foreach (var xmlItemNode in ItemNodeList)
                {
                    if (xmlItemNode.ForceRefreshButton &&
                        !titleBar.AllowRefreshData)
                        titleBar.AllowRefreshData = true;

                    // populate the command id for the report, required for command running
                    if (xmlItemNode.NodeType == NodeType.Report)
                        xmlItemNode.Report.CommandID = Publishing.CmsLinqServer.GetSingleReportCommandID(xmlItemNode.Report.ReportId);

                    var node = CreateTreeNodeFromDefinition(xmlItemNode);
                    if (node != null)
                    {
                        treeView.Nodes.Add(node);

                        if (xmlItemNode.ItemNodeList.Count > 0)
                            PopulateTreeViewControl(node, xmlItemNode.ItemNodeList);
                    }
                }
            }
            catch (InvalidProgramException ex)
            {
                Debug.WriteObject(ex);
            }
        }

        /// <summary>
        /// When we know the node, populate the information to new nodes based on information
        /// </summary>
        /// <param name="tn">The tn.</param>
        /// <param name="xmlItemNodes">The XML item nodes.</param>
        /// <remarks>
        /// Recursive routine to create all attached nodes
        /// </remarks>
        private void PopulateTreeViewControl(
            TreeNode tn,
            Collection<CmsExplorerBarXmlItemNode> xmlItemNodes)
        {
            if (tn == null ||
                xmlItemNodes.Count == 0)
                return;
            try
            {
                foreach (var xmlItemNode in xmlItemNodes)
                {
                    if (xmlItemNode.ForceRefreshButton &&
                        !titleBar.AllowRefreshData)
                        titleBar.AllowRefreshData = true;

                    // create the node and get ready to add
                    var node = CreateTreeNodeFromDefinition(xmlItemNode);
                    if (node != null)
                    {
                        tn.Nodes.Add(node);

                        // if there are additional nodes in the collection just add them to the node
                        // also...
                        if (xmlItemNode.ItemNodeList.Count > 0)
                            PopulateTreeViewControl(node, xmlItemNode.ItemNodeList);
                    }
                }
            }
            catch (InvalidProgramException ex)
            {
                Debug.WriteObject(ex);
            }
        }

        #endregion

        /// <summary>
        /// Populate the listview control with data from the ItemNodeList
        /// property
        /// </summary>
        private void PopulateListViewControl()
        {
            if (listView == null) return;
            try
            {
                listView.Items.Clear();
                foreach (var xmlItemNode in ItemNodeList)
                {
                    if (xmlItemNode.ForceRefreshButton &&
                        !titleBar.AllowRefreshData)
                        titleBar.AllowRefreshData = true;

                    var lvi = CreateListViewItemFromDefinition(xmlItemNode);
                    if (lvi != null)
                        listView.Items.Add(lvi);
                }
            }
            catch (InvalidProgramException ex)
            {
                Debug.WriteObject(ex);
            }
        }

        /// <summary>
        /// Populate the listbox control with data from the ItemNodeList
        /// _property.
        /// </summary>
        private void PopulateListboxControl()
        {
            if (listBox == null) return;
        }

        /// <summary>
        /// Populate the RichTextBox control with data from the ItemNodeList
        /// _property.
        /// </summary>
        private void PopulateRichTextBoxControl()
        {
            if (richTextbox == null) return;
        }

        /// <summary>
        /// Populates the item node list with values from whatever is passed.
        /// </summary>
        /// <remarks>
        /// This function is required to avoid error CA2227 from fxCop. Collections should
        /// be read-only.
        /// </remarks>
        /// <param name="value">Nodes to add to collection</param>
        public void SetItemNodeList(
            Collection<CmsExplorerBarXmlItemNode> value)
        {
            itemNodeList = value;
            PopulateHostedControl();
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Walk the treeview control for nodes that are filled with data coming from the server
        /// </summary>
        private void WalkTreeNodes()
        {
            foreach (TreeNode tnNode in treeView.Nodes)
            {
                if (tnNode.Tag != null)
                {
                    var xmlIN = tnNode.Tag as CmsExplorerBarXmlItemNode;
                    if (xmlIN != null)
                        if (xmlIN.DataType != DataType.None)
                            OnRequestServerData(xmlIN.DataType,
                                                ID.ToString(),
                                                xmlIN.NodeId.ToString(),
                                                xmlIN.MaxItems,
                                                tnNode.IsExpanded);
                }
            }
        }

        /// <summary>
        /// Load information into the control from the server
        /// </summary>
        /// <remarks>
        /// Clear out the control that is hosted in the pane.
        /// </remarks>
        private void ClearControlData()
        {
            if (!RequiredControlsValid(true)) return;
            // based on the type of pane we are dealing with this will determine
            // the control we currently display - only one control per pane.
            switch (paneType)
            {
                case PaneType.ListBox:
                    listBox.Items.Clear();
                    break;
                case PaneType.ListView:
                    listView.Items.Clear();
                    break;
                case PaneType.RichTextBox:
                    richTextbox.Clear();
                    break;
                case PaneType.TreeView:
                    treeView.Nodes.Clear();
                    break;
            }
        }

        /// <summary>
        /// Are the controls we need valid?
        /// </summary>
        /// <param name="createRequiredControl">if set to <c>true</c> create required control.</param>
        /// <returns></returns>
        /// <remarks>
        /// This function became necessary because there are times that we need to know if
        /// the controls are valid before we do anything.
        /// </remarks>
        private bool RequiredControlsValid(
            bool createRequiredControl)
        {
            var retValue = true;
            switch (paneType)
            {
                case PaneType.ListBox:
                    if (listBox == null)
                    {
                        retValue = false;
                        if (createRequiredControl)
                            InitializeListBox();
                    }

                    break;
                case PaneType.ListView:
                    if (listView == null)
                    {
                        retValue = false;
                        if (createRequiredControl)
                            InitializeListView();
                    }
                    break;
                case PaneType.RichTextBox:
                    if (richTextbox == null)
                    {
                        retValue = false;
                        if (createRequiredControl)
                            InitializeRichTextBox();
                    }
                    break;
                case PaneType.TreeView:
                    if (treeView == null)
                    {
                        retValue = false;
                        if (createRequiredControl)
                            InitializeTreeView();
                    }
                    break;
            }
            return retValue;
        }

        /// <summary>
        /// Initialize the default settings for the pane
        /// </summary>
        private void InitializeSettings()
        {
            paneType = PaneType.None;
            bmpSize = new Size(14, 14);

            // default font settings
            nodeFontBold = new Font(Constants.DEFAULT_FONT_NAME, 8.25f, FontStyle.Bold);
            nodeFontRegular = new Font(Constants.DEFAULT_FONT_NAME, 8.25f, FontStyle.Regular);

            // tooltip values
            toolTip = new ToolTip
            {
                AutoPopDelay = 5000,
                ShowAlways = true
            };

            #region Titlebar Stuff ===============================================

            titleBar = new CmsTitleBar
            {
                Name = "CmsExplorerBarSecionPane_TitleBar",
                AllowImage = false,
                Dock = DockStyle.Top,
                Font = new Font(Constants.DEFAULT_FONT_NAME, 18.25f, FontStyle.Regular),
                Color1 = SystemColors.ActiveCaption,
                Color2 = SystemColors.InactiveCaption,
                CaptionColor = SystemColors.InactiveCaptionText,
                HeightSetting = Constants.TITLEBAR_PANE_HEIGHT
            };

            // wire the control
            titleBar.RefreshControl += new EventHandler(titleBar_RefreshControl);
            titleBar.Clicked += new EventHandler(titleBar_Clicked);

            Controls.Add(titleBar);

            #endregion
        }

        /// <summary>
        /// Display the appropriate context menu based on user right clicking
        /// on a node item.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="pt">The pt.</param>
        /// <remarks>
        /// Unlike previous revision of this code, this pane raises an event that in turns forces
        /// a context menu to be displayed from the explorer bar - thus eliminating additional
        /// work by processing the command and then passing it again.
        /// </remarks>
        private void DisplayContextMenuForItemNode(
            CmsExplorerBarXmlItemNode node,
            Point pt)
        {
            if (node == null &&
                (node.NodeType != NodeType.Batch &&
                 node.NodeType != NodeType.Code))
                return;

            var scmEA = new ExBShowContextMenuEventArgs(
                node, pt, false);
            OnShowContextMenu(scmEA);
        }

        /// <summary>
        /// Perform a required action based on the internal settings of a node
        /// </summary>
        /// <param name="node">The node that is currently being processed</param>
        /// <param name="doubleClicked">Perform different actions based on node being double-clicked</param>
        private void ProcessItemNode(
            CmsExplorerBarXmlItemNode node,
            bool doubleClicked)
        {
            if (node == null) return;
            switch (node.NodeType)
            {
                case NodeType.NoAction:
                    break;
                case NodeType.Group:
                    break;
                case NodeType.AutoGenerated:
                    // auto-generated nodes will only appear when we are in test/setup mode - at
                    // runtime these nodes will not appear in a node.
                    break;
                case NodeType.CmsInternalCommand:
                    OnShowDefaultView(EventArgs.Empty);
                    if (doubleClicked)
                    {
                        if (node.Enabled)
                            ProcessInternalCommand(node.CommandId);
                        else
                        {
                            // DG.11.19.2010
                            // raise an event out to the operating application. Message box is now disconnected from
                            // the office host, possible solution to locking problem
                            var e = new ExplorerBarGenericEventArgs(0, node.Caption);

                            // begbert 11-11-2010 1-35096 : Removed the DefaultDesktopOnly flag, which makes the application lose focus.
                            if (node.Activated)
                            {

                                OnNoAccessRights(e);
                                /*                              MessageBox.Show(
                                                                    string.Format(CultureInfo.CurrentCulture, "You don't have access rights to: {0}", node.Caption),
                                                                    "Invalid Request!",
                                                                    MessageBoxButtons.OK,
                                                                    MessageBoxIcon.Error,
                                                                    MessageBoxDefaultButton.Button1);
                                */
                            }
                            else
                            {
                                // technically, according to the message below, we don't need the caption of the node, but just
                                // in case they later decide to change the message to show what the user is trying to access.
                                // better to code it here, then have to go back later
                                OnFeatureUnavailable(e);
                                /*                              MessageBox.Show(
                                                                    "This feature is currently unavailable, please see your system administrator.",
                                                                    "Feature Unavailable",
                                                                    MessageBoxButtons.OK,
                                                                    MessageBoxIcon.Stop,
                                                                    MessageBoxDefaultButton.Button1);
                                */
                            }
                        }
                    }
                    break;
                case NodeType.Batch:
                case NodeType.Code:
                    OnShowDefaultView(EventArgs.Empty);

                    // these types allow context menus attached to them
                    if (doubleClicked)
                    {
                        if (node.Activated && node.Enabled)
                            OnExecuteDefaultContextMenu(new ExBShowContextMenuEventArgs(node, new Point(0, 0), false));
                        else
                        {
                            // DG.11.21.2010 - #1-35084 - Do not allow the user to access context menus
                            // if they don't have access rights
                            var e = new ExplorerBarGenericEventArgs(0, node.Caption);
                            OnNoAccessRights(e);
                            /*                          MessageBox.Show(
                                                                string.Format(CultureInfo.CurrentCulture, "You don't have access rights to: {0}", node.Caption),
                                                                "Invalid Request!",
                                                                MessageBoxButtons.OK,
                                                                MessageBoxIcon.Error,
                                                                MessageBoxDefaultButton.Button1);
                            */
                        }
                    }
                    break;
                case NodeType.ProcessInterfaceMap:
                    ProcessNavigationMap(node.ProcessMapInterfacePath);
                    break;
                case NodeType.Report:
                    // populate the command id
                    var reportArgs =
                        new ReportCommandEventArgs(node.Report.ReportId)
                        {
                            CommandId = node.Report.CommandID
                        };

                    if (doubleClicked)
                        // additional checking for security rights for reports.
                        if (node.Enabled)
                            OnReportCommand(reportArgs);
                        else
                        {
                            // DG.11.19.2010
                            // raise an event out to the operating application. Message box is now disconnected from
                            // the office host, possible solution to locking problem
                            var e = new ExplorerBarGenericEventArgs(0, node.Caption);

                            // begbert 11-11-2010 1-35096 : Removed the DefaultDesktopOnly flag, which makes the application lose focus.
                            if (node.Activated)
                            {

                                OnNoAccessRights(e);
                                /*                              MessageBox.Show(
                                                                    string.Format(CultureInfo.CurrentCulture, "You don't have access rights to: {0}", node.Caption),
                                                                    "Invalid Request!",
                                                                    MessageBoxButtons.OK,
                                                                    MessageBoxIcon.Error,
                                                                    MessageBoxDefaultButton.Button1);
                                */
                            }
                            else
                            {
                                // technically, according to the message below, we don't need the caption of the node, but just
                                // in case they later decide to change the message to show what the user is trying to access.
                                // better to code it here, then have to go back later
                                OnFeatureUnavailable(e);
                                /*                              MessageBox.Show(
                                                                    "This feature is currently unavailable, please see your system administrator.",
                                                                    "Feature Unavailable",
                                                                    MessageBoxButtons.OK,
                                                                    MessageBoxIcon.Stop,
                                                                    MessageBoxDefaultButton.Button1);
                                */
                            }
                        }
                    else
                        OnReportPreview(reportArgs);
                    break;
                case NodeType.Hyperlink:
                    OnShowDefaultView(EventArgs.Empty);
                    if (doubleClicked)
                        ProcessHyperlink(node.Hyperlink);
                    break;
                case NodeType.Helplink:
                    OnShowDefaultView(EventArgs.Empty);
                    if (doubleClicked)
                        ProcessHelplink(node.HelplinkProps.HelpFile, node.HelplinkProps.HelpTopic);
                    break;
                case NodeType.DefaultView:
                    OnShowDefaultControls(EventArgs.Empty);
                    OnShowDefaultView(EventArgs.Empty);
                    break;
                case NodeType.ShellCommand:
                    OnShowDefaultView(EventArgs.Empty);
                    if (doubleClicked)
                        ProcessShellCommand(node.ShellProcess);
                    break;
            }
        }

        /// <summary>
        /// User wants to execute an internal command, this is basically an event in
        /// the Denali application - could be anything from showing a GL account form
        /// to popping open the module preferences - security rights are dealt with on
        /// individual level in the 3.0 of the application
        /// </summary>
        /// <param name="commandID">The command identifier.</param>
        private void ProcessInternalCommand(
            string commandID)
        {
            var cEA = new ExplorerBarCommandEventArgs(commandID);
            OnInternalCommand(cEA);
        }

        /// <summary>
        /// Users wants to view a help topic that is in the system, message get's passed
        /// up to Denali application once everything is filtered through all the various
        /// channels
        /// </summary>
        /// <param name="helpFile">The help file.</param>
        /// <param name="helpTopic">The help topic.</param>
        private void ProcessHelplink(
            string helpFile,
            string helpTopic)
        {
            var hlEA = new HelplinkCommandEventArgs(helpFile, helpTopic);
            OnNavigateToHelpTopic(hlEA);
        }

        /// <summary>
        /// This just processes the url passed and runs it through the default browser
        /// </summary>
        /// <param name="url">The URL.</param>
        private void ProcessHyperlink(
            string url)
        {
            Cursor = Cursors.WaitCursor;
            CmsSharedMethods.LoadUrlPath(url);
            Cursor = Cursors.Default;
        }

        /// <summary>
        /// User wants to show a navigation map
        /// </summary>
        /// <param name="navigationMapPath">The navigation map path.</param>
        private void ProcessNavigationMap(
            string navigationMapPath)
        {
            if (string.IsNullOrEmpty(navigationMapPath)) return;

            // display a navigation map for the user
            var nmEA = new CmsGenericNavigateToMapEventArgs(navigationMapPath, Caption);
            OnNavigateToMap(nmEA);
        }

        /// <summary>
        /// Process an individual shell command.
        /// </summary>
        /// <param name="shellProcess">The shell process.</param>
        /// <remarks>
        /// Entire method needs work.
        /// </remarks>
        /// <seealso cref="ProcessItemNode" />
        private void ProcessShellCommand(
            CmsExplorerBarXmlShellProcess shellProcess)
        {
            var e = new NavigationExternalShellEventArgs(shellProcess);
            OnExternalShellCommand(e);
        }

        /// <summary>
        /// Converts to string.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString() =>
            $"Caption = '{Caption}', PaneType = {PaneType}";

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// Collection that aids with determining if the progress circle should be
        /// showed on the titlebar for the pane
        /// </summary>
        /// <value>
        /// The nodes waiting update.
        /// </value>
        private Collection<string> NodesWaitingUpdate
        {
            get
            {
                nodesWaitingUpdate = nodesWaitingUpdate ?? new Collection<string>();
                return nodesWaitingUpdate;
            }
        }

        /// <summary>
        /// Hyperlink key for the image that get's associated with link to web site
        /// </summary>
        /// <value>
        /// The hyperlink key.
        /// </value>
        /// <remarks>
        /// Needs to be localized instead of in global routine, this way we can have
        /// the same key for multiple hyperlink objects on file.
        /// </remarks>
        private string HyperlinkKey
        {
            get
            {
                if (string.IsNullOrEmpty(hyperlinkKey))
                    hyperlinkKey = $"{Guid.NewGuid()}_HYPERLINK";
                return hyperlinkKey;
            }
        }

        /// <summary>
        /// Help key for the image that get's associated with help
        /// </summary>
        /// <value>
        /// The help key.
        /// </value>
        /// <remarks>
        /// Needs to be localized instead of in global routine, this way we can have
        /// the same key for multiple help objects on file.
        /// </remarks>
        private string HelpKey
        {
            get
            {
                if (string.IsNullOrEmpty(helpKey))
                    helpKey = $"{Guid.NewGuid()}_HELP";
                return helpKey;
            }
        }

        /// <summary>
        /// Localized value for image association
        /// </summary>
        /// <value>
        /// The report key.
        /// </value>
        /// <remarks>
        /// Needs to be localized instead of in global routine, this way we can have
        /// the same key for multiple report objects on file.
        /// </remarks>
        private string ReportKey
        {
            get
            {
                if (string.IsNullOrEmpty(reportKey))
                    reportKey = $"{Guid.NewGuid()}_REPORT";
                return reportKey;
            }
        }

        /// <summary>
        /// Added to handle displaying the report key disabled, basically grayed out.
        /// </summary>
        /// <value>
        /// The report key disabled.
        /// </value>
        private string ReportKeyDisabled
        {
            get
            {
                var reportKeyDisabled = $"{ReportKey}_DISABLED";
                return reportKeyDisabled;
            }
        }

        #endregion

        #region Controls used in SectionPane =====================================

        private int _maxItems;                                      // maxItems to populate when data comes from server
        private CmsTitleBar titleBar = null;
        private ListBox listBox = null;
        private TreeView treeView = null;
        private ListView listView = null;
        private RichTextBox richTextbox = null;
        private ImageList imageList = null;                         // Image list control to graphicsHandle pictures

        #endregion

        #region Local Data =======================================================

        private ToolTip toolTip;                                    // toolTip control to display information to user
        private Size bmpSize;
        private Font nodeFontRegular;
        private Font nodeFontBold;

        private ListViewItem currentListViewItem;                   // current listview item we are focused on
        private TreeNode lastTreeNode;                              // last tree node

        private bool isLeftMouseDown;
        private bool isRightMouseDown;

        #region Property Variables ===============================================

        private Guid id;                                            // unique id for the pane
        // private string caption;                                          // caption for the control
        private PaneType paneType;
        private string defaultImageKey;                             // Image key name
        private string defaultSelectedImageKey;                     // selected Image key
        private string defaultImageKeyDisabled;
        private string defaultSelectedImageKeyDisabled;             // default selected image key disabled
        private string hyperlinkKey;                                // hyperlink key used for displaying hyperlink icon
        private string helpKey;                                     // help key used for displaying help icon - image key stored with object
        private string reportKey;                                   // report key

        private string defaultImage;                                // default Image for pane
        private string defaultSelectedImage;                        // default selected Image for pane
        private Collection<CmsExplorerBarXmlItemNode> itemNodeList; // node list - this get's populated after the control is built
        private Collection<string> nodesWaitingUpdate;              // nodes that waiting update from the server, when empty turn off the
                                                                    // the loading control

        #endregion

        #endregion

        #region IDisposable Members ==============================================

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.Control" /> and its child controls and optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                titleBar?.Dispose();
                listBox?.Dispose();
                treeView?.Dispose();
                listView?.Dispose();
                richTextbox?.Dispose();
                imageList?.Dispose();
                toolTip?.Dispose();
                nodeFontRegular?.Dispose();
                nodeFontBold?.Dispose();
                nodesWaitingUpdate?.Clear();

                currentListViewItem = null;
                lastTreeNode = null;

                //if (itemNodeList != null)
                //{
                //    foreach (CmsExplorerBarXmlItemNode xmlItem in itemNodeList)
                //        xmlItem.Dispose();
                //    itemNodeList.Clear();
                //}
                itemNodeList = null;
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}

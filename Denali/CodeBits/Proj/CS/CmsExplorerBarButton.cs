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

// Ignore Spelling: Unselect ret nbt tmp gbea lgb gfrx

using CMGraphics;
using CMGraphics.Enumerators;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using CmsDenaliCommon;
using CmsDenaliUIControls.Events;
using CmsDenaliUIControls.Settings;

namespace CmsDenaliUIControls.ExplorerBar
{
    /// <summary>
    ///
    /// </summary>
    [ToolboxItem(false)]
    public partial class CmsExplorerBarButton
        : Control, IExplorerBarVisibilityLimiter
    {
        #region Events ===========================================================

        /// <summary>
        /// Occurs when separator point changed.
        /// </summary>
        public event EventHandler<ExplorerBarPointChangedEventArgs> SeparatorPointChanged;

        /// <summary>
        /// Occurs when button clicked.
        /// </summary>
        public event EventHandler<GenericExplorerBarButtonEventArgs> ButtonClicked;

        /// <summary>
        /// Occurs when button selected.
        /// </summary>
        public event EventHandler<GenericExplorerBarButtonEventArgs> ButtonSelected;

        /// <summary>
        /// Occurs when show explorer context menu.
        /// </summary>
        public event EventHandler ShowExplorerContextMenu;

        /// <summary>
        /// fires off a request batches, codes, or master items from the system
        /// </summary>
        public event EventHandler<ServerDataEventArgs> RequestServerData;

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
        /// Initializes a new instance of the <see cref="CmsExplorerBarButton" /> class.
        /// </summary>
        public CmsExplorerBarButton()
        {
            #region CTOR =========================================================

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);

            #endregion

            InitializeSettings();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CmsExplorerBarButton" /> class.
        /// </summary>
        /// <param name="explorerBar">The explorer bar.</param>
        public CmsExplorerBarButton(
            CmsExplorerBar explorerBar)
            : this()
        {
            this.explorerBar = explorerBar;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CmsExplorerBarButton" /> class.
        /// </summary>
        /// <param name="explorerBar">The explorer bar.</param>
        /// <param name="buttonType">Type of the button.</param>
        public CmsExplorerBarButton(
            CmsExplorerBar explorerBar,
            ButtonType buttonType)
            : this(explorerBar)
        {
            ButtonType = buttonType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CmsExplorerBarButton" /> class.
        /// </summary>
        /// <param name="explorerBar">The explorer bar.</param>
        /// <param name="buttonType">Type of the button.</param>
        /// <param name="color1">The color1.</param>
        /// <param name="color2">The color2.</param>
        public CmsExplorerBarButton(
            CmsExplorerBar explorerBar,
            ButtonType buttonType,
            Color color1,
            Color color2)
            : this(explorerBar)
        {
            ButtonType = buttonType;
            Color1 = color1;
            Color2 = color2;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CmsExplorerBarButton" /> class.
        /// </summary>
        /// <param name="explorerBar">The explorer bar.</param>
        /// <param name="buttonType">Type of the button.</param>
        /// <param name="caption">The caption.</param>
        public CmsExplorerBarButton(
            CmsExplorerBar explorerBar,
            ButtonType buttonType,
            string caption)
            : this(explorerBar, buttonType)
        {
            Caption = caption;
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.Control" /> and its child controls and optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                if (bmpImage != null)
                {
                    GC.SuppressFinalize(bmpImage);
                    bmpImage.Dispose();
                    bmpImage = null;
                }
                if (bmpSmall != null)
                {
                    GC.SuppressFinalize(bmpSmall);
                    bmpSmall.Dispose();
                    bmpSmall = null;
                }
                if (backImage != null)
                {
                    GC.SuppressFinalize(backImage);
                    backImage.Dispose();
                    backImage = null;
                }

                if (CaptionFont != null)
                {
                    GC.SuppressFinalize(CaptionFont);
                    CaptionFont.Dispose();
                    CaptionFont = null;
                }

                caption = null;
                imagePath = null;
                _visibleModules = null;
                explorerBar = null;
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// CompanyID value
        /// </summary>
        /// <value>
        /// The company id.
        /// </value>
        public string CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the color1.
        /// </summary>
        /// <value>
        /// The color1.
        /// </value>
        public Color Color1 { get; set; }

        /// <summary>
        /// Gets or sets the color2.
        /// </summary>
        /// <value>
        /// The color2.
        /// </value>
        public Color Color2 { get; set; }

        /// <summary>
        /// Gets or sets the color of the selected font.
        /// </summary>
        /// <value>
        /// The color of the selected font.
        /// </value>
        public Color SelectedFontColor { get; set; }

        /// <summary>
        /// Gets or sets the color of the non selected font.
        /// </summary>
        /// <value>
        /// The color of the non selected font.
        /// </value>
        public Color NonSelectedFontColor { get; set; }

        /// <summary>
        /// Gets or sets the caption font.
        /// </summary>
        /// <value>
        /// The caption font.
        /// </value>
        public Font CaptionFont { get; set; }

        /// <summary>
        /// Gets or sets the color selected highlight1.
        /// </summary>
        /// <value>
        /// The color selected highlight1.
        /// </value>
        public Color ColorSelectedHighlight1 { get; set; }

        /// <summary>
        /// Gets or sets the color selected highlight2.
        /// </summary>
        /// <value>
        /// The color selected highlight2.
        /// </value>
        public Color ColorSelectedHighlight2 { get; set; }

        /// <summary>
        /// Gets or sets the color mouse focus highlight1.
        /// </summary>
        /// <value>
        /// The color mouse focus highlight1.
        /// </value>
        public Color ColorMouseFocusHighlight1 { get; set; }

        /// <summary>
        /// Gets or sets the color mouse focus highlight2.
        /// </summary>
        /// <value>
        /// The color mouse focus highlight2.
        /// </value>
        public Color ColorMouseFocusHighlight2 { get; set; }

        /// <summary>
        /// Gets or sets the color mouse focus selected highlight1.
        /// </summary>
        /// <value>
        /// The color mouse focus selected highlight1.
        /// </value>
        public Color ColorMouseFocusSelectedHighlight1 { get; set; }

        /// <summary>
        /// Gets or sets the color mouse focus selected highlight2.
        /// </summary>
        /// <value>
        /// The color mouse focus selected highlight2.
        /// </value>
        public Color ColorMouseFocusSelectedHighlight2 { get; set; }

        /// <summary>
        /// Property that sets a variety of other properties with just one call
        /// </summary>
        /// <value>
        /// The color font settings.
        /// </value>
        public CmsExplorerBarXmlColorFontButtonSettings ColorFontSettings
        {
            set
            {
                if (value != null)
                {
                    Color1 = value.Color1;
                    Color2 = value.Color2;
                    SelectedFontColor = value.SelectedFontColor;
                    NonSelectedFontColor = value.NonSelectedFontColor;
                    CaptionFont = value.Font;
                    ColorSelectedHighlight1 = value.ColorSelectedHighlight1;
                    ColorSelectedHighlight2 = value.ColorSelectedHighlight2;
                    ColorMouseFocusHighlight1 = value.ColorMouseFocusHighlight1;
                    ColorMouseFocusHighlight2 = value.ColorMouseFocusHighlight2;
                    ColorMouseFocusSelectedHighlight1 = value.ColorMouseFocusSelectedHighlight1;
                    ColorMouseFocusSelectedHighlight2 = value.ColorMouseFocusSelectedHighlight2;
                }
            }
        }

        /// <summary>
        /// Gets or sets the XML button definition.
        /// </summary>
        /// <value>
        /// The XML button definition.
        /// </value>
        public CmsExplorerBarXmlButton XmlButtonDefinition { get; set; }

        /// <summary>
        /// Method responsible to control if a navInset button will be moved to
        /// the context menu on the resizing of the control... This only becomes
        /// necessary when the user has resized the explorer bar without forcing
        /// a compression state to happen.
        /// </summary>
        public bool ForceToContextMenu { get; set; }

        /// <summary>
        /// Get calculated height for the button
        /// </summary>
        /// <value>
        /// The calculated height.
        /// </value>
        /// <returns></returns>
        public int CalculatedHeight
        {
            get
            {
                int height = Constants.STANDARDHEIGHT;
                switch (ButtonType)
                {
                    case ButtonType.Standard:
                        if (Collapsed) height = 0;
                        break;
                    case ButtonType.Separator:
                        height = Constants.SEPARATORHEIGHT;
                        break;
                    case ButtonType.SmallNavigationInset:
                        height = Constants.NAVINSETHEIGHT;
                        break;
                }
                return height;
            }
        }

        /// <summary>
        /// Primary button type.
        /// </summary>
        /// <value>
        /// The type of the button.
        /// </value>
        /// <remarks>
        /// Button types can have multiple types.
        /// </remarks>
        public ButtonType ButtonType
        {
            get
            {
                return buttonType;
            }
            set
            {
                if (value != buttonType)
                {
                    buttonType = value;
                    Height = CalculatedHeight;
                    if (buttonType == ButtonType.Navigator)
                    {
                        if (!NavigationInsetExists(NavigationButtonType.ContextMenu))
                        {
                            // button doesn't exist already, so let's create one
                            CmsExplorerBarButton button = CreateDefaultNavigationInset(explorerBar);

                            if (button != null)
                            {
                                Controls.Add(button);
                                DoLayout();
                            }
                        }
                    }
                    else
                        Controls.Clear();
                }
            }
        }

        /// <summary>
        /// Navigation button type - not all buttons are created equal
        /// </summary>
        /// <value>
        /// The type of the navigation button.
        /// </value>
        public NavigationButtonType NavigationButtonType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="CmsExplorerBarButton" /> is collapsed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if collapsed; otherwise, <c>false</c>.
        /// </value>
        public bool Collapsed
        {
            get
            {
                return collapsed;
            }
            set
            {
                if (value != collapsed)
                {
                    collapsed = value;
                    Height = CalculatedHeight;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Caption that appears on the button - appears to the right
        /// of the bitmap that is drawn on the control
        /// </summary>
        /// <value>
        /// The caption.
        /// </value>
        public string Caption
        {
            get
            {
                return caption;
            }
            set
            {
                if (value != caption)
                {
                    caption = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Path to the Image to display on the button
        /// </summary>
        /// <value>
        /// The image path.
        /// </value>
        public string ImagePath
        {
            get
            {
                return imagePath;
            }
            set
            {
                if (value != imagePath)
                {
                    imagePath = value;
                    bool imageCreated = false;

                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        // ok, it's specified, let's load the Image if it exists on the users harddrive
                        string completePath = CmsSharedMethods.GetCorrectedCmsSystemPath(imagePath, CmsFileObjectType.InterfaceImage);
                        if (File.Exists(completePath))
                        {
                            // 5/20/2008 - Changed this to read ANY Image from harddrive, modified to use thumbnail function
                            // so that we can graphicsHandle calls to executables or batch files
                            bmpImage = CmsSharedMethods.ThumbnailImage(completePath, bmpDefaultSize);
                            bmpSmall = CmsSharedMethods.ThumbnailImage(completePath, bmpSmallSize);
                            imageCreated = true;
                        }
                    }

                    // just in case we weren't able to load the Image
                    if (!imageCreated && !string.IsNullOrEmpty(imagePath))
                    {
                        bmpImage = CMSharedMethods.CreateDefaultImage(bmpDefaultSize);
                        bmpSmall = CMSharedMethods.CreateDefaultImage(bmpSmallSize);
                    }

                    // determine if the images are valid that we are processing
                    imageValid = bmpImage != null && bmpSmall != null;

                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Click On Setting when the user clicks on the button, this controls
        /// what controls to show in the CmsOfficeHost if required.
        /// </summary>
        /// <value>
        /// The click action.
        /// </value>
        public int ClickAction
        {
            get
            {
                return _clickAction;
            }
            set
            {
                _clickAction = value;
            }
        }

        /// <summary>
        /// Change the selection state of the button
        /// </summary>
        /// <value>
        ///   <c>true</c> if selected; otherwise, <c>false</c>.
        /// </value>
        public bool Selected
        {
            get
            {
                return selected;
            }
            set
            {
                if (value != selected)
                {
                    selected = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Change the focus indicator for the button
        /// </summary>
        /// <value>
        /// The state of the focus.
        /// </value>
        public FocusState FocusState
        {
            get
            {
                return focusState;
            }
            set
            {
                if (value != focusState)
                {
                    focusState = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// The root parent control that contains the button
        /// </summary>
        /// <value>
        /// The explorer bar.
        /// </value>
        public CmsExplorerBar ExplorerBar
        {
            get
            {
                return explorerBar;
            }
            set
            {
                if (value != explorerBar)
                    explorerBar = value;
            }
        }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>
        /// The id.
        /// </value>
        public Guid Id { get; set; }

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
        /// Does the layout.
        /// </summary>
        /// <remarks>
        /// we need to start from the last button forward to get an idea
        /// of which buttons my have to be forced into the context menu -
        /// this makes the interface match closer with Microsoft's Office
        /// products which this is modeled after
        /// </remarks>
        public void DoLayout()
        {
            SuspendLayout();
            if (ButtonType == ButtonType.Navigator)
            {
                int xOffset = ClientRectangle.Width - Constants.NAVOFFSET;
                int yOffset = Constants.NAVOFFSET * 2;
                int buttonsToForce = 0;
                if (!ExplorerBar.Compressed)
                {
                    int requiredWidthPerButton = Constants.NAVINSETWIDTH + Constants.NAVOFFSET;

                    long width = requiredWidthPerButton * (Controls.Count);
                    long widthAvailable = ClientRectangle.Width - requiredWidthPerButton;
                    if (width > widthAvailable)
                    {
                        // ok, it looks like we have more buttons than we can show.
                        buttonsToForce =
                            Convert.ToInt16((width - widthAvailable) / requiredWidthPerButton);
                    }
                }

                int hiddenButtonCounter = 0;
                foreach (CmsExplorerBarButton button in Controls)
                {
                    bool skipOffset = false;
                    if (!ExplorerBar.Compressed && button.NavigationButtonType == NavigationButtonType.Standard)
                    {
                        if (hiddenButtonCounter < buttonsToForce)
                        {
                            skipOffset = true;
                            button.ForceToContextMenu = true;
                            button.Collapsed = true;
                            button.Width = 0;
                            hiddenButtonCounter++;
                        }
                        else
                        {
                            button.ForceToContextMenu = false;
                            button.Collapsed = false;
                            button.Width = Constants.NAVINSETWIDTH;
                        }
                    }

                    xOffset -= button.Width;
                    button.Location = new Point(xOffset, yOffset);

                    if (!skipOffset)
                        xOffset -= Constants.NAVOFFSET;
                }
            }

            ResumeLayout();
        }

        /// <summary>
        /// Are there buttons that we need to force
        /// </summary>
        /// <returns></returns>
        public bool ForceToContextMenuButtons()
        {
            bool retValue = false;
            if (buttonType == ButtonType.Navigator)
            {
                foreach (CmsExplorerBarButton button in Controls)
                {
                    if (button.ForceToContextMenu)
                    {
                        // it only takes one to trigger
                        retValue = true;
                        break;
                    }
                }
            }
            return retValue;
        }

        /// <summary>
        /// Returns an array of buttons id
        /// </summary>
        /// <returns></returns>
        public Collection<Guid> ForcedContextButtons()
        {
            Collection<Guid> ids = new Collection<Guid>();
            if (buttonType == ButtonType.Navigator)
            {
                foreach (CmsExplorerBarButton button in Controls)
                {
                    if (button.ForceToContextMenu)
                    {
                        ids.Add(button.Id);
                    }
                }
            }
            return ids;
        }

        /*
        /// <summary>
        ///
        /// </summary>
        public void DoLayoutY()
        {
            this.SuspendLayout();
            if (this.ButtonType == ButtonType.Navigator)
            {
                int xOffset = this.ClientRectangle.Width - Constants.NAVOFFSET;
                int yOffset = Constants.NAVOFFSET + 1;

                foreach (CmsExplorerBarButton button in Controls)
                {
                    xOffset -= button.Width;
                    if (xOffset < Constants.NAVOFFSET && !ExplorerBar.Compressed)
                    {
                        ForceToContextMenu = true;
                        button.Width = 0;
                    }
                    else if (xOffset > Constants.NAVOFFSET && !ExplorerBar.Compressed)
                    {
                        ForceToContextMenu = false;
                        button.Width = Constants.NAVINSETWIDTH;
                    }

                    button.Location = new Point(xOffset, yOffset);
                    xOffset -= Constants.NAVOFFSET;
                }
            }
            this.ResumeLayout();
        }
        */

        #endregion

        #region Navigator Button Management ======================================

        // Section responsible to graphicsHandle hosting of other buttons within an explorer button

        /// <summary>
        /// This looks for a particular button in the collection to determine if a type
        /// button exists in the control
        /// </summary>
        /// <param name="nbt">The NBT.</param>
        /// <returns></returns>
        private bool NavigationInsetExists(
            NavigationButtonType nbt)
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return false;
            bool retValue = false;
            foreach (CmsExplorerBarButton button in Controls)
            {
                if (button.ButtonType == ButtonType.SmallNavigationInset && button.NavigationButtonType == nbt)
                {
                    retValue = true;
                    break;
                }
            }
            return retValue;
        }

        /// <summary>
        /// creates a button to add into the navigator control
        /// </summary>
        /// <param name="explorerBars">The explorer bar.</param>
        /// <returns></returns>
        public CmsExplorerBarButton CreateDefaultNavigationInset(
            CmsExplorerBar explorerBars)
        {
            CmsExplorerBarButton button = null;
            CmsExplorerBarButton btnResult = null;
            try
            {
                button = new CmsExplorerBarButton(explorerBars, ButtonType.SmallNavigationInset);
                button.NavigationButtonType = NavigationButtonType.ContextMenu;
                button.Width = Constants.NAVINSETWIDTH;

                btnResult = button;
                button = null;
            }
            finally
            {
                if (button != null)
                    button.Dispose();
                button = null;
            }
            return btnResult;
        }

        /// <summary>
        /// creates a button to add into the navigator control
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="explorerBars">The explorer bar.</param>
        /// <param name="select">if set to <c>true</c> [selected].</param>
        /// <param name="enabled">if set to <c>true</c> [enabled].</param>
        /// <param name="imagePaths">The image path.</param>
        /// <param name="captions">The caption.</param>
        /// <param name="compressed">Parent control collapsed?</param>
        /// <returns></returns>
        public CmsExplorerBarButton CreateNavigationInset(
            Guid id,
            CmsExplorerBar explorerBars,
            bool select,
            bool enabled,
            string imagePaths,
            string captions,
            bool compressed)
        {
            CmsExplorerBarButton button = null;
            CmsExplorerBarButton btnResult = null;
            try
            {
                button = CreateDefaultNavigationInset(explorerBars);
                button.Id = id;
                button.Selected = select;
                button.Enabled = enabled;
                button.ImagePath = imagePaths;
                button.NavigationButtonType = NavigationButtonType.Standard;

                button.Color1 = Color1;
                button.Color2 = Color2;

                if (!compressed)
                    button.Width = Constants.NAVINSETWIDTH;
                else
                    button.Width = 0;

                button.Caption = captions;

                button.ButtonClicked += new EventHandler<GenericExplorerBarButtonEventArgs>(button_ButtonClicked);
                button.ButtonSelected += new EventHandler<GenericExplorerBarButtonEventArgs>(button_ButtonSelected);

                btnResult = button;
                button = null;
            }
            finally
            {
                if (button != null)
                    button.Dispose();
                button = null;
            }
            return btnResult;
        }

        /// <summary>
        /// Adds a button into the navigator control
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="explorerBars">The explorer bar.</param>
        /// <param name="select">if set to <c>true</c> [selected].</param>
        /// <param name="enabled">if set to <c>true</c> [enabled].</param>
        /// <param name="imagePaths">The image path.</param>
        /// <param name="captions">The caption.</param>
        /// <param name="compressed">Parent control collapsed?</param>
        public void AddNavigationInset(
            Guid id,
            CmsExplorerBar explorerBars,
            bool select,
            bool enabled,
            string imagePaths,
            string captions,
            bool compressed)
        {
            // only add a navInset button to the control if it is a navigator type
            if (ButtonType == ButtonType.Navigator)
            {
                CmsExplorerBarButton button = CreateNavigationInset(id, explorerBars, select, enabled, imagePaths, captions, compressed);

                // finally add the button to the controls collection
                Controls.Add(button);
                DoLayout();
                Invalidate();
            }
        }

        /// <summary>
        /// Hide all the navInset buttons on the button
        /// </summary>
        public void HideNavigationInset()
        {
            if (ButtonType == ButtonType.Navigator)
            {
                foreach (CmsExplorerBarButton button in Controls)
                {
                    if (button.NavigationButtonType == NavigationButtonType.Standard)
                        button.Width = 0;
                }

            }
        }

        /// <summary>
        /// Show all the navInset buttons on the button
        /// </summary>
        public void ShowNavigationInsets()
        {
            if (ButtonType == ButtonType.Navigator)
            {
                foreach (CmsExplorerBarButton button in Controls)
                {
                    if (button.NavigationButtonType == NavigationButtonType.Standard)
                        button.Width = Constants.NAVINSETWIDTH;
                }
            }
        }

        /// <summary>
        /// Adds a button to navigator type button
        /// </summary>
        /// <param name="button">The button.</param>
        /// <param name="compressed">Is parent control collapsed</param>
        public void AddNavigationInset(
            CmsExplorerBarButton button,
            bool compressed)
        {
            AddNavigationInset(
                button.Id,
                button.ExplorerBar,
                button.Selected,
                button.Enabled,
                button.ImagePath,
                button.Caption,
                compressed);
        }

        /// <summary>
        /// Resets the controls in button types that are of a Navigator type.
        /// </summary>
        public void ResetNavigationInset()
        {
            if (ButtonType == ButtonType.Navigator)
            {
                Controls.Clear();
                CmsExplorerBarButton button = null;
                CmsExplorerBarButton tmpButton = null;
                try
                {
                    tmpButton = new CmsExplorerBarButton(explorerBar, ButtonType.SmallNavigationInset);
                    tmpButton.NavigationButtonType = NavigationButtonType.ContextMenu;
                    tmpButton.Width = Constants.NAVINSETWIDTH;
                    tmpButton.ShowExplorerContextMenu += new EventHandler(button_ShowExplorerContextMenu);

                    tmpButton.Color1 = Color1;
                    tmpButton.Color2 = Color2;

                    button = tmpButton;
                    tmpButton = null;
                }
                finally
                {
                    if (tmpButton != null)
                        tmpButton.Dispose();
                    tmpButton = null;
                }
                if (button != null)
                {
                    Controls.Add(button);
                    DoLayout();
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Removes whatever navInset button is requested.
        /// </summary>
        /// <param name="id">The id.</param>
        public void RemoveNavigationInset(
            String id)
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return;

            foreach (CmsExplorerBarButton button in Controls)
            {
                if (button.Id.ToString() == id)
                {
                    Controls.Remove(button);
                    DoLayout();
                    Invalidate();
                    break;
                }
            }
        }

        /// <summary>
        /// Removes a navInset button that we know the id for.
        /// </summary>
        /// <param name="id">The id.</param>
        public void RemoveNavigationInset(
            Guid id)
        {
            RemoveNavigationInset(id.ToString());
        }

        /// <summary>
        /// Removes a navInset button when we actually have a graphicsHandle to the button
        /// </summary>
        /// <param name="button"></param>
        public void RemoveNavigationInset(
            CmsExplorerBarButton button)
        {
            RemoveNavigationInset(button.Id.ToString());
        }

        /// <summary>
        /// Enabled or disabled status for an individual button in the navigation bar
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enabled"></param>
        public void NavigationInsetEnabledByKey(
            string id,
            bool enabled)
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return;

            foreach (CmsExplorerBarButton button in Controls)
            {
                if (button.Id.ToString() == id)
                {
                    button.Enabled = enabled;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Unselect the context menu.
        /// </summary>
        /// <remarks>
        /// This function is necessary because a message does not get sent back to the button when
        /// a context menu closes unless we call the method.
        /// </remarks>
        public void UnselectContextMenu()
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return;
            foreach (CmsExplorerBarButton button in Controls)
            {
                if (button.NavigationButtonType == NavigationButtonType.ContextMenu)
                {
                    button.Selected = false;
                    break;
                }
                button.Selected = false;
            }
        }

        /// <summary>
        /// Unselect all the buttons except the id value we are processing
        /// </summary>
        /// <param name="id"></param>
        public void UnselectAllButThisOne(
            String id)
        {
            if (string.IsNullOrEmpty(id) || ButtonType != ButtonType.Navigator) return;
            foreach (CmsExplorerBarButton button in Controls)
            {
                if (button.Id.ToString() != id) button.Selected = false;
                else button.Selected = true;
            }

        }

        /// <summary>
        /// Unselects all the buttons in the navigator control except the one
        /// that is being passed.
        /// </summary>
        /// <param name="id"></param>
        public void UnselectAllButThisOne(
            Guid id)
        {
            UnselectAllButThisOne(id.ToString());
        }

        /// <summary>
        /// When we only know the button we want to unselect
        /// </summary>
        /// <param name="button"></param>
        public void UnselectAllButThisOne(
            CmsExplorerBarButton button)
        {
            if (button == null) return;
            UnselectAllButThisOne(button.Id.ToString());
        }

        /// <summary>
        /// Unselect all of the buttons
        /// </summary>
        public void UnselectAll()
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return;
            foreach (CmsExplorerBarButton button in Controls)
                button.Selected = false;
        }

        /// <summary>
        /// Sets the visible modules for the button
        /// </summary>
        /// <param name="value"></param>
        public void SetVisibleModules(
            Collection<ModuleId> value)
        {
            _visibleModules = value;
        }

        /// <summary>
        ///
        /// </summary>
        public void ForceRedraw()
        {
            if (Controls.Count == 0 || ButtonType != ButtonType.Navigator) return;
            foreach (CmsExplorerBarButton button in Controls)
            {
                button.Refresh();
            }
        }

        #endregion

        #region IExplorerBarVisibilityLimiter Members ============================

        /// <summary>
        ///
        /// </summary>
        public VisibilityLimiter VisibilityLimiter { get; set; }

        /// <summary>
        ///
        /// </summary>
        public BatchType VisibilityBatch { get; set; }

        /// <summary>
        ///
        /// </summary>
        public VisibilityLogic VisibilityLogic { get; set; }

        /// <summary>
        ///
        /// </summary>
        public Collection<ModuleId> VisibleModules
        {
            get
            {
                _visibleModules = _visibleModules ?? new Collection<ModuleId>();
                return _visibleModules;
            }
        }

        /// <summary>
        ///
        /// </summary>
        public string VisibilityExpression { get; set; }

        #endregion

        #region Overridden Methods ===============================================

        #region Painting/Drawing =================================================

        /// <summary>
        /// Paint the control
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(
            PaintEventArgs e)
        {
            if (e == null) throw new ArgumentNullException("e");
            base.OnPaint(e);

            Bitmap bmpControl = null;
            Graphics graphicsHandle = null;
            try
            {
                // establish the variables needed for the function
                Rectangle rect = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
                bmpControl = CMSharedMethods.GetNewBitMap(ClientSize.Width, ClientSize.Height);
                graphicsHandle = Graphics.FromImage(bmpControl);
                graphicsHandle.Clear(Color.Transparent);
                graphicsHandle.SmoothingMode = SmoothingMode.AntiAlias;
                Point ptOffset = new Point(0, 0);

                switch (ButtonType)
                {
                    case ButtonType.Navigator:
                        PaintNavigator(graphicsHandle);
                        break;
                    case ButtonType.Separator:
                        PaintSeparator(graphicsHandle);
                        break;
                    case ButtonType.SmallNavigationInset:
                        PaintSmallNavigationInset(graphicsHandle);
                        break;
                    case ButtonType.Standard:
                        PaintStandard(graphicsHandle);
                        break;
                }

                // render a border on the button so it looks like a button when drawn
                if (ButtonType != ButtonType.SmallNavigationInset)
                    CMSharedMethods.RenderBorder(graphicsHandle, rect, BackColor);

                if (Enabled)
                    e.Graphics.DrawImage(bmpControl, ptOffset);
                else
                    ControlPaint.DrawImageDisabled(e.Graphics,
                        bmpControl, ptOffset.X, ptOffset.Y, SystemColors.InactiveBorder);
            }
            finally
            {
                // dispose the object that we created
                if (graphicsHandle != null)
                {
                    GC.SuppressFinalize(graphicsHandle);
                    graphicsHandle.Dispose();
                }
                graphicsHandle = null;

                if (bmpControl != null)
                {
                    GC.SuppressFinalize(bmpControl);
                    bmpControl.Dispose();
                }
                bmpControl = null;
            }
        }

        #endregion

        #region Mouse Movement ===================================================

        /// <summary>
        /// If mouse down and user is dragging move the separator control on the parent
        /// control of the button
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseMove(
            MouseEventArgs e)
        {
            if (e == null) throw new ArgumentNullException("e");
            base.OnMouseMove(e);
            if (!mouseDown || ButtonType != ButtonType.Separator)
                return;

            if (explorerBar != null)
                OnSeparatorPointChanged(new ExplorerBarPointChangedEventArgs(Location.Y + e.Y));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseUp(
            MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (ButtonType == ButtonType.Separator)
                mouseDown = false;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseDown(
            MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (ButtonType == ButtonType.Separator)
                mouseDown = true;
        }

        /// <summary>
        /// Based on the type of button that is being entered we need change
        /// the cursor type
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseEnter(
            EventArgs e)
        {
            base.OnMouseEnter(e);
            switch (ButtonType)
            {
                case ButtonType.Navigator:
                    Cursor = Cursors.Default;
                    break;
                case ButtonType.Separator:
                    Cursor = Cursors.SizeNS;
                    break;
                case ButtonType.SmallNavigationInset:
                case ButtonType.Standard:
                    Cursor = Cursors.Hand;
                    break;
            }
            FocusState = FocusState.Mouse;
        }

        /// <summary>
        /// User is leaving the mouse control
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseLeave(
            EventArgs e)
        {
            base.OnMouseLeave(e);
            Cursor = Cursors.Default;
            FocusState = FocusState.None;
        }

        /// <summary>
        /// User is hovering the mouse over the control.
        /// </summary>
        /// <remarks>
        /// We only need to worry about showing a tooltip if the button is
        /// a small nav inset.
        /// </remarks>
        /// <param name="e"></param>
        protected override void OnMouseHover(
            EventArgs e)
        {
            base.OnMouseHover(e);
            if (ButtonType == ButtonType.SmallNavigationInset)
            {
                ToolTip tt = null;
                try
                {
                    tt = new ToolTip();
                    tt.SetToolTip(this, Caption);
                }
                finally
                {
                    if (tt != null)
                        tt.Dispose();
                    tt = null;
                }
            }
        }

        /// <summary>
        /// Trigger whatever the button is designed for
        /// </summary>
        /// <param name="e"></param>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (ButtonType == ButtonType.Separator)
                return;

            // set up the event argument to make the call for execution
            GenericExplorerBarButtonEventArgs gbea = new GenericExplorerBarButtonEventArgs(this);

            switch (ButtonType)
            {
                case ButtonType.SmallNavigationInset:
                    Selected = true;
                    if (Enabled && NavigationButtonType == NavigationButtonType.ContextMenu)
                        OnShowExplorerContextMenu(EventArgs.Empty);
                    else
                        OnButtonClicked(gbea);

                    break;
                case ButtonType.Navigator:
                case ButtonType.Standard:
                    if (Enabled)
                    {
                        Selected = true;
                        OnButtonClicked(gbea);
                    }
                    break;
            }
        }

        #endregion

        #endregion

        #region On_XXX events ====================================================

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
        ///
        /// </summary>
        /// <param name="e"></param>
        private void OnRequestServerData(
            ServerDataEventArgs e)
        {
            if (RequestServerData != null)
                RequestServerData(this, e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="eventArgs"></param>
        private void OnSeparatorPointChanged(
            ExplorerBarPointChangedEventArgs eventArgs)
        {
            if (SeparatorPointChanged != null)
                SeparatorPointChanged(this, eventArgs);
        }

        /// <summary>
        /// Show the context menu for the control
        /// </summary>
        /// <param name="e"></param>
        private void OnShowExplorerContextMenu(
            EventArgs e)
        {
            if (ShowExplorerContextMenu != null)
                ShowExplorerContextMenu(this, e);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="eventArgs"></param>
        private void OnButtonClicked(
            GenericExplorerBarButtonEventArgs eventArgs)
        {
            if (ButtonClicked != null)
                ButtonClicked(this, eventArgs);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="eventArgs"></param>
        private void OnButtonSelected(
            GenericExplorerBarButtonEventArgs eventArgs)
        {
            if (ButtonSelected != null)
                ButtonSelected(this, eventArgs);
        }

        #endregion

        #region Custom Drawing Methods ===========================================

        /// <summary>
        /// Used to graphicsHandle the drawing of the button when we have a navigator type
        /// </summary>
        /// <param name="graphicsHandle"></param>
        private void PaintNavigator(
            Graphics graphicsHandle)
        {
            using (LinearGradientBrush lgb = new LinearGradientBrush(ClientRectangle,
                Color1,
                Color2,
                LinearGradientMode.Vertical))
            {
                graphicsHandle.FillRectangle(lgb, 0, 0, Width, Height);
            }
        }

        /// <summary>
        /// Paints the background for the navigator control
        /// </summary>
        /// <param name="graphicsHandle"></param>
        /// <param name="width"></param>
        private void PaintNavigatorParent(
            Graphics graphicsHandle,
            int width)
        {
            using (LinearGradientBrush lgb = new LinearGradientBrush(new Rectangle(0, 0, width, Constants.STANDARDHEIGHT),
                Color1,
                Color2,
                LinearGradientMode.Vertical))
            {
                graphicsHandle.FillRectangle(lgb, 0, 0, width, Constants.STANDARDHEIGHT);
            }
        }

        /// <summary>
        /// Used to graphicsHandle the drawing of the button when we have separator type
        /// </summary>
        /// <param name="graphicsHandle"></param>
        private void PaintSeparator(
            Graphics graphicsHandle)
        {
            LinearGradientBrush lgbBrush = null;
            SolidBrush c2 = null;
            Font font = null;
            try
            {
                c2 = new SolidBrush(Color2);
                // highlight brush if the button has focus
                if (FocusState == FocusState.Mouse)
                    lgbBrush = new LinearGradientBrush(ClientRectangle, ColorMouseFocusHighlight1, ColorMouseFocusHighlight2, LinearGradientMode.Vertical);
                else
                    lgbBrush = new LinearGradientBrush(ClientRectangle, Color1, Color2, LinearGradientMode.Vertical);

                graphicsHandle.FillRectangle(lgbBrush, 0, 0, Width, Height);

                // draw the lines for the separator
                Point startingPoint = new Point((ClientRectangle.Width / 2), ClientRectangle.Y + 1);
                startingPoint.X -= 25;

                Point ptOffset = startingPoint;
                font = new Font("Marlett", 5f, FontStyle.Regular);
                int pixelOffset = 5;

                for (int loop = 0; loop < 10; loop++)
                {
                    ptOffset.X = startingPoint.X;
                    ptOffset.X += loop * pixelOffset;
                    ptOffset.Y = startingPoint.Y;

                    // draw shadow first
                    graphicsHandle.DrawString("i", font, Brushes.WhiteSmoke, ptOffset);
                    // draw the object
                    graphicsHandle.DrawString("i", font, c2, ptOffset.X + 1, ptOffset.Y + 1);
                }
            }
            finally
            {
                if (c2 != null)
                    c2.Dispose();
                c2 = null;

                // dispose the font we created
                if (font != null)
                    font.Dispose();
                font = null;

                if (lgbBrush != null)
                    lgbBrush.Dispose();
                lgbBrush = null;
            }
        }

        /// <summary>
        /// Used to graphicsHandle painting the control when we need a small nav inset button - this is
        /// the button the user clicks on for menu
        /// </summary>
        /// <param name="graphicsHandle"></param>
        private void PaintSmallNavigationInset(
            Graphics graphicsHandle)
        {
            // this next block of code became required when drawing small nav inset buttons in a compressed
            // state due to the blocking of the background on the release of the compressed object state
            // of the parent - basically we are creating the background that is shown below the button
            // and storing it into a bitmap. The back image of the button is then taken from the bitmap we
            // just created

            Bitmap bmpParentBackground = null;
            Graphics gfrxParent = null;
            Font fontType = null;
            Font fontNoImage = null;
            Brush fontBrush = null;
            StringFormat sf = null;
            LinearGradientBrush lgb = null;
            try
            {
                bmpParentBackground = new Bitmap(ExplorerBar.Width, Constants.STANDARDHEIGHT);
                gfrxParent = Graphics.FromImage(bmpParentBackground);
                PaintNavigatorParent(gfrxParent, ExplorerBar.Width);

                Point pointLocation = new Point(Location.X, Location.Y);
                backImage = CMSharedMethods.CaptureBackImageModified(pointLocation, Size, bmpParentBackground);

                fontType = new Font("Marlett", 8.25f, FontStyle.Regular);

                sf = CMSharedMethods.StringRequirements(CaptionAlign.MiddleLeft);
                sf.Trimming = StringTrimming.None;

                // there is only one brush created in this since if we don't have focus or the
                // control is not selected, then we will use the Image bitmap from the parent
                lgb = new LinearGradientBrush(ClientRectangle, ColorSelectedHighlight1, ColorSelectedHighlight2, LinearGradientMode.Vertical);
                if (FocusState == FocusState.Mouse || Selected)
                {
                    graphicsHandle.FillRectangle(lgb, 0, 0, Width, Height);
                    fontBrush = new SolidBrush(SelectedFontColor);
                }
                else
                {
                    graphicsHandle.DrawImage(backImage, new Point(0, 0));
                    fontBrush = new SolidBrush(NonSelectedFontColor);
                }

                // based on the type of button this is, it will determine what is drawn into
                // the control.
                if (NavigationButtonType == NavigationButtonType.ContextMenu)
                {
                    // this draws the wingding object of a down arrow with an underline, used for the
                    // context menu button on the control...
                    graphicsHandle.DrawString("7", fontType, fontBrush, ClientRectangle, sf);
                }
                else
                {
                    Rectangle iconRect = new Rectangle(0, 0, bmpDefaultSize.Width, bmpDefaultSize.Height);
                    // if the image is valid then just draw it at a slight offset from the edge
                    if (imageValid)
                        graphicsHandle.DrawImage(bmpSmall, new Point(1, 1));
                    else
                    {
                        // we have to display something, so lets just draw a symbol to the area.
                        if (FocusState == FocusState.Mouse || Selected)
                            fontNoImage = new Font("Wingdings", 8.25f, FontStyle.Bold);
                        else
                            fontNoImage = new Font("Wingdings", 8.25f, FontStyle.Regular);
                        graphicsHandle.DrawString("¢", fontNoImage, fontBrush, iconRect, sf);
                    }
                }
            }
            finally
            {
                // dispose of any objects we don't need any longer
                if (bmpParentBackground != null)
                    bmpParentBackground.Dispose();
                bmpParentBackground = null;

                if (gfrxParent != null)
                    gfrxParent.Dispose();
                gfrxParent = null;

                if (fontNoImage != null)
                    fontNoImage.Dispose();
                fontNoImage = null;

                if (fontType != null)
                    fontType.Dispose();
                fontType = null;

                if (fontBrush != null)
                    fontBrush.Dispose();
                fontBrush = null;

                if (sf != null)
                    sf.Dispose();
                sf = null;

                if (lgb != null)
                    lgb.Dispose();
                lgb = null;
            }
        }

        /// <summary>
        /// Used to graphicsHandle drawing the buttons in their default state
        /// </summary>
        /// <param name="graphicsHandle"></param>
        private void PaintStandard(
            Graphics graphicsHandle)
        {
            Brush fontBrush = null;
            Font fontType = null;
            StringFormat sf = null;
            LinearGradientBrush lgbBrush = null;
            try
            {
                // graphicsHandle the string formatting for the control
                sf = CMSharedMethods.StringRequirements(CaptionAlign.MiddleLeft);
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;

                Rectangle textRect, iconRect = new Rectangle();

                if ((!string.IsNullOrEmpty(ImagePath) && imageValid) || (imageValid))
                {
                    textRect = new Rectangle(bmpDefaultSize.Width + Constants.NAVOFFSET + 3,
                        Constants.NAVOFFSET,
                        (ClientRectangle.Width - 3) - bmpDefaultSize.Width - (Constants.NAVOFFSET * 2),
                        Height - (Constants.NAVOFFSET * 2));

                    iconRect = new Rectangle(Constants.NAVOFFSET + 1,
                        Constants.NAVOFFSET + 1,
                        bmpDefaultSize.Width,
                        bmpDefaultSize.Height);
                }
                else
                {
                    textRect = new Rectangle(Constants.NAVOFFSET,
                        Constants.NAVOFFSET,
                        ClientRectangle.Width - (Constants.NAVOFFSET * 2),
                        Height - (Constants.NAVOFFSET * 2));
                }

                if (focusState == FocusState.Mouse && !Selected)
                    lgbBrush = new LinearGradientBrush(ClientRectangle, ColorMouseFocusHighlight1, ColorMouseFocusHighlight2, LinearGradientMode.Vertical);
                else if (focusState == FocusState.Mouse && Selected)
                    lgbBrush = new LinearGradientBrush(ClientRectangle, ColorMouseFocusSelectedHighlight1, ColorMouseFocusSelectedHighlight2, LinearGradientMode.Vertical);
                else if (Selected)
                    lgbBrush = new LinearGradientBrush(ClientRectangle, ColorSelectedHighlight1, ColorSelectedHighlight2, LinearGradientMode.Vertical);
                else
                    lgbBrush = new LinearGradientBrush(ClientRectangle, Color1, Color2, LinearGradientMode.Vertical);

                if (FocusState == FocusState.Mouse || Selected)
                {
                    fontType = new Font(CaptionFont, FontStyle.Bold);
                    fontBrush = new SolidBrush(SelectedFontColor);
                }
                else
                {
                    fontBrush = new SolidBrush(NonSelectedFontColor);
                    fontType = (Font)CaptionFont.Clone();
                }

                graphicsHandle.FillRectangle(lgbBrush, 0, 0, Width, Height);
                if (imageValid)
                    graphicsHandle.DrawImage(bmpImage, iconRect);

                graphicsHandle.DrawString(Caption, fontType, fontBrush, textRect, sf);
            }
            finally
            {
                // dispose of the objects we created during this method
                if (fontType != null)
                    fontType.Dispose();
                fontType = null;

                if (fontBrush != null)
                    fontBrush.Dispose();
                fontBrush = null;

                if (sf != null)
                    sf.Dispose();
                sf = null;

                if (lgbBrush != null)
                    lgbBrush.Dispose();
                lgbBrush = null;
            }
        }

        #endregion

        #region Navigator button wiring ==========================================

        /// <summary>
        ///
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ButtonSelected(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
            OnButtonSelected(e);
        }

        /// <summary>
        /// Called when the user clicks on a small inset button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ButtonClicked(
            object sender,
            GenericExplorerBarButtonEventArgs e)
        {
            OnButtonClicked(e);
        }

        /// <summary>
        /// Called when the user clicks on the context menu button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_ShowExplorerContextMenu(
            object sender,
            EventArgs e)
        {
            OnShowExplorerContextMenu(e);
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        ///
        /// </summary>
        private void InitializeSettings()
        {
            bmpImage = null;
            bmpSmall = null;
            bmpDefaultSize = new Size(24, 24);
            bmpSmallSize = new Size(16, 16);
            imageValid = false;

            focusState = FocusState.None;
            collapsed = false;
            mouseDown = false;
            selected = false;

            ButtonType = ButtonType.Standard;
            Height = CalculatedHeight;
            Id = Guid.NewGuid();

            // original color values;
            Color1 = SystemColors.Control;
            Color2 = SystemColors.GradientActiveCaption;
            ColorSelectedHighlight1 = Color.Bisque;
            ColorSelectedHighlight2 = Color.DarkOrange;
            ColorMouseFocusHighlight1 = Color.Bisque;
            ColorMouseFocusHighlight2 = Color.Orange;
            ColorMouseFocusSelectedHighlight1 = Color.Bisque;
            ColorMouseFocusSelectedHighlight2 = Color.OrangeRed;
            SelectedFontColor = Color.Black;
            NonSelectedFontColor = SystemColors.ActiveCaption;
            CaptionFont = new Font(Constants.DEFAULT_FONT_NAME, 8.25f, FontStyle.Regular);
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            if (ButtonType == ButtonType.Separator)
                return String.Format("ButtonType = {0}", ButtonType.ToString());
            else
                return String.Format("Caption = '{0}', ButtonType = {1}", Caption, ButtonType.ToString());
        }

        #endregion

        #region Variable that Map back to Properties =============================

        // not all properties using the new format require a backing variable to control the information
        // for the _property - really only required when we have to perform something special on the
        // set event of the control
        private ButtonType buttonType;                               // type of button
        private bool collapsed;                                         // is the button compressed - basically it's height is set to
        // zero when it is.
        private FocusState focusState;                              // focus state for the control

        #endregion

        #region Internal Class Data ==============================================

        private CmsExplorerBar explorerBar = null;
        private Bitmap bmpImage;                                        // default Image to use (24,24)
        private Bitmap bmpSmall;                                        // Image represents small (16, 16)
        private Bitmap backImage;                                       // background Image to graphicsHandle small nav inset
        private Size bmpDefaultSize;                                    // when the button is drawn normally - non minimized - on the navigator
        // button - how big is the Image
        private Size bmpSmallSize;                                      // when the button is drawn minimized on the navigator
        // button - how big is the Image

        private string caption;                                         // caption to draw on the button
        private bool selected;                                          // is the control currently selected

        private string imagePath;                                       // path for string
        private bool imageValid;                                        // is the path to the Image valid
        private bool mouseDown;                                         // is the button currently down

        private Collection<ModuleId> _visibleModules;                   // visible modules
        private int _clickAction;                                       // what are we to show when the user clicks on the button.

        #endregion
    }
}

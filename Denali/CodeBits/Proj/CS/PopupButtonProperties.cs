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

// Ignore Spelling: Popups tmp kcc

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Windows.Forms;
using CMGraphics;
using CMGraphics.Enumerators;
using CmsDenaliCommon;
using CmsDenaliUIControls.Publishing;
using CmsDenaliUIControls.Settings;

namespace CmsDenaliUIControls.Popups
{
    /// <summary>
    /// Popup to allow user to set properties for an explorer bar button
    /// </summary>
    [ToolboxItem(false)]
    public partial class PopupButtonProperties
        : UserControl
    {
        #region CTOR =============================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupButtonProperties"/> class.
        /// </summary>
        public PopupButtonProperties()
        {
            InitializeComponent();
            InitializeSettings();
        }

        #endregion

        #region Properties =======================================================

        /// <summary>
        /// Gets or sets the button.
        /// </summary>
        /// <value>
        /// The button.
        /// </value>
        public CmsExplorerBarXmlButton Button
        {
            get => button;
            set
            {
                if (value != button)
                {
                    button = value;
                    SetFormFromButton();
                }
            }
        }

        /// <summary>
        /// Does user want to apply color settings to all buttons in the collection for
        /// the explorer bar user is currently defining.
        /// </summary>
        public bool ApplyColorSettingsToAll
        {
            get => chkApplyColorSettingToAll.Checked;
            set => chkApplyColorSettingToAll.Checked = value;
        }

        /// <summary>
        /// Does user want system objects such as navigation inset buttons, separator lines
        /// etc. with values
        /// </summary>
        public bool ApplyColorSettingsToSystem
        {
            get => chkApplyColorSettingsToSystem.Checked;
            set => chkApplyColorSettingsToSystem.Checked = value;
        }

        /// <summary>
        /// Gets or sets the color font button settings.
        /// </summary>
        /// <value>
        /// The color font button settings.
        /// </value>
        public CmsExplorerBarXmlColorFontButtonSettings ColorFontButtonSettings
        {
            get => Button.XmlColorFontButtonSettings;
            set => Button.XmlColorFontButtonSettings = value;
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

            if (Parent != null && (Parent as CmsPopup).ProcessResizing(m))
                return;

            base.WndProc(ref m);
        }

        #endregion

        #region Private Control Management =======================================

        #region Button Management ================================================

        /// <summary>
        /// Handles the Click event of the btnHighlightDefaults control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnHighlightDefaults_Click(
            object sender,
            EventArgs e) =>
            SetDefaultHighlightColorValues();

        /// <summary>
        /// Handles the Click event of the btnButtonDefaults control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnButtonDefaults_Click(
            object sender,
            EventArgs e) =>
            SetDefaultButtonColorValues();

        /// <summary>
        /// Handles the Click event of the btnCheckAll control.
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
        /// Handles the Click event of the btnOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnOK_Click(
            object sender,
            EventArgs e)
        {
            SetButtonFromForm();
            CloseForm();
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnCancel_Click(
            object sender,
            EventArgs e) =>
            CloseForm();

        /// <summary>
        /// Handles the Click event of the btnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnClose_Click(
            object sender,
            EventArgs e) =>
            CloseForm();

        /// <summary>
        /// Handles the Click event of the btnBrowse control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnBrowse_Click(
            object sender,
            EventArgs e)
        {
            if (rdoLocalOrNetworkedDrive.Checked)
                SelectImageFileFromHardDrive(txtImagePath.Text);
            else
                ShowPopupImagePicker(txtImagePath.Text);
        }

        /// <summary>
        /// Set the font of the preview button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnSetFont_Click(
            object sender,
            EventArgs e)
        {
            // fontDialog.Font = cmsSampleExplorerButton1.CaptionFont;
            // Show the font form
            if (fontDialog.ShowDialog(this) == DialogResult.OK)
                cmsSampleExplorerButton1.CaptionFont = fontDialog.Font;
        }

        #endregion

        /// <summary>
        /// Populate the text field with whatever value the user wants to be assigned
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ToolStripDropDownClosedEventArgs"/> instance containing the event data.</param>
        private void popupImagePicker_Closed(
            object sender,
            ToolStripDropDownClosedEventArgs e)
        {
            _ii = popupSqlPicker.ImageInfo;
            txtImagePath.Text = popupSqlPicker.FileName;
            SetPreviewImages();
        }

        /// <summary>
        /// Handles the TextChanged event of the txtButtonCaption control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void txtButtonCaption_TextChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.Caption = txtButtonCaption.Text;

        #endregion

        #region Private Methods ==================================================

        /// <summary>
        /// Initializes the settings.
        /// </summary>
        private void InitializeSettings()
        {
            button = null;
            a = Assembly.GetExecutingAssembly();
            btnClose.Image = Image.FromStream(a.GetManifestResourceStream("CmsDenaliUIControls.Resources.cross.png"));
            btnBrowse.Image = Image.FromStream(a.GetManifestResourceStream("CmsDenaliUIControls.Resources.magnifier.png"));

            // visibility settings
            checkedListModules.Items.Clear();
            checkedListModules.Items.AddRange(CmsSharedMethods.GetAllModulesLongName());
            checkedListModules.CheckOnClick = true;

            cboVisibilityBatch.Items.Clear();
            cboVisibilityBatch.Items.AddRange(Enum.GetNames(typeof(BatchType)));
            if (cboVisibilityBatch.Items.Count > 0)
                cboVisibilityBatch.SelectedIndex = 0;

            popupSqlPicker = new PopupSqlPicker();
            popupSqlPicker.Size = new Size(570, 525);
            popupSqlPicker.SqlDataType = SqlDataType.Images;
            popupImagePicker = new CmsPopup(popupSqlPicker);
            popupImagePicker.Resizable = true;
            popupImagePicker.Closed += new ToolStripDropDownClosedEventHandler(popupImagePicker_Closed);
            popupImagePicker.AutoClose = false;

            // handle an object that will save values for the user
            SetColor1(this, EventArgs.Empty);
            SetColor2(this, EventArgs.Empty);
            SetSelectedFontColor(this, EventArgs.Empty);
            SetNonSelectedFontColor(this, EventArgs.Empty);
            SetSHCLR1(this, EventArgs.Empty);
            SetSHCLR2(this, EventArgs.Empty);
            SetMFHCLR1(this, EventArgs.Empty);
            SetMFHCLR2(this, EventArgs.Empty);
            SetMFSHCLR1(this, EventArgs.Empty);
            SetMFSHCLR2(this, EventArgs.Empty);

            SetDefaultButtonColorValues();
            SetDefaultHighlightColorValues();
        }

        /// <summary>
        /// Set the default value for regular color of buttons
        /// </summary>
        private void SetDefaultButtonColorValues()
        {
            SetColorRadio("Color1", SystemColors.Control);
            SetColorRadio("Color2", SystemColors.GradientActiveCaption);
            SetColorRadio("SelectedFontColor", Color.Black);
            SetColorRadio("NonSelectedFontColor", SystemColors.ActiveCaption);

            cmsCustomColorPreviewCLR1.BackColor = SystemColors.Control;
            cmsCustomColorPreviewCLR2.BackColor = SystemColors.GradientActiveCaption;
            cmsCustomColorPreviewSelectedFont.BackColor = Color.Black;
            cmsCustomColorPreviewNonSelectedFont.BackColor = SystemColors.ActiveCaption;
        }

        /// <summary>
        /// Set the default values for highlight values
        /// </summary>
        private void SetDefaultHighlightColorValues()
        {
            SetColorRadio("SHCLR1", Color.Bisque);
            cmsCustomColorPreviewSH1.BackColor = Color.Bisque;

            SetColorRadio("SHCLR2", Color.DarkOrange);
            cmsCustomColorPreviewSH2.BackColor = Color.DarkOrange;

            SetColorRadio("MFHCLR1", Color.Bisque);
            cmsCustomColorPreviewMFH1.BackColor = Color.Bisque;

            SetColorRadio("MFHCLR2", Color.Orange);
            cmsCustomColorPreviewMFH2.BackColor = Color.Orange;

            SetColorRadio("MFSHCLR1", Color.Bisque);
            cmsCustomColorPreviewMFSH1.BackColor = Color.Bisque;

            SetColorRadio("MFSHCLR2", Color.OrangeRed);
            cmsCustomColorPreviewMFSH2.BackColor = Color.OrangeRed;
        }

        /// <summary>
        /// Set the preview images on the control.
        /// </summary>
        private void SetPreviewImages()
        {
            Bitmap bmp = null;
            Bitmap tmpBitmap = null;
            Graphics graphicsHandle = null;
            try
            {
                if (_ii != null && _ii.Bytes.Count > 0)
                {
                    // this causes a problem because the Bytes collection is based on an objectModel collection
                    // rather than a generic collection
                    //MemoryStream ms = new MemoryStream(_ii.Bytes.ToArray<Byte>());

                    PictureBox pb = null;
                    if (_ii.FileName.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
                    {
                        //CMMultiSizedIcon cmsMI = new CMMultiSizedIcon(ms);
                        CMMultiSizedIcon cmsMI = new CMMultiSizedIcon(_ii.AsMemoryStream());
                        pctPreview16x16.Image = cmsMI.FindIcon(DisplayType.Smallest).ToBitmap();
                        pctPreview24x24.Image = cmsMI.BuildIcon(new Size(24, 24)).ToBitmap();
                    }
                    else
                    {
                        // create a bitmap from a memory stream
                        //Bitmap bmp = new Bitmap(ms);
                        bmp = new Bitmap(_ii.AsMemoryStream());

                        // we need to do it like this to make sure the Image is displayed properly in the
                        // picture preview control, otherwise we end up with
                        tmpBitmap = new Bitmap(pb.Width, pb.Height);
                        Rectangle targetRect = new Rectangle(0, 0, pb.Width, pb.Height);
                        graphicsHandle = Graphics.FromImage(tmpBitmap);
                        graphicsHandle.DrawImage(bmp, targetRect);
                        pctPreview16x16.Image = tmpBitmap;
                        tmpBitmap = null;
                    }
                }
            }
            finally
            {
                tmpBitmap?.Dispose();
                bmp?.Dispose();
                graphicsHandle?.Dispose();
            }
        }

        /// <summary>
        /// Resets the form to a clean slate
        /// </summary>
        private void ResetForm()
        {
            // image settings tab
            txtButtonCaption.Text = string.Empty;
            txtImagePath.Text = string.Empty;
            pctPreview16x16.Image = null;
            pctPreview24x24.Image = null;

            // visible module tab
            rdoNoVisibilitySetting.Checked = true;
            CmsSharedMethods.ResetCheckedListBox(checkedListModules);
            cboVisibilityBatch.Text = BatchType.NotSpecified.ToString();
            txtExpression.Text = string.Empty;

            // select the images tab
            tabMaster.SelectedIndex = 0;
        }

        /// <summary>
        /// Sets the form with values from the button that is passed
        /// </summary>
        private void SetFormFromButton()
        {
            FileStream fs = null;
            try
            {
                ResetForm();
                txtButtonCaption.Text = button.Caption;
                cmsSampleExplorerButton1.Caption = button.Caption;

                txtImagePath.Text = button.ImagePath;
                cmsSampleExplorerButton1.ImagePath = button.ImagePath;

                if (button.ImageLocation == MapFileManagement.LocalOrNetworkedDrive)
                    rdoLocalOrNetworkedDrive.Checked = true;
                else
                    rdoSqlServer.Checked = true;

                // handle the preview picture no matter what it is.
                if (button.ImageBytes == null)
                {
                    // determine if the image is valid for what we are doing
                    if (File.Exists(button.ImagePath))
                    {
                        _ii = _ii ?? new ImageInfo();

                        _ii.FileName = button.ImagePath;
                        _ii.Bytes.Clear();

                        fs = File.OpenRead(button.ImagePath);                       // filestream we are going to load
                        byte[] data = new byte[fs.Length];                          // byte array declared of proper size.
                        CmsSharedMethods.ReadWholeArray(fs, data);                  // get the byte array to populate to the _ii object
                        if (data.Length > 0)
                            _ii.Bytes.AddRange(data);
                    }
                }
                else
                    _ii = button.ImageBytes;

                SetPreviewImages();

                // handle visibility settings for the button by module if required
                switch (button.VisibilityLimiter)
                {
                    case VisibilityLimiter.None:
                        rdoNoVisibilitySetting.Checked = true;
                        break;
                    case VisibilityLimiter.Module:
                        // walk through the checked items in the list box.
                        rdoVisibilityModuleLevel.Checked = true;
                        SelectModules(button.VisibleModules);
                        break;
                    case VisibilityLimiter.Batch:
                        rdoVisibilityByBatch.Checked = true;
                        cboVisibilityBatch.Text = button.VisibilityBatch.ToString();
                        break;
                    case VisibilityLimiter.Expression:
                        rdoVisibilityByExpression.Checked = true;
                        txtExpression.Text = button.VisibilityExpression;
                        break;
                }

                // handle setting the display options for user clicking on the button
                if (button.ClickAction == 0)
                    rdoClickOnDisplayWorkflowArea.Checked = true;
                else
                    rdoClickOnDisplayReportArea.Checked = true;

                // color/font settings
                SetFormFromColorSettings();
            }
            finally
            {
                fs?.Close();
            }
        }

        /// <summary>
        /// Sets the form from color settings.
        /// </summary>
        private void SetFormFromColorSettings()
        {
            SetColorRadio("Color1", ColorFontButtonSettings.Color1);
            cmsCustomColorPreviewCLR1.BackColor = ColorFontButtonSettings.Color1;
            cmsSampleExplorerButton1.Color1 = ColorFontButtonSettings.Color1;

            SetColorRadio("Color2", ColorFontButtonSettings.Color2);
            cmsCustomColorPreviewCLR2.BackColor = ColorFontButtonSettings.Color2;
            cmsSampleExplorerButton1.Color2 = ColorFontButtonSettings.Color2;

            SetColorRadio("SelectedFontColor", ColorFontButtonSettings.SelectedFontColor);
            cmsCustomColorPreviewSelectedFont.BackColor = ColorFontButtonSettings.SelectedFontColor;
            cmsSampleExplorerButton1.SelectedFontColor = ColorFontButtonSettings.SelectedFontColor;

            SetColorRadio("NonSelectedFontColor", ColorFontButtonSettings.NonSelectedFontColor);
            cmsCustomColorPreviewNonSelectedFont.BackColor = ColorFontButtonSettings.NonSelectedFontColor;
            cmsSampleExplorerButton1.NonSelectedFontColor = ColorFontButtonSettings.NonSelectedFontColor;

            SetColorRadio("SHCLR1", ColorFontButtonSettings.ColorSelectedHighlight1);
            cmsCustomColorPreviewSH1.BackColor = ColorFontButtonSettings.ColorSelectedHighlight1;
            cmsSampleExplorerButton1.ColorSelectedHighlight1 = ColorFontButtonSettings.ColorSelectedHighlight1;

            SetColorRadio("SHCLR2", ColorFontButtonSettings.ColorSelectedHighlight2);
            cmsCustomColorPreviewSH2.BackColor = ColorFontButtonSettings.ColorSelectedHighlight2;
            cmsSampleExplorerButton1.ColorSelectedHighlight2 = ColorFontButtonSettings.ColorSelectedHighlight2;

            SetColorRadio("MFHCLR1", ColorFontButtonSettings.ColorMouseFocusHighlight1);
            cmsCustomColorPreviewMFH1.BackColor = ColorFontButtonSettings.ColorMouseFocusHighlight1;
            cmsSampleExplorerButton1.ColorMouseFocusHighlight1 = ColorFontButtonSettings.ColorMouseFocusHighlight1;

            SetColorRadio("MFHCLR2", ColorFontButtonSettings.ColorMouseFocusHighlight2);
            cmsCustomColorPreviewMFH2.BackColor = ColorFontButtonSettings.ColorMouseFocusHighlight2;
            cmsSampleExplorerButton1.ColorMouseFocusHighlight2 = ColorFontButtonSettings.ColorMouseFocusHighlight2;

            SetColorRadio("MFSHCLR1", ColorFontButtonSettings.ColorMouseFocusSelectedHighlight1);
            cmsCustomColorPreviewMFSH1.BackColor = ColorFontButtonSettings.ColorMouseFocusSelectedHighlight1;
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight1 = ColorFontButtonSettings.ColorMouseFocusSelectedHighlight1;

            SetColorRadio("MFSHCLR2", ColorFontButtonSettings.ColorMouseFocusSelectedHighlight2);
            cmsCustomColorPreviewMFSH2.BackColor = ColorFontButtonSettings.ColorMouseFocusSelectedHighlight2;
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight2 = ColorFontButtonSettings.ColorMouseFocusSelectedHighlight2;

            cmsSampleExplorerButton1.CaptionFont = ColorFontButtonSettings.Font;

            // set individual check boxes...
            chkAppearFlat.Checked = ColorFontButtonSettings.AppearFlat;
            cmsSampleExplorerButton1.AppearFlat = ColorFontButtonSettings.AppearFlat;

            chkApplyColorSettingsToSystem.Checked = ColorFontButtonSettings.ApplyColorSettingsToSystem;
        }

        /// <summary>
        /// Select whatever modules are required in the listbox
        /// </summary>
        /// <param name="modules">The modules.</param>
        private void SelectModules(
            Collection<ModuleId> modules)
        {
            // there she is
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
        /// Sets the properties of whatever button with values from
        /// the form
        /// </summary>
        private void SetButtonFromForm()
        {
            button.Caption = txtButtonCaption.Text;
            button.ImagePath = txtImagePath.Text;

            // new property added so we can control what get's displayed when the user clicks on
            // the map
            if (rdoClickOnDisplayReportArea.Checked)
                button.ClickAction = 1;
            else
                button.ClickAction = 0;

            if (rdoLocalOrNetworkedDrive.Checked)
                button.ImageLocation = MapFileManagement.LocalOrNetworkedDrive;
            else
                button.ImageLocation = MapFileManagement.SqlServer;

            button.ImageBytes = _ii;

            button.VisibleModules.Clear();
            button.VisibilityBatch = BatchType.NotSpecified;
            button.VisibilityExpression = string.Empty;
            button.VisibilityLogic = VisibilityLogic.IgnoreVisibilitySettings;

            if (rdoNoVisibilitySetting.Checked)
                button.VisibilityLimiter = VisibilityLimiter.None;
            else if (rdoVisibilityByBatch.Checked)
            {
                button.VisibilityLimiter = VisibilityLimiter.Batch;
                button.VisibilityBatch = (BatchType)Enum.Parse(typeof(BatchType), cboVisibilityBatch.Text);
            }
            else if (rdoVisibilityByExpression.Checked)
            {
                button.VisibilityLimiter = VisibilityLimiter.Expression;
                button.VisibilityExpression = txtExpression.Text;
            }
            else if (rdoVisibilityModuleLevel.Checked)
            {
                button.VisibilityLimiter = VisibilityLimiter.Module;
                // update the button visible module collection with items the user selected
                button.VisibleModules.Clear();

                // walk through the collection of items checked and set
                foreach (object itemChecked in checkedListModules.CheckedItems)
                {
                    string moduleName = itemChecked.ToString();
                    string codename = CmsSharedMethods.ConvertModuleToCode(moduleName);
                    button.VisibleModules.Add((ModuleId)Enum.Parse(typeof(ModuleId), codename));
                }
            }

            // save the color values
            SetColorFontObject();
        }

        /// <summary>
        /// Set's the color font settings object if user says they want to use these colors
        /// for other buttons on the form.
        /// </summary>
        private void SetColorFontObject()
        {
            ColorFontButtonSettings.AppearFlat = chkAppearFlat.Checked;
            ColorFontButtonSettings.ApplyColorSettingsToSystem = chkApplyColorSettingsToSystem.Checked;

            //pane.CaptionFont = cmsTBSample.Font;
            ColorFontButtonSettings.Color1 = !rdoCLR1Custom.Checked ?
                                                Color.FromName(cmsColorPicker1.SelectedText) :
                                                cmsCustomColorPreviewCLR1.BackColor;

            ColorFontButtonSettings.Color2 = !rdoCLR2Custom.Checked ?
                                                Color.FromName(cmsColorPicker2.SelectedText) :
                                                cmsCustomColorPreviewCLR2.BackColor;

            ColorFontButtonSettings.SelectedFontColor = !rdoSelectedFontCustom.Checked ?
                                                            Color.FromName(cmsSelectedFontColorPicker.SelectedText) :
                                                            cmsCustomColorPreviewSelectedFont.BackColor;

            ColorFontButtonSettings.NonSelectedFontColor = !rdoNonSelectedFontCustom.Checked ?
                                                            Color.FromName(cmsNonSelectedFontColorPicker.SelectedText) :
                                                            cmsCustomColorPreviewNonSelectedFont.BackColor;

            #region Highlight Values =============================================

            ColorFontButtonSettings.ColorSelectedHighlight1 = !rdoSH1Custom.Checked ?
                                                                Color.FromName(cmsSHCLR1Picker.SelectedText) :
                                                                cmsCustomColorPreviewSH1.BackColor;

            ColorFontButtonSettings.ColorSelectedHighlight2 = !rdoSH2Custom.Checked ?
                                                                Color.FromName(cmsSHCLR2Picker.SelectedText) :
                                                                cmsCustomColorPreviewSH2.BackColor;

            ColorFontButtonSettings.ColorMouseFocusHighlight1 = !rdoMFH1Custom.Checked ?
                                                                    Color.FromName(cmsMFHCLR1Picker.SelectedText) :
                                                                    cmsCustomColorPreviewMFH1.BackColor;

            ColorFontButtonSettings.ColorMouseFocusHighlight2 = !rdoMFH2Custom.Checked ?
                                                                    Color.FromName(cmsMFHCLR2Picker.SelectedText) :
                                                                    cmsCustomColorPreviewMFH2.BackColor;

            ColorFontButtonSettings.ColorMouseFocusSelectedHighlight1 = !rdoMFSH1Custom.Checked ?
                                                                            Color.FromName(cmsMFSHCLR1Picker.SelectedText) :
                                                                            cmsCustomColorPreviewMFSH1.BackColor;

            ColorFontButtonSettings.ColorMouseFocusSelectedHighlight2 = !rdoMFSH2Custom.Checked ?
                                                                            Color.FromName(cmsMFSHCLR2Picker.SelectedText) :
                                                                            cmsCustomColorPreviewMFSH2.BackColor;

            #endregion

            ColorFontButtonSettings.Font = cmsSampleExplorerButton1.CaptionFont;
        }

        /// <summary>
        /// Handles settings for individual sections on the visibility tab
        /// </summary>
        /// <remarks>
        /// Technically an event handler for the radio buttons on the visibility tab,
        /// but to keep it next to the supporting functions it is here.
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SetVisibilityOptions(
            object sender,
            EventArgs e)
        {
            if (rdoNoVisibilitySetting.Checked)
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
        /// Shows the popup Image picker to allow user to select a file from the harddrive
        /// </summary>
        /// <param name="path"></param>
        private void ShowPopupImagePicker(
            string path)
        {
            popupSqlPicker.FileName = path;
            popupSqlPicker.LoadData();
            popupSqlPicker.RequiredSize = new Size(16, 16);

            popupImagePicker.Show(txtImagePath);
            popupSqlPicker.FindFileString(txtImagePath.Text, 0);
        }

        /// <summary>
        /// Select an Image file from the harddrive
        /// </summary>
        /// <returns></returns>
        private void SelectImageFileFromHardDrive(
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

                if (oldFileName != fileName)
                {
                    txtImagePath.Text = fileName;
                    cmsSampleExplorerButton1.ImagePath = fileName;

                    FileInfo fi = new FileInfo(fileName);
                    if (fi.Exists)
                    {
                        _ii = _ii ?? new ImageInfo();

                        _ii.FileName = fileName;
                        _ii.Bytes.Clear();

                        fs = File.OpenRead(fileName);                               // filestream we are going to load
                        byte[] data = new byte[fs.Length];                          // byte array declared of proper size.
                        CmsSharedMethods.ReadWholeArray(fs, data);                  // get the byte array to populate to the _ii object
                        if (data.Length > 0)
                            _ii.Bytes.AddRange(data);

                        SetPreviewImages();
                    }
                }
            }
            finally
            {
                fs?.Close();
            }
        }

        /// <summary>
        /// Close the form and cleans up references for CmsPopup window
        /// </summary>
        private void CloseForm() =>
            ((CmsPopup)Parent).Close();

        #region Color Management =================================================

        /// <summary>
        /// Sets the color1.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetColor1(
            object sender,
            EventArgs e) =>
            SetColorGeneric("Color1");

        /// <summary>
        /// Sets the color2.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetColor2(
            object sender,
            EventArgs e) =>
            SetColorGeneric("Color2");

        /// <summary>
        /// Sets the color of the selected font.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetSelectedFontColor(
            object sender,
            EventArgs e) =>
            SetColorGeneric("SelectedFontColor");

        /// <summary>
        /// Sets the color of the non selected font.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetNonSelectedFontColor(
            object sender,
            EventArgs e) =>
            SetColorGeneric("NonSelectedFontColor");

        /// <summary>
        /// Sets the SHCL r1.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetSHCLR1(
            object sender,
            EventArgs e) =>
            SetColorGeneric("SHCLR1");

        /// <summary>
        /// Sets the SHCL r2.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetSHCLR2(
            object sender,
            EventArgs e) =>
            SetColorGeneric("SHCLR2");

        /// <summary>
        /// Sets the MFHCL r1.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetMFHCLR1(
            object sender,
            EventArgs e) =>
            SetColorGeneric("MFHCLR1");

        /// <summary>
        /// Sets the MFHCL r2.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetMFHCLR2(
            object sender,
            EventArgs e) =>
            SetColorGeneric("MFHCLR2");

        /// <summary>
        /// Sets the MFSHCL r1.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetMFSHCLR1(
            object sender,
            EventArgs e) =>
            SetColorGeneric("MFSHCLR1");

        /// <summary>
        /// Sets the MFSHCL r2.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SetMFSHCLR2(
            object sender,
            EventArgs e) =>
            SetColorGeneric("MFSHCLR2");

        #region Primary Colors (Background and Font) =============================

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsColorPicker1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsColorPicker1_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.Color1 = Color.FromName(cmsColorPicker1.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewCLR1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewCLR1_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.Color1 = cmsCustomColorPreviewCLR1.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsColorPicker2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsColorPicker2_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.Color2 = Color.FromName(cmsColorPicker2.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewCLR2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewCLR2_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.Color2 = cmsCustomColorPreviewCLR2.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsSelectedFontColorPicker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsSelectedFontColorPicker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.SelectedFontColor = Color.FromName(cmsSelectedFontColorPicker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewSelectedFont control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewSelectedFont_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.SelectedFontColor = cmsCustomColorPreviewSelectedFont.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsNonSelectedFontColorPicker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsNonSelectedFontColorPicker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.NonSelectedFontColor = Color.FromName(cmsNonSelectedFontColorPicker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewNonSelectedFont control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewNonSelectedFont_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.NonSelectedFontColor = cmsCustomColorPreviewNonSelectedFont.BackColor;

        #endregion

        #region Selected Highlight Values ========================================

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsSHCLR1Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsSHCLR1Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorSelectedHighlight1 = Color.FromName(cmsSHCLR1Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewSH1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewSH1_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorSelectedHighlight1 = cmsCustomColorPreviewSH1.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsSHCLR2Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void cmsSHCLR2Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorSelectedHighlight2 = Color.FromName(cmsSHCLR2Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewSH2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewSH2_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorSelectedHighlight2 = cmsCustomColorPreviewSH2.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsMFHCLR1Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsMFHCLR1Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusHighlight1 = Color.FromName(cmsMFHCLR1Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewMFH1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewMFH1_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusHighlight1 = cmsCustomColorPreviewMFSH1.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsMFHCLR2Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void cmsMFHCLR2Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusHighlight2 = Color.FromName(cmsMFHCLR2Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewMFH2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewMFH2_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusHighlight2 = cmsCustomColorPreviewMFSH2.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsMFSHCLR1Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsMFSHCLR1Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight1 = Color.FromName(cmsMFSHCLR1Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewMFSH1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewMFSH1_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight1 = cmsCustomColorPreviewMFSH1.BackColor;

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmsMFSHCLR2Picker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsMFSHCLR2Picker_SelectedIndexChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight2 = Color.FromName(cmsMFSHCLR2Picker.Text);

        /// <summary>
        /// Handles the ColorChanged event of the cmsCustomColorPreviewMFSH2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void cmsCustomColorPreviewMFSH2_ColorChanged(
            object sender,
            EventArgs e) =>
            cmsSampleExplorerButton1.ColorMouseFocusSelectedHighlight2 = cmsCustomColorPreviewMFSH2.BackColor;

        /// <summary>
        /// Handles the CheckedChanged event of the chkAppearFlat control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void chkAppearFlat_CheckedChanged(
            object sender,
            EventArgs e)
        {
            cmsSampleExplorerButton1.AppearFlat = chkAppearFlat.Checked;

            bool enabled = (!chkAppearFlat.Checked);

            // four controls for each value that we will be turning off
            cmsColorPicker2.Enabled = enabled;
            lblColor2.Enabled = enabled;
            grpCLR2.Enabled = enabled;
            cmsCustomColorPreviewCLR2.Enabled = enabled;

            cmsSHCLR2Picker.Enabled = enabled;
            lblSH2.Enabled = enabled;
            grpSHCLR2.Enabled = enabled;
            cmsCustomColorPreviewSH2.Enabled = enabled;

            cmsMFHCLR2Picker.Enabled = enabled;
            lblMFH2.Enabled = enabled;
            grpMFHCLR2.Enabled = enabled;
            cmsCustomColorPreviewMFH2.Enabled = enabled;

            cmsMFSHCLR2Picker.Enabled = enabled;
            lblMFSH2.Enabled = enabled;
            grpMFSHCLR2.Enabled = enabled;
            cmsCustomColorPreviewMFSH2.Enabled = enabled;
        }

        #endregion

        /// <summary>
        /// Set color controls generically.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <remarks>
        /// A little lengthy on setting the control, but it beats duplicating
        /// the code multiple times on each routine above.
        /// </remarks>
        private void SetColorGeneric(
            string value)
        {
            // default the function to color1 value
            Control rdoWeb = rdoCLR1Web;
            Control rdoSystem = rdoCLR1System;
            Control rdoAll = rdoCLR1All;
            Control rdoCustom = rdoCLR1Custom;
            Control cmsColorPicker = cmsColorPicker1;
            Control cmsCustomColorPreview = cmsCustomColorPreviewCLR1;

            #region What Control? ================================================

            switch (value)
            {
                case "Color2":
                    rdoWeb = rdoCLR2Web;
                    rdoSystem = rdoCLR2System;
                    rdoAll = rdoCLR2All;
                    rdoCustom = rdoCLR2Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewCLR2;
                    cmsColorPicker = cmsColorPicker2;
                    break;
                case "SelectedFontColor":
                    rdoWeb = rdoSelectedFontCLRWeb;
                    rdoSystem = rdoSelectedFontCLRSystem;
                    rdoAll = rdoSelectedFontCLRAll;
                    rdoCustom = rdoSelectedFontCustom;
                    cmsCustomColorPreview = cmsCustomColorPreviewSelectedFont;
                    cmsColorPicker = cmsSelectedFontColorPicker;
                    break;
                case "NonSelectedFontColor":
                    rdoWeb = rdoNonSelectedFontCLRWeb;
                    rdoSystem = rdoNonSelectedFontCLRSystem;
                    rdoAll = rdoNonSelectedFontCLRAll;
                    rdoCustom = rdoNonSelectedFontCustom;
                    cmsCustomColorPreview = cmsCustomColorPreviewNonSelectedFont;
                    cmsColorPicker = cmsNonSelectedFontColorPicker;
                    break;
                case "SHCLR1":
                    rdoWeb = rdoSH1Web;
                    rdoSystem = rdoSH1System;
                    rdoAll = rdoSH1All;
                    rdoCustom = rdoSH1Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewSH1;
                    cmsColorPicker = cmsSHCLR1Picker;
                    break;
                case "SHCLR2":
                    rdoWeb = rdoSH2Web;
                    rdoSystem = rdoSH2System;
                    rdoAll = rdoSH2All;
                    rdoCustom = rdoSH2Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewSH2;
                    cmsColorPicker = cmsSHCLR2Picker;
                    break;
                case "MFHCLR1":
                    rdoWeb = rdoMFH1Web;
                    rdoSystem = rdoMFH1System;
                    rdoAll = rdoMFH1All;
                    rdoCustom = rdoMFH1Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFH1;
                    cmsColorPicker = cmsMFHCLR1Picker;
                    break;
                case "MFHCLR2":
                    rdoWeb = rdoMFH2Web;
                    rdoSystem = rdoMFH2System;
                    rdoAll = rdoMFH2All;
                    rdoCustom = rdoMFH2Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFH2;
                    cmsColorPicker = cmsMFHCLR2Picker;
                    break;
                case "MFSHCLR1":
                    rdoWeb = rdoMFSH1Web;
                    rdoSystem = rdoMFSH1System;
                    rdoAll = rdoMFSH1All;
                    rdoCustom = rdoMFSH1Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFSH1;
                    cmsColorPicker = cmsMFSHCLR1Picker;
                    break;
                case "MFSHCLR2":
                    rdoWeb = rdoMFSH2Web;
                    rdoSystem = rdoMFSH2System;
                    rdoAll = rdoMFSH2All;
                    rdoCustom = rdoMFSH2Custom;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFSH2;
                    cmsColorPicker = cmsMFSHCLR2Picker;
                    break;
            }

            #endregion

            // special handling for displaying the property control here
            if (((RadioButton)rdoCustom).Checked)
            {
                cmsCustomColorPreview.Visible = true;
                cmsColorPicker.Visible = false;
            }
            else
            {
                cmsCustomColorPreview.Visible = false;
                cmsColorPicker.Visible = true;

                KnownColorFilter filter = KnownColorFilter.All;

                // cast the desired control only once to avoid multiple castings below
                CmsColorPicker colorPicker = cmsColorPicker as CmsColorPicker;

                string selectedText = colorPicker.SelectedText;

                if (((RadioButton)rdoWeb).Checked)
                    filter = KnownColorFilter.Web;
                else if (((RadioButton)rdoSystem).Checked)
                    filter = KnownColorFilter.System;
                else if (((RadioButton)rdoAll).Checked)
                    filter = KnownColorFilter.All;

                colorPicker.Items = new KnownColorCollection(filter);

                // get the indexed position of the current color in the set the
                // user is changing to
                int indexedPosition = ColorInCombo(filter, selectedText);
                if (indexedPosition >= 0)
                    colorPicker.SelectedIndex = indexedPosition;
                else
                    colorPicker.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Is a certain color in whatever list we are processing
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        private static int ColorInCombo(
            KnownColorFilter filter,
            string value)
        {
            KnownColorCollection kcc = new KnownColorCollection(filter);
            return (kcc.IndexOf(value));
        }

        /// <summary>
        /// Selects the appropriate radio button based on the color and the
        /// group the user passes to the function.
        /// </summary>
        /// <param name="colorGroup">The color group.</param>
        /// <param name="colorValue">The color value.</param>
        private void SetColorRadio(
            string colorGroup,
            Color colorValue)
        {
            KnownColorFilter knownColor = KnownColorFilter.Custom;

            // default the function to color1 value
            Control rdoWeb = rdoCLR1Web;
            Control rdoSystem = rdoCLR1System;
            Control rdoAll = rdoCLR1All;
            Control rdoCustom = rdoCLR1Custom;
            Control cmsColorPicker = cmsColorPicker1;
            Control cmsCustomColorPreview = cmsCustomColorPreviewCLR1;

            #region What Control? ================================================

            switch (colorGroup)
            {
                case "Color2":
                    rdoWeb = rdoCLR2Web;
                    rdoSystem = rdoCLR2System;
                    rdoAll = rdoCLR2All;
                    rdoCustom = rdoCLR2Custom;
                    cmsColorPicker = cmsColorPicker2;
                    cmsCustomColorPreview = cmsCustomColorPreviewCLR2;
                    break;
                case "SelectedFontColor":
                    rdoWeb = rdoSelectedFontCLRWeb;
                    rdoSystem = rdoSelectedFontCLRSystem;
                    rdoAll = rdoSelectedFontCLRAll;
                    rdoCustom = rdoSelectedFontCustom;
                    cmsColorPicker = cmsSelectedFontColorPicker;
                    cmsCustomColorPreview = cmsCustomColorPreviewSelectedFont;
                    break;
                case "NonSelectedFontColor":
                    rdoWeb = rdoNonSelectedFontCLRWeb;
                    rdoSystem = rdoNonSelectedFontCLRSystem;
                    rdoAll = rdoNonSelectedFontCLRAll;
                    rdoCustom = rdoNonSelectedFontCustom;
                    cmsCustomColorPreview = cmsCustomColorPreviewNonSelectedFont;
                    cmsColorPicker = cmsNonSelectedFontColorPicker;
                    break;
                case "SHCLR1":
                    rdoWeb = rdoSH1Web;
                    rdoSystem = rdoSH1System;
                    rdoAll = rdoSH1All;
                    rdoCustom = rdoSH1Custom;
                    cmsColorPicker = cmsSHCLR1Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewSH1;
                    break;
                case "SHCLR2":
                    rdoWeb = rdoSH2Web;
                    rdoSystem = rdoSH2System;
                    rdoAll = rdoSH2All;
                    rdoCustom = rdoSH2Custom;
                    cmsColorPicker = cmsSHCLR2Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewSH2;
                    break;
                case "MFHCLR1":
                    rdoWeb = rdoMFH1Web;
                    rdoSystem = rdoMFH1System;
                    rdoAll = rdoMFH1All;
                    rdoCustom = rdoMFH1Custom;
                    cmsColorPicker = cmsMFHCLR1Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFH1;
                    break;
                case "MFHCLR2":
                    rdoWeb = rdoMFH2Web;
                    rdoSystem = rdoMFH2System;
                    rdoAll = rdoMFH2All;
                    rdoCustom = rdoMFH2Custom;
                    cmsColorPicker = cmsMFHCLR2Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFH2;
                    break;
                case "MFSHCLR1":
                    rdoWeb = rdoMFSH1Web;
                    rdoSystem = rdoMFSH1System;
                    rdoAll = rdoMFSH1All;
                    rdoCustom = rdoMFSH1Custom;
                    cmsColorPicker = cmsMFSHCLR1Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFSH1;
                    break;
                case "MFSHCLR2":
                    rdoWeb = rdoMFSH2Web;
                    rdoSystem = rdoMFSH2System;
                    rdoAll = rdoMFSH2All;
                    rdoCustom = rdoMFSH2Custom;
                    cmsColorPicker = cmsMFSHCLR2Picker;
                    cmsCustomColorPreview = cmsCustomColorPreviewMFSH2;
                    break;
            }

            #endregion

            // determine which combo box group we are dealing with
            string colorValueToString = colorValue.ToString();
            if (ColorInCombo(KnownColorFilter.Web, colorValueToString) != -1)
                knownColor = KnownColorFilter.Web;
            else if (ColorInCombo(KnownColorFilter.System, colorValueToString) != -1)
                knownColor = KnownColorFilter.System;
            else if (ColorInCombo(KnownColorFilter.All, colorValueToString) != -1)
                knownColor = KnownColorFilter.All;

            // finally make the selection
            switch (knownColor)
            {
                case KnownColorFilter.Web:
                    ((RadioButton)rdoWeb).Checked = true;
                    break;
                case KnownColorFilter.System:
                    ((RadioButton)rdoSystem).Checked = true;
                    break;
                case KnownColorFilter.All:
                    ((RadioButton)rdoAll).Checked = true;
                    break;
                default:
                    ((RadioButton)rdoCustom).Checked = true;
                    break;
            }

            if (knownColor != KnownColorFilter.Custom)
            {
                // set the selected value to match what was passed
                ((CmsColorPicker)cmsColorPicker).SelectedText =
                    KnownColorCollection.ColorToString(colorValue);
                cmsColorPicker.Visible = true;
                cmsCustomColorPreview.Visible = false;
            }
            else
            {
                ((CmsCustomColorPreview)cmsCustomColorPreview).BackColor = colorValue;
                cmsColorPicker.Visible = false;
                cmsCustomColorPreview.Visible = true;
            }
        }

        #endregion

        #endregion

        #region Private Internal Data ============================================

        private CmsExplorerBarXmlButton button;
        private Assembly a;                                                         // used for icon management
        private PopupSqlPicker popupSqlPicker;
        private CmsPopup popupImagePicker;

        // shared variable required for internal image manipulation
        private ImageInfo _ii;

        #endregion
    }
}

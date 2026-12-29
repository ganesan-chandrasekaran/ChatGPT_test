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

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.Attributes;
using CMCommon.BaseForms;
using CMCommon.Enumerators;
using CMCommon.Lookup.LookupDictionary;
using CMCommon.Utilities;

namespace CMCommon.Lookup
{
    /// <summary>
    /// Lookup form that is opened from an autofill control
    /// </summary>
    public partial class LookupForm
        : CMBaseForm
    {
        #region Constructor ======================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="LookupForm" /> class.
        /// </summary>
        public LookupForm()
            : base(false, false)
        {
            InitializeComponent();
            AddViewFormClass = null;
            DirectData = null;

            cmGridLookup.SelectMe += new EventHandler<EventArgs>(cmGridLookup_DoubleClick);
            RegisterHelpListener(this);
        }

        #endregion

        #region Form Initialization ==============================================

        //AR 09/09/2025 Bug 65702 - Moved the code from Load Event. Before Form_Load event, validating the Lookup limit.
        //  Form load event sets defaults and loads data into grid
        /// <summary>
        /// Handles the Load event of the LookupForm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void LookupForm_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Function to validate the Lookup limit
        /// </summary>
        public bool ValidateLookup()
        {
            InitializeForm();
            ButtonClickedAdd = false;
            ButtonClickedView = false;

            // PBI 1506 BK 5/2/13 grid needs to get focus when lookup is opened
            if (cmGridLookup.ShowLookup() == 0)
            {
                btnView.Enabled = false;
                return false;
            }
            if (cmGridLookup.Visible == true)
                cmGridLookup.Focus();
            return true;
        }

        // Setup form, including title, description, icon, and enabling add/view buttons
        private void InitializeForm()
        {
            formInfo = LookupFormInfo.GetLookupInfo(LookupID);
            cmGridLookup.FormInfo = formInfo;

            if (formInfo != null)
            {
                String title = formInfo.CaptionID.ResString();
                // begbert 06-09-2014 PBI 85 : Added the ability to override the lookup's title set in the dictionary
                if (!string.IsNullOrEmpty(LookupTitleOverride))
                    title = LookupTitleOverride.ResString();
                if (si.CompanySettings.IsFund && !string.IsNullOrEmpty(LookupTitleFund))
                    title = LookupTitleFund.ResString();

                if (formInfo.Module.Has<CodeAttribute>())
                {
                    // PBI 85 BK 6/13/14 update the module abbreviation and icon is the lookups for UDFs and other lookups that are used across modules
                    var currentModule = formInfo.Module;
                    if (LookupModule != CMCommon.Enumerators.Module.None && LookupModule != formInfo.Module)
                        formInfo.Module = LookupModule;
                    if (!title.Contains("{0}")) title = "{0} " + title;
                    string moduleCode = formInfo.Module.Code();
                    if (formInfo.Module == CMCommon.Enumerators.Module.Sales)
                        moduleCode = "IDS_SALES".ResString();
                    title = String.Format(title, moduleCode);
                    Icon = formInfo.Module.Icon();
                    // reset module in order to make correct server call
                    formInfo.Module = currentModule;
                }
                Text = title;
                lblDescription.Text = (formInfo.HeaderID == null ? "IDS_DEFAULTLOOKUPHEADER" : formInfo.HeaderID).ResString();

                // TODO: FIX THIS AFTER SECURITY IS ADDED FOR JC - needed to change to open forms from lookup
                btnView.Enabled = EnableView; // && _formInfo.ViewSecurity;
                btnAdd.Enabled = EnableAdd;  // && _formInfo.AddSecurity;
            }
        }

        #endregion

        #region Event Management =================================================

        /// <summary>
        /// Handles the DoubleClick event of the cmGridLookup control
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void cmGridLookup_DoubleClick(object sender, EventArgs e)
        {
            SelectMe(this, e);
            Close();
        }

        /// <summary>
        /// Handles the click event of the Select button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectMe(this, e);
            Close();
        }

        /// <summary>
        /// Handles the click event of the Add button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            ButtonClickedAdd = true;
            ButtonClickedView = false;
            OpenForm_AddView(CodeFormState.Add);
        }

        /// <summary>
        /// Handles the click event of the View button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void btnView_Click(object sender, EventArgs e)
        {
            ButtonClickedView = true;
            ButtonClickedAdd = false;
            OpenForm_AddView(CodeFormState.View);
        }

        /// <summary>
        /// Handles the click event of the Cancel button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void btnCancel_Click(object sender, EventArgs e) =>
            Close();

        /// <summary>
        /// Handles the click event of the Help button
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void btnHelp_Click(object sender, EventArgs e) =>
            ShowHelp();

        /// <summary>
        /// Event helper to get the selected value
        /// </summary>
        public event EventHandler<EventArgs> SelectMe;

        /// <summary>
        /// Show the help if F1 key is pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        private void LookupForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
                ShowHelp();
        }

        #endregion

        #region Add / View Button Implementation =================================

        // PBI 1947 BK 7/26/13 open code form when add or view buttons are clicked
        /// <summary>
        /// Opens the form add view.
        /// </summary>
        /// <param name="mode">The mode.</param>
        private void OpenForm_AddView(CodeFormState mode)
        {
            if (string.IsNullOrEmpty(AddViewFormClass))
            {
                CMDebug.Fail($"Add/View buttons are enabled but AddViewFormClass property is not defined for {LookupID} Lookup in the autofill control.");
                return;
            }

            ILookupCodeForm codeform = null;
            try
            {
                string strAssembly = AddViewFormClass.Substring(0, AddViewFormClass.IndexOf('.'));
                //RCG - 10/12/2017 - PBI 42427 - Rename DLL and EXE files for 64-bit Denali - AddViewFormClass property is formatted as DLL[Assembly].Filename.
                //Since we changed Assembly name on several projects for this PBI but not their Namespace, need to change Assembly name to new name before loading it.
                switch (strAssembly)
                {
                    case "CMJC32Forms":
                        strAssembly = "CMSJCForms";
                        break;
                    case "CMPR32Forms":
                        strAssembly = "CMSPRForms";
                        break;
                }
                Assembly assembly = Assembly.Load(strAssembly);
                Type type = assembly.GetType(AddViewFormClass);

                // PBI 66133 Implement Add/View buttons on UDF lookup
                //if (AddViewFormClass == "UDFCodeForm")

                codeform = (ILookupCodeForm)Activator.CreateInstance(type);

                // run from base forms class
                codeform.RunInAEVMode(mode, SelectedRecord, this, null);
            }
            catch (Exception ex)
            {
                CMDebug.Assert(false, $"AddViewFormClass property: {AddViewFormClass} is invalid for Lookup ID {LookupID}. (Format required: DLL.Filename)");
                Errors.LogException(ex);
            }
        }

        /// <summary>
        /// Reload of the data from the server into the grid.
        /// </summary>
        /// <remarks>
        /// begbert 10-10-2013 Bug 8684 : Added this
        /// </remarks>
        public void Reload()
        {
            cmGridLookup.DoServerCall();
            // PBI 16580, 17551 this moves focus but there are too many server calls, and this is pretty terrible code
            //SendKeys.Send(((char)Keys.Tab).ToString());
        }

        #endregion

        #region Public Properties ================================================

        /// <summary>
        /// Lookup ID that was generated from dictionary
        /// </summary>
        public string LookupID
        {
            get => cmGridLookup.LookupID;
            set => cmGridLookup.LookupID = value;
        }

        /// <summary>
        /// Lookup Title ID when the Title ID in the dictionary isn't sufficient
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this; used by UDF code forms
        /// </remarks>
        public string LookupTitleOverride { get; set; }

        /// <summary>
        /// Module ID to display on the lookup form and the lookup's icon
        /// </summary>
        public CMCommon.Enumerators.Module LookupModule { get; set; }

        /// <summary>
        /// Lookup Title ID when a different title is needed for fund
        /// </summary>
        public string LookupTitleFund { get; set; }

        /// <summary>
        /// Filter ID as appears in dictionary
        /// </summary>
        public string LookupFilterID
        {
            get => cmGridLookup.LookupFilterID;
            set => cmGridLookup.LookupFilterID = value;
        }

        /// <summary>
        /// Database field used to retrieve SelectedValue from lookup
        /// </summary>
        public string KeyField
        {
            get => cmGridLookup.KeyField;
            set => cmGridLookup.KeyField = value;
        }

        /// <summary>
        /// Sets selected value from the maintenance form
        /// PBI 1947 BK 7/25/13 implemented opening maintenance form from lookup Add/View buttons
        /// </summary>
        public string SelectedValueAddView
        {
            set => cmGridLookup.SelectedValueAddView = value;
        }

        /// <summary>
        /// Get value returned to autofill control
        /// Set value from autofill to select row in lookup
        /// </summary>
        public string SelectedValue
        {
            get => cmGridLookup.SelectedValue;
            set => cmGridLookup.SelectedValue = value;
        }

        /// <summary>
        /// Get record returned to autofill control
        /// </summary>
        public XElement SelectedRecord => cmGridLookup.SelectedRecord;

        /// <summary>
        /// Fill lookup will with data passed in instead of from a database table
        /// </summary>
        public XElement DirectData
        {
            get => cmGridLookup.DirectData;
            set => cmGridLookup.DirectData = value;
        }

        /// <summary>
        /// Primary key needed to retrieve records for lookup
        /// </summary>
        public IEnumerable<XElement> LookupKeyInfo
        {
            get => cmGridLookup.LookupKeyInfo;
            set => cmGridLookup.LookupKeyInfo = value;
        }

        /// <summary>
        /// Additional information needed by form that's opened from the lookup, use this instead of LookupKeyInfo, PBI 16580
        /// </summary>
        public IEnumerable<XElement> AdditionalInfo { get; set; }

        /// <summary>
        /// Class name of maintenance form that will be opened when Add or View buttons are clicked
        /// </summary>
        public string AddViewFormClass { get; set; }

        /// <summary>
        /// Add button was clicked - Inform autofill that record was not selected so calling form won't be notified
        /// </summary>
        public bool ButtonClickedAdd { get; set; }

        /// <summary>
        /// View button was clicked - Inform autofill that record was not selected so calling form won't be notified
        /// </summary>
        public bool ButtonClickedView { get; set; }

        /// <summary>
        /// Enable/disable the view button
        /// </summary>
        public bool EnableView { get; set; }

        /// <summary>
        /// Enable/disable the Add button
        /// </summary>
        public bool EnableAdd { get; set; }

        #endregion

        #region Private Data =====================================================

        private LookupFormInfo formInfo;

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Recursively register a key listener to all the controls in the control tree.
        /// </summary>
        /// <param name="c"></param>
        private void RegisterHelpListener(Control c)
        {
            c.KeyUp += LookupForm_KeyUp;
            foreach (Control sc in c.Controls)
            {
                RegisterHelpListener(sc);
            }
        }

        #endregion
    }
}

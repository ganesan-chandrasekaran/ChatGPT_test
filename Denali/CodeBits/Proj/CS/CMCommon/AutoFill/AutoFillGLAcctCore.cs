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
 ******************************************************************************
 * PBI 6405 BK 8/7/13 removed ExtraFetchActions that was unnecessary and caused problems opening a form from the Add/View buttons
        The lookup already has all the functionality it needs, anything else just breaks things and temps programmers to gum up the code.
        Instead set FetchRecord = true and register AutoFill.LookupSelected to add an event to your code and get the record selected.
 ******************************************************************************/

// Ignore Spelling: lki keyinfo ret drs ctl

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.CMEventArgs;
using CMCommon.Enumerators;
using CMCommon.Lookup;
using CMCommon.Lookup.EventArguments;
using CMCommon.Lookup.LookupDictionary;
using CMCommon.Utilities;
using Telerik.WinControls.UI;

namespace CMCommon.AutoFill
{
    /// <summary>
    /// This class handles the autofill/lookup activities for a control - DO NOT ACCESS DIRECTLY
    /// </summary>
    /// <remarks>
    /// This class has all of the code needed for the
    /// <see cref="AutoFillCore" /> .  It says it is for the GL Account
    /// Control because it has properties turned off in it which do not
    /// need to show when you look at the properties in the property Window
    /// at design time.  The <see cref="AutoFillCore" /> class is used to
    /// expose the properties needed for normal lookup and autofill needs
    /// in the other control.
    ///
    /// If you want properties to show here, but not in the
    /// <see cref="AutoFillCore" /> class then you will need to set the
    /// Browsable attribute to true in this class and false in the
    /// <see cref="AutoFillCore" /> class.
    /// </remarks>
    public class AutoFillGLAcctCore : IDisposable
    {
        #region Constructor ======================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoFillGLAcctCore" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor was added to make it so a programmer could
        /// not initialize the Autofill Core from outside of the DLL.  When
        /// a constructor without parameters is not put on the class, the
        /// compiler adds a public one automatically.
        /// </remarks>
        public AutoFillGLAcctCore()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoFillGLAcctCore" /> class.
        /// </summary>
        /// <param name="parent">The form/control to act as a parent for the lookup form.</param>
        public AutoFillGLAcctCore(
            Control parent)
        {
            ctlAutofill = parent;

            _autofillKeyField = "";
            _autofillName = "";
            EnableAddButton = false;
            EnableViewButton = false;
            FetchRecord = false;
            AddViewFormClass = "";
            KeyFieldOnForm = false;
            LabelCaption = null;
            LabelColumnHeader = null;
            LabelDescription = null;
            LabelDescField = "";
            _lookupID = "";
            LookupFilterID = "";
            RangeCompanionControl = null;
            RangeFillEndControl = true;
            RangeStartControl = false;
            _defaultTextID = "";
            SizeToFitSegments = false;
            SpecialCharacterID = null;
            SkipValidation = false;
            Embedded = false;
            IsNumeric = false;
            LookupModule = Module.None;
            LookupTitleOverride = "";
            LookupOnly = false;
            TableName = null;

            _enableLookup = true;
            AutoFillKeyInfo = null;
            LookupKeyInfo = null;
            AdditionalInfo = null;
            LookupDirectData = null;
            RetrieveSelectedRecord = null;
            _isFilteringAccount = false;
            IsTextboxInLookupMode = false;
        }

        #endregion

        #region Internal Public Functions ========================================

        /// <summary>
        /// Overriding toString to give an at-a-glance summary of the state of the object, for use by intellisense.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{LookupID}: _lookupInfo = {_lookupInfo?.ToString() ?? "null"}";
        }

        /// <summary>
        /// This function will do the actual autofill call.
        /// </summary>
        /// <param name="text">The text string prefix to look for a match against.</param>
        /// <param name="gridValidating"></param>
        /// <returns>The matching value, or null if no match was found.</returns>
        internal string DoAutofill(string text, bool gridValidating = false)
        {
            if (!IsAutoFillSetup || LookupOnly) return null;
            // PBI 4913 BK 8/19/13 don't try to do an autofill if the control is blank
            if (string.IsNullOrEmpty(text)) return null;

            // PBI 8477 BK 8/23/13 add trim() to table, field, filterID to guard against leading or trailing spaces being entered
            // PBI 6649 BK 7/19/13 when filter is present combine properties to create autofill name, server
            // code needs table name if the form of: table.field.filterID (ex: PR_BENEFITDEDUCTIONCODE.STRCODE.FLT_EMP_GARN)
            string table = AutoFillName;
            if (LookupFilterID != null && !string.IsNullOrEmpty(LookupFilterID))
                table = $"{AutoFillName.Trim()}.{AutoFillKeyField.Trim()}.{LookupFilterID.Trim()}".ToUpper();
            if (gridValidating && TableName != null)
                table = TableName;

            IsTextboxInLookupMode = false;
            ServerCall sc = new ServerCall();
            sc.Command = ServerCommand.AUTOFILL;
            sc.Module = _lookupInfo.Module;
            sc.Object = table;
            sc.Direction = RecordMovement.First;

            var xeRec = new XElement("RECORD");
            Xml.Add(xeRec, AutoFillKeyField, text, false);

            copyKeyInfo = null;
            var keyInfo = AutoFillKeyInfo ?? LookupKeyInfo;
            if (keyInfo != null)
            {
                copyKeyInfo = new List<XElement>();
                foreach (var xe in keyInfo)
                {
                    Xml.Add(xeRec, xe);
                    copyKeyInfo.Add(new XElement(xe.Name, xe.Value));
                }
            }
            // PBI 9533 BK 9/9/13 corrected the way XElements are copied, changed copyKeyInfo to a list then added the elements to it)
            // PBI 8474 BK 8/29/13 corrected the way XElements are copied
            // copyKeyInfo = key info;
            Xml.Add(sc.DataRoot, new XElement("TABLE", xeRec));

            NetDLLConnector.Instance.DoXMLCommand(ref sc, false);

            if (sc.Errors.HasErrors) return null;
            var xeResult = XElement.Parse(sc.Return);
            if (sc.Return == Xml.RC_NODATA || xeResult == null) return null;

            var result = Xml.String(Xml.Child(xeResult, "Table"), AutoFillKeyField, null);

            // if need to fetch record get data for the entire primary key
            if ((KeyFieldOnForm || FetchRecord) && copyKeyInfo != null)
            {
                foreach (var xe in copyKeyInfo)
                {
                    if (string.IsNullOrEmpty(xe.Value))
                        xe.Value = Xml.String(Xml.Child(xeResult, "Table"), xe.Name.ToString(), "");
                }
            }
            return result;
        }

        /// <summary>
        /// server call to get autofill code description
        /// </summary>
        internal XElement DoServerCall(
            string text)
        {
            if (!IsAutoFillSetup || string.IsNullOrEmpty(text))
                return null;

            // clear any data stored in property
            RetrieveSelectedRecord = null;

            ServerCall sc = null;
            XElement xeTable = null;
            XElement xeResult = null;
            try
            {
                sc = ServerCall.New();
                if (sc != null)
                {
                    sc.Command = ServerCommand.GET;
                    sc.Module = _lookupInfo.Module;
                    sc.Object = string.IsNullOrEmpty(TableName) ? AutoFillName : TableName;
                    sc.Direction = RecordMovement.Current;

                    var xeRec = new XElement("RECORD");
                    Xml.Add(xeRec, AutoFillKeyField, text, false);

                    var keyInfo = copyKeyInfo ?? AutoFillKeyInfo ?? LookupKeyInfo;
                    if (keyInfo != null)
                    {
                        foreach (var xe in keyInfo)
                            Xml.Add(xeRec, xe);
                    }
                    // if this is a key field on the form return record
                    if (KeyFieldOnForm && !FetchRecord)
                        return xeRec;

                    Xml.Add(sc.DataRoot, new XElement("TABLE", xeRec));

                    NetDLLConnector.Instance.DoXMLCommand(ref sc, false);
                    if (!sc.Errors.HasErrors)
                    {
                        xeResult = XElement.Parse(sc.Return);
                        xeTable = Xml.Child(xeResult, "Table");
                        if (xeResult.Name == "NewDataSet" && xeTable != null)
                        {
                            // set properties with record from autofill
                            if (FetchRecord)
                                RetrieveSelectedRecord = xeTable;
                            return xeTable;
                        }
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

        /// <summary>
        /// This function will do the actual lookup call.
        /// </summary>
        /// <param name="initialValue">The value that will be initially selected in the lookup.</param>
        /// <param name="onSelect">The action to happen when an item is selected.</param>
        public void DoLookup(
            string initialValue,
            Action<LookupForm> onSelect = null)
        {
            if (!IsLookupSetup || IsLookupShowing) return;

            // raise an event before lookup opens to get info about form that's opened from the lookup
            if (PreLookupOpening != null)
                PreLookupOpening(this, new EventArgs());

            // clear any data stored in property
            RetrieveSelectedRecord = null;
            IsTextboxInLookupMode = true;

            onSelect = onSelect ?? OnLookupSelect;
            if (onSelect == null)
            {
                CMDebug.Fail("No action has been set to occur on successful lookup.");
                return;
            }

            var lookupForm = new LookupForm();
            lookupForm.LookupID = LookupID;
            lookupForm.KeyField = AutoFillKeyField;
            lookupForm.SelectedValue = initialValue;
            lookupForm.LookupKeyInfo = LookupKeyInfo ?? AutoFillKeyInfo;
            // begbert 06-09-2014 PBI 85 : Added this; used by UDF code forms
            lookupForm.LookupTitleOverride = LookupTitleOverride;
            lookupForm.LookupTitleFund = LookupTitleFund;
            lookupForm.LookupModule = LookupModule;
            // PBI 1713 BK 3/8/13 added filterID parameter to filter data displayed
            lookupForm.LookupFilterID = LookupFilterID;
            // PBI 13780 BK 10/10/14 provides a way to bypass db table data and pass in data directly to lookup
            lookupForm.DirectData = LookupDirectData;

            lookupForm.AdditionalInfo = AdditionalInfo;
            AdditionalInfo = null;

            // PBI 1947 BK 7/25/13 implemented opening maintenance form from lookup Add/View buttons
            lookupForm.AddViewFormClass = AddViewFormClass;
            lookupForm.EnableAdd = EnableAddButton;
            lookupForm.EnableView = EnableViewButton;

            lookupForm.SelectMe += (sender, args) => onSelect(lookupForm);
            lookupForm.FormClosed += (sender, args) => _isLookupShowing = false;
            lookupForm.FormClosed += (sender, args) => ctlAutofill.Focus();
            lookupForm.FormClosed += (sender, args) => IsTextboxInLookupMode = false;   // begbert 06-15-2017 Bug 41096 : This was being left true, causing problems.  This may falsify it a little too early in rare cases, causing...extra data to be returned.  Maybe an extra server call.  Probably not a problem.

            _isLookupShowing = true;
            //AR 09/09/2025 Bug 65702 - Validate the record count with the Lookup limit
            if (lookupForm.ValidateLookup())
                lookupForm.ShowDialog(ctlAutofill);
            else
                _isLookupShowing = false;
        }

        /// <summary>
        /// This function is used by autofills to fetch the data that is normally returned by a selected lookup item.
        /// </summary>
        /// <remarks>
        /// begbert 03-11-2016 Bug 33438 : Added this function
        /// </remarks>
        /// <param name="autoFillVal">The value that we're fetching the lookup data for.</param>
        public XElement DoLookupServerCall(
            string autoFillVal)
        {
            ServerCall sc = null;
            try
            {
                sc = ServerCall.New();

                var _formInfo = LookupFormInfo.GetLookupInfo(LookupID);

                sc.Command = ServerCommand.LOOKUP;
                sc.Module = _formInfo.Module;
                sc.Object = LookupID;
                sc.ConnectionType = sc.Module == Module.Global ? ConnectionType.Primary : ConnectionType.Company;

                var xeSortBy = new XElement("SORTBY");
                xeSortBy.Add(new XElement(AutoFillKeyField, 0));
                Xml.Add(sc.DataRoot, xeSortBy);
                Xml.Add(sc.DataRoot, "ROWCOUNT", "9999999");

                // PBI 1713 BK 3/8/13 added filterID parameter to filter data displayed
                if (!string.IsNullOrEmpty(LookupFilterID))
                    Xml.Add(sc.DataRoot, "FILTERID", LookupFilterID);

                // primary key information and filtered by info
                if (LookupKeyInfo != null || AutoFillKeyInfo != null)
                {
                    var lki = new XElement("KEY_INFORMATION");
                    foreach (var keyInfo in LookupKeyInfo ?? AutoFillKeyInfo)
                        Xml.Add(lki, keyInfo);
                    Xml.Add(sc.DataRoot, lki);
                }

                NetDLLConnector.Instance.DoXMLCommand(ref sc, false);
                if (sc.Errors.HasErrors)
                {
                    sc.Errors.DisplayErrors();
                    return null;
                }

                var retStr = sc.Return;

                DataSet ds = Xml.XMLToDataset(sc.Return);
                // check to make sure the table has the field we are looking for
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains(AutoFillKeyField))
                {
                    // make sure there are records for us to get data from before trying to get the data from the record.
                    var drs = ds.Tables[0].Select($"{AutoFillKeyField} = '{autoFillVal}'");
                    if (drs.Length > 0)
                    {
                        var dr = drs[0];
                        XElement xeRecord = new XElement("RECORD");
                        for (int i = 0; i < dr.ItemArray.Length; i++)
                        {
                            string name = dr.Table.Columns[i].ColumnName;
                            string value = dr.ItemArray[i].ToString();
                            Xml.Add(xeRecord, name, value);
                        }
                        return xeRecord;
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogException(ex);
            }
            finally
            {
                sc?.Dispose();
            }
            return null;
        }

        /// <summary>
        /// Raise an event when something is selected in the lookup.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        internal void OnLookupSelected(
            cmAutoFill sender,
            LookupEventArgs e)
        {
            // begbert 03-11-2016 Bug 33438 : Make note of which value we've reported lookup data for.
            HaveReportedLookupSelectionFor = sender.Text;
            if (LookupSelected != null)
                LookupSelected(this, e);
        }

        /// <summary>
        /// raise an event up to the system that the control as lost focus, this comes
        /// in handy when the entire form needs to change based on the value in this
        /// field - key field implementation on form.
        /// </summary>
        /// <param name="evenIfUnchanged">
        /// Tells the form to load data even if there are other fields on the form that
        /// have changed.
        /// </param>
        internal void OnForceLoadOfData(
            bool evenIfUnchanged)
        {
            if (ForceLoadOfData != null)
            {
                ForceLoadOfDataEventArgs args = new ForceLoadOfDataEventArgs();
                args.EvenIfUnchanged = evenIfUnchanged;
                ForceLoadOfData(this, args);
            }
        }

        // send event to form (if subscribed) that autofill is finished all it's work and has lost focus
        internal void OnLostFocus()
        {
            // only notify form if it has subscribed to this
            if (LostFocus != null)
                LostFocus(this, new EventArgs());
        }

        /// <summary>
        /// Underlines the text in a label.
        /// </summary>
        /// <param name="Label">The label to underline the text of.</param>
        /// <param name="underline">if set to <c>true</c> the underline is getting turned on.</param>
        public void UnderlineLabelText(
            RadLabel Label,
            bool underline)
        {
            if (Label == null) return;

            if (underline)
                Label.Font = new Font(Label.Font, Label.Font.Style | FontStyle.Underline);
            else
                Label.Font = new Font(Label.Font, Label.Font.Style & ~FontStyle.Underline);
        }

        #endregion

        #region Internal Public EventHandlers ====================================

        /// <summary>
        /// Occurs when autofill should show/hide fund segment
        /// </summary>
        [Browsable(false)]
        internal event EventHandler ShowHideFundEvent;

        /// <summary>
        /// Occurs when autofill should be resized to fit segments
        /// </summary>
        [Browsable(false)]
        internal event EventHandler ResizeToFitSegmentsEvent;

        /// <summary>
        /// Occurs when autofill should set textbox.NullText to programmer entry
        /// </summary>
        [Browsable(false)]
        internal event EventHandler DefaultTextEvent;

        /// <summary>
        /// Occurs when GL account should set set textbox.NullText to default text for GL Account
        /// </summary>
        [Browsable(false)]
        internal event EventHandler NullTextEvent;

        /// <summary>
        /// This event is sent when there is a change to whether the autofill will function.
        /// </summary>
        [Browsable(false)]
        internal event Action<bool> OnAutofillActive;

        /// <summary>
        /// This event is sent when there is a change to whether the lookup will function.
        /// </summary>
        [Browsable(false)]
        internal event Action<bool> OnLookupActive;

        /// <summary>
        /// This event is sent when/if the user selects an item in the lookup form,
        ///   if the user didn't pass in a specific action to do instead.
        /// </summary>
        [Browsable(false)]
        internal event Action<LookupForm> OnLookupSelect;

        /// <summary>
        /// This event is sent autofill or GL Account control are embedded into another control
        /// </summary>
        [Browsable(false)]
        internal event EventHandler EmbeddedControl;

        #endregion

        #region Internal Public Properties =======================================

        /// <summary>
        /// Whether the lookup is properly set up and enabled
        /// </summary>
        [Browsable(false)]
        internal bool IsLookupSetup
        {
            set { _isLookupSetup = value; }
            get
            {
                if (_isLookupSetup)
                    return AllowAutofill && _lookupInfo != null;
                else
                    return false;
            }
        }

        /// <summary>
        /// Whether the autofill is properly set up and enabled
        /// </summary>
        [Browsable(false)]
        internal bool IsAutoFillSetup
        {
            set { _isAutofillSetup = value; }
            get
            {
                if (_isAutofillSetup)
                {
                    // PBI 22150 BK 9/15/14 removed si.ApplicationSettings.AutoFill from here, validation and everything else should still happen
                    // even if the user isn't using autofill in their company setup
                    return AllowAutofill && // CMCommon.Settings.SystemInformation.si.ApplicationSettings.AutoFill
                            _lookupInfo != null &&
                            !String.IsNullOrWhiteSpace(AutoFillName) &&
                            !String.IsNullOrWhiteSpace(AutoFillKeyField);
                }
                else
                    return false;
            }
        }

        /// <summary>
        /// Is the lookup window still active?
        /// </summary>
        [Browsable(false)]
        internal bool IsLookupShowing
        {
            get { return _isLookupShowing; }
        }

        /// <summary>
        /// Is the textbox receiving focus back from the lookup?
        /// After the lookup is closed focus the textbox looses focus but should not make a server call
        /// </summary>
        [Browsable(false)]
        internal bool IsTextboxInLookupMode { get; set; }

        #endregion

        #region Public Properties Visible for Both Controls ======================

        /// <summary>
        /// Enable add button
        /// </summary>
        [DefaultValue(false)]
        [Description("Enable add button on the lookup form")]
        public bool EnableAddButton { get; set; }

        /// <summary>
        /// Enable view button
        /// </summary>
        [DefaultValue(false)]
        [Description("Enable view button on the lookup form")]
        public bool EnableViewButton { get; set; }

        /// <summary>
        /// Get the entire record, if this is NOT the KeyFieldOnForm, and make it available to the form (use with RetrieveSelectedRecord)
        /// </summary>
        [DefaultValue(false)]
        [Description("Get the entire record, if this is NOT the KeyFieldOnForm, and make it available to the form (use with RetrieveSelectedRecord)")]
        public bool FetchRecord { get; set; }

        /// <summary>
        /// When an autofill happens, it also does a lookup call to get the record as the lookup would return it.  This gets around cases where the autofill doesn't
        ///   poll against the key field and thus a data fetch against the autofill value won't work.
        /// </summary>
        /// <remarks>
        /// begbert 03-11-2016 Bug 33438 : Added this
        /// </remarks>
        [DefaultValue(false)]
        [Description("Get the lookup version of the record based on the value entered in the autofill")]
        public bool DoLookupCallAfterAutofill { get; set; }

        /// <summary>
        /// This reports the last value that OnLookupSelection has been called for.
        /// </summary>
        /// <remarks>
        /// begbert 03-11-2016 Bug 33438 : Added this
        /// </remarks>
        public string HaveReportedLookupSelectionFor { get; private set; }

        /// <summary>
        /// Is this autofill control the KeyLookup on form
        /// </summary>
        [DefaultValue(false)]
        [Description("Is this control the key field on the form that should retrieve data for the entire form?")]
        public bool KeyFieldOnForm { get; set; }

        /// <summary>
        /// Filter ID as appears in dictionary
        /// </summary>
        [DefaultValue("LKP_GL_ACCOUNT_DEFAULT")]
        [Description("Lookup Filter ID as appears in dictionary")]
        public virtual string LookupFilterID { get; set; }

        /// <summary>
        /// Label control that will be underlined when autofill has focus
        /// </summary>
        [DefaultValue(null)]
        [Description("Label control that will be underlined when autofill has focus")]
        public RadLabel LabelCaption { get; set; }

        /// <summary>
        /// Start or End label control that will be underlined when autofill has focus
        /// </summary>
        [DefaultValue(null)]
        [Description("Start or End column label control that will be underlined when autofill has focus")]
        public RadLabel LabelColumnHeader { get; set; }

        /// <summary>
        /// Label that contains code description when autofill code is selected
        /// </summary>
        [DefaultValue(null)]
        [Description("Label that contains code description when autofill code is selected")]
        public Control LabelDescription { get; set; }

        /// <summary>
        /// Label that contains code description when autofill code is selected
        /// </summary>
        [DefaultValue("")]
        [Description("The value that is displayed in the code description label when an invalid autofill code is entered")]
        public String LabelInvalidDescription { get; set; }

        /// <summary>
        /// Companion control to this when working within a range
        /// </summary>
        [DefaultValue(null)]
        [Description("Companion control to this one when working within a range")]
        public cmAutoFillBase RangeCompanionControl
        {
            get
            {
                return _companionControl;
            }
            set
            {
                _companionControl = value;
                if (NullTextEvent != null)
                    NullTextEvent(this, new EventArgs());
            }
        }

        /// <summary>
        /// Should entry in start control be duplicated into end control?
        /// </summary>
        [DefaultValue(true)]
        [Description("Should entry in start control be duplicated into end control?")]
        public bool RangeFillEndControl { get; set; }

        /// <summary>
        /// Is this the starting control when using this control in a range?
        /// </summary>
        [DefaultValue(false)]
        [Description("Is this the start control when using this control in a range?")]
        public bool RangeStartControl
        {
            get { return _isStartControl; }
            set
            {
                if (_isStartControl != value)
                {
                    _isStartControl = value;
                    if (NullTextEvent != null)
                        NullTextEvent(this, new EventArgs());
                }
            }
        }

        /// <summary>
        /// Special character resource ID, this is a single character that will be repeated to fill control (example: ???)
        /// </summary>
        [DefaultValue(null)]
        [Description("Special character resource ID that will fill control (example: ???)")]
        public string SpecialCharacterID { get; set; }

        /// <summary>
        /// Skip validation on this autofill control
        /// </summary>
        [Browsable(false)]
        [Description("Should validation be skipped on this autofill control? Created for use in the grid.")]
        public bool SkipValidation { get; set; }

        #endregion

        #region Public Properties Visible for Account Control ===================

        /// <summary>
        /// If true, account control will grow or shrink to fit account segments
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("If true, account control will shrink to fit account segments")]
        public virtual bool SizeToFitSegments
        {
            get { return _resizeToFitSegments; }
            set
            {
                _resizeToFitSegments = value;
                if (_resizeToFitSegments && ResizeToFitSegmentsEvent != null)
                    ResizeToFitSegmentsEvent(this, new EventArgs());
            }
        }

        /// <summary>
        /// When in fund, show or hide fund number
        /// </summary>
        [Browsable(true)]
        [DefaultValue(true)]
        [Description("When in fund, should this account show or hide the fund number")]
        public virtual bool ShowFund
        {
            get { return _showFund; }
            set
            {
                if (_showFund != value)
                {
                    _showFund = value;
                    if (ShowHideFundEvent != null)
                        ShowHideFundEvent(this, new EventArgs());
                }
            }
        }

        /// <summary>
        /// Use account control as an account filter control - still contains all the functionality of account control
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Use account control as an account filter - segments displayed as ??? non-segments as * - NO FUNCTIONALITY YET ")]
        public virtual bool UseAccountFilter
        {
            get { return _isFilteringAccount; }
            set { _isFilteringAccount = value; }
        }

        #endregion

        #region Public Properties Visible for Autofill Only ======================

        /// <summary>
        /// Lookup ID from dictionary for GL Account Control
        /// </summary>
        [Browsable(false)]
        [DefaultValue("LKP_GL_ACCOUNT")]
        public virtual string LookupID
        {
            get { return _lookupID; }
            set
            {
                ReportChange(() =>
                {
                    _lookupID = value;

                    // Get the dictionary information for the lookup id.
                    _lookupInfo = LookupFormInfo.GetLookupInfo(_lookupID);

                    // If we haven't been text a key field, guess it based on the lookup column info.
                    if (_lookupInfo != null && string.IsNullOrWhiteSpace(AutoFillKeyField))
                    {
                        XElement xe = XElement.Parse(_lookupInfo.ColumnXML);
                        foreach (var xeCol in xe.Elements("COLUMNINFO"))
                        {
                            string dbfield = Xml.String(xeCol, "strField");
                            bool primaryKey = Xml.Boolean(xeCol, "bolPrimaryKey");
                            if (primaryKey && !string.IsNullOrWhiteSpace(dbfield))
                            {
                                AutoFillKeyField = dbfield;
                                break;
                            }
                        }
                    }
                });
            }
        }

        /// <summary>
        /// Autofill or table name for GL Account control
        /// </summary>
        [Browsable(false)]
        [DefaultValue("GL_MasterTable")]
        [Description("Autofill or table name for GL Account control")]
        public virtual string AutoFillName
        {
            get { return _autofillName; }
            set { ReportChange(() => { _autofillName = value; }); }
        }

        /// <summary>
        /// Table name used only when AutoFillName contains sections separated by periods, ex: CMS_UDFTYPES.STRCAPTION.AUTOFILLKEY
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        [Description("Table name used only when AutoFillName contains sections separated by periods, ex: CMS_UDFTYPES.STRCAPTION.AUTOFILLKEY")]
        public virtual string TableName { get; set; }

        /// <summary>
        /// At times the autofill cannot work correctly due to unknown primary key values, this is the ONLY time that this should set to true
        /// PBI 27131 BK 6/23/15 added LookupOnly so the lookup will open whenever a person presses a key
        /// </summary>
        [Browsable(false)]
        [DefaultValue(false)]
        [Description("At times the autofill cannot work correctly due to unknown primary key values, this is the ONLY time that this should set to true")]
        public virtual bool LookupOnly { get; set; }

        /// <summary>
        /// Database field from GL_MasterTable for GL Account control
        /// </summary>
        [Browsable(false)]
        [DefaultValue("strAccount")]
        [Description("Database field of GL_MasterTable for GL Account control")]
        public virtual string AutoFillKeyField
        {
            get { return _autofillKeyField; }
            set { ReportChange(() => { _autofillKeyField = value; }); }
        }

        /// <summary>
        /// Start or End resource ID to display in control, 0000 or ZZZZ in account control
        /// </summary>
        [Browsable(false)]
        [DefaultValue("")]
        [Description("Start or End resource ID to display in control when it's empty")]
        public virtual string RangeTextID
        {
            get { return _defaultTextID; }
            set
            {
                if (_defaultTextID != value)
                {
                    _defaultTextID = value;
                    if (DefaultTextEvent != null)
                        DefaultTextEvent(this, new EventArgs());
                }
            }
        }
        // PBI 2496 BK 3/15/2013 changed control back to RadTextbox from RadMaskEdit removed code to ChangeMask
        /// <summary>
        /// Is control used as a numeric control such as transaction number?
        /// </summary>
        [Browsable(false)]
        [DefaultValue(false)]
        [Description("Is control used as a numeric control such as transaction number?")]
        public virtual bool IsNumeric { get; set; }

        /// <summary>
        /// Lookup Title ID when the Title ID in the dictionary isn't sufficient
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this; used by UDF code forms
        /// </remarks>
        [Browsable(false)]
        [DefaultValue("")]
        [Description("Lookup Title ID when the Title ID in the dictionary isn't sufficient (like for UDFs)")]
        public virtual string LookupTitleOverride { get; set; }

        /// <summary>
        /// Module ID to display on the lookup form and the lookup's icon
        /// </summary>
        [Browsable(false)]
        [DefaultValue(Module.None)]
        [Description("Module ID to display on the lookup form and the lookup's icon")]
        public virtual Module LookupModule { get; set; }

        /// <summary>
        /// Lookup title resource ID if necessary to be changed while in fund
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        [Description("Lookup title resource ID if necessary to be changed while in fund")]
        public virtual string LookupTitleFund { get; set; }

        /// <summary>
        /// Database field used with the LabelDescription control
        /// </summary>
        [Browsable(false)]
        [DefaultValue("")]
        [Description("Database field used with the LabelDescription control")]
        public virtual string LabelDescField { get; set; }

        /// <summary>
        /// DLL and class name of maintenance form that will be opened when Add or View buttons are clicked
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        [Description("DLL and class name of maintenance form that will be opened when Add or View buttons are clicked")]
        public virtual string AddViewFormClass { get; set; }

        #endregion

        #region Public Properties Invisible ======================================

        /// <summary>
        /// Enables/disables autofill and lookup, when disabled mocks like a normal edit control-
        /// set to false when integration is off
        /// </summary>
        [Browsable(false)]
        [DefaultValue(true)]
        public bool AllowAutofill
        {
            get { return _enableLookup; }
            set { ReportChange(() => { _enableLookup = value; }); }
        }

        /// <summary>
        /// XElement list of additional primary fields needed by the lookup
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public IEnumerable<XElement> LookupKeyInfo { get; set; }

        /// <summary>
        /// XElement list of additional primary fields needed by the autofill
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public IEnumerable<XElement> AutoFillKeyInfo { get; set; }

        /// <summary>
        /// Additional information needed by form that's opened from the lookup, use this instead of LookupKeyInfo, PBI 16580
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public IEnumerable<XElement> AdditionalInfo { get; set; }

        /// <summary>
        /// XElement property that stores record from autofill that can be retrieved by form
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public XElement RetrieveSelectedRecord { get; set; }

        /// <summary>
        /// Fill lookup will with data passed in instead of from a database table
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public XElement LookupDirectData { get; set; }

        /// <summary>
        /// Is autofill or GL Account control embedded into another control, such as the grid?
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        [DefaultValue(false)]
        public bool Embedded
        {
            get { return isEmbedded; }
            set
            {
                isEmbedded = value;
                if (EmbeddedControl != null)
                    EmbeddedControl(this, new EventArgs());
            }
        }

        #endregion

        #region Public EventHandlers =============================================

        /// <summary>
        /// Raise an event before lookup opens to get info about the form that's opened from the lookup
        /// </summary>
        [Browsable(false)]
        public event EventHandler PreLookupOpening;

        /// <summary>
        /// Occurs when a selection is made from lookup
        /// </summary>
        [Browsable(false)]
        public event EventHandler<LookupEventArgs> LookupSelected;

        /// <summary>
        /// Event that occurs when autofill is finished working and form can get data or do other work
        /// </summary>
        [Browsable(false)]
        public event EventHandler LostFocus;

        /// <summary>
        /// Occurs when we want to force the loading of data.
        /// </summary>
        [Browsable(false)]
        public event EventHandler<ForceLoadOfDataEventArgs> ForceLoadOfData;

        #endregion

        #region Protected (Helper) Functions =====================================

        /// <summary>
        /// Wrap code that may potentially change if the lookup or autofill is active
        ///   in a call to this function, which will watch for those changes and sent
        ///   the relevant notifications as needed.
        /// </summary>
        /// <param name="theChange"></param>
        protected void ReportChange(Action theChange)
        {
            // wasAF = wasAutofill, wasL = wasLookup
            bool wasAF = IsAutoFillSetup;
            bool wasL = IsLookupSetup;

            theChange();

            bool isAF = IsAutoFillSetup;
            var onAF = OnAutofillActive;
            if (wasAF != isAF && onAF != null)
                onAF(isAF);

            bool isL = IsLookupSetup;
            var onL = OnLookupActive;
            if (wasL != isL && onL != null)
                onL(isL);
        }

        #endregion

        #region Private Variables ================================================

        /// <summary>
        /// The parent form over which the lookup will be opened.  If a control is
        ///   text, the form containing it will be used.  This form is disabled
        ///   while the lookup form is open, and is re-enabled when it closes.
        /// </summary>
        internal Control ctlAutofill = null;

        // variables that hold data for properties above; see those properties
        // and their comments for descriptions of their use.
        private bool _enableLookup = false;
        private string _lookupID = "";
        private string _autofillName = "";
        private string _autofillKeyField = "";
        private string _defaultTextID = "";
        private bool _isLookupShowing = false;
        private bool _showFund = true;
        private bool _resizeToFitSegments = true;
        private bool _isFilteringAccount = false;
        private bool _isLookupSetup = true;
        private bool _isAutofillSetup = true;
        private bool _isStartControl = false;
        private bool isEmbedded = false;
        private cmAutoFillBase _companionControl = null;
        //       IEnumerable<XElement> copyKeyInfo = null;
        List<XElement> copyKeyInfo = null;

        /// <summary>
        /// This stores the setup information for the lookup as specified by the
        ///   external dictionary database.  It is loaded when a valid LookupID is set.
        /// </summary>
        private LookupFormInfo _lookupInfo { get; set; } = null;

        #endregion

        #region IDisposable Members ==============================================

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected virtual void Dispose(bool disposing)
        {

        }

        #endregion
    }
}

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
using System.ComponentModel;
using System.Windows.Forms;
using CMCommon.Enumerators;

namespace CMCommon.AutoFill
{
    /// <summary>
    /// This class handles the autofill/lookup activities for a control - DO NOT ACCESS DIRECTLY
    /// </summary>
    /// <remarks>
    /// This class is used to hide or expose properties in the
    /// <see cref="AutoFillGLAcctCore" /> class. Because the GL Account
    /// control does not need all of the fields a normal control needs
    /// this class is used to expose the field needed by a normal autofill
    /// control.  There are also properties in the
    /// <see cref="AutoFillGLAcctCore" /> class that should not be exposed
    /// here.  They should have been set to not browsable here so the
    /// property will not show up in the property window for the normal
    /// autofill control.
    ///
    /// Set attribute Browsable(true) in this class and false in the
    /// <see cref="AutoFillGLAcctCore" /> class to show property in AutoFill control,
    /// but not in the GL Account control properties.
    ///
    /// </remarks>
    public class AutoFillCore
        : AutoFillGLAcctCore
    {
        #region Constructor ======================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoFillCore" /> class.
        /// </summary>
        /// <remarks>
        /// This constructor was added to make it so a programmer could
        /// not initialize the Autofill Core from outside of the DLL.  When
        /// a constructor without parameters is not put on the class, the
        /// compiler adds a public one automatically.
        /// </remarks>
        public AutoFillCore()
            : base(null)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="parent">The form/control to act as a parent for the lookup form.</param>
        public AutoFillCore(
            Control parent)
            : base(parent)
        {
        }

        #endregion

        #region Public Properties Visible to AutoFill Only =======================

        /// <summary>
        /// Lookup ID from dictionary for lookup
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("Lookup ID from dictionary for lookup")]
        public override string LookupID
        {
            get { return base.LookupID; }
            set { base.LookupID = value; }
        }

        /// <summary>
        /// Filter ID as appears in dictionary
        /// </summary>
        [DefaultValue("")]
        [Description("Lookup Filter ID as appears in dictionary")]
        public override string LookupFilterID
        {
            get { return base.LookupFilterID; }
            set { base.LookupFilterID = value; }
        }

        /// <summary>
        /// Autofill name, usually table name for autofilling control
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("Autofill name, usually table name for autofilling control")]
        public override string AutoFillName
        {
            get { return base.AutoFillName; }
            set { base.AutoFillName = value; }
        }

        /// <summary>
        /// Table name used only when AutoFillName contains sections separated by periods, ex: CMS_UDFTYPES.STRCAPTION.AUTOFILLKEY"
        /// </summary>
        [Browsable(true)]
        [DefaultValue(null)]
        [Description("Table name used only when AutoFillName contains sections separated by periods, ex: CMS_UDFTYPES.STRCAPTION.AUTOFILLKEY")]
        public override string TableName
        {
            get { return base.TableName; }
            set { base.TableName = value; }
        }

        /// <summary>
        /// Database field used for autofilling control
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("Database field used for autofilling control")]
        public override string AutoFillKeyField
        {
            get { return base.AutoFillKeyField; }
            set { base.AutoFillKeyField = value; }
        }

        /// <summary>
        /// Maximum length of data that can be entered into control
        /// </summary>
        [Browsable(true)]
        [DefaultValue(6)]
        [Description("Maximum length of data that can be entered into control")]
        public int MaxLength
        {
            get { return _maxLength; }
            set
            {
                _maxLength = value;
                if (MaxLengthEvent != null)
                    MaxLengthEvent(this, new EventArgs());
            }
        }

        /// <summary>
        /// Start or End resource ID to display in control, 0000 or ZZZZ in account control
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("Start or End resource ID to display in control when it's empty")]
        public override string RangeTextID
        {
            get { return base.RangeTextID; }
            set { base.RangeTextID = value; }
        }

        /// <summary>
        /// Is control used as a numeric control such as transaction number?
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Is control used as a numeric control such as transaction number? ")]
        public override bool IsNumeric
        {
            get { return base.IsNumeric; }
            set { base.IsNumeric = value; }
        }

        /// <summary>
        /// Lookup Title ID when the Title ID in the dictionary isn't sufficient
        /// </summary>
        /// <remarks>
        /// begbert 06-09-2014 PBI 85 : Added this; used by UDF code forms
        /// </remarks>
        [Browsable(true)]
        [DefaultValue("")]
        public override string LookupTitleOverride
        {
            get { return base.LookupTitleOverride; }
            set { base.LookupTitleOverride = value; }
        }

        /// <summary>
        /// Module ID to display on the lookup form and the lookup's icon
        /// </summary>
        [Browsable(true)]
        [DefaultValue(CMCommon.Enumerators.Module.None)]
        public override Module LookupModule
        {
            get { return base.LookupModule; }
            set { base.LookupModule = value; }
        }

        /// <summary>
        /// Lookup title resource ID if necessary to be changed while in fund
        /// </summary>
        [Browsable(true)]
        [DefaultValue(null)]
        public override string LookupTitleFund
        {
            get { return base.LookupTitleFund; }
            set { base.LookupTitleFund = value; }
        }

        /// <summary>
        /// Database field used with the LabelDescription control
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("Database field used with the LabelDescription control")]
        public override string LabelDescField { get; set; }

        /// <summary>
        /// Dll and Class name of code form that will be opened when Add or View buttons are clicked (ex: CMPR32Forms.PRDepartmentCodes)
        /// </summary>
        [Browsable(true)]
        [DefaultValue(null)]
        public override string AddViewFormClass
        {
            get { return base.AddViewFormClass; }
            set { base.AddViewFormClass = value; }
        }

        #endregion

        #region Public Properties Visible to GL Account Only =====================

        /// <summary>
        /// When in fund, should this account show or hide the fund number
        /// </summary>
        [Browsable(false)]
        [DefaultValue(true)]
        public override bool ShowFund
        {
            get { return base.ShowFund; }
            set { base.ShowFund = value; }
        }

        /// <summary>
        /// If true, account control will grow or shrink to fit account segments
        /// </summary>
        [Browsable(false)]
        [DefaultValue(false)]
        public override bool SizeToFitSegments
        {
            get { return base.SizeToFitSegments; }
            set { base.SizeToFitSegments = value; }
        }

        /// <summary>
        /// Use account control as an account filter - segments displayed as ??? non-segmented as *
        /// </summary>
        [Browsable(false)]
        [DefaultValue(false)]
        public override bool UseAccountFilter
        {
            get { return base.UseAccountFilter; }
            set { base.UseAccountFilter = value; }
        }

        #endregion

        #region Event Handlers Defined ===========================================

        /// <summary>
        /// Occurs when MaxLength is set in autofill control
        /// </summary>
        [Browsable(false)]
        internal event EventHandler MaxLengthEvent;

        #endregion

        #region Private Variables ================================================

        private int _maxLength = 6;

        #endregion
    }
}

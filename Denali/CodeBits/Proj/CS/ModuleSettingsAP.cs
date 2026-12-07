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

// Ignore Spelling: cls

using System.Reflection;
using System.Xml.Linq;

namespace CMCommon.Settings
{
    /// <summary>
    /// Accounts Payable Settings
    /// </summary>
    public class ModuleSettingsAP
        : CMModuleSettings
    {
        #region Constructors =================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleSettingsAP"/> class.
        /// </summary>
        public ModuleSettingsAP(SystemInformation _SiObject = null) : base(_SiObject)
        {
            Preset();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleSettingsAP"/> class.
        /// </summary>
        /// <param name="clsSource">The CLS source.</param>
        public ModuleSettingsAP(
            ModuleSettingsAP clsSource)
        {
            Copy(clsSource);
        }

        #endregion

        #region Methods ======================================================

        /// <summary>
        /// Copies an incoming record to the properties of this one.
        /// </summary>
        /// <param name="record"></param>
        public void Copy(
            ModuleSettingsAP record)
        {
            foreach (PropertyInfo prop in GetType().GetProperties())
            {
                prop.SetValue(this, prop.GetValue(record, null), null);
            }
        }

        /// <summary>
        /// Parse a row of data and fill the class variables from it.
        /// </summary>
        /// <param name="xeResult"></param>
        public override void Parse(XElement xeResult)
        {
            Preset();

            // PBI 15173 BK 1/20/13 only load batch, integration settings, etc for the current module
            if (si.ApplicationSettings.IsAP)
            {
                base.Parse(xeResult);
                base.LoadDataUDFCaptions(xeResult);
            }

            AutoDueToFrom = Xml.Boolean(xeResult, "bolAutoDueToFrom", AutoDueToFrom);
            DisableDiscountMessage = Xml.Boolean(xeResult, "bolDisplayDiscountMessage", DisableDiscountMessage);
            SecureVendor = Xml.Boolean(xeResult, "bolSecureVendorFlag", SecureVendor);
            ShowAlertForUnapplied = Xml.Boolean(xeResult, "bolShowAlertForUnappliedFlag", ShowAlertForUnapplied);
            UpdateZeroPaymentDate = Xml.Boolean(xeResult, "bolUpdateZeroPayDate", UpdateZeroPaymentDate);
            ImmediateCheckSetting = Xml.Short(xeResult, "bytImmediateCheckInvoicePrompt", ImmediateCheckSetting);
            PaidOutSetting = Xml.Short(xeResult, "bytPaidOutInvoicePrompt", PaidOutSetting);
            RecurringInvoicePrompt = Xml.Short(xeResult, "bytRecurringInvoicePrompt", RecurringInvoicePrompt);
            BankCode = Xml.String(xeResult, "strBRBankCode", BankCode);
            CurrentYearEnd = Xml.String(xeResult, "strCurrentYearEnd", CurrentYearEnd);
            EFTAccountCode = Xml.String(xeResult, "strEFTAccountCode", EFTAccountCode);
            FederalID1099 = Xml.String(xeResult, "strFederalIDNumber", FederalID1099);
            FundForAutoDueToFrom = Xml.String(xeResult, "strFundNumber", FundForAutoDueToFrom);
            LastCheckNumber = Xml.String(xeResult, "strLastCheckNumber", LastCheckNumber);
            StateID1099 = Xml.String(xeResult, "strStateIDNumber", StateID1099);
            DefaultCashAccount = Xml.String(xeResult, "strPaidOutCashAccount", DefaultCashAccount);
            DefaultCashAccountDesc = Xml.String(xeResult, "strPaidOutCashAccountDescription", DefaultCashAccount);
            ExpensifyPartnerUserID = NetDLLConnector.Instance.Decrypt(Xml.String(xeResult, "strExpensifyPartnerUserID", ExpensifyPartnerUserID));
            ExpensifyPartnerUserSecret = NetDLLConnector.Instance.Decrypt(Xml.String(xeResult, "strExpensifyPartnerUserSecret", ExpensifyPartnerUserSecret));
            ExpensifyNextInvoiceNumber = Xml.String(xeResult, "strExpensifyNextInvoiceNumber", ExpensifyNextInvoiceNumber);

            // AP module's integration and posting number
            GLIntegration = Xml.Short(xeResult, "bytGLIntegration", GLIntegration);
            if (!si.ModulesInstalled.GeneralLedger.IsUsable && (GLIntegration < 10 || GLIntegration > 12))
                GLIntegration = 0;
            if (si.ModulesInstalled.BankReconciliation.IsUsable)
                BRIntegration = Xml.Short(xeResult, "bytBRIntegration", BRIntegration);
            if (si.ModulesInstalled.Inventory.IsUsable)
                INIntegration = Xml.Short(xeResult, "bytINIntegration", INIntegration);
            PostingNumber = Xml.Long(xeResult, "intPostingNumber", PostingNumber);
        }

        /// <summary>
        /// Set the default values for the class
        /// </summary>
        protected override void Preset()
        {
            AutoDueToFrom = false;
            DisableDiscountMessage = false;
            SecureVendor = false;
            UpdateZeroPaymentDate = false;
            ImmediateCheckSetting = 0;
            PaidOutSetting = 0;
            RecurringInvoicePrompt = 0;
            BankCode = string.Empty;
            CurrentYearEnd = string.Empty;
            EFTAccountCode = string.Empty;
            FederalID1099 = string.Empty;
            FundForAutoDueToFrom = string.Empty;
            LastCheckNumber = string.Empty;
            DefaultCashAccount = string.Empty;
            StateID1099 = string.Empty;
            ExpensifyPartnerUserID = string.Empty;
            ExpensifyPartnerUserSecret = string.Empty;
            ExpensifyNextInvoiceNumber = string.Empty;
        }

        #endregion

        #region Settings =====================================================

        /// <summary>
        /// This Module Settings is of type...
        /// </summary>
        /// <value>
        /// This class is for this module.
        /// </value>
        public override CMCommon.Enumerators.Module IsForModule
        {
            get
            {
                return Enumerators.Module.AccountsPayable;
            }
        }

        /// <summary>
        ///Auto Due To From
        /// </summary>
        public bool AutoDueToFrom { get; set; }

        /// <summary>
        /// Disable Discount Message
        /// </summary>
        public bool DisableDiscountMessage { get; set; }

        /// <summary>
        /// Secure Vendor
        /// </summary>
        public bool SecureVendor { get; set; }

        /// <summary>
        /// Show Alert For Unapplied
        /// </summary>
        public bool ShowAlertForUnapplied { get; set; }

        /// <summary>
        /// Update Zero Payment Date
        /// </summary>
        public bool UpdateZeroPaymentDate { get; set; }

        /// <summary>
        /// Immediate Check Invoicing Setting (Prompt-0, Hide-1, Display and Skip-2)
        /// </summary>
        public short ImmediateCheckSetting { get; set; }

        /// <summary>
        /// Paid Out Invoicing Setting (Prompt-0, Hide-1, Display and Skip-2)
        /// </summary>
        public short PaidOutSetting { get; set; }

        /// <summary>
        /// Recurring Invoice Prompt
        /// </summary>
        public short RecurringInvoicePrompt { get; set; }

        /// <summary>
        /// Bank Reconciliation Bank Code
        /// </summary>
        public string BankCode { get; set; }

        /// <summary>
        ///  Current Year End (4 digits)
        /// </summary>
        public string CurrentYearEnd { get; set; }

        /// <summary>
        /// EFT Account Code
        /// </summary>
        public string EFTAccountCode { get; set; }

        /// <summary>
        /// 1099 Federal ID Number
        /// </summary>
        public string FederalID1099 { get; set; }

        /// <summary>
        /// Fund Number For Auto Due To From
        /// </summary>
        public string FundForAutoDueToFrom { get; set; }

        /// <summary>
        /// Last Check Number
        /// </summary>
        public string LastCheckNumber { get; set; }

        /// <summary>
        /// Default Cash Account
        /// </summary>
        public string DefaultCashAccount { get; set; }

        /// <summary>
        /// Default Cash Account Description
        /// </summary>
        public string DefaultCashAccountDesc { get; set; }

        /// <summary>
        /// 1099 State ID Number
        /// </summary>
        public string StateID1099 { get; set; }

        /// <summary/>
        public string ExpensifyPartnerUserID { get; set; }

        /// <summary/>
        public string ExpensifyPartnerUserSecret { get; set; }

        /// <summary/>
        public string ExpensifyNextInvoiceNumber { get; set; }

        #endregion
    }
}

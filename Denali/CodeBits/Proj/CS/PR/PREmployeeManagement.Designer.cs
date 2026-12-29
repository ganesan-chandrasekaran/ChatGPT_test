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
using CMCommon.Lookup.EventArguments;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace CMPR32Forms
{
    partial class PREmployeeManagement
    {

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Disposal =========================================================

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(
            bool disposing)
        {
            try
            {
                this.Hide();
                // Dispose of controls that need to be disposed.
                cmFormHeader?.Dispose();
                ucButtonCommonNine?.Dispose();
                cmYTDSummary1?.Dispose();
                cmYTDSummary2?.Dispose();
                cmNotes1?.Dispose();
                cmAttachments?.Dispose();
                cmEmployeeNumber?.Dispose();
                cmDepartment?.Dispose();
                txtStatusCode?.Dispose();
                cmAdditionalShelter?.Dispose();
                if (cmTaxCode != null)
                {
                    cmTaxCode.AutoFill.LookupSelected -= new EventHandler<LookupEventArgs>(cmTaxCode_LookupSelected);
                    cmTaxCode.Dispose();
                }

                if (cmLeaveCode != null)
                {
                    cmLeaveCode.AutoFill.LookupSelected -= new EventHandler<LookupEventArgs>(cmLeaveCode_LookupSelected);
                    cmLeaveCode.Dispose();
                }
                dtpBirthDate?.Dispose();
                dtpHireDate?.Dispose();
                dtpSeniorityDate?.Dispose();
                dtpTerminationDate?.Dispose();

                dtpLastRaise?.Dispose();
                dtpCheckDate?.Dispose();
                ddlPaymentType?.Dispose();
                ddlPayPeriod?.Dispose();
                ddlFilingStatus?.Dispose();
                // Dispose of grids
                gvYTDHistory?.Dispose();
                gvPayRates?.Dispose();
                gvTaxInfo?.Dispose();
                gvBenefitsDeductions?.Dispose();
                if (gvGarnishments != null)
                {
                    gvGarnishments.NotifyDragDropComplete -= new Action<bool>(RenumberPriority);
                    gvGarnishments.UnsubscribeToDragDropEvents(gvGarnishments);
                    gvGarnishments.Dispose();
                }
                gvLeaveTotals?.Dispose();
                gvLeaveAttachedCodes?.Dispose();
                if (gvDirectDeposit != null)
                {
                    gvDirectDeposit.NotifyDragDropComplete -= new Action<bool>(RenumberPriorityOrder);
                    gvDirectDeposit.UnsubscribeToDragDropEvents(gvDirectDeposit);
                    gvDirectDeposit.Dispose();
                }
                // Get rid of the rad page view pages
                pvGeneralInformation?.Dispose();
                pvYTDSummary?.Dispose();
                pvPayRatesTaxes?.Dispose();
                pvBenefitsDeductions?.Dispose();
                pvLeave?.Dispose();
                pvDirectDeposit?.Dispose();
                pvUDFs?.Dispose();
                pvNotes?.Dispose();
                pvAttachments?.Dispose();
                pvSubBenefitsDeductions?.Dispose();
                pvSubGarnishments?.Dispose();
                // Get rid of the Rad Page Views
                pvSubBenefitsDeductionsGarnishments?.Dispose();
                if (((Telerik.WinControls.UI.RadPageViewStripElement)(this.pvPrimary.ViewElement)).ItemContainer.ButtonsPanel != null)
                    ((Telerik.WinControls.UI.RadPageViewStripElement)(this.pvPrimary.ViewElement)).ItemContainer.ButtonsPanel.Dispose();
                pvPrimary?.Dispose();
                tlpPrimary?.Dispose();
                // Dispose of binding lists
                dataYTD = null;

                payRatesData = null;
                statecodes = null;
                localcodes = null;

                dataTaxInfo = null;

                dataBenDedRow = null;

                dataLeaveAttachedCodesRow = null;
                dataLeaveAttachedCodesRowCopy = null;
                dataLeaveTotalsRow = null;
                dataLeaveTotalsRowCopy = null;

                dataDepositData = null;

                // Dispose other stuff
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
        }

        #endregion

        #region Windows Form Designer generated code =============================

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpPrimary = new System.Windows.Forms.TableLayoutPanel();
            this.tlpHeaderSection = new System.Windows.Forms.TableLayoutPanel();
            this.chkUseTSheetsToAdjustHours = new Telerik.WinControls.UI.RadCheckBox();
            this.lblEmployeeEditable = new Telerik.WinControls.UI.RadLabel();
            this.ddlFilingStatus = new Telerik.WinControls.UI.RadDropDownList();
            this.lblFilingStatus = new Telerik.WinControls.UI.RadLabel();
            this.txtSuffix = new Telerik.WinControls.UI.RadTextBox();
            this.txtLastName = new Telerik.WinControls.UI.RadTextBox();
            this.lblEmployeeNumber = new Telerik.WinControls.UI.RadLabel();
            this.lblEmployeeName = new Telerik.WinControls.UI.RadLabel();
            this.cmEmployeeNumber = new CMCommon.AutoFill.cmAutoFill();
            this.txtFirstName = new Telerik.WinControls.UI.RadTextBox();
            this.txtMI = new Telerik.WinControls.UI.RadTextBox();
            this.lblSSN = new Telerik.WinControls.UI.RadLabel();
            this.lblDepartment = new Telerik.WinControls.UI.RadLabel();
            this.cmDepartment = new CMCommon.AutoFill.cmAutoFill();
            this.pbEmployeeImage = new System.Windows.Forms.PictureBox();
            this.txtSSN = new Telerik.WinControls.UI.RadTextBoxControl();
            this.cmFormHeader = new CMCommon.CustomControls.cmFormHeader();
            this.ucButtonCommonNine = new CMCommon.ButtonGroups.ucButtonCommonNine();
            this.pvPrimary = new Telerik.WinControls.UI.RadPageView();
            this.pvGeneralInformation = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpGeneralInfo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEmployeeInformation = new Telerik.WinControls.UI.RadPanel();
            this.grpEmployeeInformation = new Telerik.WinControls.UI.RadGroupBox();
            this.tlpEmployeeInfo = new System.Windows.Forms.TableLayoutPanel();
            this.txtbytStatusType = new Telerik.WinControls.UI.RadTextBox();
            this.txtEmergencyPhone = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.txtCellNumber = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.lblStatus = new Telerik.WinControls.UI.RadLabel();
            this.lblPhoneNbr = new Telerik.WinControls.UI.RadLabel();
            this.lblTerminationDate = new Telerik.WinControls.UI.RadLabel();
            this.lblEmergencyPhoneNbr = new Telerik.WinControls.UI.RadLabel();
            this.txtCountry = new Telerik.WinControls.UI.RadTextBox();
            this.lblCountry = new Telerik.WinControls.UI.RadLabel();
            this.lblEmergencyContact = new Telerik.WinControls.UI.RadLabel();
            this.lblNameUsed = new Telerik.WinControls.UI.RadLabel();
            this.txtNameUsed = new Telerik.WinControls.UI.RadTextBox();
            this.lblTitle = new Telerik.WinControls.UI.RadLabel();
            this.txtPosition = new Telerik.WinControls.UI.RadTextBox();
            this.lblAddress1 = new Telerik.WinControls.UI.RadLabel();
            this.txtAddress1 = new Telerik.WinControls.UI.RadTextBox();
            this.lblAddress2 = new Telerik.WinControls.UI.RadLabel();
            this.txtAddress2 = new Telerik.WinControls.UI.RadTextBox();
            this.lblCity = new Telerik.WinControls.UI.RadLabel();
            this.txtCity = new Telerik.WinControls.UI.RadTextBox();
            this.lblState = new Telerik.WinControls.UI.RadLabel();
            this.txtState = new Telerik.WinControls.UI.RadTextBox();
            this.lblZIP = new Telerik.WinControls.UI.RadLabel();
            this.lblCellNumber = new Telerik.WinControls.UI.RadLabel();
            this.lblBirthDate = new Telerik.WinControls.UI.RadLabel();
            this.lblSeniorityDate = new Telerik.WinControls.UI.RadLabel();
            this.lblHireDate = new Telerik.WinControls.UI.RadLabel();
            this.lblEmail = new Telerik.WinControls.UI.RadLabel();
            this.txtEmail = new Telerik.WinControls.UI.RadTextBox();
            this.txtZipMasked = new CMCommon.CustomControls.cmMaskedControlZipCode();
            this.txtEmergencyContact = new Telerik.WinControls.UI.RadTextBox();
            this.txtStatusCode = new CMCommon.AutoFill.cmAutoFill();
            this.txtPhoneNumber = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.dtpTerminationDate = new CMCommon.CustomControls.cmDate();
            this.dtpBirthDate = new CMCommon.CustomControls.cmDate();
            this.dtpSeniorityDate = new CMCommon.CustomControls.cmDate();
            this.dtpHireDate = new CMCommon.CustomControls.cmDate();
            this.pnlPayInformation = new Telerik.WinControls.UI.RadPanel();
            this.grpPayInformation = new Telerik.WinControls.UI.RadGroupBox();
            this.tlpPayInformation = new System.Windows.Forms.TableLayoutPanel();
            this.txtSiteLocation = new Telerik.WinControls.UI.RadTextBox();
            this.lblSiteLocation = new Telerik.WinControls.UI.RadLabel();
            this.lblPaymentType = new Telerik.WinControls.UI.RadLabel();
            this.lblPayPeriod = new Telerik.WinControls.UI.RadLabel();
            this.lblLastRaise = new Telerik.WinControls.UI.RadLabel();
            this.lblCheckLocation = new Telerik.WinControls.UI.RadLabel();
            this.ddlPaymentType = new Telerik.WinControls.UI.RadDropDownList();
            this.ddlPayPeriod = new Telerik.WinControls.UI.RadDropDownList();
            this.txtCheckLocation = new Telerik.WinControls.UI.RadTextBox();
            this.dtpLastRaise = new CMCommon.CustomControls.cmDate();
            this.pnlLastCheckInformation = new Telerik.WinControls.UI.RadPanel();
            this.grpLastCheckInfo = new Telerik.WinControls.UI.RadGroupBox();
            this.tlpLastCheck = new System.Windows.Forms.TableLayoutPanel();
            this.lblLastCheckNumber = new Telerik.WinControls.UI.RadLabel();
            this.lblCheckDate = new Telerik.WinControls.UI.RadLabel();
            this.lblCheckAmount = new Telerik.WinControls.UI.RadLabel();
            this.txtLastCheckNumber = new Telerik.WinControls.UI.RadTextBox();
            this.txtCheckAmount = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.dtpCheckDate = new CMCommon.CustomControls.cmDate();
            this.pvYTDSummary = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpYTD = new System.Windows.Forms.TableLayoutPanel();
            this.btnHistoryReport = new Telerik.WinControls.UI.RadButton();
            this.btnW2Preview = new Telerik.WinControls.UI.RadButton();
            this.grpYTDHistory = new Telerik.WinControls.UI.RadGroupBox();
            this.gvYTDHistory = new CMCommon.CMGrid.CMGrid();
            this.grpYTDSummary = new Telerik.WinControls.UI.RadGroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.cmYTDSummary1 = new CMCommon.CustomControls.cmSummaryControl();
            this.cmYTDSummary2 = new CMCommon.CustomControls.cmSummaryControl();
            this.lblYTDHeader = new Telerik.WinControls.UI.RadLabel();
            this.pvPayRatesTaxes = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpPayRatesTaxes = new System.Windows.Forms.TableLayoutPanel();
            this.grpPayRates = new Telerik.WinControls.UI.RadGroupBox();
            this.gvPayRates = new CMCommon.CMGrid.CMGrid();
            this.grpTaxInfo = new Telerik.WinControls.UI.RadGroupBox();
            this.gvTaxInfo = new CMCommon.CMGrid.CMGrid();
            this.grpW2Info = new Telerik.WinControls.UI.RadGroupBox();
            this.tlpW2Info = new System.Windows.Forms.TableLayoutPanel();
            this.chkThirdPartySickPay = new Telerik.WinControls.UI.RadCheckBox();
            this.chkRetirementPlan = new Telerik.WinControls.UI.RadCheckBox();
            this.chkStatutoryEmployee = new Telerik.WinControls.UI.RadCheckBox();
            this.cmAdditionalShelter = new CMCommon.AutoFill.cmAutoFill();
            this.lblAdditionalShelter = new Telerik.WinControls.UI.RadLabel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.txtOtherIncome = new CMCommon.CustomControls.cmNumeric();
            this.lblDeductions = new Telerik.WinControls.UI.RadLabel();
            this.lblOtherDependents = new Telerik.WinControls.UI.RadLabel();
            this.chkUseNewW4 = new Telerik.WinControls.UI.RadCheckBox();
            this.chkUseW4Step2c = new Telerik.WinControls.UI.RadCheckBox();
            this.txtQualifyingChildren = new CMCommon.CustomControls.cmNumeric();
            this.txtOtherDependents = new CMCommon.CustomControls.cmNumeric();
            this.txtDeductions = new CMCommon.CustomControls.cmNumeric();
            this.lblOtherIncome = new Telerik.WinControls.UI.RadLabel();
            this.lblQualifyingChildren = new Telerik.WinControls.UI.RadLabel();
            this.lblOvertimeCode = new Telerik.WinControls.UI.RadLabel();
            this.cmOvertimeCode = new CMCommon.AutoFill.cmAutoFill();
            this.pvBenefitsDeductions = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpBenefitsDeductions = new System.Windows.Forms.TableLayoutPanel();
            this.btnBenefitsDeductionsReport = new Telerik.WinControls.UI.RadButton();
            this.btnAddNewRow = new Telerik.WinControls.UI.RadButton();
            this.lblBenefitsDeductionsHeader = new Telerik.WinControls.UI.RadLabel();
            this.pvSubBenefitsDeductionsGarnishments = new Telerik.WinControls.UI.RadPageView();
            this.pvSubBenefitsDeductions = new Telerik.WinControls.UI.RadPageViewPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.gvBenefitsDeductions = new CMCommon.CMGrid.CMGrid();
            this.pvSubGarnishments = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpSubGarnishments = new System.Windows.Forms.TableLayoutPanel();
            this.grpGarnishmentsEmployeeInformaiton = new Telerik.WinControls.UI.RadGroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaximumGarnishment = new Telerik.WinControls.UI.RadLabel();
            this.lblExemptionMultiple = new Telerik.WinControls.UI.RadLabel();
            this.lblMaxPercentInArrears = new Telerik.WinControls.UI.RadLabel();
            this.lblMinimumWage = new Telerik.WinControls.UI.RadLabel();
            this.chkInArrears = new Telerik.WinControls.UI.RadCheckBox();
            this.txtExemptionMultiple = new CMCommon.CustomControls.cmNumeric();
            this.txtMaximumGarnishment = new CMCommon.CustomControls.cmNumeric();
            this.txtMaxPercentInArrears = new CMCommon.CustomControls.cmNumeric();
            this.txtMinimumWage = new CMCommon.CustomControls.cmNumeric();
            this.grpGarnishments = new Telerik.WinControls.UI.RadGroupBox();
            this.gvGarnishments = new CMCommon.CMGrid.CMGrid();
            this.pvLeave = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpLeave = new System.Windows.Forms.TableLayoutPanel();
            this.grpLeaveAttachedCodes = new Telerik.WinControls.UI.RadGroupBox();
            this.gvLeaveAttachedCodes = new CMCommon.CMGrid.CMGrid();
            this.grpLeaveTotals = new Telerik.WinControls.UI.RadGroupBox();
            this.gvLeaveTotals = new CMCommon.CMGrid.CMGrid();
            this.lblLeaveHeader = new Telerik.WinControls.UI.RadLabel();
            this.btnLeaveReport = new Telerik.WinControls.UI.RadButton();
            this.pvDirectDeposit = new Telerik.WinControls.UI.RadPageViewPage();
            this.tlpDirectDeposit = new System.Windows.Forms.TableLayoutPanel();
            this.lblDirectDepositHeader = new Telerik.WinControls.UI.RadLabel();
            this.btnDirectDepositReport = new Telerik.WinControls.UI.RadButton();
            this.radGroupBox4 = new Telerik.WinControls.UI.RadGroupBox();
            this.tlpDirectDepositInfo = new System.Windows.Forms.TableLayoutPanel();
            this.gvDirectDeposit = new CMCommon.CMGrid.CMGrid();
            this.btnAddDDRow = new Telerik.WinControls.UI.RadButton();
            this.pvNotes = new Telerik.WinControls.UI.RadPageViewPage();
            this.cmNotes1 = new CMCommon.CustomControls.cmNotesControl();
            this.pvAttachments = new Telerik.WinControls.UI.RadPageViewPage();
            this.cmAttachments = new CMCommon.CustomControls.cmAttachmentsControl();
            this.pvUDFs = new Telerik.WinControls.UI.RadPageViewPage();
            this.cmUserDefinedFieldsControl = new CMCommon.CustomControls.cmUserDefinedFieldsControl();
            this.tlpPrimary.SuspendLayout();
            this.tlpHeaderSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseTSheetsToAdjustHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeEditable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlFilingStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblFilingStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSuffix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLastName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFirstName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSSN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEmployeeImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSSN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pvPrimary)).BeginInit();
            this.pvPrimary.SuspendLayout();
            this.pvGeneralInformation.SuspendLayout();
            this.tlpGeneralInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlEmployeeInformation)).BeginInit();
            this.pnlEmployeeInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpEmployeeInformation)).BeginInit();
            this.grpEmployeeInformation.SuspendLayout();
            this.tlpEmployeeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtbytStatusType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmergencyPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCellNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPhoneNbr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblTerminationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmergencyPhoneNbr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmergencyContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNameUsed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNameUsed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAddress1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddress1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAddress2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddress2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblZIP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCellNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblBirthDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSeniorityDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblHireDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtZipMasked)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmergencyContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhoneNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPayInformation)).BeginInit();
            this.pnlPayInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpPayInformation)).BeginInit();
            this.grpPayInformation.SuspendLayout();
            this.tlpPayInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiteLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSiteLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPaymentType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPayPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLastRaise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlPaymentType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlPayPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCheckLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlLastCheckInformation)).BeginInit();
            this.pnlLastCheckInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpLastCheckInfo)).BeginInit();
            this.grpLastCheckInfo.SuspendLayout();
            this.tlpLastCheck.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblLastCheckNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLastCheckNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCheckAmount)).BeginInit();
            this.pvYTDSummary.SuspendLayout();
            this.tlpYTD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnHistoryReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnW2Preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYTDHistory)).BeginInit();
            this.grpYTDHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvYTDHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvYTDHistory.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYTDSummary)).BeginInit();
            this.grpYTDSummary.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblYTDHeader)).BeginInit();
            this.pvPayRatesTaxes.SuspendLayout();
            this.tlpPayRatesTaxes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpPayRates)).BeginInit();
            this.grpPayRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPayRates)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPayRates.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpTaxInfo)).BeginInit();
            this.grpTaxInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvTaxInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTaxInfo.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpW2Info)).BeginInit();
            this.grpW2Info.SuspendLayout();
            this.tlpW2Info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkThirdPartySickPay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkRetirementPlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkStatutoryEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAdditionalShelter)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOtherDependents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseNewW4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseW4Step2c)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOtherIncome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblQualifyingChildren)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOvertimeCode)).BeginInit();
            this.pvBenefitsDeductions.SuspendLayout();
            this.tlpBenefitsDeductions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnBenefitsDeductionsReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddNewRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblBenefitsDeductionsHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pvSubBenefitsDeductionsGarnishments)).BeginInit();
            this.pvSubBenefitsDeductionsGarnishments.SuspendLayout();
            this.pvSubBenefitsDeductions.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvBenefitsDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBenefitsDeductions.MasterTemplate)).BeginInit();
            this.pvSubGarnishments.SuspendLayout();
            this.tlpSubGarnishments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGarnishmentsEmployeeInformaiton)).BeginInit();
            this.grpGarnishmentsEmployeeInformaiton.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblMaximumGarnishment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblExemptionMultiple)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblMaxPercentInArrears)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblMinimumWage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkInArrears)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGarnishments)).BeginInit();
            this.grpGarnishments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvGarnishments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGarnishments.MasterTemplate)).BeginInit();
            this.pvLeave.SuspendLayout();
            this.tlpLeave.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpLeaveAttachedCodes)).BeginInit();
            this.grpLeaveAttachedCodes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveAttachedCodes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveAttachedCodes.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLeaveTotals)).BeginInit();
            this.grpLeaveTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveTotals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveTotals.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeaveHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeaveReport)).BeginInit();
            this.pvDirectDeposit.SuspendLayout();
            this.tlpDirectDeposit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDirectDepositHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDirectDepositReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox4)).BeginInit();
            this.radGroupBox4.SuspendLayout();
            this.tlpDirectDepositInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDirectDeposit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDirectDeposit.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddDDRow)).BeginInit();
            this.pvNotes.SuspendLayout();
            this.pvAttachments.SuspendLayout();
            this.pvUDFs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpPrimary
            // 
            this.tlpPrimary.AutoSize = true;
            this.tlpPrimary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpPrimary.BackColor = System.Drawing.Color.Transparent;
            this.tlpPrimary.ColumnCount = 2;
            this.tlpPrimary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrimary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tlpPrimary.Controls.Add(this.tlpHeaderSection, 0, 1);
            this.tlpPrimary.Controls.Add(this.cmFormHeader, 0, 0);
            this.tlpPrimary.Controls.Add(this.ucButtonCommonNine, 1, 1);
            this.tlpPrimary.Controls.Add(this.pvPrimary, 0, 2);
            this.tlpPrimary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrimary.Location = new System.Drawing.Point(0, 0);
            this.tlpPrimary.Name = "tlpPrimary";
            this.tlpPrimary.RowCount = 3;
            this.tlpPrimary.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrimary.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrimary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrimary.Size = new System.Drawing.Size(989, 675);
            this.tlpPrimary.TabIndex = 0;
            // 
            // tlpHeaderSection
            // 
            this.tlpHeaderSection.AutoSize = true;
            this.tlpHeaderSection.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpHeaderSection.ColumnCount = 10;
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpHeaderSection.Controls.Add(this.chkUseTSheetsToAdjustHours, 2, 3);
            this.tlpHeaderSection.Controls.Add(this.lblEmployeeEditable, 2, 4);
            this.tlpHeaderSection.Controls.Add(this.ddlFilingStatus, 6, 2);
            this.tlpHeaderSection.Controls.Add(this.lblFilingStatus, 5, 2);
            this.tlpHeaderSection.Controls.Add(this.txtSuffix, 3, 1);
            this.tlpHeaderSection.Controls.Add(this.txtLastName, 2, 1);
            this.tlpHeaderSection.Controls.Add(this.lblEmployeeNumber, 1, 0);
            this.tlpHeaderSection.Controls.Add(this.lblEmployeeName, 1, 1);
            this.tlpHeaderSection.Controls.Add(this.cmEmployeeNumber, 2, 0);
            this.tlpHeaderSection.Controls.Add(this.txtFirstName, 2, 2);
            this.tlpHeaderSection.Controls.Add(this.txtMI, 3, 2);
            this.tlpHeaderSection.Controls.Add(this.lblSSN, 5, 0);
            this.tlpHeaderSection.Controls.Add(this.lblDepartment, 5, 1);
            this.tlpHeaderSection.Controls.Add(this.cmDepartment, 6, 1);
            this.tlpHeaderSection.Controls.Add(this.pbEmployeeImage, 9, 0);
            this.tlpHeaderSection.Controls.Add(this.txtSSN, 6, 0);
            this.tlpHeaderSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderSection.Location = new System.Drawing.Point(0, 60);
            this.tlpHeaderSection.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderSection.Name = "tlpHeaderSection";
            this.tlpHeaderSection.RowCount = 5;
            this.tlpHeaderSection.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderSection.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderSection.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderSection.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderSection.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderSection.Size = new System.Drawing.Size(885, 123);
            this.tlpHeaderSection.TabIndex = 0;
            // 
            // chkUseTSheetsToAdjustHours
            // 
            this.chkUseTSheetsToAdjustHours.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseTSheetsToAdjustHours.Location = new System.Drawing.Point(124, 81);
            this.chkUseTSheetsToAdjustHours.Name = "chkUseTSheetsToAdjustHours";
            this.chkUseTSheetsToAdjustHours.Size = new System.Drawing.Size(187, 16);
            this.chkUseTSheetsToAdjustHours.TabIndex = 45;
            this.chkUseTSheetsToAdjustHours.Tag = "IDS_PR_USE_QUICKBOOKS_TIME_TOADJUSTHOURS";
            this.chkUseTSheetsToAdjustHours.Text = "Use only TSheets to adjust hours";
            this.chkUseTSheetsToAdjustHours.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkUseTSheetsToAdjustHours_ToggleStateChanged);
            // 
            // lblEmployeeEditable
            // 
            this.tlpHeaderSection.SetColumnSpan(this.lblEmployeeEditable, 4);
            this.lblEmployeeEditable.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblEmployeeEditable.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeEditable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblEmployeeEditable.Location = new System.Drawing.Point(124, 103);
            this.lblEmployeeEditable.Name = "lblEmployeeEditable";
            this.lblEmployeeEditable.Size = new System.Drawing.Size(349, 17);
            this.lblEmployeeEditable.TabIndex = 44;
            this.lblEmployeeEditable.Tag = "IDS_EMPLOYEE_CANNOT_BE_EDITED";
            this.lblEmployeeEditable.Text = "*This employee is in an active batch and cannot be edited.";
            this.lblEmployeeEditable.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmployeeEditable.Visible = false;
            // 
            // ddlFilingStatus
            // 
            this.ddlFilingStatus.AutoSize = false;
            this.tlpHeaderSection.SetColumnSpan(this.ddlFilingStatus, 2);
            this.ddlFilingStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ddlFilingStatus.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.ddlFilingStatus.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlFilingStatus.Location = new System.Drawing.Point(489, 55);
            this.ddlFilingStatus.Name = "ddlFilingStatus";
            this.ddlFilingStatus.Size = new System.Drawing.Size(187, 20);
            this.ddlFilingStatus.TabIndex = 43;
            // 
            // lblFilingStatus
            // 
            this.lblFilingStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblFilingStatus.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilingStatus.Location = new System.Drawing.Point(414, 55);
            this.lblFilingStatus.Name = "lblFilingStatus";
            this.lblFilingStatus.Size = new System.Drawing.Size(69, 20);
            this.lblFilingStatus.TabIndex = 11;
            this.lblFilingStatus.Tag = "IDS_FILING_STATUS";
            this.lblFilingStatus.Text = "Filing Status";
            this.lblFilingStatus.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSuffix
            // 
            this.txtSuffix.AutoSize = false;
            this.txtSuffix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSuffix.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSuffix.Location = new System.Drawing.Point(344, 29);
            this.txtSuffix.MaxLength = 4;
            this.txtSuffix.Name = "txtSuffix";
            this.txtSuffix.NullText = "Suffix";
            this.txtSuffix.Size = new System.Drawing.Size(44, 20);
            this.txtSuffix.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.AutoSize = false;
            this.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.Location = new System.Drawing.Point(124, 29);
            this.txtLastName.MaxLength = 22;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.NullText = "Last Name";
            this.txtLastName.Size = new System.Drawing.Size(214, 20);
            this.txtLastName.TabIndex = 3;
            this.txtLastName.Text = "Last Name";
            // 
            // lblEmployeeNumber
            // 
            this.lblEmployeeNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmployeeNumber.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeNumber.Location = new System.Drawing.Point(18, 3);
            this.lblEmployeeNumber.Name = "lblEmployeeNumber";
            this.lblEmployeeNumber.Size = new System.Drawing.Size(100, 20);
            this.lblEmployeeNumber.TabIndex = 0;
            this.lblEmployeeNumber.Tag = "IDS_EMPLOYEE_NUMBER";
            this.lblEmployeeNumber.Text = "Employee Number";
            this.lblEmployeeNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmployeeName
            // 
            this.lblEmployeeName.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblEmployeeName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeName.Location = new System.Drawing.Point(28, 29);
            this.lblEmployeeName.Name = "lblEmployeeName";
            this.lblEmployeeName.Size = new System.Drawing.Size(90, 20);
            this.lblEmployeeName.TabIndex = 2;
            this.lblEmployeeName.Tag = "IDS_EMPLOYEE_NAME";
            this.lblEmployeeName.Text = "Employee Name";
            this.lblEmployeeName.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmEmployeeNumber
            // 
            this.cmEmployeeNumber.AutoFill.AutoFillKeyField = "strEmployee";
            this.cmEmployeeNumber.AutoFill.AutoFillName = "PR_Master";
            this.cmEmployeeNumber.AutoFill.KeyFieldOnForm = true;
            this.cmEmployeeNumber.AutoFill.LabelCaption = this.lblEmployeeNumber;
            this.cmEmployeeNumber.AutoFill.LookupID = "LKP_PR_EMPLOYEE";
            this.cmEmployeeNumber.AutoFill.MaxLength = 25;
            this.cmEmployeeNumber.AutoFill.SkipValidation = false;
            this.cmEmployeeNumber.BackColor = System.Drawing.Color.Transparent;
            this.cmEmployeeNumber.CausesValidation = false;
            this.tlpHeaderSection.SetColumnSpan(this.cmEmployeeNumber, 2);
            this.cmEmployeeNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmEmployeeNumber.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmEmployeeNumber.KeyFieldOnForm = true;
            this.cmEmployeeNumber.Location = new System.Drawing.Point(124, 3);
            this.cmEmployeeNumber.MaximumSize = new System.Drawing.Size(0, 18);
            this.cmEmployeeNumber.MinimumSize = new System.Drawing.Size(0, 20);
            this.cmEmployeeNumber.Name = "cmEmployeeNumber";
            this.cmEmployeeNumber.Size = new System.Drawing.Size(264, 20);
            this.cmEmployeeNumber.TabIndex = 1;
            this.cmEmployeeNumber.Enter += new System.EventHandler(this.cmEmployeeNumber_Enter);
            this.cmEmployeeNumber.Leave += new System.EventHandler(this.cmEmployeeNumber_Leave);
            //
            // txtFirstName
            // 
            this.txtFirstName.AutoSize = false;
            this.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFirstName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.Location = new System.Drawing.Point(124, 55);
            this.txtFirstName.MaxLength = 20;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.NullText = "First Name";
            this.txtFirstName.Size = new System.Drawing.Size(214, 20);
            this.txtFirstName.TabIndex = 5;
            // 
            // txtMI
            // 
            this.txtMI.AutoSize = false;
            this.txtMI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMI.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMI.Location = new System.Drawing.Point(344, 55);
            this.txtMI.MaxLength = 1;
            this.txtMI.Name = "txtMI";
            this.txtMI.NullText = "MI";
            this.txtMI.Size = new System.Drawing.Size(44, 20);
            this.txtMI.TabIndex = 6;
            this.txtMI.TextChanged += new System.EventHandler(this.txtMI_TextChanged);
            // 
            // lblSSN
            // 
            this.lblSSN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSSN.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSSN.Location = new System.Drawing.Point(414, 3);
            this.lblSSN.Name = "lblSSN";
            this.lblSSN.Size = new System.Drawing.Size(69, 20);
            this.lblSSN.TabIndex = 7;
            this.lblSSN.Tag = "IDS_SSN";
            this.lblSSN.Text = "SSN";
            this.lblSSN.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDepartment
            // 
            this.lblDepartment.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDepartment.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(418, 29);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(65, 20);
            this.lblDepartment.TabIndex = 9;
            this.lblDepartment.Tag = "IDS_DEPARTMENT | IDS_PROGRAM";
            this.lblDepartment.Text = "Department";
            this.lblDepartment.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmDepartment
            // 
            this.cmDepartment.AutoFill.AddViewFormClass = "CMPR32Forms.PRDepartmentCodes";
            this.cmDepartment.AutoFill.AutoFillKeyField = "strDepartmentCode";
            this.cmDepartment.AutoFill.AutoFillName = "PR_DepartmentCode";
            this.cmDepartment.AutoFill.EnableAddButton = true;
            this.cmDepartment.AutoFill.EnableViewButton = true;
            this.cmDepartment.AutoFill.LabelCaption = this.lblDepartment;
            this.cmDepartment.AutoFill.LookupID = "LKP_PR_DEPARTMENTCODES";
            this.cmDepartment.AutoFill.LookupTitleFund = "IDS_PROGRAM_CODE_LOOKUP";
            this.cmDepartment.AutoFill.MaxLength = 10;
            this.cmDepartment.AutoFill.SkipValidation = false;
            this.cmDepartment.BackColor = System.Drawing.Color.Transparent;
            this.cmDepartment.CausesValidation = false;
            this.tlpHeaderSection.SetColumnSpan(this.cmDepartment, 2);
            this.cmDepartment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmDepartment.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmDepartment.Location = new System.Drawing.Point(489, 29);
            this.cmDepartment.MinimumSize = new System.Drawing.Size(0, 20);
            this.cmDepartment.Name = "cmDepartment";
            this.cmDepartment.Size = new System.Drawing.Size(187, 20);
            this.cmDepartment.TabIndex = 10;
            // 
            // pbEmployeeImage
            // 
            this.pbEmployeeImage.BackColor = System.Drawing.Color.White;
            this.pbEmployeeImage.Location = new System.Drawing.Point(738, 3);
            this.pbEmployeeImage.Name = "pbEmployeeImage";
            this.tlpHeaderSection.SetRowSpan(this.pbEmployeeImage, 5);
            this.pbEmployeeImage.Size = new System.Drawing.Size(144, 88);
            this.pbEmployeeImage.TabIndex = 14;
            this.pbEmployeeImage.TabStop = false;
            // 
            // txtSSN
            // 
            this.tlpHeaderSection.SetColumnSpan(this.txtSSN, 2);
            this.txtSSN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSSN.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtSSN.Location = new System.Drawing.Point(489, 3);
            this.txtSSN.MaxLength = 11;
            this.txtSSN.Name = "txtSSN";
            this.txtSSN.NullText = "Social Security Number";
            this.txtSSN.Size = new System.Drawing.Size(187, 20);
            this.txtSSN.TabIndex = 8;
            this.txtSSN.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSSN_KeyDown);
            this.txtSSN.Leave += new System.EventHandler(this.txtSSN_Leave);
            // 
            // cmFormHeader
            // 
            this.tlpPrimary.SetColumnSpan(this.cmFormHeader, 2);
            this.cmFormHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmFormHeader.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmFormHeader.Image = null;
            this.cmFormHeader.ImageResourceID = "Identification.ico";
            this.cmFormHeader.ImageSize = new System.Drawing.Size(32, 32);
            this.cmFormHeader.Location = new System.Drawing.Point(3, 3);
            this.cmFormHeader.Message = "Use this window to add, modify or track employee information.";
            this.cmFormHeader.MessageReplaceString = null;
            this.cmFormHeader.MessageResourceID = "IDS_PR_EMPLOYEE_MGMT_HEADER";
            this.cmFormHeader.Name = "cmFormHeader";
            this.cmFormHeader.Size = new System.Drawing.Size(983, 54);
            this.cmFormHeader.TabIndex = 1;
            this.cmFormHeader.TabStop = false;
            this.cmFormHeader.Tag = "IDS_PR_EMPLOYEE_MGMT_HEADER | Identification.ico";
            // 
            // ucButtonCommonNine
            // 
            this.ucButtonCommonNine.ButtonHeight = 0F;
            this.ucButtonCommonNine.ContainerControl = this;
            this.ucButtonCommonNine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucButtonCommonNine.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucButtonCommonNine.IncludeSpecial1 = false;
            this.ucButtonCommonNine.IncludeSpecial2 = false;
            this.ucButtonCommonNine.Location = new System.Drawing.Point(888, 63);
            this.ucButtonCommonNine.Name = "ucButtonCommonNine";
            this.tlpPrimary.SetRowSpan(this.ucButtonCommonNine, 2);
            this.ucButtonCommonNine.Size = new System.Drawing.Size(98, 609);
            this.ucButtonCommonNine.Special1Caption = "Special1";
            this.ucButtonCommonNine.Special2Caption = "Special2";
            this.ucButtonCommonNine.TabIndex = 4;
            this.ucButtonCommonNine.EditMe += new System.EventHandler<System.EventArgs>(this.ucButtonCommonNine_EditMe);
            this.ucButtonCommonNine.PrintMe += new System.EventHandler<System.EventArgs>(this.ucButtonCommonNine_PrintMe);
            // 
            // pvPrimary
            // 
            this.pvPrimary.Controls.Add(this.pvGeneralInformation);
            this.pvPrimary.Controls.Add(this.pvYTDSummary);
            this.pvPrimary.Controls.Add(this.pvPayRatesTaxes);
            this.pvPrimary.Controls.Add(this.pvBenefitsDeductions);
            this.pvPrimary.Controls.Add(this.pvLeave);
            this.pvPrimary.Controls.Add(this.pvDirectDeposit);
            this.pvPrimary.Controls.Add(this.pvNotes);
            this.pvPrimary.Controls.Add(this.pvAttachments);
            this.pvPrimary.Controls.Add(this.pvUDFs);
            this.pvPrimary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvPrimary.Font = new System.Drawing.Font("Arial", 8.25F);
            this.pvPrimary.Location = new System.Drawing.Point(3, 186);
            this.pvPrimary.Name = "pvPrimary";
            this.pvPrimary.SelectedPage = this.pvPayRatesTaxes;
            this.pvPrimary.Size = new System.Drawing.Size(879, 486);
            this.pvPrimary.TabIndex = 3;
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.pvPrimary.GetChildAt(0))).StripButtons = Telerik.WinControls.UI.StripViewButtons.Scroll;
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.pvPrimary.GetChildAt(0))).ShowItemCloseButton = false;
            ((Telerik.WinControls.UI.RadPageViewStripButtonElement)(this.pvPrimary.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(3))).Visibility = Telerik.WinControls.ElementVisibility.Collapsed;
            // 
            // pvGeneralInformation
            // 
            this.pvGeneralInformation.Controls.Add(this.tlpGeneralInfo);
            this.pvGeneralInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvGeneralInformation.ItemSize = new System.Drawing.SizeF(128F, 28F);
            this.pvGeneralInformation.Location = new System.Drawing.Point(11, 37);
            this.pvGeneralInformation.Name = "pvGeneralInformation";
            this.pvGeneralInformation.Size = new System.Drawing.Size(857, 431);
            this.pvGeneralInformation.Tag = "IDS_GENERAL_INFORMATION";
            this.pvGeneralInformation.Text = "General Information";
            // 
            // tlpGeneralInfo
            // 
            this.tlpGeneralInfo.ColumnCount = 2;
            this.tlpGeneralInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.51852F));
            this.tlpGeneralInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.48148F));
            this.tlpGeneralInfo.Controls.Add(this.pnlEmployeeInformation, 0, 0);
            this.tlpGeneralInfo.Controls.Add(this.pnlPayInformation, 1, 0);
            this.tlpGeneralInfo.Controls.Add(this.pnlLastCheckInformation, 1, 1);
            this.tlpGeneralInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGeneralInfo.Location = new System.Drawing.Point(0, 0);
            this.tlpGeneralInfo.Name = "tlpGeneralInfo";
            this.tlpGeneralInfo.RowCount = 2;
            this.tlpGeneralInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 59.47368F));
            this.tlpGeneralInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.52632F));
            this.tlpGeneralInfo.Size = new System.Drawing.Size(857, 431);
            this.tlpGeneralInfo.TabIndex = 0;
            // 
            // pnlEmployeeInformation
            // 
            this.pnlEmployeeInformation.BackColor = System.Drawing.Color.Transparent;
            this.pnlEmployeeInformation.Controls.Add(this.grpEmployeeInformation);
            this.pnlEmployeeInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmployeeInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlEmployeeInformation.Location = new System.Drawing.Point(3, 3);
            this.pnlEmployeeInformation.Name = "pnlEmployeeInformation";
            this.tlpGeneralInfo.SetRowSpan(this.pnlEmployeeInformation, 2);
            this.pnlEmployeeInformation.Size = new System.Drawing.Size(529, 425);
            this.pnlEmployeeInformation.TabIndex = 0;
            // 
            // grpEmployeeInformation
            // 
            this.grpEmployeeInformation.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpEmployeeInformation.BackColor = System.Drawing.Color.Transparent;
            this.grpEmployeeInformation.Controls.Add(this.tlpEmployeeInfo);
            this.grpEmployeeInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEmployeeInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpEmployeeInformation.HeaderText = "Employee Information";
            this.grpEmployeeInformation.Location = new System.Drawing.Point(0, 0);
            this.grpEmployeeInformation.Name = "grpEmployeeInformation";
            this.grpEmployeeInformation.Size = new System.Drawing.Size(529, 425);
            this.grpEmployeeInformation.TabIndex = 0;
            this.grpEmployeeInformation.Tag = "IDS_EMPLOYEE_INFO";
            this.grpEmployeeInformation.Text = "Employee Information";
            // 
            // tlpEmployeeInfo
            // 
            this.tlpEmployeeInfo.ColumnCount = 5;
            this.tlpEmployeeInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEmployeeInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpEmployeeInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpEmployeeInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEmployeeInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpEmployeeInfo.Controls.Add(this.txtbytStatusType, 3, 9);
            this.tlpEmployeeInfo.Controls.Add(this.txtEmergencyPhone, 4, 11);
            this.tlpEmployeeInfo.Controls.Add(this.txtCellNumber, 4, 6);
            this.tlpEmployeeInfo.Controls.Add(this.lblStatus, 0, 9);
            this.tlpEmployeeInfo.Controls.Add(this.lblPhoneNbr, 0, 6);
            this.tlpEmployeeInfo.Controls.Add(this.lblTerminationDate, 3, 8);
            this.tlpEmployeeInfo.Controls.Add(this.lblEmergencyPhoneNbr, 3, 11);
            this.tlpEmployeeInfo.Controls.Add(this.txtCountry, 4, 5);
            this.tlpEmployeeInfo.Controls.Add(this.lblCountry, 3, 5);
            this.tlpEmployeeInfo.Controls.Add(this.lblEmergencyContact, 0, 11);
            this.tlpEmployeeInfo.Controls.Add(this.lblNameUsed, 0, 0);
            this.tlpEmployeeInfo.Controls.Add(this.txtNameUsed, 1, 0);
            this.tlpEmployeeInfo.Controls.Add(this.lblTitle, 0, 1);
            this.tlpEmployeeInfo.Controls.Add(this.txtPosition, 1, 1);
            this.tlpEmployeeInfo.Controls.Add(this.lblAddress1, 0, 2);
            this.tlpEmployeeInfo.Controls.Add(this.txtAddress1, 1, 2);
            this.tlpEmployeeInfo.Controls.Add(this.lblAddress2, 0, 3);
            this.tlpEmployeeInfo.Controls.Add(this.txtAddress2, 1, 3);
            this.tlpEmployeeInfo.Controls.Add(this.lblCity, 0, 4);
            this.tlpEmployeeInfo.Controls.Add(this.txtCity, 1, 4);
            this.tlpEmployeeInfo.Controls.Add(this.lblState, 3, 4);
            this.tlpEmployeeInfo.Controls.Add(this.txtState, 4, 4);
            this.tlpEmployeeInfo.Controls.Add(this.lblZIP, 0, 5);
            this.tlpEmployeeInfo.Controls.Add(this.lblCellNumber, 3, 6);
            this.tlpEmployeeInfo.Controls.Add(this.lblBirthDate, 0, 7);
            this.tlpEmployeeInfo.Controls.Add(this.lblSeniorityDate, 0, 8);
            this.tlpEmployeeInfo.Controls.Add(this.lblHireDate, 3, 7);
            this.tlpEmployeeInfo.Controls.Add(this.lblEmail, 0, 10);
            this.tlpEmployeeInfo.Controls.Add(this.txtEmail, 1, 10);
            this.tlpEmployeeInfo.Controls.Add(this.txtZipMasked, 1, 5);
            this.tlpEmployeeInfo.Controls.Add(this.txtEmergencyContact, 1, 11);
            this.tlpEmployeeInfo.Controls.Add(this.txtStatusCode, 1, 9);
            this.tlpEmployeeInfo.Controls.Add(this.txtPhoneNumber, 1, 6);
            this.tlpEmployeeInfo.Controls.Add(this.dtpTerminationDate, 4, 8);
            this.tlpEmployeeInfo.Controls.Add(this.dtpBirthDate, 1, 7);
            this.tlpEmployeeInfo.Controls.Add(this.dtpSeniorityDate, 1, 8);
            this.tlpEmployeeInfo.Controls.Add(this.dtpHireDate, 4, 7);
            this.tlpEmployeeInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEmployeeInfo.Location = new System.Drawing.Point(2, 18);
            this.tlpEmployeeInfo.Name = "tlpEmployeeInfo";
            this.tlpEmployeeInfo.RowCount = 13;
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEmployeeInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpEmployeeInfo.Size = new System.Drawing.Size(525, 405);
            this.tlpEmployeeInfo.TabIndex = 0;
            // 
            // txtbytStatusType
            // 
            this.txtbytStatusType.AutoSize = false;
            this.txtbytStatusType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbytStatusType.Location = new System.Drawing.Point(292, 241);
            this.txtbytStatusType.MaxLength = 20;
            this.txtbytStatusType.Name = "txtbytStatusType";
            this.txtbytStatusType.Size = new System.Drawing.Size(112, 20);
            this.txtbytStatusType.TabIndex = 36;
            this.txtbytStatusType.Visible = false;
            this.txtbytStatusType.TextChanged += new System.EventHandler(this.txtbytStatusType_TextChanged);
            // 
            // txtEmergencyPhone
            // 
            this.txtEmergencyPhone.AutoSize = false;
            this.txtEmergencyPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmergencyPhone.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtEmergencyPhone.Location = new System.Drawing.Point(410, 293);
            this.txtEmergencyPhone.Mask = "(000) 000-0000";
            this.txtEmergencyPhone.MaskType = Telerik.WinControls.UI.MaskType.Standard;
            this.txtEmergencyPhone.Name = "txtEmergencyPhone";
            this.txtEmergencyPhone.Size = new System.Drawing.Size(112, 20);
            this.txtEmergencyPhone.TabIndex = 35;
            this.txtEmergencyPhone.TabStop = false;
            this.txtEmergencyPhone.Text = "(___) ___-____";
            this.txtEmergencyPhone.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // txtCellNumber
            // 
            this.txtCellNumber.AutoSize = false;
            this.txtCellNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCellNumber.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtCellNumber.Location = new System.Drawing.Point(410, 159);
            this.txtCellNumber.Mask = "(000) 000-0000";
            this.txtCellNumber.MaskType = Telerik.WinControls.UI.MaskType.Standard;
            this.txtCellNumber.Name = "txtCellNumber";
            this.txtCellNumber.Size = new System.Drawing.Size(112, 20);
            this.txtCellNumber.TabIndex = 19;
            this.txtCellNumber.TabStop = false;
            this.txtCellNumber.Text = "(___) ___-____";
            this.txtCellNumber.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(68, 241);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(38, 20);
            this.lblStatus.TabIndex = 28;
            this.lblStatus.Tag = "IDS_STATUS";
            this.lblStatus.Text = "Status";
            this.lblStatus.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPhoneNbr
            // 
            this.lblPhoneNbr.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblPhoneNbr.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNbr.Location = new System.Drawing.Point(26, 159);
            this.lblPhoneNbr.Name = "lblPhoneNbr";
            this.lblPhoneNbr.Size = new System.Drawing.Size(80, 20);
            this.lblPhoneNbr.TabIndex = 16;
            this.lblPhoneNbr.Tag = "IDS_PHONE_NBR";
            this.lblPhoneNbr.Text = "Phone number";
            this.lblPhoneNbr.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTerminationDate
            // 
            this.lblTerminationDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTerminationDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTerminationDate.Location = new System.Drawing.Point(313, 213);
            this.lblTerminationDate.Name = "lblTerminationDate";
            this.lblTerminationDate.Size = new System.Drawing.Size(91, 22);
            this.lblTerminationDate.TabIndex = 26;
            this.lblTerminationDate.Tag = "IDS_TERMINATION_DATE";
            this.lblTerminationDate.Text = "Termination date";
            this.lblTerminationDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmergencyPhoneNbr
            // 
            this.lblEmergencyPhoneNbr.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblEmergencyPhoneNbr.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmergencyPhoneNbr.Location = new System.Drawing.Point(324, 293);
            this.lblEmergencyPhoneNbr.Name = "lblEmergencyPhoneNbr";
            this.lblEmergencyPhoneNbr.Size = new System.Drawing.Size(80, 20);
            this.lblEmergencyPhoneNbr.TabIndex = 34;
            this.lblEmergencyPhoneNbr.Tag = "IDS_PHONE_NBR";
            this.lblEmergencyPhoneNbr.Text = "Phone number";
            this.lblEmergencyPhoneNbr.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCountry
            // 
            this.txtCountry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCountry.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCountry.Location = new System.Drawing.Point(410, 133);
            this.txtCountry.MaxLength = 20;
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.NullText = "United States";
            this.txtCountry.Size = new System.Drawing.Size(112, 20);
            this.txtCountry.TabIndex = 15;
            // 
            // lblCountry
            // 
            this.lblCountry.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCountry.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.Location = new System.Drawing.Point(358, 133);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(46, 20);
            this.lblCountry.TabIndex = 14;
            this.lblCountry.Tag = "IDS_COUNTRY";
            this.lblCountry.Text = "Country";
            this.lblCountry.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmergencyContact
            // 
            this.lblEmergencyContact.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblEmergencyContact.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmergencyContact.Location = new System.Drawing.Point(3, 293);
            this.lblEmergencyContact.Name = "lblEmergencyContact";
            this.lblEmergencyContact.Size = new System.Drawing.Size(103, 20);
            this.lblEmergencyContact.TabIndex = 32;
            this.lblEmergencyContact.Tag = "IDS_EMERGENCY_CONTACT";
            this.lblEmergencyContact.Text = "Emergency contact";
            this.lblEmergencyContact.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNameUsed
            // 
            this.lblNameUsed.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblNameUsed.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameUsed.Location = new System.Drawing.Point(40, 3);
            this.lblNameUsed.Name = "lblNameUsed";
            this.lblNameUsed.Size = new System.Drawing.Size(66, 20);
            this.lblNameUsed.TabIndex = 0;
            this.lblNameUsed.Tag = "IDS_NAME_USED";
            this.lblNameUsed.Text = "Name Used";
            this.lblNameUsed.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNameUsed
            // 
            this.txtNameUsed.AutoSize = false;
            this.tlpEmployeeInfo.SetColumnSpan(this.txtNameUsed, 4);
            this.txtNameUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNameUsed.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameUsed.Location = new System.Drawing.Point(112, 3);
            this.txtNameUsed.MaxLength = 50;
            this.txtNameUsed.Name = "txtNameUsed";
            this.txtNameUsed.Size = new System.Drawing.Size(410, 20);
            this.txtNameUsed.TabIndex = 1;
            this.txtNameUsed.Enter += new System.EventHandler(this.txtNameUsed_Enter);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(60, 29);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(46, 20);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Tag = "IDS_POSITION";
            this.lblTitle.Text = "Position";
            this.lblTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPosition
            // 
            this.txtPosition.AutoSize = false;
            this.tlpEmployeeInfo.SetColumnSpan(this.txtPosition, 4);
            this.txtPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPosition.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPosition.Location = new System.Drawing.Point(112, 29);
            this.txtPosition.MaxLength = 50;
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(410, 20);
            this.txtPosition.TabIndex = 3;
            // 
            // lblAddress1
            // 
            this.lblAddress1.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAddress1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress1.Location = new System.Drawing.Point(49, 55);
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.Size = new System.Drawing.Size(57, 20);
            this.lblAddress1.TabIndex = 4;
            this.lblAddress1.Tag = "IDS_ADDRESS1";
            this.lblAddress1.Text = "Address 1";
            this.lblAddress1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAddress1
            // 
            this.txtAddress1.AutoSize = false;
            this.tlpEmployeeInfo.SetColumnSpan(this.txtAddress1, 4);
            this.txtAddress1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress1.Location = new System.Drawing.Point(112, 55);
            this.txtAddress1.MaxLength = 50;
            this.txtAddress1.Name = "txtAddress1";
            this.txtAddress1.Size = new System.Drawing.Size(410, 20);
            this.txtAddress1.TabIndex = 5;
            // 
            // lblAddress2
            // 
            this.lblAddress2.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAddress2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress2.Location = new System.Drawing.Point(49, 81);
            this.lblAddress2.Name = "lblAddress2";
            this.lblAddress2.Size = new System.Drawing.Size(57, 20);
            this.lblAddress2.TabIndex = 6;
            this.lblAddress2.Tag = "IDS_ADDRESS2";
            this.lblAddress2.Text = "Address 2";
            this.lblAddress2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAddress2
            // 
            this.txtAddress2.AutoSize = false;
            this.tlpEmployeeInfo.SetColumnSpan(this.txtAddress2, 4);
            this.txtAddress2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress2.Location = new System.Drawing.Point(112, 81);
            this.txtAddress2.MaxLength = 50;
            this.txtAddress2.Name = "txtAddress2";
            this.txtAddress2.Size = new System.Drawing.Size(410, 20);
            this.txtAddress2.TabIndex = 7;
            // 
            // lblCity
            // 
            this.lblCity.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCity.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCity.Location = new System.Drawing.Point(80, 107);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(26, 20);
            this.lblCity.TabIndex = 8;
            this.lblCity.Tag = "IDS_CITY";
            this.lblCity.Text = "City";
            this.lblCity.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCity
            // 
            this.txtCity.AutoSize = false;
            this.txtCity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCity.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtCity.Location = new System.Drawing.Point(112, 107);
            this.txtCity.MaxLength = 20;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(112, 20);
            this.txtCity.TabIndex = 9;
            // 
            // lblState
            // 
            this.lblState.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblState.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblState.Location = new System.Drawing.Point(371, 107);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(33, 20);
            this.lblState.TabIndex = 10;
            this.lblState.Tag = "IDS_STATE";
            this.lblState.Text = "State";
            this.lblState.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtState
            // 
            this.txtState.AutoSize = false;
            this.txtState.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtState.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtState.Location = new System.Drawing.Point(410, 107);
            this.txtState.MaxLength = 2;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(112, 20);
            this.txtState.TabIndex = 11;
            // 
            // lblZIP
            // 
            this.lblZIP.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblZIP.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblZIP.Location = new System.Drawing.Point(54, 133);
            this.lblZIP.Name = "lblZIP";
            this.lblZIP.Size = new System.Drawing.Size(52, 20);
            this.lblZIP.TabIndex = 12;
            this.lblZIP.Tag = "IDS_ZIP_CODE";
            this.lblZIP.Text = "Zip Code";
            this.lblZIP.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCellNumber
            // 
            this.lblCellNumber.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCellNumber.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCellNumber.Location = new System.Drawing.Point(344, 159);
            this.lblCellNumber.Name = "lblCellNumber";
            this.lblCellNumber.Size = new System.Drawing.Size(60, 20);
            this.lblCellNumber.TabIndex = 18;
            this.lblCellNumber.Tag = "IDS_CELL_NBR";
            this.lblCellNumber.Text = "Cell phone";
            this.lblCellNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblBirthDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBirthDate.Location = new System.Drawing.Point(51, 185);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(55, 22);
            this.lblBirthDate.TabIndex = 20;
            this.lblBirthDate.Tag = "IDS_BIRTH_DATE";
            this.lblBirthDate.Text = "Birth date";
            this.lblBirthDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSeniorityDate
            // 
            this.lblSeniorityDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSeniorityDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeniorityDate.Location = new System.Drawing.Point(31, 213);
            this.lblSeniorityDate.Name = "lblSeniorityDate";
            this.lblSeniorityDate.Size = new System.Drawing.Size(75, 22);
            this.lblSeniorityDate.TabIndex = 24;
            this.lblSeniorityDate.Tag = "IDS_SENIORITY_DATE";
            this.lblSeniorityDate.Text = "Seniority date";
            this.lblSeniorityDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHireDate
            // 
            this.lblHireDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHireDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHireDate.Location = new System.Drawing.Point(352, 185);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(52, 22);
            this.lblHireDate.TabIndex = 22;
            this.lblHireDate.Tag = "IDS_HIRE_DATE";
            this.lblHireDate.Text = "Hire date";
            this.lblHireDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmail
            // 
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblEmail.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(72, 267);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(34, 20);
            this.lblEmail.TabIndex = 30;
            this.lblEmail.Tag = "IDS_EMAIL";
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEmail
            // 
            this.txtEmail.AutoSize = false;
            this.tlpEmployeeInfo.SetColumnSpan(this.txtEmail, 4);
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(112, 267);
            this.txtEmail.MaxLength = 255;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(410, 20);
            this.txtEmail.TabIndex = 31;
            this.txtEmail.WordWrap = false;
            // 
            // txtZipMasked
            // 
            this.txtZipMasked.CausesValidation = false;
            this.txtZipMasked.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtZipMasked.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtZipMasked.Location = new System.Drawing.Point(112, 133);
            this.txtZipMasked.Name = "txtZipMasked";
            this.txtZipMasked.Size = new System.Drawing.Size(112, 20);
            this.txtZipMasked.TabIndex = 13;
            this.txtZipMasked.TabStop = false;
            // 
            // txtEmergencyContact
            // 
            this.txtEmergencyContact.AutoSize = false;
            this.txtEmergencyContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmergencyContact.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtEmergencyContact.Location = new System.Drawing.Point(112, 293);
            this.txtEmergencyContact.MaxLength = 50;
            this.txtEmergencyContact.Name = "txtEmergencyContact";
            this.txtEmergencyContact.Size = new System.Drawing.Size(112, 20);
            this.txtEmergencyContact.TabIndex = 33;
            this.txtEmergencyContact.WordWrap = false;
            // 
            // txtStatusCode
            // 
            this.txtStatusCode.AutoFill.AddViewFormClass = "CMPR32Forms.PRStatusCodes";
            this.txtStatusCode.AutoFill.AutoFillKeyField = "strStatusCode";
            this.txtStatusCode.AutoFill.AutoFillName = "PR_StatusCode";
            this.txtStatusCode.AutoFill.EnableAddButton = true;
            this.txtStatusCode.AutoFill.EnableViewButton = true;
            this.txtStatusCode.AutoFill.FetchRecord = true;
            this.txtStatusCode.AutoFill.LabelCaption = this.lblStatus;
            this.txtStatusCode.AutoFill.LookupID = "LKP_PR_STATUS_CODES";
            this.txtStatusCode.AutoFill.MaxLength = 10;
            this.txtStatusCode.AutoFill.SkipValidation = false;
            this.txtStatusCode.CausesValidation = false;
            this.txtStatusCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStatusCode.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatusCode.Location = new System.Drawing.Point(112, 241);
            this.txtStatusCode.MinimumSize = new System.Drawing.Size(50, 18);
            this.txtStatusCode.Name = "txtStatusCode";
            this.txtStatusCode.Size = new System.Drawing.Size(112, 20);
            this.txtStatusCode.TabIndex = 29;
            this.txtStatusCode.Leave += new System.EventHandler(this.txtStatusCode_Leave);
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.AutoSize = false;
            this.txtPhoneNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhoneNumber.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtPhoneNumber.Location = new System.Drawing.Point(112, 159);
            this.txtPhoneNumber.Mask = "(000) 000-0000";
            this.txtPhoneNumber.MaskType = Telerik.WinControls.UI.MaskType.Standard;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(112, 20);
            this.txtPhoneNumber.TabIndex = 17;
            this.txtPhoneNumber.TabStop = false;
            this.txtPhoneNumber.Text = "(___) ___-____";
            this.txtPhoneNumber.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // dtpTerminationDate
            // 
            this.dtpTerminationDate.AllowNullDate = true;
            this.dtpTerminationDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTerminationDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTerminationDate.IsDateRequired = false;
            this.dtpTerminationDate.IsMaxDate_FiscalEnd = false;
            this.dtpTerminationDate.IsMinDate_FiscalStart = false;
            this.dtpTerminationDate.Location = new System.Drawing.Point(410, 213);
            this.dtpTerminationDate.MinimumSize = new System.Drawing.Size(0, 22);
            this.dtpTerminationDate.Name = "dtpTerminationDate";
            this.dtpTerminationDate.Size = new System.Drawing.Size(112, 22);
            this.dtpTerminationDate.TabIndex = 27;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.AllowNullDate = true;
            this.dtpBirthDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpBirthDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBirthDate.IsDateRequired = false;
            this.dtpBirthDate.IsMaxDate_FiscalEnd = false;
            this.dtpBirthDate.IsMinDate_FiscalStart = false;
            this.dtpBirthDate.Location = new System.Drawing.Point(112, 185);
            this.dtpBirthDate.MinimumSize = new System.Drawing.Size(0, 22);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(112, 22);
            this.dtpBirthDate.TabIndex = 21;
            // 
            // dtpSeniorityDate
            // 
            this.dtpSeniorityDate.AllowNullDate = true;
            this.dtpSeniorityDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpSeniorityDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpSeniorityDate.IsDateRequired = false;
            this.dtpSeniorityDate.IsMaxDate_FiscalEnd = false;
            this.dtpSeniorityDate.IsMinDate_FiscalStart = false;
            this.dtpSeniorityDate.Location = new System.Drawing.Point(112, 213);
            this.dtpSeniorityDate.MinimumSize = new System.Drawing.Size(0, 22);
            this.dtpSeniorityDate.Name = "dtpSeniorityDate";
            this.dtpSeniorityDate.Size = new System.Drawing.Size(112, 22);
            this.dtpSeniorityDate.TabIndex = 25;
            // 
            // dtpHireDate
            // 
            this.dtpHireDate.AllowNullDate = true;
            this.dtpHireDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpHireDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHireDate.IsDateRequired = false;
            this.dtpHireDate.IsMaxDate_FiscalEnd = false;
            this.dtpHireDate.IsMinDate_FiscalStart = false;
            this.dtpHireDate.Location = new System.Drawing.Point(410, 185);
            this.dtpHireDate.MinimumSize = new System.Drawing.Size(0, 22);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(112, 22);
            this.dtpHireDate.TabIndex = 23;
            // 
            // pnlPayInformation
            // 
            this.pnlPayInformation.Controls.Add(this.grpPayInformation);
            this.pnlPayInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPayInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPayInformation.Location = new System.Drawing.Point(538, 3);
            this.pnlPayInformation.Name = "pnlPayInformation";
            this.pnlPayInformation.Size = new System.Drawing.Size(316, 250);
            this.pnlPayInformation.TabIndex = 1;
            // 
            // grpPayInformation
            // 
            this.grpPayInformation.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpPayInformation.BackColor = System.Drawing.Color.Transparent;
            this.grpPayInformation.Controls.Add(this.tlpPayInformation);
            this.grpPayInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPayInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic);
            this.grpPayInformation.HeaderText = "Pay Information";
            this.grpPayInformation.Location = new System.Drawing.Point(0, 0);
            this.grpPayInformation.Name = "grpPayInformation";
            this.grpPayInformation.Size = new System.Drawing.Size(316, 250);
            this.grpPayInformation.TabIndex = 0;
            this.grpPayInformation.Tag = "IDS_PAY_INFORMATION";
            this.grpPayInformation.Text = "Pay Information";
            // 
            // tlpPayInformation
            // 
            this.tlpPayInformation.ColumnCount = 3;
            this.tlpPayInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpPayInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpPayInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpPayInformation.Controls.Add(this.txtSiteLocation, 1, 5);
            this.tlpPayInformation.Controls.Add(this.lblSiteLocation, 0, 5);
            this.tlpPayInformation.Controls.Add(this.lblPaymentType, 0, 0);
            this.tlpPayInformation.Controls.Add(this.lblPayPeriod, 0, 1);
            this.tlpPayInformation.Controls.Add(this.lblLastRaise, 0, 3);
            this.tlpPayInformation.Controls.Add(this.lblCheckLocation, 0, 4);
            this.tlpPayInformation.Controls.Add(this.ddlPaymentType, 1, 0);
            this.tlpPayInformation.Controls.Add(this.ddlPayPeriod, 1, 1);
            this.tlpPayInformation.Controls.Add(this.txtCheckLocation, 1, 4);
            this.tlpPayInformation.Controls.Add(this.dtpLastRaise, 1, 3);
            this.tlpPayInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPayInformation.Location = new System.Drawing.Point(2, 18);
            this.tlpPayInformation.Name = "tlpPayInformation";
            this.tlpPayInformation.RowCount = 8;
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPayInformation.Size = new System.Drawing.Size(312, 230);
            this.tlpPayInformation.TabIndex = 0;
            // 
            // txtSiteLocation
            // 
            this.txtSiteLocation.AutoSize = false;
            this.txtSiteLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSiteLocation.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtSiteLocation.Location = new System.Drawing.Point(123, 109);
            this.txtSiteLocation.MaxLength = 15;
            this.txtSiteLocation.Name = "txtSiteLocation";
            this.txtSiteLocation.Size = new System.Drawing.Size(174, 20);
            this.txtSiteLocation.TabIndex = 10;
            // 
            // lblSiteLocation
            // 
            this.lblSiteLocation.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSiteLocation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSiteLocation.Location = new System.Drawing.Point(37, 109);
            this.lblSiteLocation.Name = "lblSiteLocation";
            this.lblSiteLocation.Size = new System.Drawing.Size(80, 20);
            this.lblSiteLocation.TabIndex = 9;
            this.lblSiteLocation.Tag = "IDS_SITE_LOCATION";
            this.lblSiteLocation.Text = "*Site Location*";
            this.lblSiteLocation.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPaymentType
            // 
            this.lblPaymentType.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblPaymentType.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentType.Location = new System.Drawing.Point(42, 3);
            this.lblPaymentType.Name = "lblPaymentType";
            this.lblPaymentType.Size = new System.Drawing.Size(75, 20);
            this.lblPaymentType.TabIndex = 1;
            this.lblPaymentType.Tag = "IDS_PAYMENT_TYPE";
            this.lblPaymentType.Text = "Payment type";
            this.lblPaymentType.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPayPeriod
            // 
            this.lblPayPeriod.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblPayPeriod.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayPeriod.Location = new System.Drawing.Point(38, 29);
            this.lblPayPeriod.Name = "lblPayPeriod";
            this.lblPayPeriod.Size = new System.Drawing.Size(79, 20);
            this.lblPayPeriod.TabIndex = 3;
            this.lblPayPeriod.Tag = "IDS_PAY_FREQUENCY";
            this.lblPayPeriod.Text = "Pay frequency";
            this.lblPayPeriod.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLastRaise
            // 
            this.lblLastRaise.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLastRaise.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastRaise.Location = new System.Drawing.Point(62, 55);
            this.lblLastRaise.Name = "lblLastRaise";
            this.lblLastRaise.Size = new System.Drawing.Size(55, 22);
            this.lblLastRaise.TabIndex = 5;
            this.lblLastRaise.Tag = "IDS_LAST_RAISE";
            this.lblLastRaise.Text = "Last raise";
            this.lblLastRaise.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCheckLocation
            // 
            this.lblCheckLocation.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCheckLocation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckLocation.Location = new System.Drawing.Point(24, 83);
            this.lblCheckLocation.Name = "lblCheckLocation";
            this.lblCheckLocation.Size = new System.Drawing.Size(93, 20);
            this.lblCheckLocation.TabIndex = 7;
            this.lblCheckLocation.Tag = "IDS_CHECK_LOCATION";
            this.lblCheckLocation.Text = "*Check Location*";
            this.lblCheckLocation.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ddlPaymentType
            // 
            this.ddlPaymentType.AutoSize = false;
            this.ddlPaymentType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ddlPaymentType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.ddlPaymentType.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlPaymentType.Location = new System.Drawing.Point(123, 3);
            this.ddlPaymentType.Name = "ddlPaymentType";
            this.ddlPaymentType.Size = new System.Drawing.Size(174, 20);
            this.ddlPaymentType.TabIndex = 2;
            // 
            // ddlPayPeriod
            // 
            this.ddlPayPeriod.AutoSize = false;
            this.ddlPayPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ddlPayPeriod.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.ddlPayPeriod.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlPayPeriod.Location = new System.Drawing.Point(123, 29);
            this.ddlPayPeriod.Name = "ddlPayPeriod";
            this.ddlPayPeriod.Size = new System.Drawing.Size(174, 20);
            this.ddlPayPeriod.TabIndex = 4;
            // 
            // txtCheckLocation
            // 
            this.txtCheckLocation.AutoSize = false;
            this.txtCheckLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCheckLocation.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtCheckLocation.Location = new System.Drawing.Point(123, 83);
            this.txtCheckLocation.MaxLength = 15;
            this.txtCheckLocation.Name = "txtCheckLocation";
            this.txtCheckLocation.Size = new System.Drawing.Size(174, 20);
            this.txtCheckLocation.TabIndex = 8;
            // 
            // dtpLastRaise
            // 
            this.dtpLastRaise.AllowNullDate = true;
            this.dtpLastRaise.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpLastRaise.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpLastRaise.IsDateRequired = false;
            this.dtpLastRaise.IsMaxDate_FiscalEnd = false;
            this.dtpLastRaise.IsMinDate_FiscalStart = false;
            this.dtpLastRaise.Location = new System.Drawing.Point(123, 55);
            this.dtpLastRaise.MinimumSize = new System.Drawing.Size(0, 22);
            this.dtpLastRaise.Name = "dtpLastRaise";
            this.dtpLastRaise.Size = new System.Drawing.Size(174, 22);
            this.dtpLastRaise.TabIndex = 6;
            // 
            // pnlLastCheckInformation
            // 
            this.pnlLastCheckInformation.Controls.Add(this.grpLastCheckInfo);
            this.pnlLastCheckInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLastCheckInformation.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlLastCheckInformation.Location = new System.Drawing.Point(538, 259);
            this.pnlLastCheckInformation.Name = "pnlLastCheckInformation";
            this.pnlLastCheckInformation.Size = new System.Drawing.Size(316, 169);
            this.pnlLastCheckInformation.TabIndex = 2;
            // 
            // grpLastCheckInfo
            // 
            this.grpLastCheckInfo.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLastCheckInfo.BackColor = System.Drawing.Color.Transparent;
            this.grpLastCheckInfo.Controls.Add(this.tlpLastCheck);
            this.grpLastCheckInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLastCheckInfo.Enabled = false;
            this.grpLastCheckInfo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic);
            this.grpLastCheckInfo.HeaderText = "Last Paycheck Information";
            this.grpLastCheckInfo.Location = new System.Drawing.Point(0, 0);
            this.grpLastCheckInfo.Name = "grpLastCheckInfo";
            this.grpLastCheckInfo.Size = new System.Drawing.Size(316, 169);
            this.grpLastCheckInfo.TabIndex = 0;
            this.grpLastCheckInfo.Tag = "IDS_LAST_CHECK_INFO";
            this.grpLastCheckInfo.Text = "Last Paycheck Information";
            // 
            // tlpLastCheck
            // 
            this.tlpLastCheck.ColumnCount = 3;
            this.tlpLastCheck.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpLastCheck.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpLastCheck.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpLastCheck.Controls.Add(this.lblLastCheckNumber, 0, 0);
            this.tlpLastCheck.Controls.Add(this.lblCheckDate, 0, 1);
            this.tlpLastCheck.Controls.Add(this.lblCheckAmount, 0, 2);
            this.tlpLastCheck.Controls.Add(this.txtLastCheckNumber, 1, 0);
            this.tlpLastCheck.Controls.Add(this.txtCheckAmount, 1, 2);
            this.tlpLastCheck.Controls.Add(this.dtpCheckDate, 1, 1);
            this.tlpLastCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLastCheck.Location = new System.Drawing.Point(2, 18);
            this.tlpLastCheck.Name = "tlpLastCheck";
            this.tlpLastCheck.RowCount = 4;
            this.tlpLastCheck.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLastCheck.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLastCheck.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLastCheck.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLastCheck.Size = new System.Drawing.Size(312, 149);
            this.tlpLastCheck.TabIndex = 0;
            // 
            // lblLastCheckNumber
            // 
            this.lblLastCheckNumber.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblLastCheckNumber.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastCheckNumber.Location = new System.Drawing.Point(15, 3);
            this.lblLastCheckNumber.Name = "lblLastCheckNumber";
            this.lblLastCheckNumber.Size = new System.Drawing.Size(102, 20);
            this.lblLastCheckNumber.TabIndex = 1;
            this.lblLastCheckNumber.Tag = "IDS_LAST_CHECKNUMBER";
            this.lblLastCheckNumber.Text = "Last check number";
            this.lblLastCheckNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCheckDate
            // 
            this.lblCheckDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCheckDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckDate.Location = new System.Drawing.Point(54, 29);
            this.lblCheckDate.Name = "lblCheckDate";
            this.lblCheckDate.Size = new System.Drawing.Size(63, 24);
            this.lblCheckDate.TabIndex = 3;
            this.lblCheckDate.Tag = "IDS_CHECK_DATE";
            this.lblCheckDate.Text = "Check date";
            this.lblCheckDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCheckAmount
            // 
            this.lblCheckAmount.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCheckAmount.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckAmount.Location = new System.Drawing.Point(38, 59);
            this.lblCheckAmount.Name = "lblCheckAmount";
            this.lblCheckAmount.Size = new System.Drawing.Size(79, 20);
            this.lblCheckAmount.TabIndex = 5;
            this.lblCheckAmount.Tag = "IDS_CHECK_AMOUNT";
            this.lblCheckAmount.Text = "Check amount";
            this.lblCheckAmount.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLastCheckNumber
            // 
            this.txtLastCheckNumber.AutoSize = false;
            this.txtLastCheckNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastCheckNumber.Enabled = false;
            this.txtLastCheckNumber.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastCheckNumber.Location = new System.Drawing.Point(123, 3);
            this.txtLastCheckNumber.Name = "txtLastCheckNumber";
            this.txtLastCheckNumber.Size = new System.Drawing.Size(174, 20);
            this.txtLastCheckNumber.TabIndex = 2;
            this.txtLastCheckNumber.TabStop = false;
            // 
            // txtCheckAmount
            // 
            this.txtCheckAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCheckAmount.Font = new System.Drawing.Font("Arial", 8.25F);
            this.txtCheckAmount.Location = new System.Drawing.Point(123, 59);
            this.txtCheckAmount.Mask = "C";
            this.txtCheckAmount.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtCheckAmount.Name = "txtCheckAmount";
            this.txtCheckAmount.Size = new System.Drawing.Size(174, 20);
            this.txtCheckAmount.TabIndex = 6;
            this.txtCheckAmount.TabStop = false;
            this.txtCheckAmount.Text = "$0.00";
            this.txtCheckAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCheckAmount.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // dtpCheckDate
            // 
            this.dtpCheckDate.AllowNullDate = true;
            this.dtpCheckDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckDate.HideCalendarButton = true;
            this.dtpCheckDate.IsDateRequired = false;
            this.dtpCheckDate.IsMaxDate_FiscalEnd = false;
            this.dtpCheckDate.IsMinDate_FiscalStart = false;
            this.dtpCheckDate.Location = new System.Drawing.Point(123, 29);
            this.dtpCheckDate.MinimumSize = new System.Drawing.Size(0, 24);
            this.dtpCheckDate.Name = "dtpCheckDate";
            this.dtpCheckDate.Size = new System.Drawing.Size(174, 24);
            this.dtpCheckDate.TabIndex = 7;
            // 
            // pvYTDSummary
            // 
            this.pvYTDSummary.Controls.Add(this.tlpYTD);
            this.pvYTDSummary.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvYTDSummary.ItemSize = new System.Drawing.SizeF(102F, 28F);
            this.pvYTDSummary.Location = new System.Drawing.Point(11, 37);
            this.pvYTDSummary.Name = "pvYTDSummary";
            this.pvYTDSummary.Size = new System.Drawing.Size(857, 431);
            this.pvYTDSummary.Tag = "IDS_YTD_SUMMARY";
            this.pvYTDSummary.Text = "YTD Summary";
            // 
            // tlpYTD
            // 
            this.tlpYTD.ColumnCount = 2;
            this.tlpYTD.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpYTD.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpYTD.Controls.Add(this.btnHistoryReport, 1, 1);
            this.tlpYTD.Controls.Add(this.btnW2Preview, 1, 0);
            this.tlpYTD.Controls.Add(this.grpYTDHistory, 0, 2);
            this.tlpYTD.Controls.Add(this.grpYTDSummary, 0, 3);
            this.tlpYTD.Controls.Add(this.lblYTDHeader, 0, 0);
            this.tlpYTD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpYTD.Location = new System.Drawing.Point(0, 0);
            this.tlpYTD.Name = "tlpYTD";
            this.tlpYTD.RowCount = 4;
            this.tlpYTD.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpYTD.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpYTD.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpYTD.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpYTD.Size = new System.Drawing.Size(857, 431);
            this.tlpYTD.TabIndex = 0;
            // 
            // btnHistoryReport
            // 
            this.btnHistoryReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHistoryReport.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistoryReport.Location = new System.Drawing.Point(690, 33);
            this.btnHistoryReport.Name = "btnHistoryReport";
            this.btnHistoryReport.Size = new System.Drawing.Size(164, 24);
            this.btnHistoryReport.TabIndex = 2;
            this.btnHistoryReport.Tag = "IDS_HISTORY_REPORT";
            this.btnHistoryReport.Text = "History Report";
            this.btnHistoryReport.Click += new System.EventHandler(this.btnHistoryReport_Click);
            // 
            // btnW2Preview
            // 
            this.btnW2Preview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnW2Preview.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnW2Preview.Location = new System.Drawing.Point(690, 3);
            this.btnW2Preview.Name = "btnW2Preview";
            this.btnW2Preview.Size = new System.Drawing.Size(164, 24);
            this.btnW2Preview.TabIndex = 1;
            this.btnW2Preview.Tag = "IDS_W2_PREVIEW_BTN";
            this.btnW2Preview.Text = "W-2 Preview";
            this.btnW2Preview.Click += new System.EventHandler(this.btnW2Preview_Click);
            // 
            // grpYTDHistory
            // 
            this.grpYTDHistory.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpYTD.SetColumnSpan(this.grpYTDHistory, 2);
            this.grpYTDHistory.Controls.Add(this.gvYTDHistory);
            this.grpYTDHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpYTDHistory.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpYTDHistory.HeaderText = "YTD History";
            this.grpYTDHistory.Location = new System.Drawing.Point(3, 63);
            this.grpYTDHistory.Name = "grpYTDHistory";
            this.grpYTDHistory.Size = new System.Drawing.Size(851, 265);
            this.grpYTDHistory.TabIndex = 0;
            this.grpYTDHistory.TabStop = false;
            this.grpYTDHistory.Tag = "IDS_YTD_HISTORY";
            this.grpYTDHistory.Text = "YTD History";
            // 
            // gvYTDHistory
            // 
            this.gvYTDHistory.AllowDeleteRow_DirtyFlag = false;
            this.gvYTDHistory.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvYTDHistory.ControlEnabled = true;
            this.gvYTDHistory.DeleteFirst = true;
            this.gvYTDHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvYTDHistory.DragDropInUse = false;
            this.gvYTDHistory.DuplicateKeysAllowed = true;
            this.gvYTDHistory.Encrypt = false;
            this.gvYTDHistory.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvYTDHistory.Font = new System.Drawing.Font("Arial", 8.25F);
            this.gvYTDHistory.IsDataLoading = false;
            this.gvYTDHistory.IsTitlesGrouped = false;
            this.gvYTDHistory.KeyFieldColumn = null;
            this.gvYTDHistory.LineTypeColumn = null;
            this.gvYTDHistory.LoadRow = null;
            this.gvYTDHistory.LoadRow2 = null;
            this.gvYTDHistory.LoadTable = null;
            this.gvYTDHistory.Location = new System.Drawing.Point(2, 18);
            // 
            // 
            // 
            this.gvYTDHistory.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvYTDHistory.MasterTemplate.AllowAddNewRow = false;
            this.gvYTDHistory.MasterTemplate.AllowCellContextMenu = false;
            this.gvYTDHistory.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvYTDHistory.MasterTemplate.AllowColumnReorder = false;
            this.gvYTDHistory.MasterTemplate.AllowDeleteRow = false;
            this.gvYTDHistory.MasterTemplate.AllowEditRow = false;
            this.gvYTDHistory.MasterTemplate.AllowRowResize = false;
            this.gvYTDHistory.MasterTemplate.AutoGenerateColumns = false;
            this.gvYTDHistory.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvYTDHistory.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvYTDHistory.MasterTemplate.EnableSorting = false;
            this.gvYTDHistory.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvYTDHistory.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvYTDHistory.MasterTemplate.ShowFilteringRow = false;
            this.gvYTDHistory.Name = "gvYTDHistory";
            this.gvYTDHistory.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvYTDHistory.OnlyEnableIf = null;
            this.gvYTDHistory.ReadOnly = true;
            this.gvYTDHistory.SaveRow = null;
            this.gvYTDHistory.SaveRow2 = null;
            this.gvYTDHistory.SaveTable = null;
            this.gvYTDHistory.ShowGroupPanel = false;
            this.gvYTDHistory.Size = new System.Drawing.Size(847, 245);
            this.gvYTDHistory.TabIndex = 0;
            this.gvYTDHistory.TabStop = false;
            this.gvYTDHistory.Text = "cmGrid1";
            this.gvYTDHistory.UnboundDataSource = null;
            this.gvYTDHistory.UseInsertTags = true;
            // 
            // grpYTDSummary
            // 
            this.grpYTDSummary.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpYTD.SetColumnSpan(this.grpYTDSummary, 2);
            this.grpYTDSummary.Controls.Add(this.tableLayoutPanel3);
            this.grpYTDSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpYTDSummary.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpYTDSummary.HeaderText = "YTD Summary";
            this.grpYTDSummary.Location = new System.Drawing.Point(3, 334);
            this.grpYTDSummary.Name = "grpYTDSummary";
            this.grpYTDSummary.Size = new System.Drawing.Size(851, 94);
            this.grpYTDSummary.TabIndex = 0;
            this.grpYTDSummary.TabStop = false;
            this.grpYTDSummary.Tag = "IDS_YTD_SUMMARY";
            this.grpYTDSummary.Text = "YTD Summary";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.cmYTDSummary1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.cmYTDSummary2, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(2, 18);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(847, 74);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // cmYTDSummary1
            // 
            this.cmYTDSummary1.BackColor = System.Drawing.Color.Black;
            this.cmYTDSummary1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmYTDSummary1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmYTDSummary1.Location = new System.Drawing.Point(3, 3);
            this.cmYTDSummary1.Name = "cmYTDSummary1";
            this.cmYTDSummary1.NumberOfRows = 3;
            this.cmYTDSummary1.Row1.Caption.ID = "IDS_TOTAL_TAXABLE_WAGES";
            this.cmYTDSummary1.Row2.Caption.ID = "IDS_SOC_SEC_WAGES";
            this.cmYTDSummary1.Row3.Caption.ID = "IDS_MEDICARE_WAGES";
            this.cmYTDSummary1.Size = new System.Drawing.Size(417, 68);
            this.cmYTDSummary1.TabIndex = 0;
            this.cmYTDSummary1.TabStop = false;
            // 
            // cmYTDSummary2
            // 
            this.cmYTDSummary2.BackColor = System.Drawing.Color.Black;
            this.cmYTDSummary2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmYTDSummary2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmYTDSummary2.Location = new System.Drawing.Point(426, 3);
            this.cmYTDSummary2.Name = "cmYTDSummary2";
            this.cmYTDSummary2.NumberOfRows = 3;
            this.cmYTDSummary2.Row1.Caption.ID = "IDS_FEDERAL_TAX_WITHHELD";
            this.cmYTDSummary2.Row2.Caption.ID = "IDS_SOC_SEC_WITHHELD";
            this.cmYTDSummary2.Row3.Caption.ID = "IDS_MEDICARE_TAX_WITHHELD";
            this.cmYTDSummary2.Size = new System.Drawing.Size(418, 68);
            this.cmYTDSummary2.TabIndex = 1;
            this.cmYTDSummary2.TabStop = false;
            // 
            // lblYTDHeader
            // 
            this.lblYTDHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblYTDHeader.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYTDHeader.Location = new System.Drawing.Point(3, 3);
            this.lblYTDHeader.Name = "lblYTDHeader";
            this.lblYTDHeader.Size = new System.Drawing.Size(681, 24);
            this.lblYTDHeader.TabIndex = 0;
            this.lblYTDHeader.Tag = "IDS_YTD_HEADER";
            this.lblYTDHeader.Text = "IDS_YTD_HEADER";
            // 
            // pvPayRatesTaxes
            // 
            this.pvPayRatesTaxes.Controls.Add(this.tlpPayRatesTaxes);
            this.pvPayRatesTaxes.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvPayRatesTaxes.ItemSize = new System.Drawing.SizeF(121F, 28F);
            this.pvPayRatesTaxes.Location = new System.Drawing.Point(11, 37);
            this.pvPayRatesTaxes.Name = "pvPayRatesTaxes";
            this.pvPayRatesTaxes.Size = new System.Drawing.Size(857, 438);
            this.pvPayRatesTaxes.Tag = "IDS_PAYRATES_TAXES";
            this.pvPayRatesTaxes.Text = "Pay Rates / Taxes";
            // 
            // tlpPayRatesTaxes
            // 
            this.tlpPayRatesTaxes.ColumnCount = 3;
            this.tlpPayRatesTaxes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 78F));
            this.tlpPayRatesTaxes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpPayRatesTaxes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpPayRatesTaxes.Controls.Add(this.grpPayRates, 0, 0);
            this.tlpPayRatesTaxes.Controls.Add(this.grpTaxInfo, 0, 2);
            this.tlpPayRatesTaxes.Controls.Add(this.grpW2Info, 2, 4);
            this.tlpPayRatesTaxes.Controls.Add(this.cmAdditionalShelter, 2, 6);
            this.tlpPayRatesTaxes.Controls.Add(this.lblAdditionalShelter, 2, 5);
            this.tlpPayRatesTaxes.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tlpPayRatesTaxes.Controls.Add(this.lblOvertimeCode, 2, 2);
            this.tlpPayRatesTaxes.Controls.Add(this.cmOvertimeCode, 2, 3);
            this.tlpPayRatesTaxes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPayRatesTaxes.Location = new System.Drawing.Point(0, 0);
            this.tlpPayRatesTaxes.Name = "tlpPayRatesTaxes";
            this.tlpPayRatesTaxes.RowCount = 8;
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.30769F));
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPayRatesTaxes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307F));
            this.tlpPayRatesTaxes.Size = new System.Drawing.Size(857, 438);
            this.tlpPayRatesTaxes.TabIndex = 0;
            // 
            // grpPayRates
            // 
            this.grpPayRates.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpPayRatesTaxes.SetColumnSpan(this.grpPayRates, 3);
            this.grpPayRates.Controls.Add(this.gvPayRates);
            this.grpPayRates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPayRates.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPayRates.HeaderText = "IDS_PAY_RATES";
            this.grpPayRates.Location = new System.Drawing.Point(3, 3);
            this.grpPayRates.Name = "grpPayRates";
            this.grpPayRates.Size = new System.Drawing.Size(851, 201);
            this.grpPayRates.TabIndex = 1;
            this.grpPayRates.Tag = "IDS_PAY_RATES";
            this.grpPayRates.Text = "IDS_PAY_RATES";
            // 
            // gvPayRates
            // 
            this.gvPayRates.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvPayRates.ControlEnabled = true;
            this.gvPayRates.DeleteFirst = true;
            this.gvPayRates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvPayRates.DragDropInUse = false;
            this.gvPayRates.DuplicateKeysAllowed = true;
            this.gvPayRates.EnableKeyMap = true;
            this.gvPayRates.Encrypt = false;
            this.gvPayRates.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvPayRates.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvPayRates.HideSelection = true;
            this.gvPayRates.IsDataLoading = false;
            this.gvPayRates.IsTitlesGrouped = false;
            this.gvPayRates.KeyFieldColumn = null;
            this.gvPayRates.LineTypeColumn = null;
            this.gvPayRates.LoadRow = null;
            this.gvPayRates.LoadRow2 = null;
            this.gvPayRates.LoadTable = null;
            this.gvPayRates.Location = new System.Drawing.Point(2, 18);
            // 
            // gvPayRates
            // 
            this.gvPayRates.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvPayRates.MasterTemplate.AllowCellContextMenu = false;
            this.gvPayRates.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvPayRates.MasterTemplate.AllowColumnReorder = false;
            this.gvPayRates.MasterTemplate.AllowRowResize = false;
            this.gvPayRates.MasterTemplate.AutoGenerateColumns = false;
            this.gvPayRates.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvPayRates.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvPayRates.MasterTemplate.EnableSorting = false;
            this.gvPayRates.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvPayRates.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvPayRates.MasterTemplate.ShowFilteringRow = false;
            this.gvPayRates.Name = "gvPayRates";
            this.gvPayRates.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvPayRates.OnlyEnableIf = null;
            this.gvPayRates.SaveRow = null;
            this.gvPayRates.SaveRow2 = null;
            this.gvPayRates.SaveTable = null;
            this.gvPayRates.ShowGroupPanel = false;
            this.gvPayRates.Size = new System.Drawing.Size(847, 181);
            this.gvPayRates.TabIndex = 0;
            this.gvPayRates.Text = "cmGrid1";
            this.gvPayRates.UnboundDataSource = null;
            this.gvPayRates.UseInsertTags = true;
            this.gvPayRates.UserDeletingRow += new Telerik.WinControls.UI.GridViewRowCancelEventHandler(this.gvPayRates_UserDeletingRow);
            this.gvPayRates.DefaultValuesNeeded += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvPayRates_DefaultValuesNeeded);
            this.gvPayRates.CellValueChanged += new Telerik.WinControls.UI.GridViewCellEventHandler(this.gvPayRates_CellValueChanged);
            // 
            // grpTaxInfo
            // 
            this.grpTaxInfo.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpTaxInfo.Controls.Add(this.gvTaxInfo);
            this.grpTaxInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTaxInfo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTaxInfo.HeaderText = "IDS_TAX_INFORMATION";
            this.grpTaxInfo.Location = new System.Drawing.Point(3, 236);
            this.grpTaxInfo.Name = "grpTaxInfo";
            this.tlpPayRatesTaxes.SetRowSpan(this.grpTaxInfo, 6);
            this.grpTaxInfo.Size = new System.Drawing.Size(646, 199);
            this.grpTaxInfo.TabIndex = 3;
            this.grpTaxInfo.Tag = "IDS_TAX_INFORMATION";
            this.grpTaxInfo.Text = "IDS_TAX_INFORMATION";
            // 
            // gvTaxInfo
            // 
            this.gvTaxInfo.AllowDeleteRow_DirtyFlag = false;
            this.gvTaxInfo.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvTaxInfo.ControlEnabled = true;
            this.gvTaxInfo.DeleteFirst = true;
            this.gvTaxInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvTaxInfo.DragDropInUse = false;
            this.gvTaxInfo.DuplicateKeysAllowed = true;
            this.gvTaxInfo.EnableKeyMap = true;
            this.gvTaxInfo.Encrypt = false;
            this.gvTaxInfo.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvTaxInfo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvTaxInfo.HideSelection = true;
            this.gvTaxInfo.IsDataLoading = false;
            this.gvTaxInfo.IsTitlesGrouped = false;
            this.gvTaxInfo.KeyFieldColumn = null;
            this.gvTaxInfo.LineTypeColumn = null;
            this.gvTaxInfo.LoadRow = null;
            this.gvTaxInfo.LoadRow2 = null;
            this.gvTaxInfo.LoadTable = null;
            this.gvTaxInfo.Location = new System.Drawing.Point(2, 18);
            // 
            // gvTaxInfo
            // 
            this.gvTaxInfo.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvTaxInfo.MasterTemplate.AllowCellContextMenu = false;
            this.gvTaxInfo.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvTaxInfo.MasterTemplate.AllowColumnReorder = false;
            this.gvTaxInfo.MasterTemplate.AllowRowResize = false;
            this.gvTaxInfo.MasterTemplate.AutoGenerateColumns = false;
            this.gvTaxInfo.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvTaxInfo.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvTaxInfo.MasterTemplate.EnableSorting = false;
            this.gvTaxInfo.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvTaxInfo.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvTaxInfo.MasterTemplate.ShowFilteringRow = false;
            this.gvTaxInfo.Name = "gvTaxInfo";
            this.gvTaxInfo.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvTaxInfo.OnlyEnableIf = null;
            this.gvTaxInfo.SaveRow = null;
            this.gvTaxInfo.SaveRow2 = null;
            this.gvTaxInfo.SaveTable = null;
            this.gvTaxInfo.ShowGroupPanel = false;
            this.gvTaxInfo.Size = new System.Drawing.Size(642, 179);
            this.gvTaxInfo.TabIndex = 0;
            this.gvTaxInfo.Text = "cmGrid1";
            this.gvTaxInfo.UnboundDataSource = null;
            this.gvTaxInfo.UseInsertTags = true;
            this.gvTaxInfo.UserAddedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvTaxInfo_UserAddedRow);
            this.gvTaxInfo.UserDeletingRow += new Telerik.WinControls.UI.GridViewRowCancelEventHandler(this.gvTaxInfo_UserDeletingRow);
            this.gvTaxInfo.UserDeletedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvTaxInfo_UserDeletedRow);
            this.gvTaxInfo.DefaultValuesNeeded += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvTaxInfo_DefaultValuesNeeded);
            // 
            // grpW2Info
            // 
            this.grpW2Info.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpW2Info.Controls.Add(this.tlpW2Info);
            this.grpW2Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpW2Info.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpW2Info.HeaderText = "W-2 Information";
            this.grpW2Info.Location = new System.Drawing.Point(675, 284);
            this.grpW2Info.Name = "grpW2Info";
            this.grpW2Info.Padding = new System.Windows.Forms.Padding(8, 18, 2, 2);
            this.grpW2Info.Size = new System.Drawing.Size(179, 85);
            this.grpW2Info.TabIndex = 4;
            this.grpW2Info.Text = "W-2 Information";
            // 
            // tlpW2Info
            // 
            this.tlpW2Info.AutoSize = true;
            this.tlpW2Info.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpW2Info.ColumnCount = 2;
            this.tlpW2Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlpW2Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpW2Info.Controls.Add(this.chkThirdPartySickPay, 1, 2);
            this.tlpW2Info.Controls.Add(this.chkRetirementPlan, 1, 1);
            this.tlpW2Info.Controls.Add(this.chkStatutoryEmployee, 1, 0);
            this.tlpW2Info.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlpW2Info.Location = new System.Drawing.Point(2, 18);
            this.tlpW2Info.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.tlpW2Info.Name = "tlpW2Info";
            this.tlpW2Info.RowCount = 3;
            this.tlpW2Info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpW2Info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpW2Info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpW2Info.Size = new System.Drawing.Size(157, 64);
            this.tlpW2Info.TabIndex = 0;
            // 
            // chkThirdPartySickPay
            // 
            this.chkThirdPartySickPay.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkThirdPartySickPay.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkThirdPartySickPay.Location = new System.Drawing.Point(13, 45);
            this.chkThirdPartySickPay.Name = "chkThirdPartySickPay";
            this.chkThirdPartySickPay.Size = new System.Drawing.Size(119, 16);
            this.chkThirdPartySickPay.TabIndex = 2;
            this.chkThirdPartySickPay.Tag = "IDS_THIRD_PARTY_SICK_PAY";
            this.chkThirdPartySickPay.Text = "Third-party sick pay";
            // 
            // chkRetirementPlan
            // 
            this.chkRetirementPlan.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkRetirementPlan.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRetirementPlan.Location = new System.Drawing.Point(13, 25);
            this.chkRetirementPlan.Name = "chkRetirementPlan";
            this.chkRetirementPlan.Size = new System.Drawing.Size(141, 14);
            this.chkRetirementPlan.TabIndex = 1;
            this.chkRetirementPlan.Tag = "IDS_RETIREMENT_PLAN";
            this.chkRetirementPlan.Text = "Retirement plan";
            // 
            // chkStatutoryEmployee
            // 
            this.chkStatutoryEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkStatutoryEmployee.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStatutoryEmployee.Location = new System.Drawing.Point(13, 3);
            this.chkStatutoryEmployee.Name = "chkStatutoryEmployee";
            this.chkStatutoryEmployee.Size = new System.Drawing.Size(141, 16);
            this.chkStatutoryEmployee.TabIndex = 0;
            this.chkStatutoryEmployee.Tag = "IDS_STATUTORY_EMPLOYEE";
            this.chkStatutoryEmployee.Text = "Statutory employee";
            // 
            // cmAdditionalShelter
            // 
            this.cmAdditionalShelter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmAdditionalShelter.AutoFill.AddViewFormClass = "CMPR32Forms.PRShelterCodes";
            this.cmAdditionalShelter.AutoFill.AutoFillKeyField = "strShelterCode";
            this.cmAdditionalShelter.AutoFill.AutoFillName = "PR_ShelterCode";
            this.cmAdditionalShelter.AutoFill.EnableAddButton = true;
            this.cmAdditionalShelter.AutoFill.EnableViewButton = true;
            this.cmAdditionalShelter.AutoFill.LabelCaption = this.lblAdditionalShelter;
            this.cmAdditionalShelter.AutoFill.LookupID = "LKP_PR_SHELTERCODES";
            this.cmAdditionalShelter.AutoFill.MaxLength = 10;
            this.cmAdditionalShelter.AutoFill.SkipValidation = false;
            this.cmAdditionalShelter.CausesValidation = false;
            this.cmAdditionalShelter.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmAdditionalShelter.Location = new System.Drawing.Point(675, 397);
            this.cmAdditionalShelter.MinimumSize = new System.Drawing.Size(50, 18);
            this.cmAdditionalShelter.Name = "cmAdditionalShelter";
            this.cmAdditionalShelter.Size = new System.Drawing.Size(179, 20);
            this.cmAdditionalShelter.TabIndex = 6;
            // 
            // lblAdditionalShelter
            // 
            this.lblAdditionalShelter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAdditionalShelter.Location = new System.Drawing.Point(675, 375);
            this.lblAdditionalShelter.Name = "lblAdditionalShelter";
            this.lblAdditionalShelter.Size = new System.Drawing.Size(132, 16);
            this.lblAdditionalShelter.TabIndex = 5;
            this.lblAdditionalShelter.Tag = "IDS_ADDITION_TO_GROSS_SHELTER";
            this.lblAdditionalShelter.Text = "Addition to Gross Shelter";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.ColumnCount = 11;
            this.tlpPayRatesTaxes.SetColumnSpan(this.tableLayoutPanel2, 3);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.txtOtherIncome, 7, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblDeductions, 8, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblOtherDependents, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.chkUseNewW4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.chkUseW4Step2c, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtQualifyingChildren, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtOtherDependents, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtDeductions, 9, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblOtherIncome, 6, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblQualifyingChildren, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 207);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(857, 26);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // txtOtherIncome
            // 
            this.txtOtherIncome.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtOtherIncome.CausesValidation = false;
            this.txtOtherIncome.DigitsRight = 2;
            this.txtOtherIncome.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOtherIncome.Location = new System.Drawing.Point(585, 3);
            this.txtOtherIncome.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtOtherIncome.Name = "txtOtherIncome";
            this.txtOtherIncome.NumericFormat = CMCommon.Enumerators.NumberFormat.Currency;
            this.txtOtherIncome.RangeTextID = "";
            this.txtOtherIncome.Size = new System.Drawing.Size(50, 20);
            this.txtOtherIncome.TabIndex = 53;
            // 
            // lblDeductions
            // 
            this.lblDeductions.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDeductions.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeductions.Location = new System.Drawing.Point(638, 5);
            this.lblDeductions.Margin = new System.Windows.Forms.Padding(0);
            this.lblDeductions.Name = "lblDeductions";
            this.lblDeductions.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblDeductions.ShowItemToolTips = false;
            this.lblDeductions.Size = new System.Drawing.Size(69, 16);
            this.lblDeductions.TabIndex = 54;
            this.lblDeductions.Tag = "";
            this.lblDeductions.Text = "Deductions";
            this.lblDeductions.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOtherDependents
            // 
            this.lblOtherDependents.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblOtherDependents.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtherDependents.Location = new System.Drawing.Point(360, 5);
            this.lblOtherDependents.Margin = new System.Windows.Forms.Padding(0);
            this.lblOtherDependents.Name = "lblOtherDependents";
            this.lblOtherDependents.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblOtherDependents.Size = new System.Drawing.Size(105, 16);
            this.lblOtherDependents.TabIndex = 50;
            this.lblOtherDependents.Tag = "";
            this.lblOtherDependents.Text = "Other Dependents";
            this.lblOtherDependents.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkUseNewW4
            // 
            this.chkUseNewW4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseNewW4.Location = new System.Drawing.Point(3, 3);
            this.chkUseNewW4.Name = "chkUseNewW4";
            this.chkUseNewW4.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.chkUseNewW4.Size = new System.Drawing.Size(88, 18);
            this.chkUseNewW4.TabIndex = 46;
            this.chkUseNewW4.Tag = "";
            this.chkUseNewW4.Text = "Use new W-4";
            // 
            // chkUseW4Step2c
            // 
            this.chkUseW4Step2c.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseW4Step2c.Location = new System.Drawing.Point(97, 3);
            this.chkUseW4Step2c.Name = "chkUseW4Step2c";
            this.chkUseW4Step2c.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.chkUseW4Step2c.Size = new System.Drawing.Size(116, 18);
            this.chkUseW4Step2c.TabIndex = 47;
            this.chkUseW4Step2c.Tag = "";
            this.chkUseW4Step2c.Text = "Use W-4 Step 2 (c)";
            // 
            // txtQualifyingChildren
            // 
            this.txtQualifyingChildren.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtQualifyingChildren.CausesValidation = false;
            this.txtQualifyingChildren.DigitsLeft = 2;
            this.txtQualifyingChildren.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQualifyingChildren.Location = new System.Drawing.Point(327, 3);
            this.txtQualifyingChildren.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtQualifyingChildren.Name = "txtQualifyingChildren";
            this.txtQualifyingChildren.NumericFormat = CMCommon.Enumerators.NumberFormat.Decimal;
            this.txtQualifyingChildren.RangeTextID = "";
            this.txtQualifyingChildren.Size = new System.Drawing.Size(30, 20);
            this.txtQualifyingChildren.TabIndex = 49;
            // 
            // txtOtherDependents
            // 
            this.txtOtherDependents.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtOtherDependents.CausesValidation = false;
            this.txtOtherDependents.DigitsLeft = 2;
            this.txtOtherDependents.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOtherDependents.Location = new System.Drawing.Point(468, 3);
            this.txtOtherDependents.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtOtherDependents.Name = "txtOtherDependents";
            this.txtOtherDependents.NumericFormat = CMCommon.Enumerators.NumberFormat.Decimal;
            this.txtOtherDependents.RangeTextID = "";
            this.txtOtherDependents.Size = new System.Drawing.Size(30, 20);
            this.txtOtherDependents.TabIndex = 51;
            // 
            // txtDeductions
            // 
            this.txtDeductions.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtDeductions.CausesValidation = false;
            this.txtDeductions.DigitsRight = 2;
            this.txtDeductions.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeductions.Location = new System.Drawing.Point(710, 3);
            this.txtDeductions.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtDeductions.Name = "txtDeductions";
            this.txtDeductions.NumericFormat = CMCommon.Enumerators.NumberFormat.Currency;
            this.txtDeductions.RangeTextID = "";
            this.txtDeductions.Size = new System.Drawing.Size(50, 20);
            this.txtDeductions.TabIndex = 55;
            // 
            // lblOtherIncome
            // 
            this.lblOtherIncome.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblOtherIncome.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtherIncome.Location = new System.Drawing.Point(501, 5);
            this.lblOtherIncome.Margin = new System.Windows.Forms.Padding(0);
            this.lblOtherIncome.Name = "lblOtherIncome";
            this.lblOtherIncome.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblOtherIncome.ShowItemToolTips = false;
            this.lblOtherIncome.Size = new System.Drawing.Size(81, 16);
            this.lblOtherIncome.TabIndex = 52;
            this.lblOtherIncome.Tag = "";
            this.lblOtherIncome.Text = "Other Income";
            this.lblOtherIncome.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblQualifyingChildren
            // 
            this.lblQualifyingChildren.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblQualifyingChildren.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQualifyingChildren.Location = new System.Drawing.Point(216, 5);
            this.lblQualifyingChildren.Margin = new System.Windows.Forms.Padding(0);
            this.lblQualifyingChildren.Name = "lblQualifyingChildren";
            this.lblQualifyingChildren.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblQualifyingChildren.Size = new System.Drawing.Size(108, 16);
            this.lblQualifyingChildren.TabIndex = 48;
            this.lblQualifyingChildren.Tag = "";
            this.lblQualifyingChildren.Text = "Qualifying Children";
            this.lblQualifyingChildren.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOvertimeCode
            // 
            this.lblOvertimeCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblOvertimeCode.Location = new System.Drawing.Point(675, 236);
            this.lblOvertimeCode.Name = "lblOvertimeCode";
            this.lblOvertimeCode.Size = new System.Drawing.Size(132, 16);
            this.lblOvertimeCode.TabIndex = 7;
            this.lblOvertimeCode.Tag = "";
            this.lblOvertimeCode.Text = "Overtime Code";
            // 
            // cmOvertimeCode
            // 
            this.cmOvertimeCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmOvertimeCode.AutoFill.AddViewFormClass = "CMPR32Forms.PROvertimeCodes";
            this.cmOvertimeCode.AutoFill.AutoFillKeyField = "strOvertimeCode";
            this.cmOvertimeCode.AutoFill.AutoFillName = "PR_OvertimeCodes";
            this.cmOvertimeCode.AutoFill.EnableAddButton = true;
            this.cmOvertimeCode.AutoFill.EnableViewButton = true;
            this.cmOvertimeCode.AutoFill.LabelCaption = this.lblOvertimeCode;
            this.cmOvertimeCode.AutoFill.LookupID = "LKP_PR_OVERTIME_CODES";
            this.cmOvertimeCode.AutoFill.MaxLength = 24;
            this.cmOvertimeCode.AutoFill.SkipValidation = false;
            this.cmOvertimeCode.CausesValidation = false;
            this.cmOvertimeCode.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmOvertimeCode.Location = new System.Drawing.Point(675, 258);
            this.cmOvertimeCode.MinimumSize = new System.Drawing.Size(50, 18);
            this.cmOvertimeCode.Name = "cmOvertimeCode";
            this.cmOvertimeCode.Size = new System.Drawing.Size(179, 20);
            this.cmOvertimeCode.TabIndex = 8;
            // 
            // pvBenefitsDeductions
            // 
            this.pvBenefitsDeductions.Controls.Add(this.tlpBenefitsDeductions);
            this.pvBenefitsDeductions.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvBenefitsDeductions.ItemSize = new System.Drawing.SizeF(135F, 28F);
            this.pvBenefitsDeductions.Location = new System.Drawing.Point(11, 37);
            this.pvBenefitsDeductions.Name = "pvBenefitsDeductions";
            this.pvBenefitsDeductions.Size = new System.Drawing.Size(857, 431);
            this.pvBenefitsDeductions.Tag = "IDS_BENEFITS_DEDUCTIONS";
            this.pvBenefitsDeductions.Text = "Benefits / Deductions";
            // 
            // tlpBenefitsDeductions
            // 
            this.tlpBenefitsDeductions.ColumnCount = 3;
            this.tlpBenefitsDeductions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBenefitsDeductions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpBenefitsDeductions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpBenefitsDeductions.Controls.Add(this.btnBenefitsDeductionsReport, 2, 0);
            this.tlpBenefitsDeductions.Controls.Add(this.btnAddNewRow, 1, 0);
            this.tlpBenefitsDeductions.Controls.Add(this.lblBenefitsDeductionsHeader, 0, 0);
            this.tlpBenefitsDeductions.Controls.Add(this.pvSubBenefitsDeductionsGarnishments, 0, 1);
            this.tlpBenefitsDeductions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBenefitsDeductions.Location = new System.Drawing.Point(0, 0);
            this.tlpBenefitsDeductions.Name = "tlpBenefitsDeductions";
            this.tlpBenefitsDeductions.RowCount = 2;
            this.tlpBenefitsDeductions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpBenefitsDeductions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBenefitsDeductions.Size = new System.Drawing.Size(857, 431);
            this.tlpBenefitsDeductions.TabIndex = 0;
            // 
            // btnBenefitsDeductionsReport
            // 
            this.btnBenefitsDeductionsReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBenefitsDeductionsReport.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBenefitsDeductionsReport.Location = new System.Drawing.Point(690, 3);
            this.btnBenefitsDeductionsReport.Name = "btnBenefitsDeductionsReport";
            this.btnBenefitsDeductionsReport.Size = new System.Drawing.Size(164, 22);
            this.btnBenefitsDeductionsReport.TabIndex = 2;
            this.btnBenefitsDeductionsReport.Tag = "IDS_BENEFITS_DEDUCTIONS_REPORT";
            this.btnBenefitsDeductionsReport.Text = "Benefits / Deductions Report";
            this.btnBenefitsDeductionsReport.Click += new System.EventHandler(this.btnBenDed_Click);
            // 
            // btnAddNewRow
            // 
            this.btnAddNewRow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddNewRow.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewRow.Location = new System.Drawing.Point(570, 3);
            this.btnAddNewRow.Name = "btnAddNewRow";
            this.btnAddNewRow.Size = new System.Drawing.Size(114, 22);
            this.btnAddNewRow.TabIndex = 1;
            this.btnAddNewRow.Tag = "IDS_ADD_NEW_ROW";
            this.btnAddNewRow.Text = "*Add New Row*";
            this.btnAddNewRow.Click += new System.EventHandler(this.btnAddNewRow_Click);
            // 
            // lblBenefitsDeductionsHeader
            // 
            this.lblBenefitsDeductionsHeader.AutoSize = false;
            this.lblBenefitsDeductionsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBenefitsDeductionsHeader.Location = new System.Drawing.Point(3, 3);
            this.lblBenefitsDeductionsHeader.MinimumSize = new System.Drawing.Size(500, 26);
            this.lblBenefitsDeductionsHeader.Name = "lblBenefitsDeductionsHeader";
            // 
            // 
            // 
            this.lblBenefitsDeductionsHeader.RootElement.MaxSize = new System.Drawing.Size(0, 0);
            this.lblBenefitsDeductionsHeader.RootElement.MinSize = new System.Drawing.Size(500, 26);
            this.lblBenefitsDeductionsHeader.Size = new System.Drawing.Size(561, 44);
            this.lblBenefitsDeductionsHeader.TabIndex = 0;
            this.lblBenefitsDeductionsHeader.Tag = "IDS_BENEFITS_DEDUCTIONS_HEADER";
            this.lblBenefitsDeductionsHeader.Text = "IDS_BENEFITS_DEDUCTIONS_HEADER";
            // 
            // pvSubBenefitsDeductionsGarnishments
            // 
            this.pvSubBenefitsDeductionsGarnishments.BackColor = System.Drawing.Color.Transparent;
            this.tlpBenefitsDeductions.SetColumnSpan(this.pvSubBenefitsDeductionsGarnishments, 3);
            this.pvSubBenefitsDeductionsGarnishments.Controls.Add(this.pvSubBenefitsDeductions);
            this.pvSubBenefitsDeductionsGarnishments.Controls.Add(this.pvSubGarnishments);
            this.pvSubBenefitsDeductionsGarnishments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvSubBenefitsDeductionsGarnishments.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvSubBenefitsDeductionsGarnishments.Location = new System.Drawing.Point(3, 53);
            this.pvSubBenefitsDeductionsGarnishments.Name = "pvSubBenefitsDeductionsGarnishments";
            this.pvSubBenefitsDeductionsGarnishments.SelectedPage = this.pvSubBenefitsDeductions;
            this.pvSubBenefitsDeductionsGarnishments.Size = new System.Drawing.Size(851, 375);
            this.pvSubBenefitsDeductionsGarnishments.TabIndex = 3;
            this.pvSubBenefitsDeductionsGarnishments.Tag = "";
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.pvSubBenefitsDeductionsGarnishments.GetChildAt(0))).StripButtons = Telerik.WinControls.UI.StripViewButtons.Scroll;
            // 
            // pvSubBenefitsDeductions
            // 
            this.pvSubBenefitsDeductions.Controls.Add(this.tableLayoutPanel1);
            this.pvSubBenefitsDeductions.Location = new System.Drawing.Point(11, 37);
            this.pvSubBenefitsDeductions.Name = "pvSubBenefitsDeductions";
            this.pvSubBenefitsDeductions.Size = new System.Drawing.Size(829, 327);
            this.pvSubBenefitsDeductions.Tag = "IDS_BENEFITS_DEDUCTIONS";
            this.pvSubBenefitsDeductions.Text = "Benefits / Deductions";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 156F));
            this.tableLayoutPanel1.Controls.Add(this.radGroupBox1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 327F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(829, 327);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tableLayoutPanel1.SetColumnSpan(this.radGroupBox1, 3);
            this.radGroupBox1.Controls.Add(this.gvBenefitsDeductions);
            this.radGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radGroupBox1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGroupBox1.HeaderText = "IDS_BENEFIT_SLASH_DEDUCTION";
            this.radGroupBox1.Location = new System.Drawing.Point(3, 3);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(823, 321);
            this.radGroupBox1.TabIndex = 0;
            this.radGroupBox1.TabStop = false;
            this.radGroupBox1.Tag = "IDS_BENEFIT_SLASH_DEDUCTION";
            this.radGroupBox1.Text = "IDS_BENEFIT_SLASH_DEDUCTION";
            // 
            // gvBenefitsDeductions
            // 
            this.gvBenefitsDeductions.AllowDeleteRow_DirtyFlag = false;
            this.gvBenefitsDeductions.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvBenefitsDeductions.ControlEnabled = true;
            this.gvBenefitsDeductions.DeleteFirst = true;
            this.gvBenefitsDeductions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvBenefitsDeductions.DragDropInUse = false;
            this.gvBenefitsDeductions.DuplicateKeysAllowed = true;
            this.gvBenefitsDeductions.Encrypt = false;
            this.gvBenefitsDeductions.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvBenefitsDeductions.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvBenefitsDeductions.IsDataLoading = false;
            this.gvBenefitsDeductions.IsTitlesGrouped = false;
            this.gvBenefitsDeductions.KeyFieldColumn = null;
            this.gvBenefitsDeductions.LineTypeColumn = null;
            this.gvBenefitsDeductions.LoadRow = null;
            this.gvBenefitsDeductions.LoadRow2 = null;
            this.gvBenefitsDeductions.LoadTable = null;
            this.gvBenefitsDeductions.Location = new System.Drawing.Point(2, 18);
            // 
            // 
            // 
            this.gvBenefitsDeductions.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvBenefitsDeductions.MasterTemplate.AllowAddNewRow = false;
            this.gvBenefitsDeductions.MasterTemplate.AllowCellContextMenu = false;
            this.gvBenefitsDeductions.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvBenefitsDeductions.MasterTemplate.AllowColumnReorder = false;
            this.gvBenefitsDeductions.MasterTemplate.AllowEditRow = false;
            this.gvBenefitsDeductions.MasterTemplate.AllowRowResize = false;
            this.gvBenefitsDeductions.MasterTemplate.AutoGenerateColumns = false;
            this.gvBenefitsDeductions.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvBenefitsDeductions.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvBenefitsDeductions.MasterTemplate.EnableSorting = false;
            this.gvBenefitsDeductions.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvBenefitsDeductions.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvBenefitsDeductions.MasterTemplate.ShowFilteringRow = false;
            this.gvBenefitsDeductions.Name = "gvBenefitsDeductions";
            this.gvBenefitsDeductions.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvBenefitsDeductions.OnlyEnableIf = null;
            this.gvBenefitsDeductions.SaveRow = null;
            this.gvBenefitsDeductions.SaveRow2 = null;
            this.gvBenefitsDeductions.SaveTable = null;
            this.gvBenefitsDeductions.ShowGroupPanel = false;
            this.gvBenefitsDeductions.Size = new System.Drawing.Size(819, 301);
            this.gvBenefitsDeductions.TabIndex = 1;
            this.gvBenefitsDeductions.Text = "cmGrid1";
            this.gvBenefitsDeductions.UnboundDataSource = null;
            this.gvBenefitsDeductions.UseInsertTags = true;
            this.gvBenefitsDeductions.UserDeletingRow += new Telerik.WinControls.UI.GridViewRowCancelEventHandler(this.gvBenefitsDeductions_UserDeletingRow);
            this.gvBenefitsDeductions.DoubleClick += new System.EventHandler(this.gvBenefitsDeductions_DoubleClick);
            // 
            // pvSubGarnishments
            // 
            this.pvSubGarnishments.Controls.Add(this.tlpSubGarnishments);
            this.pvSubGarnishments.Location = new System.Drawing.Point(11, 37);
            this.pvSubGarnishments.Name = "pvSubGarnishments";
            this.pvSubGarnishments.Size = new System.Drawing.Size(829, 327);
            this.pvSubGarnishments.Tag = "IDS_GARNISHMENTS";
            this.pvSubGarnishments.Text = "Garnishments";
            // 
            // tlpSubGarnishments
            // 
            this.tlpSubGarnishments.ColumnCount = 1;
            this.tlpSubGarnishments.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubGarnishments.Controls.Add(this.grpGarnishmentsEmployeeInformaiton, 0, 0);
            this.tlpSubGarnishments.Controls.Add(this.grpGarnishments, 0, 1);
            this.tlpSubGarnishments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubGarnishments.Location = new System.Drawing.Point(0, 0);
            this.tlpSubGarnishments.Name = "tlpSubGarnishments";
            this.tlpSubGarnishments.RowCount = 2;
            this.tlpSubGarnishments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpSubGarnishments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubGarnishments.Size = new System.Drawing.Size(829, 327);
            this.tlpSubGarnishments.TabIndex = 0;
            // 
            // grpGarnishmentsEmployeeInformaiton
            // 
            this.grpGarnishmentsEmployeeInformaiton.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpGarnishmentsEmployeeInformaiton.Controls.Add(this.tableLayoutPanel4);
            this.grpGarnishmentsEmployeeInformaiton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGarnishmentsEmployeeInformaiton.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGarnishmentsEmployeeInformaiton.HeaderText = "Employee Information";
            this.grpGarnishmentsEmployeeInformaiton.Location = new System.Drawing.Point(3, 3);
            this.grpGarnishmentsEmployeeInformaiton.Name = "grpGarnishmentsEmployeeInformaiton";
            this.grpGarnishmentsEmployeeInformaiton.Padding = new System.Windows.Forms.Padding(8, 18, 8, 5);
            this.grpGarnishmentsEmployeeInformaiton.Size = new System.Drawing.Size(823, 74);
            this.grpGarnishmentsEmployeeInformaiton.TabIndex = 0;
            this.grpGarnishmentsEmployeeInformaiton.TabStop = false;
            this.grpGarnishmentsEmployeeInformaiton.Tag = "IDS_EMPLOYEE_INFORMATION";
            this.grpGarnishmentsEmployeeInformaiton.Text = "Employee Information";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 7;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Controls.Add(this.lblMaximumGarnishment, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblExemptionMultiple, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.lblMaxPercentInArrears, 5, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblMinimumWage, 5, 1);
            this.tableLayoutPanel4.Controls.Add(this.chkInArrears, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.txtExemptionMultiple, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.txtMaximumGarnishment, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.txtMaxPercentInArrears, 6, 0);
            this.tableLayoutPanel4.Controls.Add(this.txtMinimumWage, 6, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel4.Location = new System.Drawing.Point(8, 18);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(807, 51);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // lblMaximumGarnishment
            // 
            this.lblMaximumGarnishment.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMaximumGarnishment.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaximumGarnishment.Location = new System.Drawing.Point(3, 3);
            this.lblMaximumGarnishment.Name = "lblMaximumGarnishment";
            this.lblMaximumGarnishment.Size = new System.Drawing.Size(1, 19);
            this.lblMaximumGarnishment.TabIndex = 0;
            this.lblMaximumGarnishment.Tag = "IDS_MAXIMUM_GARNISHMENT_PERCENT";
            this.lblMaximumGarnishment.Text = "Maximum garnishment %";
            this.lblMaximumGarnishment.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExemptionMultiple
            // 
            this.lblExemptionMultiple.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblExemptionMultiple.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExemptionMultiple.Location = new System.Drawing.Point(3, 28);
            this.lblExemptionMultiple.Name = "lblExemptionMultiple";
            this.lblExemptionMultiple.Size = new System.Drawing.Size(1, 20);
            this.lblExemptionMultiple.TabIndex = 0;
            this.lblExemptionMultiple.Tag = "IDS_EXEMPTION_MULTIPLE";
            this.lblExemptionMultiple.Text = "Exemption multiple";
            this.lblExemptionMultiple.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMaxPercentInArrears
            // 
            this.lblMaxPercentInArrears.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMaxPercentInArrears.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxPercentInArrears.Location = new System.Drawing.Point(683, 3);
            this.lblMaxPercentInArrears.Name = "lblMaxPercentInArrears";
            this.lblMaxPercentInArrears.Size = new System.Drawing.Size(1, 19);
            this.lblMaxPercentInArrears.TabIndex = 0;
            this.lblMaxPercentInArrears.Tag = "IDS_MAXIMUM_PERCENT_ARREARS";
            this.lblMaxPercentInArrears.Text = "Maximum % when in arrears";
            this.lblMaxPercentInArrears.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMinimumWage
            // 
            this.lblMinimumWage.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblMinimumWage.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinimumWage.Location = new System.Drawing.Point(683, 28);
            this.lblMinimumWage.Name = "lblMinimumWage";
            this.lblMinimumWage.Size = new System.Drawing.Size(1, 20);
            this.lblMinimumWage.TabIndex = 0;
            this.lblMinimumWage.Tag = "IDS_MINIMUM_WAGE";
            this.lblMinimumWage.Text = "Minimum wage";
            this.lblMinimumWage.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkInArrears
            // 
            this.chkInArrears.Dock = System.Windows.Forms.DockStyle.Left;
            this.chkInArrears.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInArrears.Location = new System.Drawing.Point(656, 3);
            this.chkInArrears.Name = "chkInArrears";
            this.chkInArrears.Size = new System.Drawing.Size(1, 19);
            this.chkInArrears.TabIndex = 2;
            this.chkInArrears.Tag = "IDS_IN_ARREARS";
            this.chkInArrears.Text = "In arrears";
            this.chkInArrears.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkInArrears_ToggleStateChanged);
            // 
            // txtExemptionMultiple
            // 
            this.txtExemptionMultiple.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtExemptionMultiple.CausesValidation = false;
            this.txtExemptionMultiple.DigitsLeft = 2;
            this.txtExemptionMultiple.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExemptionMultiple.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExemptionMultiple.Location = new System.Drawing.Point(10, 28);
            this.txtExemptionMultiple.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtExemptionMultiple.Name = "txtExemptionMultiple";
            this.txtExemptionMultiple.NumericFormat = CMCommon.Enumerators.NumberFormat.Decimal;
            this.txtExemptionMultiple.RangeTextID = "";
            this.txtExemptionMultiple.Size = new System.Drawing.Size(89, 20);
            this.txtExemptionMultiple.TabIndex = 4;
            // 
            // txtMaximumGarnishment
            // 
            this.txtMaximumGarnishment.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtMaximumGarnishment.CausesValidation = false;
            this.txtMaximumGarnishment.DigitsLeft = 3;
            this.txtMaximumGarnishment.DigitsRight = 2;
            this.txtMaximumGarnishment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaximumGarnishment.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaximumGarnishment.Location = new System.Drawing.Point(10, 3);
            this.txtMaximumGarnishment.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtMaximumGarnishment.Name = "txtMaximumGarnishment";
            this.txtMaximumGarnishment.NumericFormat = CMCommon.Enumerators.NumberFormat.Percentage;
            this.txtMaximumGarnishment.RangeTextID = "";
            this.txtMaximumGarnishment.Size = new System.Drawing.Size(89, 19);
            this.txtMaximumGarnishment.TabIndex = 1;
            // 
            // txtMaxPercentInArrears
            // 
            this.txtMaxPercentInArrears.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtMaxPercentInArrears.CausesValidation = false;
            this.txtMaxPercentInArrears.DigitsLeft = 3;
            this.txtMaxPercentInArrears.DigitsRight = 2;
            this.txtMaxPercentInArrears.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaxPercentInArrears.Enabled = false;
            this.txtMaxPercentInArrears.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxPercentInArrears.Location = new System.Drawing.Point(690, 3);
            this.txtMaxPercentInArrears.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtMaxPercentInArrears.Name = "txtMaxPercentInArrears";
            this.txtMaxPercentInArrears.NumericFormat = CMCommon.Enumerators.NumberFormat.Percentage;
            this.txtMaxPercentInArrears.RangeTextID = "";
            this.txtMaxPercentInArrears.Size = new System.Drawing.Size(114, 19);
            this.txtMaxPercentInArrears.TabIndex = 3;
            // 
            // txtMinimumWage
            // 
            this.txtMinimumWage.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.txtMinimumWage.CausesValidation = false;
            this.txtMinimumWage.DigitsLeft = 7;
            this.txtMinimumWage.DigitsRight = 2;
            this.txtMinimumWage.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinimumWage.Location = new System.Drawing.Point(690, 28);
            this.txtMinimumWage.MinimumSize = new System.Drawing.Size(25, 18);
            this.txtMinimumWage.Name = "txtMinimumWage";
            this.txtMinimumWage.NumericFormat = CMCommon.Enumerators.NumberFormat.Currency;
            this.txtMinimumWage.RangeTextID = "";
            this.txtMinimumWage.Size = new System.Drawing.Size(114, 20);
            this.txtMinimumWage.TabIndex = 5;
            // 
            // grpGarnishments
            // 
            this.grpGarnishments.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpGarnishments.Controls.Add(this.gvGarnishments);
            this.grpGarnishments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGarnishments.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGarnishments.HeaderText = "Garnishments";
            this.grpGarnishments.Location = new System.Drawing.Point(3, 83);
            this.grpGarnishments.Name = "grpGarnishments";
            this.grpGarnishments.Size = new System.Drawing.Size(823, 241);
            this.grpGarnishments.TabIndex = 0;
            this.grpGarnishments.TabStop = false;
            this.grpGarnishments.Tag = "IDS_GARNISHMENTS";
            this.grpGarnishments.Text = "Garnishments";
            // 
            // gvGarnishments
            // 
            this.gvGarnishments.AllowDeleteRow_DirtyFlag = false;
            this.gvGarnishments.AllowDrop = true;
            this.gvGarnishments.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvGarnishments.ControlEnabled = true;
            this.gvGarnishments.DeleteFirst = true;
            this.gvGarnishments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvGarnishments.DragDropInUse = false;
            this.gvGarnishments.DuplicateKeysAllowed = true;
            this.gvGarnishments.Encrypt = false;
            this.gvGarnishments.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvGarnishments.Font = new System.Drawing.Font("Arial", 8F);
            this.gvGarnishments.IsDataLoading = false;
            this.gvGarnishments.IsTitlesGrouped = false;
            this.gvGarnishments.KeyFieldColumn = null;
            this.gvGarnishments.LineTypeColumn = null;
            this.gvGarnishments.LoadRow = null;
            this.gvGarnishments.LoadRow2 = null;
            this.gvGarnishments.LoadTable = null;
            this.gvGarnishments.Location = new System.Drawing.Point(2, 18);
            // 
            // 
            // 
            this.gvGarnishments.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvGarnishments.MasterTemplate.AllowAddNewRow = false;
            this.gvGarnishments.MasterTemplate.AllowCellContextMenu = false;
            this.gvGarnishments.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvGarnishments.MasterTemplate.AllowColumnReorder = false;
            this.gvGarnishments.MasterTemplate.AllowEditRow = false;
            this.gvGarnishments.MasterTemplate.AllowRowResize = false;
            this.gvGarnishments.MasterTemplate.AutoGenerateColumns = false;
            this.gvGarnishments.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvGarnishments.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvGarnishments.MasterTemplate.EnableSorting = false;
            this.gvGarnishments.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvGarnishments.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvGarnishments.MasterTemplate.ShowFilteringRow = false;
            this.gvGarnishments.Name = "gvGarnishments";
            this.gvGarnishments.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvGarnishments.OnlyEnableIf = null;
            this.gvGarnishments.SaveRow = null;
            this.gvGarnishments.SaveRow2 = null;
            this.gvGarnishments.SaveTable = null;
            this.gvGarnishments.ShowGroupPanel = false;
            this.gvGarnishments.Size = new System.Drawing.Size(819, 221);
            this.gvGarnishments.TabIndex = 0;
            this.gvGarnishments.Text = "cmGrid1";
            this.gvGarnishments.UnboundDataSource = null;
            this.gvGarnishments.UseInsertTags = true;
            this.gvGarnishments.UserDeletingRow += new Telerik.WinControls.UI.GridViewRowCancelEventHandler(this.gvGarnishments_UserDeletingRow);
            this.gvGarnishments.UserDeletedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvGarnishments_UserDeletedRow);
            this.gvGarnishments.DoubleClick += new System.EventHandler(this.gvGarnishments_DoubleClick);
            // 
            // pvLeave
            // 
            this.pvLeave.Controls.Add(this.tlpLeave);
            this.pvLeave.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvLeave.ItemSize = new System.Drawing.SizeF(59F, 28F);
            this.pvLeave.Location = new System.Drawing.Point(11, 37);
            this.pvLeave.Name = "pvLeave";
            this.pvLeave.Size = new System.Drawing.Size(857, 431);
            this.pvLeave.Tag = "IDS_LEAVE";
            this.pvLeave.Text = "Leave";
            // 
            // tlpLeave
            // 
            this.tlpLeave.ColumnCount = 2;
            this.tlpLeave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpLeave.Controls.Add(this.grpLeaveAttachedCodes, 0, 1);
            this.tlpLeave.Controls.Add(this.grpLeaveTotals, 0, 3);
            this.tlpLeave.Controls.Add(this.lblLeaveHeader, 0, 0);
            this.tlpLeave.Controls.Add(this.btnLeaveReport, 1, 0);
            this.tlpLeave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeave.Location = new System.Drawing.Point(0, 0);
            this.tlpLeave.Name = "tlpLeave";
            this.tlpLeave.RowCount = 5;
            this.tlpLeave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpLeave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLeave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlpLeave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLeave.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlpLeave.Size = new System.Drawing.Size(857, 431);
            this.tlpLeave.TabIndex = 0;
            // 
            // grpLeaveAttachedCodes
            // 
            this.grpLeaveAttachedCodes.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpLeave.SetColumnSpan(this.grpLeaveAttachedCodes, 2);
            this.grpLeaveAttachedCodes.Controls.Add(this.gvLeaveAttachedCodes);
            this.grpLeaveAttachedCodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLeaveAttachedCodes.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLeaveAttachedCodes.HeaderText = "IDS_ATTACHED_CODES";
            this.grpLeaveAttachedCodes.Location = new System.Drawing.Point(3, 39);
            this.grpLeaveAttachedCodes.Name = "grpLeaveAttachedCodes";
            this.grpLeaveAttachedCodes.Size = new System.Drawing.Size(851, 186);
            this.grpLeaveAttachedCodes.TabIndex = 44;
            this.grpLeaveAttachedCodes.TabStop = false;
            this.grpLeaveAttachedCodes.Tag = "IDS_ATTACHED_CODES";
            this.grpLeaveAttachedCodes.Text = "IDS_ATTACHED_CODES";
            // 
            // gvLeaveAttachedCodes
            // 
            this.gvLeaveAttachedCodes.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvLeaveAttachedCodes.ControlEnabled = true;
            this.gvLeaveAttachedCodes.DeleteFirst = true;
            this.gvLeaveAttachedCodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvLeaveAttachedCodes.DragDropInUse = false;
            this.gvLeaveAttachedCodes.DuplicateKeysAllowed = true;
            this.gvLeaveAttachedCodes.EnableKeyMap = true;
            this.gvLeaveAttachedCodes.Encrypt = false;
            this.gvLeaveAttachedCodes.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvLeaveAttachedCodes.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvLeaveAttachedCodes.HideSelection = true;
            this.gvLeaveAttachedCodes.IsDataLoading = false;
            this.gvLeaveAttachedCodes.IsTitlesGrouped = false;
            this.gvLeaveAttachedCodes.KeyFieldColumn = null;
            this.gvLeaveAttachedCodes.LineTypeColumn = null;
            this.gvLeaveAttachedCodes.LoadRow = null;
            this.gvLeaveAttachedCodes.LoadRow2 = null;
            this.gvLeaveAttachedCodes.LoadTable = null;
            this.gvLeaveAttachedCodes.Location = new System.Drawing.Point(2, 18);
            // 
            // 
            // 
            this.gvLeaveAttachedCodes.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvLeaveAttachedCodes.MasterTemplate.AllowCellContextMenu = false;
            this.gvLeaveAttachedCodes.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvLeaveAttachedCodes.MasterTemplate.AllowColumnReorder = false;
            this.gvLeaveAttachedCodes.MasterTemplate.AllowRowResize = false;
            this.gvLeaveAttachedCodes.MasterTemplate.AutoGenerateColumns = false;
            this.gvLeaveAttachedCodes.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvLeaveAttachedCodes.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvLeaveAttachedCodes.MasterTemplate.EnableSorting = false;
            this.gvLeaveAttachedCodes.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvLeaveAttachedCodes.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvLeaveAttachedCodes.MasterTemplate.ShowFilteringRow = false;
            this.gvLeaveAttachedCodes.Name = "gvLeaveAttachedCodes";
            this.gvLeaveAttachedCodes.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvLeaveAttachedCodes.OnlyEnableIf = null;
            this.gvLeaveAttachedCodes.SaveRow = null;
            this.gvLeaveAttachedCodes.SaveRow2 = null;
            this.gvLeaveAttachedCodes.SaveTable = null;
            this.gvLeaveAttachedCodes.ShowGroupPanel = false;
            this.gvLeaveAttachedCodes.Size = new System.Drawing.Size(847, 166);
            this.gvLeaveAttachedCodes.TabIndex = 45;
            this.gvLeaveAttachedCodes.Text = "cmGrid1";
            this.gvLeaveAttachedCodes.UnboundDataSource = null;
            this.gvLeaveAttachedCodes.UseInsertTags = true;
            this.gvLeaveAttachedCodes.UserAddedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvLeaveAttachedCodes_UserAddedRow);
            this.gvLeaveAttachedCodes.UserDeletedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvLeaveAttachedCodes_UserDeletedRow);
            this.gvLeaveAttachedCodes.DefaultValuesNeeded += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvLeaveAttachedCodes_DefaultValuesNeeded);
            this.gvLeaveAttachedCodes.CellValueChanged += new Telerik.WinControls.UI.GridViewCellEventHandler(this.gvLeaveAttachedCodes_CellValueChanged);
            // 
            // grpLeaveTotals
            // 
            this.grpLeaveTotals.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpLeave.SetColumnSpan(this.grpLeaveTotals, 2);
            this.grpLeaveTotals.Controls.Add(this.gvLeaveTotals);
            this.grpLeaveTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLeaveTotals.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLeaveTotals.HeaderText = "IDS_LEAVE_TOTALS";
            this.grpLeaveTotals.Location = new System.Drawing.Point(3, 236);
            this.grpLeaveTotals.Name = "grpLeaveTotals";
            this.grpLeaveTotals.Size = new System.Drawing.Size(851, 186);
            this.grpLeaveTotals.TabIndex = 46;
            this.grpLeaveTotals.TabStop = false;
            this.grpLeaveTotals.Tag = "IDS_LEAVE_TOTALS";
            this.grpLeaveTotals.Text = "IDS_LEAVE_TOTALS";
            // 
            // gvLeaveTotals
            // 
            this.gvLeaveTotals.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.gvLeaveTotals.ControlEnabled = true;
            this.gvLeaveTotals.DeleteFirst = true;
            this.gvLeaveTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvLeaveTotals.DragDropInUse = false;
            this.gvLeaveTotals.DuplicateKeysAllowed = true;
            this.gvLeaveTotals.Encrypt = false;
            this.gvLeaveTotals.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvLeaveTotals.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvLeaveTotals.IsDataLoading = false;
            this.gvLeaveTotals.IsTitlesGrouped = false;
            this.gvLeaveTotals.KeyFieldColumn = null;
            this.gvLeaveTotals.LineTypeColumn = null;
            this.gvLeaveTotals.LoadRow = null;
            this.gvLeaveTotals.LoadRow2 = null;
            this.gvLeaveTotals.LoadTable = null;
            this.gvLeaveTotals.Location = new System.Drawing.Point(2, 18);
            // 
            // 
            // 
            this.gvLeaveTotals.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvLeaveTotals.MasterTemplate.AllowAddNewRow = false;
            this.gvLeaveTotals.MasterTemplate.AllowCellContextMenu = false;
            this.gvLeaveTotals.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvLeaveTotals.MasterTemplate.AllowColumnReorder = false;
            this.gvLeaveTotals.MasterTemplate.AllowDeleteRow = false;
            this.gvLeaveTotals.MasterTemplate.AllowRowResize = false;
            this.gvLeaveTotals.MasterTemplate.AutoGenerateColumns = false;
            this.gvLeaveTotals.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvLeaveTotals.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvLeaveTotals.MasterTemplate.EnableSorting = false;
            this.gvLeaveTotals.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvLeaveTotals.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvLeaveTotals.MasterTemplate.ShowFilteringRow = false;
            this.gvLeaveTotals.Name = "gvLeaveTotals";
            this.gvLeaveTotals.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvLeaveTotals.OnlyEnableIf = null;
            this.gvLeaveTotals.SaveRow = null;
            this.gvLeaveTotals.SaveRow2 = null;
            this.gvLeaveTotals.SaveTable = null;
            this.gvLeaveTotals.ShowGroupPanel = false;
            this.gvLeaveTotals.Size = new System.Drawing.Size(847, 166);
            this.gvLeaveTotals.TabIndex = 47;
            this.gvLeaveTotals.Text = "cmGrid1";
            this.gvLeaveTotals.UnboundDataSource = null;
            this.gvLeaveTotals.UseInsertTags = true;
            this.gvLeaveTotals.CellValueChanged += new Telerik.WinControls.UI.GridViewCellEventHandler(this.gvLeaveTotals_CellValueChanged);
            // 
            // lblLeaveHeader
            // 
            this.lblLeaveHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLeaveHeader.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeaveHeader.Location = new System.Drawing.Point(3, 3);
            this.lblLeaveHeader.Name = "lblLeaveHeader";
            this.lblLeaveHeader.Size = new System.Drawing.Size(681, 30);
            this.lblLeaveHeader.TabIndex = 0;
            this.lblLeaveHeader.Tag = "IDS_LEAVE_HEADER";
            this.lblLeaveHeader.Text = "IDS_LEAVE_HEADER";
            // 
            // btnLeaveReport
            // 
            this.btnLeaveReport.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLeaveReport.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeaveReport.Location = new System.Drawing.Point(690, 3);
            this.btnLeaveReport.Name = "btnLeaveReport";
            this.btnLeaveReport.Size = new System.Drawing.Size(164, 24);
            this.btnLeaveReport.TabIndex = 48;
            this.btnLeaveReport.Tag = "IDS_LEAVE_REPORT";
            this.btnLeaveReport.Text = "Leave Report";
            this.btnLeaveReport.Click += new System.EventHandler(this.btnLeaveReport_Click);
            // 
            // pvDirectDeposit
            // 
            this.pvDirectDeposit.Controls.Add(this.tlpDirectDeposit);
            this.pvDirectDeposit.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvDirectDeposit.ItemSize = new System.Drawing.SizeF(99F, 28F);
            this.pvDirectDeposit.Location = new System.Drawing.Point(11, 37);
            this.pvDirectDeposit.Name = "pvDirectDeposit";
            this.pvDirectDeposit.Size = new System.Drawing.Size(857, 431);
            this.pvDirectDeposit.Tag = "IDS_DIRECT_DEPOSIT";
            this.pvDirectDeposit.Text = "Direct Deposit";
            // 
            // tlpDirectDeposit
            // 
            this.tlpDirectDeposit.ColumnCount = 3;
            this.tlpDirectDeposit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDirectDeposit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpDirectDeposit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpDirectDeposit.Controls.Add(this.lblDirectDepositHeader, 0, 0);
            this.tlpDirectDeposit.Controls.Add(this.btnDirectDepositReport, 2, 0);
            this.tlpDirectDeposit.Controls.Add(this.radGroupBox4, 0, 1);
            this.tlpDirectDeposit.Controls.Add(this.btnAddDDRow, 1, 0);
            this.tlpDirectDeposit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDirectDeposit.Location = new System.Drawing.Point(0, 0);
            this.tlpDirectDeposit.Name = "tlpDirectDeposit";
            this.tlpDirectDeposit.RowCount = 2;
            this.tlpDirectDeposit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpDirectDeposit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDirectDeposit.Size = new System.Drawing.Size(857, 431);
            this.tlpDirectDeposit.TabIndex = 0;
            // 
            // lblDirectDepositHeader
            // 
            this.lblDirectDepositHeader.AutoSize = false;
            this.lblDirectDepositHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDirectDepositHeader.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDirectDepositHeader.Location = new System.Drawing.Point(3, 3);
            this.lblDirectDepositHeader.Name = "lblDirectDepositHeader";
            this.lblDirectDepositHeader.Size = new System.Drawing.Size(531, 30);
            this.lblDirectDepositHeader.TabIndex = 0;
            this.lblDirectDepositHeader.Tag = "IDS_DIRECT_DEPOSIT_HEADER";
            this.lblDirectDepositHeader.Text = "IDS_DIRECT_DEPOSIT_HEADER";
            // 
            // btnDirectDepositReport
            // 
            this.btnDirectDepositReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDirectDepositReport.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirectDepositReport.Location = new System.Drawing.Point(700, 3);
            this.btnDirectDepositReport.Name = "btnDirectDepositReport";
            this.btnDirectDepositReport.Size = new System.Drawing.Size(154, 24);
            this.btnDirectDepositReport.TabIndex = 2;
            this.btnDirectDepositReport.Tag = "IDS_DIRECT_DEPOSIT_REPORT";
            this.btnDirectDepositReport.Text = "*Direct Deposit Report*";
            this.btnDirectDepositReport.Click += new System.EventHandler(this.btnDirectDepositReport_Click);
            // 
            // radGroupBox4
            // 
            this.radGroupBox4.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.tlpDirectDeposit.SetColumnSpan(this.radGroupBox4, 3);
            this.radGroupBox4.Controls.Add(this.tlpDirectDepositInfo);
            this.radGroupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radGroupBox4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Italic);
            this.radGroupBox4.HeaderText = "*Direct Deposit Information*";
            this.radGroupBox4.Location = new System.Drawing.Point(3, 39);
            this.radGroupBox4.Name = "radGroupBox4";
            this.radGroupBox4.Size = new System.Drawing.Size(851, 389);
            this.radGroupBox4.TabIndex = 3;
            this.radGroupBox4.Tag = "IDS_DIRECT_DEPOSIT_INFORMATION";
            this.radGroupBox4.Text = "*Direct Deposit Information*";
            // 
            // tlpDirectDepositInfo
            // 
            this.tlpDirectDepositInfo.ColumnCount = 2;
            this.tlpDirectDepositInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDirectDepositInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDirectDepositInfo.Controls.Add(this.gvDirectDeposit, 0, 0);
            this.tlpDirectDepositInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDirectDepositInfo.Location = new System.Drawing.Point(2, 18);
            this.tlpDirectDepositInfo.Name = "tlpDirectDepositInfo";
            this.tlpDirectDepositInfo.RowCount = 2;
            this.tlpDirectDepositInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDirectDepositInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDirectDepositInfo.Size = new System.Drawing.Size(847, 369);
            this.tlpDirectDepositInfo.TabIndex = 1;
            // 
            // gvDirectDeposit
            // 
            this.gvDirectDeposit.AllowDrop = true;
            this.gvDirectDeposit.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically;
            this.tlpDirectDepositInfo.SetColumnSpan(this.gvDirectDeposit, 2);
            this.gvDirectDeposit.ControlEnabled = true;
            this.gvDirectDeposit.DeleteFirst = true;
            this.gvDirectDeposit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvDirectDeposit.DragDropInUse = false;
            this.gvDirectDeposit.DuplicateKeysAllowed = true;
            this.gvDirectDeposit.Encrypt = false;
            this.gvDirectDeposit.EnterKeyMode = Telerik.WinControls.UI.RadGridViewEnterKeyMode.EnterMovesToNextCell;
            this.gvDirectDeposit.Font = new System.Drawing.Font("Arial", 8.25F);
            this.gvDirectDeposit.IsDataLoading = false;
            this.gvDirectDeposit.IsTitlesGrouped = false;
            this.gvDirectDeposit.KeyFieldColumn = null;
            this.gvDirectDeposit.LineTypeColumn = null;
            this.gvDirectDeposit.LoadRow = null;
            this.gvDirectDeposit.LoadRow2 = null;
            this.gvDirectDeposit.LoadTable = null;
            this.gvDirectDeposit.Location = new System.Drawing.Point(3, 3);
            // 
            // 
            // 
            this.gvDirectDeposit.MasterTemplate.AddNewRowPosition = Telerik.WinControls.UI.SystemRowPosition.Bottom;
            this.gvDirectDeposit.MasterTemplate.AllowAddNewRow = false;
            this.gvDirectDeposit.MasterTemplate.AllowCellContextMenu = false;
            this.gvDirectDeposit.MasterTemplate.AllowColumnHeaderContextMenu = false;
            this.gvDirectDeposit.MasterTemplate.AllowColumnReorder = false;
            this.gvDirectDeposit.MasterTemplate.AllowEditRow = false;
            this.gvDirectDeposit.MasterTemplate.AllowRowResize = false;
            this.gvDirectDeposit.MasterTemplate.AutoGenerateColumns = false;
            this.gvDirectDeposit.MasterTemplate.ClipboardCopyMode = Telerik.WinControls.UI.GridViewClipboardCopyMode.Disable;
            this.gvDirectDeposit.MasterTemplate.ClipboardPasteMode = Telerik.WinControls.UI.GridViewClipboardPasteMode.Disable;
            this.gvDirectDeposit.MasterTemplate.EnableSorting = false;
            this.gvDirectDeposit.MasterTemplate.SelectionMode = Telerik.WinControls.UI.GridViewSelectionMode.CellSelect;
            this.gvDirectDeposit.MasterTemplate.ShowFilterCellOperatorText = false;
            this.gvDirectDeposit.MasterTemplate.ShowFilteringRow = false;
            this.gvDirectDeposit.Name = "gvDirectDeposit";
            this.gvDirectDeposit.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.EnterMovesToNextCell;
            this.gvDirectDeposit.OnlyEnableIf = null;
            this.tlpDirectDepositInfo.SetRowSpan(this.gvDirectDeposit, 2);
            this.gvDirectDeposit.SaveRow = null;
            this.gvDirectDeposit.SaveRow2 = null;
            this.gvDirectDeposit.SaveTable = null;
            this.gvDirectDeposit.ShowGroupPanel = false;
            this.gvDirectDeposit.Size = new System.Drawing.Size(841, 363);
            this.gvDirectDeposit.TabIndex = 1;
            this.gvDirectDeposit.Text = "cmGrid1";
            this.gvDirectDeposit.UnboundDataSource = null;
            this.gvDirectDeposit.UseInsertTags = true;
            this.gvDirectDeposit.UserDeletingRow += new Telerik.WinControls.UI.GridViewRowCancelEventHandler(this.gvDirectDeposit_UserDeletingRow);
            this.gvDirectDeposit.UserDeletedRow += new Telerik.WinControls.UI.GridViewRowEventHandler(this.gvDirectDeposit_UserDeletedRow);
            this.gvDirectDeposit.DoubleClick += new System.EventHandler(this.gvDirectDeposit_DoubleClick);
            // 
            // btnAddDDRow
            // 
            this.btnAddDDRow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddDDRow.Location = new System.Drawing.Point(540, 3);
            this.btnAddDDRow.Name = "btnAddDDRow";
            this.btnAddDDRow.Size = new System.Drawing.Size(154, 24);
            this.btnAddDDRow.TabIndex = 1;
            this.btnAddDDRow.Tag = "IDS_ADD_NEW_ROW";
            this.btnAddDDRow.Text = "*Add New Row*";
            this.btnAddDDRow.Click += new System.EventHandler(this.btnAddDDRow_Click);
            // 
            // pvNotes
            // 
            this.pvNotes.Controls.Add(this.cmNotes1);
            this.pvNotes.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvNotes.ItemSize = new System.Drawing.SizeF(58F, 28F);
            this.pvNotes.Location = new System.Drawing.Point(11, 37);
            this.pvNotes.Name = "pvNotes";
            this.pvNotes.Size = new System.Drawing.Size(857, 431);
            this.pvNotes.Tag = "IDS_NOTES";
            this.pvNotes.Text = "Notes";
            // 
            // cmNotes1
            // 
            this.cmNotes1.ButtonHeight = 31F;
            this.cmNotes1.ButtonWidth = 118F;
            this.cmNotes1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmNotes1.EmbeddedResourceID = "IDS_EMPLOYEE";
            this.cmNotes1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmNotes1.Location = new System.Drawing.Point(0, 0);
            this.cmNotes1.Name = "cmNotes1";
            this.cmNotes1.ShowHeader = true;
            this.cmNotes1.Size = new System.Drawing.Size(857, 431);
            this.cmNotes1.TabIndex = 0;
            // 
            // pvAttachments
            // 
            this.pvAttachments.Controls.Add(this.cmAttachments);
            this.pvAttachments.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvAttachments.ItemSize = new System.Drawing.SizeF(91F, 28F);
            this.pvAttachments.Location = new System.Drawing.Point(11, 37);
            this.pvAttachments.Name = "pvAttachments";
            this.pvAttachments.Size = new System.Drawing.Size(857, 431);
            this.pvAttachments.Tag = "IDS_ATTACHMENTS";
            this.pvAttachments.Text = "Attachments";
            // 
            // cmAttachments
            // 
            this.cmAttachments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmAttachments.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmAttachments.Location = new System.Drawing.Point(0, 0);
            this.cmAttachments.MasterKey = "";
            this.cmAttachments.Module = CMCommon.Enumerators.Module.Payroll;
            this.cmAttachments.Name = "cmAttachments";
            this.cmAttachments.Size = new System.Drawing.Size(857, 431);
            this.cmAttachments.TabIndex = 0;
            // 
            // pvUDFs
            // 
            this.pvUDFs.Controls.Add(this.cmUserDefinedFieldsControl);
            this.pvUDFs.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pvUDFs.ItemSize = new System.Drawing.SizeF(94F, 28F);
            this.pvUDFs.Location = new System.Drawing.Point(11, 37);
            this.pvUDFs.Name = "pvUDFs";
            this.pvUDFs.Size = new System.Drawing.Size(857, 435);
            this.pvUDFs.Tag = "IDS_UDF_TAB";
            this.pvUDFs.Text = "User Defined";
            // 
            // cmUserDefinedFieldsControl
            // 
            this.cmUserDefinedFieldsControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmUserDefinedFieldsControl.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmUserDefinedFieldsControl.Location = new System.Drawing.Point(0, 0);
            this.cmUserDefinedFieldsControl.Name = "cmUserDefinedFieldsControl";
            this.cmUserDefinedFieldsControl.ResourceID = "IDS_PR_UDF_HEADER";
            this.cmUserDefinedFieldsControl.ShowHeaderText = false;
            this.cmUserDefinedFieldsControl.ShowInnerBorder = true;
            this.cmUserDefinedFieldsControl.Size = new System.Drawing.Size(857, 435);
            this.cmUserDefinedFieldsControl.TabIndex = 0;
            this.cmUserDefinedFieldsControl.TabStop = false;
            // 
            // PREmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 675);
            this.Controls.Add(this.tlpPrimary);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HelpID = "PR_Emp_Manage_window";
            this.MinimumSize = new System.Drawing.Size(845, 582);
            this.Name = "PREmployeeManagement";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Tag = "IDS_PR_EMPLOYEE_MANAGEMENT";
            this.Text = "PREmployeeManagement";
            this.EditModeChanged += new System.EventHandler<System.EventArgs>(this.PREmployeeManagement_EditModeChanged);
            this.tlpPrimary.ResumeLayout(false);
            this.tlpPrimary.PerformLayout();
            this.tlpHeaderSection.ResumeLayout(false);
            this.tlpHeaderSection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseTSheetsToAdjustHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeEditable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlFilingStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblFilingStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSuffix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLastName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmployeeName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFirstName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSSN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEmployeeImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSSN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pvPrimary)).EndInit();
            this.pvPrimary.ResumeLayout(false);
            this.pvGeneralInformation.ResumeLayout(false);
            this.tlpGeneralInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlEmployeeInformation)).EndInit();
            this.pnlEmployeeInformation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpEmployeeInformation)).EndInit();
            this.grpEmployeeInformation.ResumeLayout(false);
            this.tlpEmployeeInfo.ResumeLayout(false);
            this.tlpEmployeeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtbytStatusType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmergencyPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCellNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPhoneNbr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblTerminationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmergencyPhoneNbr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmergencyContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNameUsed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNameUsed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAddress1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddress1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAddress2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddress2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblZIP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCellNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblBirthDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSeniorityDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblHireDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtZipMasked)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmergencyContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhoneNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPayInformation)).EndInit();
            this.pnlPayInformation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpPayInformation)).EndInit();
            this.grpPayInformation.ResumeLayout(false);
            this.tlpPayInformation.ResumeLayout(false);
            this.tlpPayInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiteLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSiteLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPaymentType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPayPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLastRaise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlPaymentType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ddlPayPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCheckLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlLastCheckInformation)).EndInit();
            this.pnlLastCheckInformation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpLastCheckInfo)).EndInit();
            this.grpLastCheckInfo.ResumeLayout(false);
            this.tlpLastCheck.ResumeLayout(false);
            this.tlpLastCheck.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblLastCheckNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCheckAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLastCheckNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCheckAmount)).EndInit();
            this.pvYTDSummary.ResumeLayout(false);
            this.tlpYTD.ResumeLayout(false);
            this.tlpYTD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnHistoryReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnW2Preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYTDHistory)).EndInit();
            this.grpYTDHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvYTDHistory.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvYTDHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpYTDSummary)).EndInit();
            this.grpYTDSummary.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lblYTDHeader)).EndInit();
            this.pvPayRatesTaxes.ResumeLayout(false);
            this.tlpPayRatesTaxes.ResumeLayout(false);
            this.tlpPayRatesTaxes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpPayRates)).EndInit();
            this.grpPayRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvPayRates.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPayRates)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpTaxInfo)).EndInit();
            this.grpTaxInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvTaxInfo.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTaxInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpW2Info)).EndInit();
            this.grpW2Info.ResumeLayout(false);
            this.grpW2Info.PerformLayout();
            this.tlpW2Info.ResumeLayout(false);
            this.tlpW2Info.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkThirdPartySickPay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkRetirementPlan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkStatutoryEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblAdditionalShelter)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOtherDependents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseNewW4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseW4Step2c)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOtherIncome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblQualifyingChildren)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblOvertimeCode)).EndInit();
            this.pvBenefitsDeductions.ResumeLayout(false);
            this.tlpBenefitsDeductions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnBenefitsDeductionsReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddNewRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblBenefitsDeductionsHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pvSubBenefitsDeductionsGarnishments)).EndInit();
            this.pvSubBenefitsDeductionsGarnishments.ResumeLayout(false);
            this.pvSubBenefitsDeductions.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvBenefitsDeductions.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBenefitsDeductions)).EndInit();
            this.pvSubGarnishments.ResumeLayout(false);
            this.tlpSubGarnishments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGarnishmentsEmployeeInformaiton)).EndInit();
            this.grpGarnishmentsEmployeeInformaiton.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblMaximumGarnishment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblExemptionMultiple)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblMaxPercentInArrears)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblMinimumWage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkInArrears)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGarnishments)).EndInit();
            this.grpGarnishments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvGarnishments.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGarnishments)).EndInit();
            this.pvLeave.ResumeLayout(false);
            this.tlpLeave.ResumeLayout(false);
            this.tlpLeave.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpLeaveAttachedCodes)).EndInit();
            this.grpLeaveAttachedCodes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveAttachedCodes.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveAttachedCodes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLeaveTotals)).EndInit();
            this.grpLeaveTotals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveTotals.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLeaveTotals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeaveHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeaveReport)).EndInit();
            this.pvDirectDeposit.ResumeLayout(false);
            this.tlpDirectDeposit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lblDirectDepositHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDirectDepositReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox4)).EndInit();
            this.radGroupBox4.ResumeLayout(false);
            this.tlpDirectDepositInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvDirectDeposit.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDirectDeposit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddDDRow)).EndInit();
            this.pvNotes.ResumeLayout(false);
            this.pvAttachments.ResumeLayout(false);
            this.pvUDFs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Variable Declarations ==================
        // Variables used for layout and header controls
        //AR - 06/24/2026 - PBI 32488
        protected System.Windows.Forms.TableLayoutPanel tlpPrimary;
        protected System.Windows.Forms.TableLayoutPanel tlpHeaderSection;
        protected CMCommon.CustomControls.cmFormHeader cmFormHeader;
        protected CMCommon.ButtonGroups.ucButtonCommonNine ucButtonCommonNine;
        protected Telerik.WinControls.UI.RadPageView pvPrimary;
        protected Telerik.WinControls.UI.RadPageView pvSubBenefitsDeductionsGarnishments;
        protected Telerik.WinControls.UI.RadLabel lblEmployeeNumber;
        protected Telerik.WinControls.UI.RadLabel lblEmployeeName;
        protected CMCommon.AutoFill.cmAutoFill cmEmployeeNumber;
        protected Telerik.WinControls.UI.RadTextBox txtFirstName;
        protected Telerik.WinControls.UI.RadTextBox txtMI;
        protected Telerik.WinControls.UI.RadLabel lblSSN;
        protected Telerik.WinControls.UI.RadLabel lblDepartment;
        protected Telerik.WinControls.UI.RadLabel lblFilingStatus;
        protected CMCommon.AutoFill.cmAutoFill cmDepartment;
        protected Telerik.WinControls.UI.RadPageViewPage pvGeneralInformation;
        protected Telerik.WinControls.UI.RadPageViewPage pvYTDSummary;
        protected Telerik.WinControls.UI.RadPageViewPage pvPayRatesTaxes;
        protected Telerik.WinControls.UI.RadPageViewPage pvBenefitsDeductions;
        protected Telerik.WinControls.UI.RadPageViewPage pvLeave;
        protected Telerik.WinControls.UI.RadPageViewPage pvDirectDeposit;
        protected Telerik.WinControls.UI.RadPageViewPage pvUDFs;
        protected Telerik.WinControls.UI.RadPageViewPage pvNotes;
        protected Telerik.WinControls.UI.RadPageViewPage pvAttachments;
        protected Telerik.WinControls.UI.RadPageViewPage pvSubBenefitsDeductions;
        protected Telerik.WinControls.UI.RadPageViewPage pvSubGarnishments;
        protected Telerik.WinControls.UI.RadPanel pnlEmployeeInformation;
        protected Telerik.WinControls.UI.RadGroupBox grpEmployeeInformation;
        protected System.Windows.Forms.TableLayoutPanel tlpEmployeeInfo;
        protected Telerik.WinControls.UI.RadGroupBox grpPayInformation;
        protected System.Windows.Forms.TableLayoutPanel tlpPayInformation;
        protected Telerik.WinControls.UI.RadPanel pnlPayInformation;
        protected Telerik.WinControls.UI.RadPanel pnlLastCheckInformation;
        protected Telerik.WinControls.UI.RadGroupBox grpLastCheckInfo;
        protected System.Windows.Forms.TableLayoutPanel tlpLastCheck;
        protected Telerik.WinControls.UI.RadLabel lblNameUsed;
        protected Telerik.WinControls.UI.RadTextBox txtNameUsed;
        protected Telerik.WinControls.UI.RadTextBox txtCity;
        protected Telerik.WinControls.UI.RadLabel lblTitle;
        protected Telerik.WinControls.UI.RadTextBox txtPosition;
        protected Telerik.WinControls.UI.RadLabel lblAddress1;
        protected Telerik.WinControls.UI.RadTextBox txtAddress1;
        protected Telerik.WinControls.UI.RadLabel lblAddress2;
        protected Telerik.WinControls.UI.RadTextBox txtAddress2;
        protected Telerik.WinControls.UI.RadTextBox txtState;
        protected Telerik.WinControls.UI.RadLabel lblCity;
        protected Telerik.WinControls.UI.RadLabel lblState;
        protected Telerik.WinControls.UI.RadLabel lblZIP;
        protected Telerik.WinControls.UI.RadLabel lblBirthDate;
        protected Telerik.WinControls.UI.RadLabel lblSeniorityDate;
        protected Telerik.WinControls.UI.RadLabel lblEmail;
        protected Telerik.WinControls.UI.RadTextBox txtEmail;
        protected Telerik.WinControls.UI.RadLabel lblPaymentType;
        protected Telerik.WinControls.UI.RadLabel lblPayPeriod;
        protected Telerik.WinControls.UI.RadLabel lblLastRaise;
        protected Telerik.WinControls.UI.RadLabel lblCheckLocation;
        protected Telerik.WinControls.UI.RadDropDownList ddlPaymentType;
        protected Telerik.WinControls.UI.RadDropDownList ddlPayPeriod;
        protected Telerik.WinControls.UI.RadTextBox txtCheckLocation;
        protected Telerik.WinControls.UI.RadLabel lblLastCheckNumber;
        protected Telerik.WinControls.UI.RadLabel lblCheckDate;
        protected Telerik.WinControls.UI.RadLabel lblCheckAmount;
        protected Telerik.WinControls.UI.RadTextBox txtLastCheckNumber;
        protected System.Windows.Forms.PictureBox pbEmployeeImage;
        protected System.Windows.Forms.TableLayoutPanel tlpYTD;
        protected Telerik.WinControls.UI.RadButton btnW2Preview;
        protected Telerik.WinControls.UI.RadGroupBox grpYTDHistory;
        protected Telerik.WinControls.UI.RadGroupBox grpYTDSummary;
        protected System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        protected Telerik.WinControls.UI.RadLabel lblYTDHeader;
        protected CMCommon.CustomControls.cmSummaryControl cmYTDSummary1;
        protected CMCommon.CustomControls.cmSummaryControl cmYTDSummary2;
        protected System.Windows.Forms.TableLayoutPanel tlpPayRatesTaxes;
        protected Telerik.WinControls.UI.RadGroupBox grpPayRates;
        protected Telerik.WinControls.UI.RadGroupBox grpTaxInfo;
        protected System.Windows.Forms.TableLayoutPanel tlpBenefitsDeductions;
        protected Telerik.WinControls.UI.RadLabel lblBenefitsDeductionsHeader;
        protected Telerik.WinControls.UI.RadButton btnBenefitsDeductionsReport;
        protected System.Windows.Forms.TableLayoutPanel tlpSubGarnishments;
        protected Telerik.WinControls.UI.RadGroupBox grpGarnishmentsEmployeeInformaiton;
        protected Telerik.WinControls.UI.RadGroupBox grpGarnishments;
        protected System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        protected Telerik.WinControls.UI.RadLabel lblMaximumGarnishment;
        protected Telerik.WinControls.UI.RadLabel lblExemptionMultiple;
        protected Telerik.WinControls.UI.RadLabel lblMaxPercentInArrears;
        protected Telerik.WinControls.UI.RadLabel lblMinimumWage;
        protected Telerik.WinControls.UI.RadCheckBox chkInArrears;
        protected Telerik.WinControls.UI.RadButton btnLeaveReport;
        protected System.Windows.Forms.TableLayoutPanel tlpLeave;
        protected Telerik.WinControls.UI.RadLabel lblLeaveHeader;
        protected System.Windows.Forms.TableLayoutPanel tlpDirectDeposit;
        protected Telerik.WinControls.UI.RadLabel lblDirectDepositHeader;
        protected Telerik.WinControls.UI.RadButton btnDirectDepositReport;
        protected CMCommon.CustomControls.cmNotesControl cmNotes1;
        protected CMCommon.CustomControls.cmAttachmentsControl cmAttachments;
        protected CMCommon.CustomControls.cmMaskedControlZipCode txtZipMasked;
        protected Telerik.WinControls.UI.RadTextBox txtSuffix;
        protected Telerik.WinControls.UI.RadTextBox txtLastName;
        protected Telerik.WinControls.UI.RadLabel lblEmergencyContact;
        protected Telerik.WinControls.UI.RadTextBox txtEmergencyContact;
        protected Telerik.WinControls.UI.RadTextBox txtCountry;
        protected Telerik.WinControls.UI.RadLabel lblCountry;
        protected Telerik.WinControls.UI.RadLabel lblEmergencyPhoneNbr;
        protected Telerik.WinControls.UI.RadLabel lblTerminationDate;
        protected Telerik.WinControls.UI.RadLabel lblPhoneNbr;
        protected Telerik.WinControls.UI.RadLabel lblCellNumber;
        protected Telerik.WinControls.UI.RadGroupBox radGroupBox4;
        protected Telerik.WinControls.UI.RadLabel lblHireDate;
        protected Telerik.WinControls.UI.RadLabel lblStatus;
        protected Telerik.WinControls.UI.RadDropDownList ddlFilingStatus;
        protected CMCommon.AutoFill.cmAutoFill txtStatusCode;
        protected Telerik.WinControls.UI.RadMaskedEditBox txtCheckAmount;
        protected Telerik.WinControls.UI.RadMaskedEditBox txtPhoneNumber;
        protected Telerik.WinControls.UI.RadMaskedEditBox txtEmergencyPhone;
        protected Telerik.WinControls.UI.RadMaskedEditBox txtCellNumber;
        protected CMCommon.CMGrid.CMGrid gvPayRates;
        protected Telerik.WinControls.UI.RadGroupBox grpW2Info;
        protected System.Windows.Forms.TableLayoutPanel tlpW2Info;
        protected Telerik.WinControls.UI.RadCheckBox chkRetirementPlan;
        protected Telerik.WinControls.UI.RadCheckBox chkStatutoryEmployee;
        protected CMCommon.CMGrid.CMGrid gvTaxInfo;
        protected Telerik.WinControls.UI.RadCheckBox chkThirdPartySickPay;
        protected CMCommon.AutoFill.cmAutoFill cmAdditionalShelter;
        protected Telerik.WinControls.UI.RadLabel lblAdditionalShelter;
        protected Telerik.WinControls.UI.RadButton btnAddNewRow;
        protected System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        protected Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        protected CMCommon.CMGrid.CMGrid gvBenefitsDeductions;
        protected Telerik.WinControls.UI.RadGroupBox grpLeaveTotals;
        protected CMCommon.CMGrid.CMGrid gvLeaveTotals;
        protected Telerik.WinControls.UI.RadGroupBox grpLeaveAttachedCodes;
        protected CMCommon.CMGrid.CMGrid gvLeaveAttachedCodes;
        protected CMCommon.CMGrid.CMGrid gvGarnishments;
        protected CMCommon.CustomControls.cmNumeric txtExemptionMultiple;
        protected CMCommon.CustomControls.cmNumeric txtMaximumGarnishment;
        protected CMCommon.CustomControls.cmNumeric txtMaxPercentInArrears;
        protected CMCommon.CustomControls.cmNumeric txtMinimumWage;
        protected Telerik.WinControls.UI.RadTextBox txtbytStatusType;
        protected CMCommon.CMGrid.CMGrid gvYTDHistory;
        protected Telerik.WinControls.UI.RadButton btnHistoryReport;
        protected System.Windows.Forms.TableLayoutPanel tlpDirectDepositInfo;
        protected CMCommon.CMGrid.CMGrid gvDirectDeposit;
        protected Telerik.WinControls.UI.RadButton btnAddDDRow;
        protected Telerik.WinControls.UI.RadLabel lblEmployeeEditable;
        protected Telerik.WinControls.UI.RadTextBox txtSiteLocation;
        protected Telerik.WinControls.UI.RadLabel lblSiteLocation;
        protected Telerik.WinControls.UI.RadTextBoxControl txtSSN;
        protected CMCommon.CustomControls.cmUserDefinedFieldsControl cmUserDefinedFieldsControl;
        protected Telerik.WinControls.UI.RadCheckBox chkUseTSheetsToAdjustHours;
        protected System.Windows.Forms.TableLayoutPanel tlpGeneralInfo;
        protected CMCommon.CustomControls.cmDate dtpLastRaise;
        protected CMCommon.CustomControls.cmDate dtpTerminationDate;
        protected CMCommon.CustomControls.cmDate dtpBirthDate;
        protected CMCommon.CustomControls.cmDate dtpSeniorityDate;
        protected CMCommon.CustomControls.cmDate dtpHireDate;
        protected CMCommon.CustomControls.cmDate dtpCheckDate;
        protected Telerik.WinControls.UI.RadCheckBox chkUseNewW4;
        protected Telerik.WinControls.UI.RadCheckBox chkUseW4Step2c;
        protected Telerik.WinControls.UI.RadLabel lblOtherDependents;
        protected CMCommon.CustomControls.cmNumeric txtQualifyingChildren;
        protected CMCommon.CustomControls.cmNumeric txtOtherDependents;
        protected System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        protected CMCommon.CustomControls.cmNumeric txtOtherIncome;
        protected Telerik.WinControls.UI.RadLabel lblDeductions;
        protected Telerik.WinControls.UI.RadLabel lblOtherIncome;
        protected CMCommon.CustomControls.cmNumeric txtDeductions;
        protected Telerik.WinControls.UI.RadLabel lblQualifyingChildren;
        protected Telerik.WinControls.UI.RadLabel lblOvertimeCode;
        protected CMCommon.AutoFill.cmAutoFill cmOvertimeCode;
        #endregion
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

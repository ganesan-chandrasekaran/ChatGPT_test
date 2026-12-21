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
 *  WAPNING:  Unauthorized reproduction of this program as well as
 *  unauthorized preparation of derivative works based upon the program or
 *  distribution of copies by sale, rental, lease or lending are violations
 *  of federal copyright laws and state trade secret laws, punishable by
 *  civil and criminal penalties.
 *
 ******************************************************************************/
#include "stdafx.h"
#include "..\cmsdll\CMSXMLDataTypes.h"
#include "MainFrm.h"

#include "CMSAP32.h"
#include "..\cmsdll\cmsutility.h"
#include "..\cmsdll\gblform.h"
#include "..\common\langids.h"
#include "..\GBLForms\Resource.h"
#include "..\GBLForms\MaintFormView.h"
#include "..\GBLForms\CMSControlButtons.h"
#include "..\APForms\DLG_APPurgeHistory.h"
#include "..\APForms\DLG_RemoveTemporaryVendors.h"
 // #include "..\APForms\DLG_UpdateMonthlyBalanceHistory.h"
#include "..\APForms\CAPImmediateCheckRegister.h"
#include "..\APForms\APPostingReport.h"
#include "..\APForms\APDllFormManager.h"
#include "..\APForms\rfv_apcheckregister.h"
#include "..\APForms\APLineTypeFactory.h"
#include "..\APForms\RFV_APQuickVendorListStd.h"
#include "..\APForms\RFV_APVendorLabelsStd.h"
#include "..\APForms\RFV_APMasterVendorReportStd.h"
#include "..\APForms\RFV_APAgingReportStd.h"
// #include "..\APForms\RFV_APTotalDebtReportStd.h"
#include "..\APForms\RFV_APDebtReport.h"
#include "..\APForms\RFV_APCashRequirementsReportStd.h"
#include "..\APForms\RFV_APOverdueReportStd.h"
#include "..\APForms\RFV_APPrepaidReportStd.h"
#include "..\APForms\RFV_APFutureLiabilityReportStd.h"
#include "..\APForms\RFV_APDatedInvoicePaymentStd.h"
#include "..\APForms\RFV_APGLExpenseDistributionStd.h"
#include "..\APForms\RFV_APHistoryReportStd.h"
#include "..\APForms\RFV_AP1099Std.h"
#include "..\APForms\RFV_APElectronicFile1099Std.h"
#include "..\APForms\RFV_APControlStd.h"
#include "..\INForms\Resource.h"
#include "..\INForms\SetGlobalsINForms.h"
#include "..\BRForms\Resource.h"
#include "..\BRForms\SetGlobalsBRForms.h"
#include "..\BRForms\BRPostingReport.h"
#include "..\GBLForms\MFV_GBLFrequencyCodesStd.h"
#include "..\GBLForms\DLG_GBLImportExport.h"
#include "..\GBLForms\PurgeHistory.h"
#include "..\GBLForms\GBLFormWrap.h"
#include "..\APForms\MFV_APCodeForm.h"
#include "..\APForms\MFV_APSetupBatch.h"
#include "..\GBLForms\GBLUserDefinedFields.h"
#include "..\GLForms\GLPostingReport.h"
#include "..\INForms\INPostingReport.h"
//	PBI 36450	11/14/2017	mvt - Added JC Posting Audit report
#include "..\APForms\JCPostingReport.h"
#include "..\GBLForms\DLG_ManageInternalControlAlerts.h"
#include "..\GBLForms\DLG_SendInternalControlAlerts.h"
#include "..\CMSDotNet\Expensify.h"
#include "..\APForms\DLG_APGetBillsDateRange.h"
#include "..\APForms\DLG_APImportExportArcBill.h"

// InTimeTec: 11.20.2012.HS - Custom Menus
#include "..\cmsdll\gblimage.h"
#define IDS_CUSTOM_MENU_START			10001
// InTimeTec: End

extern CCMSAP32App	theApp;

#ifdef _DEBUG
#define new DEBUG_NEW
#endif

/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNAMIC(CMainFrame, CCMSMDIMainFrame) // Version 3.0 CCMSMDIMainFrame = CCMSSDIMainFrame

// -------------------------------------------------------------
BEGIN_MESSAGE_MAP(CMainFrame, CCMSMDIMainFrame) // Version 3.0 CCMSMDIMainFrame = CCMSSDIMainFrame
	ON_WM_CREATE()
	ON_WM_INITMENUPOPUP()

	//Vendor Maintenance menu
	ON_COMMAND(IDS_AP_MNU_CAP_VENDORMAINTENANCE, &CMainFrame::OnVendorMaintenance)
	ON_COMMAND(IDS_OPTIONS_RENUMBERVENDORS, &CMainFrame::OnRenumberVendors)
	ON_COMMAND(IDS_OPTIONS_COPYVENDORS, &CMainFrame::OnCopyVendors)
	ON_COMMAND(IDS_OPTIONS_DEFAULTVENDORTEMPLATE, &CMainFrame::OnDefaultVendorTemplate)
	ON_COMMAND(IDS_MENU_IMPORT_EXPORT, &CMainFrame::OnImportExport)
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	ON_COMMAND(IDS_MENU_IMPORT_EXPORT_ARC_BILL, &CMainFrame::OnImportExportArcBill)

	////Enter Bills Menu
	ON_COMMAND(IDS_ENTERBILLS_ENTERBILLS, &CMainFrame::OnEnterBills)
	ON_COMMAND(IDS_RECURRING, &CMainFrame::OnEnterBillsRecurring)
	ON_COMMAND(IDS_EXTERNAL_FILE, &CMainFrame::OnEnterBillsExternalFile)
	ON_COMMAND(IDS_MENU_EXTERNAL_BILLING, &CMainFrame::OnEnterBillsGenerateFromExpensify)
	ON_COMMAND(IDS_PRINT_EDIT_REPORT, &CMainFrame::OnPrintEditReport)
	ON_COMMAND(IDS_SENDINTERNALCONTROLALERTS_MENU, &CMainFrame::OnEnterBillsSendInternalControlAlerts)
	ON_COMMAND(IDS_AP_PRINT_INVENTORY_LABELS, &CMainFrame::OnPrintInventoryLabels)
	ON_COMMAND(IDS_ENTERBILLS_PRINTIMEEDIATECHECKS, &CMainFrame::OnPrintImmediateChecks)
	ON_COMMAND(IDS_ENTERBILLS_ELECTRONICFUNDSTRANSFER, &CMainFrame::OnElectronicFundsTransfer)
	//	PBI 267
	ON_COMMAND(IDS_AP_ENTER_BILLS_POSITIVE_PAY, &CMainFrame::OnEnterBillsPositivePay)
	ON_COMMAND(IDS_IMMEDIATE_CHECK_REGISTER, &CMainFrame::OnImmediateCheckRegister)
	ON_COMMAND(IDS_ENTERBILLS_POSTBILLS, &CMainFrame::OnPostBills)
	ON_COMMAND(IDS_AP_SELECT_BATCH_ENTERBILLS, &CMainFrame::OnEnterBillsSelectBatch)
	ON_COMMAND(IDS_AP_ENTER_SETUP_BATCH, &CMainFrame::OnEnterBillsSetupBatch)
	ON_COMMAND(IDS_ENTERBILLS_CLEARBILLS, &CMainFrame::OnClearBills)
	ON_COMMAND(IDS_CHANGE_LOCAL_TRANSACTION_DATE, &CMainFrame::OnChangeLocalTransactionDate)

	////Pay Bills Menu
	ON_COMMAND(IDS_PAYBILLS_PREPAREPAYMENTSAUTOMATICALLY, &CMainFrame::OnPreparePaymentsAutomatically)
	ON_COMMAND(IDS_PAYBILLS_ADJUSTPAYBILLS, &CMainFrame::OnAdjustPayBills)
	ON_COMMAND(IDS_PAYBILLS_PRINTEDITREPORT, &CMainFrame::OnPayBillsPrintEditReport)
	ON_COMMAND(IDS_SEND_INTERNAL_CONTROL_ALERTS, &CMainFrame::OnPayBillsSendInternalControlAlerts)
	ON_COMMAND(IDS_PAYBILLS_ELECTRONICFUNDSTRANSFER, &CMainFrame::OnPayBillsElectronicFundsTransfer)
	ON_COMMAND(IDS_PAYBILLS_PRINTCHECKS, &CMainFrame::OnPrintChecks)
	//	PBI 267
	ON_COMMAND(IDS_AP_PAY_BILLS_POSITIVE_PAY, &CMainFrame::OnPayBillsPositivePay)
	ON_COMMAND(IDS_PAYBILLS_CHECKREGISTER, &CMainFrame::OnCheckRegister)
	ON_COMMAND(IDS_PAYBILLS_POSTPAYMENTS, &CMainFrame::OnPostPayments)
	ON_COMMAND(IDS_AP_SELECT_BATCH_PAYBILLS, &CMainFrame::OnPayBillsSelectBatch)
	ON_COMMAND(IDS_AP_PAY_SETUP_BATCH, &CMainFrame::OnPayBillsSetupBatch)
	ON_COMMAND(IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS, &CMainFrame::OnClearPaymentsAdjustments)
	// 1-35041 BK 11/11/10 changed string ID in order to differentiate Change Date on Enter Bills from Pay Bills
	ON_COMMAND(IDS_PAYBILLS_CHANGELOCALTRANSACTIONDATE, &CMainFrame::OnChangeLocalTransactionDate)

	////Report Menu
	ON_COMMAND(IDS_REPORTS_QUICKVENDORLIST, &CMainFrame::OnQuickVendorListReport)
	ON_COMMAND(IDS_REPORTS_VENDORLABELS, &CMainFrame::OnVendorLabelsReport)
	ON_COMMAND(IDS_REPORTS_MASTERVENDOR, &CMainFrame::OnMasterVendorReport)
	ON_COMMAND(IDS_REPORTS_AGING, &CMainFrame::OnAgingReport)
	//	ON_COMMAND(IDS_REPORTS_TOTALDEBT, &CMainFrame::OnTotalDebtReport)
	ON_COMMAND(IDS_REPORTS_CASHREQUIRMENTS, &CMainFrame::OnCashRequirementsReport)
	ON_COMMAND(IDS_REPORTS_OVERDUE, &CMainFrame::OnOverdueReport)
	ON_COMMAND(IDS_REPORTS_PREPAID, &CMainFrame::OnPrepaidReport)
	ON_COMMAND(IDS_REPORTS_FUTURELIABLITY, &CMainFrame::OnFutureLiabilityReport)
	ON_COMMAND(IDS_REPORTS_DATEDINOVICEPAYMENT, &CMainFrame::OnDatedInvoicePaymentReport)
	ON_COMMAND(IDS_REPORTS_GLEXPENSEDISTUBUTION, &CMainFrame::OnGLExpenseDistribution)
	ON_COMMAND(IDS_REPORTS_HISTORY, &CMainFrame::OnHistoryReport)
	//	ON_COMMAND(IDS_REPORTS_MONTHLYBALANCEHISTORY,			&CMainFrame::OnMonthlyBalanceHistoryReport)
	ON_COMMAND(IDS_AP_MNU_TEN_NINTYNINE, &CMainFrame::On1099Report)
	ON_COMMAND(IDS_ELECTRONIC_FILE_TEN_NINTYNINE, &CMainFrame::OnElectronicFile1099Report)
	ON_COMMAND(IDS_MENU_CONTROL, &CMainFrame::OnControlReport)
	//	PBI 41382	08/31/2017	mvt - Added debt report
	ON_COMMAND(IDS_REPORTS_DEBT, &CMainFrame::OnDebtReport)

	////Period End Menu
	ON_COMMAND(IDS_PERIODEND_PROCESSPREPAIDSAND, &CMainFrame::OnProcessPrepaidsFutures)
	ON_COMMAND(IDS_PERIODEND_PURGEOPENITEMS, &CMainFrame::OnPurgeOpenItems)
	//	ON_COMMAND(IDS_PERIODEND_UPDATEMONTHLYBALANCEHISTORY,	OnUpdateMonthlyBalanceHistory)
	ON_COMMAND(IDS_PERIODEND_PURGEHISTORY, &CMainFrame::OnPurgeHistory)
	ON_COMMAND(IDS_RESET_YTD_VENDOR_TOTALS, &CMainFrame::OnResetYTDVendorTotals)
	ON_COMMAND(IDS_PERIODEND_REMOVE, &CMainFrame::OnRemoveTemporaryVendors)

	////Options Menu
	ON_COMMAND(IDS_MODULE_PREFERENCES, &CMainFrame::OnModulePreferences)
	ON_COMMAND(IDS_OPTIONS_APCODES, &CMainFrame::OnAPCodes)
	ON_COMMAND(IDS_MENU_UDF1, &CMainFrame::OnOptionsUDF1)
	ON_COMMAND(IDS_MENU_UDF2, &CMainFrame::OnOptionsUDF2)
	ON_COMMAND(IDS_OPTIONS_APALLOCATIONCODES, &CMainFrame::OnAPAllocationCodes)
	ON_COMMAND(IDS_MNU_FREQUENCYCODES, &CMainFrame::OnAPFrequencyCodes)
	ON_COMMAND(IDS_OPTIONS_SETUPRECURRINGBILLS, &CMainFrame::OnSetUpRecurringBills)
	ON_COMMAND(IDS_AP_MANAGEINTERNALCONTROLALERTS_ENTERBILLS, &CMainFrame::OnManageInternalControlAlertsEnterBills)
	ON_COMMAND(IDS_AP_MANAGEINTERNALCONTROLALERTS_PAYBILLS, &CMainFrame::OnManageInternalControlAlertsPayBills)
	ON_COMMAND(IDS_CTRL_DISPLAY_FILE_INFO, &CMainFrame::OnDisplayFileInformation)
	ON_COMMAND(IDS_OPTIONS_FILEMAINTANANCE_RECALCULATEVENDORBALANCES, &CMainFrame::OnRecalculateVendorBalances)
	ON_COMMAND(IDS_OPTIONS_FILEMAINTANANCE_ADJUST, &CMainFrame::OnAdjustPostedItemDueDate)

	// begbert 04-26-2006 1-14429 : Corrected to use the correct IDS's.
	ON_UPDATE_COMMAND_UI(IDS_AP_MNU_CAP_VENDORMAINTENANCE, &CMainFrame::OnEnableVendorMaintenanceButton)
	ON_UPDATE_COMMAND_UI(IDS_ENTERBILLS_ENTERBILLS, &CMainFrame::OnEnableEnterBillsButton)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_ADJUSTPAYBILLS, &CMainFrame::OnEnablePayBillsButton)

	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_COPYVENDORS, &CMainFrame::OnEnableCopyVendors)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_RENUMBERVENDORS, &CMainFrame::OnEnableRenumberVendors)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_DEFAULTVENDORTEMPLATE, &CMainFrame::OnEnableDefaultVendorTemplate)
	ON_UPDATE_COMMAND_UI(IDS_MENU_IMPORT_EXPORT, &CMainFrame::OnEnableImportExport)
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	ON_UPDATE_COMMAND_UI(IDS_MENU_IMPORT_EXPORT_ARC_BILL, &CMainFrame::OnEnableImportExportArcBill)
	ON_UPDATE_COMMAND_UI(IDS_RECURRING, &CMainFrame::OnEnableEnterBillsRecurring)
	ON_UPDATE_COMMAND_UI(IDS_EXTERNAL_FILE, &CMainFrame::OnEnableEnterBillsExternalFile)
	ON_UPDATE_COMMAND_UI(IDS_MENU_EXTERNAL_BILLING, &CMainFrame::OnEnableEnterBillsGenerateFromExpensify)
	ON_UPDATE_COMMAND_UI(IDS_PRINT_EDIT_REPORT, &CMainFrame::OnEnablePrintEditReport)
	ON_UPDATE_COMMAND_UI(IDS_AP_PRINT_INVENTORY_LABELS, &CMainFrame::OnEnablePrintInventoryLabels)
	ON_UPDATE_COMMAND_UI(IDS_ENTERBILLS_PRINTIMEEDIATECHECKS, &CMainFrame::OnEnablePrintImmediateChecks)
	ON_UPDATE_COMMAND_UI(IDS_ENTERBILLS_ELECTRONICFUNDSTRANSFER, &CMainFrame::OnEnableElectronicFundsTransfer)
	//	PBI 267
	ON_UPDATE_COMMAND_UI(IDS_AP_ENTER_BILLS_POSITIVE_PAY, &CMainFrame::OnEnableEnterBillsPositivePay)
	ON_UPDATE_COMMAND_UI(IDS_IMMEDIATE_CHECK_REGISTER, &CMainFrame::OnEnableImmediateCheckRegister)
	ON_UPDATE_COMMAND_UI(IDS_ENTERBILLS_POSTBILLS, &CMainFrame::OnEnablePostBills)
	ON_UPDATE_COMMAND_UI(IDS_ENTERBILLS_CLEARBILLS, &CMainFrame::OnEnableClearBills)
	ON_UPDATE_COMMAND_UI(IDS_CHANGE_LOCAL_TRANSACTION_DATE, &CMainFrame::OnEnableChangeLocalTransactionDate)
	// 1-35041 BK 11/11/10 changed string ID in order to differentiate Change Date on Enter Bills from Pay Bills
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_CHANGELOCALTRANSACTIONDATE, &CMainFrame::OnEnablePayBillsChangeLocalTransactionDate)

	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_PREPAREPAYMENTSAUTOMATICALLY, &CMainFrame::OnEnablePreparePaymentsAutomatically)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_PRINTEDITREPORT, &CMainFrame::OnEnablePayBillsPrintEditReport)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_ELECTRONICFUNDSTRANSFER, &CMainFrame::OnEnablePayBillsElectronicFundsTransfer)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_PRINTCHECKS, &CMainFrame::OnEnablePrintChecks)
	//	PBI 267
	ON_UPDATE_COMMAND_UI(IDS_AP_PAY_BILLS_POSITIVE_PAY, &CMainFrame::OnEnablePayBillsPositivePay)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_CHECKREGISTER, &CMainFrame::OnEnableCheckRegister)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_POSTPAYMENTS, &CMainFrame::OnEnablePostPayments)
	ON_UPDATE_COMMAND_UI(IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS, &CMainFrame::OnEnableClearPaymentsAdjustments)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_QUICKVENDORLIST, &CMainFrame::OnEnableQuickVendorListReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_VENDORLABELS, &CMainFrame::OnEnableVendorLabelsReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_MASTERVENDOR, &CMainFrame::OnEnableMasterVendorReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_AGING, &CMainFrame::OnEnableAgingReport)
	//	ON_UPDATE_COMMAND_UI(IDS_REPORTS_TOTALDEBT, &CMainFrame::OnEnableTotalDebtReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_CASHREQUIRMENTS, &CMainFrame::OnEnableCashRequirementsReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_OVERDUE, &CMainFrame::OnEnableOverdueReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_PREPAID, &CMainFrame::OnEnablePrepaidReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_FUTURELIABLITY, &CMainFrame::OnEnableFutureLiabilityReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_DATEDINOVICEPAYMENT, &CMainFrame::OnEnableDatedInvoicePaymentReport)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_GLEXPENSEDISTUBUTION, &CMainFrame::OnEnableGLExpenseDistribution)
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_HISTORY, &CMainFrame::OnEnableHistoryReport)
	ON_UPDATE_COMMAND_UI(IDS_ELECTRONIC_FILE_TEN_NINTYNINE, &CMainFrame::OnEnableElectronicFile1099Report)
	ON_UPDATE_COMMAND_UI(IDS_AP_MNU_TEN_NINTYNINE, &CMainFrame::OnEnable1099Report)
	ON_UPDATE_COMMAND_UI(IDS_MENU_CONTROL, &CMainFrame::OnEnableControlReport)
	ON_UPDATE_COMMAND_UI(IDS_PERIODEND_PROCESSPREPAIDSAND, &CMainFrame::OnEnableProcessPrepaidsFutures)
	ON_UPDATE_COMMAND_UI(IDS_PERIODEND_PURGEOPENITEMS, &CMainFrame::OnEnablePurgeOpenItems)
	ON_UPDATE_COMMAND_UI(IDS_PERIODEND_PURGEHISTORY, &CMainFrame::OnEnablePurgeHistory)
	ON_UPDATE_COMMAND_UI(IDS_RESET_YTD_VENDOR_TOTALS, &CMainFrame::OnEnableResetYTDVendorTotals)
	ON_UPDATE_COMMAND_UI(IDS_PERIODEND_REMOVE, &CMainFrame::OnEnableRemoveTemporaryVendors)
	ON_UPDATE_COMMAND_UI(IDS_MODULE_PREFERENCES, &CMainFrame::OnEnableModulePreferences)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_APCODES, &CMainFrame::OnEnableAPCodes)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_APALLOCATIONCODES, &CMainFrame::OnEnableAPAllocationCodes)
	ON_UPDATE_COMMAND_UI(IDS_MNU_FREQUENCYCODES, &CMainFrame::OnEnableAPFrequencyCodes)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_SETUPRECURRINGBILLS, &CMainFrame::OnEnableSetUpRecurringBills)
	ON_UPDATE_COMMAND_UI(IDS_CTRL_DISPLAY_FILE_INFO, &CMainFrame::OnEnableDisplayFileInformation)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_FILEMAINTANANCE_RECALCULATEVENDORBALANCES, &CMainFrame::OnEnableRecalculateVendorBalances)
	ON_UPDATE_COMMAND_UI(IDS_OPTIONS_FILEMAINTANANCE_ADJUST, &CMainFrame::OnEnableAdjustPostedItemDueDate)
	//	PBI 41382	08/31/2017	mvt - Added AP Debt report
	ON_UPDATE_COMMAND_UI(IDS_REPORTS_DEBT, &CMainFrame::OnEnableDebtReport)


	ON_UPDATE_COMMAND_UI(IDS_BATCH_CONTROL, &CMainFrame::OnEnableBatch)
	ON_UPDATE_COMMAND_UI(IDS_AP_SELECT_BATCH_ENTERBILLS, &CMainFrame::OnEnableEnterBillsSelectBatch)
	ON_UPDATE_COMMAND_UI(IDS_AP_ENTER_SETUP_BATCH, &CMainFrame::OnEnableEnterBillsSetupBatch)
	ON_UPDATE_COMMAND_UI(IDS_AP_SELECT_BATCH_PAYBILLS, &CMainFrame::OnEnablePayBillsSelectBatch)
	ON_UPDATE_COMMAND_UI(IDS_AP_PAY_SETUP_BATCH, &CMainFrame::OnEnablePayBillsSetupBatch)

	ON_COMMAND_RANGE(MENU_BATCH_IDRANGE_START, MENU_BATCH_IDRANGE_END, &CMainFrame::OnSelectBatch)
	ON_UPDATE_COMMAND_UI_RANGE(MENU_BATCH_IDRANGE_START, MENU_BATCH_IDRANGE_END, &CMainFrame::OnEnableSelectBatch)

	ON_UPDATE_COMMAND_UI(IDS_MENU_UDF1, &CMainFrame::OnEnableUDF1Menu)//Defect ID 1-26766, PGP(02-18-2008)
	ON_UPDATE_COMMAND_UI(IDS_MENU_UDF2, &CMainFrame::OnEnableUDF2Menu)//Defect ID 1-26766, PGP(02-18-2008)

	// PBI 46406	09/26/2018	mvt - Added security for Internal Control Alerts in AP
	ON_UPDATE_COMMAND_UI(IDS_SEND_INTERNAL_CONTROL_ALERTS, &CMainFrame::OnEnablePayBillsSendInternalControlAlerts)
	ON_UPDATE_COMMAND_UI(IDS_SENDINTERNALCONTROLALERTS_MENU, &CMainFrame::OnEnableEnterBillsSendInternalControlAlerts)
	ON_UPDATE_COMMAND_UI(IDS_AP_MANAGEINTERNALCONTROLALERTS_PAYBILLS, &CMainFrame::OnEnableManageInternalControlAlertsPayBills)
	ON_UPDATE_COMMAND_UI(IDS_AP_MANAGEINTERNALCONTROLALERTS_ENTERBILLS, &CMainFrame::OnEnableManageInternalControlAlertsEnterBills)
END_MESSAGE_MAP()

// -------------------------------------------------------------
CMainFrame::CMainFrame(void)
{
	SelectedProcess = AP_None;
	ExitStatusMsgID = IDS_GL_STATUS_EXIT;
	TitleBarID = IDS_CMS_ACCOUNTS_PAYABLE;
	BatchType = AP_PayBills;
	OpenBatchType = AP_PayBills;

	CanAPAccess[VendorMaintenanceButton] = true;
	CanAPAccess[EnterBillsButton] = true;
	CanAPAccess[PayBillsButton] = true;
}

// -------------------------------------------------------------
CMainFrame::~CMainFrame(void)
{
	si->IApplicationMainFrame = NULL;
}

// Function name   : CMainFrame::ShowAPCheckNotPrinted
// Description     :
// Return type     : void
// -------------------------------------------------------------
bool	CMainFrame::ShowAPChecksNotPrinted()
{
	// EK - 06/10/04 - Call form from wrapper class
	return CGBLFormWrap::ShowUnprintedChecks() == IDOK;
}

// TND 6/27/03 going through entire menu and toolbar to disable items based on user / company security settings
// -------------------------------------------------------------
// 1-26148 BK 12/07/06 changed to new code that disables top level menu items when user doesn't have rights
// old code doesn't work is replaced here and an OnEnablexxx() was added for each individual menu item
void CMainFrame::MenuSecurityDisableItems()
{
	__super::MenuSecurityDisableItems(); // calling base class to disable common menu items

	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	int	  nPos = -1;

	// PBI 17468 BK 9/12/14 Added security for Vendor master that was missing
	CanAPAccess[VendorMaintenanceButton] = APRights.Vendor.VendorMaster.bTotal;

	// PBI 11394, 11547 BK 10/28/13 per Product Owner removed additional security for attachments, returned rights back to original
	CanAPAccess[EnterBillsButton] = APRights.EnterBills.bEnterBills ? true : false;
	CanAPAccess[PayBillsButton] = APRights.PayBills.bAdjustPayBills ? true : false;

	// Vendor Menu
	CMenu* const pVendorMenu = Menu[IDS_MENU_VENDOR];
	if (pVendorMenu)
	{
		nPos = MenuData[IDS_MENU_VENDOR].MenuIndex;
		MenuData[IDS_MENU_VENDOR].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.Vendor.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
	}

	// Enter Bills Menu
	CMenu* const pEnterBillsMenu = Menu[IDS_MENU_ENTER_BILLS];
	if (pEnterBillsMenu)
	{
		nPos = MenuData[IDS_MENU_ENTER_BILLS].MenuIndex;	//what is the index on the parent menu where this item is found
		MenuData[IDS_MENU_ENTER_BILLS].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.EnterBills.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));

		CMenu* const pGenerateFrom = Menu[IDS_ENTERBILLS_GENERATE_BILLS_FROM];
		if (pGenerateFrom)
		{
			nPos = MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex;
			MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.EnterBills.GenerateBillsFrom.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
		}

		CMenu* const pBatchControl = Menu[IDS_BATCH_CONTROL];
		if (pBatchControl)
		{
			nPos = MenuData[IDS_BATCH_CONTROL].MenuIndex;
			MenuData[IDS_BATCH_CONTROL].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.EnterBills.BatchControl.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
		}
	}

	// Pay Bills Menu
	CMenu* const pPayBillsMenu = Menu[IDS_MENU_PAY_BILLS];
	if (pPayBillsMenu)
	{
		nPos = MenuData[IDS_MENU_PAY_BILLS].MenuIndex;	//what is the index on the parent menu where this item is found
		MenuData[IDS_MENU_PAY_BILLS].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.PayBills.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));

		CMenu* const pBatchControl = Menu[IDS_BATCH_CONTROL];
		if (pBatchControl)
		{
			nPos = MenuData[IDS_BATCH_CONTROL].MenuIndex;
			MenuData[IDS_BATCH_CONTROL].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.PayBills.BatchControl.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
		}
	}

	// Reports Menu
	CMenu* const pReportMenu = Menu[IDS_REPORTS];	//get this menu
	if (pReportMenu)
	{
		nPos = MenuData[IDS_REPORTS].MenuIndex;	//what is the index on the parent menu where this item is found
		MenuData[IDS_REPORTS].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.Reports.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
	}

	// PeriodEnd Menu
	CMenu* const pPeriodEndMenu = Menu[IDS_MENU_PEROID_END];	//get this menu
	if (pPeriodEndMenu)
	{
		nPos = MenuData[IDS_MENU_PEROID_END].MenuIndex;	//what is the index on the parent menu where this item is found
		MenuData[IDS_MENU_PEROID_END].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.PeriodEnd.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
	}

	// Options Menu
	CMenu* const pOptionsMenu = Menu[IDS_OPTIONS];
	if (pOptionsMenu)
	{
		CMenu* const pTableMaintenance = Menu[IDS_CT_TABLE_MAINTENANCE];
		if (pTableMaintenance)
		{
			nPos = MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex;
			MenuData[IDS_CT_TABLE_MAINTENANCE].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.Options.FileMaintenance.bTotal ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
		}
	}

	DrawMenuBar();

}

// -------------------------------------------------------------
CMenu* CMainFrame::get_BatchMenu(enmBatchType eItem)
{
	CMenu* const			pParent = (eItem == AP_EnterBills ? Menu[IDS_MENU_ENTER_BILLS] : Menu[IDS_MENU_PAY_BILLS]);
	CCMSMenuBuilder	builder(this);
	CMenu* pBatch = NULL;
	const int					nPos = builder.GetMenuItem(pParent, IDS_BATCH_CONTROL, pBatch, true);

	pBatch = pParent->GetSubMenu(nPos);	//get batch menu
	return pBatch;
}

// -------------------------------------------------------------
bool	CMainFrame::CreateMenu(void)
{
	CCMSMenuBuilder	builder(this);
	CMenu* pMenu = NULL;
	int								nPos = -1;

	if (!AddMenu(&MainMenu, IDS_MENU_VENDOR)) return false; // vendor main popup
	if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_AP_MNU_CAP_VENDORMAINTENANCE, IDS_AP_MNU_CAP_VENDORMAINTENANCE, IDS_AP_STATUSBAR_MAINTAIN_VENDOR_INFORMATION))	 return false;
	if (!AddSeparator(Menu[IDS_MENU_VENDOR])) return false;
	if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_OPTIONS_COPYVENDORS, IDS_OPTIONS_COPYVENDORS, IDS_AP_STATUSBAR_COPY_VENDORS_TO_ANOTHER)) return false;
	if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_OPTIONS_RENUMBERVENDORS, IDS_OPTIONS_RENUMBERVENDORS, IDS_AP_STATUSBAR_CHANGE_OR_MERGE_VENDOR)) return false;
	if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_OPTIONS_DEFAULTVENDORTEMPLATE, IDS_OPTIONS_DEFAULTVENDORTEMPLATE, IDS_AP_STATUSBAR_SET_UP_DEFAULT_VENDOR)) return false;
	if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_MENU_IMPORT_EXPORT, IDS_MENU_IMPORT_EXPORT, IDS_STATUS_IMPORT_EXPORT)) return false;
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	if (si->ApplicationSettings.ArcBillUsable)
	{
		if (!AddMenu(Menu[IDS_MENU_VENDOR], IDS_MENU_IMPORT_EXPORT_ARC_BILL, IDS_MENU_IMPORT_EXPORT_ARC_BILL, IDS_IMPORT_EXPORT_ARC_BILL)) return false;
	}
	if (!AddMenu(&MainMenu, IDS_MENU_ENTER_BILLS)) return false; // Enter Bills main popup
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_ENTERBILLS, IDS_ENTERBILLS_ENTERBILLS, IDS_AP_STATUSBAR_ENTER_BILLS)) return false;

	if (!AddMenu(Menu[IDS_ENTERBILLS_ENTERBILLS], IDS_ENTERBILLS_GENERATE_BILLS_FROM)) return false;	// Generate bills from main popup
	if (!AddMenu(Menu[IDS_ENTERBILLS_GENERATE_BILLS_FROM], IDS_RECURRING, IDS_RECURRING, IDS_AP_STATUSBAR_GENERATE_RECURRING_BILLS)) return false;
	if (!AddMenu(Menu[IDS_ENTERBILLS_GENERATE_BILLS_FROM], IDS_EXTERNAL_FILE, IDS_EXTERNAL_FILE, IDS_AP_STATUSBAR_IMPORT_AP_INVOICES)) return false;
	if (!AddMenu(Menu[IDS_ENTERBILLS_GENERATE_BILLS_FROM], IDS_MENU_EXTERNAL_BILLING, IDS_MENU_EXTERNAL_BILLING, IDS_AP_STATUSBAR_IMPORT_EXTERNAL_BILLING)) return false;

	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_PRINT_EDIT_REPORT, IDS_PRINT_EDIT_REPORT, IDS_AP_STATUSBAR_PRINT_EDIT_REPORT)) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_SENDINTERNALCONTROLALERTS_MENU, IDS_SENDINTERNALCONTROLALERTS_MENU, IDS_SEND_INTERNAL_CONTROL_ALERTS)) return false;	// IDS_SENDINTERNALCONTROLALERTS_MENU identifies this command.
	if (!AddSeparator(Menu[IDS_MENU_ENTER_BILLS])) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_AP_PRINT_INVENTORY_LABELS, IDS_AP_PRINT_INVENTORY_LABELS, IDS_AP_STATUSBAR_PRINT_INVENTORY_STOCK_LABELS)) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_PRINTIMEEDIATECHECKS, IDS_ENTERBILLS_PRINTIMEEDIATECHECKS, IDS_AP_STATUSBAR_PRINT_CHECKS)) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_ELECTRONICFUNDSTRANSFER, IDS_ENTERBILLS_ELECTRONICFUNDSTRANSFER, IDS_AP_STATUSBAR_ELECTRONIC_FUNDS_TRANSFER)) return false;
	// PBI 267
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_AP_ENTER_BILLS_POSITIVE_PAY, IDS_AP_ENTER_BILLS_POSITIVE_PAY, IDS_POSITIVE_PAY)) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_IMMEDIATE_CHECK_REGISTER, IDS_IMMEDIATE_CHECK_REGISTER, IDS_AP_STATUSBAR_PRINT_CHECKS_REGISTER)) return false;
	if (!AddSeparator(Menu[IDS_MENU_ENTER_BILLS])) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_POSTBILLS, IDS_ENTERBILLS_POSTBILLS, IDS_AP_STATUSBAR_POST_BILLS)) return false;
	if (!AddSeparator(Menu[IDS_MENU_ENTER_BILLS])) return false;

	if (!AddMenu(Menu[IDS_ENTERBILLS_ENTERBILLS], IDS_BATCH_CONTROL)) return false;	// Enter bills batch control main popup
	nPos = builder.GetMenuItem(Menu[IDS_ENTERBILLS_ENTERBILLS], IDS_BATCH_CONTROL, pMenu, true);
	pMenu = Menu[IDS_ENTERBILLS_ENTERBILLS]->GetSubMenu(nPos);	//get batch menu

	if (!AddMenu(pMenu, IDS_AP_SELECT_BATCH_ENTERBILLS, IDS_SELECT_BATCH, IDS_STATUS_SELECT_BATCH)) return false;
	if (!AddMenu(pMenu, IDS_AP_ENTER_SETUP_BATCH, IDS_SETUP_BATCH, IDS_STATUS_SETUP_BATCH)) return false;

	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_CLEARBILLS, IDS_ENTERBILLS_CLEARBILLS, IDS_AP_STATUSBAR_CLEAR_UNPOSTED_BILLS)) return false;
	if (!AddMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_CHANGE_LOCAL_TRANSACTION_DATE, IDS_CHANGE_LOCAL_TRANSACTION_DATE, IDS_STATUS_CHANGE_LOCAL_TRANSACTION_DATE)) return false;

	if (!AddMenu(&MainMenu, IDS_MENU_PAY_BILLS)) return false; // Pay Bills main popup
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_PREPAREPAYMENTSAUTOMATICALLY, IDS_PAYBILLS_PREPAREPAYMENTSAUTOMATICALLY, IDS_AP_STATUSBAR_PREPARE_PAYMENTS_AUTOMATICALLY)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_ADJUSTPAYBILLS, IDS_PAYBILLS_ADJUSTPAYBILLS, IDS_AP_STATUSBAR_ADJUST_OR_PAY_BILLS)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_PRINTEDITREPORT, IDS_PAYBILLS_PRINTEDITREPORT, IDS_AP_STATUSBAR_PRINT_EDIT_REPORT)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_SEND_INTERNAL_CONTROL_ALERTS, IDS_SENDINTERNALCONTROLALERTS_MENU, IDS_SEND_INTERNAL_CONTROL_ALERTS)) return false;	// IDS_SEND_INTERNAL_CONTROL_ALERTS identifies this command.
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_ELECTRONICFUNDSTRANSFER, IDS_PAYBILLS_ELECTRONICFUNDSTRANSFER, IDS_AP_STATUSBAR_ELECTRONIC_FUNDS_TRANSFER)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_PRINTCHECKS, IDS_PAYBILLS_PRINTCHECKS, IDS_AP_STATUSBAR_PRINT_CHECKS)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_AP_PAY_BILLS_POSITIVE_PAY, IDS_AP_PAY_BILLS_POSITIVE_PAY, IDS_POSITIVE_PAY)) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_CHECKREGISTER, IDS_PAYBILLS_CHECKREGISTER, IDS_AP_STATUSBAR_PRNT_CHECK_REGISTER)) return false;
	if (!AddSeparator(Menu[IDS_MENU_PAY_BILLS])) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_POSTPAYMENTS, IDS_PAYBILLS_POSTPAYMENTS, IDS_AP_STATUSBAR_POST_PAYMENTS_AND_ADJUSTMENTS)) return false;
	if (!AddSeparator(Menu[IDS_MENU_PAY_BILLS])) return false;

	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_BATCH_CONTROL)) return false;	// Pay bills batch control main popup
	nPos = builder.GetMenuItem(Menu[IDS_MENU_PAY_BILLS], IDS_BATCH_CONTROL, pMenu, true);
	pMenu = Menu[IDS_MENU_PAY_BILLS]->GetSubMenu(nPos);	//get batch menu

	if (!AddMenu(pMenu, IDS_AP_SELECT_BATCH_PAYBILLS, IDS_SELECT_BATCH, IDS_STATUS_SELECT_BATCH)) return false;
	if (!AddMenu(pMenu, IDS_AP_PAY_SETUP_BATCH, IDS_SETUP_BATCH, IDS_STATUS_SETUP_BATCH)) return false;

	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS, IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS, IDS_AP_STATUSBAR_CLEAR_UNPOSTED_PAYMENTS_ADJUST)) return false;
	// 1-35041 BK 11/11/10 changed string ID in order to differentiate Change Date on Enter Bills from Pay Bills
	//if (! AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_CHANGE_LOCAL_TRANSACTION_DATE, IDS_CHANGE_LOCAL_TRANSACTION_DATE, IDS_STATUS_CHANGE_LOCAL_TRANSACTION_DATE) ) return false;
	if (!AddMenu(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_CHANGELOCALTRANSACTIONDATE, IDS_PAYBILLS_CHANGELOCALTRANSACTIONDATE, IDS_STATUS_CHANGE_LOCAL_TRANSACTION_DATE)) return false;

	if (!AddMenu(&MainMenu, IDS_REPORTS)) return false;	// Report main popup
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_QUICKVENDORLIST, IDS_REPORTS_QUICKVENDORLIST, IDS_AP_STATUSBAR_PRINT_VENDOR_LIST)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_VENDORLABELS, IDS_REPORTS_VENDORLABELS, IDS_AP_STATUSBAR_PRINT_VENDOR_LABELS)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_MASTERVENDOR, IDS_REPORTS_MASTERVENDOR, IDS_AP_STATUSBAR_PRINT_MASTER_LIST)) return false;
	if (!AddSeparator(Menu[IDS_REPORTS])) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_AGING, IDS_REPORTS_AGING, IDS_AP_STATUSBAR_PRINT_AGING_REPORT)) return false;
	//	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_TOTALDEBT, IDS_REPORTS_TOTALDEBT, IDS_AP_STATUSBAR_PRINT_TOTAL_DEBT_REPORT)) return false;
		//	PBI 41382	08/31/2017	mvt - Added debt report
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_DEBT, IDS_REPORTS_DEBT, IDS_AP_STATUSBAR_PRINT_DEBT_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_CASHREQUIRMENTS, IDS_REPORTS_CASHREQUIRMENTS, IDS_AP_STATUSBAR_PRINT_CASH_REQUIREMENTS_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_OVERDUE, IDS_REPORTS_OVERDUE, IDS_AP_STATUSBAR_PRINT_OVERDUE_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_PREPAID, IDS_REPORTS_PREPAID, IDS_AP_STATUSBAR_PRINT_PREPAID_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_FUTURELIABLITY, IDS_REPORTS_FUTURELIABLITY, IDS_AP_STATUSBAR_PRINT_FUTURE_LIABILITY_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_DATEDINOVICEPAYMENT, IDS_REPORTS_DATEDINOVICEPAYMENT, IDS_AP_STATUSBAR_DATED_INVOICE_PAYMENT_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_GLEXPENSEDISTUBUTION, IDS_REPORTS_GLEXPENSEDISTUBUTION, IDS_AP_STATUSBAR_PRINT_GL_EXPENSE_DIST_REPORT)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_REPORTS_HISTORY, IDS_REPORTS_HISTORY, IDS_AP_STATUSBAR_PRINT_HISTORY_REPORT)) return false;
	if (!AddSeparator(Menu[IDS_REPORTS])) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_AP_MNU_TEN_NINTYNINE, IDS_AP_MNU_TEN_NINTYNINE, IDS_AP_STATUSBAR_PRINT_1099_MISC)) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_ELECTRONIC_FILE_TEN_NINTYNINE, IDS_ELECTRONIC_FILE_TEN_NINTYNINE, IDS_AP_STATUSBAR_PRINT_MM_1099_MISC)) return false;
	if (!AddSeparator(Menu[IDS_REPORTS])) return false;
	if (!AddMenu(Menu[IDS_REPORTS], IDS_MENU_CONTROL, IDS_MENU_CONTROL, IDS_AP_STATUSBAR_PRINT_CONTROL_REPORT)) return false;

	if (!AddMenu(&MainMenu, IDS_MENU_PEROID_END)) return false;	// Period end main popup
	if (!AddMenu(Menu[IDS_MENU_PEROID_END], IDS_PERIODEND_PROCESSPREPAIDSAND, IDS_PERIODEND_PROCESSPREPAIDSAND, IDS_AP_STATUSBAR_PROCESS_PREPAIDS)) return false;
	if (!AddMenu(Menu[IDS_MENU_PEROID_END], IDS_PERIODEND_PURGEOPENITEMS, IDS_PERIODEND_PURGEOPENITEMS, IDS_AP_STATUSBAR_PURGE_OPEN_ITEMS_FILE)) return false;
	if (!AddSeparator(Menu[IDS_MENU_PEROID_END])) return false;
	if (!AddMenu(Menu[IDS_MENU_PEROID_END], IDS_PERIODEND_PURGEHISTORY, IDS_PERIODEND_PURGEHISTORY, IDS_AP_STATUSBAR_PURGE_VENDOR)) return false;
	if (!AddMenu(Menu[IDS_MENU_PEROID_END], IDS_RESET_YTD_VENDOR_TOTALS, IDS_RESET_YTD_VENDOR_TOTALS, IDS_AP_STATUSBAR_RESET_YEAR_TO_DATE)) return false;
	if (!AddMenu(Menu[IDS_MENU_PEROID_END], IDS_PERIODEND_REMOVE, IDS_PERIODEND_REMOVE, IDS_AP_STATUSBAR_REMOVE_TEMP_VENDORS)) return false;

	if (!AddMenu(&MainMenu, IDS_OPTIONS)) return false;	// Options main popup
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_MODULE_PREFERENCES, IDS_MODULE_PREFERENCES, IDS_AP_STATUSBAR_SET_AP_PREFERENCES)) return false;

	if (!AddMenu(Menu[IDS_OPTIONS], IDS_STAY_IN_ADD_MODE_ON_SAVE, IDS_STAY_IN_ADD_MODE_ON_SAVE, IDS_STAY_IN_ADD_MODE_ON_SAVE)) return false;
	Menu[IDS_OPTIONS]->CheckMenuItem(IDS_STAY_IN_ADD_MODE_ON_SAVE, MF_CHECKED | MF_BYCOMMAND);

	if (!AddMenu(Menu[IDS_OPTIONS], IDS_DISPLAY_TOOLBAR, IDS_DISPLAY_TOOLBAR, IDS_DISPLAY_TOOLBAR)) return false;
	Menu[IDS_OPTIONS]->CheckMenuItem(IDS_DISPLAY_TOOLBAR, MF_CHECKED | MF_BYCOMMAND);

	if (!AddMenu(Menu[IDS_OPTIONS], IDS_MENU_GL_DISPLAY_STATUSBAR, IDS_MENU_GL_DISPLAY_STATUSBAR, IDS_MENU_GL_DISPLAY_STATUSBAR)) return false;
	Menu[IDS_OPTIONS]->CheckMenuItem(IDS_MENU_GL_DISPLAY_STATUSBAR, MF_CHECKED | MF_BYCOMMAND);

	if (!AddSeparator(Menu[IDS_OPTIONS])) return false;
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_OPTIONS_APCODES, IDS_OPTIONS_APCODES, IDS_AP_STATUSBAR_MAINTAIN_AP_CODES)) return false;
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_OPTIONS_APALLOCATIONCODES, IDS_OPTIONS_APALLOCATIONCODES, IDS_AP_STATUSBAR_MAINTAIN_ALLO_CODES)) return false;
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_MNU_FREQUENCYCODES, IDS_MNU_FREQUENCYCODES, IDS_AR_MNU_FREQUENCYCODES_STATUS)) return false;
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_OPTIONS_SETUPRECURRINGBILLS, IDS_OPTIONS_SETUPRECURRINGBILLS, IDS_AP_STATUSBAR_SET_UP_REC_BILLS)) return false;
	if (!AddMenu(Menu[IDS_OPTIONS], IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU)) return false;	// Generate bills from main popup
	if (!AddMenu(Menu[IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU], IDS_AP_MANAGEINTERNALCONTROLALERTS_ENTERBILLS, IDS_ENTERBILLS_ENTERBILLS, IDS_MANAGE_INTERNAL_CONTROL_ALERTS)) return false;
	if (!AddMenu(Menu[IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU], IDS_AP_MANAGEINTERNALCONTROLALERTS_PAYBILLS, IDS_PAY_BILLS_MENU_ELLIPSIS, IDS_MANAGE_INTERNAL_CONTROL_ALERTS)) return false;

	if (!AddSeparator(Menu[IDS_OPTIONS])) return false;

	if (!AddMenu(Menu[IDS_OPTIONS], IDS_CT_TABLE_MAINTENANCE)) return false;	// Table Maint main popup
	if (!AddMenu(Menu[IDS_CT_TABLE_MAINTENANCE], IDS_CTRL_DISPLAY_FILE_INFO, IDS_CTRL_DISPLAY_FILE_INFO, IDS_STATUS_DISPLAY_FILE_INFORMATION)) return false;
	if (!AddMenu(Menu[IDS_CT_TABLE_MAINTENANCE], IDS_OPTIONS_FILEMAINTANANCE_RECALCULATEVENDORBALANCES, IDS_OPTIONS_FILEMAINTANANCE_RECALCULATEVENDORBALANCES, IDS_AP_STATUSBAR_REC_VB_FROM)) return false;
	if (!AddMenu(Menu[IDS_CT_TABLE_MAINTENANCE], IDS_OPTIONS_FILEMAINTANANCE_ADJUST, IDS_OPTIONS_FILEMAINTANANCE_ADJUST, IDS_AP_STATUSBAR_ADJUST_POSTED)) return false;

	return true;
}

// -------------------------------------------------------------
bool	CMainFrame::UpdateMenuUDF(void)
{
	CMenu* const pOptionsMenu = Menu[IDS_OPTIONS];
	if (!pOptionsMenu) return false;

	const CAPSystemInformation& APSettings = si->ModuleSettings.APSettings;

	const bool bEnableUDF1 = si->UserRight.m_stuAccountsPayableNode.Options.bUserDefinedField1;
	const bool bEnableUDF2 = si->UserRight.m_stuAccountsPayableNode.Options.bUserDefinedField2;

	CMenu* pTmp = NULL;
	CCMSMenuBuilder	builder(this);
	int								nPos = builder.GetMenuItem(pOptionsMenu, IDS_OPTIONS_APCODES, pTmp) + 1;
	CString						szMenuString(_T(""));

	DeleteMenu(pOptionsMenu, IDS_MENU_UDF1);
	if (!APSettings.UDF[0].Caption.IsEmpty())
	{
		szMenuString = APSettings.UDF[0].Caption;
		if (_istlower(szMenuString[0]))		//Upcase the first character in the UDF Item if it is not already upcased
		{
			CString szValue(szMenuString[0]);
			szMenuString = szValue.MakeUpper() + szMenuString.Mid(1, szMenuString.GetLength() - 1);
		}
		szMenuString += _T("...");

		CString szStatusString = RESSTRING(IDS_STATUS_UDFCODES);
		szStatusString.Replace(_T("<UDF>"), szMenuString);
		szStatusString.Replace(_T("..."), _T(""));

		if (!InsertMenu(pOptionsMenu, (UINT)nPos, IDS_MENU_UDF1, szMenuString, szStatusString)) return false;
		pOptionsMenu->EnableMenuItem(IDS_MENU_UDF1, MF_BYCOMMAND | (bEnableUDF1 ? (UINT)MF_ENABLED : (UINT)MF_DISABLED));
		nPos++;
	}

	DeleteMenu(pOptionsMenu, IDS_MENU_UDF2);
	if (!APSettings.UDF[1].Caption.IsEmpty())
	{
		szMenuString = APSettings.UDF[1].Caption;
		if (_istlower(szMenuString[0]))
		{
			CString szValue(szMenuString[0]);
			szMenuString = szValue.MakeUpper() + szMenuString.Mid(1, szMenuString.GetLength() - 1);
		}
		szMenuString += _T("...");

		CString szStatusString = RESSTRING(IDS_STATUS_UDFCODES);
		szStatusString.Replace(_T("<UDF>"), szMenuString);
		szStatusString.Replace(_T("..."), _T(""));

		if (!InsertMenu(pOptionsMenu, (UINT)nPos, IDS_MENU_UDF2, szMenuString, szStatusString)) return false;
		pOptionsMenu->EnableMenuItem(IDS_MENU_UDF2, MF_BYCOMMAND | (bEnableUDF2 ? (UINT)MF_ENABLED : (UINT)MF_DISABLED));
	}

	return true;
}

// -------------------------------------------------------------
void	CMainFrame::UpdateMenu(bool bStartUp)
{
	__super::UpdateMenu(bStartUp);

	UpdateMenuUDF();
}

// -------------------------------------------------------------
int		CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (__super::OnCreate(lpCreateStruct) == -1) return -1;

	return 0;
}
// -------------------------------------------------------------
// Modify menu based on modules' installation and integration
void CMainFrame::ModifyMenuForLicenseServer(void)
{
	// 1-34044 BK 1/8/10 Print Inventory Labels only visible when IN is installed
	if (!CMS::GetSI()->ModulesInstalled.Inventory.IsUsable)
		DeleteMenu(Menu[IDS_MENU_ENTER_BILLS], IDS_AP_PRINT_INVENTORY_LABELS);

}
// -------------------------------------------------------------
BOOL	CMainFrame::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	NMHDR* const	plMessage = (NMHDR*)lParam;
	NMHDR* const	pwMessage = (NMHDR*)wParam;

	switch (plMessage->code)
	{
		// TND 5/13/03 added to handle click events in the status bar
	case WM_STATUSBAR_CLICKED:
		//Defect ID 1-6258, PGP(07/08/2003), Added checking for rights to bring up select batch.
		if (pwMessage->code == 5 && si->UserRight.m_stuGeneralLedgerNode.Journal.BatchControl.bSelectBatch) // clicked in pane 5 - selected batch
			if (si->ApplicationSettings.IsMultiBatch())
				if (si->CurrentBatch.BatchType == AP_EnterBills)
					OnEnterBillsSelectBatch();
				else
					OnPayBillsSelectBatch();
		break;

	case WM_BTN_PRINT:
		OnPrintEditReport();
		break;

	case WM_ADDONFLY:
	case WM_VIEWMODIFY:
	{
		CGBLSystemInformation::stuLookupSelected* const pLookupSelected = (CGBLSystemInformation::stuLookupSelected*)wParam;

		switch (pLookupSelected->FormID)
		{
		case IDD_APF_MFV_APCODE:
			OnAPCodes();
			break;
		case CMFV_GBLFrequencyCodesStd::IDD:
			OnAPFrequencyCodes();
			break;
		case IDD_GLMASTER:
			OpenGLMasterFromLookup();
			break;
		case IDD_APF_VENDOR_MASTER:
			OnVendorMaintenance();
			break;
		case IDD_APF_DLG_ALLOCATION_CODES:
			OnAPAllocationCodes();
			break;
		case IDD_GBL_DLG_UDF:
			OnOptionsUDF1();
			break;
		case IDD_GBL_DLG_UDF + 1:
			OnOptionsUDF2();
			break;
		case IDD_INLOCATIONCODE:
		{
			CSetGlobalsINForms clsSetGlobalsINForms(si);
			theApp.m_pFormManager->ShowForm(IDD_INLOCATIONCODE);
			break;
		}
		case IDD_STOCK:
		{
			CSetGlobalsINForms clsSetGlobalsINForms(si);
			theApp.m_pFormManager->ShowForm(IDD_STOCK);
			break;
		}
		case IDD_INCODES:
		{
			CSetGlobalsINForms clsSetGlobalsINForms(si);
			theApp.m_pFormManager->ShowForm(IDD_INCODES);
			break;
		}
		case IDD_MFV_BANKACCOUNT:
			CSetGlobalsBRForms clsSetGlobalBRForms(si);
			theApp.m_pFormManager->ShowForm(IDD_MFV_BANKACCOUNT);

		}
	}
	break;

	case WM_OPEN_FORM:
		switch (pwMessage->code)
		{
		case IDD_APF_PRINT_EDIT_REPORT:
			OnPayBillsPrintEditReport();
			break;
		case IDD_GBL_DLG_CHECKSNOTPRINTED:
		{
			UINT nResult = IDNO;
			if (ShowAPChecksNotPrinted())
				nResult = IDYES;
			plMessage->code = nResult;
		}
		break;
		case IDD_APF_RECURRINGBILLSREPORT:
			OnRecurringBillsReport();
			break;
		case IDD_CFV_BANKREGISTER://Defect ID 1-29449, PGP(04-27-2008)
			theApp.m_pFormManager->ShowForm(IDD_CFV_BANKREGISTER);
			break;
		}

	default:
		break;
	}

	return __super::OnNotify(wParam, lParam, pResult);
}

//* Function:	StartProcess(pintProcess)
//* Purpose:	Used by SetupBatch and SelectBatch to
//*     		start a process after someone creates
//*     		or selects a batch
//* Parameters:	pintProcess - process code from enum
//* Return:		none
// -------------------------------------------------------------
void	CMainFrame::StartProcess(int pintProcess)
{
	switch (BatchType)
	{
	case AP_PayBills:		// Pay Bills
		switch (pintProcess)
		{
		case AP_PreparePayments:
			OnPreparePaymentsAutomatically();
			break;

		case AP_TranEntry:
			OnAdjustPayBills();
			break;

		case AP_EnterBillsPrintEdit:
			OnPrintEditReport();
			break;

		case AP_PayBillsPrintEdit:
			OnPayBillsPrintEditReport();
			break;

		case AP_EFT:
			OnPayBillsElectronicFundsTransfer();
			break;

		case AP_PrintChecks:
			OnPrintChecks();
			break;

		case AP_CheckRegister:
			OnCheckRegister();
			break;

		case AP_Post:
			OnPostPayments();
			break;

		case AP_ClearBatch:
			OnClearPaymentsAdjustments();
			break;

		case AP_SetupBatch:
			OnPayBillsSetupBatch();
			break;

		case AP_SendInternalControlAlerts:
			OnPayBillsSendInternalControlAlerts();
			break;

		default:
			break;
		}
		break;

	case AP_EnterBills:		// Enter Bills
		switch (pintProcess)
		{
		case AP_TranEntry:
			OnEnterBills();
			break;

		case AP_GenerateRecurring:
			OnEnterBillsRecurring();
			break;

		case AP_GenerateExternal:
			OnEnterBillsExternalFile();
			break;

		case AP_GenerateExpensify:
			OnEnterBillsGenerateFromExpensify();
			break;

		case AP_GenerateArcBill:
			OnEnterBillsGenerateFromArcBill();
			break;

		case AP_EnterBillsPrintEdit:
			OnPrintEditReport();
			break;

		case AP_PayBillsPrintEdit:
			OnPayBillsPrintEditReport();
			break;

		case AP_PrintChecks:
			OnPrintImmediateChecks();
			break;

		case AP_EFT:
			OnElectronicFundsTransfer();
			break;

		case AP_CheckRegister:
			OnImmediateCheckRegister();
			break;

		case AP_Post:
			OnPostBills();
			break;

		case AP_ClearBatch:
			OnClearBills();
			break;

		case AP_SetupBatch:
			OnEnterBillsSetupBatch();
			break;

			// InTimeTec: 08.17.2012.HS - Print GL Account Impact Report
		case AP_ProcessPrepaidFuture:
			OnProcessPrepaidsFutures();
			break;
			// InTimeTec: End

		case AP_SendInternalControlAlerts:
			OnEnterBillsSendInternalControlAlerts();
			break;


		default:
			break;
		}
		break;
	}

	SelectedProcess = AP_None;
}

// -------------------------------------------------------------
void	CMainFrame::CreateModuleToolBar(void)
{
	__super::ToolBarAddToButtonArray(IDS_ENTERBILLS_ENTERBILLS, ToolBarImages.GetImageCount(), si->Drawing.Icons.APEnterBills());
	__super::ToolBarAddToButtonArray(IDS_PAYBILLS_ADJUSTPAYBILLS, ToolBarImages.GetImageCount(), si->Drawing.Icons.APAdjustPayBills());
	__super::ToolBarAddToButtonArray(IDS_AP_MNU_CAP_VENDORMAINTENANCE, ToolBarImages.GetImageCount(), si->Drawing.Icons.APVendor());

	StatusMessages.AddMessage(IDS_ENTERBILLS_ENTERBILLS, IDS_AP_ENTER_BILLS);
	StatusMessages.AddMessage(IDS_PAYBILLS_ADJUSTPAYBILLS, IDS_PAYBILLS);
	StatusMessages.AddMessage(IDS_AP_MNU_CAP_VENDORMAINTENANCE, IDS_AP_VENDOER_INFORMATION);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableVendorMaintenanceButton(CCmdUI* pCmdUI)
{
	pCmdUI->Enable(CanAPAccess[VendorMaintenanceButton]);
}

// PBI 46406	09/26/2018	mvt - Added security for Internal Control Alerts in AP
//------------------------------------------------------------------------------
void CMainFrame::OnEnableManageInternalControlAlerts()
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;

	CMenu* const pAlertsMenu = Menu[IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU];
	if (pAlertsMenu)
	{
		int nPos = MenuData[IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU].MenuIndex;
		bool bManageInternalControlAlerts = (APRights.Options.InternalControlAlerts.bEnterBills || APRights.Options.InternalControlAlerts.bPayBills);

		CCMSMenuInfo Info = MenuData[IDS_MANAGEINTERNALCONTROLALERTS_SUBMENU];
		CMenu* pMenu = Info.ParentMenu;
		if (pMenu)
			pMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (bManageInternalControlAlerts ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
	}
}
//------------------------------------------------------------------------------
void CMainFrame::OnEnableManageInternalControlAlertsPayBills(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.InternalControlAlerts.bPayBills ? TRUE : FALSE);

	OnEnableManageInternalControlAlerts();
}
//------------------------------------------------------------------------------
void CMainFrame::OnEnableManageInternalControlAlertsEnterBills(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.InternalControlAlerts.bEnterBills ? TRUE : FALSE);

	OnEnableManageInternalControlAlerts();
}
//------------------------------------------------------------------------------
void CMainFrame::OnEnablePayBillsSendInternalControlAlerts(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bSendInternalControlAlerts ? TRUE : FALSE);
}
//------------------------------------------------------------------------------
void CMainFrame::OnEnableEnterBillsSendInternalControlAlerts(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bSendInternalControlAlerts ? TRUE : FALSE);
}
// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsButton(CCmdUI* pCmdUI)
{
	pCmdUI->Enable(CanAPAccess[EnterBillsButton]);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePayBillsButton(CCmdUI* pCmdUI)
{
	pCmdUI->Enable(CanAPAccess[PayBillsButton]);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableBatch(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;

	if (pCmdUI->m_pMenu == BatchMenu[AP_EnterBills])
		pCmdUI->Enable(APRights.EnterBills.BatchControl.bTotal ? TRUE : FALSE);

	else if (pCmdUI->m_pMenu == BatchMenu[AP_PayBills])
		pCmdUI->Enable(APRights.PayBills.BatchControl.bTotal ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsSelectBatch(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.BatchControl.bSelectBatch ? TRUE : FALSE);

	CCMSMenuBuilder	objBuilder(this);
	CMenu* pMenu = NULL;
	const int	nPos = objBuilder.GetMenuItem(Menu[IDS_MENU_ENTER_BILLS], IDS_BATCH_CONTROL, pMenu, true);
	ASSERT(nPos > -1);

	if (!APRights.EnterBills.BatchControl.bTotal)
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsSetupBatch(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.BatchControl.bSetupBatch ? TRUE : FALSE);

	CCMSMenuBuilder	objBuilder(this);
	CMenu* pMenu = NULL;
	const int	nPos = objBuilder.GetMenuItem(Menu[IDS_MENU_ENTER_BILLS], IDS_BATCH_CONTROL, pMenu, true);
	ASSERT(nPos > -1);

	if (!APRights.EnterBills.BatchControl.bTotal)
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePayBillsSelectBatch(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.BatchControl.bSelectBatch ? TRUE : FALSE);

	CCMSMenuBuilder	objBuilder(this);
	CMenu* pMenu = NULL;
	const int	nPos = objBuilder.GetMenuItem(Menu[IDS_MENU_PAY_BILLS], IDS_BATCH_CONTROL, pMenu, true);
	ASSERT(nPos > -1);

	if (!APRights.PayBills.BatchControl.bTotal)
		Menu[IDS_MENU_PAY_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_PAY_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePayBillsSetupBatch(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.BatchControl.bSetupBatch ? TRUE : FALSE);

	CCMSMenuBuilder	objBuilder(this);
	CMenu* pMenu = NULL;
	const int	nPos = objBuilder.GetMenuItem(Menu[IDS_MENU_PAY_BILLS], IDS_BATCH_CONTROL, pMenu, true);
	ASSERT(nPos > -1);

	if (!APRights.PayBills.BatchControl.bTotal)
		Menu[IDS_MENU_PAY_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_PAY_BILLS]->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_ENABLED);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableSelectBatch(CCmdUI* pCmdUI)
{
	static const CString	szNoHistory = _T("<") + RESSTRING(IDS_NO_HISTORY) + _T(">");
	static const CString	szBatchDisabled(RESSTRING(IDS_POSTED_OR_DELETED));
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;

	if (!pCmdUI->m_pMenu) return;

	bool bolEnable = true;

	switch (OpenBatchType)
	{
	case AP_PayBills:
		bolEnable = APRights.PayBills.BatchControl.bSelectBatch;
		break;
	case AP_EnterBills:
		bolEnable = APRights.EnterBills.BatchControl.bSelectBatch;
		break;
	};

	CString			szMenuText(_T(""));
	pCmdUI->m_pMenu->GetMenuString(pCmdUI->m_nIndex, szMenuText, MF_BYPOSITION);
	pCmdUI->Enable(bolEnable && szMenuText.Find(szNoHistory) == -1 && szMenuText.Find(szBatchDisabled) == -1);
}

//Modified to populate OpenBatchType according to opened menu - PGP(02/02/2004)
// -------------------------------------------------------------
void	CMainFrame::OnInitMenuPopup(CMenu* pPopupMenu, UINT nIndex, BOOL bSysMenu)
{
	CMenu* const	pEnterBills = Menu[IDS_MENU_ENTER_BILLS];
	CMenu* const	pPayBills = Menu[IDS_MENU_PAY_BILLS];
	CMenu* const	pOptionsMenu = Menu[IDS_OPTIONS];
	CMenu* const	pReportsMenu = Menu[IDS_REPORTS];

	__super::OnInitMenuPopup(pPopupMenu, nIndex, bSysMenu);

	if (pEnterBills == pPopupMenu)
	{
		OpenBatchType = AP_EnterBills;
		MenuUpdateBatchControlMenuItem(Menu[IDS_MENU_ENTER_BILLS], IDS_ENTERBILLS_CLEARBILLS, AP_EnterBills);

		// 1-25117 BK 7/24/06 if inventory is not integrated disable Print Inventory Labels menu item
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem(IDS_AP_PRINT_INVENTORY_LABELS, MF_BYCOMMAND | (si->ModuleSettings.APSettings.INIntegration != 0 ? (UINT)MF_ENABLED : (UINT)MF_DISABLED));
	}
	else if (pPayBills == pPopupMenu)
	{
		OpenBatchType = AP_PayBills;
		MenuUpdateBatchControlMenuItem(Menu[IDS_MENU_PAY_BILLS], IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS, AP_PayBills);
	}
	else if (pOptionsMenu == pPopupMenu || pReportsMenu == pPopupMenu)
		UpdateMenu(false);
}

// TND 4/23/03 - defect 1-3533
// this is called whenever you need to update the
// journal menu popup to either show or hide the
// batch control popup item. send in the parent
// menu that contains the batch control menu item
// the batch control menu item will be inserted
// into pParentMenuItem just before the
// uInsertBeforeThisMenuItem
// -------------------------------------------------------------
void	CMainFrame::MenuUpdateBatchControlMenuItem(CMenu* pParentMenuItem, UINT uInsertBeforeThisMenuItem, enmBatchType intBatchType)
{
	ASSERT_VALID(pParentMenuItem);

	DeleteMenu(pParentMenuItem, IDS_BATCH_CONTROL, true);

	if (si->ApplicationSettings.IsMultiBatch()) // multi batch mode - add batch control menu item
	{
		// AfxMessageBox(_T("Place hit: multi Batch."));
		InsertMenu(pParentMenuItem, uInsertBeforeThisMenuItem, IDS_BATCH_CONTROL);

		CCMSMenuBuilder	builder(this);
		CMenu* pMenu = NULL;
		const int				nPos = builder.GetMenuItem(pParentMenuItem, IDS_BATCH_CONTROL, pMenu, true);

		pMenu = pParentMenuItem->GetSubMenu(nPos);	//get batch menu
		ASSERT_VALID(pMenu);

		switch (intBatchType)
		{
		case AP_EnterBills:
			AddMenu(pMenu, IDS_AP_SELECT_BATCH_ENTERBILLS, IDS_SELECT_BATCH, IDS_STATUS_SELECT_BATCH);
			AddMenu(pMenu, IDS_AP_ENTER_SETUP_BATCH, IDS_SETUP_BATCH, IDS_STATUS_SETUP_BATCH);
			break;
		case AP_PayBills:
			AddMenu(pMenu, IDS_AP_SELECT_BATCH_PAYBILLS, IDS_SELECT_BATCH, IDS_STATUS_SELECT_BATCH);
			AddMenu(pMenu, IDS_AP_PAY_SETUP_BATCH, IDS_SETUP_BATCH, IDS_STATUS_SETUP_BATCH);
			break;
		}

		MenuAddLast8Batches(pMenu, intBatchType);
	}

	// Test code PBI 67009

	else if (si->ApplicationSettings.IsSingleBatch()) // single batch mode - no batch control menu item
	{
		
		// AfxMessageBox(_T("Place hit: Single Batch."));
	}

	// end of test
}

// -------------------------------------------------------------
void	CMainFrame::MenuAddLast8Batches(CMenu* pParentMenuItem, enmBatchType intBatchType)
{
	ASSERT_VALID(pParentMenuItem);

	CDataSet		ds;
	CDataTable		dt;
	CDataRow		dr;
	CXMLDocument	xml;
	CXMLElement		ele;
	const CString	szBatchTable(_T("BATCH"));

	const CString	szBatchDisabled(RESSTRING(IDS_POSTED_OR_DELETED));
	CMSXMLString	szBatchCode(_T(""), _T("BATCHCODE"), szBatchTable);
	CMSXMLString	szDescription(_T(""), _T("DESCRIPTION"), szBatchTable);
	CMSXMLBool		bolEnabled(false, _T("ENABLED"), szBatchTable);

	UINT			nFlags = 0;
	CString			szMenuItem(_T(""));
	bool			bolNoData = true;

	CMS::make_empty(BatchCommands);
	CurrentBatchCommandID = MENU_BATCH_IDRANGE_START;

	stuErrorReturn clsErrorReturn;
	const CString	szXMLLast8BatchCodes = GetLast8Batches(clsErrorReturn, intBatchType);

	AddSeparator(pParentMenuItem);

	if (clsErrorReturn.uiErrorID != 0
		|| szXMLLast8BatchCodes.IsEmpty()
		|| szXMLLast8BatchCodes.Find(CMSStrings::XMLTags::NoData) != -1
		|| szXMLLast8BatchCodes.Find(CMSStrings::XMLTags::NoRecords) != -1) goto XIT;

	ds.LoadFromXML(szXMLLast8BatchCodes);
	if (ds.IsEmpty()) goto XIT;

	ds.GetTable(szBatchTable, &dt);
	if (dt.IsEmpty()) goto XIT;

	for (long nRow = 0; nRow < dt.getRowCount(); nRow++)
	{
		dt.GetRow(nRow, &dr);
		if (dr.IsEmpty()) continue;

		bolNoData = false;

		xml.LoadXML(dr.GetXML());
		ele = xml.GetDocumentElement();
		ele >> szBatchCode >> szDescription >> bolEnabled;

		nFlags = MF_BYCOMMAND;
		if (!bolEnabled.Value)
		{
			nFlags |= MF_DISABLED;
			szDescription.Value = szBatchDisabled;
		}

		BatchCommand[++CurrentBatchCommandID] = szBatchCode.Value;
		szMenuItem = szBatchCode.Value + _T(" - ") + szDescription.Value;

		AddMenu(pParentMenuItem, CurrentBatchCommandID, szMenuItem, 0);
		pParentMenuItem->EnableMenuItem(CurrentBatchCommandID, nFlags);
	}

XIT:	if (bolNoData)
{
	szMenuItem = _T("<") + RESSTRING(IDS_NO_HISTORY) + _T(">");
	AddMenu(pParentMenuItem, CurrentBatchCommandID, szMenuItem, 0);
	pParentMenuItem->EnableMenuItem(CurrentBatchCommandID, MF_BYCOMMAND | MF_DISABLED);
}

dr.Dispose();
dt.Dispose();
ds.Dispose();
xml.Dispose();
}

// -------------------------------------------------------------
void	CMainFrame::OpenUDFDialog(int nUDF)
{
	CGBLUserDefinedFields_Input clsInput;
	CAPDllFormManager::FillUDFInput(clsInput, nUDF);
	theApp.m_pFormManager->ShowUDFForm(clsInput);
	UpdateData(false);
}

// -------------------------------------------------------------
BOOL	CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if (!__super::PreCreateWindow(cs)) return FALSE;

	return TRUE;
}

// CMainFrame message handlers
//---- Vendor Menu ----------
// -------------------------------------------------------------
void	CMainFrame::OnVendorMaintenance()
{
	theApp.m_pFormManager->ShowForm(IDD_APF_VENDOR_MASTER, 0, CAPDllFormManager::SUB_FORM_2);
}

// -------------------------------------------------------------
void	CMainFrame::OnCopyVendors()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_COPY_VENDORS);
}

// -------------------------------------------------------------
void	CMainFrame::OnRenumberVendors()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_DLG_RENUMBER_VENDORS);
}

// -------------------------------------------------------------
void	CMainFrame::OnDefaultVendorTemplate()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_VENDOR_MASTER, 0, 0);
}

// -------------------------------------------------------------
void	CMainFrame::OnImportExport()
{
	CDLG_GBLImportExport dlg;
	dlg.DoModal();
}

// -------------------------------------------------------------
//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
void	CMainFrame::OnImportExportArcBill()
{
	if (si->ApplicationSettings.ArcBillUsable)
	{
		CDLG_APImportExportArcBill dlg;
		dlg.DoModal();
	}
}

//---- Enter Bills Menu -----
// -------------------------------------------------------------
void	CMainFrame::OnEnterBills()
{
	bool bLocked = false;

	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms in paybills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_PAYBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_TranEntry; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			CAPLineTypeFactory::SetMode(CAPLineTypeFactory::EnterBills); // begbert 02-17-2006 VS8: warning C4482
			theApp.m_pFormManager->ShowForm(IDD_APF_MFV_ENTERBILLS);
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsRecurring()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_GenerateRecurring; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_APF_CFV_APGENRECURRINGBILLS);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsExternalFile()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_GenerateExternal; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) CGBLFormWrap::ShowImportTransactions();		//Call the method from the global form wrapper AES
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsGenerateFromExpensify()
{
	if (si->ModuleSettings.APSettings.ExternalBillingType == 0)	//Expensify
	{
		bool bLocked = false;

		if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
		{
			SelectedProcess = AP_GenerateExpensify;
			OnEnterBillsSelectBatch();
		}
		else
		{
			//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
			si->CurrentBatch.BatchType = AP_EnterBills;
			bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

			CMSExpensify::ShowExpensifyImportForm(m_hWnd, si->ApplicationSettings.CompanyID, si->UserInformation.ID, si->UserInformation.Password, si->CurrentBatch.BatchCode, si->CurrentBatch.BatchType);
		}
	}
	else if (si->ModuleSettings.APSettings.ExternalBillingType == 1)	//ArcBill
	{
		OnEnterBillsGenerateFromArcBill();
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsGenerateFromArcBill()
{
	bool bLocked = false;
	if (si->ApplicationSettings.ArcBillUsable)
	{
		if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
		{
			SelectedProcess = AP_GenerateArcBill;
			OnEnterBillsSelectBatch();
		}
		else
		{
			//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
			si->CurrentBatch.BatchType = AP_EnterBills;
			bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

			CDLG_APGetBillsDateRange dlg;
			dlg.DoModal();
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPrintEditReport()
{
	bool bLocked = false;

	//Open Dialog from global's forms AES
	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_EnterBillsPrintEdit; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//UT- PGP(07/01/2004) check for empty batch and show message if empty without bringing up edit report
		si->CurrentBatch.BatchType = AP_EnterBills;
		if (CGBLFormWrap::IsBatchEmpty())
		{
			CGBLForm::CMSMessageBox(this, IDS_AP_NO_BILLS_FOUND, IDS_NORECORDS, MB_OK, _T(""), _T(""), 0, false);
			return;
		}

		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);
		if (bLocked)
			theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PRINT_EDIT_REPORT, 0, CAPDllFormManager::SUB_FORM_3);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsSendInternalControlAlerts()
{
	// This selects a batch before showing the form, which is WAY more complicated to do than it ought to be.

	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_SendInternalControlAlerts; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			CDLG_SendInternalControlAlerts dlg(EEmailAlertType::APENTERBILLS);
			dlg.DoModal();
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPrintInventoryLabels()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_GBL_RPTSTOCKLABELS);
}

// -------------------------------------------------------------
void	CMainFrame::OnPrintImmediateChecks()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_PrintChecks;
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			if (CMS::UnpostedTransactionsExist(si->ApplicationSettings.ModuleStringID
											   , si->CompanySettings.DefaultLocation
											   , si->CurrentBatch.BatchCode
											   , si->CurrentBatch.BatchType))
			{
				theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PRINT_CHECKS);
			}
			else
			{
				CGBLForm::CMSMessageBox(this, IDS_GBL_NO_BILLS, IDS_AP_PRINTIMMEDIATECHECKS, MB_OK + MB_ICONSTOP);
			}
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnElectronicFundsTransfer()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_EFT; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_GBL_DLG_EFT, NULL, CAPDllFormManager::SUB_FORM_1);
	}
}

// -------------------------------------------------------------
//	PBI 267
void	CMainFrame::OnEnterBillsPositivePay()
{
	bool bLocked = false;

	//RCG - 09/23/2025 - PBI 65503 - Added check if batches exist
	//Check if there are Enter Bills or Pay Bills batches
	if (DoEnterBillsPayBillsBatchesExist(AP_EnterBills))
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);
		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_APF_DLG_POSITIVE_PAY);
	}
	else
	{	//No Enter Bills or Pay Bills batches exist so display message
		CGBLForm::CMSMessageBox(this, IDS_BR_POSITIVE_PAY_NO_BATCHES_EXIST, IDS_POSITIVE_PAY, MB_ICONSTOP | MB_OK);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnImmediateCheckRegister()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_CheckRegister; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) CCAPImmediateCheckRegister::DoModal();
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPostBills()
{
	// 1-35647 BK 4/14/11 validate that integration to other modules is not failed
	if (!CGBLForm::ValidateNoFailedIntegration(this, IDS_AP_MODULE))
		return;

	if (WindowCount > 0)
	{
		CGBLForm::CMSMessageBox(si->ApplicationMainFrame, IDS_ERR_MSG_CLOSE_ALL_OPEN_FORMS_FOR_POSTING, IDS_COUGAR_MOUNTAIN, MB_OK | MB_ICONERROR);
		return;
	}

	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_Post; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			// 1-27760 BK 6/5/07 added BR to posting reports
			CAPPostingReport clsAPPostingReport(IDS_AP_POST_BILLS);
			CINPostingReport clsINPostingReport;
			CBRPostingReport clsBRPostingReport(IDS_POST_ACTIVITY);
			CGLPostingReport clsGLPostingReport;
			//	PBI 36450	11/14/2017	mvt - Added Job Cost Posting Audit report
			CJCPostingReport clsJCPostingReport;

			clsAPPostingReport.m_pGLPostingReport = &clsGLPostingReport;
			clsAPPostingReport.m_pINPostingReport = &clsINPostingReport;
			clsAPPostingReport.m_pBRPostingReport = &clsBRPostingReport;
			//	PBI 36450	11/14/2017	mvt - Added Job Cost Posting Audit report
			clsAPPostingReport.m_pJCPostingReport = &clsJCPostingReport;

			CGBLFormWrap::ShowPostProgress(&clsAPPostingReport);	// Call the method from the global form wrapper
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsSelectBatch()
{
	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms if paybills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_PAYBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	//Call the method from the global form wrapper AES
	SelectedProcess = (enmFormProcesses)CGBLFormWrap::ShowSelectBatch((int)SelectedProcess,
		si->UserRight.m_stuAccountsPayableNode.EnterBills.BatchControl.bSetupBatch,
		AP_EnterBills);

	if (SelectedProcess != AP_None)
	{
		if (SelectedProcess - GOTO_SETUPBATCH >= 0)
		{
			SelectedProcess = (enmFormProcesses)(SelectedProcess - GOTO_SETUPBATCH);
			BatchType = AP_EnterBills;
			StartProcess((enmFormProcesses)GOTO_SETUPBATCH);
		}
		else
		{
			BatchType = AP_EnterBills;
			StartProcess(SelectedProcess);
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPayBillsSelectBatch()
{
	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms in enterbills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_ENTERBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL2, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	//Call the method from the global form wrapper AES
	SelectedProcess = (enmFormProcesses)CGBLFormWrap::ShowSelectBatch((int)SelectedProcess,
		si->UserRight.m_stuAccountsPayableNode.PayBills.BatchControl.bSetupBatch,
		AP_PayBills);

	if (SelectedProcess != AP_None)
	{
		if (SelectedProcess - GOTO_SETUPBATCH >= 0)
		{
			SelectedProcess = (enmFormProcesses)(SelectedProcess - GOTO_SETUPBATCH);
			BatchType = AP_PayBills;
			StartProcess((enmFormProcesses)GOTO_SETUPBATCH);
		}
		else
		{
			BatchType = AP_PayBills;
			StartProcess(SelectedProcess);
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnEnterBillsSetupBatch()
{
	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms in paybills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_PAYBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_MFV_APSETUPBATCH);

	CMFV_APSetupBatch* const pForm = (CMFV_APSetupBatch*)CGBLForm::EkGetActiveView();
	pForm->SetProcess(SelectedProcess, AP_EnterBills);

	SelectedProcess = AP_None;
}

// -------------------------------------------------------------
void	CMainFrame::OnPayBillsSetupBatch()
{
	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms in enterbills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_ENTERBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL2, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_MFV_APSETUPBATCH);

	CMFV_APSetupBatch* const pForm = (CMFV_APSetupBatch*)CGBLForm::EkGetActiveView();
	pForm->SetProcess(SelectedProcess, AP_PayBills);

	SelectedProcess = AP_None;
}

// -------------------------------------------------------------
void	CMainFrame::OnClearBills() { OnClearBills(false); }
void	CMainFrame::OnClearBills(bool bDeleteBatch)
{
	bool bLocked = false;

	// begbert 03-04-2008 1-29184 : Added to prevent clearing unless all other windows are closed.
	if (WindowCount != 0)
	{
		CGBLForm::CMSMessageBox(this, IDS_CLOSE_FORMS_PRIOR_CLEAR_BILLS, IDS_COUGAR_MOUNTAIN, MB_ICONSTOP | MB_OK);
		return;
	}

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_EnterBills))
	{
		SelectedProcess = AP_ClearBatch; // begbert 02-17-2006 VS8: warning C4482
		OnEnterBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_EnterBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) CGBLFormWrap::ShowClearBatch(false, bDeleteBatch);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnChangeLocalTransactionDate()
{
	CGBLFormWrap::ShowChangeDate();
}

//---- Pay Bills Menu -------
// -------------------------------------------------------------
void	CMainFrame::OnPreparePaymentsAutomatically()
{
	bool bLocked = false;

	// 7496 - If we are in integration failed mode then stop them and give a message
	if (CGBLModuleIntegrationHelper::GetBRIntegration() == 3 ||
		CGBLModuleIntegrationHelper::GetGLIntegration() == 3 ||
		CGBLModuleIntegrationHelper::GetINIntegration() == 3)
	{
		CGBLForm::CMSMessageBox(this, IDS_ERR_AP_INTEGRATION_FAILED, IDS_COUGAR_MOUNTAIN, MB_ICONSTOP | MB_OK);
		return;
	}

	//get a valid batch first and lock it...
	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_PayBills))
	{
		SelectedProcess = AP_PreparePayments; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PREPARE_PAYMENTS);
	}
}

// -------------------------------------------------------------
void CMainFrame::OnAdjustPayBills()
{
	bool bLocked = false;

	//UT-2715, PGP(08/02/2004) Do not allow enterbills if any of the forms in enterbills group is opened.
	if (theApp.m_pFormManager->IsGroupItemOpen(CAPDllFormManager::AP_GROUP_ENTERBILLS))
	{
		CGBLForm::CMSMessageBox(this, IDS_AP_MSG_CANNOT_OPEN_ENTERBILL2, IDS_INVALID_SELECTION, MB_OK | MB_ICONSTOP, _T(""), _T(""), 0, false);
		return;
	}

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode))
	{
		SelectedProcess = AP_TranEntry; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
			theApp.m_pFormManager->ShowForm(IDD_APF_ADJUST_PAYBILLS_STD, NULL, 0);
	}
}

// -------------------------------------------------------------
void CMainFrame::OnPayBillsPrintEditReport()
{
	bool bLocked = false;

	//Open Dialog from global's forms AES
	if (si->ApplicationSettings.IsMultiBatch() && (si->CurrentBatch.BatchCode.IsEmpty() || si->CurrentBatch.BatchType != AP_PayBills))
	{
		SelectedProcess = AP_PayBillsPrintEdit; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//UT- PGP(07/01/2004) check for empty batch and show message if empty without bringing up edit report
		si->CurrentBatch.BatchType = AP_PayBills;
		if (CGBLFormWrap::IsBatchEmpty())
		{
			CGBLForm::CMSMessageBox(this, IDS_AP_NO_BILLS_FOUND, IDS_NORECORDS, MB_OK, _T(""), _T(""), 0, false);
			return;
		}

		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
			theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PRINT_EDIT_REPORT, NULL, CAPDllFormManager::SUB_FORM_2);
	}
}

// -------------------------------------------------------------
void CMainFrame::OnPayBillsSendInternalControlAlerts()
{
	// This selects a batch before showing the form, which is WAY more complicated to do than it ought to be.

	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_PayBills))
	{
		SelectedProcess = AP_SendInternalControlAlerts; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			CDLG_SendInternalControlAlerts dlg(EEmailAlertType::APPAYBILLS);
			dlg.DoModal();
		}
	}
}

// -------------------------------------------------------------
void CMainFrame::OnPayBillsElectronicFundsTransfer()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode))
	{
		SelectedProcess = AP_EFT; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_GBL_DLG_EFT, NULL, CAPDllFormManager::SUB_FORM_2);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPrintChecks()
{
	bool bLocked = false;

	//get a valid batch first and lock it...
	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_PayBills))
	{
		SelectedProcess = AP_PrintChecks;
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PRINT_CHECKS, 0, CAPDllFormManager::SUB_FORM_2);
	}
}

// -------------------------------------------------------------
//	PBI 267
void	CMainFrame::OnPayBillsPositivePay()
{
	bool bLocked = false;

	//RCG - 09/23/2025 - PBI 65503 - Added check if batches exist
	//Check if there are Enter Bills or Pay Bills batches
	if (DoEnterBillsPayBillsBatchesExist(AP_PayBills))
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) theApp.m_pFormManager->ShowFormExclusive(IDD_APF_DLG_POSITIVE_PAY);
	}
	else
	{	//No Enter Bills or Pay Bills batches exist so display message
		CGBLForm::CMSMessageBox(this, IDS_BR_POSITIVE_PAY_NO_BATCHES_EXIST, IDS_POSITIVE_PAY, MB_ICONSTOP | MB_OK);
	}
}

// Function name   : CMainFrame::OnCheckRegister
// Description     : Display print box and print check register.
// Return type     : void
// -------------------------------------------------------------
void	CMainFrame::OnCheckRegister()
{
	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_PayBills))
	{
		//Kevin Van (20/19/2004) UT 1-13961
		SelectedProcess = AP_CheckRegister;	 // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			// check register report class
			CRFV_APCheckRegister c;
			c.PrintReport();
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnPostPayments()
{
	// 1-35647 BK 4/14/11 validate that integration to other modules is not failed
	if (!CGBLForm::ValidateNoFailedIntegration(this, IDS_AP_MODULE))
		return;

	if (theApp.m_pFormManager->AreAnyFormsOpen())
	{
		CGBLForm::CMSMessageBox(si->ApplicationMainFrame, IDS_ERR_MSG_CLOSE_ALL_OPEN_FORMS_FOR_POSTING, IDS_COUGAR_MOUNTAIN, MB_OK | MB_ICONERROR);
		return;
	}

	bool bLocked = false;

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode, AP_PayBills))
	{
		SelectedProcess = AP_Post; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked)
		{
			CAPPostingReport clsAPPostingReport(IDS_AP_POST_PAYMENTS);
			CINPostingReport clsINPostingReport;
			CBRPostingReport clsBRPostingReport(IDS_POST_ACTIVITY);
			CGLPostingReport clsGLPostingReport;
			clsAPPostingReport.m_pGLPostingReport = &clsGLPostingReport;
			clsAPPostingReport.m_pINPostingReport = &clsINPostingReport;
			clsAPPostingReport.m_pBRPostingReport = &clsBRPostingReport;

			CGBLFormWrap::ShowPostProgress(&clsAPPostingReport);	// Call the method from the global form wrapper
		}
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnClearPaymentsAdjustments() { OnClearPaymentsAdjustments(false); }
void	CMainFrame::OnClearPaymentsAdjustments(bool bDeleteBatch)
{
	bool bLocked = false;

	// begbert 03-04-2008 1-29184 : Added to prevent clearing unless all other windows are closed.
	if (WindowCount != 0)
	{
		CGBLForm::CMSMessageBox(this, IDS_CLOSE_FORMS_PRIOR_CLEAR_PAYMENTS_ADJUSTMENTS, IDS_COUGAR_MOUNTAIN, MB_ICONSTOP | MB_OK);
		return;
	}

	if (!CMS::IsValidBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode))
	{
		SelectedProcess = AP_ClearBatch; // begbert 02-17-2006 VS8: warning C4482
		OnPayBillsSelectBatch();
	}
	else
	{
		//if in single batch mode, then act as if the batch is locked. else, explicitly lock the batch.
		si->CurrentBatch.BatchType = AP_PayBills;
		bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);

		if (bLocked) CGBLFormWrap::ShowClearBatch(false, bDeleteBatch);
	}
}

//---- Report Menu ----------
// -------------------------------------------------------------
void	CMainFrame::OnQuickVendorListReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APQuickVendorListStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnRecurringBillsReport()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_RECURRINGBILLSREPORT);
}

// -------------------------------------------------------------
void	CMainFrame::OnVendorLabelsReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APVendorLabelsStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnMasterVendorReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APMasterVendorReportStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnAgingReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APAgingReportStd::IDD);
}

//// -------------------------------------------------------------
//void	CMainFrame::OnTotalDebtReport()
//{
//	theApp.m_pFormManager->ShowFormExclusive(CRFV_APTotalDebtReportStd::IDD);
//}

//	PBI 41382	08/31/2017	mvt - Added debt report
// -------------------------------------------------------------
void	CMainFrame::OnDebtReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APDebtReport::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnCashRequirementsReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APCashRequirementsReportStd::IDD);
}

// Function name   : CMainFrame::OnOverdueReport
// Description     : Open the Overdue Report Form
// Return type     : void
// -------------------------------------------------------------
void	CMainFrame::OnOverdueReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APOverdueReportStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnPrepaidReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APPrepaidReportStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnFutureLiabilityReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APFutureLiabilityReportStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::On1099Report()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_AP1099Std::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnDatedInvoicePaymentReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APDatedInvoicePaymentStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnGLExpenseDistribution()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APGLExpenseDistributionStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnHistoryReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APHistoryReportStd::IDD);
}

//void	CMainFrame::OnMonthlyBalanceHistoryReport()
//{
//	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_MON_BAL_HISTORY);
//}

// -------------------------------------------------------------
void	CMainFrame::OnElectronicFile1099Report()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APElectronicFile1099Std::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnControlReport()
{
	theApp.m_pFormManager->ShowFormExclusive(CRFV_APControlStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnProcessPrepaidsFutures()
{
	// InTimeTec: 09/06/2013 : HS : Bug 6933:D_AP_Prepaid Should Not Create Batch
	// It was asking for the batch for no reason. Removed the code.
	bool bLocked = false;

	//Open Dialog from global's forms

	static CGLPostingReport clsGLPostingReport;		// GL Posting Audit Report
	si->CurrentBatch.BatchType = AP_EnterBills;
	bLocked = (si->ApplicationSettings.IsSingleBatch() ? si->CurrentBatch.LockBatch() : true);
	if (bLocked)
		theApp.m_pFormManager->ShowFormExclusive(IDD_APF_PROCESS_PREPAID, (LPARAM)&clsGLPostingReport);
	// InTimeTec: End
}

// -------------------------------------------------------------
void	CMainFrame::OnPurgeOpenItems()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_GBL_CFV_PURGEOPENITEMS);
}

//// Function name   : CMainFrame::OnUpdateMonthlyBalanceHistory
//// Description     : Update Monthly Balance History Launcher
//// Return type     : void
//void CMainFrame::OnUpdateMonthlyBalanceHistory()
//{
//	CDLG_UpdateMonthlyBalanceHistory	dlg;
//	dlg.DoModal();
//}

// -------------------------------------------------------------
void	CMainFrame::OnPurgeHistory()
{
	CDLG_APPurgeHistory	dlg;
	dlg.DoModal();
}

// -------------------------------------------------------------
void	CMainFrame::OnResetYTDVendorTotals()
{
	CGBLFormWrap::ShowResetYTD();
}

// -------------------------------------------------------------
void	CMainFrame::OnRemoveTemporaryVendors()
{
	CDLG_RemoveTemporaryVendors	dlg;
	dlg.DoModal();
}

//---- Options Menu ---------
// -------------------------------------------------------------
void	CMainFrame::OnModulePreferences()
{
	// if another form is open then display message otherwise lock System record and open Mod Pref
	if (WindowCount > 0)
		CGBLForm::CMSMessageBox(si->ApplicationMainFrame, IDS_ERR_MSG_MODULEPREF, IDS_COUGAR_MOUNTAIN, MB_OK | MB_ICONSTOP);
	else
	{
		// Lock System record before trying to open Mod Prefs
		CXML 		 clsXML;		// set variable to XML class
		CStringArray aszData;		// string array for locking record

		aszData.Add(_T("strLocation"));
		aszData.Add((si->CompanySettings.DefaultLocation));
		// if cannot lock record then exit (don't open mod preferences)
		if (!clsXML.LockRecord(RECORD_LOCK, _T("AP"), _T("AP_System"), &aszData))
			return;

		// save xml guid to global temp storage for unlocking record later
		si->TemporaryStorage.tsCString = clsXML.m_szGUID;
		clsXML.m_szGUID.Empty();

		theApp.m_pFormManager->ShowFormExclusive(IDD_GBL_MODULEPREFERENCES);
	}
}

// -------------------------------------------------------------
void	CMainFrame::OnAPCodes()
{
	theApp.m_pFormManager->ShowForm(IDD_APF_MFV_APCODE);
}

// -------------------------------------------------------------
void	CMainFrame::OnOptionsUDF1()
{
	OpenUDFDialog(1);
}

// -------------------------------------------------------------
void	CMainFrame::OnOptionsUDF2()
{
	OpenUDFDialog(2);
}

// -------------------------------------------------------------
void	CMainFrame::OnAPAllocationCodes()
{
	//UT-2713, PGP(07/13/2004) - Change from exclusive show to multiple.
	theApp.m_pFormManager->ShowForm(IDD_APF_DLG_ALLOCATION_CODES);
}

// -------------------------------------------------------------
void	CMainFrame::OnAPFrequencyCodes()
{
	theApp.m_pFormManager->ShowForm(CMFV_GBLFrequencyCodesStd::IDD);
}

// -------------------------------------------------------------
void	CMainFrame::OnSetUpRecurringBills()
{
	CAPLineTypeFactory::SetMode(CAPLineTypeFactory::EnterBills);							//AES need to reset mode type.
	theApp.m_pFormManager->ShowForm(IDD_APF_MFV_ENTERBILLS, 0, CAPDllFormManager::SUB_FORM_2);
}

// -------------------------------------------------------------
void	CMainFrame::OnManageInternalControlAlertsEnterBills()
{
	CDLG_ManageInternalControlAlerts dlg(EEmailAlertType::APENTERBILLS);
	dlg.DoModal();
}

// -------------------------------------------------------------
void	CMainFrame::OnManageInternalControlAlertsPayBills()
{
	CDLG_ManageInternalControlAlerts dlg(EEmailAlertType::APPAYBILLS);
	dlg.DoModal();
}

// -------------------------------------------------------------
void	CMainFrame::OnDisplayFileInformation()
{
	CGBLFormWrap::ShowFileInformation();
}

// -------------------------------------------------------------
void	CMainFrame::OnRecalculateVendorBalances()
{
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_CFV_RECALCULATEVENDORBALANCES);
}

// -------------------------------------------------------------
void	CMainFrame::OnAdjustPostedItemDueDate()
{
	CAPLineTypeFactory::SetMode(CAPLineTypeFactory::AdjustPosted); // begbert 02-17-2006 VS8: warning C4482
	theApp.m_pFormManager->ShowFormExclusive(IDD_APF_ADJUST_POSTED_ITEM_DUE_DATE);
}

//------------------------------------------------------------------------------
// Function name   : CMainFrame::OpenGLMasterFromLookup
// Description     : GL Master Form.
// Return type     : void
// -------------------------------------------------------------
void	CMainFrame::OpenGLMasterFromLookup()
{
	si->LoadGLSystemSettings();
	theApp.m_pFormManager->ShowForm(IDD_GLMASTER);
}

// -------------------------------------------------------------
void	CMainFrame::OnSelectBatch(UINT unID)
{
	si->CurrentBatch.SelectBatch(BatchCommand[unID], OpenBatchType);
	StatusBar->Update();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableCopyVendors(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Vendor.bCopyVendors ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableRenumberVendors(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Vendor.bRenumberVendors ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableDefaultVendorTemplate(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Vendor.bDefualtVendorTemplate ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableImportExport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Vendor.ImportExport.bTotal ? TRUE : FALSE);
}

// -------------------------------------------------------------
//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
void	CMainFrame::OnEnableImportExportArcBill(CCmdUI* pCmdUI)
{
	bool bIntegrationConfigured = false;
	if (si->ApplicationSettings.ArcBillUsable &&
		si->ModuleSettings.APSettings.ExternalBillingType == 1)	//ArcBill
	{
		bIntegrationConfigured =
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserID.IsEmpty() &&
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserSecret.IsEmpty();
	}

	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(bIntegrationConfigured && APRights.Vendor.ImportExportArcBill.bTotal ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsRecurring(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.GenerateBillsFrom.bRecurring ? TRUE : FALSE);

	if (!APRights.EnterBills.GenerateBillsFrom.bTotal)
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsExternalFile(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.GenerateBillsFrom.bExternalFile ? TRUE : FALSE);

	if (!APRights.EnterBills.GenerateBillsFrom.bTotal)
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableEnterBillsGenerateFromExpensify(CCmdUI* pCmdUI)
{
	//RCG - 06/09/2021 - PBI 57746 - Added External Billing Type
	bool bIntegrationConfigured = false;
	if (si->ModuleSettings.APSettings.ExternalBillingType == 0)	//Expensify
	{
		bIntegrationConfigured =
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserID.IsEmpty() &&
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserSecret.IsEmpty() &&
			!si->ModuleSettings.APSettings.ExpensifyNextInvoiceNumber.IsEmpty();
	}
	else if (si->ApplicationSettings.ArcBillUsable &&
			 si->ModuleSettings.APSettings.ExternalBillingType == 1)	//ArcBill
	{
		bIntegrationConfigured =
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserID.IsEmpty() &&
			!si->ModuleSettings.APSettings.ExpensifyPartnerUserSecret.IsEmpty();
	}

	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(bIntegrationConfigured && APRights.EnterBills.GenerateBillsFrom.bExpensify ? TRUE : FALSE);

	if (!APRights.EnterBills.GenerateBillsFrom.bTotal)
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_MENU_ENTER_BILLS]->EnableMenuItem((UINT)MenuData[IDS_ENTERBILLS_GENERATE_BILLS_FROM].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePrintEditReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bPrintEditReport ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePrintInventoryLabels(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bPrintInventoryLabels ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePrintImmediateChecks(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bPrintImmediateChecks ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableElectronicFundsTransfer(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bElectronicFundsTransfer ? TRUE : FALSE);
}

// -------------------------------------------------------------
//	PBI 267
void	CMainFrame::OnEnableEnterBillsPositivePay(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bPostivePay ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableImmediateCheckRegister(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bImmediateCheckRegister ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePostBills(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bPostBills ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableClearBills(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.EnterBills.bClearBills ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableChangeLocalTransactionDate(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;

	pCmdUI->Enable(APRights.EnterBills.bChangeLocalTransactionDate ? TRUE : FALSE);
}
// -------------------------------------------------------------
// 1-35041 BK 11/11/10 added this function to differentiate Change Date on Enter Bills from Pay Bills
void	CMainFrame::OnEnablePayBillsChangeLocalTransactionDate(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;

	pCmdUI->Enable(APRights.PayBills.bChangeLocalTransactionDate ? TRUE : FALSE);
}
// -------------------------------------------------------------
void	CMainFrame::OnEnablePreparePaymentsAutomatically(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bPreparePaymentsAutomatically ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePayBillsPrintEditReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bPrintEditReport ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePayBillsElectronicFundsTransfer(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bElectronicFundsTransfer ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePrintChecks(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bPrintChecks ? TRUE : FALSE);
}

// -------------------------------------------------------------
//	PBI 267
void	CMainFrame::OnEnablePayBillsPositivePay(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bPositivePay ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableCheckRegister(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bCheckRegister ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePostPayments(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bPostPayments ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableClearPaymentsAdjustments(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PayBills.bClearPaymentsAdjustments ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableQuickVendorListReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bQuickVendorList ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableVendorLabelsReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bVendorLabels ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableMasterVendorReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bMasterVendor ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableAgingReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bAging ? TRUE : FALSE);
}

//// -------------------------------------------------------------
//void	CMainFrame::OnEnableTotalDebtReport(CCmdUI * pCmdUI)
//{
//	const stuAPNode&	APRights = si->UserRight.m_stuAccountsPayableNode;
//	pCmdUI->Enable(APRights.Reports.bTotalDebt ? TRUE : FALSE);
//}

// -------------------------------------------------------------
void	CMainFrame::OnEnableDebtReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bDebt ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableCashRequirementsReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bCashRequirements ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableOverdueReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bOverdue ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePrepaidReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bPrepaid ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableFutureLiabilityReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bFutureLiability ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableDatedInvoicePaymentReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bDatedInvoicePayment ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableGLExpenseDistribution(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bGLExpenseDistribution ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableHistoryReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bHistory ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableElectronicFile1099Report(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bElectronicFile1099 ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnable1099Report(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.b1099 ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableControlReport(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Reports.bControl ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableProcessPrepaidsFutures(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PeriodEnd.bProcessPrepaidsFuture ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePurgeOpenItems(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PeriodEnd.bPurgeOpenItems ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnablePurgeHistory(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PeriodEnd.bPurgeHistory ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableResetYTDVendorTotals(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PeriodEnd.bResetYTDVendorTotals ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableRemoveTemporaryVendors(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.PeriodEnd.bRemoveTempVendors ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableModulePreferences(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bModulePreferences ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableAPCodes(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bAPCodes ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableAPAllocationCodes(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bAPAllocationCodes ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableAPFrequencyCodes(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bAPFrequencyCodes ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableSetUpRecurringBills(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bSetupRecurringBills ? TRUE : FALSE);
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableDisplayFileInformation(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.FileMaintenance.bDisplayFileInformation ? TRUE : FALSE);

	if (!APRights.Options.FileMaintenance.bTotal)
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableRecalculateVendorBalances(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.FileMaintenance.bRecalculateVendorBalances ? TRUE : FALSE);

	if (!APRights.Options.FileMaintenance.bTotal)
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}

// -------------------------------------------------------------
void	CMainFrame::OnEnableAdjustPostedItemDueDate(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.FileMaintenance.bAdjustPostedItemDueDate ? TRUE : FALSE);

	if (!APRights.Options.FileMaintenance.bTotal)
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_GRAYED);
	else
		Menu[IDS_OPTIONS]->EnableMenuItem((UINT)MenuData[IDS_CT_TABLE_MAINTENANCE].MenuIndex, MF_BYPOSITION | MF_ENABLED);

	DrawMenuBar();
}
//Defect ID 1-26766, PGP(02-18-2008)
void CMainFrame::OnEnableUDF1Menu(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bUserDefinedField1 && APRights.Options.bTotal ? TRUE : FALSE);
}

//Defect ID 1-26766, PGP(02-18-2008)
void CMainFrame::OnEnableUDF2Menu(CCmdUI* pCmdUI)
{
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	pCmdUI->Enable(APRights.Options.bUserDefinedField2 && APRights.Options.bTotal ? TRUE : FALSE);
}

// begbert 08-09-2010 3.0 Interface : command handlers
void CMainFrame::OnNav_APVendorMaintenance() { SimulateClickOn(IDS_AP_MNU_CAP_VENDORMAINTENANCE); }
void CMainFrame::OnNav_APCopyVendors() { SimulateClickOn(IDS_OPTIONS_COPYVENDORS); }
void CMainFrame::OnNav_APRenumberVendors() { SimulateClickOn(IDS_OPTIONS_RENUMBERVENDORS); }
void CMainFrame::OnNav_APDefaultVendorTemplate() { SimulateClickOn(IDS_OPTIONS_DEFAULTVENDORTEMPLATE); }
void CMainFrame::OnNav_APImportExport() { SimulateClickOn(IDS_MENU_IMPORT_EXPORT); }
//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
void CMainFrame::OnNav_APImportExportArcBill() { SimulateClickOn(IDS_MENU_IMPORT_EXPORT_ARC_BILL); }
void CMainFrame::OnNav_APEnterBills() { SimulateClickOn(IDS_ENTERBILLS_ENTERBILLS); }
void CMainFrame::OnNav_APGenerateBillsfromRecurring() { SimulateClickOn(IDS_RECURRING); }
void CMainFrame::OnNav_APGenerateBillsfromExternal() { SimulateClickOn(IDS_EXTERNAL_FILE); }
void CMainFrame::OnNav_APEnterBillsElectronicsFundsTransfer() { SimulateClickOn(IDS_ENTERBILLS_ELECTRONICFUNDSTRANSFER); }
void CMainFrame::OnNav_APImmediateCheckRegister() { SimulateClickOn(IDS_IMMEDIATE_CHECK_REGISTER); }
void CMainFrame::OnNav_APPostBills() { SimulateClickOn(IDS_ENTERBILLS_POSTBILLS); }
void CMainFrame::OnNav_APClearBills() { SimulateClickOn(IDS_ENTERBILLS_CLEARBILLS); }
void CMainFrame::OnNav_APEnterBillsChangeLocalTransactionDate() { SimulateClickOn(IDS_CHANGE_LOCAL_TRANSACTION_DATE); }
void CMainFrame::OnNav_APPreparePaymentsAutomatically() { SimulateClickOn(IDS_PAYBILLS_PREPAREPAYMENTSAUTOMATICALLY); }
void CMainFrame::OnNav_APAdjustPayBills() { SimulateClickOn(IDS_PAYBILLS_ADJUSTPAYBILLS); }
void CMainFrame::OnNav_APPayBillsElectronicFundsTransfer() { SimulateClickOn(IDS_PAYBILLS_ELECTRONICFUNDSTRANSFER); }
void CMainFrame::OnNav_APPostPayments() { SimulateClickOn(IDS_PAYBILLS_POSTPAYMENTS); }
void CMainFrame::OnNav_APClearPaymentsandAdjustments() { SimulateClickOn(IDS_PAYBILLS_CLEARPAYMENTSADJUSTMENTS); }
// 1-35041 BK 11/11/10 changed string ID in order to differentiate Change Date on Enter Bills from Pay Bills
//void CMainFrame::OnNav_APPayBillsChangeLocalTransactionDate		() { SimulateClickOn(IDS_CHANGE_LOCAL_TRANSACTION_DATE); }
void CMainFrame::OnNav_APPayBillsChangeLocalTransactionDate() { SimulateClickOn(IDS_PAYBILLS_CHANGELOCALTRANSACTIONDATE); }
void CMainFrame::OnNav_APProcessPrepaidsandFutures() { SimulateClickOn(IDS_PERIODEND_PROCESSPREPAIDSAND); }
void CMainFrame::OnNav_APPurgeOpenItems() { SimulateClickOn(IDS_PERIODEND_PURGEOPENITEMS); }
void CMainFrame::OnNav_APPurgeHistory() { SimulateClickOn(IDS_PERIODEND_PURGEHISTORY); }
void CMainFrame::OnNav_APResetYTDTotals() { SimulateClickOn(IDS_RESET_YTD_VENDOR_TOTALS); }
void CMainFrame::OnNav_APRemoveTemporaryVendors() { SimulateClickOn(IDS_PERIODEND_REMOVE); }
void CMainFrame::OnNav_APModulePreferences() { SimulateClickOn(IDS_MODULE_PREFERENCES); }
void CMainFrame::OnNav_APEditCodes() { SimulateClickOn(IDS_OPTIONS_APCODES); }
void CMainFrame::OnNav_APAllocationCodes() { SimulateClickOn(IDS_OPTIONS_APALLOCATIONCODES); }
void CMainFrame::OnNav_APFrequencyCodes() { SimulateClickOn(IDS_MNU_FREQUENCYCODES); }
void CMainFrame::OnNav_APSetUpRecurringBills() { SimulateClickOn(IDS_OPTIONS_SETUPRECURRINGBILLS); }
void CMainFrame::OnNav_APDisplayTableInformation() { SimulateClickOn(IDS_CTRL_DISPLAY_FILE_INFO); }
void CMainFrame::OnNav_APRecalculateVendorBalances() { SimulateClickOn(IDS_OPTIONS_FILEMAINTANANCE_RECALCULATEVENDORBALANCES); }
void CMainFrame::OnNav_APAdjustPostedItemDueDate() { SimulateClickOn(IDS_OPTIONS_FILEMAINTANANCE_ADJUST); }
void CMainFrame::OnNav_APEnterBillsSelectBatch() { SimulateClickOn(IDS_AP_SELECT_BATCH_ENTERBILLS); }
void CMainFrame::OnNav_APEnterBillsSetUpBatch() { if (CMS::GetSI()->ApplicationSettings.MultiBatchMode != MBM_Single) SimulateClickOn(IDS_AP_ENTER_SETUP_BATCH); }	// begbert 11-18-2010 1-35103 : in single-batch mode, 'create a batch' is disabled.
void CMainFrame::OnNav_APPayBillsSelectBatch() { SimulateClickOn(IDS_AP_SELECT_BATCH_PAYBILLS); }
void CMainFrame::OnNav_APPayBillsSetUpBatch() { if (CMS::GetSI()->ApplicationSettings.MultiBatchMode != MBM_Single) SimulateClickOn(IDS_AP_PAY_SETUP_BATCH); }	// begbert 11-18-2010 1-35103 : in single-batch mode, 'create a batch' is disabled.
void CMainFrame::OnNav_APEnterBillsPrintEditReport() { SimulateClickOn(IDS_PRINT_EDIT_REPORT); }
void CMainFrame::OnNav_APEnterBillsPrintInventoryLabels() { SimulateClickOn(IDS_AP_PRINT_INVENTORY_LABELS); }
void CMainFrame::OnNav_APEnterBillsPrintImmediateChecks() { SimulateClickOn(IDS_ENTERBILLS_PRINTIMEEDIATECHECKS); }
void CMainFrame::OnNav_APPayBillsPrintEditReport() { SimulateClickOn(IDS_PAYBILLS_PRINTEDITREPORT); }
void CMainFrame::OnNav_APPayBillsPrintChecks() { SimulateClickOn(IDS_PAYBILLS_PRINTCHECKS); }
void CMainFrame::OnNav_APPayBillsCheckRegister() { SimulateClickOn(IDS_PAYBILLS_CHECKREGISTER); }
void CMainFrame::OnNav_APReportsQuickVendorList() { SimulateClickOn(IDS_REPORTS_QUICKVENDORLIST); }
void CMainFrame::OnNav_APReportsVendorLabels() { SimulateClickOn(IDS_REPORTS_VENDORLABELS); }
void CMainFrame::OnNav_APReportsMasterVendor() { SimulateClickOn(IDS_REPORTS_MASTERVENDOR); }
void CMainFrame::OnNav_APReportsAging() { SimulateClickOn(IDS_REPORTS_AGING); }
//void CMainFrame::OnNav_APReportsTotalsDebt() { SimulateClickOn(IDS_REPORTS_TOTALDEBT); }
//	PBI 41382	08/31/2017	mvt - Added debt report
void CMainFrame::OnNav_APReportsDebt() { SimulateClickOn(IDS_REPORTS_DEBT); }
void CMainFrame::OnNav_APReportsCashRequirements() { SimulateClickOn(IDS_REPORTS_CASHREQUIRMENTS); }
void CMainFrame::OnNav_APReportsOverdue() { SimulateClickOn(IDS_REPORTS_OVERDUE); }
void CMainFrame::OnNav_APReportsPrepaid() { SimulateClickOn(IDS_REPORTS_PREPAID); }
void CMainFrame::OnNav_APReportsFutureLiability() { SimulateClickOn(IDS_REPORTS_FUTURELIABLITY); }
void CMainFrame::OnNav_APReportsDatedInvoicePayment() { SimulateClickOn(IDS_REPORTS_DATEDINOVICEPAYMENT); }
void CMainFrame::OnNav_APReportsGLExpenseDistribution() { SimulateClickOn(IDS_REPORTS_GLEXPENSEDISTUBUTION); }
void CMainFrame::OnNav_APReportsHistory() { SimulateClickOn(IDS_REPORTS_HISTORY); }
void CMainFrame::OnNav_APReports1099() { SimulateClickOn(IDS_AP_MNU_TEN_NINTYNINE); }
void CMainFrame::OnNav_APReportsElectronicFile1099() { SimulateClickOn(IDS_ELECTRONIC_FILE_TEN_NINTYNINE); }
void CMainFrame::OnNav_APReportsControl() { SimulateClickOn(IDS_MENU_CONTROL); }
void CMainFrame::OnNav_APPayBillsPositivePay() { SimulateClickOn(IDS_AP_PAY_BILLS_POSITIVE_PAY); }
void CMainFrame::OnNav_APEnterBillsPositivePay() { SimulateClickOn(IDS_AP_ENTER_BILLS_POSITIVE_PAY); }
//	PBI 46406	09/26/2018	mvt - Added security for Internal Control Alerts in AP
void CMainFrame::OnNav_APManageInternalControlAlerts() { SimulateClickOn(IDS_MANAGE_INTERNAL_CONTROL_ALERTS); }
void CMainFrame::OnNav_APManageInternalControlAlertsEnterBills() { SimulateClickOn(IDS_AP_MANAGEINTERNALCONTROLALERTS_ENTERBILLS); }
void CMainFrame::OnNav_APManageInternalControlAlertsPayBills() { SimulateClickOn(IDS_AP_MANAGEINTERNALCONTROLALERTS_PAYBILLS); }
void CMainFrame::OnNav_APPayBillsSendInternalControlAlerts() { SimulateClickOn(IDS_SEND_INTERNAL_CONTROL_ALERTS); }
void CMainFrame::OnNav_APEnterBillsSendInternalControlAlerts() { SimulateClickOn(IDS_SENDINTERNALCONTROLALERTS_MENU); }
//	PBI 49849	06/14/2019	mvt - Added Expensify to navigation
void CMainFrame::OnNav_APGenerateBillsfromExpensify() { SimulateClickOn(IDS_MENU_EXTERNAL_BILLING); }

void CMainFrame::OnNav_GBLSelectBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	// begbert 11-16-2010 1-35103 : in single-batch mode the batch is always '___'.
	CString szBatch = CMS::GetSI()->ApplicationSettings.MultiBatchMode == MBM_Single ? _T("___") : szValue2;
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		CMS::GetSI()->CurrentBatch.SelectBatch(szBatch, AP_EnterBills);
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		CMS::GetSI()->CurrentBatch.SelectBatch(szBatch, AP_PayBills);
	}
	else
		ASSERT(FALSE);
}

void CMainFrame::OnNav_GBLEditBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnNav_APEnterBills();
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnNav_APAdjustPayBills();
	}
	else
		ASSERT(FALSE);
}

void CMainFrame::OnNav_GBLClearBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnClearBills(false);
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnClearPaymentsAdjustments(false);
	}
	else
		ASSERT(FALSE);
}

void CMainFrame::OnNav_GBLDeleteBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnClearBills(true);
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnClearPaymentsAdjustments(true);
	}
	else
		ASSERT(FALSE);
}

void CMainFrame::OnNav_GBLPostBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnNav_APPostBills();
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		OnNav_GBLSelectBatch(szDataType, nValue1, szValue2, szKeyFields);
		OnNav_APPostPayments();
	}
	else
		ASSERT(FALSE);
}

void CMainFrame::OnNav_GBLCreateBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields)
{
	if (szDataType == _T("AccountsPayableEnterBillsBatches"))
	{
		OnNav_APEnterBillsSetUpBatch();
	}
	else if (szDataType == _T("AccountsPayablePayBillsBatches"))
	{
		OnNav_APPayBillsSetUpBatch();
	}
	else
		ASSERT(FALSE);
}


CMainFrame::CNavigatorCodeBatchInfo CMainFrame::GetCodeBatchInfo(const CString& szDataType)
{
	if (szDataType == "AccountsPayableEnterBillsBatches")
		return CNavigatorCodeBatchInfo(_T("AP"), _T("BATCHLIST"), AP_EnterBills);
	else if (szDataType == "AccountsPayablePayBillsBatches")
		return CNavigatorCodeBatchInfo(_T("AP"), _T("BATCHLIST"), AP_PayBills);

	else if (szDataType == "AccountsPayableVendors")
		return CNavigatorCodeBatchInfo(_T("AP"), _T("LKP_AP_VENDOR"), _T("strVendor"), _T("strVendorName"), IDD_APF_VENDOR_MASTER, 0, CAPDllFormManager::SUB_FORM_2);
	else if (szDataType == "AccountsPayableCodes")
		return CNavigatorCodeBatchInfo(_T("AP"), _T("LKP_AP_CODE"), _T("strAPCode"), _T("strDescription"), IDD_APF_MFV_APCODE);
	else if (szDataType == "AccountsPayableAllocationCodes")
		return CNavigatorCodeBatchInfo(_T("AP"), _T("LKP_AP_ALLOCATION_CODES"), _T("strAllocationCode"), _T("strDescription"), IDD_APF_DLG_ALLOCATION_CODES);

	else if (szDataType == "UserDefinedAccountsPayable")
	{
		const CAPSystemInformation& APSettings = si->ModuleSettings.APSettings;
		CNavigatorCodeBatchInfo cbinfo(
			APSettings.UDF[0].Caption, CNavigatorCodeBatchInfo(_T("AP"), _T("LKP_AP_UDF1"), _T(""), _T("")),
			APSettings.UDF[1].Caption, CNavigatorCodeBatchInfo(_T("AP"), _T("LKP_AP_UDF2"), _T(""), _T("")));
		CAPDllFormManager::FillUDFInput(cbinfo.m_UDFInput[0], 1);
		CAPDllFormManager::FillUDFInput(cbinfo.m_UDFInput[1], 2);
		return cbinfo;
	}

	else
		return CNavigatorCodeBatchInfo();
}

//---------------------------------------------------------------------------
// server call to see if any Enter Bills or Pay Bills type batches exist in AP_Batches
//RCG - 09/23/2025 - PBI 65503 - Added check if batches exist
bool CMainFrame::DoEnterBillsPayBillsBatchesExist(enmBatchType intBatchType)
{
	bool bolBatchesExist = true;
	CXML clsXML;
	CXMLParams clsXMLCommand;
	CXMLParams clsXMLParams;
	CDataSet   clsDataSet;
	int intCurrentBatchType = si->CurrentBatch.BatchType;
	clsXMLParams.MakeParam(_T("strLocation"), si->CompanySettings.DefaultLocation);
	clsXMLParams.MakeParam(_T("bytBatchType"), intBatchType == AP_EnterBills ? _T("1") : _T("0"));
	clsXMLParams.MakeParam(_T("bolMultiBatchMode"), si->ApplicationSettings.MultiBatchMode ? _T("1") : _T("0"));

	CXMLParams::MakeXMLCommand(&clsXMLCommand, _T("GET"), _T("AP"), _T("GET_BATCH_COUNT"));
	clsXML.m_szXMLCommand = clsXMLCommand.GetXML();
	clsXML.m_szXMLData = clsXMLParams.GetXML();
	clsDataSet.LoadFromXML(clsXML.SendXML());

	CDataTable    clsTable;
	CDataRow    clsRow;
	int	BatchCount = 0;
	if (clsDataSet.TableExists(_T("TABLE")))
	{
		clsDataSet.GetTable(_T("TABLE"), &clsTable);
		clsTable.GetRow(0, &clsRow);
		BatchCount = clsRow.XMLInt(_T("BATCHCOUNT"));
		if (BatchCount == 0)
			bolBatchesExist = false;
		clsRow.Dispose();
		clsTable.Dispose();
	}

	return bolBatchesExist;
}

// InTimeTec: 11.20.2012.HS - Custom Menus
// Calls the server to fetch custom menus defined for this module and
// add the custom menus to the main menu bar.
void CMainFrame::CreateCustomMenu(void)
{
	CCMSDataAdapter	objDA;

	objDA.SetGetCommand(CMSStrings::XMLTags::GET);
	objDA.SetGetModule(_T("CT"));
	objDA.SetGetObject(_T("CMS_CUSTOMMENUS"));

	CDataSet objDS;
	CDataTable dataTable;
	CDataRow   dataRow;
	CString szMenuName;
	CString szCategory;
	CString szHashValue;
	CString szFilePath;
	bool bolIsUrl;
	CXMLDocument xmlDoc(CMSStrings::XMLTags::Root);
	CXMLElement root = xmlDoc.GetDocumentElement();
	CXMLElement table = root.AddNewChild(CMSStrings::XMLTags::TABLE);
	CXMLElement record = table.AddNewChild(CMSStrings::XMLTags::Record);
	record.AddNewChild(_T("strModule"), CMS::GetSI()->ApplicationSettings.ModuleStringID);
	//-------------------------------------

	const bool bolStatus = objDA.GetData(xmlDoc, objDS) == rcSuccess && objDS.TableExists(CMSStrings::XMLTags::Table);
	if (!bolStatus) return;
	objDS.GetTable(CMSStrings::XMLTags::Table, &dataTable);
	if (!dataTable.IsEmpty())
	{
		if (!AddMenu(&MainMenu, IDS_CUSTOM_OPTIONS)) return;

		for (int lRow = 0; lRow < dataTable.getRowCount(); lRow++)
		{
			dataTable.GetRow(lRow, &dataRow);
			szCategory = dataRow.XMLStr(_T("strCategory"));
			szMenuName = dataRow.XMLStr(_T("strMenuName"));
			szHashValue = dataRow.XMLStr(_T("strFileHash"));
			bolIsUrl = dataRow.XMLBOOL(_T("bolURL"));

			if (!szCategory.CompareNoCase(_T("None")))
			{
				if (!AddMenu(Menu[IDS_CUSTOM_OPTIONS], (UINT)(IDS_CUSTOM_MENU_START + lRow), szMenuName, 0)) break;
			}
			else
			{
				CMenu* const pMenu = this->Menu[IDS_CUSTOM_OPTIONS];
				CMenu* pObjMenu = m_clsCustomOptions.GetCustomMenuPopup(pMenu, szCategory);

				if (pObjMenu == NULL)
				{
					COXBitmapMenu menu;
					menu.CreatePopupMenu();
					pMenu->AppendMenu(MF_POPUP, (UINT_PTR)menu.Detach(), szCategory);
					pObjMenu = m_clsCustomOptions.GetCustomMenuPopup(pMenu, szCategory);
					if (!AddMenu(pObjMenu, (UINT)(IDS_CUSTOM_MENU_START + lRow), szMenuName, 0)) break;
				}
				else
				{
					if (!AddMenu(pObjMenu, (UINT)(IDS_CUSTOM_MENU_START + lRow), szMenuName, 0)) break;
				}
			}
			if (bolIsUrl)
			{
				szFilePath = dataRow.XMLStr(_T("strPath"));
				m_clsCustomOptions.AddToPathMap(IDS_CUSTOM_MENU_START + lRow, szFilePath);
			}
			else
			{
				if (!szHashValue.IsEmpty())
				{
					m_clsCustomOptions.AddToPublishedMap(IDS_CUSTOM_MENU_START + lRow, dataRow.XMLInt(_T("intRecordID")));
				}
				else
				{
					szFilePath = dataRow.XMLStr(_T("strPath")) + '\\' + dataRow.XMLStr(_T("strFileName"));
					m_clsCustomOptions.AddToPathMap(IDS_CUSTOM_MENU_START + lRow, szFilePath);
				}
			}
		}
	}
	xmlDoc.Dispose();
	objDS.Dispose();

	this->Frame->DrawMenuBar();
}
// InTimeTec: End

// InTimeTec: 11.20.2012.HS - Custom Menus
// Overloaded to receive the command messages for custom menus.
BOOL CMainFrame::OnCmdMsg(UINT nID, int nCode, void* pExtra, AFX_CMDHANDLERINFO* pHandlerInfo)
{
	if (pHandlerInfo == NULL)
	{
		if (m_clsCustomOptions.IsIDFound(nID))
		{
			if (nCode == CN_COMMAND)
			{
				// Handle WM_COMMAND message
				m_clsCustomOptions.OnProcessCustomMenu(nID);
			}
			else if (nCode == CN_UPDATE_COMMAND_UI)
			{
				// Update UI element state
				m_clsCustomOptions.OnUpdateCustomOptions((CCmdUI*)pExtra);
			}
			return TRUE;
		}
	}
	return __super::OnCmdMsg(nID, nCode, pExtra, pHandlerInfo);
}
// InTimeTec: End

// InTimeTec: 11.20.2012.HS - Custom Menus
// Enable/Disable the custom menu popup based on user security rights.
void CMainFrame::CustomMenuSecurityDisableItem()
{
	int	  nPos = -1;
	const stuAPNode& APRights = si->UserRight.m_stuAccountsPayableNode;
	CMenu* const pCustomOptionsMenu = Menu[IDS_CUSTOM_OPTIONS];
	if (pCustomOptionsMenu)
	{
		nPos = MenuData[IDS_CUSTOM_OPTIONS].MenuIndex;
		if (si->UserInformation.ID.IsEmpty())
			MenuData[IDS_REPORTS].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | MF_GRAYED);
		else
			MenuData[IDS_CUSTOM_OPTIONS].ParentMenu->EnableMenuItem((UINT)nPos, MF_BYPOSITION | (APRights.bCustomOptions ? (UINT)MF_ENABLED : (UINT)MF_GRAYED));
	}

}
// InTimeTec: End

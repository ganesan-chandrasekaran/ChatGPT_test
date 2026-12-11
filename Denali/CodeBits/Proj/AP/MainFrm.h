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
#pragma once

 // Version 3.0
 //#include "..\gblforms\CMSSDIMainFrame.h"
#include "..\gblforms\CMSMDIMainFrame.h"
// InTimeTec: 11.20.2012.HS - Custom Menus
#include "..\GBLForms\CMSCustomOptions.h"
// InTimeTec: End

class __declspec(dllexport) CMainFrame
	: public CCMSMDIMainFrame		// Version 3.0 CCMSMDIMainFrame = CCMSSDIMainFrame
{
	DECLARE_CLASS_NOCOPY(CMainFrame)
	DECLARE_DYNAMIC(CMainFrame)

	enum enmTBButtonIndexes
	{
		enuTBStartIdx = ((int)ICMSMainFrameWnd::enuTBEndIdx) - 1,		//picking up where ICMSMainFrameWnd::enmTBButtonIndexes left off
		enuTBEnterBillsIdx,
		enuTBAdjustBillsIdx,
		enuTBVendorMaintIdx,
		enuTBEndIdx								//add new items before enuTBEndIdx
	};

	enum enmAPGUIItem
	{
		VendorMaintenanceButton,
		EnterBillsButton,
		PayBillsButton
	};

	enum enmFormProcesses
	{
		AP_None = 0,
		AP_PreparePayments = 1,
		AP_TranEntry = 2,
		AP_GenerateRecurring = 3,
		AP_GenerateExternal = 4,
		AP_EnterBillsPrintEdit = 5,
		AP_PayBillsPrintEdit = 6,
		AP_PrintChecks = 7,
		AP_CheckRegister = 8,
		AP_EFT = 9,
		AP_Post = 10,
		AP_ClearBatch = 11,
		AP_ProcessPrepaidFuture = 12,
		AP_SendInternalControlAlerts = 13,
		AP_GenerateExpensify = 14,
		AP_GenerateArcBill = 15,
		AP_SetupBatch = GOTO_SETUPBATCH,

	};

	enum enmBatchType
	{
		AP_PayBills = 0,
		AP_EnterBills = 1
	};

	typedef std::map<enmAPGUIItem, bool>		APGUIAccessMap;

public:
	CMainFrame(void);
	virtual ~CMainFrame(void);
	void ModifyMenuForLicenseServer(void);								// 1-34044 BK 1/8/10 Print Inventory Labels only visible when IN is installed

private:
	enmBatchType					m_enuBatchType;
	enmBatchType					m_enuOpenedMenuBatchType;			//Holds the currently opened menu item type. (enterbills/paybills) See OnSelectBatch
	mutable APGUIAccessMap			m_APGUIAccess;
	bool DoEnterBillsPayBillsBatchesExist(enmBatchType intBatchType);	//RCG - 09/23/2025 - PBI 65503

protected:
	virtual bool			CreateMenu(void);
	virtual void			CreateModuleToolBar(void);					// Routine to override in each module
	virtual void			MenuSecurityDisableItems(void);				// virtual function overridden from the base class for enabling / disabling menu items based on user rights
	virtual void			UpdateMenu(bool bStartUp = true);
	virtual bool			UpdateMenuUDF(void);

	// InTimeTec: 11.20.2012.HS - Custom Menus
	virtual void	CreateCustomMenu(void);
	virtual void	CustomMenuSecurityDisableItem(void);
	virtual BOOL	OnCmdMsg(UINT nID, int nCode, void * pExtra, AFX_CMDHANDLERINFO * pHandlerInfo);
	CMSCustomOptions m_clsCustomOptions;
	// InTimeTec: End

	virtual void			StartProcess(int pintProcess);				//  Used for selecting a batch and then starting a process
	void					OpenGLMasterFromLookup(void);

	virtual void			MenuUpdateBatchControlMenuItem(CMenu *pParentMenuItem, UINT uInsertBeforeThisMenuItem, enmBatchType intBatchType = AP_PayBills); // called to update the journal menu popup to show or hide the batch control menu item
	virtual void			MenuAddLast8Batches(CMenu *pParentMenuItem, enmBatchType intBatchType);

	// Show Checks Not Printed Dialog.
	bool					ShowAPChecksNotPrinted(void);
	void					OpenUDFDialog(int nUDF);

	bool					get_CanAPAccess(enmAPGUIItem eItem) const { return m_APGUIAccess[eItem]; }
	void					put_CanAPAccess(enmAPGUIItem eItem, bool bolAccess) { m_APGUIAccess[eItem] = bolAccess; }
	enmBatchType			get_BatchType(void) const { return m_enuBatchType; }
	void					put_BatchType(enmBatchType eItem) { m_enuBatchType = eItem; }
	enmBatchType			get_OpenBatchType(void) const { return m_enuOpenedMenuBatchType; }
	void					put_OpenBatchType(enmBatchType eItem) { m_enuOpenedMenuBatchType = eItem; }
	CMenu *					get_BatchMenu(enmBatchType eItem);

	__declspec(property(get = get_CanAPAccess, put = put_CanAPAccess))		bool						CanAPAccess[];
	__declspec(property(get = get_BatchType, put = put_BatchType))						enmBatchType	BatchType;
	__declspec(property(get = get_OpenBatchType, put = put_OpenBatchType))	enmBatchType	OpenBatchType;
	__declspec(property(get = get_BatchMenu))														CMenu *				BatchMenu[];

	DECLARE_MESSAGE_MAP()

	virtual BOOL			PreCreateWindow(CREATESTRUCT& cs);
	virtual int				OnCreate(LPCREATESTRUCT lpCreateStruct);
	virtual BOOL			OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult);

	// ---- Vendor Menu ---------
	afx_msg void			OnVendorMaintenance(void);
	afx_msg void			OnCopyVendors(void);
	afx_msg void			OnRenumberVendors(void);
	afx_msg void			OnDefaultVendorTemplate(void);
	afx_msg void			OnImportExport(void);
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	afx_msg void			OnImportExportArcBill(void);

	// ---- Enter Bills Menu ----
	afx_msg void			OnEnterBills(void);
	afx_msg void			OnEnterBillsRecurring(void);
	afx_msg void			OnEnterBillsExternalFile(void);
	afx_msg void			OnEnterBillsGenerateFromExpensify(void);
	afx_msg void			OnEnterBillsGenerateFromArcBill(void);
	afx_msg void			OnPrintEditReport(void);
	afx_msg void			OnEnterBillsSendInternalControlAlerts();
	afx_msg void			OnPrintInventoryLabels(void);
	afx_msg void			OnPrintImmediateChecks(void);
	afx_msg void			OnElectronicFundsTransfer(void);
	//	PBI 267
	afx_msg void			OnEnterBillsPositivePay(void);
	afx_msg void			OnImmediateCheckRegister(void);
	afx_msg void			OnPostBills(void);
	afx_msg void			OnEnterBillsSelectBatch(void);
	afx_msg void			OnEnterBillsSetupBatch(void);
	afx_msg void			OnClearBills(void);
	void			OnClearBills(bool bDeleteBatch);
	afx_msg void			OnChangeLocalTransactionDate(void);

	// ---- Pay Bills Menu ------
	afx_msg void			OnPreparePaymentsAutomatically(void);
	afx_msg void			OnAdjustPayBills(void);
	afx_msg void			OnPayBillsPrintEditReport(void);
	afx_msg void			OnPayBillsSendInternalControlAlerts();
	afx_msg void			OnPayBillsElectronicFundsTransfer(void);
	afx_msg void			OnPrintChecks(void);
	//	PBI 267
	afx_msg void			OnPayBillsPositivePay(void);
	afx_msg void			OnCheckRegister(void);
	afx_msg void			OnPostPayments(void);
	afx_msg void			OnPayBillsSelectBatch(void);
	afx_msg void			OnPayBillsSetupBatch(void);
	afx_msg void			OnClearPaymentsAdjustments(void);
	void			OnClearPaymentsAdjustments(bool bDeleteBatch);

	// ---- Reports Menu --------
	afx_msg void			OnQuickVendorListReport(void);
	afx_msg void			OnVendorLabelsReport(void);
	afx_msg void			OnMasterVendorReport(void);
	afx_msg void			OnAgingReport(void);
	afx_msg void			OnTotalDebtReport(void);
	afx_msg void			OnCashRequirementsReport(void);
	afx_msg void			OnOverdueReport(void);
	afx_msg void			OnPrepaidReport(void);
	afx_msg void			OnFutureLiabilityReport(void);
	afx_msg void			OnDatedInvoicePaymentReport(void);
	afx_msg void			OnGLExpenseDistribution(void);
	afx_msg void			OnHistoryReport(void);
	afx_msg void			OnMonthlyBalanceHistoryReport(void);
	afx_msg void			On1099Report(void);
	afx_msg void			OnElectronicFile1099Report(void);
	afx_msg void			OnControlReport(void);
	afx_msg void			OnRecurringBillsReport(void);
	//	PBI 41382	08/31/2017	mvt - Added debt report
	afx_msg void			OnDebtReport(void);

	// ---- Period End Menu -----
	afx_msg void			OnProcessPrepaidsFutures(void);
	afx_msg void			OnPurgeOpenItems(void);
	afx_msg void			OnUpdateMonthlyBalanceHistory(void);
	afx_msg void			OnPurgeHistory(void);
	afx_msg void			OnResetYTDVendorTotals(void);
	afx_msg void			OnRemoveTemporaryVendors(void);
	afx_msg void			OnPurgeMonthlyBalanceHistory(void);

	// ---- Options Menu --------
	afx_msg void			OnModulePreferences(void);
	afx_msg void			OnAPCodes(void);
	afx_msg void			OnOptionsUDF1(void);
	afx_msg void			OnOptionsUDF2(void);
	afx_msg void			OnAPAllocationCodes(void);
	afx_msg void			OnAPFrequencyCodes(void);
	afx_msg void			OnSetUpRecurringBills(void);
	afx_msg void			OnManageInternalControlAlertsEnterBills();
	afx_msg void			OnManageInternalControlAlertsPayBills();
	afx_msg void			OnSetUpMonthlyBalanceHistory(void);
	afx_msg void			OnDisplayFileInformation(void);
	afx_msg void			OnRecalculateVendorBalances(void);
	afx_msg void			OnAdjustPostedItemDueDate(void);

	afx_msg void			OnEnableVendorMaintenanceButton(CCmdUI * pCmdUI);// AP
	afx_msg void			OnEnableEnterBillsButton(CCmdUI * pCmdUI);		// AP
	afx_msg void			OnEnablePayBillsButton(CCmdUI * pCmdUI);			// AP
	afx_msg void			OnEnableBatch(CCmdUI * pCmdUI);			// AP
	afx_msg void			OnEnableEnterBillsSetupBatch(CCmdUI * pCmdUI);			// AP
	afx_msg void			OnEnableEnterBillsSelectBatch(CCmdUI * pCmdUI);			// AP
	afx_msg void			OnEnablePayBillsSelectBatch(CCmdUI * pCmdUI);			// AP
	afx_msg void			OnEnablePayBillsSetupBatch(CCmdUI * pCmdUI);			// AP

	afx_msg void			OnEnableCopyVendors(CCmdUI * pCmdUI);
	afx_msg void			OnEnableRenumberVendors(CCmdUI * pCmdUI);
	afx_msg void			OnEnableDefaultVendorTemplate(CCmdUI * pCmdUI);
	afx_msg void			OnEnableImportExport(CCmdUI * pCmdUI);
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	afx_msg void			OnEnableImportExportArcBill(CCmdUI* pCmdUI);
	afx_msg void			OnEnableEnterBillsRecurring(CCmdUI * pCmdUI);
	afx_msg void			OnEnableEnterBillsExternalFile(CCmdUI * pCmdUI);
	afx_msg void			OnEnableEnterBillsGenerateFromExpensify(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePrintEditReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePrintInventoryLabels(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePrintImmediateChecks(CCmdUI * pCmdUI);
	afx_msg void			OnEnableElectronicFundsTransfer(CCmdUI * pCmdUI);
	//	PBI 267
	afx_msg void			OnEnableEnterBillsPositivePay(CCmdUI * pCmdUI);
	afx_msg void			OnEnableImmediateCheckRegister(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePostBills(CCmdUI * pCmdUI);
	afx_msg void			OnEnableClearBills(CCmdUI * pCmdUI);
	afx_msg void			OnEnableChangeLocalTransactionDate(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePayBillsChangeLocalTransactionDate(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePreparePaymentsAutomatically(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePayBillsPrintEditReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePayBillsElectronicFundsTransfer(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePrintChecks(CCmdUI * pCmdUI);
	//	PBI 267
	afx_msg void			OnEnablePayBillsPositivePay(CCmdUI * pCmdUI);
	afx_msg void			OnEnableCheckRegister(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePostPayments(CCmdUI * pCmdUI);
	afx_msg void			OnEnableClearPaymentsAdjustments(CCmdUI * pCmdUI);
	afx_msg void			OnEnableQuickVendorListReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableVendorLabelsReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableMasterVendorReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableAgingReport(CCmdUI * pCmdUI);
//	afx_msg void			OnEnableTotalDebtReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableCashRequirementsReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableOverdueReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePrepaidReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableFutureLiabilityReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableDatedInvoicePaymentReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableGLExpenseDistribution(CCmdUI * pCmdUI);
	afx_msg void			OnEnableHistoryReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableElectronicFile1099Report(CCmdUI * pCmdUI);
	afx_msg void			OnEnable1099Report(CCmdUI * pCmdUI);
	afx_msg void			OnEnableControlReport(CCmdUI * pCmdUI);
	afx_msg void			OnEnableProcessPrepaidsFutures(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePurgeOpenItems(CCmdUI * pCmdUI);
	afx_msg void			OnEnablePurgeHistory(CCmdUI * pCmdUI);
	afx_msg void			OnEnableResetYTDVendorTotals(CCmdUI * pCmdUI);
	afx_msg void			OnEnableRemoveTemporaryVendors(CCmdUI * pCmdUI);
	afx_msg void			OnEnableModulePreferences(CCmdUI * pCmdUI);
	afx_msg void			OnEnableAPCodes(CCmdUI * pCmdUI);
	afx_msg void			OnEnableAPAllocationCodes(CCmdUI * pCmdUI);
	afx_msg void			OnEnableAPFrequencyCodes(CCmdUI * pCmdUI);
	afx_msg void			OnEnableSetUpRecurringBills(CCmdUI * pCmdUI);
	afx_msg void			OnEnableDisplayFileInformation(CCmdUI * pCmdUI);
	afx_msg void			OnEnableRecalculateVendorBalances(CCmdUI * pCmdUI);
	afx_msg void			OnEnableAdjustPostedItemDueDate(CCmdUI * pCmdUI);
	//	PBI 41382	08/31/2017	mvt - Added AP Debt report
	afx_msg void			OnEnableDebtReport(CCmdUI *pCmdUI);

	afx_msg void			OnInitMenuPopup(CMenu * pPopupMenu, UINT nIndex, BOOL bSysMenu);

	//Override from CMSMainFrame to provide specialized batch selection params in AP.
	afx_msg void			OnSelectBatch(UINT unItemID);
	afx_msg void			OnEnableSelectBatch(CCmdUI * pCmdUI);

	afx_msg void			OnEnableUDF1Menu(CCmdUI * pCmdUI);	//Defect ID 1-26766, PGP(02-18-2008)
	afx_msg void			OnEnableUDF2Menu(CCmdUI * pCmdUI);	//Defect ID 1-26766, PGP(02-18-2008)

	//	PBI 46406	09/26/2018	mvt - Added security for Internal Control Alerts in AP
	afx_msg void			OnEnablePayBillsSendInternalControlAlerts(CCmdUI *pCmdUI);
	afx_msg void			OnEnableEnterBillsSendInternalControlAlerts(CCmdUI *pCmdUI);
	afx_msg void			OnEnableManageInternalControlAlerts();
	afx_msg void			OnEnableManageInternalControlAlertsEnterBills(CCmdUI *pCmdUI);
	afx_msg void			OnEnableManageInternalControlAlertsPayBills(CCmdUI *pCmdUI);

	// begbert 08-09-2010 3.0 Interface : command handlers
	virtual void OnNav_APVendorMaintenance();
	virtual void OnNav_APCopyVendors();
	virtual void OnNav_APRenumberVendors();
	virtual void OnNav_APDefaultVendorTemplate();
	virtual void OnNav_APImportExport();
	//RCG - 06/10/2021 - PBI 57746 - Added Import/Export ArcBill
	virtual void OnNav_APImportExportArcBill();
	virtual void OnNav_APEnterBills();
	virtual void OnNav_APGenerateBillsfromRecurring();
	virtual void OnNav_APGenerateBillsfromExternal();
	virtual void OnNav_APEnterBillsElectronicsFundsTransfer();
	virtual void OnNav_APImmediateCheckRegister();
	virtual void OnNav_APPostBills();
	virtual void OnNav_APClearBills();
	virtual void OnNav_APEnterBillsChangeLocalTransactionDate();
	virtual void OnNav_APPreparePaymentsAutomatically();
	virtual void OnNav_APAdjustPayBills();
	virtual void OnNav_APPayBillsElectronicFundsTransfer();
	virtual void OnNav_APPostPayments();
	virtual void OnNav_APClearPaymentsandAdjustments();
	virtual void OnNav_APPayBillsChangeLocalTransactionDate();
	virtual void OnNav_APProcessPrepaidsandFutures();
	virtual void OnNav_APPurgeOpenItems();
	virtual void OnNav_APPurgeHistory();
	virtual void OnNav_APResetYTDTotals();
	virtual void OnNav_APRemoveTemporaryVendors();
	virtual void OnNav_APModulePreferences();
	virtual void OnNav_APEditCodes();
	virtual void OnNav_APAllocationCodes();
	virtual void OnNav_APFrequencyCodes();
	virtual void OnNav_APSetUpRecurringBills();
	virtual void OnNav_APDisplayTableInformation();
	virtual void OnNav_APRecalculateVendorBalances();
	virtual void OnNav_APAdjustPostedItemDueDate();
	virtual void OnNav_APEnterBillsSelectBatch();
	virtual void OnNav_APEnterBillsSetUpBatch();
	virtual void OnNav_APPayBillsSelectBatch();
	virtual void OnNav_APPayBillsSetUpBatch();
	virtual void OnNav_APEnterBillsPrintEditReport();
	virtual void OnNav_APEnterBillsPrintInventoryLabels();
	virtual void OnNav_APEnterBillsPrintImmediateChecks();
	virtual void OnNav_APPayBillsPrintEditReport();
	virtual void OnNav_APPayBillsPrintChecks();
	virtual void OnNav_APPayBillsCheckRegister();
	virtual void OnNav_APReportsQuickVendorList();
	virtual void OnNav_APReportsVendorLabels();
	virtual void OnNav_APReportsMasterVendor();
	virtual void OnNav_APReportsAging();
//	virtual void OnNav_APReportsTotalsDebt();
	virtual void OnNav_APReportsCashRequirements();
	virtual void OnNav_APReportsOverdue();
	virtual void OnNav_APReportsPrepaid();
	virtual void OnNav_APReportsFutureLiability();
	virtual void OnNav_APReportsDatedInvoicePayment();
	virtual void OnNav_APReportsGLExpenseDistribution();
	virtual void OnNav_APReportsHistory();
	virtual void OnNav_APReports1099();
	virtual void OnNav_APReportsElectronicFile1099();
	virtual void OnNav_APReportsControl();
	virtual void OnNav_APPayBillsPositivePay();
	virtual void OnNav_APEnterBillsPositivePay();
	//	PBI 41382	08/31/2017	mvt - Added debt report
	virtual void OnNav_APReportsDebt();
	//	PBI 49849	06/14/2019	mvt - Added Expensify to navigation
	virtual void OnNav_APGenerateBillsfromExpensify();

	//	PBI 46406	09/26/2018	mvt - Added security for Internal Control Alerts in AP
	virtual void OnNav_APEnterBillsSendInternalControlAlerts();
	virtual void OnNav_APPayBillsSendInternalControlAlerts();
	virtual void OnNav_APManageInternalControlAlerts();
	virtual void OnNav_APManageInternalControlAlertsPayBills();
	virtual void OnNav_APManageInternalControlAlertsEnterBills();

	virtual void OnNav_GBLSelectBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);
	virtual void OnNav_GBLEditBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);
	virtual void OnNav_GBLClearBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);
	virtual void OnNav_GBLDeleteBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);
	virtual void OnNav_GBLPostBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);
	virtual void OnNav_GBLCreateBatch(const CString& szDataType, int nValue1, const CString& szValue2, const CString& szKeyFields);

	virtual CNavigatorCodeBatchInfo GetCodeBatchInfo(const CString& szDataType);
};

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
 *	Date:		08/16/2005
 *	Author:		Barbara Knuff
 ******************************************************************************/

#include "stdafx.h"
#include "MP_CFV_ModPrefs.h"
#include ".\mp_cfv_modprefs.h"

 // CMP_CFV_ModPrefs
IMPLEMENT_DYNCREATE(CMP_CFV_ModPrefs, CCMSFormView)
//---------------------------------------------------------------------------
CMP_CFV_ModPrefs::CMP_CFV_ModPrefs() : CCMSFormView(CMP_CFV_ModPrefs::IDD)
, m_szSystemTable(EMPTY_STRING)
, m_szHeaderString(EMPTY_STRING)
, m_uiHeaderTextID(0)
, m_uiModuleID(0)
, m_bIsSales(false)
, m_bIsMultiBatch(false)
, m_bIsBatchModeChanged(false)
// always close form on save (exception: sometimes need to save before opening a dialog (GL AdjustAccountSegments dialog)
, m_bCloseFormOnSave(true)
{
	m_bEXMode = true;

	// set module in CFormView class
	m_szModule = CMS::GetSI()->ApplicationSettings.ModuleStringID;
	m_bIsSales = (m_szModule == _T("SA")) ? true : false;
	m_bIsMultiBatch = CMS::GetSI()->ApplicationSettings.MultiBatchMode == MBM_Multi;
	//if (m_bIsSales)
	//	m_bEXShowTopHeader = false ;	//No top header needed.

	// initialize default property pages
	m_pgIntegration.reset(new CMP_PPG_Integration(*this));
	//m_pgUDF.reset(new CMP_PPG_UDF(*this));
	m_pgUDF.reset(new CMP_PPG_SalesUDF(*this));
	// InTimeTec: 10.15.2012.HS - Custom Reports
	m_pgCustomOptions.reset(new CMP_PPG_CustomOptions(*this));
	// InTimeTec: End
	m_pgPrintOptions.reset(new CMP_PPG_PrinterOptions(*this));

	// register message to receive from lookup so used items will be removed from lookup
	m_pgUDF->GetHeaderGrid()->Register(WM_CMSLISTCTRL_FILTER_DATA, this);
	m_pgUDF->GetDetailGrid()->Register(WM_CMSLISTCTRL_FILTER_DATA, this);

	if (CMS::GetSI()->ApplicationSettings.IsSA())
		m_szSubForm = _T("14F99047-99D9-47a7-BB57-D6F1E748EB38");
	else if (CMS::GetSI()->ApplicationSettings.IsAR())
		m_szSubForm = _T("C8ED2512-C821-4dab-9C80-445F6FAC05CB");
	else if (CMS::GetSI()->ApplicationSettings.IsIN())
		m_szSubForm = _T("E5470BA6-7EED-4fad-9F9E-E894DE04300C");
	else if (CMS::GetSI()->ApplicationSettings.IsGL())
		m_szSubForm = _T("8CE6833A-D65D-4a3a-95F3-136C732BA84E");
	else if (CMS::GetSI()->ApplicationSettings.IsBR())
		m_szSubForm = _T("7A191866-9EFD-4481-94AA-C15578411B6B");
	else if (CMS::GetSI()->ApplicationSettings.IsPO())	// begbert 06-09-2008 1-30042 : added this
		m_szSubForm = _T("244F848E-A72B-4975-A275-40BCF13F57E6");
	else if (CMS::GetSI()->ApplicationSettings.IsCT())	// begbert 06-09-2008 1-30042 : added this
		m_szSubForm = _T("FA2A7DAC-2CB1-4FE0-BE60-9ECA79DB2AA4");
}

//---------------------------------------------------------------------------
CMP_CFV_ModPrefs::~CMP_CFV_ModPrefs()
{}

//---------------------------------------------------------------------------
void CMP_CFV_ModPrefs::DoDataExchange(CDataExchange* pDX)
{
	CCMSFormView::DoDataExchange(pDX);
	DDX_PropertySheet(pDX, IDC_GBL_PLACEHOLDER, m_clsPropSheet);
}

//---------------------------------------------------------------------------
BEGIN_MESSAGE_MAP(CMP_CFV_ModPrefs, CCMSFormView)
	//Defect ID 1-28843, PGP(03-29-2008)
	ON_BN_CLICKED(IDC_GBL_BTN_OK, &CMP_CFV_ModPrefs::OnBnClickedOk)
	ON_BN_CLICKED(IDCANCEL, &CMP_CFV_ModPrefs::OnBnClickedCancel)
END_MESSAGE_MAP()

//---------------------------------------------------------------------------
// startup before form is displayed
bool CMP_CFV_ModPrefs::OnStartup(LPARAM& lpInput)
{
	//TODO: TEMP when trying to lock sales maint need to add param to clsDataLock.Lock with module 1 or 2
	// to add param for module 1 or 2 - see Sourcesafe Andy's changes #61 in GBLSetupBatch for his error 1-22886

	// if another form is open then display message and return
	if (!IsOpenedExclusively())  return false;

	// lock system record
	CCMSDataLock& clsDataLock = m_pEXMaintDoc->GetDataLock();
	clsDataLock = m_pEXMaintDoc->GetDataLock();
	if (!clsDataLock.Lock(m_szModule, m_szSystemTable))
		return false;
	m_pEXMaintDoc->SetAutoLock(false);
	// 1-35398 BK 4/15/11 this is wrong because all modules integrated need to be loaded
	//if (!ReloadSystemGlobals())
	if (!CMS::GetSI()->LoadModuleValuesFromServer())
		return false;

	// InTimeTec : 05/07/2013 : Custom Menus/ Custom Reports
	if (CMS::GetSI()->ApplicationSettings.IsCT())
		m_pEXMaintDoc->SetSaveSpecial(true);
	// InTimeTec : End

	return __super::OnStartup(lpInput);
}

//----------------------------------------------------------------------------
// check that this is the only form open
bool CMP_CFV_ModPrefs::IsOpenedExclusively()
{
	ICMSMainFrameWnd* const pFrame = CMS::GetSI()->IApplicationMainFrame;
	if (pFrame->WindowCount > 1)
	{
		CGBLForm::CMSMessageBox(this, IDS_ERR_MSG_MODULEPREF_CONSTANTS, IDS_COUGAR_MOUNTAIN, MB_ICONSTOP | MB_OK);
		return false;
	}
	return true;
}

//---------------------------------------------------------------------------
// unlock system table
void CMP_CFV_ModPrefs::OnFormClose()
{
	m_pEXMaintDoc->GetDataLock().Unlock();
}

//---------------------------------------------------------------------------
// after form is created and completely setup may need this for some modules
void CMP_CFV_ModPrefs::OnInitialUpdate()
{
	__super::OnInitialUpdate();
}

//---------------------------------------------------------------------------
// set the control captions
void CMP_CFV_ModPrefs::LoadResources()
{
	__super::LoadResources();

	// set form title (Module Preferences or Order Entry Preferences/Point of Sale Preferences)
	CGBLForm::SetFormTitle(this, IDS_CTRL_MODULE_PREFERENCES);
	if (CMS::GetSI()->ApplicationSettings.ModuleID == IDS_SA_MODULE)
		CGBLForm::SetFormTitle(this, IDS_PS_PREF);

	// if not Sales Maint module set large icon and set form description
	if (!m_bIsSales)
	{
		HICON icoLarge = CMS::GetSI()->Drawing.Icons.ModulePrefs();
		m_pEXTopHeader->SetHeadIcon(icoLarge);
		if (m_uiHeaderTextID > 0)
			SetFormDescription(m_uiHeaderTextID);
		else
			SetFormDescription(m_szHeaderString);
	}
}

//---------------------------------------------------------------------------
// Sets control sizes on controls that resize only at startup.
// If the user could resize the form, these controls would not resize.
void CMP_CFV_ModPrefs::SetControlSizes()
{
	__super::SetControlSizes();

	m_clsPropSheet.SizeToFit();
}

//---------------------------------------------------------------------------
// Positions the controls and sets up resizing rules
void CMP_CFV_ModPrefs::SetupLayoutManager()
{
	__super::SetupLayoutManager();
}

//---------------------------------------------------------------------------
// Sets the form bounds
// pRightBound  - What the right side of the form should wrap to.
// pBottomBound - What the bottom side of the form should wrap to.
void CMP_CFV_ModPrefs::GetFormBounds(CWnd*& pRightBound, CWnd*& pBottomBound)
{
	pRightBound = &m_clsPropSheet;
	pBottomBound = &m_clsPropSheet;

	__super::GetFormBounds(pRightBound, pBottomBound);
}

//---------------------------------------------------------------------------
// This is called after the form has been wrapped.  Allows you to fix any minor
// sizing issues that sometimes can arise.
// It's usually a good idea to put GetFormBound's pRightBound here so it sizes properly.
void CMP_CFV_ModPrefs::PostWrapForm()
{
	__super::PostWrapForm();

	m_pEXLayoutManager->AnchorControlRight(&m_clsPropSheet);
	m_pEXLayoutManager->AnchorControlBottom(&m_clsPropSheet);
}

//---------------------------------------------------------------------------
// receive message from lookup to remove used items from UDF lookup
void CMP_CFV_ModPrefs::OnEvent(CCMSSubject* pSubject, UINT uiEvent, CCMSMessage& objMsg)
{
	if (uiEvent == WM_CMSLISTCTRL_FILTER_DATA)
	{
		CCMSDetailGridCustomize* const pMsg = DYNAMIC_DOWNCAST(CCMSDetailGridCustomize, &objMsg);
		ASSERT(pMsg);

		CDataTable& dt = pMsg->DetailGrid->DataTable;

		// go thru array, of data from both grids, to add/remove items from lookup
		CStringArray* arrUDF = m_pgUDF->GetUdfArray();
		for (int nRow = 0; nRow < arrUDF->GetCount(); nRow++)
		{
			CDataRow dr;
			for (int nRow2 = 0; nRow2 < dt.getRowCount(); )
			{
				dt.GetRow(nRow2, &dr);
				if (dr.IsEmpty())
				{
					nRow2++;
					continue;
				}
				else if (dr.XMLStr(1) == arrUDF->GetAt(nRow))
				{
					dr.Dispose();
					dt.RemoveRow(nRow2);
					continue;
				}
				nRow2++;
			}
			dr.Dispose();
		}
	}
}

//---------------------------------------------------------------------------
// cancel button clicked
void CMP_CFV_ModPrefs::OnBnClickedCancel()
{
	OnCancel();
	// InTimeTec: 04.24.2013.HS - Custom Menus
	// Custom Menus information might get changed (if deleted), so update in menu bar.
	if (m_pEXMaintDoc->IsModified() && m_uiModuleID == IDS_CT_MODULE)
		CGBLForm::SendMessageToMainFrame(WM_UPDATE_CUSTOM_MENU, 0);
	// InTimeTec: End
}

//---------------------------------------------------------------------------
// ok button clicked
// placed code here because CMSFormView doesn't receive msg from CMSMaintDoc
void CMP_CFV_ModPrefs::OnBnClickedOk()
{
	if (m_pEXMaintDoc->IsModified())
	{
		// begbert 06-02-2011 1-35942 : Note the prior state of the PO encumbrance flag...
		bool bPriorbPostEncumber = CMS::GetSI()->ModuleSettings.POSettings.bPostEncumber;

		m_pEXMaintDoc->DoSave();

		// begbert 06-02-2011 1-35942 : ...and if the PO encumbrance has changed, load the other navigator (fund/non-fund).
		if (bPriorbPostEncumber != CMS::GetSI()->ModuleSettings.POSettings.bPostEncumber)
		{
			CGBLForm::SendMessageToMainFrame(WM_NOTIFY_NAVIGATOR_INTERFACE, eSuspendSecurityUpdate);
			CGBLForm::SendMessageToMainFrame(WM_NOTIFY_NAVIGATOR_INTERFACE, eShowHideNavigator);
			CGBLForm::SendMessageToMainFrame(WM_NOTIFY_NAVIGATOR_INTERFACE, eResumeSecurityUpdate);
		}
	}
	else
		OnCancel();
}

//---------------------------------------------------------------------------
// receive messages from maint doc
void CMP_CFV_ModPrefs::Notify(CCMSMessage& objMessage)
{
	switch (objMessage.GetClassID())
	{
	case CCMSMaintMessageID:
	{
		CCMSMaintMsg* pMaintMsg = DYNAMIC_DOWNCAST(CCMSMaintMsg, &objMessage);
		switch (pMaintMsg->GetMsgType())
		{
			// validate before save
		case MaintMsg_OnValidate:
			pMaintMsg->SetAbort(!Validation());
			break;

			// save record
		case MaintMsg_OnSave:
			PrepareToSave();
			break;

			// check record was saved successfully
		case MaintMsg_OnSvrRecordSaved:
			// if data saved successfully set system info globals
			CCMSMaintMsg_SvrRecordSaved* pMsg = DYNAMIC_DOWNCAST(CCMSMaintMsg_SvrRecordSaved, pMaintMsg);
			if (pMsg->GetRC() == rcSuccess)
			{
				// begbert 11-11-2008 1-31382 : This message is also sent to the property pages - but
				//   not in any particular order; it may be sent here first.  If it is, this will call
				//   OnCancel and destroy the property pages mid-handler if they show a dialog or
				//   otherwise free up the message loop, causing catastrophic failure when the deleted
				//   pages try to resume running their handler.  To avoid this, this sends the Notify
				//   to all the pages here as well, and unsubscribes them from further messages if they're
				//   about to be deleted.  This causes the handler to get sent to the pages twice sometimes,
				//   if they get it before this function does, but that's better than catastrophic failure.
				if (m_bCloseFormOnSave)
				{
					CCMSMaintDoc* pDoc = DYNAMIC_DOWNCAST(CCMSMaintDoc, GetDocument());
					for (int nPage = 0; nPage < m_clsPropSheet.GetPageCount(); nPage++)
					{
						CCMSPropertyPageEx* pPage = DYNAMIC_DOWNCAST(CCMSPropertyPageEx, m_clsPropSheet.GetPage(nPage));
						if (pPage)
						{
							pPage->Notify(objMessage);
							if (pDoc) pDoc->Unsubscribe(pPage);
						}
					}
				}

				m_pEXMaintDoc->SetModifiedFlag(FALSE);
				SetSystemInfo();
				UpdateMenus();
				if (m_bCloseFormOnSave)
					OnCancel();
				m_bCloseFormOnSave = false;
			}

			// InTimeTec: 8/7/2013 : HS : Custom Menus/Reports : Publishing Large Files To Server
			// When server fails to publish files with less than 100 MB of size, move the focus to the last row.
			if (pMsg->GetRC() == ERR_GB_INSUFFICIENT_MEMORY && CMS::GetSI()->ApplicationSettings.IsCT())
			{
				CCMSMaintDoc* pDoc = DYNAMIC_DOWNCAST(CCMSMaintDoc, GetDocument());
				CCMSPropertyPageEx* pPage = DYNAMIC_DOWNCAST(CCMSPropertyPageEx, m_clsPropSheet.GetPage(1));
				if (pPage)
				{
					pPage->Notify(objMessage);
					if (pDoc) pDoc->Unsubscribe(pPage);
				}
			}
			// InTimeTec: End
			break;
		};
	}
	};
	__super::Notify(objMessage);
}

//---------------------------------------------------------------------------
// call this when you need to save before opening a dialog (GL AdjustAccountSegments dialog saves without closing down the main form)
void CMP_CFV_ModPrefs::SaveModPrefs(bool bCloseForm)
{
	m_bCloseFormOnSave = bCloseForm;
	m_pEXMaintDoc->DoSave();
}

//---------------------------------------------------------------------------
// add server code needed before xml is sent to server
void CMP_CFV_ModPrefs::PrepareToSave()
{
	m_pEXMaintDoc->SetFormMode(MODE_EDIT);
	m_pEXMaintDoc->SetBaseTable(m_szSystemTable);
	m_pEXMaintDoc->SetBaseModule(m_szModule);
	m_pEXMaintDoc->SetSaveCommand(CMSStrings::XMLTags::UPDATEONLY);
	m_pEXMaintDoc->SetClearOnSave(false);
}

//---------------------------------------------------------------------------
// validate before save
bool CMP_CFV_ModPrefs::Validation()
{
	// re-check if form is opened exclusively
	if (!IsOpenedExclusively())  return false;

	// if multi-batch mode was changed display message, save per user's selection
	if (m_bIsBatchModeChanged)
	{
		if (CGBLForm::CMSMessageBox(this, IDS_MODPREF_BATCHWARNING, IDS_MODPREF_BATCHWARNINGCAPT, MB_YESNO | MB_ICONEXCLAMATION) == IDNO)
		{
			m_pEXMaintDoc->SetModifiedFlag(FALSE);
			OnCancel();
			return false;
		}
	}

	// InTimeTec: 12.12.2012.HS - Custom Reports
	if (CMS::GetSI()->ApplicationSettings.IsCT())
		return m_pgCustomOptions->IsValid();
	// InTimeTec: End
	return true;
}

//---------------------------------------------------------------------------
// set system info globals - batch mode and udf
void CMP_CFV_ModPrefs::SetSystemInfo()
{
	// skip if batch mode hasn't changed
	if (!m_bIsBatchModeChanged) return;

	// unlock the current batch and set multi/single batches in globals
	CMS::GetSI()->CurrentBatch.UnlockBatch();

	// 1-30690 BK 8/15/08 added code to create a single batch record if none exists
	// also removed call to SelectBatch() because that is used to lock the batch and the batch shouldn't be locked in ModPrefs
	// begbert 11-04-2008 1-31223 : Upon changing batch mode, switch the batch code to something legal for the current batch mode.
	if (m_bIsMultiBatch)
	{
		CMS::GetSI()->ApplicationSettings.MultiBatchMode = MBM_Multi;
		if (CMS::GetSI()->CurrentBatch.BatchCode.GetLength() != 5)	// if it's not a 'special' batch, clear it.
			CMS::GetSI()->CurrentBatch.BatchCode = EMPTY_STRING;
	}
	else
	{
		CMS::GetSI()->ApplicationSettings.MultiBatchMode = MBM_Single;
		CMS::GetSI()->ApplicationSettings.CreateSingleBatchRecord();
		if (CMS::GetSI()->CurrentBatch.BatchCode.GetLength() != 5)	// if it's not a 'special' batch, set it to 'single'.
			CMS::GetSI()->CurrentBatch.BatchCode = SINGLE_BATCH;
	}

	// reset status bar with new batch info 1-3532 BK 3/12/03
	CGBLForm::SendMessageToMainFrame(WM_STATUSUPDATE, 0);
}

//----------------------------------------------------------------------------
// update mainfrm display to show batch info and udfs
void CMP_CFV_ModPrefs::UpdateMenus()
{
	// update batch menu and status bar with new batch info
	if (m_bIsBatchModeChanged)
		CGBLForm::SendMessageToMainFrame(WM_STATUSUPDATE, 0);

	// update the options menu with UDFs
	if (m_uiModuleID != IDS_GL_MODULE && m_uiModuleID != IDS_CT_MODULE)
		CGBLForm::SendMessageToMainFrame(WM_UPDATE_MENU_UDFS, 0);

	// begbert 08-30-2010 3.0 Interface : Have the navigator pane update the integration info, in case it changed.
	CGBLForm::SendMessageToMainFrame(WM_NOTIFY_NAVIGATOR_INTERFACE, eIntegrationChanged);

	// InTimeTec: 04.22.2013.HS - Custom Menus
	if (m_uiModuleID == IDS_CT_MODULE)
		CGBLForm::SendMessageToMainFrame(WM_UPDATE_CUSTOM_MENU, 0);
	// InTimeTec: End
}

//---------------------------------------------------------------------------
// sales maint displays description on each property page not on form
bool CMP_CFV_ModPrefs::ShowFormDescription()
{
	return !m_bIsSales;
}

//---------------------------------------------------------------------------
// used with general property page
// set batch mode (from checkbox on general tab) and determine if batch mode has changed
void CMP_CFV_ModPrefs::SetBatchMode(BOOL bValue)
{
	m_bIsMultiBatch = bValue;
	m_bIsBatchModeChanged = (m_bIsMultiBatch == CMS::GetSI()->ApplicationSettings.MultiBatchMode) ? false : true;
}

//---------------------------------------------------------------------------
// set data into multi-batch mode checkbox
int CMP_CFV_ModPrefs::GetMultBatchCheck()
{
	if (CMS::GetSI()->ApplicationSettings.MultiBatchMode > 0)
		return BST_CHECKED;
	return BST_UNCHECKED;
}

//---------------------------------------------------------------------------
CString	CMP_CFV_ModPrefs::GetLastPostingNumber()
{
	CString szPostingNum;
	CModuleSettings* pModuleSettings = CGBLModuleIntegrationHelper::GetCurrentModuleSettingsInstance(m_uiModuleID);
	szPostingNum.Format(_T("%d"), pModuleSettings->GetPostingNumber());
	return szPostingNum;
}

//---------------------------------------------------------------------------

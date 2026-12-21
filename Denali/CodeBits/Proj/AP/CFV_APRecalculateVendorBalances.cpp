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
#include "stdafx.h"
#include ".\cfv_aprecalculatevendorbalances.h"

 // CCFV_APRecalculateVendorBalances

IMPLEMENT_DYNCREATE(CCFV_APRecalculateVendorBalances, CCMSFormView)


// Function name   : CCFV_APRecalculateVendorBalances::CCFV_APRecalculateVendorBalances
// Description     : Constructor
// Return type     :
CCFV_APRecalculateVendorBalances::CCFV_APRecalculateVendorBalances()
	: CCMSFormView(CCFV_APRecalculateVendorBalances::IDD)
	, m_bIsAutofill(true)
	, m_bIsLookup(false)
{
	m_szSubForm = _T("C44075DC-1858-4f9f-9243-CB92EBEB7FE0");
}


// Function name   : CCFV_APRecalculateVendorBalances::~CCFV_APRecalculateVendorBalances
// Description     : Destructor
// Return type     :
CCFV_APRecalculateVendorBalances::~CCFV_APRecalculateVendorBalances()
{
}


// Function name   : CCFV_APRecalculateVendorBalances::DoDataExchange
// Description     : DDX
// Return type     : void
// Argument        : CDataExchange* pDX
void CCFV_APRecalculateVendorBalances::DoDataExchange(CDataExchange* pDX)
{
	__super::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_APF_SEP_TOP, m_lineTop);
	DDX_Control(pDX, IDC_APF_SEPBOTTOM, m_lineBottom);
	DDX_Control(pDX, IDC_APF_ICO_TOP, m_icoTop);
	DDX_Control(pDX, IDC_APF_EDIT_STARTAPCODE_RVB, m_txtAPCodeStart);
	DDX_Control(pDX, IDC_APF_EDIT_ENDAPCODE_RVB, m_txtAPCodeEnd);
	DDX_Control(pDX, IDC_APF_EDIT_STARTVENDOR_RVB, m_txtVendorNumStart);
	DDX_Control(pDX, IDC_APF_EDIT_ENDVENDOR_RVB, m_txtVendorNumEnd);
	DDX_Text(pDX, IDC_APF_EDIT_STARTAPCODE_RVB, m_szAPCodeStart);
	DDX_Text(pDX, IDC_APF_EDIT_ENDAPCODE_RVB, m_szAPCodeEnd);
	DDX_Text(pDX, IDC_APF_EDIT_STARTVENDOR_RVB, m_szVendorNumStart);
	DDX_Text(pDX, IDC_APF_EDIT_ENDVENDOR_RVB, m_szVendorNumEnd);
	DDX_Control(pDX, IDC_APF_LBL_START_RVB, m_lblStart);
	DDX_Control(pDX, IDC_APF_LBL_END_RVB, m_lblEnd);
}

BEGIN_MESSAGE_MAP(CCFV_APRecalculateVendorBalances, CCMSFormView)
	/*ON_EN_SETFOCUS(IDC_APF_EDIT_STARTAPCODE_RVB, OnEnSetfocusApfEditStartvendorRvb)
	ON_EN_SETFOCUS(IDC_APF_EDIT_STARTVENDOR_RVB, OnEnSetfocusApfEditStartapcodeRvb)
	ON_EN_SETFOCUS(IDC_APF_EDIT_ENDAPCODE_RVB, OnEnSetfocusApfEditEndvendorRvb)
	ON_EN_SETFOCUS(IDC_APF_EDIT_ENDVENDOR_RVB, OnEnSetfocusApfEditEndapcodeRvb)
	ON_EN_KILLFOCUS(IDC_APF_EDIT_STARTVENDOR_RVB, OnEnKillfocusApfEditStartvendorRvb)
	ON_EN_KILLFOCUS(IDC_APF_EDIT_ENDVENDOR_RVB, OnEnKillfocusApfEditEndvendorRvb)
	ON_EN_KILLFOCUS(IDC_APF_EDIT_STARTAPCODE_RVB, OnEnKillfocusApfEditStartapcodeRvb)
	ON_EN_KILLFOCUS(IDC_APF_EDIT_ENDAPCODE_RVB, OnEnKillfocusApfEditEndapcodeRvb)*/
END_MESSAGE_MAP()


// CCFV_APRecalculateVendorBalances diagnostics

#ifdef _DEBUG
void CCFV_APRecalculateVendorBalances::AssertValid() const
{
	__super::AssertValid();
}

void CCFV_APRecalculateVendorBalances::Dump(CDumpContext& dc) const
{
	__super::Dump(dc);
}
#endif //_DEBUG


// CCFV_APRecalculateVendorBalances message handlers


// Function name   : CCFV_APRecalculateVendorBalances::OnInitialUpdate
// Description     : Initialize form.
// Return type     : void
void CCFV_APRecalculateVendorBalances::OnInitialUpdate()
{
	__super::OnInitialUpdate();
	// Send resource IDs for command buttons text.
	m_clsActionButtons.SetButtonTextID(IDS_OK, IDS_CANCEL, IDS_HELP);
	// Bind action buttons to the dialog.
	m_clsActionButtons.BindControl(GetDlgItem(IDC_APF_HOLDBUTTONS_RVB), false);
	//
	LoadResources();
	//
	InitAutoFillControls();
	//
	FillControlMap();
	//
	m_txtAPCodeStart.SetFocus();
}


// Function name   : CCFV_APRecalculateVendorBalances::LoadResources
// Description     : Load form resources.
// Return type     : void
void CCFV_APRecalculateVendorBalances::LoadResources()
{
	// Get module string.
	CString szModule = si->ApplicationSettings.ModuleStringID;

	// Set computer icon.
	m_icoTop.SetIcon(si->Drawing.Icons.Recalculate());
	// Set AP form title
	CGBLForm::SetFormTitle(this, szModule + _T(" ") + CGBLResources::GetResourceString(IDS_CTRL_RECALCULATE_MASTER_FILE));
	// AP heading label
	SetDlgItemText(IDC_APF_TOPHEADER, CGBLResources::GetResourceString(IDS_TOPHEADER_AP_RECALCULATE_MASTER));
	// Set "Start" label
	SetDlgItemText(IDC_APF_LBL_START_RVB, CGBLResources::GetResourceString(IDS_START));
	// Set "End" label
	SetDlgItemText(IDC_APF_LBL_END_RVB, CGBLResources::GetResourceString(IDS_END));
	// Set "Vendor" start label
	SetDlgItemText(IDC_APF_LBL_APCODE_RVB, CGBLResources::GetResourceString(IDS_APCODE));
	// Set "to" label
	//SetDlgItemText(IDC_APF_GBL_LBL_TO,CGBLResources::GetResourceString(IDS_TO));
	// Set "Code" start label
	SetDlgItemText(IDC_APF_LBL_VENDOR_RVB, CGBLResources::GetResourceString(IDS_VENDOR));
	// Set "to" label
	//SetDlgItemText(IDC_APF_GBL_LBL_TO2,CGBLResources::GetResourceString(IDS_TO));
}


// Function name   : CCFV_APRecalculateVendorBalances::FillControlMap
// Description     : Fill the XML control map.
// Return type     : void
void CCFV_APRecalculateVendorBalances::FillControlMap()
{
	CString szTable1Column(_T("strVendor"));
	CString szTable2Column(_T("strAPCode"));

	m_clsXML.MySetElement(_T("0"), szTable1Column, &m_txtVendorNumStart, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("1"), szTable1Column, &m_txtVendorNumEnd, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("2"), szTable2Column, &m_txtAPCodeStart, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("3"), szTable2Column, &m_txtAPCodeEnd, NULL, STRINGTYPE);
}


// Function name   : CCFV_APRecalculateVendorBalances::InitAutoFillControls
// Description     : Initialize the auto-fill controls.
// Return type     : void
void CCFV_APRecalculateVendorBalances::InitAutoFillControls()
{
	CString	szModuleID(si->ApplicationSettings.ModuleStringID);
	CString szTable1(_T("AP_VENDORMASTER"));
	CString szTable1Column(_T("strVendor"));
	CString szTable2(_T("AP_CODE"));
	CString szTable2Column(_T("strAPCode"));

	// Set labels to underline
	m_txtAPCodeStart.SetWndLabel(GetDlgItem(IDC_APF_LBL_APCODE_RVB));
	m_txtVendorNumStart.SetWndLabel(GetDlgItem(IDC_APF_LBL_VENDOR_RVB));
	m_txtAPCodeEnd.SetWndLabel(GetDlgItem(IDC_APF_LBL_APCODE_RVB));
	m_txtVendorNumEnd.SetWndLabel(GetDlgItem(IDC_APF_LBL_VENDOR_RVB));
	// Set database lookup command
	m_txtVendorNumStart.SetDataLookupID(LKP_AP_VENDOR);
	m_txtVendorNumEnd.SetDataLookupID(LKP_AP_VENDOR);
	// Set AP Code lookup
	m_txtAPCodeStart.SetDataLookupID(LKP_AP_CODE);
	m_txtAPCodeEnd.SetDataLookupID(LKP_AP_CODE);
	// Set database table name
	m_txtAPCodeStart.SetDataModuleID(IDS_AP_MODULE);
	m_txtAPCodeEnd.SetDataModuleID(IDS_AP_MODULE);
	m_txtVendorNumStart.SetDataModuleID(IDS_AP_MODULE);
	m_txtVendorNumEnd.SetDataModuleID(IDS_AP_MODULE);
	//
	m_txtAPCodeStart.SetDataModuleName(szModuleID.GetBuffer());
	m_txtAPCodeEnd.SetDataModuleName(szModuleID.GetBuffer());
	m_txtVendorNumStart.SetDataModuleName(szModuleID.GetBuffer());
	m_txtVendorNumEnd.SetDataModuleName(szModuleID.GetBuffer());

	// Set command object name
	m_txtVendorNumStart.SetDataFormName(szTable1.GetBuffer());
	m_txtVendorNumEnd.SetDataFormName(szTable1.GetBuffer());
	m_txtAPCodeStart.SetDataFormName(szTable2.GetBuffer());
	m_txtAPCodeEnd.SetDataFormName(szTable2.GetBuffer());

	m_txtVendorNumStart.SetDataFieldName(szTable1Column.GetBuffer());
	m_txtVendorNumEnd.SetDataFieldName(szTable1Column.GetBuffer());
	m_txtAPCodeStart.SetDataFieldName(szTable2Column.GetBuffer());
	m_txtAPCodeEnd.SetDataFieldName(szTable2Column.GetBuffer());

	m_txtVendorNumStart.SetDataAutoFillName(szTable1.GetBuffer());
	m_txtVendorNumEnd.SetDataAutoFillName(szTable1.GetBuffer());
	m_txtAPCodeStart.SetDataAutoFillName(szTable2.GetBuffer());
	m_txtAPCodeEnd.SetDataAutoFillName(szTable2.GetBuffer());


	m_txtVendorNumStart.SetDataXMLControlID(_T("0"));
	m_txtVendorNumEnd.SetDataXMLControlID(_T("1"));
	m_txtAPCodeStart.SetDataXMLControlID(_T("2"));
	m_txtAPCodeEnd.SetDataXMLControlID(_T("3"));

	m_txtAPCodeStart.SetDataDefaultString(CGBLResources::GetResourceString(IDS_START));
	m_txtAPCodeEnd.SetDataDefaultString(CGBLResources::GetResourceString(IDS_END));
	m_txtVendorNumStart.SetDataDefaultString(CGBLResources::GetResourceString(IDS_START));
	m_txtVendorNumEnd.SetDataDefaultString(CGBLResources::GetResourceString(IDS_END));

	m_txtAPCodeStart.SetFlagAutoFill(&m_bIsAutofill);
	m_txtAPCodeStart.SetFlagLookup(&m_bIsLookup);
	m_txtAPCodeStart.SetDataPtrXML(&m_clsXML);
	m_txtAPCodeStart.SetDataPtrXMLParams(&m_clsXMLParams);
	m_txtAPCodeStart.SetDataPtrLookup(&m_pLookup);

	m_txtAPCodeEnd.SetFlagAutoFill(&m_bIsAutofill);
	m_txtAPCodeEnd.SetFlagLookup(&m_bIsLookup);
	m_txtAPCodeEnd.SetDataPtrXML(&m_clsXML);
	m_txtAPCodeEnd.SetDataPtrXMLParams(&m_clsXMLParams);
	m_txtAPCodeEnd.SetDataPtrLookup(&m_pLookup);

	m_txtVendorNumStart.SetFlagAutoFill(&m_bIsAutofill);
	m_txtVendorNumStart.SetFlagLookup(&m_bIsLookup);
	m_txtVendorNumStart.SetDataPtrXML(&m_clsXML);
	m_txtVendorNumStart.SetDataPtrXMLParams(&m_clsXMLParams);
	m_txtVendorNumStart.SetDataPtrLookup(&m_pLookup);

	m_txtVendorNumEnd.SetFlagAutoFill(&m_bIsAutofill);
	m_txtVendorNumEnd.SetFlagLookup(&m_bIsLookup);
	m_txtVendorNumEnd.SetDataPtrXML(&m_clsXML);
	m_txtVendorNumEnd.SetDataPtrXMLParams(&m_clsXMLParams);
	m_txtVendorNumEnd.SetDataPtrLookup(&m_pLookup);

	m_txtAPCodeStart.SetAsStartCtrl();
	m_txtAPCodeStart.SetEndCtrlPtr(&m_txtAPCodeEnd);

	m_txtVendorNumStart.SetAsStartCtrl();
	m_txtVendorNumStart.SetEndCtrlPtr(&m_txtVendorNumEnd);

	m_txtAPCodeStart.m_bAddOnFly = false;
	m_txtAPCodeStart.m_bViewForm = false;

	m_txtAPCodeEnd.m_bAddOnFly = false;
	m_txtAPCodeEnd.m_bViewForm = false;

	m_txtVendorNumStart.m_bAddOnFly = false;
	m_txtVendorNumStart.m_bViewForm = false;

	m_txtVendorNumEnd.m_bAddOnFly = false;
	m_txtVendorNumEnd.m_bViewForm = false;

	m_txtAPCodeStart.SetDataFetchRecord(false);
	m_txtAPCodeEnd.SetDataFetchRecord(false);
	m_txtVendorNumStart.SetDataFetchRecord(false);
	m_txtVendorNumEnd.SetDataFetchRecord(false);

	/*m_txtAPCodeStart.SetFlagAllowDirty() =
		m_txtAPCodeEnd.SetFlagAllowDirty() =
		m_txtVendorNumStart.SetFlagAllowDirty() = m_txtVendorNumEnd.SetFlagAllowDirty(false);*/
}


// Function name   : CCFV_APRecalculateVendorBalances::OnNotify
// Description     : Handle form messages.
// Return type     : BOOL
// Argument        : WPARAM wParam
// Argument        : LPARAM lParam
// Argument        : LRESULT* pResult
BOOL CCFV_APRecalculateVendorBalances::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	try
	{

		NMHDR* pMessage = (NMHDR*)lParam;

		switch (pMessage->code)
		{
		case WM_BTN_OK:
		{
			// user message.
			__int32 n32Return = 0;
			//
			n32Return = CGBLForm::CMSMessageBox(this, IDS_AP_RECALC_MASTER_MSG
				, IDS_CTRL_RECALCULATE_MASTER_FILE, MB_YESNO | MB_ICONQUESTION);
			//
			if (n32Return == IDYES)
			{
				// Send command to server.
				SendXML();
			}
			else
			{
				// close
				GetParent()->PostMessage(WM_CLOSE, 0, 0);
			}
		}
		break;
		case WM_BTN_CANCEL:
		{
			// close
			GetParent()->PostMessage(WM_CLOSE, 0, 0);
		}
		break;
		}
	}
	catch (_com_error& e)
	{
		CGBLForm::HandleError(e);
	}

	return __super::OnNotify(wParam, lParam, pResult);

}


// Function name   : CCFV_APRecalculateVendorBalances::Validate
// Description     : Validate ranges.
// Return type     : bool
bool CCFV_APRecalculateVendorBalances::Validate()
{
	// Checks to make sure the starting account entered is less than the ending account.
	if (!CGBLForm::ValidateRange(this, m_szAPCodeStart, m_szAPCodeEnd))
	{
		m_txtAPCodeEnd.SetFocus();
		return false;
	}

	// Checks to make sure the starting account entered is less than the ending account.
	//
	if (!CGBLForm::ValidateRange(this, m_szVendorNumStart, m_szVendorNumEnd))
	{
		m_txtVendorNumEnd.SetFocus();
		return false;
	}

	return true;
}


// Function name   : CCFV_APRecalculateVendorBalances::SendXML
// Description     : Send XML commands to the server.
// Return type     : void
void CCFV_APRecalculateVendorBalances::SendXML()
{
	UpdateData();

	if (Validate() == true)
	{
		// Create params.
		CXMLParams clsRoot;
		CXMLParams clsXMLTable(true);

		// Set root.
		clsXMLTable.SetRoot(_T("TABLE"));

		// Set connection info.
		clsRoot.AppendXMLConnection(&clsRoot, clsRoot.CN_COMPANY);  // begbert 02-17-2006 VS8: warning C4482

		// Make command XML
		CXMLParams clsXMLCommand;
		clsXMLCommand.MakeXMLCommand(&clsXMLCommand, _T("SPECIALPROCESS"), si->ApplicationSettings.ModuleStringID, _T("RECALCVENDORBALANCES"));

		if (IsStart(m_szVendorNumStart)) m_szVendorNumStart = _T("");
		// Set start range 2
		clsXMLTable.MakeParam(_T("strStartVendor"), m_szVendorNumStart);
		// Set end range 2
		if (IsEnd(m_szVendorNumEnd)) m_szVendorNumEnd = _T("");
		clsXMLTable.MakeParam(_T("strEndVendor"), m_szVendorNumEnd);
		// Set start range 1
		if (IsStart(m_szAPCodeStart)) m_szAPCodeStart = _T("");
		clsXMLTable.MakeParam(_T("strStartAPCode"), m_szAPCodeStart);
		// Set end range 2
		if (IsEnd(m_szAPCodeEnd)) m_szAPCodeEnd = _T("");
		clsXMLTable.MakeParam(_T("strEndAPCode"), m_szAPCodeEnd);

		// append table data  to Root.
		clsRoot.AppendXMLParam(&clsXMLTable);

		// send XML
		CXML clsXml;
		CString szResultXML;
		clsXml.m_szXMLCommand = clsXMLCommand.GetXML();
		clsXml.m_szXMLData = clsRoot.GetXML();

		// Send XML to the server, get back result.

		//Peter Ringering - 09/01/2004 - 1-13542
		stuErrorReturn stErrorReturn;
		szResultXML = clsXml.SendXML(&stErrorReturn).copy();
		if (stErrorReturn.uiErrorID)
		{
			CGBLForm::CMSMessageBox(this
				, IDS_MSG_RECALCULATION_FAILED
				, IDS_MSG_CAP_OPERATION_FAILED
				, MB_OK | MB_ICONEXCLAMATION
				, CGBLForm::ToString(clsXml.GetErrorReturnID()));
		}
		else
		{
			CXMLParams objParams(TRUE);
			objParams.SetXML(szResultXML);
			CXMLParams objRoot = objParams.GetXMLParams(_T("ROOT"));
			if (objRoot.ParamExists(_T("NORECORDS")))
			{
				CGBLForm::CMSMessageBox(this, IDS_MSG_AR_RECALC_NODIFF, IDS_CTRL_RECALCULATE_MASTER_FILE, MB_OK | MB_ICONINFORMATION);
				GetParent()->PostMessage(WM_CLOSE, 0, 0);
			}
			else if (objRoot.ParamExists(_T("RECORDSAFFECTED")))
			{
				CGBLForm::CMSMessageBox(this, IDS_MSG_RECALCULATION_COMPLETE, IDS_CTRL_RECALCULATE_MASTER_FILE, MB_OK | MB_ICONINFORMATION);
				GetParent()->PostMessage(WM_CLOSE, 0, 0);
			}
		}
		// Success message, no changes required
		//if (szResultXML.Find(_T("<NORECORDS/>") ) != -1)
		//{
		//	CGBLForm::CMSMessageBox(this, IDS_MSG_AR_RECALC_NODIFF, IDS_CTRL_RECALCULATE_MASTER_FILE, MB_OK | MB_ICONINFORMATION );
		//	GetParent()->PostMessage(WM_CLOSE, 0, 0);
		//}
		//// Success message, recalculation required
		//else if (szResultXML.Find(_T("<RECORDSAFFECTED>") ) != -1)
		//{
		//	CGBLForm::CMSMessageBox(this, IDS_MSG_RECALCULATION_COMPLETE, IDS_CTRL_RECALCULATE_MASTER_FILE, MB_OK | MB_ICONINFORMATION );
		//	GetParent()->PostMessage(WM_CLOSE, 0, 0);
		//}
		//else
		//{
		//	CGBLForm::CMSMessageBox(this
		//		, IDS_MSG_RECALCULATION_FAILED
		//		, IDS_MSG_CAP_OPERATION_FAILED
		//		, MB_OK | MB_ICONEXCLAMATION
		//		, CGBLForm::ToString(si->ErrorReturn.uiErrorID) );
		//}
	}
}

// Function name   : CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditStartvendorRvb
// Description     : not used.
// Return type     : void
//void CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditStartvendorRvb()
//{
//	m_lblStart.SetFont(&si->Drawing.Fonts.NormalUnderline);
//	m_txtAPCodeStart.SetSel(0, -1);
//}

// Function name   : CCFV_APRecalculateVendorBalances::OnEnSetfocusApfStartapcodeRvb
// Description     : not used.
// Return type     : void
//void CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditStartapcodeRvb()
//{
//	m_lblStart.SetFont(&si->Drawing.Fonts.NormalUnderline);
//	m_txtVendorNumStart.SetSel(0, -1);
//}

// Function name   : CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditEndvendorRvb
// Description     : not used.
// Return type     : void
//void CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditEndvendorRvb()
//{
//	m_lblEnd.SetFont(&si->Drawing.Fonts.NormalUnderline);
//	m_txtAPCodeEnd.SetSel(0, -1);
//}

// Function name   : CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditEndapcodeRvb
// Description     : not used.
// Return type     : void
//void CCFV_APRecalculateVendorBalances::OnEnSetfocusApfEditEndapcodeRvb()
//{
//	m_lblEnd.SetFont(&si->Drawing.Fonts.NormalUnderline);
//	m_txtVendorNumEnd.SetSel(0, -1);
//}


// Function name   : CCFV_APRecalculateVendorBalances::PostNcDestroy
// Description     : Send message to mainframe to let it know that the form is closed.
// Return type     : void
void CCFV_APRecalculateVendorBalances::PostNcDestroy()
{
	// Send message to mainframe to let it know that the form is closed
	CWnd* pWnd = AfxGetMainWnd();
	ASSERT_VALID(pWnd);
	ASSERT_KINDOF(CFrameWnd, pWnd);
	CFrameWnd* pMainFrame = static_cast<CFrameWnd*>(pWnd);
	NMHDR message;

	message.code = AP_RECALC_VENDOR;

	message.hwndFrom = pMainFrame->GetSafeHwnd();

	pMainFrame->SendMessage(WM_NOTIFY, 0, (LPARAM)&message);

	__super::PostNcDestroy();
}

//void CCFV_APRecalculateVendorBalances::OnEnKillfocusApfEditStartvendorRvb()
//{
//	m_lblStart.SetFont(&si->Drawing.Fonts.Normal);
//}
//
//void CCFV_APRecalculateVendorBalances::OnEnKillfocusApfEditEndvendorRvb()
//{
//	m_lblEnd.SetFont(&si->Drawing.Fonts.Normal);
//}
//
//void CCFV_APRecalculateVendorBalances::OnEnKillfocusApfEditStartapcodeRvb()
//{
//	m_lblStart.SetFont(&si->Drawing.Fonts.Normal);
//}
//
//void CCFV_APRecalculateVendorBalances::OnEnKillfocusApfEditEndapcodeRvb()
//{
//	m_lblEnd.SetFont(&si->Drawing.Fonts.Normal);
//}

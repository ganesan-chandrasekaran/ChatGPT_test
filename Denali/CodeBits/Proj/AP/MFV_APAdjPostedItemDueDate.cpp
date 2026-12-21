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
#include "..\cmsdll\CMSMessageTypes.h"
#include ".\mfv_apadjposteditemduedate.h"
#include "APLineTypeFactory.h"
#include "APEnterBillsMessages.h"
#include "APEnterBillsTotalSharer.h"

 // CMFV_APAdjPostedItemDueDate

IMPLEMENT_DYNCREATE(CMFV_APAdjPostedItemDueDate, CMaintFormView)

//------------------------------------------------------------------------------
CMFV_APAdjPostedItemDueDate::CMFV_APAdjPostedItemDueDate()
	: CMaintFormView(CMFV_APAdjPostedItemDueDate::IDD)
	, m_szVendorNumber(_T(""))
	, m_szInvoice(_T(""))
	, m_szPoDesc(_T(""))
	, m_arInvoiceExtraFields()
	, m_bGLIntegration(CGBLModuleIntegrationHelper::IsGLIntegrated())
	, m_bINIntegration(CGBLModuleIntegrationHelper::IsINIntegrated())
	, m_clsSheet(_T(""))
	, m_clsAddModeVendorXML()
	, m_clsViewModeVendorXML()
	, m_objVendorXMLParams()
	, m_objInvoiceXMLParams()
	, m_szByteTranType(_T(""))
	, m_szTranDate(_T(""))
	, m_szDueDate(_T(""))
	, m_szDiscountDate(_T(""))
	, m_szDiscountAmt(_T(""))
	, m_szLocation(si->CompanySettings.DefaultLocation)
	, m_bolKeyValuesChanged(FALSE)
{
	m_szSubForm = _T("7461F15A-5284-44ed-8284-549CB5513F47");

	// begbert 03-29-2010 1-34191 : Get a grip on the grid's business logic
	//   and prevent it from hiding the 1099 column.
	((CAPEnterBillsBusinessLogic*)m_clsSheet.GetDetailPage().GetSubscriber())->SetAlwaysShow1099(true);
}

//------------------------------------------------------------------------------
CMFV_APAdjPostedItemDueDate::~CMFV_APAdjPostedItemDueDate()
{
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::DoDataExchange(CDataExchange* pDX)
{
	__super::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_APF_ICO_TOP, m_icoTop);
	DDX_Control(pDX, IDC_APF_SEP_TOP, m_sepTop);
	DDX_Control(pDX, IDC_APF_STATIC_VENDORNAME_APIDD, m_staticVendorName);
	DDX_Control(pDX, IDC_APF_EDIT_VENDORNUM_APIDD, m_txtVendorNumber);
	DDX_Control(pDX, IDC_APF_EDIT_INVOICE_APIDD, m_txtInvoice);
	DDX_Control(pDX, IDC_APF_EDIT_PO_DESC_APIDD, m_txtPODesc);
	DDX_Control(pDX, IDC_APF_STATIC_VENDORBALANCE_APIDD, m_staticVendorBalance);
	DDX_Control(pDX, IDC_APF_STATIC_DISC_AMOUNT_APIDD, m_staticDiscAmount);
	DDX_Control(pDX, IDC_APF_DTE_INVDATE_APIDD, m_dteInvoiceDate);
	DDX_Control(pDX, IDC_APF_DTE_GLDATE_APIDD, m_dteGLDate);
	DDX_Control(pDX, IDC_APF_DTE_DUEDATE_APIDD, m_dteDueDate);
	DDX_Control(pDX, IDC_APF_DTE_DISCDATE_APIDD, m_dteDiscDate);
	DDX_Control(pDX, IDC_APF_BTN_UPDATE_APIDD, m_btnUpdateRecord);
	DDX_Control(pDX, IDC_APF_STATIC_BYTE_TRAN_TYPE, m_txtByteTranType);
	DDX_Control(pDX, IDC_APF_STATIC_DTE_TRAN_DATE, m_dteTranDate);
	DDX_Control(pDX, IDC_APF_STATIC_TXT_LOCATION, m_txtLocation);

	DDX_Text(pDX, IDC_APF_EDIT_VENDORNUM_APIDD, m_szVendorNumber);
	DDX_Text(pDX, IDC_APF_EDIT_INVOICE_APIDD, m_szInvoice);
	DDX_Text(pDX, IDC_APF_EDIT_PO_DESC_APIDD, m_szPoDesc);
	DDX_Text(pDX, IDC_APF_STATIC_BYTE_TRAN_TYPE, m_szByteTranType);
	DDX_CMSDate(pDX, IDC_APF_STATIC_DTE_TRAN_DATE, m_szTranDate);
	DDX_CMSDate(pDX, IDC_APF_DTE_DUEDATE_APIDD, m_szDueDate);
	DDX_CMSDate(pDX, IDC_APF_DTE_DISCDATE_APIDD, m_szDiscountDate);
	DDX_Text(pDX, IDC_APF_STATIC_DISC_AMOUNT_APIDD, m_szDiscountAmt);
	DDX_Text(pDX, IDC_APF_STATIC_TXT_LOCATION, m_szLocation);
}

BEGIN_MESSAGE_MAP(CMFV_APAdjPostedItemDueDate, CMaintFormView)
	ON_EN_SETFOCUS(IDC_APF_EDIT_INVOICE_APIDD, &CMFV_APAdjPostedItemDueDate::OnSetFocusInvoice)
	ON_CMSAUTOFILLEDIT_VALIDATE(IDC_APF_EDIT_VENDORNUM_APIDD, &CMFV_APAdjPostedItemDueDate::BeforeVendorFetch)
	ON_CMSAUTOFILLEDIT_FETCH_SUCCESS(IDC_APF_EDIT_VENDORNUM_APIDD, &CMFV_APAdjPostedItemDueDate::OnVendorFetchSuccess)
	ON_CMSAUTOFILLEDIT_FETCH_FAIL(IDC_APF_EDIT_VENDORNUM_APIDD, &CMFV_APAdjPostedItemDueDate::OnVendorFetchFail)
	ON_WM_SETFOCUS()
	ON_EN_CHANGE(IDC_APF_EDIT_INVOICE_APIDD, &CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditInvoiceApidd)
	ON_EN_CHANGE(IDC_APF_EDIT_VENDORNUM_APIDD, &CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditVendornumApidd)
	ON_WM_CLOSE()
	ON_BN_CLICKED(IDC_APF_BTN_UPDATE_APIDD, &CMFV_APAdjPostedItemDueDate::OnBnClickedApfBtnUpdateApidd)
	ON_EN_CHANGE(IDC_APF_EDIT_PO_DESC_APIDD, &CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditPoDescApidd)
END_MESSAGE_MAP()
// CMFV_APAdjPostedItemDueDate diagnostics

#ifdef _DEBUG
//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::AssertValid() const
{
	__super::AssertValid();
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::Dump(CDumpContext& dc) const
{
	__super::Dump(dc);
}
#endif //_DEBUG

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnInitialUpdate()
{
	__super::OnInitialUpdate();

	LoadResources();
	SetButtonControls();
	CreatePropertySheet();
	FillControlMap();

	//1-13926 BK 9/28/04 limit characters that may be typed in edit controls
	m_txtVendorNumber.SetLimitText(50);
	m_txtInvoice.SetLimitText(50);
	m_txtPODesc.SetLimitText(50);

	//Defect ID UT-2285, PGP(06/29/2004)
	InitAutoFillControls();

	//make this form subscribe to messages from the sheet. this will allow the sheet to send messages up to this form so we can query for data on
	//this form. (this form will get the message and will fill the message with the requested data. the sheet will return the message to the requester).
	m_clsSheet.GetPublisher()->Subscribe(this);
	Subscribe(m_clsSheet.GetSubscriber());

	CGBLForm::ResizeToFit(this);

	ChangeMode(MODE_ADD);
}

//------------------------------------------------------------------------------
BOOL CMFV_APAdjPostedItemDueDate::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	NMHDR * const pMessage = (NMHDR*)lParam;

	switch (pMessage->code)
	{
	case WM_BTN_FIND:
	{
		CString szText(_T(""));
		m_txtVendorNumber.GetWindowText(szText);
		CXMLParams clsSearchFor(true);
		clsSearchFor.SetRoot(_T("SEARCHFOR"));				// when the lookup comes up it should cursor to the row starting with the typed in text
		clsSearchFor.MakeParam(_T("strVendor"), szText);
		m_clsXMLParams.AppendXMLParam(&clsSearchFor);	// used the clsParms passed in during binding
	}
	break;
	case WM_BTN_SAVE:
		SetArrayValues(RECORD_UPDATE);
		break;
	case WM_DIRTY:
		SetDirty(TRUE);
		break;
	case WM_SAVE_DONE:
		ClearGrid();
		break;
	case WM_SET_ARRAY:
		SetArrayValues(0);
		break;
	}

	return __super::OnNotify(wParam, lParam, pResult);
}

// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
void CMFV_APAdjPostedItemDueDate::OnTotalsChanged()
{
	m_staticDiscAmount.SetWindowText(CAPEnterBillsTotalSharer::TotalDiscount());
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::LoadResources()
{
	m_icoTop.SetIcon(si->Drawing.Icons.APAdjustPosted());
	CGBLForm::SetFormTitle(this, CGBLResources::GetResourceString(IDS_ADJUST_POSETD_ITEM_DUEDATE_CAPTION));
	SetDlgItemText(IDC_APF_TOPHEADER, CGBLResources::GetResourceString(IDS_ADJUST_POSTED_ITEM_DUEDATE_HEADER));

	SetDlgItemText(IDC_APF_LBL_VENDORNAME_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORNAME));
	SetDlgItemText(IDC_LBL_VENDORNUM_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORNO));
	SetDlgItemText(IDC_LBL_INVOICE_APIDD, CGBLResources::GetResourceString(IDS_INVOICE_HASH_HOTKEY));
	SetDlgItemText(IDC_APF_LBL_PODESC_APIDD, CGBLResources::GetResourceString(IDS_PODESC_HASH));
	SetDlgItemText(IDC_APF_LBL_DISC_AMOUNT_APIDD, CGBLResources::GetResourceString(IDS_AP_DISCAMT));
	SetDlgItemText(IDC_LBL_VENDORBALANCE_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORBAL));
	SetDlgItemText(IDC_LBL_INVDATE_APIDD, CGBLResources::GetResourceString(IDS_AP_INVDATE));
	SetDlgItemText(IDC_LBL_GLDATE_APIDD, CGBLResources::GetResourceString(IDS_AP_GLDATE));
	SetDlgItemText(IDC_LBL_DUEDATE, CGBLResources::GetResourceString(IDS_AP_DUEDATE));
	SetDlgItemText(IDC_LBL_DISCDATE, CGBLResources::GetResourceString(IDS_AP_DISCDATE));

	m_btnUpdateRecord.SetWindowText(CGBLResources::GetResourceString(IDS_UPDATE_RECORD));
	m_staticDiscAmount.SetWindowText(CGBLForm::ValueToCurrency(0));

	SetDlgItemText(IDC_APF_LBL_VENDORNAME_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORNAME));
	SetDlgItemText(IDC_LBL_VENDORNUM_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORNO));
	SetDlgItemText(IDC_LBL_INVOICE_APIDD, CGBLResources::GetResourceString(IDS_INVOICE_HASH_HOTKEY));
	SetDlgItemText(IDC_APF_LBL_PODESC_APIDD, CGBLResources::GetResourceString(IDS_PODESC_HASH));
	SetDlgItemText(IDC_APF_LBL_DISC_AMOUNT_APIDD, CGBLResources::GetResourceString(IDS_AP_DISCAMT));
	SetDlgItemText(IDC_LBL_VENDORBALANCE_APIDD, CGBLResources::GetResourceString(IDS_AP_VENDORBAL));
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::InitAutoFillControls()
{
	m_bIsAutofill = true;
	//UT-2285, PGP(06/29/2004) - Setup autofill properties for vendor number.
	m_txtVendorNumber.m_bCodeLookUp = true;
	m_txtVendorNumber.SetDataModuleID(IDS_AP_MODULE);
	m_txtVendorNumber.SetDataFieldName(_T("strVendor"));
	m_txtVendorNumber.SetDataFormName(_T("AP_VendorMaster"));
	m_txtVendorNumber.SetDataAutoFillName(_T("AP_VENDORMASTER"));
	m_txtVendorNumber.SetFlagAutoFill(&m_bIsAutofill);
	m_txtVendorNumber.SetDataModuleName(_T("AP"));
	m_txtVendorNumber.SetDataLookupID(LKP_AP_VENDOR);
	// 1-13922 BK 10/5/04 fill Vendor Name and Balance from lookup
	//m_txtVendorNumber.SetDataFetchRecord(true) ;
	m_txtVendorNumber.AddCtrlToMap(_T("strVendorName"), &m_staticVendorName);
	m_txtVendorNumber.AddCtrlToMap(_T("curAmountDue"), &m_staticVendorBalance);


	m_txtVendorNumber.SetWndLabel(GetDlgItem(IDC_LBL_VENDORNUM_APIDD));
	m_txtVendorNumber.SetDataPtrXML(&m_clsXML);
	m_txtVendorNumber.SetDataPtrXMLParams(&m_objVendorXMLParams);
	m_txtVendorNumber.SetDataPtrLookup(&m_pLookup);
	// 1-13815 BK 9/28/04 disable Add/View buttons on lookup
	m_txtVendorNumber.SetAddonFlyFromLookup(false);
	m_txtVendorNumber.SetViewFromLookup(false);

	//Setup autofill properties for invoice number.
	m_txtInvoice.m_bCodeLookUp = true;
	m_txtInvoice.SetDataModuleID(IDS_AP_MODULE);
	m_txtInvoice.SetDataFieldName(_T("strReference"));
	m_txtInvoice.SetDataFormName(_T("AP_OpenItem"));
	m_txtInvoice.SetDataAutoFillName(_T("AP_OPENITEM.STRREFERENCE.STRREFERENCE"));
	m_txtInvoice.SetFlagAutoFill(&m_bIsAutofill);
	m_txtInvoice.SetDataModuleName(_T("AP"));
	m_txtInvoice.SetDataLookupID(LKP_AP_OPEN_ITEM);
	m_txtInvoice.SetFilterID(_T("OPEN_ITEM_INVOICE_ADJ_POSTED"));
	m_txtInvoice.SetDataFetchRecord(true);

	m_txtInvoice.SetWndLabel(GetDlgItem(IDC_LBL_INVOICE_APIDD));
	m_txtInvoice.SetDataPtrXML(&m_clsXML);
	m_txtInvoice.SetDataPtrXMLParams(&m_objInvoiceXMLParams);
	m_txtInvoice.SetDataPtrLookup(&m_pLookup);
	m_txtInvoice.SetDataExtraFields(&m_arInvoiceExtraFields);
	m_txtInvoice.AddCtrlToMap(_T("strLocation"), &m_txtLocation);
	m_txtInvoice.AddCtrlToMap(_T("strVendor"), &m_txtVendorNumber);
	//m_txtInvoice.AddCtrlToMap(_T("dteTranDate"), &m_dteTranDate);
	m_txtInvoice.AddCtrlToMap(_T("bytTranType"), &m_txtByteTranType);
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::FillControlMap()
{
	m_clsXML.MySetElement(_T("0"), _T("strVendor"), &m_txtVendorNumber, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strReference"), &m_txtInvoice, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strPONumber"), &m_txtPODesc, NULL, STRINGTYPE);

	m_clsXML.MySetElement(_T("0"), _T("dteDiscountDueDate"), &m_dteDiscDate, NULL, CMSDATETYPE);
	m_clsXML.MySetElement(_T("0"), _T("dteDueDate"), &m_dteDueDate, NULL, CMSDATETYPE);
	m_clsXML.MySetElement(_T("0"), _T("dteGLDate"), &m_dteGLDate, NULL, CMSDATETYPE);
	m_clsXML.MySetElement(_T("0"), _T("dteTranDate"), &m_dteInvoiceDate, NULL, CMSDATETYPE);
	m_clsXML.MySetElement(_T("0"), _T("bytTranType"), &m_txtByteTranType, NULL, STATICTYPE);
	m_clsXML.MySetElement(_T("0"), _T("dteTranDate"), &m_dteTranDate, NULL, CMSDATETYPE);

	// grid
	m_clsXML.MySetElement(_T("0"), _T("DETAIL"), &m_clsSheet.GetDetailGrid(), READWRITE, GRIDTYPE);

	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strVendor"), &m_txtVendorNumber, NULL, STRINGTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strVendorName"), &m_staticVendorName, NULL, STATICTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("curAmountDue"), &m_staticVendorBalance, NULL, STATIC_CURRENCYTYPE);

	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("strVendor"), &m_txtVendorNumber, NULL, STRINGTYPE);
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("strVendorName"), &m_staticVendorName, NULL, STATICTYPE);
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("curAmountDue"), &m_staticVendorBalance, NULL, STATIC_CURRENCYTYPE);

	m_clsSheet.FillControlMap(m_clsXML);
}

//------------------------------------------------------------------------------
bool CMFV_APAdjPostedItemDueDate::SetButtonControls()
{
	bool bReturn = false;

	// Define the server to archive/restore to/from
	m_clsXML.m_bUseDefinedServer = true;
	m_clsXML.m_uinDefinedServer = CTY_COMPANYSERVER;
	// Bind the control buttons class to the placeholder resource (Type Static Text) on the dlg
	if (m_dlgCMSControlButtons.BindControl(GetDlgItem(IDC_APF_DLG_CONTROLBTNS_APIDD), true))
	{
		// Define the table(s) to work with
		m_dlgCMSControlButtons.m_szModule = _T("AP");
		m_dlgCMSControlButtons.m_szForm = _T("AP_OPENITEM");
		m_dlgCMSControlButtons.m_szSQLField = _T("strVendor");
		m_dlgCMSControlButtons.m_nSQLFieldLength = 50;  //Set the length of the edit controls on the Print Codes form.
		m_dlgCMSControlButtons.m_szXMLTable = _T("DETAIL");

		// Give the control buttons class a reference to the XML class to invoke when addressing the server
		m_dlgCMSControlButtons.m_pXML = &m_clsXML;

		// Give the control buttons class a reference to the string array which will act as a
		// buffer between the dlg's edit controls and the dataset sent to/from the server
		m_dlgCMSControlButtons.pstrCommandValues = &strCommandValues;

		m_dlgCMSControlButtons.m_btnPrint.EnableWindow(false);

		m_pXMLParams = new CXMLParams(true);
		m_pXMLKeyInfo = new CXMLParams(true);
		//m_pXMLSearchFor = new CXMLParams(true) ;

		m_pXMLParams->Clear();
		m_pXMLKeyInfo->Clear();

		m_pXMLKeyInfo->SetRoot(_T("KEY_INFORMATION"));
		m_pXMLKeyInfo->MakeParam(_T("STRBATCHCODE"), _T("AAAADY"));
		m_pXMLKeyInfo->MakeParam(_T("STRLOC"), si->CompanySettings.DefaultLocation);
		m_clsXMLParams.AppendXMLParam(m_pXMLKeyInfo);

		m_dlgCMSControlButtons.m_bAddOnFly = false;
		m_dlgCMSControlButtons.m_bViewForm = false;

		m_dlgCMSControlButtons.m_uinLookupID = LKP_AP_OPEN_ITEM;		//LKP_AP_TRANSHEADER;
		m_dlgCMSControlButtons.m_uinModuleID = IDS_AP_MODULE;
		m_dlgCMSControlButtons.SetFilterID(_T("OPEN_ITEM_INVOICE_ADJ_POSTED"));

		// Give the control buttons class a reference to the XML params class.
		m_dlgCMSControlButtons.m_pclsParams = &m_clsXMLParams;
		m_dlgCMSControlButtons.m_pLookup = NULL;

		m_dlgCMSControlButtons.m_btnSave.SetFocus();

		m_dlgCMSControlButtons.HidePrintButton();

		m_dlgCMSControlButtons += this;

		bReturn = true;
	}

	return bReturn;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::CreatePropertySheet()
{
	// embed property sheet into the formview
	CGBLForm::EkCreateEmbeddedPropertySheet(this, &m_clsSheet);
	CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsSheet, IDC_APF_PSH_PLACEHOLDER_APIDD);

	//Defect ID 1-14442, PGP(11/09/2004) - Removed since the tab texts are set in property sheet.
	//// Set first prop sheet tab title, others are set in the PSH.
	//CTabCtrl * const pTabCtrl = m_clsSheet.GetTabControl();
	//CGBLForm::SetTabTitle(pTabCtrl, 0, CGBLResources::GetResourceString(IDS_DETAIL1)) ;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::ChangeMode(enmFormModes nMode)
{
	using namespace APEnterBills;

	switch (nMode)
	{
	case MODE_ADD:
		m_clsXML.EnableDisable(DISABLE, _T("0"));
		m_staticVendorName.SetWindowText(_T(""));
		m_staticVendorBalance.SetWindowText(_T(""));
		m_txtVendorNumber.EnableWindow(TRUE);
		m_txtInvoice.EnableWindow(TRUE);
		m_btnUpdateRecord.EnableWindow(TRUE);
		m_dteInvoiceDate.EnableWindow(FALSE);
		m_dlgCMSControlButtons.m_btnSave.EnableWindow(FALSE);
		m_dlgCMSControlButtons.m_btnClear.EnableWindow(FALSE);
		if (m_clsSheet.GetSafeHwnd()) m_clsSheet.ChangeMode(MODE_VIEW);
		{
			CCMSMessageAPEnterBillsChangeMode objMsg(MODE_VIEW);
			m_clsDelegate.Notify(objMsg);
		}
		PostMessage(WM_NEXTDLGCTL, (WPARAM)m_txtVendorNumber.GetSafeHwnd(), TRUE);
		break;

	case MODE_EDIT:
		m_clsXML.EnableDisable(ENABLE, _T("0"));
		m_txtVendorNumber.EnableWindow(FALSE);
		m_txtInvoice.EnableWindow(FALSE);
		m_btnUpdateRecord.EnableWindow(FALSE);
		m_dteInvoiceDate.EnableWindow(FALSE);
		m_dteGLDate.EnableWindow(FALSE);
		m_dlgCMSControlButtons.m_btnEdit.SetWindowText(CGBLResources::GetResourceString(IDS_EDIT));
		m_dlgCMSControlButtons.m_btnEdit.EnableWindow(FALSE);
		m_dlgCMSControlButtons.m_btnClear.SetWindowText(CGBLResources::GetResourceString(IDS_SAE_MNU_CLEAR));
		m_dlgCMSControlButtons.m_btnClear.EnableWindow(TRUE);
		if (m_clsSheet.GetSafeHwnd()) m_clsSheet.ChangeMode(MODE_EDIT);
		break;

	case MODE_VIEW:
		FetchVendorDetails();
		m_clsXML.EnableDisable(DISABLE, _T("0"));
		if (m_clsSheet.GetSafeHwnd()) m_clsSheet.ChangeMode(MODE_VIEW);
		m_txtVendorNumber.EnableWindow(TRUE);
		m_txtInvoice.EnableWindow(TRUE);
		m_btnUpdateRecord.EnableWindow(TRUE);
		m_dlgCMSControlButtons.m_btnClear.SetWindowText(CGBLResources::GetResourceString(IDS_SAE_MNU_CLEAR));
		m_dlgCMSControlButtons.m_btnClear.EnableWindow(TRUE);
		{
			CCMSMessageAPEnterBillsChangeMode objMsg(MODE_VIEW);
			m_clsDelegate.Notify(objMsg);
		}
		PostMessage(WM_NEXTDLGCTL, (WPARAM)m_txtVendorNumber.GetSafeHwnd(), TRUE);
		break;
	}

	__super::ChangeMode(nMode);

	if (nMode != MODE_VIEW)
	{
		CCMSMessageAPEnterBillsGotoCell objMsg(ID_CMSMSG_AP_ENTERBILLS_SENDTO_CELL, 0, DetailColumns::AllowDiscount);
		m_clsDelegate.Notify(objMsg);
	}
	// 1-34355 BK 4/1/10 copied invoice date from hidden tran date control to invoice date control
	COleDateTime odtInvDate;
	m_dteTranDate.GetDate(odtInvDate);
	m_dteInvoiceDate.SetDate(odtInvDate);

	SetDirty(FALSE);
	m_bolKeyValuesChanged = FALSE;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::SetArrayValues(int nType, bool bExcludeDate)
{
	strCommandValues.RemoveAll();

	UpdateData(TRUE);

	strCommandValues.Add(_T("strLocation"));
	strCommandValues.Add(m_szLocation.IsEmpty() ? si->CompanySettings.DefaultLocation : m_szLocation);
	strCommandValues.Add(_T("bytTranType"));
	strCommandValues.Add(m_szByteTranType);
	strCommandValues.Add(_T("dteTranDate"));
	// 1-31753 BK autofill doesn't return any info so send blank date
	if (bExcludeDate)
		strCommandValues.Add(EMPTY_STRING);
	else
		strCommandValues.Add(m_szVendorNumber.IsEmpty() ? EMPTY_STRING : m_szTranDate);
	strCommandValues.Add(_T("strReference"));
	strCommandValues.Add(m_szInvoice);
	strCommandValues.Add(_T("strVendor"));
	strCommandValues.Add(m_szVendorNumber);
	strCommandValues.Add(_T("bytTranTypes"));
	strCommandValues.Add(_T("1,6"));

	switch (nType)
	{
	case RECORD_INSERT:
	case RECORD_UPDATE:
		strCommandValues.Add(_T("strPONumber"));
		strCommandValues.Add(m_szPoDesc);
		strCommandValues.Add(_T("dteDueDate"));
		strCommandValues.Add(m_szDueDate);
		strCommandValues.Add(_T("dteDiscountDueDate"));
		strCommandValues.Add(m_szDiscountDate);
		strCommandValues.Add(_T("curDiscountAmount"));
		strCommandValues.Add(m_szDiscountAmt);
		//1-24533 AES Need to save Billing notes to the open file and Vendor notes to the master file.
		m_clsSheet.SetArrayValues(nType, strCommandValues);

		break;
	};
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnSetFocusInvoice()
{
	m_arInvoiceExtraFields.RemoveAll();
	m_objInvoiceXMLParams.Clear();
	m_txtInvoice.ClearFilterParams();

	m_arInvoiceExtraFields.Add(_T("strLocation"));
	m_arInvoiceExtraFields.Add(si->CompanySettings.DefaultLocation);
	m_txtInvoice.SetFilterParams(_T("STRLOCATION"), si->CompanySettings.DefaultLocation);

	//Filter id is OPEN_ITEM_INVOICE if vendor number is empty
	//Use LKP_OPEN_ITEM with vendor number as first field.
	if (m_txtVendorNumber.GetWindowTextLength() == 0)
	{
		m_txtInvoice.SetDataLookupID(LKP_AP_OPEN_ITEM);
		m_txtInvoice.SetFilterID(_T("OPEN_ITEM_INVOICE_ADJ_POSTED"));
		// 1-31753 BK 1/19/09 disable autofill when vendor is blank
		//m_txtInvoice.SetDataAutoFillName(_T("")) ;
		m_txtInvoice.EnableAutoFill(false);
	}
	else
	{
		//when there is a vendor number present, filter for that
		//vendor and use a different lookup in which the vendor
		//number is not shown.
		m_txtInvoice.SetDataLookupID(LKP_AP_OPEN_ITEM_FILTERED);
		m_txtInvoice.SetFilterID(_T("OPEN_ITEM_INVOICE_VEND_ADJ_POSTED"));

		CString szVendor(_T(""));
		m_txtVendorNumber.GetWindowText(szVendor);
		m_txtInvoice.SetDataAutoFillName(_T("AP_OPENITEM.STRREFERENCE.STRREFERENCE"));
		m_txtInvoice.SetFilterParams(_T("STRVENDOR"), szVendor);

		//Change autofill params so that autofill works for this vendor
		m_arInvoiceExtraFields.Add(_T("strVendor"));
		m_arInvoiceExtraFields.Add(szVendor);
		// 1-31753 BK 1/19/09 make sure autofill is enabled
		m_txtInvoice.EnableAutoFill(true);
	}
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::BeforeVendorFetch()
{
	if (m_nMode == MODE_VIEW) return;
	//
	const CString szText(m_txtVendorNumber.GetDataControlText());

	m_clsAddModeVendorXML.EnableDisable(ENABLE, CMSStrings::Digits::Zero);
	if (!szText.IsEmpty())
	{
		m_txtVendorNumber.SetDataPtrXML(&m_clsAddModeVendorXML);
		m_txtVendorNumber.DoFetch();
	}
	else
	{
		m_clsSheet.UpdateNotesPage(&m_clsSheet.m_clsNotesPage);
		m_clsAddModeVendorXML.ClearControls(CMSStrings::Digits::Zero);
	}
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnVendorFetchSuccess()
{
	m_clsSheet.UpdateNotesPage(&m_clsSheet.m_clsNotesPage);
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnVendorFetchFail()
{
	m_clsSheet.UpdateNotesPage(&m_clsSheet.m_clsNotesPage);
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::FetchVendorDetails()
{
	if (m_nMode == MODE_ADD) return;

	if (m_txtVendorNumber.GetWindowTextLength() > 0)
	{
		m_txtVendorNumber.SetDataPtrXML(&m_clsViewModeVendorXML);
		m_txtVendorNumber.DoFetch();
	}
}

//------------------------------------------------------------------------------
bool CMFV_APAdjPostedItemDueDate::Validate()
{
	CCMSGridMessage objMsg(CMSUIGrid::eValidate);
	m_clsDelegate.Notify(objMsg);

	if (objMsg.GetReturnStatus())
	{
		CCMSMessageAPEnterBillsSaveGrid objMsg;
		m_clsDelegate.Notify(objMsg);
	}

	return objMsg.GetReturnStatus() ? true : false;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::Notify(CCMSMessage& objMessage)
{
	switch (objMessage.GetClassID())
	{
	case ID_CMSMSG_GRIDXMLPARAMS:
	{
		CCMSGridMessage * const pMsg = (CCMSGridMessage *)&objMessage;

		switch (pMsg->GetMessageType())
		{
		case ID_CMSMSG_AP_ENTERBILLS_GOTO_CELL:
		{
			CCMSMessageAPEnterBillsGotoCell * const pobjMsg = DYNAMIC_DOWNCAST(CCMSMessageAPEnterBillsGotoCell, &objMessage);
			ASSERT(pobjMsg);

			//making these static because we want to make sure they exist since we are doing a post message
			//we don't want these to disappear from the stack before the recipient can access them.
			static APEnterBills::NMGOTOCELL	nmHdr;
			static NMHDR&								nmSup = nmHdr;

			nmHdr.nCol = pobjMsg->GetCol();
			nmHdr.nRow = pobjMsg->GetRow();
			nmSup.code = WM_GOTOCELL;
			nmSup.hwndFrom = GetSafeHwnd();
			nmSup.idFrom = (UINT_PTR)GetDlgCtrlID();

			m_clsSheet.PostMessage(WM_NOTIFY, (WPARAM)WM_GOTOCELL, (LPARAM)&nmHdr);
		}
		break;
		}
	}
	break;

	case CCMSMessageBtnEditID:
		if (m_bolKeyValuesChanged)
		{
			CCMSMessageBtnEdit& objMsg = (CCMSMessageBtnEdit&)objMessage;
			objMsg.SetStatus(FALSE);
			CGBLForm::CMSMessageBox(this, IDS_ADJUST_POSTED_ITEM_DUEDATE_MSG, IDS_ADJUST_POSTED_ITEM_DUEDATE_FORM, MB_ICONERROR);
		}
		break;

	default:
		__super::Notify(objMessage);
		break;
	};
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnClear(void)
{
	__super::OnClear();
	ClearGrid();
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::ClearGrid(void)
{
	//notify the grid to erase itself
	CCMSGridMessage	objMsg(CMSUIGrid::eResetGrid);
	m_clsDelegate.Notify(objMsg);
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnSetFocus(CWnd* pOldWnd)
{
	__super::OnSetFocus(pOldWnd);

	if (m_dlgCMSControlButtons.m_pLookup)
	{
		GetLookupData(m_dlgCMSControlButtons.m_pLookup);
		m_dlgCMSControlButtons.m_pLookup = NULL;
	}
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::GetLookupData(CWnd *pLookup)
{
	if (OnSetFocusFromLookup(pLookup))
	{
		//call method to handle lookup returns
		m_szLocation = m_clsDataRow.XMLStr(_T("strLocation"));					//set member to use as key id
		m_szByteTranType = m_clsDataRow.XMLStr(_T("bytTranType"));		//set member to use as key id
		m_szTranDate = m_clsDataRow.XMLDate(_T("dteTranDate")).Format(VAR_DATEVALUEONLY);				//set member to use as key id
		m_szInvoice = m_clsDataRow.XMLStr(_T("strReference"));				//set member to use as key id
		m_szVendorNumber = m_clsDataRow.XMLStr(_T("strVendor"));		//set member to use as key id

		//Set the Key values for getting records
		UpdateData(FALSE);
		SetArrayValues(MODE_VIEW);

		m_clsXML.ClearControls(_T("0"));

		//set command string for get record
		if (m_clsXML.GetXMLData(RECORD_CURRENT
			, si->ApplicationSettings.ModuleStringID
			, _T("AP_OPENITEM")
			, &strCommandValues
			, _T("0")
			, m_dlgCMSControlButtons.m_szXMLTable))
		{	//get record
			m_dlgCMSControlButtons.ChangeMode(MODE_VIEW);		//set mode
			ChangeMode(MODE_VIEW);
		}
		else
		{
			m_dlgCMSControlButtons.ChangeMode(MODE_ADD);		//set mode
			ChangeMode(MODE_ADD);
		}

		m_clsDataRow.Dispose();									// clear xml data row
	}
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditInvoiceApidd()
{
	m_bolKeyValuesChanged = TRUE;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditVendornumApidd()
{
	m_bolKeyValuesChanged = TRUE;
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnClose()
{
	m_dlgCMSControlButtons -= this;
	__super::OnClose();
}

//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnBnClickedApfBtnUpdateApidd()
{
	// 1-31753 BK 1/16/09 can't find record when user autofills invoice# because TranType is blank
	// because server code uses partial global code easier to change here - first try TranType = 1 if can't find record then try TranType = 6
	bool bAutofillInvoiceNo = false;
	if (m_txtByteTranType.GetWindowTextLengthW() == 0)
	{
		bAutofillInvoiceNo = true;
		m_txtByteTranType.SetWindowTextW(_T("1"));
		if (GetRecord(true))  return;
		m_txtByteTranType.SetWindowTextW(_T("6"));
	}

	if (GetRecord(bAutofillInvoiceNo)) return;

	// display message if can't find record
	if (bAutofillInvoiceNo)
		m_szByteTranType = EMPTY_STRING;

	UpdateData(FALSE);
	CGBLForm::CMSMessageBox(this, IDS_ADJUST_POSTED_ITEM_INVALID_VENDOR, IDS_ADJUST_POSTED_ITEM_DUEDATE_FORM, MB_ICONERROR);

	m_txtInvoice.PostMessage(WM_SETFOCUS);
}
//------------------------------------------------------------------------------
// 1-31753 BK 1/16/09 split out this code from above so autofill can call it twice if necessary
bool CMFV_APAdjPostedItemDueDate::GetRecord(bool bFromAutofill)
{
	SetArrayValues(MODE_VIEW, bFromAutofill);

	//set command string for get record
	if (m_clsXML.GetXMLData(RECORD_CURRENT, si->ApplicationSettings.ModuleStringID, _T("AP_OPENITEM"), &strCommandValues, _T("0"), m_dlgCMSControlButtons.m_szXMLTable))
	{	//got a record
		SetArrayValues(MODE_VIEW);
		m_clsXML.LockRecord(RECORD_LOCK, si->ApplicationSettings.ModuleStringID, _T("AP_OPENITEM"), &strCommandValues);
		//// 1-34355 BK 4/1/10 copy date from hidden tran date control to invoice date control
		//COleDateTime odtInvDate;
		//m_dteTranDate.GetDate(odtInvDate);
		//m_dteInvoiceDate.SetDate(odtInvDate);

		m_dlgCMSControlButtons.ChangeMode(MODE_EDIT);		//set mode
		ChangeMode(MODE_EDIT);

		// InTimeTec: 12/23/2013: HS: 13840 - D_AP_GL Account Validation, Fund and Non-fund - D - Condition 8
		CCMSMessageAPChangeMode objMessage;
		m_clsDelegate.Notify(objMessage);
		// InTimeTec: End


		return true;
	}
	return false;
}
//------------------------------------------------------------------------------
void CMFV_APAdjPostedItemDueDate::OnEnChangeApfEditPoDescApidd()
{
	SetDirty(TRUE);
}

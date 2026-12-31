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
#include "..\Common\LangIDs.h"
#include "..\cmsdll\CMSTimerTaskProcessor.h"
#include "..\cmsdll\CMSXMLDatum.h"
#include "..\cmsdll\CMSXMLDataTypes.h"
#include "APEnterBillsMessages.h"
#include "APLineTypeFactory.h"
#include "CMSCCReferenceNo.h"
#include "MFV_APEnterBills.h"
#include "APEnterBillsTotalSharer.h"

using namespace APEnterBills;

IMPLEMENT_DYNCREATE(CMFV_APEnterBills, CMaintFormView)

const UINT CMFV_APEnterBills::VendorLength = 50;
const UINT CMFV_APEnterBills::InvoiceLength = 20;
const UINT CMFV_APEnterBills::POLength = 20;
const UINT CMFV_APEnterBills::CheckNoLength = 20;
const UINT CMFV_APEnterBills::EFTAcctCodeLength = 3;
const UINT CMFV_APEnterBills::CheckCommentLength = 50;
const UINT CMFV_APEnterBills::DiscAmtDigitLength = 11;
const UINT CMFV_APEnterBills::FrequencyCodeLength = 6;
const UINT CMFV_APEnterBills::CCReferenceLength = 50;

//---------------------------------------------------------------------------
CMFV_APEnterBills::CMFV_APEnterBills()
	: CMaintFormView(CMFV_APEnterBills::IDD)
	, m_bBRIntegrated(CGBLModuleIntegrationHelper::IsBRIntegrated())
	, m_bGLIntegrated(CGBLModuleIntegrationHelper::IsGLIntegrated())
	, m_clsPropSheet(_T(""))
	, m_enumFormType(enuEnterBills)
	, m_wrapSuppressAPChecks(m_bolSuppressAPChecks, &CMSMappedBool::SetDBValue)
{
	Initialize();
}

//---------------------------------------------------------------------------
// BK 9/27/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
// created an additional constructor that is used by the Setup Recurring Bills form
CMFV_APEnterBills::CMFV_APEnterBills(bool bUseWithRecurring)
	: CMaintFormView(CMFV_APEnterBills::IDD)
	, m_bBRIntegrated(CGBLModuleIntegrationHelper::IsBRIntegrated())
	, m_bGLIntegrated(CGBLModuleIntegrationHelper::IsGLIntegrated())
	, m_clsPropSheet(_T(""))
	, m_enumFormType(bUseWithRecurring ? enuSetupRecurring : enuEnterBills)
	, m_wrapSuppressAPChecks(m_bolSuppressAPChecks, &CMSMappedBool::SetDBValue)
{
	Initialize();
}

//---------------------------------------------------------------------------
CMFV_APEnterBills::~CMFV_APEnterBills()
{
	//Defect ID 1-28631, PGP(12-02-2007)
	// If we are in single batch mode and we have the single batch record locked then unlock the record
	if (!CMS::GetSI()->CurrentBatch.szGUID.IsEmpty() && CMS::GetSI()->ApplicationSettings.IsSingleBatch()) CMS::GetSI()->CurrentBatch.UnlockBatch();
	CAPEnterBillsTotalSharer::UnregisterListener(this);	// begbert 10-31-2017 PBI 36450 : Gotta unregister this, or things'll blow.  The cost of simplicity/cleanliness.
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::Initialize(void)
{
	m_b1099App = FALSE;
	m_nDueDateCtrl = 0;
	m_nDueDateDays = 0;
	m_nDiscDateCtrl = 0;
	m_nDiscDateDays = 0;
	m_szFREQ.Empty();
	m_szBALANCE.Empty();
	m_szBRACCT.Empty();
	m_szCHECK_NUMBER.Empty();
	m_szCOMMENT.Empty();
	m_szDISC_AMT.Empty();
	m_szEFT_ACCT.Empty();
	m_szINVOICE.Empty();
	m_szNUMBER.Empty();
	m_szPO_DESC.Empty();
	m_szVENDOR_NAME.Empty();
	m_szTRANSACTION.Empty();
	m_n1099 = 0;
	m_nELECTRONIC = 0;
	m_nIMMEDIATE = 0;
	m_nPAID_OUT = 0;
	m_nPRINT_CHECK = 0;
	m_nPRINT_COMMENT = 0;
	m_nRECURRING = 0;
	m_nrdoDiscType = 0;
	m_bDollarPercentDiscountBtnSetsDirtyFlag = true;
	m_nPaidPageIndex = 1;
	m_szTranNumber.Empty();
	m_dPurchase = 0.0;
	m_dReturn = 0.0;
	m_dLanding = 0.0;
	m_dQtyReturn = 0.0;
	m_dQtyPurchase = 0.0;
	m_dJCExtended = 0.0;
	m_strExtraFields.RemoveAll();
	m_strExtraFieldsFreq.RemoveAll();
	m_strRowNotValid.RemoveAll();
	m_szDiscountCurrency.Empty();
	m_hwndFocus = NULL;
	m_dblDiscountCurrencyPercent = 0.0;
	m_bolInactiveVendorOkay = FALSE;
	m_bAlreadyIn_OnEnKillfocusApfTxtNumber = false;
	m_bUpdateDetailGridFromVendor = false;
	m_szTranNo.Empty();
	m_bImmediateChecksInBatch = false;

	m_objInvoiceNo.SetValueProvider(&m_txtINVOICE);
	m_chkRECURRING.Register(BM_SETCHECK, this);
	m_chkCreditCard.Register(BM_SETCHECK, this);

	m_dtCH_DATE = si->ApplicationSettings.SystemDate;
	m_dtDISC_DATE = si->ApplicationSettings.SystemDate;
	m_dtDUE_DATE = si->ApplicationSettings.SystemDate;
	m_dtGL_DATE = si->ApplicationSettings.SystemDate;
	m_dtINV_DATE = si->ApplicationSettings.SystemDate;

	m_szSubForm = _T("D9571BD0-24A4-48c9-B825-E8903D9D9BBE");

	m_clsXML += this;

	// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
	CAPEnterBillsTotalSharer::RegisterListener(this, [this]() { OnTotalsChanged(); });
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::DoDataExchange(CDataExchange* pDX)
{
	CMaintFormView::DoDataExchange(pDX);

	//HEADER INFO
	DDX_Control(pDX, IDC_APF_ICO_TOP, m_icoTop);
	DDX_Control(pDX, IDC_APF_SEP_TOP, m_sepTop);

	//AutoFillEdit
	DDX_Control(pDX, IDC_APF_TXT_BR_GL_ACCT, m_txtBRACCT);
	DDX_Control(pDX, IDC_APF_TXT_NUMBER, m_txtNUMBER);
	DDX_Control(pDX, IDC_APF_LBL_CC_VENDOR_NO, m_lblCCVendorNo);
	DDX_Control(pDX, IDC_APF_TXT_CC_VENDOR_NO, m_txtCCVendorNo);

	//Standard Edit
	DDX_Control(pDX, IDC_APF_TXT_CHECK_NUMBER, m_txtCHECK_NUMBER);
	DDX_Control(pDX, IDC_APF_TXT_COMMENT, m_txtCOMMENT);
	DDX_Control(pDX, IDC_APF_TXT_DISC_AMT, m_txtDISC_AMT);
	DDX_Control(pDX, IDC_APF_TXT_EFT_ACCT, m_txtEFT_ACCT);
	DDX_Control(pDX, IDC_APF_TXT_FREQ, m_txtFREQ);
	DDX_Control(pDX, IDC_APF_TXT_INVOICE, m_txtINVOICE);
	DDX_Control(pDX, IDC_APF_TXT_PO_DESC, m_txtPO_DESC);
	DDX_Control(pDX, IDC_APF_LBL_CC_REFERENCE_NO, m_lblCCReferenceNo);
	DDX_Control(pDX, IDC_APF_TXT_CC_REFERENCE_NO, m_txtCCReferenceNo);

	//Radio
	DDX_Control(pDX, IDC_APF_RAD_DOLLAR, m_rdoDOLLAR);
	DDX_Control(pDX, IDC_APF_RAD_PERCENT, m_rdoPERCENT);

	//Checkbox
	DDX_Control(pDX, IDC_APF_CHK_1099_APPLICABLE, m_chk1099);
	DDX_Control(pDX, IDC_APF_CHK_ELECTRONIC, m_chkELECTRONIC);
	DDX_Control(pDX, IDC_APF_CHK_IMMEDIATE, m_chkIMMEDIATE);
	DDX_Control(pDX, IDC_APF_CHK_CREDITCARD, m_chkCreditCard);
	DDX_Control(pDX, IDC_APF_CHK_PAID_OUT, m_chkPAID_OUT);
	DDX_Control(pDX, IDC_APF_CHK_PRINT_CHECK, m_chkPRINT_CHECK);
	DDX_Control(pDX, IDC_APF_CHK_PRINT_COMMENT, m_chkPRINT_COMMENT);
	DDX_Control(pDX, IDC_APF_CHK_RECURRING, m_chkRECURRING);

	//CMSDateCtrl
	DDX_Control(pDX, IDC_APF_DTE_CH_DATE, m_dteCH_DATE);
	DDX_Control(pDX, IDC_APF_DTE_DISC_DATE, m_dteDISC_DATE);
	DDX_Control(pDX, IDC_APF_DTE_DUE_DATE, m_dteDUE_DATE);
	DDX_Control(pDX, IDC_APF_DTE_GL_DATE, m_dteGL_DATE);
	DDX_Control(pDX, IDC_APF_DTE_INV_DATE, m_dteINV_DATE);
	DDX_Control(pDX, IDC_APF_LBL_CC_PAYMENT_DATE, m_lblCCPaymentDate);
	DDX_Control(pDX, IDC_APF_DTE_CC_PAYMENT_DATE, m_dteCCPaymentDate);

	//Static
	DDX_Control(pDX, IDC_APF_TXT_BALANCE, m_txtBALANCE);
	DDX_Control(pDX, IDC_APF_TXT_VENDOR_NAME, m_txtVENDOR_NAME);
	DDX_Control(pDX, IDC_APF_TXT_TRANSACTION, m_txtTRANSACTION);

	//Strings
	DDX_Text(pDX, IDC_APF_TXT_BALANCE, m_szBALANCE);
	DDX_Text(pDX, IDC_APF_TXT_BR_GL_ACCT, m_szBRACCT);
	DDX_Text(pDX, IDC_APF_TXT_CHECK_NUMBER, m_szCHECK_NUMBER);
	DDX_Text(pDX, IDC_APF_TXT_COMMENT, m_szCOMMENT);

	DDX_Text(pDX, IDC_APF_TXT_EFT_ACCT, m_szEFT_ACCT);
	DDX_Text(pDX, IDC_APF_TXT_FREQ, m_szFREQ);
	DDX_Text(pDX, IDC_APF_TXT_INVOICE, m_szINVOICE);
	DDX_Text(pDX, IDC_APF_TXT_NUMBER, m_szNUMBER);
	DDX_Text(pDX, IDC_APF_TXT_PO_DESC, m_szPO_DESC);
	DDX_Text(pDX, IDC_APF_TXT_VENDOR_NAME, m_szVENDOR_NAME);
	DDX_Text(pDX, IDC_APF_TXT_TRANSACTION, m_szTRANSACTION);

	//DDX_Text(pDX, IDC_APF_TXT_DISC_AMT,			m_szDISC_AMT);
	//DDX_Text(pDX, IDC_APF_TXT_DISC_AMT1,		m_szDiscountCurrency);

	//Integers
	DDX_Check(pDX, IDC_APF_CHK_ELECTRONIC, m_nELECTRONIC);
	DDX_Check(pDX, IDC_APF_CHK_IMMEDIATE, m_nIMMEDIATE);
	DDX_Check(pDX, IDC_APF_CHK_PAID_OUT, m_nPAID_OUT);
	DDX_Check(pDX, IDC_APF_CHK_PRINT_CHECK, m_nPRINT_CHECK);
	DDX_Check(pDX, IDC_APF_CHK_PRINT_COMMENT, m_nPRINT_COMMENT);
	DDX_Check(pDX, IDC_APF_CHK_RECURRING, m_nRECURRING);

	//Dates
	DDX_CMSDate(pDX, IDC_APF_DTE_CH_DATE, m_dtCH_DATE);
	DDX_CMSDate(pDX, IDC_APF_DTE_DISC_DATE, m_dtDISC_DATE);
	DDX_CMSDate(pDX, IDC_APF_DTE_DUE_DATE, m_dtDUE_DATE);
	DDX_CMSDate(pDX, IDC_APF_DTE_GL_DATE, m_dtGL_DATE);
	DDX_CMSDate(pDX, IDC_APF_DTE_INV_DATE, m_dtINV_DATE);
	DDX_Check(pDX, IDC_APF_CHK_1099_APPLICABLE, m_b1099App);
	DDX_Control(pDX, IDC_APF_TXT_DISC_AMT1, m_txtDiscountCurrency);
	//	DDX_Control(pDX, IDC_APF_TXT_DISC_AMT3, m_txtDiscountPercent);
	//	DDX_Text(pDX, IDC_APF_TXT_DISC_AMT3,	m_szDiscountPercent);
	DDX_Control(pDX, IDC_APF_BR_GL_DESC, m_lblBR_GL_DESC);
	// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
	DDX_Control(pDX, IDC_APF_BTN_PRINTCHECKS, m_btnPrintChecks);

	DDX_Control(pDX, IDC_APF_SEP_BOTTOM, m_sepBottom);
}

//---------------------------------------------------------------------------
BEGIN_MESSAGE_MAP(CMFV_APEnterBills, CMaintFormView)
	ON_BN_CLICKED(IDC_APF_CHK_PAID_OUT, &CMFV_APEnterBills::OnBnClickedApfChkPaidOut)
	ON_BN_CLICKED(IDC_APF_CHK_IMMEDIATE, &CMFV_APEnterBills::OnBnClickedApfChkImmediate)
	ON_BN_CLICKED(IDC_APF_CHK_ELECTRONIC, &CMFV_APEnterBills::OnBnClickedApfChkElectronic)
	//ON_BN_CLICKED(IDC_APF_CHK_RECURRING,		&CMFV_APEnterBills::OnBnClickedApfChkRecurring)
	ON_BN_CLICKED(IDC_APF_CHK_PRINT_COMMENT, &CMFV_APEnterBills::OnBnClickedApfChkPrintComment)
	ON_EN_KILLFOCUS(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::OnEnKillfocusApfTxtNumber)
	ON_BN_CLICKED(IDC_APF_CHK_1099_APPLICABLE, &CMFV_APEnterBills::OnBnClickedApfChk1099Applicable)
	ON_BN_CLICKED(IDC_APF_RAD_DOLLAR, &CMFV_APEnterBills::OnBnClickedApfRadDollar)
	ON_BN_CLICKED(IDC_APF_RAD_PERCENT, &CMFV_APEnterBills::OnBnClickedApfRadPercent)
	ON_EN_KILLFOCUS(IDC_APF_TXT_DISC_AMT, &CMFV_APEnterBills::OnEnKillfocusApfTxtDiscAmt)
	ON_EN_KILLFOCUS(IDC_APF_TXT_DISC_AMT1, &CMFV_APEnterBills::OnEnKillfocusApfTxtDiscAmtCur)
	ON_EN_SETFOCUS(IDC_APF_TXT_DISC_AMT, &CMFV_APEnterBills::OnEnSetfocusApfTxtDiscAmt)
	ON_WM_SETFOCUS()
	ON_CMSDATE_CHANGE(IDC_APF_DTE_INV_DATE, &CMFV_APEnterBills::OnEnInvoiceDateChange)
	ON_EN_CHANGE(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::OnEnChangeApfTxtNumber)
	ON_EN_SETFOCUS(IDC_APF_TXT_INVOICE, &CMFV_APEnterBills::OnEnSetfocusApfTxtInvoice)
	ON_EN_SETFOCUS(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::OnEnSetfocusApfTxtNumber)
	ON_EN_CHANGE(IDC_APF_TXT_FREQ, &CMFV_APEnterBills::OnEnChangeApfTxtFreq)
	ON_EN_KILLFOCUS(IDC_APF_TXT_FREQ, &CMFV_APEnterBills::OnEnKillfocusApfTxtFreq)
	ON_EN_SETFOCUS(IDC_APF_TXT_FREQ, &CMFV_APEnterBills::OnEnSetfocusApfTxtFreq)
	ON_CMSAUTOFILLEDIT_VALIDATE(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::BeforeVendorFetch)
	ON_CMSAUTOFILLEDIT_FETCH_SUCCESS(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::OnVendorFetchSuccess)
	ON_CMSAUTOFILLEDIT_FETCH_FAIL(IDC_APF_TXT_NUMBER, &CMFV_APEnterBills::OnVendorFetchFail)
	// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
	ON_BN_CLICKED(IDC_APF_BTN_PRINTCHECKS, &CMFV_APEnterBills::OnBnClickedBtnPrintChecks)
	ON_BN_CLICKED(IDC_APF_CHK_PRINT_CHECK, &CMFV_APEnterBills::OnBnClickedChkPrintChecks)
	// 1-26362 BK 11/29/06 uncommented because using PostDeliver message breaks Immediate checks
	ON_BN_CLICKED(IDC_APF_CHK_CREDITCARD, &CMFV_APEnterBills::OnBnClickedApfChkCreditcard)
	ON_CMSAUTOFILLEDIT_FETCH_SUCCESS(IDC_APF_TXT_BR_GL_ACCT, &CMFV_APEnterBills::OnBankAccountFetchSuccess)
	ON_CMSAUTOFILLEDIT_FETCH_FAIL(IDC_APF_TXT_BR_GL_ACCT, &CMFV_APEnterBills::OnBankAccountFetchFail)
END_MESSAGE_MAP()

// CMFV_APEnterBills message handlers IDC_APF_DTE_INV_DATE

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetupLayoutManager(void)
{
	__super::SetupLayoutManager();

	if (!m_LayoutManager.IsAttached()) m_LayoutManager.Attach(this);
	m_LayoutManager.RemoveAllChildren();

	m_LayoutManager.SetConstraint(IDC_APF_ICO_TOP, OX_LMS_TOP, OX_LMT_SAME, 10);
	m_LayoutManager.SetConstraint(IDC_APF_ICO_TOP, OX_LMS_LEFT, OX_LMT_SAME, 10);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_TOPHEADER, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_ICO_TOP);
	m_LayoutManager.SetConstraint(IDC_APF_TOPHEADER, OX_LMS_LEFT, OX_LMT_OPPOSITE, 10, IDC_APF_ICO_TOP);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_SEP_TOP, OX_LMS_TOP, OX_LMT_OPPOSITE, 5, IDC_APF_TOPHEADER);
	m_LayoutManager.SetConstraint(IDC_APF_SEP_TOP, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_ICO_TOP);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_VENDOR_NAME, OX_LMS_TOP, OX_LMT_OPPOSITE, 10, IDC_APF_SEP_TOP);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_VENDOR_NAME, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_SEP_TOP);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_VENDOR_NAME, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_VENDOR_NAME);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_VENDOR_NAME, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_VENDOR_NAME);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_BALANCE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_VENDOR_NAME);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_BALANCE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 20, IDC_APF_TXT_VENDOR_NAME);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_BALANCE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_BALANCE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_BALANCE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_BALANCE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_NUMBER, OX_LMS_TOP, OX_LMT_OPPOSITE, 3, IDC_APF_TXT_VENDOR_NAME);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_NUMBER, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_VENDOR_NAME);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_NUMBER, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_NUMBER, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_CHK_PAID_OUT, OX_LMS_TOP, OX_LMT_OPPOSITE, 5, IDC_APF_TXT_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_PAID_OUT, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_NUMBER);

	m_LayoutManager.SetConstraint(IDC_APF_LBL_INVOICE, OX_LMS_TOP, OX_LMT_OPPOSITE, 8, IDC_APF_CHK_PAID_OUT);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_INVOICE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_CHK_PAID_OUT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_INVOICE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_INVOICE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_INVOICE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_PO_DESC, OX_LMS_TOP, OX_LMT_OPPOSITE, 3, IDC_APF_TXT_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_PO_DESC, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_PO_DESC, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_PO_DESC);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_PO_DESC, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_PO_DESC);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_TYPE, OX_LMS_TOP, OX_LMT_OPPOSITE, 3, IDC_APF_TXT_PO_DESC);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_TYPE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_PO_DESC);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_AMT, OX_LMS_TOP, OX_LMT_OPPOSITE, 8, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_AMT, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT1, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT1, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_TXT_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT3, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_DISC_AMT1);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_DISC_AMT3, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_TXT_DISC_AMT1);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_CHK_PRINT_COMMENT, OX_LMS_TOP, OX_LMT_OPPOSITE, 3, IDC_APF_TXT_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_PRINT_COMMENT, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_TXT_DISC_AMT);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_CHK_RECURRING, OX_LMS_TOP, OX_LMT_SAME, 3, IDC_APF_TXT_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_RECURRING, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_TXT_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_TXT_FREQ, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_FREQ, OX_LMS_RIGHT, OX_LMT_SAME, 5, IDC_APF_TXT_BALANCE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_FREQ, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_FREQ);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_FREQ, OX_LMS_RIGHT, OX_LMT_OPPOSITE, -5, IDC_APF_TXT_FREQ);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_INV_DATE, OX_LMS_TOP, OX_LMT_OPPOSITE, 3, IDC_APF_TXT_FREQ);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_INV_DATE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_FREQ);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_INV_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_INV_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_INV_DATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_INV_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_GL_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_GL_DATE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_INV_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_GL_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_GL_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_GL_DATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_GL_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_DUE_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_PO_DESC);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_DUE_DATE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_GL_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_DUE_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DUE_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_DUE_DATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_DUE_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_DISC_DATE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_DUE_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_DISC_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_DISC_DATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_DISC_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_CHK_IMMEDIATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_PAID_OUT);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_IMMEDIATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_CHK_PAID_OUT);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_ELECTRONIC, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_IMMEDIATE);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_ELECTRONIC, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_CHK_IMMEDIATE);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_PRINT_CHECK, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_ELECTRONIC);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_PRINT_CHECK, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_CHK_ELECTRONIC);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_CREDITCARD, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_PRINT_CHECK);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_CREDITCARD, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_CHK_PRINT_CHECK);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_CHECK_NUMBER, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_CHECK_NUMBER, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_TXT_INVOICE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_CHECK_NUMBER, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_CHECK_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_CHECK_NUMBER, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_CHECK_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_REFERENCE_NO, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_CHECK_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_REFERENCE_NO, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_LBL_CHECK_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_CC_REFERENCE_NO, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_CHECK_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_CC_REFERENCE_NO, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_TXT_CHECK_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_CH_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_PO_DESC);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_CH_DATE, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_CHECK_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_CH_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_CH_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_CH_DATE, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_CH_DATE);

	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_PAYMENT_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_CH_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_PAYMENT_DATE, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_LBL_CH_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_CC_PAYMENT_DATE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_DTE_CH_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_DTE_CC_PAYMENT_DATE, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_DTE_CH_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_RAD_DOLLAR, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_RAD_DOLLAR, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_DISC_TYPE);
	m_LayoutManager.SetConstraint(IDC_APF_RAD_PERCENT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_RAD_DOLLAR);
	m_LayoutManager.SetConstraint(IDC_APF_RAD_PERCENT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 3, IDC_APF_RAD_DOLLAR);
	m_LayoutManager.RedrawLayout();

	// 1-27766 BK 6/4/07 corrected bank account control position
	m_LayoutManager.SetConstraint(IDC_APF_LBL_BR_GL_ACCT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_RAD_PERCENT);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_BR_GL_ACCT, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_CH_DATE);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_BR_GL_ACCT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_BR_GL_ACCT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_BR_GL_ACCT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_BR_GL_ACCT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_BR_GL_ACCT, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_TXT_CHECK_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_GL_CASH_ACC_HOLDER, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_BR_GL_ACCT);
	m_LayoutManager.SetConstraint(IDC_APF_GL_CASH_ACC_HOLDER, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_TXT_BR_GL_ACCT);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_CHK_1099_APPLICABLE, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_DISC_AMT);
	m_LayoutManager.SetConstraint(IDC_APF_CHK_1099_APPLICABLE, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_DTE_DISC_DATE);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_BR_GL_DESC, OX_LMS_TOP, OX_LMT_SAME, 2, IDC_APF_CHK_1099_APPLICABLE);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_BR_GL_DESC, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_LBL_BR_GL_ACCT);
	m_LayoutManager.SetConstraint(IDC_APF_BR_GL_DESC, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_BR_GL_DESC);
	m_LayoutManager.SetConstraint(IDC_APF_BR_GL_DESC, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_BR_GL_DESC);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_TXT_COMMENT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_PRINT_COMMENT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_COMMENT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_CHK_PRINT_COMMENT);

	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_VENDOR_NO, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_CHK_PRINT_COMMENT);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_CC_VENDOR_NO, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_CHK_PRINT_COMMENT);

	m_LayoutManager.SetConstraint(IDC_APF_TXT_CC_VENDOR_NO, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_CC_VENDOR_NO);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_CC_VENDOR_NO, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_CC_VENDOR_NO);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_LBL_EFT_ACCT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_COMMENT);
	m_LayoutManager.SetConstraint(IDC_APF_LBL_EFT_ACCT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_TXT_COMMENT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_EFT_ACCT, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_LBL_EFT_ACCT);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_EFT_ACCT, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_LBL_EFT_ACCT);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_TXT_TRANSACTION, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APF_TXT_NUMBER);
	m_LayoutManager.SetConstraint(IDC_APF_TXT_TRANSACTION, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APF_TXT_NUMBER);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_BTN_PRINTCHECKS, OX_LMS_TOP, OX_LMT_OPPOSITE, 21, IDC_APF_BUTTON_HOLDER);
	m_LayoutManager.SetConstraint(IDC_APF_BTN_PRINTCHECKS, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_BUTTON_HOLDER);

	m_LayoutManager.SetConstraint(IDC_APF_SEP_BOTTOM, OX_LMS_BOTTOM, OX_LMT_SAME, -5);
	m_LayoutManager.SetConstraint(IDC_APF_PPSHEET_HOLDER, OX_LMS_TOP, OX_LMT_OPPOSITE, 15, IDC_APF_BUTTON_HOLDER);
	m_LayoutManager.SetConstraint(IDC_APF_PPSHEET_HOLDER, OX_LMS_BOTTOM, OX_LMT_OPPOSITE, -1, IDC_APF_SEP_BOTTOM);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_SEP_BOTTOM, OX_LMS_LEFT, OX_LMT_SAME, 0, IDC_APF_SEP_TOP);
	m_LayoutManager.SetConstraint(IDC_APF_SEP_BOTTOM, OX_LMS_RIGHT, OX_LMT_SAME, 0, IDC_APF_SEP_TOP);
	m_LayoutManager.RedrawLayout();

	m_LayoutManager.SetConstraint(IDC_APF_PPSHEET_HOLDER2, OX_LMS_TOP, OX_LMT_OPPOSITE, -7, IDC_APF_BTN_PRINTCHECKS);
	m_LayoutManager.SetConstraint(IDC_APF_PPSHEET_HOLDER2, OX_LMS_BOTTOM, OX_LMT_SAME, 0, IDC_APF_PPSHEET_HOLDER);
	m_LayoutManager.RedrawLayout();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::Notify(CCMSMessage& objMessage)
{
	switch (objMessage.GetClassID())
	{
	case ID_CMSMSG_GRIDXMLPARAMS:
	{
		CCMSGridMessage* const pMsg = DYNAMIC_DOWNCAST(CCMSGridMessage, &objMessage);
		ASSERT(pMsg);

		switch (pMsg->GetMessageType())
		{
		case ID_CMSMSG_AP_ENTERBILLS_GETHEADERDATA:
		{
			CCMSMessageAPEnterBillsRequestHeader* const pobjMsg = DYNAMIC_DOWNCAST(CCMSMessageAPEnterBillsRequestHeader, pMsg);
			ASSERT(pobjMsg);
			GetHeaderData(*pobjMsg);
		}
		break;

		case ID_CMSMSG_AP_ENTERBILLS_PREPAID_QUERY:
		{
			CCMSMessageAPEnterBillsPrepaidQuery* const pobjMsg = DYNAMIC_DOWNCAST(CCMSMessageAPEnterBillsPrepaidQuery, pMsg);
			ASSERT(pobjMsg);
			pobjMsg->SetHasPrepaids(m_chkPAID_OUT.GetCheck() == BST_UNCHECKED);
		}
		break;

		case ID_CMSMSG_AP_ENTERBILLS_GOTO_CELL:
		{
			CCMSMessageAPEnterBillsGotoCell* const pobjMsg = DYNAMIC_DOWNCAST(CCMSMessageAPEnterBillsGotoCell, &objMessage);
			ASSERT(pobjMsg);

			//making these static because we want to make sure they exist. because we are doing a post message
			//we don't want these to disappear from the stack before the recipient can access them.
			static APEnterBills::NMGOTOCELL	nmHdr {};
			static NMHDR& nmSup = nmHdr;

			nmHdr.nCol = pobjMsg->GetCol();
			nmHdr.nRow = pobjMsg->GetRow();
			nmSup.code = WM_GOTOCELL;
			nmSup.hwndFrom = GetSafeHwnd();
			nmSup.idFrom = (UINT_PTR)GetDlgCtrlID();

			m_clsPropSheet.PostMessage(WM_NOTIFY, (WPARAM)WM_GOTOCELL, (LPARAM)&nmHdr);
		}
		break;

		case ID_CMSMSG_AP_ENTERBILLS_GIVEFOCUS:
			m_txtNUMBER.PostMessage(WM_SETFOCUS);
			break;
		}
	}
	break;

	case ID_CMSMSG_AP_ENTERBILLS_GIVEFOCUS:
		if (m_hwndFocus) PostMessage(WM_NEXTDLGCTL, (WPARAM)m_hwndFocus, TRUE);
		m_hwndFocus = NULL;
		break;

	case CCMSMaintSaveRecordID:
		// begbert 06-14-2006 1-14701 : When the record is about to be saved, this notifies the grid.
	{
		CCMSMessageAPEnterBillsBeforeSave objSaveMsg;
		m_clsPropSheet.GetDetailPage().GetSubscriber()->Notify(objSaveMsg);
		if (objSaveMsg.CancelSave())
		{
			((CCMSMaintSaveRecord*)&objMessage)->SetCancel(true);

			CCMSMessageAPEnterBillsGotoCell objGotoMsg(objSaveMsg.GetNewRow(), objSaveMsg.GetNewCol());
			m_clsPropSheet.GetDetailPage().GetSubscriber()->Notify(objGotoMsg);

			// Ship off a delayed message, to drag the focus back to the grid after it's taken away.
			CallDelayedMember(&CMFV_APEnterBills::FocusOnGrid, 250);
		}

		__super::Notify(objMessage);
	}
	break;
	// BK 9/28/06 Version 2.5 Feature 8 Print Immediate from Enter Bills make server call when record is deleted
	case CCMSXMLRecordDeletedID:
		OnRecordDeleted();
		break;

	default:
		__super::Notify(objMessage);
		break;
	};
}

//---------------------------------------------------------------------------
// begbert 06-14-2006 1-14701 : Used with the CCMSTimerTaskProcessor to belatedly call a function.
bool CCMSTask<CMFV_APEnterBills, void (CMFV_APEnterBills::*)()>::Execute(ICMSTaskProcessor* pProcessor)
{
	(m_pObj->*m_pMethod)();
	pProcessor->Scheduler->Remove(this);//Forgot to add this. Thanks Sonny.
	return true;
}

//---------------------------------------------------------------------------
// begbert 06-14-2006 1-14701
void CMFV_APEnterBills::FocusOnGrid()
{
	m_clsPropSheet.GetDetailGrid().PostMessageW(WM_SETFOCUS);
}

//---------------------------------------------------------------------------
// begbert 06-14-2006 1-24676
void CMFV_APEnterBills::FocusOnVendorNumber()
{
	//Defect ID 1-24734, PGP(06/23/2006) - Changed to ForceFocus which uses WM_NEXTDLGCTL
	m_txtNUMBER.ForceFocus();
}

//---------------------------------------------------------------------------
// begbert 06-14-2006 1-24676 : Encapsulated this functionality for convenience/simplicity
void CMFV_APEnterBills::CallDelayedMember(void (CMFV_APEnterBills::* pFunc)(), UINT nMilliseconds)
{
	static CCMSTimerTaskProcessor messager;
	CCMSTask<CMFV_APEnterBills, void (CMFV_APEnterBills::*)()> task(this, pFunc);
	messager.Schedule(&task);
	CCMSTimerTaskNotifier* notifier = (CCMSTimerTaskNotifier*)messager.GetNotifier();
	notifier->SetDeltaTime(nMilliseconds);
	notifier->BeginTimer();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::FieldValueCallBack(LPCTSTR lpszField, LPCTSTR lpszValue)
{
	const CString szFieldName(lpszField);
	const CString szFieldValue(lpszValue);
	CCMSMessageAPEnterBillsDisplayColumn objMsg;

	if (szFieldName == _T("strDefaultGLExpenseAccount"))
		TRACE(_T("%s - %s\n"), lpszField, lpszValue);

	else if (szFieldName == _T("strVendorName1"))
		m_txtVENDOR_NAME.SetWindowText(szFieldValue);

	else if (szFieldName == _T("decDiscountPercent"))
	{
		m_dblDiscountCurrencyPercent = _tstof(szFieldValue);
		if (m_dblDiscountCurrencyPercent != 0.0)
		{
			m_rdoDOLLAR.SetCheck(BST_UNCHECKED);
			m_rdoPERCENT.SetCheck(BST_CHECKED);
			m_nrdoDiscType = ePERCENT;

			m_txtDiscountCurrency.SetValue(0.0);
			m_txtDiscountCurrency.ShowWindow(SW_HIDE);
			m_txtDiscountCurrency.EnableWindow(FALSE);

			m_txtDISC_AMT.SetValue(m_dblDiscountCurrencyPercent);
			m_txtDISC_AMT.ShowWindow(SW_SHOWNORMAL);
			m_txtDISC_AMT.EnableWindow(TRUE);
		}
		else
		{
			m_rdoDOLLAR.SetCheck(BST_CHECKED);
			m_rdoPERCENT.SetCheck(BST_UNCHECKED);
			m_nrdoDiscType = eDOLLAR;

			m_dblDiscountCurrencyPercent = 0.0;
			m_txtDISC_AMT.SetValue(0.0);
			m_txtDISC_AMT.ShowWindow(SW_HIDE);
			m_txtDISC_AMT.EnableWindow(FALSE);

			m_txtDiscountCurrency.SetValue(0.0);
			m_txtDiscountCurrency.ShowWindow(SW_SHOWNORMAL);
			m_txtDiscountCurrency.EnableWindow(TRUE);
		}
		// begbert 07-28-2011 1-36236 : The discount fields have been fiddled with;
		//   ensure that the grid columns are coordinated with their new values.
		ShowOrHideDiscountColumns();
	}
	else if (szFieldName == _T("bytDiscountDollarPercentFlag") || szFieldName == _T("curDiscountAmountPercent"))
	{
		if (szFieldName == _T("bytDiscountDollarPercentFlag"))
			m_nrdoDiscType = _tstol(szFieldValue);
		else if (szFieldName == _T("curDiscountAmountPercent"))
			m_dblDiscountCurrencyPercent = _tstof(szFieldValue);

		switch (m_nrdoDiscType)
		{
		case eDOLLAR:
			m_txtDiscountCurrency.SetValue(m_dblDiscountCurrencyPercent);
			m_txtDISC_AMT.SetValue(0.0);
			break;
		case ePERCENT:
			m_txtDISC_AMT.SetValue(m_dblDiscountCurrencyPercent);
			m_txtDiscountCurrency.SetValue(0.0);
			break;
		}

		ShowOrHideDiscountColumns();
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEvent(CCMSSubject* pSubject, UINT uiEvent)
{
	if (pSubject == &m_chkRECURRING && uiEvent == BM_SETCHECK)
	{
		if (m_chkRECURRING.IsPostDeliver() && m_chkRECURRING.GetCheck() == BST_CHECKED)
		{
			GetDlgItem(IDC_APF_LBL_FREQ)->ShowWindow(SW_SHOW);
			m_txtFREQ.ShowWindow(SW_SHOW);
		}
		else
		{
			GetDlgItem(IDC_APF_LBL_FREQ)->ShowWindow(SW_HIDE);
			m_txtFREQ.ShowWindow(SW_HIDE);
		}
	}
	// 1-26362 BK 11/29/06 removed because this breaks regular Immediate checks
	//else if (pSubject == &m_chkCreditCard && uiEvent == BM_SETCHECK)
	//{
	//  if (m_chkCreditCard.IsPostDeliver() ) OnBnClickedApfChkCreditcard();
	//}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEvent(CCMSSubject* pSubject, UINT uiEvent, CCMSMessage& objMsg)
{}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnInitialUpdate()
{
	CreateHiddenFields();
	__super::OnInitialUpdate();
	SetupLayoutManager();
	CreatePropertySheet();											//Create embedded property sheet.
	LoadResources();												//set string to controls
	SetControlProperties();
	InitGrouperControls();
	ResizeParentToFit(FALSE);
	InitAutoFillEdit();
	FillControlMap();

	if (m_clsPropSheet.m_bShowJobCostTab)
	{
		m_clsPropSheet.m_clsJobCost.InitControlsMore(this);	// begbert 10-31-2017 PBI 36450 : Init the Job Cost page.
		m_nPaidPageIndex = 2;								// begbert 11-08-2017 PBI 36450 : Note that the Paid Out page has scooched over to make room.
	}

	SetSystemPrompt();

	m_szTranNumber = "0";

	// 1-35460 BK 3/31/11 when in fund hide fund segment
	m_clsGLCashAccount.BindControl(GetDlgItem(IDC_APF_GL_CASH_ACC_HOLDER), CMS::GetSI()->CompanySettings.IsFund);
	// 1-27766 BK 6/4/07 added if not integrated to BR so bank account and GL account control will retrieve data correctly
	if (!m_bBRIntegrated)
	{
		m_clsGLCashAccount.SetDescriptionWnd(GetDlgItem(IDC_APF_BR_GL_DESC));
		// 1-24920 BK 7/12/06 show GL account description and set flag to not show report interface key description
		m_clsGLCashAccount.CMSSetCompanionControl(GetDlgItem(IDC_APF_BR_GL_DESC));
		//Setup automatic description fetch.
		m_clsGLCashAccount.SetFetchDescription(true);
	}
	m_clsGLCashAccount.UseInterfaceKeyDesc(false);

	//Let account control handle lookup selections.
	m_clsGLCashAccount.SetHandleSelectionFromLookup(true);

	CreateControlButtons();													//Create control buttons

	m_txtCOMMENT.EnableWindow(FALSE);
	m_txtEFT_ACCT.EnableWindow(FALSE);
	m_chkEFTUsed.SetCheck(BST_CHECKED);

	// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
	m_btnPrintChecks.ShowWindow(SW_HIDE);
	ImmediateCheckResize(SW_HIDE, true);

	//m_txtNUMBER.SetFocus();													//set focus
	//m_txtNUMBER.SetSel(0, -1);
	m_txtDiscountCurrency.SetHideCurrencySymbolOnFocus(true);
	m_txtDiscountCurrency.SetHighlightOnSetFocus(true);
	m_txtDiscountCurrency.SetAllowNegatives(false);		// begbert 06-15-2006 1-24485

	m_clsGLAccount.BindControltoGrid(this, IDC_APF_GL_CASH_ACC_HOLDER);
	m_clsGLAccount.ShowWindow(SW_HIDE);
	m_chkRECURRING.ShowWindow(SW_NORMAL);

	//make this form subscribe to messages from the sheet. this will allow the sheet to send messages up to this form so we can query for data on
	//this form. (this form will get the message and will fill the message with the requested data. the sheet will return the message to the requester).
	m_clsPropSheet.GetPublisher()->Subscribe(this);
	Subscribe(m_clsPropSheet.GetSubscriber());
	ChangeMode(MODE_ADD);

	//1-24512 AES need to val at Init for the block period
	SetGL_INV_Dates(true);

	// 1-24766 BK 7/27/06 BK 6/27/06 don't show recurring checkbox if set to Hide in Mod Prefs
	if (si->ModuleSettings.APSettings.RecurringInvoicePrompt == 1)
		m_chkRECURRING.ShowWindow(SW_HIDE);

	//CallDelayedMember(&CMFV_APEnterBills::FocusOnVendorNumber, 250);	// begbert 06-14-2006 1-24676 : ensure that, regardless of all else, the Vendor Number ends up with the focus.
	//Defect ID 1-25044, PGP(07/18/2006) - Corrected the focus issue that caused this - in APEnterBillsLineManager.cpp Line 58.
	m_txtNUMBER.ForceFocus();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetModPrefDefalutsWithFocus()
{
	SetModPrefDefaluts();
	if (m_bBRIntegrated) m_txtBRACCT.SetFocus();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetModPrefDefaluts()
{
	if (m_bBRIntegrated)
	{
		m_txtBRACCT.SetWindowText(si->ModuleSettings.APSettings.BankCode);
		m_txtBRACCT.DoFetch(); // begbert 06-08-2007 1-27829 : Do a fetch immediately so that the bolSuppressAPChecks field starts off correct.
	}
	// 1-24944 BK 7/14/06 also get default account if GL integration is set to ReportOnly
	else if (m_bGLIntegrated || CGBLModuleIntegrationHelper::IsGLReportOnly())
	{
		if (!si->ModuleSettings.APSettings.GLPaidOutCashAccount.IsEmpty())
		{
			m_clsGLCashAccount.SetAccount(si->ModuleSettings.APSettings.GLPaidOutCashAccount, true);
			m_clsGLCashAccount.IsAccountValid();
		}
	}
	if (!m_bBRIntegrated)
		m_txtEFT_ACCT.SetWindowText(si->ModuleSettings.APSettings.EFTAccountCode);

	m_chk1099.SetCheck(BST_UNCHECKED);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::CreateHiddenFields()
{
	m_txt1099Default.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1001);
	m_txtExpAccountDefault.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1002);
	m_txtDefaultCostCenter.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1019);
	m_chkEFTUsed.Create(_T("EFT Used"), WS_CHILD | WS_DISABLED | BS_CHECKBOX, CRect(0, 0, 0, 0), this, 1003);
	m_txtTran.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1004);
	m_txtDueDateCtrl.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1011);
	m_txtDueDateDays.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1012);
	m_txtDiscDateCtrl.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1013);
	m_txtDiscDateDays.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1014);
	m_txtVendorInactive.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1015);
	m_txtAP_Code.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1016);
	//sb  m_txtDiscountAmount.Create(WS_DISABLED,CRect(0,0,0,0),this,1017);
	m_txtExpAccountDescription.Create(WS_DISABLED, CRect(0, 0, 0, 0), this, 1018);
}

//---------------------------------------------------------------------------
//Create the embedded property sheet.
void CMFV_APEnterBills::CreatePropertySheet()
{
	//Set member pointers
	m_clsPropSheet.m_pXML = &m_clsXML;
	m_clsPropSheet.m_pXMLParams = &m_clsXMLParams;
	m_clsPropSheet.m_pLookup = m_pLookup;

	//Create modeless property sheet using global functions.
	CGBLForm::EkCreateEmbeddedPropertySheet(this, &m_clsPropSheet);
	CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsPropSheet, IDC_APF_PPSHEET_HOLDER);		//set the sheet to the bigger static
}

//---------------------------------------------------------------------------
//Creates control buttons, sets properties
void CMFV_APEnterBills::CreateControlButtons()
{
	try
	{
		if (m_dlgCMSControlButtons.BindControl(GetDlgItem(IDC_APF_BUTTON_HOLDER), true))
		{
			m_dlgCMSControlButtons.m_szForm = "AP_INVOICETRANSACTIONHEADER";
			m_dlgCMSControlButtons.m_szModule = "AP";
			m_dlgCMSControlButtons.m_szSQLField = "strVendor";
			m_dlgCMSControlButtons.m_nSQLFieldLength = 50; //Set the length of the edit controls on the Print Codes form.
			m_dlgCMSControlButtons.m_szXMLTable = "Table1";
			m_dlgCMSControlButtons.m_pXML = &m_clsXML;
			m_dlgCMSControlButtons.pstrCommandValues = &strCommandValues;
			m_dlgCMSControlButtons.m_bDontUsePrintCodes = true;
			m_dlgCMSControlButtons.m_szFormTitle = CGBLResources::GetResourceString(IDS_AP_ENTER_BILLS);
			m_dlgCMSControlButtons.m_btnPrint.SetWindowText(CGBLResources::GetResourceString(IDS_PRINT_EDIT_JOURNAL_ENTRY));

			// 1-25586 BK 9/28/06 Print Edit Report Change Request - display different message if no records in batch
			// don't check dirty will handle locally
			m_dlgCMSControlButtons.SetCheckDirtyOnPrint(false);

			m_pXMLParams = new CXMLParams(true);
			m_pXMLKeyInfo = new CXMLParams(true);
			m_pXMLSearchFor = new CXMLParams(true);

			m_dlgCMSControlButtons.m_bAddOnFly = false;
			m_dlgCMSControlButtons.m_bViewForm = false;
			m_pXMLParams->Clear();
			m_pXMLKeyInfo->Clear();
			m_pXMLKeyInfo->SetRoot(_T("KEY_INFORMATION"));

			if (si->ApplicationSettings.MultiBatchMode == 1)
				m_pXMLKeyInfo->MakeParam(_T("strBatchCode"), si->CurrentBatch.BatchCode);
			else
				m_pXMLKeyInfo->MakeParam(_T("strBatchCode"), _T("___"));

			m_pXMLKeyInfo->MakeParam(_T("strLocation"), si->CompanySettings.DefaultLocation);
			m_pXMLKeyInfo->MakeParam(_T("bytBatchType"), si->CurrentBatch.BatchType);

			m_clsXMLParams.AppendXMLParam(m_pXMLKeyInfo);

			m_dlgCMSControlButtons.m_uinLookupID = LKP_AP_INVOICE_HEADER;
			m_dlgCMSControlButtons.m_uinModuleID = IDS_AP_MODULE;
			m_dlgCMSControlButtons.m_pclsParams = &m_clsXMLParams;
			m_clsXMLParams.Clear();
		}
	}
	catch (_com_error& e)
	{
		CGBLForm::HandleError(e);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::InitAutoFillEdit(void)
{
	InitCommonAutoFillEdit();
	m_txtNUMBER.SetFlagSmartFetch(true);
	m_txtNUMBER.SetDataFetchRecord(true);

	m_txtCCVendorNo.SetFlagSmartFetch(true);
	m_txtCCVendorNo.SetDataFetchRecord(false);
	m_txtCCVendorNo.SetFlagHeaderOnly(true);
	m_txtCCVendorNo.SetDataPtrXML(&m_clsCCVendorXML);
	m_clsCCVendorXML.MySetElement(_T("0"), _T("strVendor"), &m_txtCCVendorNo, NULL, STRINGTYPE);
	// 1-26298 BK 11/17/06 disable Add/View buttons
	m_txtCCVendorNo.SetAddonFlyFromLookup(false);
	m_txtCCVendorNo.SetViewFromLookup(false);

	//APCode autofill
	m_txtAP_Code.QuickSetProps(_T("strAPCode"), _T("AP_CODE"), IDS_AP_MODULE, 0);
	m_txtAP_Code.SetDataPtrXML(&m_clsAPCodeXML);
	m_txtAP_Code.SetDataPtrXMLParams(&m_clsXMLParams);
	m_txtAP_Code.SetFlagClearBeforeFetch(true);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::InitCommonAutoFillEdit()
{
	m_bIsLookup = false;
	m_bIsAutofill = true;
	const __int32 nNumControls = 4;

	////Array of Controls being Setup
	CCMSAutoFillEdit* autoFillEditControls[] =
	{
	  &m_txtNUMBER,&m_txtBRACCT,&m_txtFREQ, &m_txtCCVendorNo
	};

	//Lookup Array
	UINT LookupID[] =
	{
	  LKP_AP_VENDOR, LKP_BR_BANK_ACCT_CODE,LKP_AP_FREQUENCYCODES, LKP_AP_CREDIT_CARD_VENDORS

	};

	//Array so Control Knows which Table to get data from
	_TCHAR* TableID[] =
	{
	  _T("AP_VendorMaster"),_T("BR_MasterTable"),_T("CMS_FrequencyCodes"),  _T("AP_VendorMaster")
	};

	//Array that tells the control What Field We are Looking for
	_TCHAR* ParamID[] =
	{
	  _T("strVendor"), _T("strBankAccountCode"),_T("strFrequencyCode"), _T("strVendor")
	};

	//Array of the AutoFillID's being used
	_TCHAR* AutoFillID[] =
	{
	  _T("AP_VENDORMASTER"), _T("BR_MASTERTABLE"),_T("CMS_FREQUENCYCODES.strFrequencyCode.ID_CMS_FREQCODE"), _T("AP_VENDORMASTER.strVendor.CCVENDOR")
	};

	//array that tells the control what static label to underline when the control has focus
	CWnd* WndLblID[] =
	{
	  GetDlgItem(IDC_APF_LBL_NUMBER), GetDlgItem(IDC_APF_LBL_CHECK_NUMBER),GetDlgItem(IDC_APF_LBL_FREQ), GetDlgItem(IDC_APF_LBL_CC_VENDOR_NO)
	};

	for (int i = 0; i < nNumControls; i++)
	{
		autoFillEditControls[i]->SetDataLookupID(LookupID[i]);
		autoFillEditControls[i]->SetDataFormName(TableID[i]);
		autoFillEditControls[i]->SetDataFieldName(ParamID[i]);
		autoFillEditControls[i]->SetWndLabel(WndLblID[i]);
		autoFillEditControls[i]->SetDataAutoFillName(AutoFillID[i]);
		autoFillEditControls[i]->m_bAddOnFly = true;
		autoFillEditControls[i]->m_bViewForm = true;

		autoFillEditControls[i]->SetDataModuleID(IDS_AP_MODULE);
		autoFillEditControls[i]->SetDataModuleName(_T("AP"));

		autoFillEditControls[i]->SetFlagAutoFill(&m_bIsAutofill);
		autoFillEditControls[i]->SetFlagLookup(&m_bIsLookup);

		autoFillEditControls[i]->SetDataPtrXML(&m_clsXML);
		autoFillEditControls[i]->SetDataPtrXMLParams(&m_clsXMLParams);
		autoFillEditControls[i]->SetDataPtrLookup(&m_pLookup);
		autoFillEditControls[i]->SetFlagMode((int*)&m_dlgCMSControlButtons.m_nMode);
	}

	m_txtBRACCT.SetDataModuleID(IDS_BR_MODULE);
	m_txtBRACCT.SetDataModuleName(_T("BR"));
	AdditionalAutoFillSettings();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::AdditionalAutoFillSettings()
{
	m_txtNUMBER.AddCtrlToMap(_T("strAPCode"), &m_txtAP_Code);
	m_txtNUMBER.AddCtrlToMap(_T("strVendorName"), &m_txtVENDOR_NAME);
	m_txtNUMBER.AddCtrlToMap(_T("bolUseEFT"), &m_chkEFTUsed);
	m_txtNUMBER.AddCtrlToMap(_T("bol1099ApplicableFlag"), &m_chk1099);
	m_txtNUMBER.AddCtrlToMap(_T("byt1099Type"), &m_txt1099Default);

	m_txtNUMBER.SetFlagHeaderOnly(true);
	//UT-2868, PGP(08/18/2004) - Form needs to be dirty when typed in vendor number field.
	//m_txtNUMBER.SetFlagAllowDirty(false);
	// 1-25774 BK 10/04/06 don't allow dirty flag on this control
	m_txtNUMBER.SetFlagAllowDirty(false);
	//
	GetExtraFields();											//get extra fields for key values. bol1099ApplicableFlag
	//
	m_txtFREQ.SetDataXMLControlID(_T("0"));
	m_txtFREQ.SetFilterID(_T("IDS_MODULE_ID"));
	m_txtFREQ.SetFilterParams(_T("STRMODULEID"), _T("AP"));
	//
	if (m_bBRIntegrated)
	{
		m_txtBRACCT.SetDataXMLControlID(_T("1"));
		m_txtBRACCT.SetDataFetchRecord(true);
		m_txtBRACCT.SetDataPtrXML(&m_clsBRXML);
		// begbert 06-08-2007 1-27829 : Added the bolSuppressAPChecks field
		m_clsBRXML.MySetElement(_T("1"), _T("strBankAccountCode"), &m_txtBRACCT, 0, STRINGTYPE);
		m_clsBRXML.MySetElement(_T("1"), _T("strAccountDescription"), &m_lblBR_GL_DESC, 0, STATICTYPE);
		m_clsBRXML.MySetElement(_T("1"), _T("bolSuppressAPChecks"), &m_wrapSuppressAPChecks, NULL, FUNCCALLWRAPPERTYPE);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::GetExtraFields()
{
	UpdateData();
	//Remove all old values

	m_strExtraFieldsFreq.RemoveAll();
	m_strExtraFieldsFreq.Add(_T("strModule"));
	m_strExtraFieldsFreq.Add(si->ApplicationSettings.ModuleStringID);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::FillControlMap()
{
	//bolAllocationPercent
	//strLocation
	//bytBatchType
	//strBatchCode
	//intTransactionNumber
	m_clsXML.MySetElement(_T("0"), _T("intTransactionNumber"), &m_txtTRANSACTION, NULL, STATICTYPE);
	//strVendor
	m_clsXML.MySetElement(_T("0"), _T("strVendor"), &m_txtNUMBER, NULL, STRINGTYPE);

	m_clsXML.MySetElement(_T("0"), _T("bolCCVendorUsed"), &m_chkCreditCard, NULL, CHECKTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strCCVendorReferenceNo"), &m_txtCCReferenceNo, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strCCVendorNo"), &m_txtCCVendorNo, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("dteCCVendorPaymentDate"), &m_dteCCPaymentDate, NULL, CMSDATETYPE);

	//strInvoiceNumber
	m_clsXML.MySetElement(_T("0"), _T("strInvoiceNumber"), &m_txtINVOICE, NULL, STRINGTYPE);
	//dteInvoiceDate
	m_clsXML.MySetElement(_T("0"), _T("dteInvoiceDate"), &m_dteINV_DATE, NULL, CMSDATETYPE);
	//strCheckNumber
	m_clsXML.MySetElement(_T("0"), _T("strCheckNumber"), &m_txtCHECK_NUMBER, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strPONumber"), &m_txtPO_DESC, NULL, STRINGTYPE);
	//strAddress1-5
	m_clsXML.MySetElement(_T("0"), _T("strAddress1"), &m_clsPropSheet.m_clsPaidOut.m_txtLine1, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strAddress2"), &m_clsPropSheet.m_clsPaidOut.m_txtLine2, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strAddress3"), &m_clsPropSheet.m_clsPaidOut.m_txtLine3, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strAddress4"), &m_clsPropSheet.m_clsPaidOut.m_txtLine4, NULL, STRINGTYPE);
	//bolPaidOutFlag
	m_clsXML.MySetElement(_T("0"), _T("bolPaidOutFlag"), &m_chkPAID_OUT, NULL, CHECKTYPE);
	//bolImmediateInvoiceFlag
	m_clsXML.MySetElement(_T("0"), _T("bolImmediateInvoiceFlag"), &m_chkIMMEDIATE, NULL, CHECKTYPE);
	//bytDueDateControl
	m_clsXML.MySetElement(_T("0"), _T("bytDueDateControl"), &m_txtDueDateCtrl, NULL, STATIC_NUMBERTYPE);
	//intDueDateDays
	m_clsXML.MySetElement(_T("0"), _T("intDueDateDays"), &m_txtDueDateDays, NULL, STATIC_NUMBERTYPE);
	//bytDiscountDueDateControl
	//intDiscountDays
	m_clsXML.MySetElement(_T("0"), _T("intDiscountDays"), &m_txtDiscDateDays, NULL, STATIC_NUMBERTYPE);
	//intPurchaseLines
	//intReturnLines
	//intTotalDetailLines
	//bytCheckStatus
	m_clsXML.MySetElement(_T("0"), _T("bytCheckStatus"), &m_chkPRINT_CHECK, NULL, CHECKTYPE);
	//dteDueDate
	m_clsXML.MySetElement(_T("0"), _T("dteDueDate"), &m_dteDUE_DATE, NULL, CMSDATETYPE);
	//dteDiscountDueDate
	m_clsXML.MySetElement(_T("0"), _T("dteDiscountDueDate"), &m_dteDISC_DATE, NULL, CMSDATETYPE);
	//dteCheckDate
	m_clsXML.MySetElement(_T("0"), _T("dteCheckDate"), &m_dteCH_DATE, NULL, CMSDATETYPE);
	//dteGLDate
	m_clsXML.MySetElement(_T("0"), _T("dteGLDate"), &m_dteGL_DATE, NULL, CMSDATETYPE);
	//curDiscountAmountPercent
	//sb m_clsXML.MySetElement(_T("0"),_T("curDiscountAmountPercent"),&m_txtDiscountAmount,NULL,STATIC_NUMBERTYPE);
	//curTotalPurchaseAmount
	//curTotalReturnAmount
	//curTotalLandingAmount
	// 1-27766 BK 6/4/07 added map id so bank account and GL account control will retrieve data correctly
	m_clsXML.MySetElement(_T("0"), _T("strBRBankCode"), &m_txtBRACCT, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strDescription"), &m_lblBR_GL_DESC, NULL, STATICTYPE);
	m_clsXML.MySetElement(_T("1"), _T("strBRBankCode"), &m_txtBRACCT, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("1"), _T("strAccountDescription"), &m_lblBR_GL_DESC, NULL, STATICTYPE);

	//strGLCashAccount
	m_clsXML.MySetElement(_T("0"), _T("strGLCashAccount"), &m_clsGLCashAccount, NULL, ACCOUNTTYPE);//strGLCashAccount strDefaultGLExpenseAccount
	//strFrequencyCode
	m_clsXML.MySetElement(_T("0"), _T("strFrequencyCode"), &m_txtFREQ, NULL, STRINGTYPE);
	////strVendorName
	//m_clsXML.MySetElement(_T("0"),_T("strVendorName"),&m_txtVENDOR_NAME , NULL, STATICTYPE) ;
	//bytDiscountDollarPercentFlag
	m_clsXML.MySetElement(_T("0"), _T("bytDiscountDollarPercentFlag"), &m_clsGrouperType, 0, GROUPTYPE);
	////strTranNotes
	//m_clsXML.MySetElement(_T("0"),_T("strTranNotes"),&m_clsPropSheet.m_clsNotesPage2.m_rtxNotes,NULL,RTXEDITTYPE) ;
	//strAPCode
	//intEFTTransaction
	m_clsXML.MySetElement(_T("0"), _T("intEFTTransaction"), &m_chkELECTRONIC, NULL, CHECKTYPE);
	//strEFTAccountCode
	m_clsXML.MySetElement(_T("0"), _T("strEFTAccountCode"), &m_txtEFT_ACCT, NULL, STRINGTYPE);						//for button get records
	//bol1099Flag
	//1-24520 AES using the wrong field string column name.
	//m_clsXML.MySetElement(_T("0"),_T("bol1099ApplicableFlag"),&m_chk1099, NULL, CHECKTYPE) ;
	m_clsXML.MySetElement(_T("0"), _T("bol1099Flag"), &m_chk1099, NULL, CHECKTYPE);
	//strCheckComment
	m_clsXML.MySetElement(_T("0"), _T("strCheckComment"), &m_txtCOMMENT, NULL, STRINGTYPE);
	//bolCheckCommentFlag
	m_clsXML.MySetElement(_T("0"), _T("bolCheckCommentFlag"), &m_chkPRINT_COMMENT, NULL, CHECKTYPE);

	//sb - don't know where these are mapping to; maybe for lookups(?)
	//Need to have these in main XML's control map so that enable/disable and fetch/clear would
	//work for these controls as well. These controls appear in the main xml's map and
	//the vendor xml's map. PGP(08/19/2004)
	// 1-26302 BK 11/28/06 changed bogus to correct column name so vendor name will be displayed when tran is edited
	m_clsXML.MySetElement(_T("0"), _T("strVendorName"), &m_txtVENDOR_NAME, NULL, STATICTYPE);
	//m_clsXML.MySetElement(_T("0"), _T("bogus"), &m_txtVENDOR_NAME, NULL, STATICTYPE) ;		//added this control to the map so that the control will be cleared. used to be registered as strVendorName
	m_clsXML.MySetElement(_T("0"), _T("curAmountDue"), &m_txtBALANCE, NULL, STATIC_CURRENCYTYPE);				//for button get records
	//	m_clsXML.MySetElement(_T("0"),_T("bytDiscountType"),&m_clsGrouperType, 0, GROUPTYPE );
	//1-24566 AES Causing the default 1099 to set in the grid.
	// begbert 08-29-2013 Bug 4932 : uncommented the bytVendor1099Type line.
	m_clsXML.MySetElement(_T("0"), _T("bytVendor1099Type"), &m_txt1099Default, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strDefaultGLExpenseAccount"), &m_txtExpAccountDefault, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strCostCenter"), &m_txtDefaultCostCenter, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("strDefaultGLExpense"), &m_txtExpAccountDescription, NULL, STRINGTYPE);
	m_clsXML.MySetElement(_T("0"), _T("bolUseEFT"), &m_chkEFTUsed, NULL, CHECKTYPE);
	m_clsXML.MySetElement(_T("0"), _T("bytStatus"), &m_txtVendorInactive, NULL, STRINGTYPE);//for button get records
	m_clsXML.MySetElement(_T("0"), _T("bytDiscountType"), &m_txtDiscDateCtrl, NULL, STATIC_NUMBERTYPE);
	m_clsXML.MySetElement(_T("0"), _T("chkRECURRIN"), &m_chkRECURRING, NULL, CHECKTYPE);
	//sb 	m_clsVendorXML.MySetElement(_T("0"), _T("bolVendor1099Flag"), &m_chk1099, NULL, CHECKTYPE) ;
	m_clsXML.MySetElement(_T("0"), _T("decDiscountPercent"), &m_txtDISC_AMT, NULL, OX_NUMERIC_TYPE);
	m_clsXML.MySetElement(_T("0"), _T("decDiscountAmount"), &m_txtDiscountCurrency, NULL, OXCURRENCYTYPE);
	// BK 6/1/07 removed were preventing bank acct/desc with tran is recalled
	// m_clsXML.MySetElement(_T("0"),_T("strBR_GL_Desc"),&m_lblBR_GL_DESC, NULL, STATICTYPE);
	// m_clsXML.MySetElement(_T("0"),_T("strBankAccountCode"), &m_txtBRACCT, NULL,STRINGTYPE) ;


	//Separate XML to fetch vendor
	FillControlMapForAddModeVendor();
	FillControlMapForViewModeVendor();
	//Separate XML to fetch APCode.
	FillControlMapForAPCode();

	m_clsPropSheet.FillControlMap(m_clsXML);

	//m_clsXML.MySetElement(_T("0"),_T("strNotes"),&m_clsPropSheet.m_clsNotesPage.m_rtxNotes,NULL,RTXEDITTYPE) ;//strInvoiceNotes

	//need called back on vendor lookup so we can switch the dollar/percent controls based on the vendor discount. See CMFV_APEnterBills::FieldValueCallBack
	m_clsXML.RegisterDataCallBackProvider(this);
}

//---------------------------------------------------------------------------
//PGP(08/19/2004) - XML used in vendor text control.
void CMFV_APEnterBills::FillControlMapForAddModeVendor()
{
	//Vendor Number
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strVendor"), &m_txtNUMBER, NULL, STRINGTYPE);
	//Vendor name
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strVendorName"), &m_txtVENDOR_NAME, NULL, STATICTYPE);
	//Vendor Balance.
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("curAmountDue"), &m_txtBALANCE, NULL, STATIC_CURRENCYTYPE);
	//APCode
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strAPCode"), &m_txtAP_Code, NULL, STRINGTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bytDiscountType"), &m_clsGrouperType, 0, GROUPTYPE);
	//m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bol1099Flag"), &m_chk1099, NULL, CHECKTYPE) ;
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bol1099ApplicableFlag"), &m_chk1099, NULL, CHECKTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("byt1099Type"), &m_txt1099Default, NULL, STRINGTYPE);
	//1-24566 AES Causing the default 1099 to set in the grid.
	//m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bytVendor1099Type"), &m_txt1099Default, NULL, STRINGTYPE) ;
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strDefaultGLExpenseAccount"), &m_txtExpAccountDefault, NULL, STRINGTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strCostCenter"), &m_txtDefaultCostCenter, NULL, STRINGTYPE);
	//	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strDefaultGLExpenseAccount"), &m_clsGLCashAccount, NULL, STRINGTYPE) ;
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strDefaultGLExpense"), &m_txtExpAccountDescription, NULL, STRINGTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bolUseEFT"), &m_chkEFTUsed, NULL, CHECKTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bytStatus"), &m_txtVendorInactive, NULL, STRINGTYPE);
	// 6/1/07 BK need bank acct desc
	if (!m_bBRIntegrated)
		m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strAccountDescription"), &m_lblBR_GL_DESC, NULL, STATICTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bytDiscountType"), &m_txtDiscDateCtrl, NULL, STATIC_NUMBERTYPE);
	// 1-29389 BK 4/2/08 added code to fill control with data
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("bytDueDateControl"), &m_txtDueDateCtrl, NULL, STATIC_NUMBERTYPE);

	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("chkRECURRIN"), &m_chkRECURRING, NULL, CHECKTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("decDiscountPercent"), &m_txtDISC_AMT, NULL, OX_NUMERIC_TYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("decDiscountAmount"), &m_txtDiscountCurrency, NULL, OXCURRENCYTYPE);
	//m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strBR_GL_Desc"), &m_lblBR_GL_DESC, NULL, STATICTYPE) ;
	// BK 6/1/07 m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strBankAccountCode"), &m_txtBRACCT, NULL, STRINGTYPE) ;
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("strNotes"), &m_clsPropSheet.m_clsNotesPage.m_rtxNotes, NULL, RTXEDITTYPE);
	//1-24507 AES need to set the discount date and due date.
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("intDiscountDays"), &m_txtDiscDateDays, NULL, STRINGTYPE);
	m_clsAddModeVendorXML.MySetElement(_T("0"), _T("intDueDateDays"), &m_txtDueDateDays, NULL, STRINGTYPE);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::FillControlMapForViewModeVendor()
{
	//Vendor Number
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("strVendor"), &m_txtNUMBER, NULL, STRINGTYPE);
	//Vendor name
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("strVendorName"), &m_txtVENDOR_NAME, NULL, STATICTYPE);
	//Vendor Balance.
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("curAmountDue"), &m_txtBALANCE, NULL, STATIC_CURRENCYTYPE);
	//APCode
	m_clsViewModeVendorXML.MySetElement(_T("0"), _T("strAPCode"), &m_txtAP_Code, NULL, STRINGTYPE);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::FillControlMapForAPCode()
{
	m_clsAPCodeXML.MySetElement(_T("0"), _T("strAPCode"), &m_txtAP_Code, NULL, STRINGTYPE);
	m_clsAPCodeXML.MySetElement(_T("0"), _T("strBRBankCode"), &m_txtBRACCT, NULL, STRINGTYPE);
	m_clsAPCodeXML.MySetElement(_T("0"), _T("strGLCashAccount"), &m_clsGLCashAccount, NULL, ACCOUNTTYPE);
}

//---------------------------------------------------------------------------
/*********************************************************
Function    LoadResources
Type        Homemade Member Function
Purpose     Used to load the resource strings/images from the
resource file
Parameters  void
Returns     void
Author      Jason K Cicero
Date        28 Nov 2003
***********************************************************/
void CMFV_APEnterBills::LoadResources()
{
	CGBLForm::SetFormTitle(this, CGBLResources::GetResourceString(IDS_AP_CAP_ENTERBILL));
	m_icoTop.SetIcon(si->Drawing.Icons.APEnterBills());//set top icon
	SetResourceText(IDC_APF_TOPHEADER, IDS_AP_LBLTOP_ENTERBILL);

	SetResourceText(IDC_APF_CHK_1099_APPLICABLE, IDS_AP_1099_APPLICABLE);
	SetResourceText(IDC_APF_CHK_ELECTRONIC, IDS_AP_ELECTRONIC);
	SetResourceText(IDC_APF_CHK_IMMEDIATE, IDS_AP_IMMEDIATE_RPT);//Defect ID 1-14338, PGP(04/28/2006)
	SetResourceText(IDC_APF_CHK_PAID_OUT, IDS_CT_PAID_OUT);//Defect ID 1-14338, PGP(04/28/2006)
	SetResourceText(IDC_APF_CHK_PRINT_CHECK, IDS_PRINT_CHECK);//Defect ID 1-14338, PGP(04/28/2006)
	SetResourceText(IDC_APF_CHK_PRINT_COMMENT, IDS_PRINT_COMMENT);
	SetResourceText(IDC_APF_CHK_RECURRING, IDS_CTRL_RECURRING);//Defect ID 1-14338, PGP(04/28/2006)
	SetResourceText(IDC_APF_LBL_BALANCE, IDS_AP_VENDORBAL);
	SetResourceText(IDC_APF_LBL_CC_VENDOR_NO, IDS_CC_VENDOR_NO);

	//Check Integration BR GL or NONE!
	if (m_bBRIntegrated)
	{
		SetResourceText(IDC_APF_LBL_BR_GL_ACCT, IDS_BRBANK_ACCOUNT);
		SetResourceText(IDC_APF_LBL_BR_GL_DESC, IDS_AP_BRDESC);
	}
	else
	{
		SetResourceText(IDC_APF_LBL_BR_GL_ACCT, IDS_GL_CASHACCOUNT);
		SetResourceText(IDC_APF_LBL_BR_GL_DESC, IDS_AP_GLDESC);
	}

	SetResourceText(IDC_APF_LBL_CH_DATE, IDS_AP_CHDATE);
	SetResourceText(IDC_APF_LBL_CHECK_NUMBER, IDS_AP_CHECKNO);
	SetResourceText(IDC_APF_LBL_DISC_AMT, IDS_DISC_AMOUNT);
	SetResourceText(IDC_APF_LBL_DISC_DATE, IDS_AP_DISCDATE);
	SetResourceText(IDC_APF_LBL_DISC_TYPE, IDS_AP_DESCTYPE);
	SetResourceText(IDC_APF_LBL_DUE_DATE, IDS_AP_DUE_DATE);
	SetResourceText(IDC_APF_LBL_EFT_ACCT, IDS_AP_EFT_ACCOUNT_CODE);
	SetResourceText(IDC_APF_LBL_FREQ, IDS_FREQUENCY);
	SetResourceText(IDC_APF_LBL_GL_DATE, IDS_AP_GL_DATE);
	SetResourceText(IDC_APF_LBL_INV_DATE, IDS_AP_INV_DATE);
	SetResourceText(IDC_APF_LBL_INVOICE, IDS_INVOICE);
	SetResourceText(IDC_APF_LBL_NUMBER, IDS_AP_VENDORNO);
	SetResourceText(IDC_APF_LBL_PO_DESC, IDS_AP_PODESC);
	SetResourceText(IDC_APF_LBL_VENDOR_NAME, IDS_AP_VENDORNAME);
	SetResourceText(IDC_APF_RAD_DOLLAR, IDS_DOLLAR);
	SetResourceText(IDC_APF_RAD_PERCENT, IDS_PERCENT);
	SetResourceText(IDC_APF_CHK_CREDITCARD, IDS_CREDIT_CARD);
	SetResourceText(IDC_APF_LBL_CC_REFERENCE_NO, IDS_CC_REFERENCE_NO);
	SetResourceText(IDC_APF_LBL_CC_PAYMENT_DATE, IDS_PAYMENT_DATE);

	// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
	m_btnPrintChecks.SetCaption(IDS_PRINTCHECKS);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetControlProperties()
{
	m_txtNUMBER.SetLimitText(CMFV_APEnterBills::VendorLength);
	m_txtCCVendorNo.SetLimitText(CMFV_APEnterBills::VendorLength);
	m_txtCCReferenceNo.SetLimitText(CMFV_APEnterBills::CCReferenceLength);
	m_txtCCReferenceNo.ModifyStyle(0, ES_UPPERCASE);
	m_txtINVOICE.SetLimitText(CMFV_APEnterBills::InvoiceLength);
	m_txtPO_DESC.SetLimitText(CMFV_APEnterBills::POLength);
	m_txtCHECK_NUMBER.SetLimitText(CMFV_APEnterBills::CheckNoLength);
	m_txtEFT_ACCT.SetLimitText(CMFV_APEnterBills::EFTAcctCodeLength);
	m_txtCOMMENT.SetLimitText(CMFV_APEnterBills::CheckCommentLength);
	m_txtFREQ.SetLimitText(CMFV_APEnterBills::FrequencyCodeLength);
	m_txtDiscountCurrency.SetDecimalDigitCount(CMFV_APEnterBills::DiscAmtDigitLength);
	m_txtDiscountCurrency.m_bHideCurrencyOnFocus = false;
	m_txtDISC_AMT.SetDecimalDigitCount(3);
	m_txtDISC_AMT.SetFractionalDigitCount(4);
	m_txtDISC_AMT.SetZeroDefault(true);
	m_txtDISC_AMT.m_bNoNegativeNumber = true;
	m_txtDISC_AMT.SetPositiveFormat(_T("1.1%"));

	m_dteCCPaymentDate.SetMinDate(&CMS::GetSI()->FiscalCalendar.StartDate);
	m_dteCCPaymentDate.SetMaxDate(&CMS::GetSI()->FiscalCalendar.EndDate);

	SetCheckBoxesInitialState();
}

//---------------------------------------------------------------------------
//Initialize Grouper class for Radio buttons,
//enables XML data transfer and enable/disable
void CMFV_APEnterBills::InitGrouperControls()
{
	m_rdoDOLLAR.SetRadioValue(0);
	m_rdoPERCENT.SetRadioValue(1);

	//Form arrays for grouper and controls within grouper.
	//as initialization is the same for both sets
	m_clsGrouperType.SetGroupType(CCMSGrouper::INT_GROUP);
	m_clsGrouperType.SetParentWindow(this);
	//Add all radio button controls to grouper
	m_clsGrouperType.AddControl(IDC_APF_RAD_DOLLAR);
	m_clsGrouperType.AddControl(IDC_APF_RAD_PERCENT);
	//Initialize the default selection
	m_clsGrouperType.InitDefault(0, _T(""));
	//Set the default selection
	m_clsGrouperType.SetDefault();
}

//---------------------------------------------------------------------------
//this method is used to set the properties of the check box on this dialog
//the 3 system values are
//Prompt			show and set tab stop
//Hide				do not show
//Display but skip	show and skip tab stop
//the 3 controls are Immediate/Electronic/Paid Out/Recurring
void CMFV_APEnterBills::SetSystemPrompt()
{
	const __int32 nNumControls = 4;

	CWnd* const OXCoolButton[nNumControls] =						//checkbox controls Immediate/Paid Out/Recurring
	{
	  &m_chkIMMEDIATE,&m_chkELECTRONIC,&m_chkPAID_OUT,&m_chkRECURRING				//set the control refs
	};

	//Lookup Array
	const short nSystemPromptValue[nNumControls] =						//values save in system settings
	{
	  si->ModuleSettings.APSettings.ImmediateCheckInvoicePrompt,	//Immediate
	  si->ModuleSettings.APSettings.ImmediateCheckInvoicePrompt,	//Electronic uses Immediate setting
	  si->ModuleSettings.APSettings.PaidOutInvoicePrompt,			//Paid Out
	  si->ModuleSettings.APSettings.RecurringInvoicePrompt		//Recurring
	};

	for (int i = 0; i < nNumControls; i++)
	{								//loop through and set the control properties
		switch (nSystemPromptValue[i])
		{
		case 0:													//prompt
			OXCoolButton[i]->ModifyStyle(0, WS_VISIBLE | WS_TABSTOP);
			break;
		case 1:													//hide
			OXCoolButton[i]->ModifyStyle(WS_VISIBLE, 0);
			break;
		case 2:													//display and skip
			OXCoolButton[i]->ModifyStyle(WS_TABSTOP, WS_VISIBLE);
			break;
		}
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetDatesFromVendor()
{
	CString szValue = _T("0");
	m_txtDueDateCtrl.GetWindowText(szValue);
	m_nDueDateCtrl = _tstoi(szValue);
	szValue = _T("0");
	m_txtDueDateDays.GetWindowText(szValue);
	m_nDueDateDays = _tstoi(szValue);
	szValue = _T("0");
	m_txtDiscDateCtrl.GetWindowText(szValue);
	m_nDiscDateCtrl = _tstoi(szValue);
	szValue = _T("0");
	m_txtDiscDateDays.GetWindowText(szValue);
	m_nDiscDateDays = _tstoi(szValue);

	//  if(m_nDueDateDays > 0)
	SetDisc_DueDates(&m_dteDUE_DATE, m_nDueDateCtrl, m_nDueDateDays);

	//  if(m_nDiscDateDays > 0)
	SetDisc_DueDates(&m_dteDISC_DATE, m_nDiscDateCtrl, m_nDiscDateDays);
}

//---------------------------------------------------------------------------
//1-24512 AES need to val at Init for the block period
void CMFV_APEnterBills::SetGL_INV_Dates(bool bLoading)
{
	CSimpleDate dteInvoiceDate(m_dteINV_DATE.GetDateString());														//format it
	CSimpleDate dteGL_Date(m_dteGL_DATE.GetDateString());
	CSimpleDate dteBlock(si->FiscalCalendar.BlockDate.Format(VAR_DATEVALUEONLY));
	dteBlock.AddDays(1);
	COleDateTime dteOleSetDate(dteBlock.GetYear(), dteBlock.GetMonth(), dteBlock.GetDay(), 0, 0, 0);
	if (bLoading)
	{
		m_dteINV_DATE.SetRange(&dteOleSetDate, &si->FiscalCalendar.EndDate);
		m_dteINV_DATE.SetDefaultDate(dteOleSetDate);
		m_dteGL_DATE.SetRange(&dteOleSetDate, &si->FiscalCalendar.EndDate);
		m_dteGL_DATE.SetDefaultDate(dteOleSetDate);
	}
	if (dteInvoiceDate.GetJulianDate() <= dteBlock.GetJulianDate())
		m_dteINV_DATE.SetDate(dteOleSetDate);

	if (dteGL_Date.GetJulianDate() <= dteBlock.GetJulianDate())
		m_dteGL_DATE.SetDate(dteOleSetDate);

	// begbert 03-19-2020 PBI 30522 : Added this to track whether the GL date should be changed too
	m_PrevInvoiceDate = m_dteINV_DATE.GetDateString();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnInvoiceDateChange()
{
	// begbert 04-24-2020 PBI 30522 : Don't do anything if the calendar is showing, since the date isn't final.
	if (m_dteINV_DATE.MonthCalShowing()) return;

	//SetGL_INV_Dates(false);
  //  if(m_nDueDateDays>0)
	SetDisc_DueDates(&m_dteDUE_DATE, m_nDueDateCtrl, m_nDueDateDays);

	//  if(m_nDiscDateDays>0)
	SetDisc_DueDates(&m_dteDISC_DATE, m_nDiscDateCtrl, m_nDiscDateDays);

	//InTimeTec: 11/25/2013 : TKG : Bug 7559: D_AP_Enter Bills Invoice Date does not automatically change the GL date
	// IF the invoice date change then GL Date is also change
	CSimpleDate dteInvoiceDate(m_dteINV_DATE.GetDateString());
	COleDateTime dteOleSetDate(dteInvoiceDate.GetYear(), dteInvoiceDate.GetMonth(), dteInvoiceDate.GetDay(), 0, 0, 1);

	// begbert 03-19-2020 PBI 30522 : If the GL Date was the same as the invoice date before the change,
	//   then update the GL Date so that it will remain the same as the invoice date after the change.
	//   We wait until the given date is valid before performing the check, though.
	if (!dteOleSetDate.GetStatus() == COleDateTime::invalid)
	{
		CSimpleDate dteGLDate(m_dteGL_DATE.GetDateString());
		if (dteGLDate == m_PrevInvoiceDate)
			m_dteGL_DATE.SetDate(dteOleSetDate);

		m_PrevInvoiceDate = dteInvoiceDate;
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetDisc_DueDates(CCMSDateCtrl* pDateCtrl, int nCtrlType, int nDays)
{
	UpdateData();
	int month = 0;

	CSimpleDate dteInvoiceDate(m_dteINV_DATE.GetDateString());														//format it
	COleDateTime dteOleSetDate(dteInvoiceDate.GetYear(), dteInvoiceDate.GetMonth(), dteInvoiceDate.GetDay(), 0, 0, 1);
	COleDateTime dteOleEndDate(dteInvoiceDate.GetYear(), dteInvoiceDate.GetMonth(), 1, 0, 0, 1);
	CSimpleDate dteEndOfMonthDate(dteOleEndDate.Format(VAR_DATEVALUEONLY));
	dteEndOfMonthDate.AddMonths(1);
	dteEndOfMonthDate.SubtractDays(1);

	// begbert 01-06-2009 1-33999 : If the invoice date is a bad date
	//   then nothing in here is going to work.  Bail.
	if (dteOleSetDate.GetStatus() != COleDateTime::valid)
		return;

	switch (nCtrlType)
	{
	case eDAYS_FROM_INVOICE:
		dteInvoiceDate.AddDays(nDays);
		dteOleSetDate.SetDate(dteInvoiceDate.GetYear(), dteInvoiceDate.GetMonth(), dteInvoiceDate.GetDay());
		pDateCtrl->SetDate(dteOleSetDate);
		break;
	case eDAY_OF_MONTH:
		if (nDays < dteInvoiceDate.GetDay()) dteInvoiceDate.AddMonths(1);
		while (dteOleSetDate.SetDate(dteInvoiceDate.GetYear(), dteInvoiceDate.GetMonth(), nDays) != 0)	//Change the day of the month to the discount day
			nDays--;	// begbert 03-04-2009 1-32188 : If the month is too short, pull the day set until it's within the month.
		pDateCtrl->SetDate(dteOleSetDate);
		break;
	case eDAYS_AFTER_END:
		dteEndOfMonthDate.AddDays(nDays);
		month = dteEndOfMonthDate.GetMonth();
		dteOleSetDate.SetDate(dteEndOfMonthDate.GetYear(), dteEndOfMonthDate.GetMonth(), dteEndOfMonthDate.GetDay());
		pDateCtrl->SetDate(dteOleSetDate);
		break;
	case eDAYS_BEFORE_END:
		// 1-29581 BK 4/23/08 changed to nDays-1 to match 16bit
		// dteEndOfMonthDate.SubtractDays(nDays);
		dteEndOfMonthDate.SubtractDays(nDays - 1);
		dteOleSetDate.SetDate(dteEndOfMonthDate.GetYear(), dteEndOfMonthDate.GetMonth(), dteEndOfMonthDate.GetDay());
		if (dteInvoiceDate.GetDay() >= dteEndOfMonthDate.GetDay())
		{
			// 1-29581 BK 4/23/08 first date was calculated than if date was earlier than invoice date 1 month was added
			// this can't work because days have different number of days - first need to get the first day of the next month then deduct the days
			//dteEndOfMonthDate.AddMonths(1);
			dteEndOfMonthDate.AddMonths(2);
			dteEndOfMonthDate.SetDay(1);
			dteEndOfMonthDate.SubtractDays(nDays);

			dteOleSetDate.SetDate(dteEndOfMonthDate.GetYear(), dteEndOfMonthDate.GetMonth(), dteEndOfMonthDate.GetDay());	//Change the day of the month to the discount day
		}
		pDateCtrl->SetDate(dteOleSetDate);
		break;
	}
}

//---------------------------------------------------------------------------
CString	CMFV_APEnterBills::Convert1099(const CString& szType)
{
	CString szNewType(_T(""));

	int nType = _tstoi(szType);
	m_n1099 = nType;
	switch (nType)
	{
	case 0:
		szNewType = CGBLResources::GetResourceString(IDS_AP_NON_1099_PAYMENTS);		//"Non 1099 Payments"
		break;
	case 1:
		szNewType = CGBLResources::GetResourceString(IDS_AP_RENTS);					//"Rents"
		break;
	case 2:
		szNewType = CGBLResources::GetResourceString(IDS_AP_ROYALTIES);				//"Royalties"
		break;
	case 3:
		szNewType = CGBLResources::GetResourceString(IDS_AP_OTHER_INCOME);				//"Other Income"
		break;
	case 4:
		szNewType = CGBLResources::GetResourceString(IDS_AP_FED_INCOME_TAX_WITHHELD);	//"Fed. Income Tax Withheld"
		break;
	case 5:
		szNewType = CGBLResources::GetResourceString(IDS_AP_FISHING_BOAT_PROCEEDS);	//"Fishing Boat Proceeds"
		break;
	case 6:
		szNewType = CGBLResources::GetResourceString(IDS_AP_MEDICAL_HEALTH_PAYMENTS);	//"Medical/Health Payments"
		break;
	case 7:
		szNewType = CGBLResources::GetResourceString(IDS_AP_NON_EMPLOYEE_COMPENSATION);	//"NonEmployee Compensation"
		break;
	case 8:
		szNewType = CGBLResources::GetResourceString(IDS_AP_SUBSTITUTE_PAYMENTS);		//"Substitute Payments"
		break;
	case 9:
		szNewType = CGBLResources::GetResourceString(IDS_AP_CROP_INSURANCE_PROCEEDS);	//"Crop Insurance Proceeds"
		break;
	case 10:
		szNewType = CGBLResources::GetResourceString(IDS_AP_EXCESS_GOLDEN_PARACHUTE);	//"Excess Golden Parachute"
		break;
	case 11:
		szNewType = CGBLResources::GetResourceString(IDS_AP_GROSS_PROCEEDS_TO_ATTORNEY);
		break;
	case 12:
		szNewType = CGBLResources::GetResourceString(IDS_AP_SECTION_409A_DEFERRALS);
		break;
	case 13:
		//RCG - 11/17/2020 - PBI 56395 - Section 409A Income was renamed for 2020
		szNewType = CGBLResources::GetResourceString(IDS_AP_NONQUALIFIED_DEFERRED_COMPENSATION);
		break;
	case 14:
		//AR - 11/30/2021 PBI 59015 - Added Fish Purchased for Resale for 2021
		szNewType = CGBLResources::GetResourceString(IDS_AP_FISH_PURCHASED_FOR_RESALE);
		break;
	default:
		szNewType = CGBLResources::GetResourceString(IDS_NONE);
		break;
	}
	return szNewType;
}

//---------------------------------------------------------------------------
// 1-26314 BK 11/29/06 re-wrote paid out code
void CMFV_APEnterBills::OnBnClickedApfChkPaidOut()
{
	const bool bPaidOut = m_chkPAID_OUT.GetCheck() == BST_CHECKED;

	// Paid Out was unchecked so reset screen display and exit
	if (!bPaidOut)
	{
		// begbert 05-29-2009 1-32664 : Uncheck the Print Check box so that the Print Check button will disappear.
		m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);
		DisplayPaidOutScreen(FALSE);
		PostMessage(WM_NEXTDLGCTL, (WPARAM)m_txtNUMBER.GetSafeHwnd(), TRUE);
		return;
	}

	// Paid Out was checked display messages if grid contains futures or prepaids
	UpdateData();
	CCMSMessageAPEnterBillsPrepaidQuery objQueryMsg;
	Publish(objQueryMsg);
	if (objQueryMsg.HasPrepaids())
	{
		CGBLForm::CMSMessageBox(this, IDS_PREPAID_FUTURE, IDS_PAIDOUTS, MB_ICONEXCLAMATION | MB_OK);
		m_chkPAID_OUT.SetCheck(BST_UNCHECKED);
		return;
	}

	// Paid Out was checked display messages if vendor or discount was entered
	// begbert 06-07-2006 1-24468 : Request that the calc (and discount) totals be
	//   returned, and use the result in determining which message to show, if any.
	const double bDiscountDOLLAR = m_txtDiscountCurrency.GetValue();
	const double bDiscountPercent = m_txtDISC_AMT.GetValue();

	CCMSGrid* pDummy = NULL;
	CCMSMessageAPEnterBillsCalcTotal objMsg(*pDummy, 0);
	Publish(objMsg);

	CCMSDouble   dblDiscountFromGrid(m_szDiscountFromGrid);
	int nMSG = 0;
	if (bDiscountDOLLAR > 0 || bDiscountPercent > 0 || dblDiscountFromGrid > 0.0)
		nMSG = IDS_VENDOR_DISC_CLEARD;
	else
		nMSG = IDS_VENDOR_NOT_CLEARED;

	if (!m_szNUMBER.IsEmpty() || nMSG == IDS_VENDOR_DISC_CLEARD && bPaidOut)
	{
		if (CGBLForm::CMSMessageBox(this, (UINT)nMSG, IDS_PAIDOUTS, MB_YESNO) == IDNO)
		{
			m_chkPAID_OUT.SetCheck(BST_UNCHECKED);
			SendMessage(WM_NEXTDLGCTL);
			return;
		}
	}
	CCMSMessageAPEnterBillsChangeLineTypes objLineTypesMsg;
	Publish(objLineTypesMsg);

	DisplayPaidOutScreen(TRUE);
	m_chkPAID_OUT.SetFocus();
}

//---------------------------------------------------------------------------
// 1-26314 BK 11/29/06 re-wrote paid out code
void CMFV_APEnterBills::DisplayPaidOutScreen(bool bPaidOut)
{
	const CString szEmpty = _T("");
	const int nEnable = bPaidOut ? FALSE : TRUE;
	// enable/disable controls
	m_chkCreditCard.EnableWindow(nEnable);
	m_txtNUMBER.EnableWindow(nEnable);
	m_chkIMMEDIATE.EnableWindow(nEnable);
	m_chk1099.EnableWindow(nEnable);

	if (bPaidOut)
	{
		// clear controls
		m_chkRECURRING.SetCheck(BST_UNCHECKED);
		m_chkCreditCard.SetCheck(BST_UNCHECKED);
		m_chk1099.SetCheck(BST_UNCHECKED);
		m_txtNUMBER.SetText(szEmpty);
		m_txtCCReferenceNo.SetText(szEmpty);
		m_txtCCVendorNo.SetText(szEmpty);
		m_txtVENDOR_NAME.SetWindowTextW(szEmpty);
		m_chkRECURRING.ShowWindow(SW_HIDE);
		// begbert 02-18-2009 1-26910 : reset the discount radios and value.
		m_rdoDOLLAR.SetCheck(BST_CHECKED);
		m_rdoPERCENT.SetCheck(BST_UNCHECKED);
		m_dblDiscountCurrencyPercent = 0.0;


		// disable notes tab, enable Paid Out tab and set as active
		m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, FALSE, &m_clsPropSheet.m_clsDetails);
		m_clsPropSheet.EnablePage(m_nPaidPageIndex, TRUE);
		m_clsPropSheet.SetActivePage(m_nPaidPageIndex);
	}
	else
	{
		// 1-24769/1-24927 when PaidOut is unchecked show Recurring checkbox if Add mode and not set as Hide in Mod Prefs
		if (si->ModuleSettings.APSettings.RecurringInvoicePrompt != 1 && m_dlgCMSControlButtons.m_nMode == MODE_ADD)
			m_chkRECURRING.ShowWindow(SW_SHOW);

		// disable Paid Out tab
		m_clsPropSheet.EnablePage(m_nPaidPageIndex, FALSE, &m_clsPropSheet.m_clsDetails);
	}
	// show/hide controls
	m_chkIMMEDIATE.SetCheck(m_chkPAID_OUT.GetCheck());
	m_chkPRINT_CHECK.EnableWindow(bPaidOut && BRAccountAllowsChecks()); // begbert 06-08-2007 1-27829 : Added check against BRAccountAllowsChecks().
	m_chkPRINT_COMMENT.EnableWindow(bPaidOut);

	PaidOutSelect(bPaidOut ? SW_HIDE : SW_SHOW);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::ShowEFTField()
{
	// 1-29299 BK 4/8/08 electronic checkbox should be enabled if not a PaidOut and Immediate check is checked and m_chkEFTUsed is checked( meaning vendor is setup to use EFT)
	if (m_chkIMMEDIATE.GetCheck() == BST_CHECKED && m_chkPAID_OUT.GetCheck() == BST_UNCHECKED && m_chkEFTUsed.GetCheck() == BST_CHECKED)
	{
		m_chkELECTRONIC.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW);
		//	PBI 30524	12/29/2015	mvt - Set electronic checkbox to checked when EFT used.
		m_chkELECTRONIC.SetCheck(BST_CHECKED);
	}
	else
	{
		m_chkELECTRONIC.SetCheck(BST_UNCHECKED);
		m_chkELECTRONIC.EnableWindow(FALSE);
	}
	if (!m_bBRIntegrated && (m_chkIMMEDIATE.GetCheck() == BST_CHECKED) && (m_chkPAID_OUT.GetCheck() == BST_UNCHECKED) && (m_chkEFTUsed.GetCheck() == BST_CHECKED))
	{
		m_txtEFT_ACCT.ShowWindow(SW_SHOW);
		GetDlgItem(IDC_APF_LBL_EFT_ACCT)->ShowWindow(SW_SHOW);
		// 1-29299 BK 4/8/08 removed see code above
		//OnBnClickedApfChkElectronic();
		//m_chkELECTRONIC.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW);
	}
	else
	{
		GetDlgItem(IDC_APF_LBL_EFT_ACCT)->ShowWindow(SW_HIDE);
		m_txtEFT_ACCT.ShowWindow(SW_HIDE);
		// 1-29299 BK 4/8/08 removed see code above
		////Defect ID 1-2375, PGP(06/28/2004)
		//m_chkELECTRONIC.SetCheck(BST_UNCHECKED) ;
		//m_chkELECTRONIC.EnableWindow(false);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::PaidOutSelect(int nCmdShow)
{
	using namespace APEnterBills;

	DisplayDiscount();

	GetDlgItem(IDC_APF_LBL_GL_DATE)->ShowWindow(nCmdShow);
	m_dteGL_DATE.ShowWindow(nCmdShow);
	GetDlgItem(IDC_APF_LBL_DUE_DATE)->ShowWindow(nCmdShow);
	m_dteDUE_DATE.ShowWindow(nCmdShow);
	GetDlgItem(IDC_APF_LBL_DISC_DATE)->ShowWindow(nCmdShow);
	m_dteDISC_DATE.ShowWindow(nCmdShow);
	GetDlgItem(IDC_APF_LBL_DISC_TYPE)->ShowWindow(nCmdShow);
	m_rdoDOLLAR.ShowWindow(nCmdShow);
	m_rdoPERCENT.ShowWindow(nCmdShow);
	if (nCmdShow == SW_HIDE)
		m_txtBALANCE.SetWindowText(_T(""));
	// 1-26314 BK 12/01/06 check immediate checkbox if paid out is checked, set screen display
	ShowControlsForImmediate(m_chkIMMEDIATE.GetCheck() == BST_CHECKED ? SW_SHOW : SW_HIDE, true);
	if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
		m_chkCreditCard.EnableWindow(FALSE);
	if (m_chkPRINT_COMMENT.GetCheck() == BST_CHECKED && Mode != MODE_VIEW)
		m_txtCOMMENT.EnableWindow(TRUE);
	else
		m_txtCOMMENT.EnableWindow(FALSE);
}

//---------------------------------------------------------------------------
// begbert 06-08-2007 1-27829 : Added to help centralize the incorporation of m_bolSuppressAPChecks into the Print Check checkbox's enabling.
bool CMFV_APEnterBills::BRAccountAllowsChecks()
{
	return !m_bolSuppressAPChecks && m_chkIMMEDIATE.GetCheck() == BST_CHECKED && m_dlgCMSControlButtons.m_nMode != MODE_VIEW;
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfChkImmediate()
{
	const bool	bolCreditCardChecked = m_chkCreditCard.GetCheck() == BST_CHECKED;
	if (m_chkIMMEDIATE.GetCheck() == BST_UNCHECKED && Mode != MODE_VIEW) m_chkCreditCard.EnableWindow(TRUE);
	if (m_chkPAID_OUT.GetCheck() == BST_UNCHECKED && m_chkIMMEDIATE.GetCheck() == BST_UNCHECKED) m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);

	SetDirty(TRUE);
	ShowControlsForImmediate(m_chkIMMEDIATE.GetCheck() == BST_CHECKED ? SW_SHOW : SW_HIDE, true);
	if (!bolCreditCardChecked)
	{
		m_chkPRINT_CHECK.ShowWindow(m_chkIMMEDIATE.GetCheck() == BST_CHECKED ? SW_NORMAL : SW_HIDE);
		m_chkPRINT_CHECK.EnableWindow(m_chkIMMEDIATE.GetCheck() == BST_CHECKED && m_dlgCMSControlButtons.m_nMode != MODE_VIEW && BRAccountAllowsChecks()); // begbert 06-08-2007 1-27829 : Added check against BRAccountAllowsChecks().
	}

	//1-24807 aes Need to uncheck Print check
	//1-24968 - RCG - 7/14/2006 - Do not uncheck Print Check in View mode
	if (m_nMode != MODE_VIEW)
		m_chkPRINT_CHECK.SetCheck(0);
	// BK 9/26/06 Version 2.5 Feature 8 - when immediate check is uncheck & there's no records in batch hide the PrintChecks button
	if (m_chkIMMEDIATE.GetCheck() == BST_UNCHECKED && !m_bImmediateChecksInBatch)
		m_btnPrintChecks.ShowWindow(SW_HIDE);

	//1-24564 Need to have the check enabled for immediates AES
	if (!bolCreditCardChecked)
	{
		m_chkPRINT_COMMENT.EnableWindow(m_chkIMMEDIATE.GetCheck() == BST_CHECKED && m_dlgCMSControlButtons.m_nMode != MODE_VIEW);
		//Enable/Disable Print Comment Field
		m_txtCOMMENT.EnableWindow(m_chkPRINT_COMMENT.GetCheck() == BST_CHECKED ? TRUE : FALSE);
	}

	ShowEFTField();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::ShowControlsForImmediate(int nCmdShow, bool bResize)
{
	CCMSMessageAPEnterBillsRequestHeader	objMsg;
	GetHeaderData(objMsg);

	// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
	if (bResize)
		ImmediateCheckResize(nCmdShow, false);

	Publish(objMsg);
	if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
		m_chkELECTRONIC.ShowWindow(SW_HIDE);
	else
		m_chkELECTRONIC.ShowWindow(nCmdShow);
	if (::IsWindow(m_chkPRINT_CHECK.m_hWnd)) m_chkPRINT_CHECK.ShowWindow(nCmdShow);
	if (::IsWindow(m_txtCHECK_NUMBER.m_hWnd)) m_txtCHECK_NUMBER.ShowWindow(nCmdShow);
	GetDlgItem(IDC_APF_LBL_CHECK_NUMBER)->ShowWindow(nCmdShow);
	if (::IsWindow(m_dteCH_DATE.m_hWnd)) m_dteCH_DATE.ShowWindow(nCmdShow);
	GetDlgItem(IDC_APF_LBL_CH_DATE)->ShowWindow(nCmdShow);
	if (::IsWindow(m_chkPRINT_COMMENT.m_hWnd)) m_chkPRINT_COMMENT.ShowWindow(nCmdShow);
	if (::IsWindow(m_txtCOMMENT.m_hWnd)) m_txtCOMMENT.ShowWindow(nCmdShow);
	ShowBRGLAcct(nCmdShow);
	ShowEFTField();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::ShowBRGLAcct(int nCmdShow)
{
	if (m_bBRIntegrated)
	{
		GetDlgItem(IDC_APF_GL_CASH_ACC_HOLDER)->ShowWindow(SW_HIDE);
		if (::IsWindow(m_clsGLCashAccount.m_hWnd)) m_clsGLCashAccount.ShowWindow(SW_HIDE);
		if (::IsWindow(m_txtBRACCT.m_hWnd)) m_txtBRACCT.ShowWindow(nCmdShow);
		GetDlgItem(IDC_APF_LBL_BR_GL_ACCT)->ShowWindow(nCmdShow);
		GetDlgItem(IDC_APF_LBL_BR_GL_DESC)->ShowWindow(nCmdShow);
		GetDlgItem(IDC_APF_BR_GL_DESC)->ShowWindow(nCmdShow);
	}
	// 6/1/07 BK added else so it's now elseif
	// 1-24944 BK 7/14/06 also show accounts if GL integration is set to ReportOnly
	else if (m_bGLIntegrated || CGBLModuleIntegrationHelper::IsGLReportOnly())
	{
		GetDlgItem(IDC_APF_LBL_BR_GL_ACCT)->ShowWindow(nCmdShow);
		GetDlgItem(IDC_APF_LBL_BR_GL_DESC)->ShowWindow(nCmdShow);
		GetDlgItem(IDC_APF_BR_GL_DESC)->ShowWindow(nCmdShow);
		if (!m_bBRIntegrated)
		{
			if (::IsWindow(m_txtBRACCT.m_hWnd)) m_txtBRACCT.ShowWindow(SW_HIDE);
			if (::IsWindow(m_clsGLCashAccount.m_hWnd)) m_clsGLCashAccount.ShowWindow(nCmdShow);
			if (::IsWindow(m_lblBR_GL_DESC.m_hWnd)) m_lblBR_GL_DESC.ShowWindow(nCmdShow);
			GetDlgItem(IDC_APF_LBL_BR_GL_DESC)->ShowWindow(nCmdShow);
		}
	}
	else
	{
		if (!m_bBRIntegrated)
		{
			if (::IsWindow(m_txtBRACCT.m_hWnd)) m_txtBRACCT.ShowWindow(SW_HIDE);
			GetDlgItem(IDC_APF_LBL_BR_GL_ACCT)->ShowWindow(SW_HIDE);
			if (::IsWindow(m_lblBR_GL_DESC.m_hWnd)) m_lblBR_GL_DESC.ShowWindow(SW_HIDE);
			GetDlgItem(IDC_APF_LBL_BR_GL_DESC)->ShowWindow(SW_HIDE);
		}
		GetDlgItem(IDC_APF_GL_CASH_ACC_HOLDER)->ShowWindow(SW_HIDE);
		if (::IsWindow(m_clsGLCashAccount.m_hWnd)) m_clsGLCashAccount.ShowWindow(SW_HIDE);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfChkElectronic()
{
	if (m_chkELECTRONIC.GetCheck() == BST_CHECKED)
	{
		//Enable EFT Acct Code
		m_txtEFT_ACCT.EnableWindow(TRUE);
		//Clear Print Check checkbox
		m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);
		//Disable Print Check Checkbox and Window
		//InTimeTec: 10/15/2013 : TKG : Bug 10752: AP_Check Number box is Editable When Entering an Immediate Electronic Payment in Enter Bills
		m_chkPRINT_CHECK.EnableWindow(TRUE);
		m_txtCHECK_NUMBER.EnableWindow(TRUE);
		//InTimeTec: End
	}
	else
	{
		//Disable EFT Acct Code
		m_txtEFT_ACCT.EnableWindow(FALSE);
		//Enable Print Check Checkbox and Window
		m_chkPRINT_CHECK.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW && BRAccountAllowsChecks()); // begbert 06-08-2007 1-27829 : Added check against BRAccountAllowsChecks().
		m_txtCHECK_NUMBER.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfChkPrintComment()
{
	//Enable/Disable Print Comment Field
	m_txtCOMMENT.EnableWindow(m_chkPRINT_COMMENT.GetCheck() == BST_CHECKED ? TRUE : FALSE);
}

//---------------------------------------------------------------------------
BOOL CMFV_APEnterBills::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	try
	{
		NMHDR* pMessage = (NMHDR*)lParam;
		CString szTextBoxText = _T("");

		switch (pMessage->code)
		{
		case WM_SET_ARRAY:
			SetArrayValues(0);
			break;
		case WM_BTN_SAVE:
			SetArrayValues(RECORD_UPDATE);
			// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
			if (m_chkPRINT_CHECK.GetCheck() == BST_CHECKED && m_enumFormType == enuEnterBills && si->UserRight.m_stuAccountsPayableNode.EnterBills.bPrintImmediateChecks)
				m_bImmediateChecksInBatch = true;
			break;
		case WM_SAVE_PASS:
		{
			int nTranNumber = _tstoi(m_szTranNumber);
			si->CurrentBatch.LastTranNumber = nTranNumber;
		}
		break;
		case WM_BTN_FORWARD:
		case WM_BTN_BACKWARD:
			if (!IsDirty())
			{
				CCMSMessageAPEnterBillsChangeMode objMsg(MODE_VIEW);
				Publish(objMsg);
			}
			break;
		case WM_BTN_PRINT:
			// 1-25586 BK 9/28/06 Print Edit Report Change Request - display different message if no records in batch
			if (DoRecordsExist(false))
				CGBLForm::SendMessageToMainFrame(WM_BTN_PRINT, 0);
			break;
		case DIRTY:
		case WM_DIRTY:
			SetDirty(TRUE);
			break;
		case WM_BTN_FIND:
			//Make Default Node
			m_clsXMLParams.Clear();
			m_clsXMLParams.SetRoot(_T("KEY_INFORMATION"));
			m_clsXMLParams.MakeParam(_T("strLocation"), si->CompanySettings.DefaultLocation);
			m_clsXMLParams.MakeParam(_T("strBatchCode"), CMS::ReturnBatchCode(si->ApplicationSettings.MultiBatchMode, si->CurrentBatch.BatchCode));
			if (m_enumFormType != enuSetupRecurring)	//08/26/2019 CJB - PBI 48849 - m_pXMLKeyInfo not used in Setup Recurring
				m_clsXMLParams.AppendXMLParam(m_pXMLKeyInfo);
			m_dlgCMSControlButtons.m_pclsParams = &m_clsXMLParams;
			break;
		case WM_BACKWARD_DONE:
		case WM_FORWARD_DONE:
			SetControlStatus();
			break;
		case WM_BTN_CLEAR:
			// begbert 10-31-2017 PBI 36450 : It turns out the 'OnClear' function is called too often and at the wrong time for our uses.  This event is only called at the right time.
			if (m_clsPropSheet.m_bShowJobCostTab) m_clsPropSheet.m_clsJobCost.Clear();
			break;
		case WM_CLEAR_DONE:
			// BK 9/26/06 Version 2.5 Feature 8 - adjust size of form if clearing the only immediate check in the batch
			ImmediateCheckResize(SW_HIDE, false);
			SetModPrefDefalutsWithFocus();
			break;
		case WM_LOOKUP_END:
			ShowEFTField();
			break;
		}
	}
	catch (_com_error& e)
	{
		CGBLForm::HandleError(e);
	}

	return __super::OnNotify(wParam, lParam, pResult);
}

//---------------------------------------------------------------------------
// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
void CMFV_APEnterBills::OnTotalsChanged()
{
	m_szDiscountFromGrid = CAPEnterBillsTotalSharer::TotalDiscount();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetArrayValues(int nType)
{
	m_bUpdateDetailGridFromVendor = false;	// begbert 12-07-2016 Bug 36151 : This ensures this doesn't end up left set to true somehow.

	//force a reload of the batch info so we can get the next available transaction number
	const int nBatchType = si->CurrentBatch.BatchType;
	CMS::GetSI()->CurrentBatch.Load(CMS::GetSI()->CompanySettings.DefaultLocation, CMS::GetSI()->CurrentBatch.BatchCode);
	CString szTranNum(CGBLForm::ToString(CMS::GetSI()->CurrentBatch.LastTranNumber + 1));
	m_txtTran.SetWindowText(szTranNum);
	si->CurrentBatch.BatchType = nBatchType;

	UpdateData();
	m_clsPropSheet.m_clsPaidOut.UpdateData();
	m_clsPropSheet.m_clsNotesPage.UpdateData();
	CString szText = _T("");

	//CDoubleString  szDouble;
	strCommandValues.RemoveAll();
	strCommandValues.Add(_T("strLocation"));
	strCommandValues.Add(si->CompanySettings.DefaultLocation);
	//
	strCommandValues.Add(_T("bytBatchType"));
	strCommandValues.Add(CGBLForm::ToString(si->CurrentBatch.BatchType));
	//
	strCommandValues.Add(_T("strBatchCode"));
	strCommandValues.Add(si->CurrentBatch.BatchCode);
	//
	strCommandValues.Add(_T("strUserID"));
	strCommandValues.Add(si->UserInformation.ID);

	// 1-25163 BK 7/26/06 set m_szTRANSACTION from m_szTranNo (the only untampered with transaction number variable)
	m_szTRANSACTION = m_szTranNo;

	//Hidden ctrl that stores Transaction Number
	strCommandValues.Add(_T("intTransactionNumber"));
	strCommandValues.Add(m_szTRANSACTION);

	if ((nType == RECORD_INSERT) || (nType == RECORD_UPDATE))
	{
		strCommandValues.Add(_T("strVendor"));
		strCommandValues.Add((m_szNUMBER));

		strCommandValues.Add(_T("strVendorName"));
		strCommandValues.Add(m_txtVENDOR_NAME.GetText());

		strCommandValues.Add(_T("bol1099Flag"));
		strCommandValues.Add(m_chk1099.GetCheck() == BST_CHECKED ? _T("true") : _T("false"));

		strCommandValues.Add(_T("bytDiscountDollarPercentFlag"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_clsGrouperType.GetIntegerValue())));	//value 0 percent, 1 dollar
		strCommandValues.Add(_T("curDiscountAmountPercent"));

		// 1-24814 BK 6/30/06 if paid out is checked discount is always 0
		if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
			strCommandValues.Add(_T("0"));
		else
		{
			switch (m_clsGrouperType.GetIntegerValue())
			{													//type percent or dollar
			case eDOLLAR:																					//dollar
				strCommandValues.Add(ToString(m_txtDiscountCurrency.GetValue()));
				break;
			case ePERCENT:
				strCommandValues.Add(ToString(m_txtDISC_AMT.GetValue()));
				break;
			}
		}

		strCommandValues.Add(_T("bolCCVendorUsed"));
		strCommandValues.Add(m_chkCreditCard.GetCheck() == BST_CHECKED ? _T("true") : _T("false"));

		strCommandValues.Add(_T("strCCVendorNo"));
		strCommandValues.Add(m_txtCCVendorNo.GetText());

		strCommandValues.Add(_T("strCCVendorReferenceNo"));
		strCommandValues.Add(m_txtCCReferenceNo.GetText());

		strCommandValues.Add(_T("dteCCVendorPaymentDate"));
		strCommandValues.Add(m_dteCCPaymentDate.GetDateString());

		strCommandValues.Add(_T("strEFTAccountCode"));
		strCommandValues.Add((m_szEFT_ACCT));

		strCommandValues.Add(_T("strCheckComment"));
		strCommandValues.Add((m_szCOMMENT));

		strCommandValues.Add(_T("bolCheckCommentFlag"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_chkPRINT_COMMENT.GetCheck())));

		strCommandValues.Add(_T("strInvoiceNumber"));
		strCommandValues.Add((m_szINVOICE));

		strCommandValues.Add(_T("strPONumber"));
		strCommandValues.Add((m_szPO_DESC));

		strCommandValues.Add(_T("strAddress1"));
		strCommandValues.Add((m_clsPropSheet.m_clsPaidOut.m_szLine1));

		strCommandValues.Add(_T("strAddress2"));
		strCommandValues.Add((m_clsPropSheet.m_clsPaidOut.m_szLine2));

		strCommandValues.Add(_T("strAddress3"));
		strCommandValues.Add((m_clsPropSheet.m_clsPaidOut.m_szLine3));

		strCommandValues.Add(_T("strAddress4"));
		strCommandValues.Add((m_clsPropSheet.m_clsPaidOut.m_szLine4));

		strCommandValues.Add(_T("bytDueDateControl"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_nDueDateCtrl)));

		strCommandValues.Add(_T("intDueDateDays"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_nDueDateDays)));

		strCommandValues.Add(_T("bytDiscountType"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_nDiscDateCtrl)));

		strCommandValues.Add(_T("intDiscountDays"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_nDiscDateDays)));

		strCommandValues.Add(_T("strCheckNumber"));
		strCommandValues.Add((m_szCHECK_NUMBER));
		// 1-26127 BK 11/17/06 skip saving if CreditCard checkbox is checked
		if (m_chkCreditCard.GetCheck() == BST_UNCHECKED)
		{
			if (m_bBRIntegrated)
			{
				strCommandValues.Add(_T("strBRBankCode"));
				strCommandValues.Add((m_szBRACCT));
				strCommandValues.Add(_T("strDescription"));
				szText = _T("");
				m_lblBR_GL_DESC.GetWindowText(szText);
				strCommandValues.Add((szText));
				// 1-24944 BK 7/14/06 also save account if GL integration is set to ReportOnly
			}
			else if (m_bGLIntegrated || CGBLModuleIntegrationHelper::IsGLReportOnly())
			{
				strCommandValues.Add(_T("strGLCashAccount"));
				strCommandValues.Add((m_clsGLCashAccount.GetAccount()));
				strCommandValues.Add(_T("strDescription"));
				szText = _T("");
				m_lblBR_GL_DESC.GetWindowText(szText);
				strCommandValues.Add((szText));
			}
		}
		strCommandValues.Add(_T("strFrequencyCode"));
		strCommandValues.Add((m_szFREQ));

		strCommandValues.Add(_T("dteCheckDate"));
		strCommandValues.Add((m_dteCH_DATE.GetDateString()));

		strCommandValues.Add(_T("dteDiscountDueDate"));
		strCommandValues.Add((m_dteDISC_DATE.GetDateString()));

		strCommandValues.Add(_T("dteDueDate"));
		strCommandValues.Add((m_dteDUE_DATE.GetDateString()));

		strCommandValues.Add(_T("dteGLDate"));
		if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
			strCommandValues.Add(m_dteCH_DATE.GetDateString());
		else
			strCommandValues.Add(m_dteGL_DATE.GetDateString());

		strCommandValues.Add(_T("dteInvoiceDate"));
		strCommandValues.Add((m_dteINV_DATE.GetDateString()));

		strCommandValues.Add(_T("bolPaidOutFlag"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_chkPAID_OUT.GetCheck())));

		strCommandValues.Add(_T("bytCheckStatus"));

		if (m_chkPRINT_CHECK.GetCheck() == BST_CHECKED)
			strCommandValues.Add(CGBLForm::ToString(enuNeedCheck));
		else
			strCommandValues.Add(CGBLForm::ToString(enuNoCheck));

		strCommandValues.Add(_T("bolImmediateInvoiceFlag"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_chkIMMEDIATE.GetCheck())));

		strCommandValues.Add(_T("chkRECURRING"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_chkRECURRING.GetCheck())));

		strCommandValues.Add(_T("intEFTTransaction"));
		strCommandValues.Add((CGBLForm::ConvertIntToString(m_chkELECTRONIC.GetCheck())));

		//strCommandValues.Add(_T("strNotes"));
		//strCommandValues.Add((m_clsPropSheet.m_clsNotesPage.m_szNotes));

		//strCommandValues.Add(_T("strTranNotes"));
		//strCommandValues.Add((m_clsPropSheet.m_clsNotesPage2.m_szNotes));

		CCMSMessageAPEnterBillsUpdateDetail objMsg(m_szNUMBER, m_szINVOICE, m_szTRANSACTION, si->CurrentBatch.BatchCode, si->CurrentBatch.BatchType);
		GetHeaderData(objMsg);
		Publish(objMsg);

		strCommandValues.Add(_T("intPurchaseLines"));
		strCommandValues.Add(CGBLForm::ToString(objMsg.GetPurchaseLines()));

		strCommandValues.Add(_T("intReturnLines"));
		strCommandValues.Add(CGBLForm::ToString(objMsg.GetReturnLines()));

		strCommandValues.Add(_T("intTotalDetailLines"));
		strCommandValues.Add(CGBLForm::ToString(objMsg.GetTotalLines()));

		strCommandValues.Add(_T("curTotalPurchaseAmount"));
		strCommandValues.Add(CCMSDouble::CStr(CCMSDouble::fnr(objMsg.GetTotalAmt() + CAPEnterBillsTotalSharer::JobCostAmountDouble(), 2)));

		strCommandValues.Add(_T("curTotalReturnAmount"));
		strCommandValues.Add(CCMSDouble::CStr(CCMSDouble::fnr(objMsg.GetReturnAmt(), 2)));

		strCommandValues.Add(_T("curTotalLandingAmount"));
		strCommandValues.Add(CCMSDouble::CStr(CCMSDouble::fnr(objMsg.GetLandingAmt(), 2)));
	}
	m_clsPropSheet.SetArrayValues(nType, strCommandValues);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::ChangeMode(enmFormModes nMode)
{
	m_szCurrentVendor.Empty();
	m_nMode = nMode;
	m_bolInactiveVendorOkay = FALSE;

	switch (nMode)
	{
	case MODE_ADD:
		SetSystemPrompt();
		m_clsXML.EnableDisable(ENABLE, _T("0"));
		m_clsXML.ClearControls(_T("ALL"));
		m_bUpdateDetailGridFromVendor = false;	// begbert 11-08-2016 Bug 36151 : This ensures this doesn't end up left set to true somehow.
		SetCheckBoxesInitialState();
		m_txtDISC_AMT.SetValue(0.0);
		m_txtDiscountCurrency.SetValue(0.0);
		m_nrdoDiscType = eDOLLAR;
		m_dblDiscountCurrencyPercent = 0.0;
		m_bIsAutofill = true;
		m_clsPropSheet.EnablePage(m_nPaidPageIndex, FALSE, &m_clsPropSheet.m_clsDetails);
		m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, FALSE, &m_clsPropSheet.m_clsDetails);
		PaidOutSelect(SW_SHOW);
		m_chk1099.EnableWindow(FALSE);
		SetModPrefDefaluts();
		DisplayDiscount();
		//PostMessage(WM_NEXTDLGCTL, (WPARAM)m_txtNUMBER.GetSafeHwnd(), TRUE) ;
		SetGL_INV_Dates(false);
		// begbert 07-12-2006 1-24927 : show the recurring checkbox if necessary
		m_chkRECURRING.ShowWindow(m_chkPAID_OUT.GetCheck() == BST_CHECKED ? SW_HIDE : SW_SHOW);
		break;
	case MODE_EDIT:
		// begbert 06-23-2016 Bug 34330 : The following assignment actually ensures that the detail grid will NOT be
		//   updated by the vendor, due to a horrible kludge described in the comment for the other part of this fix.
		// We of course don't want to update the detail grid because doing so might stomp on previously loaded values.
		m_bUpdateDetailGridFromVendor = true;
		m_txtDISC_AMT.GetWindowText(m_szDISC_AMT);
		m_txtDiscountCurrency.GetWindowText(m_szDiscountCurrency);
		UpdateData(TRUE);
		m_bIsAutofill = true;
		EnablePaidoutTab();
		OnBnClickedApfChk1099Applicable();
		m_chk1099.EnableWindow(m_chk1099.GetCheck() == BST_CHECKED);
		m_chkIMMEDIATE.EnableWindow(m_chkCreditCard.GetCheck() != BST_CHECKED);
		ShowEFTField();
		PaidOutSelect(m_chkPAID_OUT.GetCheck() == BST_CHECKED ? SW_HIDE : SW_SHOW);
		// 1-26362 BK 11/29/06 credit card screen display
		if (m_chkCreditCard.GetCheck() == BST_CHECKED) 	OnBnClickedApfChkCreditcard();
		DisplayDiscount();
		SetControlStatus();
		// begbert 05-08-2020 PBI 30522 : Added this to track whether the GL date should be changed too
		m_PrevInvoiceDate = m_dteINV_DATE.GetDateString();
		// begbert 07-12-2006 1-24927 : the recurring checkbox only shows in add mode.
		m_chkRECURRING.ShowWindow(SW_HIDE);
		m_txtNUMBER.ForceFocus();
		break;
	case MODE_VIEW:
		UpdateData();
		EnablePaidoutTab();
		ShowEFTField();
		PaidOutSelect(m_chkPAID_OUT.GetCheck() == BST_CHECKED ? SW_HIDE : SW_SHOW);
		// 1-26362 BK 11/29/06 credit card screen display
		//if (m_chkCreditCard.GetCheck() == BST_UNCHECKED) OnBnClickedApfChkImmediate();
		if (m_chkCreditCard.GetCheck() == BST_CHECKED) 	OnBnClickedApfChkCreditcard();

		DisplayDiscount();
		SetControlStatus();
		// begbert 07-12-2006 1-24927 : the recurring checkbox only shows in add mode.
		m_chkRECURRING.ShowWindow(SW_HIDE);

		//UT-2866, PGP(08/19/2004) If PaidOut is not checked, enable vendor notes page.
		m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, m_chkPAID_OUT.GetCheck() == BST_UNCHECKED);
		//Fetch in vendor name and balance in view mode.
		FetchVendorDetails();
		break;
	}

	UpdateTranNumber(nMode);
	m_clsPropSheet.ChangeMode(nMode);
	CString szTransactionNumber(_T(""));
	m_txtTRANSACTION.GetWindowText(szTransactionNumber);
	const long lngTransNo = _tstol(szTransactionNumber);		//remove any leading zeros
	szTransactionNumber = CGBLForm::ToString(lngTransNo);
	m_clsPropSheet.SetTransactionNumber(szTransactionNumber);

	__super::ChangeMode(nMode);

	CCMSMessageAPEnterBillsChangeMode objMsg((enmFormModes)nMode);
	Publish(objMsg);

	// begbert 06-08-2007 1-27829 : This is a shorthand way to force an update of the Print Check checkbox's enable state.
	OnBankAccountFetchSuccess();

	// begbert 11-13-2017 PBI 36450 : And this is a shorthand way of getting the 1099 field in the grids to show/hide/enable/disable.
	OnBnClickedApfChk1099Applicable();

	SetDirty(FALSE);

	//Defect ID 1-25044, PGP(07/18/2006)
	if (nMode != MODE_VIEW)
		m_txtNUMBER.ForceFocus();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::EnablePaidoutTab()
{
	m_clsPropSheet.EnablePage(m_nPaidPageIndex, m_chkPAID_OUT.GetCheck() == BST_CHECKED);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnKillfocusApfTxtNumber()
{
	// begbert 06-06-2006 1-24532:
	//   The display of the Message box below, by taking the focus away from the m_txtNUMBER
	//   control, causes this function to be called again.  This was causing the message box
	//   to be shown a second time, from the second pseudo-recursive call to this function.
	//   In order to avoid this happening, I have every CMFV_APEnterBills function remember
	//   wither it's in here already or not, and based on that abort the second call.

	if (m_bAlreadyIn_OnEnKillfocusApfTxtNumber) return;
	m_bAlreadyIn_OnEnKillfocusApfTxtNumber = true;

	m_txtNUMBER.GetWindowText(m_szNUMBER);

	CString szInactiveVendor(_T(""));
	m_txtVendorInactive.GetWindowText(szInactiveVendor);

	if (!m_szNUMBER.IsEmpty() && !m_bolInactiveVendorOkay && CGBLForm::ToString(enuVendorInactive) == szInactiveVendor)
	{
		const int intAnswer = CGBLForm::CMSMessageBox(this, IDS_AP_PROCEED_INACTIVE_VENDOR, IDS_INACTIVE_VENDOR, MB_ICONQUESTION + MB_YESNO);
		if (intAnswer == IDNO)
		{
			m_txtNUMBER.SetWindowText(_T(""));
			PostMessage(WM_NEXTDLGCTL, (WPARAM)m_txtNUMBER.GetSafeHwnd(), TRUE);
			m_bAlreadyIn_OnEnKillfocusApfTxtNumber = false;
			return;
		}
		else
			m_bolInactiveVendorOkay = TRUE;
	}
	CCMSMessageAPEnterBillsDisplayColumn	objDisplay(DetailColumns::Type1099, m_chk1099.GetCheck() == BST_CHECKED ? TRUE : FALSE);
	Publish(objDisplay);
	if (m_clsPropSheet.m_bShowJobCostTab) m_clsPropSheet.m_clsJobCost.Set1099Enabled(m_chk1099.GetCheck() == BST_CHECKED);

	CCMSMessageAPEnterBillsPushHeader objHeader;
	//1-24438, Killfocus fetches the record and gets these fields.
	//m_txtExpAccountDefault.SetWindowText(_T("") );
	GetHeaderData(objHeader);
	Publish(objHeader);

	m_bAlreadyIn_OnEnKillfocusApfTxtNumber = false;

}

//---------------------------------------------------------------------------
//use the AP code to get the GL cash account for the vendor that is selected. aEs
void CMFV_APEnterBills::GetAPCodeinfo(CString szAPCode)
{
	CDataSet clsDataSet;											//data set of the xml
	CDataTable clsDataTable;										//data table of the xml
	CDataRow clsDataRow;											//data row of the xml
	m_clsXML.m_szXMLCommand.Empty();
	m_clsXML.m_szXMLData.Empty();
	m_clsXML.MakeXMLCommand(_T("GET"), _T("AP"), _T("AP_CODE"));
	m_clsXML.m_szXMLFormat = _T("");
	m_clsXML.MakeXMLConnection(_T("Connection"), _T("10"), _T("300"), CTY_COMPANYSERVER);
	m_clsXML.MakeCOMPANYINFO();

	//Add user defined nodes
	m_clsXML.MakeNode(_T("DIRECTION"), _T("CURRENT"), 1, XML_ATTRIBUTE, true);
	m_clsXML.MakeNode(_T("TABLE"), _T(""), 1, XML_STARTELEMENT);			//	need a table node
	m_clsXML.MakeNode(_T("RECORD"), _T(""), 2, XML_STARTELEMENT);			//	need a record node
	m_clsXML.MakeNode(_T("strAPCode"), szAPCode, 3, XML_ATTRIBUTE, true);
	m_clsXML.MakeNode(_T("RECORD"), _T(""), 2, XML_ENDELEMENT);				//	complete the ending node record
	m_clsXML.MakeNode(_T("TABLE"), _T(""), 1, XML_ENDELEMENT);				//	complete the end node table
	m_clsXML.GetXMLFormat();
	_bstr_t bstrTemp = m_clsXML.SendXML();
	clsDataSet.LoadFromXML(bstrTemp);										//load xml
	if (clsDataSet.HasData())
	{												//did a term return?
		clsDataSet.GetTable(_T("Table"), &clsDataTable);					//get table
		clsDataTable.GetRow(0, &clsDataRow);							//get data row
		if (!clsDataRow.IsEmpty())
			m_clsGLCashAccount.SetAccount(clsDataRow.XMLStr(_T("strGLCashAccount"), false));		//set the cash account for the vendor.
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfChk1099Applicable()
{
	using namespace APEnterBills;
	CCMSMessageAPEnterBillsDisplayColumn	objMsg(DetailColumns::Type1099, m_chk1099.GetCheck() == BST_CHECKED ? TRUE : FALSE);
	Publish(objMsg);
	if (m_clsPropSheet.m_bShowJobCostTab) m_clsPropSheet.m_clsJobCost.Set1099Enabled(m_chk1099.GetCheck() == BST_CHECKED);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfRadDollar()
{
	using namespace APEnterBills;

	if (m_dlgCMSControlButtons.m_nMode == MODE_VIEW) return;

	if (m_bDollarPercentDiscountBtnSetsDirtyFlag) SetDirty(TRUE);

	m_txtDiscountCurrency.ShowWindow(SW_SHOWNORMAL);
	m_txtDiscountCurrency.EnableWindow(TRUE);

	m_txtDISC_AMT.SetValue(0.0);
	m_txtDISC_AMT.ShowWindow(SW_HIDE);
	m_txtDISC_AMT.EnableWindow(FALSE);

	ShowOrHideDiscountColumns();
	ResetJCDiscounts();	// When the discount type changes the JC discounts need to be cleared.
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfRadPercent()
{
	using namespace APEnterBills;

	if (m_dlgCMSControlButtons.m_nMode == MODE_VIEW) return;

	if (m_bDollarPercentDiscountBtnSetsDirtyFlag) SetDirty(TRUE);

	// begbert 08-17-2011 1-36236 : When showing the Discount percent field,
	//   default it to the value from the Vendor record rather than 0.0.
	m_txtDISC_AMT.SetValue(m_dblDiscountCurrencyPercent);
	m_txtDISC_AMT.ShowWindow(SW_SHOWNORMAL);
	m_txtDISC_AMT.EnableWindow(TRUE);

	m_txtDiscountCurrency.SetValue(0.0);
	m_txtDiscountCurrency.ShowWindow(SW_HIDE);
	m_txtDiscountCurrency.EnableWindow(FALSE);

	ShowOrHideDiscountColumns();
	ResetJCDiscounts();	// When the discount type changes the JC discounts need to be cleared.
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnKillfocusApfTxtDiscAmt()
{
	using namespace APEnterBills;

	const double dAmount = m_txtDISC_AMT.GetValue();

	if (dAmount > 100)
	{
		CGBLForm::CMSMessageBox(this, IDS_PERCENT_NOT_BETWEEN_0_100, IDS_ERR_CAP_VALUEOUTOFRANGE, MB_ICONERROR | MB_OK);
		m_szDISC_AMT = CGBLResources::GetResourceString(IDS_NUM_100);
		UpdateData(false);
		m_txtDISC_AMT.SetFocus();
		return;
	}

	ShowOrHideDiscountColumns();
	if (dAmount == 0) ResetJCDiscounts();	// When the percent discount goes to zero then reset the detail lines' checkboxes.
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnKillfocusApfTxtDiscAmtCur()
{
	using namespace APEnterBills;

	ShowOrHideDiscountColumns();
	ResetJCDiscounts();	// When the cash discount amount changes the JC discounts need to be cleared (because it was changed to or from 0, or is staying above 0 and should be clear anyway).
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::UpdateTranNumber(enmFormModes nMode)
{
	//Load the Batch Info into a CDataSet and proceed to get the last sourceDocumentNumber
	CString szZeros(_T("0000000000"));

	switch (nMode)
	{
	case MODE_ADD:
		m_szTranNumber = CGBLForm::ToString(si->CurrentBatch.LastTranNumber + 1);
		//Defect ID 1-24775, PGP(07/06/2006)
		if (m_enumFormType == enuEnterBills)
		{
			CCMSDataAdapter	adapter(CMSStrings::XMLTags::SPECIALPROCESS, _T("AP"), _T("GETMAXTRANSNUM"));
			CDataSet		set;
			CDataTable		table;

			CXMLDocument	xmlDoc(CMSStrings::XMLTags::Root);
			xmlDoc << CMSXMLString(si->CurrentBatch.BatchCode, _T("strBatchCode"));

			if (adapter.GetData(xmlDoc, set) != rcSuccess)
				return;

			CString szItem;
			if (set.TableExists(CMSStrings::XMLTags::Table))
			{
				set.GetTable(CMSStrings::XMLTags::Table, &table);
				if (table.getRowCount() > 0)
				{
					CDataRow		row;
					table.GetRow(0, &row);
					if (row.getColumnCount() > 0)
						m_szTranNumber = CGBLForm::ToString(row.XMLInt(0) + 1);
				}
			}
			set.Dispose();
		}
		break;

	case MODE_VIEW:
	case MODE_EDIT:
		m_txtTRANSACTION.GetWindowText(m_szTranNumber);
		break;
	}
	// 1-25163 BK 7/26/06 set the only transaction number variable used to save tran
	m_szTranNo = m_szTranNumber;
	szZeros += m_szTranNumber;
	m_szTranNumber = szZeros.Right(szZeros.GetLength() - 5);
	m_txtTRANSACTION.SetWindowText(m_szTranNumber);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnSetfocusApfTxtDiscAmt()
{
	UpdateData();
	m_szDISC_AMT.Replace(_T("%"), _T(""));
	UpdateData(false);
	m_txtDISC_AMT.SetSel(0, -1);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnSetfocusApfTxtDiscAmt1()
{}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnSetFocus(CWnd* pOldWnd)
{
	CString szReturn, szValue;
	CDataSet clsDataSet;
	CDataTable clsTable;
	CDataRow clsDataRow;
	if (m_clsPropSheet.HasLookup())
	{
		m_clsPropSheet.FetchRecordFromLookup();
		return;
	}
	CMaintFormView::OnSetFocus(pOldWnd);
	CStringArray strRecordValues;
	if (m_dlgCMSControlButtons.m_pLookup)
	{
		if (OnSetFocusFromLookup(m_dlgCMSControlButtons.m_pLookup))
		{
			m_clsXML.ClearControls(_T("ALL"));
			m_bUpdateDetailGridFromVendor = false;	// begbert 11-08-2016 Bug 36151 : This ensures this doesn't end up left set to true somehow.

			// begbert 08-05-2016 Bug 35329 : Bug 35329 : Properly clear out the old transaction before loading in a new one.
			m_dlgCMSControlButtons.SetDirty(false);
			m_dlgCMSControlButtons.OnButtonClickedClear();

			//Clear the Array before Beginning
			strRecordValues.RemoveAll();
			////Make Node for Location
			strRecordValues.Add(_T("strLocation"));
			strRecordValues.Add(si->CompanySettings.DefaultLocation);
			////Make Node for Batch Code
			if (si->ApplicationSettings.MultiBatchMode == 1)
			{
				strRecordValues.Add(_T("strBatchCode"));
				strRecordValues.Add(si->CurrentBatch.BatchCode);
			}
			else
			{
				strRecordValues.Add(_T("strBatchCode"));
				strRecordValues.Add(SINGLE_BATCH);
			}

			strRecordValues.Add(_T("bytBatchType"));
			CString szBatchType = _T("");
			szBatchType.Format(_T("%d"), si->CurrentBatch.BatchType);
			strRecordValues.Add(szBatchType);
			////Make Node for Transaction Number
			strRecordValues.Add(_T("intTransactionNumber"));
			CString szTest = (m_clsDataRow.XMLStr(_T("intTransactionNumber")));
			strRecordValues.Add(szTest);
			CCMSWaitCursor c;
			////Get Data for the Header Record
			m_clsXML.GetXMLData(RECORD_CURRENT, _T("AP"), _T("AP_INVOICETRANSACTIONHEADER"), &strRecordValues, _T("0"), _T("Table1"));
			m_dlgCMSControlButtons.ChangeMode(MODE_VIEW);
			c.Restore();
		}

		m_dlgCMSControlButtons.m_pLookup = NULL;
	}

	m_hwndFocus = GetFocus()->GetSafeHwnd();
}

//---------------------------------------------------------------------------
bool CMFV_APEnterBills::Validate()
{
	CString szText1 = _T("");
	CString szText2 = _T("");
	////Return Value of Function - Changed to start with a true value since error
	//conditions set to false.
	bool bReturn = true;
	////Boolean to stop validation if user opts not to save zero trans or blank terms code
	long lRow = 0; //row number
	int nErrorFocusCol = 0; //if the is validation error in the grid var to set focus to.
	////Create a variable for the Error Message and Caption
	UINT uiErrorMessage = 0;
	UINT uiErrorCaption = 0;
	////Create an int to indicate which control should receive focus after an error is found
	int nSetFocusTo = eFOCUS_VENDOR;

	////First Validate the Vendor Number Field
	UpdateData();
	if (m_chkPAID_OUT.GetCheck() == BST_UNCHECKED)
	{
		if (m_txtNUMBER.IsDataValid(m_szNUMBER))
			//	//Set Return to True
			bReturn = true;
		else
		{
			//	//Set Variable to False
			bReturn = false;
			//Set Error message and Caption
			uiErrorMessage = IDS_AP_ERR_MSG_ENTER_VALID_VENDOR_NUMBER;
			uiErrorCaption = IDS_VENDOR_NUMBER;
			//Set focus to the Customer Number Edit Control
			nSetFocusTo = eFOCUS_VENDOR;
		}
	}

	if (m_dlgCMSControlButtons.m_nMode == MODE_ADD)
	{
		m_objInvoiceNo.SetVendor(m_szNUMBER);
		m_objInvoiceNo.SetQueryTableName(m_chkRECURRING.GetCheck() == BST_CHECKED ? _T("AP_RecurringInvoiceHeader") : _T(""));

		// begbert 02-27-2012 1-36741 : If the invoice isn't in the current batch, be sure to check
		//   the Open Item table as well before concluding that the invoice doesn't already exist.
		BOOL bExists = m_objInvoiceNo.Exists();
		if (!bExists)
		{
			m_objInvoiceNo.SetVendor(m_szNUMBER);
			m_objInvoiceNo.SetQueryTableName(_T("AP_OpenItem"));
			bExists = m_objInvoiceNo.Exists();
		}

		if (bExists)
		{
			bReturn = false;
			uiErrorMessage = IDS_DUP_INVOICE_NO_MESSAGE;
			uiErrorCaption = IDS_DUP_INVOICE_NO_CAPTION;
			nSetFocusTo = eFOCUS_INVOICE_NUMBER;
		}
	}

	////Validation is true thus far so continue with validation
	//valid invoice number next
	if (bReturn)
	{
		//Check to make sure invoice isn't blank
		if (m_szINVOICE.IsEmpty())
		{
			//Validation Failed
			bReturn = false;
			uiErrorCaption = IDS_INVOICE_NUMBER;
			uiErrorMessage = IDS_AP_MSG_ENTERINV;
			//Set focus to the Source Document edit control
			nSetFocusTo = eFOCUS_INVOICE_NUMBER;
		}
	}
	if (bReturn && m_chkCreditCard.GetCheck() == BST_UNCHECKED)
	{
		if (m_chkIMMEDIATE.GetCheck() == BST_CHECKED)
		{
			if (m_bBRIntegrated)
			{
				if (!m_txtBRACCT.IsDataValid(m_szBRACCT))
				{
					bReturn = false;
					//Set the error message and caption
					uiErrorMessage = IDS_ERR_MSG_PLEASE_ENTER_VALID_BANK_CODE;
					uiErrorCaption = IDS_ERR_CAP_BRACCOUNT_INVALID;
					//Set focus to transaction number edit control
					nSetFocusTo = eFOCUS_BR_ACCT;
				}
			}
			else if (m_bGLIntegrated)
			{
				if (!m_clsGLCashAccount.IsAccountValid())
				{
					bReturn = false;
					//Set the error message and caption
					uiErrorMessage = IDS_AP_ERR_MSG_VALID_GLCASH_ACCOUNT;
					uiErrorCaption = IDS_AP_ERR_CAP_INVALID_GLCASH_ACCOUNT;
					//Set focus to transaction number edit control
					nSetFocusTo = eFOCUS_GL_ACCT;
				}
			}
		}
	}
	//validate freq code
	if (bReturn)
	{
		if (m_chkRECURRING.GetCheck() == BST_CHECKED)
		{
			m_strExtraFieldsFreq.RemoveAll();
			m_strExtraFieldsFreq.Add(_T("STRMODULEID"));
			m_strExtraFieldsFreq.Add(si->ApplicationSettings.ModuleStringID);
			m_txtFREQ.SetDataExtraFields(&m_strExtraFieldsFreq);

			m_txtFREQ.SetFilterID(_T("IDS_MODULE_ID"));
			m_txtFREQ.SetFilterParams(_T("STRMODULEID"), si->ApplicationSettings.ModuleStringID);

			if (!m_txtFREQ.IsDataValid(m_szFREQ))
			{
				//	//Set Variable to False
				bReturn = false;
				//Set Error message and Caption
				uiErrorMessage = IDS_AP_MSG_FREQCODE;
				uiErrorCaption = IDS_CAP_INVALID_FREQ_CODE;
				//Set focus to the Customer Number Edit Control
				nSetFocusTo = eFOCUS_FREQ_CODE;
			}
		}
	}

	//validate immediate and paid out is more then zero
	if (bReturn)
	{
		if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
		{
			if ((m_dPurchase + m_dReturn + m_dJCExtended) < 0)
			{
				//	//Set Variable to False
				bReturn = false;
				//Set Error message and Caption
				uiErrorMessage = IDS_AP_MSG_TOTALMORETHAN0;
				uiErrorCaption = IDS_INVALID_AMOUNT_HEADER;
				//Set focus to the Customer Number Edit Control
				nSetFocusTo = eFOCUS_GRID_COLUMN;
				nErrorFocusCol = DetailColumns::DescOrStock;
			}
		}
	}
	if (!bReturn)
		CGBLForm::CMSMessageBox(this, uiErrorMessage, uiErrorCaption, MB_ICONEXCLAMATION | MB_OK, szText1, szText2);

	if (bReturn)
	{
		if (m_chkCreditCard.GetCheck() == BST_CHECKED)
		{
			const CString szCCVendor(m_txtCCVendorNo.GetText());

			if (szCCVendor.IsEmpty())
			{
				CGBLForm::CMSMessageBox(this, IDS_CC_VENDOR_NO_MISSING_MSG, IDS_CC_VENDOR_NO_MISSING_TITLE, MB_OK | MB_ICONERROR);
				m_txtCCVendorNo.ForceFocus();
				return false;
			}
			else if (!m_txtCCVendorNo.IsDataValid(szCCVendor))
			{
				CGBLForm::CMSMessageBox(this, IDS_CC_VENDOR_NO_INVALID_MSG, IDS_CC_VENDOR_NO_INVALID_TITLE, MB_OK | MB_ICONERROR);
				m_txtCCVendorNo.ForceFocus();
				return false;
			}
			else if (m_txtCCVendorNo.GetText() == m_txtNUMBER.GetText())
			{
				CGBLForm::CMSMessageBox(this, IDS_CC_VENDOR_NO_DUPLICATION_MSG, IDS_CC_VENDOR_NO_INVALID_TITLE, MB_OK | MB_ICONERROR);
				m_txtCCVendorNo.ForceFocus();
				return false;
			}

			if (m_txtCCReferenceNo.GetText().IsEmpty())
			{
				CGBLForm::CMSMessageBox(this, IDS_CC_REFERENCE_NO_MISSING_MSG, IDS_CC_REFERENCE_NO_MISSING_TITLE, MB_OK | MB_ICONERROR);
				m_txtCCReferenceNo.ForceFocus();
				return false;
			}
			else	// if (Mode == MODE_ADD)
			{
				CCMSCCReferenceNo	refNo(m_txtCCReferenceNo.GetText(), _tstoi(m_szTRANSACTION));
				refNo << m_txtCCVendorNo.GetText() << m_txtNUMBER.GetText();

				if (refNo.Exists())	//make sure this ref no has not already been used by either of the above vendors
				{
					CGBLForm::CMSMessageBox(this, IDS_CC_REFERENCE_NO_DUPLICATE_MSG, IDS_CC_REFERENCE_NO_DUPLICATE_TITLE, MB_OK | MB_ICONERROR);
					m_txtCCReferenceNo.ForceFocus();
					return false;
				}
			}

			COleDateTime	dte;
			m_dteCCPaymentDate.GetDate(dte);
			if ((dte < CMS::GetSI()->FiscalCalendar.StartDate || dte > CMS::GetSI()->FiscalCalendar.EndDate) || dte < CMS::GetSI()->FiscalCalendar.BlockDate)
			{
				CGBLForm::CMSMessageBox(this, IDS_GL_ERR_MSG_INVALID_DATE, IDS_ERR_CAP_INVALID_DATE, MB_OK | MB_ICONERROR, _T(""), _T(""), 0, false);
				m_dteCCPaymentDate.SetFocus();
				return false;
			}
			// 1-26558 BK 12/15/06 credit card amount cannot be less than zero
			// 1-26977 BK 02/14/07 credit card amount cannot equal zero (change request)
			if (m_clsPropSheet.m_pclsDetails->GetInvoiceTotal() <= CCMSDouble(0))
			{
				bReturn = false;
				CGBLForm::CMSMessageBox(this, IDS_CC_INVALID_AMT_MSG, IDS_CC_INVALID_AMT, MB_ICONERROR | MB_OK);
				nSetFocusTo = eFOCUS_GRID_COLUMN;
				nErrorFocusCol = DetailColumns::CostPerUnit;//Defect ID 1-26914, PGP(02-23-2009)
			}
		}
	}

	//
	if (!bReturn)
	{
		//	//Send focus to whichever field had the error
		switch (nSetFocusTo)
		{
		case eFOCUS_VENDOR:
			m_txtNUMBER.SetFocus();					//val failed set focus to customer number
			break;
		case eFOCUS_INVOICE_NUMBER:
			m_txtINVOICE.SetFocus();					//val failed set focus to transaction number
			break;
		case eFOCUS_BR_ACCT:
			m_txtBRACCT.SetFocus();					//val failed set focus to source document on form
			break;
		case eFOCUS_GL_ACCT:
			m_clsGLCashAccount.SetFocus();						//val failed set focus to frequency code
			break;
		case eFOCUS_FREQ_CODE:
			m_txtFREQ.SetFocus();							////val failed set focus to amount field
			break;
		case eFOCUS_DISCOUNT:
			m_txtDiscountCurrency.SetFocus();								//val failed set focus to terms field
			break;
		case eFOCUS_GRID_COLUMN:								//val failed set focus to source document on the grid
			//m_clsPropSheet.m_clsDetails.
			m_clsPropSheet.SetActivePage(0);
			m_clsPropSheet.SetFocus(nErrorFocusCol, lRow);
			break;
		}
	}

	if (bReturn)
	{
		//ask the grid to validate itself
		CCMSGridMessage objMsg(CMSUIGrid::eValidate);
		Publish(objMsg);
		bReturn = (objMsg.GetReturnStatus() ? true : false);
		// 1-25064 BK 7/20/06 set focus to first page and grid when error
		if (!bReturn)
		{
			m_clsPropSheet.SetActivePage(0);
			CallDelayedMember(&CMFV_APEnterBills::FocusOnGrid, 250);
		}
		else // ask the JC grid to validate itself
			bReturn = m_clsPropSheet.m_bShowJobCostTab ? m_clsPropSheet.m_clsJobCost.Validate() : true;
	}

	return bReturn;
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnChangeApfTxtNumber()
{
	m_bolInactiveVendorOkay = FALSE;
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnSetfocusApfTxtInvoice()
{
	m_txtINVOICE.PostMessage(EM_SETSEL, 0, -1);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnClear(void)
{
	__super::OnClear();

	m_b1099App = FALSE;
	m_nDueDateCtrl = 0;
	m_nDueDateDays = 0;
	m_nDiscDateCtrl = 0;
	m_nDiscDateDays = 0;
	m_szFREQ.Empty();
	m_szBALANCE.Empty();
	m_szBRACCT.Empty();
	m_szCHECK_NUMBER.Empty();
	m_szCOMMENT.Empty();
	m_szDISC_AMT.Empty();
	m_szEFT_ACCT.Empty();
	m_szINVOICE.Empty();
	m_szNUMBER.Empty();
	m_szPO_DESC.Empty();
	m_szVENDOR_NAME.Empty();
	m_szTRANSACTION.Empty();
	m_n1099 = 0;
	m_nELECTRONIC = 0;
	m_nIMMEDIATE = 0;
	m_nPAID_OUT = 0;
	m_nPRINT_CHECK = 0;
	m_nPRINT_COMMENT = 0;
	m_nRECURRING = 0;
	m_nrdoDiscType = 0;
	m_bDollarPercentDiscountBtnSetsDirtyFlag = true;
	m_szTranNumber.Empty();
	m_dPurchase = 0.0;		//Invoice return totals
	m_dReturn = 0.0;				//Invoice return totals
	m_dLanding = 0.0;			//Invoice landing totals
	m_dQtyReturn = 0.0;		//Invoice Quantity return totals
	m_dQtyPurchase = 0.0;	//Invoice Quantity purchase totals
	m_dJCExtended = 0.0;
	m_szDiscountCurrency.Empty();
	m_bUpdateDetailGridFromVendor = false;	// begbert 12-07-2016 Bug 36151 : This ensures this doesn't end up left set to true somehow.
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetControlStatus(void)
{
	if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
	{
		m_txtNUMBER.EnableWindow(FALSE);
		m_chkIMMEDIATE.EnableWindow(FALSE);
		//sb - 11-12-2004			m_chkELECTRONIC.ShowWindow(SW_HIDE);
		m_chk1099.ShowWindow(SW_SHOWNORMAL);
		m_chk1099.EnableWindow(FALSE);//Defect ID 1-25071, PGP(07/19/2006)
	}

	if (m_chkIMMEDIATE.GetCheck() == BST_CHECKED)
	{
		m_chkRECURRING.ShowWindow(SW_HIDE);
	}
}

//---------------------------------------------------------------------------
BOOL CMFV_APEnterBills::LostFocusToControlBtns(void) const
{
	const CWnd* const pWnd = GetFocus();

	return (pWnd == &m_dlgCMSControlButtons.m_btnSave ||
		pWnd == &m_dlgCMSControlButtons.m_btnCancel ||
		pWnd == &m_dlgCMSControlButtons.m_btnClear ||
		pWnd == &m_dlgCMSControlButtons.m_btnPrint ||
		pWnd == &m_dlgCMSControlButtons.m_btnBack ||
		pWnd == &m_dlgCMSControlButtons.m_btnFind ||
		pWnd == &m_dlgCMSControlButtons.m_btnForward ||
		pWnd == &m_dlgCMSControlButtons.m_btnHelp);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::GetHeaderData(CCMSMessageAPEnterBillsRequestHeader& objMessage)
{
	objMessage.SetDiscountType(m_rdoDOLLAR.GetCheck() == BST_CHECKED ? eDOLLAR : ePERCENT);
	objMessage.SetDiscountAmt(m_txtDiscountCurrency.GetValue());
	objMessage.SetDiscountPct(m_txtDISC_AMT.GetValue());

	CString sz1099(_T(""));
	m_txt1099Default.GetWindowText(sz1099);
	if (CMS::IsNumeric(sz1099)) sz1099 = Convert1099(sz1099);
	m_txt1099Default.SetWindowText(sz1099);
	objMessage.Set1099Type(sz1099);
	objMessage.Set1099(m_chk1099.GetCheck() == BST_CHECKED ? TRUE : FALSE);

	objMessage.SetDefaultExpenseAcct(GetVendorExpenseAccount());
	objMessage.SetDefaultCostCenter(GetDefaultCostCenter());

	objMessage.SetImmediate(m_chkIMMEDIATE.GetCheck() == BST_CHECKED ? TRUE : FALSE);
	objMessage.SetMode(m_dlgCMSControlButtons.m_nMode);

	// begbert 11-05-2009 1-30187 : Include the current Vendor Number in the header data as well.
	CString szNumber;
	m_txtNUMBER.GetWindowText(szNumber);
	objMessage.SetVendor(szNumber);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::GetHeaderData(CCMSMessageAPEnterBillsUpdateDetail& objMessage)
{
	objMessage.SetDiscountType(m_rdoDOLLAR.GetCheck() == BST_CHECKED ? eDOLLAR : ePERCENT);
	objMessage.SetDiscountAmt(m_txtDiscountCurrency.GetValue());
	objMessage.SetDiscountPct(m_txtDISC_AMT.GetValue());
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnSetfocusApfTxtNumber()
{
	//EnableAutoFill(TRUE);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnChangeApfTxtFreq()
{
	// 1-25774 BK 10/05/06 removed because not needed and setting form dirty whenever a vendor is entered
	//	SetDirty(TRUE);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnKillfocusApfTxtFreq()
{
	EnableAutoFill(FALSE);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnEnSetfocusApfTxtFreq()
{
	EnableAutoFill(TRUE);
	m_strExtraFieldsFreq.RemoveAll();
	m_strExtraFieldsFreq.Add(_T("STRMODULEID"));
	m_strExtraFieldsFreq.Add(si->ApplicationSettings.ModuleStringID);
	m_txtFREQ.SetDataExtraFields(&m_strExtraFieldsFreq);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::DisplayDiscount(void)
{
	// begbert 05-19-2006 1-14446 : Moved from PaidOutSelect(), to ensure that m_chkPAID_OUT is always taken into account.
	if (m_chkPAID_OUT.GetCheck() == BST_CHECKED)
	{
		GetDlgItem(IDC_APF_LBL_DISC_AMT)->ShowWindow(SW_HIDE);

		m_txtDiscountCurrency.ShowWindow(SW_HIDE);
		m_txtDISC_AMT.ShowWindow(SW_HIDE);

		ShowOrHideDiscountColumns();
		return;
	}

	GetDlgItem(IDC_APF_LBL_DISC_AMT)->ShowWindow(SW_SHOWNORMAL);

	m_nrdoDiscType = m_clsGrouperType.GetIntegerValue();

	switch (m_nrdoDiscType)
	{
	case eDOLLAR:
		m_txtDiscountCurrency.SetValue(m_dblDiscountCurrencyPercent);
		m_txtDiscountCurrency.ShowWindow(SW_SHOWNORMAL);
		m_txtDiscountCurrency.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW);

		m_txtDISC_AMT.SetValue(0.0);
		m_txtDISC_AMT.ShowWindow(SW_HIDE);
		m_txtDISC_AMT.EnableWindow(FALSE);

		ShowOrHideDiscountColumns();
		break;

	case ePERCENT:
		m_txtDISC_AMT.SetValue(m_dblDiscountCurrencyPercent);
		m_txtDISC_AMT.ShowWindow(SW_SHOWNORMAL);
		m_txtDISC_AMT.EnableWindow(m_dlgCMSControlButtons.m_nMode != MODE_VIEW);

		m_txtDiscountCurrency.SetValue(0.0);
		m_txtDiscountCurrency.ShowWindow(SW_HIDE);
		m_txtDiscountCurrency.EnableWindow(FALSE);

		ShowOrHideDiscountColumns();
		break;
	};
}

//---------------------------------------------------------------------------
// 06-07-2006 begbert 1-24468 : consolidated all discount grid column logic into this function, to ensure consistency.
// This shows or hides the discount columns based on the visibility and contents of the
//   m_txtDISC_AMT and m_txtDiscountCurrency boxes.  If it hides a column, it clears it.
void CMFV_APEnterBills::ShowOrHideDiscountColumns()
{
	//Defect ID 1-28429, PGP(11-04-2007) - Get the visibility of allow discount column
	CCMSMessageAPEnterBillsGetColDetails objMsgGetColDetails(DetailColumns::AllowDiscount);
	Publish(objMsgGetColDetails);
	if (objMsgGetColDetails.m_bVisible)
	{
		//Discount is visible. Check if that is the type we need.
		//if so, bail here as further processing will try to reset the checks and then
		//set it back, effectively clearing the user settings.
		if (m_txtDISC_AMT.IsWindowVisible() && m_txtDISC_AMT.GetValue() > 0.0)
			return;
	}

	// begbert 07-06-2009 1-32644 : Replaced some IsWindowVisible tests with direct checks of the
	//   WS_VISIBLE flag, because IsWindowVisible also returns false if the parent window is invisible.

	CCMSMessageAPEnterBillsDisplayColumn objMsg;
	bool showamount = ((m_txtDiscountCurrency.GetStyle() & WS_VISIBLE) != 0) && m_txtDiscountCurrency.GetValue() == 0.0;
	objMsg.SetColumn(DetailColumns::Discount);
	objMsg.SetDisplayStatus(showamount);
	objMsg.SetResetDiscount(!showamount);
	Publish(objMsg);

	bool showpercent = ((m_txtDISC_AMT.GetStyle() & WS_VISIBLE) != 0) && m_txtDISC_AMT.GetValue() > 0.0;
	objMsg.SetColumn(DetailColumns::AllowDiscount);
	objMsg.SetDisplayStatus(showpercent);
	// begbert 08-22-2011 1-36236 : Set all the allow discount flags to true - if we're hiding the column it
	//   needs to be true to allow the numeric discounts to calculate, and if we're showing the column its
	//   contents default to true prior to the user setting them specifically.
	objMsg.SetResetDiscount(true);
	Publish(objMsg);

	// begbert 10-31-2017 PBI 36450 : The Job Cost tab also needs its discount columns updated.
	if (m_clsPropSheet.m_bShowJobCostTab) m_clsPropSheet.m_clsJobCost.SetDiscData(showamount, showpercent);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::ResetJCDiscounts()
{
	if (m_clsPropSheet.m_bShowJobCostTab) m_clsPropSheet.m_clsJobCost.ResetDiscounts();
}

//---------------------------------------------------------------------------
//Called to fetch minimum vendor details in view and edit mode.
//<TODO> Optimize the enable/disable code after fetch PGP(08/20/2004)
void CMFV_APEnterBills::FetchVendorDetails()
{
	if (m_dlgCMSControlButtons.m_nMode != MODE_VIEW && m_dlgCMSControlButtons.m_nMode != MODE_EDIT)
		return;
	if (m_txtNUMBER.GetWindowTextLength() > 0)
	{
		m_txtNUMBER.SetDataPtrXML(&m_clsViewModeVendorXML);
		m_txtNUMBER.DoFetch();

		// begbert 08-31-2018 Bug 46822 : You might be wondering why we're doing an autofill on the current contents, when
		//   the Fetch above just set the current contents.  The answer lies in the fact that, for good or ill, DoFetch()
		//   doesn't send out the autofill messages to report what it did.  This is important because there is code in there
		//   that prevents those messages from being sent unnecessarily later if the value of the field hasn't changed.  On
		//   the current form this was resulting in data being stomped on because the lookup didn't realize it didn't need
		//   to do anything.  So, since DoAutofillOnCurrentContents() DOES send autofill messages and thus prevents
		//   them from being called unnecessarily later, calling it here avoids the problems later.
		m_txtNUMBER.DoAutofillOnCurrentContents();
	}
}

//---------------------------------------------------------------------------
//Happens in Add mode.
void CMFV_APEnterBills::BeforeVendorFetch()
{
	if (m_dlgCMSControlButtons.m_nMode == MODE_VIEW)
		return;
	//else if (m_dlgCMSControlButtons.m_nMode == MODE_ADD)
	//	SetCheckBoxesInitialState();
	//
	CString szText = m_txtNUMBER.GetDataControlText();

	m_clsAddModeVendorXML.EnableDisable(ENABLE, CMSStrings::Digits::Zero);
	if (szText.GetLength() > 0)
	{
		m_clsAddModeVendorXML.RegisterDataCallBackProvider(this);
		m_txtNUMBER.SetDataPtrXML(&m_clsAddModeVendorXML);
		// begbert 05-16-2011 1-35878 : Since this function is trigged by changes to the vendor
		//   value, we want to ensure that the detail grid gets updated with the new vendor's values.
		// begbert 06-23-2016 Bug 34330 : HOWEVER there is one notable exception: when you change from
		//   view to add mode you never want to update the grid, because the data in the grid was loaded
		//   from a previous save and might have been modified.  To allow that one exception to go
		//   through I did this horrible kludge, exploiting the fact that this was previously the only
		//   place where m_bUpdateDetailGridFromVendor could be set to true: instead of being set to
		//   true here it now toggles itself, so by setting this true elsewhere you cancel it actually
		//   happening and if it's not set to true elsewhere it will be set to true here.
		m_bUpdateDetailGridFromVendor = !m_bUpdateDetailGridFromVendor;
		m_txtNUMBER.DoFetch();
		m_bUpdateDetailGridFromVendor = false;
	}
	else
	{
		m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, FALSE);
		m_clsPropSheet.UpdateNotesPage(&m_clsPropSheet.m_clsNotesPage);
		m_clsAddModeVendorXML.ClearControls(CMSStrings::Digits::Zero);
		m_bUpdateDetailGridFromVendor = false;	// begbert 11-08-2016 Bug 36151 : This ensures this doesn't end up left set to true somehow.

		m_chk1099.EnableWindow(FALSE);
		//m_txtFREQ.ShowWindow(SW_HIDE) ;
		//m_chkRECURRING.ShowWindow(SW_HIDE) ;
	}
	//Notify to grid.
	CCMSMessageAPEnterBillsPushHeader objMsg;
	GetHeaderData(objMsg);
	Publish(objMsg);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnVendorFetchSuccess()
{
	m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, TRUE);
	m_clsPropSheet.UpdateNotesPage(&m_clsPropSheet.m_clsNotesPage);
	EnableRecurringEntryControls(true);
	m_chk1099.EnableWindow(m_dlgCMSControlButtons.m_nMode == MODE_ADD && m_chk1099.GetCheck() == BST_CHECKED);
	FetchBRGLDescriptions();

	if (m_dlgCMSControlButtons.m_nMode == MODE_ADD)
	{
		ShowEFTField();
		SetDatesFromVendor();					//1-24507 AES need to set the discount date and due date.
	}

	// begbert 05-16-2011 1-35878 : We only want to update the detail grid if there is an expectation
	//   that the vendor will actually have changed; if we're merely updating the descriptions don't bother.
	if (m_bUpdateDetailGridFromVendor)
	{
		// begbert 11-05-2009 1-30187 : Notify the grid that the Vendor has changed.
		CCMSGridMessage objMsg(CMSUIGrid::eOnVendorChange);
		Publish(objMsg);

		CString sz1099Default;
		m_txt1099Default.GetWindowText(sz1099Default);
		m_clsPropSheet.m_clsJobCost.SetDefault1099(sz1099Default);
	}
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnVendorFetchFail()
{
	m_clsPropSheet.EnablePage(m_nPaidPageIndex + 2, FALSE);
	m_clsPropSheet.UpdateNotesPage(&m_clsPropSheet.m_clsNotesPage);
	EnableRecurringEntryControls(false);
	m_chk1099.EnableWindow(FALSE);

	// begbert 05-16-2011 1-35878 : We only want to update the detail grid if there is an expectation
	//   that the vendor will actually have changed; if we're merely updating the descriptions don't bother.
	if (m_bUpdateDetailGridFromVendor)
	{
		// begbert 11-05-2009 1-30187 : Notify the grid that the Vendor has changed.
		CCMSGridMessage objMsg(CMSUIGrid::eOnVendorChange);
		Publish(objMsg);

		CString sz1099Default;
		m_txt1099Default.GetWindowText(sz1099Default);
		m_clsPropSheet.m_clsJobCost.SetDefault1099(sz1099Default);
	}
}

//---------------------------------------------------------------------------
// begbert 06-08-2007 1-27829 : Added to update the Print Check checkbox when the BR Bank Code is changed.
void CMFV_APEnterBills::OnBankAccountFetchSuccess()
{
	CWnd* pFocus = GetFocus();
	m_chkPRINT_CHECK.EnableWindow(BRAccountAllowsChecks());
	CWnd* pFocus2 = GetFocus();
	if (pFocus != pFocus2)
		m_txtBRACCT.SetFocus();
}

//---------------------------------------------------------------------------
// begbert 06-08-2007 1-27829 : Added to update the Print Check checkbox when the BR Bank Code is changed.
void CMFV_APEnterBills::OnBankAccountFetchFail()
{
	m_bolSuppressAPChecks = false;
	CWnd* pFocus = GetFocus();
	m_chkPRINT_CHECK.EnableWindow(BRAccountAllowsChecks());
	CWnd* pFocus2 = GetFocus();
	if (pFocus != pFocus2)
		m_txtBRACCT.SetFocus();
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::EnableRecurringEntryControls(bool bolEnable)
{
	// 1-24766 BK 7/27/06 fix for 1-24927 broke this
	if (m_dlgCMSControlButtons.m_nMode == MODE_VIEW)
	{
		m_chkRECURRING.ShowWindow(SW_HIDE);
		m_txtFREQ.ShowWindow(SW_HIDE);
		return;
	}

	// 1-24766 BK 6/27/06 don't show recurring checkbox if set to Hide in Mod Prefs
	// begbert 07-12-2006 1-24927 : ...or if you're in view/edit mode.
	//if (si->ModuleSettings.APSettings.RecurringInvoicePrompt == 1 || m_dlgCMSControlButtons.m_nMode != MODE_ADD)  return;
	if (si->ModuleSettings.APSettings.RecurringInvoicePrompt != 1)
		m_chkRECURRING.ShowWindow(bolEnable ? SW_SHOW : SW_HIDE);
	GetDlgItem(IDC_APF_LBL_FREQ)->ShowWindow(m_chkRECURRING.GetCheck() == BST_CHECKED ? SW_SHOW : SW_HIDE);
	m_txtFREQ.ShowWindow(m_chkRECURRING.GetCheck() == BST_CHECKED ? SW_SHOW : SW_HIDE);
}

//---------------------------------------------------------------------------
//Fetch in additional data to display in form.
//1. Account control description -  depends on GL integration
//2. Bank code and bank code description - depends on BR integration
//This function operates in two modes. In Add mode, module preference
//defaults are filled in if the vendor fetch did not bring back data.
//In View mode, the saved data is displayed back and description is fetched for those.
void CMFV_APEnterBills::FetchBRGLDescriptions()
{
	// 1-26314 BK 11/29/06 was preventing GL account description from being filled when a tran is recalled
	if (m_nMode == MODE_VIEW) return;

	if (!m_bBRIntegrated && !m_bGLIntegrated)
		return;
	//Fetch on APCode to get BR/GL account.
	if (m_txtAP_Code.GetWindowTextLength() > 0 && m_bUpdateDetailGridFromVendor)
		m_txtAP_Code.DoFetch();

	if (m_bBRIntegrated)
	{
		//do a fetch on bank code to fill it's descriptions.
		if (m_txtBRACCT.GetWindowTextLength() > 0)
			m_txtBRACCT.DoFetch();
	}
	else if (m_bGLIntegrated)
	{
		//Do an initial fetch on description.
		if (m_clsGLCashAccount.GetWindowTextLength() > 0)
		{
			m_clsGLCashAccount.ClearDescription();
			m_clsGLCashAccount.FetchDescription();
		}
	}
}

//---------------------------------------------------------------------------
CString CMFV_APEnterBills::GetVendorExpenseAccount(void)
{
	CString szGLExpenseAccount(_T(""));
	m_txtExpAccountDefault.GetWindowText(szGLExpenseAccount);

	return szGLExpenseAccount;
}

//---------------------------------------------------------------------------
CString CMFV_APEnterBills::GetDefaultCostCenter()
{
	CString szDefaultCostCenter;
	m_txtDefaultCostCenter.GetWindowText(szDefaultCostCenter);
	return szDefaultCostCenter;
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::SetCheckBoxesInitialState(void)
{
	m_chkPAID_OUT.SetCheck(BST_UNCHECKED);
	//sb - 11-12-2004		m_chkPAID_OUT.ShowWindow(SW_SHOWNORMAL);
	m_chkPAID_OUT.EnableWindow(TRUE);

	m_chkIMMEDIATE.SetCheck(BST_UNCHECKED);
	//sb - 11-12-2004		m_chkIMMEDIATE.ShowWindow(SW_SHOWNORMAL);
	m_chkIMMEDIATE.EnableWindow(TRUE);

	// 1-29299 BK
	m_chkELECTRONIC.SetCheck(BST_UNCHECKED);
	m_chkELECTRONIC.EnableWindow(TRUE);
	////sb - 11-12-2004		m_chkELECTRONIC.ShowWindow(SW_HIDE);
	//const BOOL bolStatus = m_chkEFTUsed.GetCheck() == BST_CHECKED;
	//m_chkELECTRONIC.EnableWindow(bolStatus);

	m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);
	m_chkPRINT_CHECK.ShowWindow(SW_HIDE);
	m_chkPRINT_CHECK.EnableWindow(FALSE);

	m_chkPRINT_COMMENT.SetCheck(BST_UNCHECKED);
	m_chkPRINT_COMMENT.ShowWindow(SW_HIDE);
	m_chkPRINT_COMMENT.EnableWindow(FALSE);

	m_chkRECURRING.SetCheck(BST_UNCHECKED);
	//sb - 11-12-2004		m_chkRECURRING.ShowWindow(SW_HIDE);
	m_chkRECURRING.EnableWindow(FALSE);
	m_chkCreditCard.SetCheck(BST_UNCHECKED);

	ShowControlsForImmediate(SW_HIDE, false);
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnPrintAfter(void)
{
	__super::OnPrintAfter();

	SetCompanyArray();
}

//---------------------------------------------------------------------------
// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
void CMFV_APEnterBills::ImmediateCheckResize(int nShowEnlargedWindow, bool bMakeServerCall)
{
	int nShowButton = SW_HIDE;

	m_lblCCReferenceNo.ShowWindow(FALSE);
	m_txtCCReferenceNo.ShowWindow(FALSE);

	m_lblCCPaymentDate.ShowWindow(FALSE);
	m_dteCCPaymentDate.ShowWindow(FALSE);

	m_lblCCVendorNo.ShowWindow(FALSE);
	m_txtCCVendorNo.ShowWindow(FALSE);

	// is EnterBills form and user has rights to print checks show PrintChecks button if immediate checks present
	// 1-26122 BK 11/16/06 changed all user rights to correct user rights (was .PayBills.bPrintChecks)
	if (CMS::GetSI()->UserRight.m_stuAccountsPayableNode.EnterBills.bPrintImmediateChecks && m_enumFormType == enuEnterBills)
	{
		// need to make server call at startup and when ImmediateCheck records are deleted
		if (bMakeServerCall)
			m_bImmediateChecksInBatch = ImmediateChecksExistInBatch();

		// if records exist in batch then PrintChecks button will always be visible
		if (m_bImmediateChecksInBatch || m_chkPRINT_CHECK.GetCheck() == BST_CHECKED)
			nShowButton = nShowEnlargedWindow = SW_SHOW;

		// exit if changing to show PrintChecks button but it's already visible because form has already been resized
		if (nShowButton == SW_SHOW && m_btnPrintChecks.IsWindowVisible() == TRUE)  return;

		// if user has rights to print checks then show PrintChecks button
		m_btnPrintChecks.ShowWindow(nShowButton);
	}
	// use appropriately sized property sheet
	if (nShowEnlargedWindow == SW_SHOW)
		CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsPropSheet, IDC_APF_PPSHEET_HOLDER2, false);			//set the sheet to the smaller static
	else
		CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsPropSheet, IDC_APF_PPSHEET_HOLDER, false);			//set the sheet to the bigger static

	//resize the Property Sheet
	CWnd* pControl = m_chkIMMEDIATE.GetNextDlgTabItem(NULL);
	if (::IsWindow(m_clsPropSheet.m_hWnd)) m_clsPropSheet.ResizeForImmediate(nShowEnlargedWindow == TRUE, pControl);
}

//---------------------------------------------------------------------------
// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
// server call to see if the current batch contains an Immediate Check and PrintCheck
bool CMFV_APEnterBills::ImmediateChecksExistInBatch(bool bExcludeCurrentTransaction)
{
	// return false if user doesn't have rights to print checks or being used as SetupRecurringBills
	if (!CMS::GetSI()->UserRight.m_stuAccountsPayableNode.EnterBills.bPrintImmediateChecks || m_enumFormType != enuEnterBills) return false;

	CStringArray szarrValues;
	szarrValues.Add(_T("strLocation"));
	szarrValues.Add(si->CompanySettings.DefaultLocation);
	szarrValues.Add(_T("strBatchCode"));
	szarrValues.Add(si->CurrentBatch.BatchCode);
	// 1-32664 BK 8/14/09 exclude current transaction in search when the PrintCheck checkbox is unchecked
	if (bExcludeCurrentTransaction)
	{
		m_txtTRANSACTION.GetWindowText(m_szTranNumber);
		szarrValues.Add(_T("intTransactionNumber"));
		szarrValues.Add(m_szTranNumber);
	}
	CCMSDataAdapter	objDA(CMSStrings::XMLTags::GET, _T("AP"), _T("AP_IMMEDIATE_CHECK_EXISTS"));
	return objDA.DoesRecordExist(szarrValues);
}

//---------------------------------------------------------------------------
// BK 9/28/06 Version 2.5 Feature 8 Print Immediate from Enter Bills make server call when record is deleted
void CMFV_APEnterBills::OnRecordDeleted()
{
	m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);
	ImmediateCheckResize(SW_HIDE, true);
}

//---------------------------------------------------------------------------
// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills
// PrintChecks checkbox checked/unchecked
void CMFV_APEnterBills::OnBnClickedChkPrintChecks()
{
	// exit if user doesn't have rights to print checks or being used as SetupRecurringBills
	if (!CMS::GetSI()->UserRight.m_stuAccountsPayableNode.EnterBills.bPrintImmediateChecks || m_enumFormType != enuEnterBills) return;

	// if records exist in batch then PrintChecks button will always be visible
	// 1-32664 BK 8/14/09 when print checks is unchecked make server call to see if there are other immediate checks in the batch to print
	if (m_chkPRINT_CHECK.GetCheck() == BST_UNCHECKED)
		m_bImmediateChecksInBatch = ImmediateChecksExistInBatch(true);
	const int nShow = m_chkPRINT_CHECK.GetCheck() == BST_CHECKED || m_bImmediateChecksInBatch ? SW_SHOW : SW_HIDE;
	m_btnPrintChecks.ShowWindow(nShow);
}

//---------------------------------------------------------------------------
// BK 9/26/06 Version 2.5 Feature 8 Print Immediate from Enter Bills - PrintChecks button clicked
void CMFV_APEnterBills::OnBnClickedBtnPrintChecks()
{
	if (DoRecordsExist(true))
		((CCMSWinApp*)AfxGetApp())->m_pFormManager->ShowFormExclusive(IDD_APF_PRINT_CHECKS);
}

//---------------------------------------------------------------------------
// BK 9/28/06 Version 2.5 Feature 8 Print Immediate from Enter Bills and 1-25586 Print Edit Report Change Request
// if records don't exist in batch display new message "Information has changed. Select OK to save your changes and proceed."
// otherwise show regular "Would you like to save your changes now?" message, then Validate and Save
bool CMFV_APEnterBills::DoRecordsExist(bool bFromPrintChecksButton)
{
	// PrintEditReport - check if batch contains records
	// PrintImmediate  - check if any immediate checks exist in batch
	bool bRecordsExist = false;
	if (bFromPrintChecksButton)
		bRecordsExist = ImmediateChecksExistInBatch();
	else
		bRecordsExist = !CGBLFormWrap::IsBatchEmpty();

	if (IsDirty())
	{
		int nAns = IDCANCEL;
		if (bRecordsExist)
			// message: "Information has changed. Would you like to save your changes now?"
			nAns = CGBLForm::ShowYNCMsg(CGBLResources::GetResourceString(IDS_SAVECHANGES), CGBLForm::GetWindowText(GetParentFrame()));
		else
			// message: "Information has changed.  Select OK to save your changes and proceed."
			nAns = CGBLForm::CMSMessageBox(this, IDS_SAVECHANGES_PRINTCHECKS, IDS_AP_ENTER_BILLS, MB_OKCANCEL | MB_ICONQUESTION);

		switch (nAns)
		{
		case IDOK:
		case IDYES:
		{
			if (!Validate()) return false;

			bool bHasImmediateCheck = m_chkPRINT_CHECK.GetCheck() == BST_CHECKED ? true : false;
			SetArrayValues(RECORD_UPDATE);
			if (!m_dlgCMSControlButtons.OnSave()) return false;

			// saved record had an immediate check so set flag that batch contains immediate check
			if (bHasImmediateCheck)
				m_bImmediateChecksInBatch = true;
		}
		break;
		case IDCANCEL:
			return false;
			break;
		}
	}
	return true;
}

//---------------------------------------------------------------------------
void CMFV_APEnterBills::OnBnClickedApfChkCreditcard()
{
	const bool	bolCreditCardChecked = m_chkCreditCard.GetCheck() == BST_CHECKED;
	const bool	bPaidOut = m_chkPAID_OUT.GetCheck() == BST_CHECKED;
	// 1-26127 BK 11/17/06 use m_bImmediateChecksInBatch instead of bolImmediate
	//bool		bolImmediate = m_chkIMMEDIATE.GetCheck() == BST_CHECKED;

	m_chkPRINT_COMMENT.SetCheck(BST_UNCHECKED);
	m_chkPRINT_COMMENT.ShowWindow(SW_HIDE);
	m_txtCOMMENT.SetText(_T(""));
	m_txtCOMMENT.ShowWindow(SW_HIDE);

	if (bolCreditCardChecked)
	{
		m_chkIMMEDIATE.SetCheck(BST_CHECKED);
		m_chkIMMEDIATE.EnableWindow(FALSE);

		m_chkELECTRONIC.SetCheck(BST_UNCHECKED);
		m_chkELECTRONIC.ShowWindow(SW_HIDE);

		m_chkPRINT_CHECK.SetCheck(BST_UNCHECKED);
		m_chkPRINT_CHECK.ShowWindow(SW_HIDE);

		GetDlgItem(IDC_APF_LBL_CHECK_NUMBER)->ShowWindow(SW_HIDE);
		m_txtCHECK_NUMBER.SetText(_T(""));
		m_txtCHECK_NUMBER.ShowWindow(SW_HIDE);

		GetDlgItem(IDC_APF_LBL_CH_DATE)->ShowWindow(SW_HIDE);
		m_dteCH_DATE.ShowWindow(SW_HIDE);

		GetDlgItem(IDC_APF_LBL_BR_GL_ACCT)->ShowWindow(SW_HIDE);
		//1-26127 BK 11/17/06 don't clear default cash account (added code in SetArrayValues to skip saving)
		//m_clsGLCashAccount.ClearAccount();
		m_clsGLCashAccount.ShowWindow(SW_HIDE);

		GetDlgItem(IDC_APF_LBL_BR_GL_DESC)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_APF_BR_GL_DESC)->ShowWindow(SW_HIDE);

		GetDlgItem(IDC_APF_LBL_EFT_ACCT)->ShowWindow(SW_HIDE);
		m_txtEFT_ACCT.SetText(_T(""));
		m_txtEFT_ACCT.ShowWindow(SW_HIDE);

		//1-26127 BK 11/17/06 don't hide PrintChecks button if there's some checks in the batch
		if (!m_bImmediateChecksInBatch)
			m_btnPrintChecks.ShowWindow(SW_HIDE);

		// BK 6/1/07 show/hide bank acct control
		m_txtBRACCT.ShowWindow(SW_HIDE);

	}
	if (!bolCreditCardChecked)
	{
		m_chkIMMEDIATE.SetCheck(BST_UNCHECKED);
		m_chkIMMEDIATE.ShowWindow(SW_NORMAL);
		if (Mode != MODE_VIEW) m_chkIMMEDIATE.EnableWindow(TRUE);
		m_txtCCVendorNo.SetText(_T(""));
		//		bolImmediate = false;
	}

	m_lblCCReferenceNo.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);
	m_txtCCReferenceNo.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);

	m_lblCCPaymentDate.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);
	m_dteCCPaymentDate.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);

	m_lblCCVendorNo.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);
	m_txtCCVendorNo.ShowWindow(bolCreditCardChecked ? SW_NORMAL : SW_HIDE);

	//resize the Property Sheet
	// 1-26127 BK 11/17/06 use m_bImmediateChecksInBatch instead of bolImmediate
	//CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsPropSheet, bolCreditCardChecked || bPaidOut || bolImmediate ? IDC_APF_PPSHEET_HOLDER2 : IDC_APF_PPSHEET_HOLDER, false) ;			//set the sheet to the smaller static
	//if (::IsWindow(m_clsPropSheet.m_hWnd) ) m_clsPropSheet.ResizeForImmediate(bolCreditCardChecked || bPaidOut || bolImmediate);
	CGBLForm::EkPositionEmbeddedPropertySheet(this, &m_clsPropSheet, bolCreditCardChecked || bPaidOut || m_bImmediateChecksInBatch ? (UINT)IDC_APF_PPSHEET_HOLDER2 : (UINT)IDC_APF_PPSHEET_HOLDER, false);			//set the sheet to the smaller static
	if (::IsWindow(m_clsPropSheet.m_hWnd)) m_clsPropSheet.ResizeForImmediate(bolCreditCardChecked || bPaidOut || m_bImmediateChecksInBatch);

	// 1-31675 BK 1/14/09 set focus to next control
	m_chkCreditCard.SetFocus();
	SendMessage(WM_NEXTDLGCTL);
}

//---------------------------------------------------------------------------

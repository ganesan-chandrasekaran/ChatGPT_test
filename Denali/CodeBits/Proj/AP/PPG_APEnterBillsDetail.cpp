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
#include "PPG_APEnterBillsDetail.h"
#include "APEnterBillsMessages.h"
#include ".\APLineTypeFactory.h"
#include "APEnterBillsTotalSharer.h"

 // CPPG_APEnterBillsDetail dialog

IMPLEMENT_DYNAMIC(CPPG_APEnterBillsDetail, CCMSPropertyPage)

CPPG_APEnterBillsDetail::CPPG_APEnterBillsDetail()
	: CCMSPropertyPage(CPPG_APEnterBillsDetail::IDD)
	, m_bGridAttached(false)
	, m_nPageHeight(0)
	, m_nPageWidth(0)
	, m_nGridHeight(0)
	, m_nGridWidth(0)
	, m_szTransNo(_T("0"))
	, m_bHideTransNo(false)
{
	// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
	CAPEnterBillsTotalSharer::RegisterListener(this, [this]() { OnTotalsChanged(); });
}

CPPG_APEnterBillsDetail::~CPPG_APEnterBillsDetail()
{
	// begbert 10-31-2017 PBI 36450 : We gotta unregister this, lest things blow up.
	CAPEnterBillsTotalSharer::UnregisterListener(this);
}

void CPPG_APEnterBillsDetail::DoDataExchange(CDataExchange* pDX)
{
	__super::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_APPPG_CLEARGRID_BTN_PB, m_btnClearGrid);
	DDX_Control(pDX, IDC_APPG_STATIC_LINEREF_PB, m_lblLineRef);
	DDX_Control(pDX, IDC_APPPG_STATIC_ADJDES_PB, m_lblInvoiceTotals);
}

BEGIN_MESSAGE_MAP(CPPG_APEnterBillsDetail, CCMSPropertyPage)
	ON_BN_CLICKED(IDC_APPPG_CLEARGRID_BTN_PB, &CPPG_APEnterBillsDetail::OnBnClickedApppgCleargridBtnPb)
END_MESSAGE_MAP()

// CPPG_APEnterBillsDetail message handlers
BOOL CPPG_APEnterBillsDetail::OnInitDialog()
{
	//Initialize business logic's UIBroker before creating
	//child controls.
	m_clsBusinessLogic.GetUIBroker().Init(&m_clsGrid);

	__super::OnInitDialog();

	InitGrid();
	SetupLayoutManager();
	LoadResources();

	return TRUE;
}

void CPPG_APEnterBillsDetail::InitGrid(void)
{
	if (!m_bGridAttached)
	{
		m_bGridAttached = m_clsGrid.AttachGrid(this, IDC_APF_GRIDHOLDER_PB);
		ASSERT(m_bGridAttached);
		m_clsGrid.AdjustComponentSizes();
		m_clsGrid.SetUserSizingMode(FALSE);
		m_clsGrid.RedrawAll();
		m_clsGrid.m_bEditMode = false;
		m_clsGrid.LockColumns(2);
		//m_clsGrid.SetDlgCtrlID(1);
	}

	//get the height, width and store them for grid resizing AES
	CRect Rect;
	CWnd *pWnd = GetDlgItem(IDC_APF_GRIDHOLDER_PB);			//this resource is the rect of the grid
	pWnd->GetWindowRect(&Rect);								//get rect
	ClientToScreen(&Rect);									//line it up

	m_nGridWidth = Rect.Width();							//store it
	m_nGridHeight = Rect.Height();							//"      "

	GetWindowRect(&Rect);									//get rect
	ClientToScreen(&Rect);									//line it up

	m_nPageWidth = Rect.Width();							//store it
	m_nPageHeight = Rect.Height();							//"      "
}

void CPPG_APEnterBillsDetail::ResizeForImmediate(bool bolImmediate)
{
	UNREFERENCED_PARAMETER(bolImmediate);
	//if (!::IsWindow(GetSafeHwnd() ) ) return;

	//SetWindowPos(NULL, 0, 0, m_nPageWidth, bolImmediate ? m_nPageHeight -21 : m_nPageHeight, SWP_NOZORDER | SWP_NOMOVE);

	//CWnd * const pWnd = GetDlgItem(IDC_APF_GRIDHOLDER_PB);					//get window(grid) to resize
	//pWnd->SetWindowPos(NULL, 0, 0, m_nGridWidth, bolImmediate ? (m_nGridHeight - 21) : m_nGridHeight, SWP_NOZORDER | SWP_NOMOVE);	//make grid smaller for immediate

	//UpdateLayoutManager();

//sb - 07-sep	m_clsGrid.ShowWindow(SW_HIDE);
//	m_clsGrid.ShowWindow(SW_SHOWNORMAL);
}

void CPPG_APEnterBillsDetail::LoadResources()
{
	SetResourceText(IDC_APPPG_CLEARGRID_BTN_PB, IDS_CLEAR_GRID);
	SetResourceText(IDC_APPG_LBL_LINEREF_PB, IDS_TRANS_LINE_DESC);
	SetResourceText(IDC_APPPG_LBL_ADJDES_PB, IDS_AP_INVTOTAL);

	m_btnClearGrid.ShowWindow(CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::EnterBills ? SW_SHOWNORMAL : SW_HIDE);
	m_btnClearGrid.EnableWindow(CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::EnterBills);
}

void CPPG_APEnterBillsDetail::SetupLayoutManager()
{
	if (!m_LayoutManager.IsAttached()) m_LayoutManager.Attach(this);		//attach the dialog
	m_LayoutManager.RemoveAllChildren();

	//*********Spacing Variables**********************
	//int nBorder = 10;			//Outside border
	//int nLblVerticalSpace = 5;		//spacing between record navigation buttons
	//int nVerticalSpace = 2;	//spacing vertically between items

	//int n8Space = 8;			//Outside border

	m_LayoutManager.AddChild(&m_clsGrid, FALSE);
	m_LayoutManager.SetConstraint(&m_clsGrid, OX_LMS_TOP, OX_LMT_SAME, 10);
	m_LayoutManager.SetConstraint(&m_clsGrid, OX_LMS_LEFT, OX_LMT_SAME, 10);
	m_LayoutManager.SetConstraint(&m_clsGrid, OX_LMS_RIGHT, OX_LMT_SAME, -10);

	m_LayoutManager.AddChild(IDC_APPPG_CLEARGRID_BTN_PB, FALSE);
	m_LayoutManager.SetConstraint(IDC_APPPG_CLEARGRID_BTN_PB, OX_LMS_LEFT, OX_LMT_SAME, 0, (UINT)m_clsGrid.GetDlgCtrlID());
	m_LayoutManager.SetConstraint(IDC_APPPG_CLEARGRID_BTN_PB, OX_LMS_BOTTOM, OX_LMT_SAME, -5);

	m_LayoutManager.AddChild(IDC_APPG_LBL_LINEREF_PB, FALSE);
	m_LayoutManager.SetConstraint(IDC_APPG_LBL_LINEREF_PB, OX_LMS_LEFT, OX_LMT_OPPOSITE, 10, IDC_APPPG_CLEARGRID_BTN_PB);
	m_LayoutManager.SetConstraint(IDC_APPG_LBL_LINEREF_PB, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APPPG_CLEARGRID_BTN_PB);

	m_LayoutManager.AddChild(IDC_APPG_STATIC_LINEREF_PB, FALSE);
	m_LayoutManager.SetConstraint(IDC_APPG_STATIC_LINEREF_PB, OX_LMS_LEFT, OX_LMT_OPPOSITE, 5, IDC_APPG_LBL_LINEREF_PB);
	m_LayoutManager.SetConstraint(IDC_APPG_STATIC_LINEREF_PB, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APPPG_CLEARGRID_BTN_PB);

	m_LayoutManager.AddChild(IDC_APPPG_STATIC_ADJDES_PB, FALSE);
	m_LayoutManager.SetConstraint(IDC_APPPG_STATIC_ADJDES_PB, OX_LMS_RIGHT, OX_LMT_SAME, 0, (UINT)m_clsGrid.GetDlgCtrlID());
	m_LayoutManager.SetConstraint(IDC_APPPG_STATIC_ADJDES_PB, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APPPG_CLEARGRID_BTN_PB);

	m_LayoutManager.AddChild(IDC_APPPG_LBL_ADJDES_PB, FALSE);
	m_LayoutManager.SetConstraint(IDC_APPPG_LBL_ADJDES_PB, OX_LMS_RIGHT, OX_LMT_OPPOSITE, -5, IDC_APPPG_STATIC_ADJDES_PB);
	m_LayoutManager.SetConstraint(IDC_APPPG_LBL_ADJDES_PB, OX_LMS_TOP, OX_LMT_SAME, 0, IDC_APPPG_CLEARGRID_BTN_PB);

	m_LayoutManager.SetConstraint((UINT)m_clsGrid.GetDlgCtrlID(), OX_LMS_BOTTOM, OX_LMT_OPPOSITE, -5, IDC_APPPG_CLEARGRID_BTN_PB);

	m_LayoutManager.RedrawLayout();
}

void CPPG_APEnterBillsDetail::UpdateLayoutManager()
{}

void CPPG_APEnterBillsDetail::OnBnClickedApppgCleargridBtnPb()
{
	const int nAnswer = CGBLForm::CMSMessageBox(this,				//send message to user, if they want clear grid
		IDS_PROMO_CODE_GRID_MSG,
		IDS_CLEAR_DETAIL,
		MB_YESNO + MB_ICONQUESTION);

	if (nAnswer == IDYES)
	{																	//get the answer
		m_clsGrid.SendMessage(WM_CMSGRID_CLEARGRID);
		m_clsGrid.SetFocus();							//set focus to the grid
		m_btnClearGrid.EnableWindow(false);
		CGBLForm::SendMessageToParent(this, WM_DIRTY);
	}
}

// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
void CPPG_APEnterBillsDetail::OnTotalsChanged()
{
	SetLineLabel(CAPEnterBillsTotalSharer::DetailLine());
	SetTotalsLabel(CAPEnterBillsTotalSharer::TotalAmount());
}

BOOL CPPG_APEnterBillsDetail::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	NMHDR * const pMessage = (NMHDR*)lParam;

	switch (pMessage->code)
	{
	case DIRTY:
	case WM_DIRTY:
		m_btnClearGrid.EnableWindow();
		CGBLForm::SendMessageToParent(this, WM_DIRTY);
		break;
	case WM_GOTOCELL:
	{
		APEnterBills::NMGOTOCELL&	nmHdr = (APEnterBills::NMGOTOCELL&)(*pMessage);
		m_clsGrid.QuickSetText(APEnterBills::DetailColumns::Extension, nmHdr.nRow, CGBLForm::ValueToCurrency(0.0, 4));
		m_clsGrid.GotoCell(nmHdr.nCol, nmHdr.nRow);
	}
	break;
	}

	return __super::OnNotify(wParam, lParam, pResult);
}

void CPPG_APEnterBillsDetail::FillControlMap(CXML& clsXML)
{
	clsXML.MySetElement(_T("0"), _T("Table1"), &m_clsGrid, READWRITE, GRIDTYPE);
}

void CPPG_APEnterBillsDetail::ChangeMode(enmFormModes nMode)
{
	switch (nMode)
	{
	case MODE_ADD:
		if (m_bGridAttached)
		{
			EnableWindow(TRUE);
			m_clsGrid.m_bEditMode = true;
			m_clsGrid.ResetGrid();
		}
		m_btnClearGrid.EnableWindow(FALSE);
		break;

	case MODE_EDIT:
		EnableWindow(TRUE);
		m_clsGrid.m_bEditMode = true;
		m_btnClearGrid.EnableWindow(TRUE);
		break;

	case MODE_VIEW:
		m_clsGrid.m_bEditMode = false;
		m_btnClearGrid.EnableWindow(FALSE);
		break;
	};
}

void CPPG_APEnterBillsDetail::SetFocus(int intColumn, long lngRow)
{
	m_clsGrid.SetFocus();
	m_clsGrid.GotoCell(intColumn, lngRow);
	m_clsGrid.RedrawAll();
}

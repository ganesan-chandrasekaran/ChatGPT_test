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
 /*
 Modification History:

 Date:			06/25/2003
 Modified By:	PGP
 Changes:		Modified to accommodate account control as an embedded grid control
				 Changed functions:
				 1. OnSetFocus
				 2. OnNotify
				 3. OnAcctCtrlStart
				 4. OnAcctCtrlFinish
				 5. OnCellChange
				 6. MoveToCell
				 New functions: Split functionality of MoveToCell into two for ease of explicit calls.
				 1. MoveToNextCell
				 2. MoveToPrevCell
				 New constants:
				 1. CMSGRID_N_MOVEUP			//gblconstants.h
				 2. CMSGRID_N_MOVEDOWN		//gblconstants.h
				 3. GRD_GRIDACCTCTRL			//cmsgrid.h
				 4. IDC_GRIDACCTCTRL			//cmsgrid.h

 Date:			10/17/2003
 Modified By:	PGP, Control Z-Order Issue reported by Dan Garret.
 Changes:		Changed creation of embedded controls, changed parent from this to thes->m_CUGGrid.
				 Z-Order problem as embedded controls shows over other windows that are children of the
				 grid. Embedded controls needed to be created as children of the grid window inside CUGCtrl.

 Date:			11/28/2003
 Modified By:	PGP
 Changed:		1. Added variable m_bEmbeddedInitDone to ensure initialize of embedded controls on setfocus.
				 2. Removed duplicate code to initialize embedded controls.
				 3. Removed function OnAcctCtrlStart  (Covered by CCtrlHelper)
				 4. Removed function OnAcctCtrlFinish (Covered by CCtrlHelper)
 */

#include "StdAfx.h"
#include "CMSGrid.h"
#include "EmbeddedGridCtrl.h"
#include "..\GBLForms\Lookup.h"
#include "..\cmsdll\GBLText.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

/////////////////////////////////////////////////////////////////////////////
// CCMSGrid - constructor
CCMSGrid::CCMSGrid()
	: m_bKeepColor(false)
	, m_bHasLookup(false)
	, m_bDisableTabWithinGrid(false)
	, m_pNumericLookupControl(NULL)
	, m_pGridCurrencyLookupControl(NULL)
	, m_pStringMaskedEditControl(NULL)
	, m_pNumericMaskedEditControl(NULL)
	, m_pFocusEditControl(NULL)
	, m_bolColSizing(false)
	, m_intColSizingCol(-1)
	, m_lngColSizingRow(-1)
	, m_bOnComboFinish(false)
	, m_bCMSOnCanMove(false)
	, m_bCMSGridEntry(false)
	, m_bCurrencyFractionalCount(false)
	, m_bGridShowCtrl(false)
	, m_bGridEditMode(false)
	, m_bShowDateCtrlDropDowns(true)	// begbert 03-13-2014 PBI 18004 : Exposed the ability to disable the date drop down calendar functionality
	, m_bBlockDateCtrlValidationMessage(false)	// begbert 03-28-2014 Bug 18571 : Prevents dates in the grid from displaying validation messages
	, m_dpi(-1)
{
	//These are the default for variables, if you want to change the you can in the constructor of the new class.AES
	si = g_pGBLSystemInformationGBLForms;
	m_bHighlightRow = false;
	m_nFirstViewableCol = 0;
	m_CanView = false;
	m_bDrawRec = true;
	m_bEditCell = false;
	m_bDisableTab = false;
	m_bNoHorizontalLines = false;
	m_szStartClear = "0";
	m_bShiftKey = false;
	m_bDirtyCell = false;
	m_bDeleteRow = false;
	m_bInsertRow = false;
	// controls for editing
	m_pNumEdit = NULL;				// numeric edit
	m_pCharEdit = NULL;				// character edit
	m_pCurEdit = NULL;				// currency edit
	m_pAccountControl = NULL;		// reference to the account control class
	m_pAccountControlNoFund = NULL;	// begbert 03-22-2011 1-35267 : added this
	m_pCombobox = NULL;				// combobox pointer
	m_pDatePickerCtrl = NULL;		// DatePickerControl pointer
	m_pStringEditControl = NULL;	//Autosize edit for strings fields.
	m_pAutoFillEditControl = NULL;	//autofill edit control
	m_pCurrencyEditControl = NULL;	//embedded currency edit
	m_pNumericEditControl = NULL;	//embedded number edit

	m_bDummyDirty = false;
	m_pbParentDirty = &m_bDummyDirty;
	m_bAttached = false;			// default ot false the attachment of the account control since we multi-pass OnStartEdit
	m_nAcctCtrlCol = 0;				// default to col 0 the column of the account control since it may change during account number edit
	m_lAcctCtrlRow = 0;				// default to row 0 the row of the account control since it may change during account number edit
	m_szTempAcctNumber = _T("");	// default to empty string the temporary account number
	m_bAccountReady = false;		// default ot false the account control is done and the account number is ready to be used
	m_bNoNegativeNumber = false;		// start so the neg can be entered
	m_nHeaders = 1;
	m_bFirstTimeFocus = true;		//Do not change from true AES
	m_nNumberofListItems = 8;		//defaults to 8 item in the combo list box AES
	m_bLeftClick = false;
	m_szWindowText = "";
	m_bCMBAttached = false;

	m_bStartEditOnLClick = false;//flag to delay edit on mouse click
	m_pMyProps.bSkipGetGridData = false;

	//Peter Ringering - 10/30/2003 - 1-8590
	m_pclsUGGridHelper = new CCMSUGGridHelper;
	SetNewGridClass(m_pclsUGGridHelper);

	m_bEmbeddedInitDone = false;

	m_pCtrlHelper = new CCMSGridCtrlHelper(this);


	m_bHasFocus = false;
	m_bButtonsAddedToExclusion = false;

	//1-8708 1-8719 AES This is the pointer to use to get focus of the lookup to make sure there is no child forms left open.
	m_pLookup = NULL;
	//number of rows to iterate inorder to skip disabled rows.
	m_nSkipRowLevel = 0;

	// InTimeTec: 10/18/2013: HS: Bug 610:D_AR - AR Enter Payments/Adjustments grid shows incorrect amount when using up arrow
	m_bDeletingLastRow = false;
	m_bHideLastVisibleControl = false;
	// InTimeTec: 10/31/2013 : HS : Bug 9608: DEV_CT_Custom Options tab, Module Preferences form, Location/File Name field focus not moving using mouse click on next detail line
	m_bPreventTabOut = false;
	// InTimeTec: End
	// InTimeTec: 02/11/2014 : TKG : Bug 13359 : D_IN_Double IN Invalid Alias when saving a duplicate alias
	m_bForceEditFinish = false;
	// InTimeTec: End
}

/////////////////////////////////////////////////////////////////////////////
// CCMSGrid - destructor
CCMSGrid::~CCMSGrid()
{
	//delete pointers to cms edit class
	delete m_pNumEdit;
	delete m_pCharEdit;
	delete m_pCurEdit;
	delete m_pAccountControl;
	delete m_pAccountControlNoFund;	// begbert 03-22-2011 1-35267 : added this
	delete m_pCombobox;
	delete m_pDatePickerCtrl;
	delete m_pStringEditControl;
	delete m_pAutoFillEditControl;
	delete m_pCurrencyEditControl;
	delete m_pNumericEditControl;
	zap(m_pNumericLookupControl);
	zap(m_pGridCurrencyLookupControl);
	zap(m_pStringMaskedEditControl);
	zap(m_pNumericMaskedEditControl);

	delete m_pCtrlHelper;
	m_pCtrlHelper = NULL;

	//Peter Ringering - 10/30/2003 - 1-8590
	delete m_pclsUGGridHelper;
	m_pclsUGGridHelper = NULL;
	m_CUGGrid = NULL;

}

/***************************************************
Message Map
	Processes default windows messages
****************************************************/

/////////////////////////////////////////////////////////////////////////////
//
BEGIN_MESSAGE_MAP(CCMSGrid, CUGCtrl)
	ON_WM_VSCROLL()
	ON_WM_HSCROLL()
	ON_COMMAND(IDS_GBL_GRID_MENU_DELETE_ROW, &CCMSGrid::OnCommandDeleteRow)
	ON_MESSAGE(WM_CMSGRID_CAN_DELETE_ROW, &CCMSGrid::OnCanDeleteRow)
	ON_MESSAGE(WM_CMSGRID_GET_CONTEXTMENU, &CCMSGrid::OnGetContextMenu)
	ON_MESSAGE(WM_CMSGRID_CONTEXTMENUCOMMAND, &CCMSGrid::OnContextMenuCommand)
	ON_MESSAGE(WM_ESCAPE_KEY_PRESS, &CCMSGrid::OnEscKey)
	ON_MESSAGE(WM_CMS_CTRL_CHAR, &CCMSGrid::OnEmbeddedCharDown)
	ON_MESSAGE(WM_CMS_CTRL_KEYDOWN, &CCMSGrid::OnEmbeddedKeyDown)
	ON_MESSAGE(CMS_MSG_UNDERLINE_GRID_COL, &CCMSGrid::OnUnderLineColHeading)
	ON_MESSAGE(WM_CMS_GETICMSGRID, &CCMSGrid::OnGetICMSGrid)
	ON_MESSAGE(WM_CMSGRID_THLCLICKED, &CCMSGrid::OnCMS_THClicked)
	ON_MESSAGE(WM_CMSGRID_INVALIDATE, &CCMSGrid::OnCMS_Invalidate)
	ON_REGISTERED_MESSAGE(WM_GOTO_CELL, &CCMSGrid::OnGotoCell)
	ON_REGISTERED_MESSAGE(WM_CMSLISTCTRL_ITEM_CHECKED, &CCMSGrid::OnListItemChecked)
	ON_REGISTERED_MESSAGE(WM_CMSLISTCTRL_SELECTIONS, &CCMSGrid::OnListItemsSelected)
	ON_REGISTERED_MESSAGE(WM_CMSLISTCTRL_FILTER_DATA, &CCMSGrid::OnListItemsFilter)
END_MESSAGE_MAP()

LRESULT CCMSGrid::OnGotoCell(WPARAM wParam, LPARAM lParam)
{
	static bool	bolRecursion = false;
	if (bolRecursion) return (LRESULT)1;

	bolRecursion = true;
	GotoCell((int)wParam, (long)lParam);
	bolRecursion = false;

	return (LRESULT)1;
}

LRESULT	CCMSGrid::OnListItemChecked(WPARAM wParam, LPARAM lParam)
{
	FireEvent(WM_CMSLISTCTRL_ITEM_CHECKED, *(CCMSMessage*)lParam);
	return (LRESULT)1;
}

LRESULT	CCMSGrid::OnListItemsSelected(WPARAM wParam, LPARAM lParam)
{
	FireEvent(WM_CMSLISTCTRL_SELECTIONS, *(CCMSMessage*)lParam);
	return (LRESULT)1;
}

LRESULT	CCMSGrid::OnListItemsFilter(WPARAM wParam, LPARAM lParam)
{
	FireEvent(WM_CMSLISTCTRL_FILTER_DATA, *(CCMSMessage*)lParam);
	return (LRESULT)1;
}

//
LRESULT CCMSGrid::OnUnderLineColHeading(WPARAM wParam, LPARAM lParam)
{
	QuickSetFont((int)wParam, -1, lParam ? &si->Drawing.Fonts.NormalUnderline : &si->Drawing.Fonts.Normal);
	return TRUE;
}

void CCMSGrid::OnCommandDeleteRow()
{
	if (m_bDeleteRow)
	{
		OnDeleteRow(GetCurrentRow());
		//1-17809 AES Needed to set the grid as dirty. After you retrieve a record and delete the row
		CGBLForm::SendMessageToParent(this, WM_DIRTY);

	}
}

//Returns the value of m_bDeleteRow
LRESULT CCMSGrid::OnCanDeleteRow(WPARAM wParam, LPARAM lParam)
{
	return m_bDeleteRow;
}

//Get the context menu
LRESULT CCMSGrid::OnGetContextMenu(WPARAM wParam, LPARAM lParam)
{
	CMenu* pPopup = (CMenu*)lParam;
	GetContextMenu(pPopup, GetCurrentRow(), GetCurrentCol());
	return 0;
}

LRESULT CCMSGrid::OnContextMenuCommand(WPARAM wParam, LPARAM lParam)
{
	//sb - send a message back to derived class to give it a chance to set the m_bDelete flag to true or false;
	SendMessage(WM_CMSGRID_CONTEXTMENU_QUERY_DELETE);
	return OnCMSMenuCommand(GetCurrentCol(), GetCurrentRow(), (int)lParam);
}

// Function name   : CGRD_APPayBillsDetail::ShowColumn
// Description     : Show or hide specific columns.
// Return type     : void
// Argument        : __int32 n32Col - The column number
// Argument        : __int32 mode - SW_HIDE or SW_NORMAL
void CCMSGrid::ShowColumn(__int32 n32Col, __int32 mode)
{
	CString szID;
	szID.Format(_T("%d"), n32Col);
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	// hide or show columns.
	if (mode == SW_HIDE)
	{
		SetColWidth(n32Col, 0);
		m_pMyProps.bAllowFocus = false;
		m_pMyProps.bVisible = false;
		m_pMyProps.bSkipColumn = true;
		m_mapcolumninfo[szID] = m_pMyProps;
	}
	if (mode == SW_NORMAL)
	{
		SetColWidth(n32Col, m_pMyProps.nDefaultColumnWidth);

		// DTG, 7.21.2004, if programmer wants it false leave it false.
		if (m_pMyProps.bAllowFocus == false)
			m_pMyProps.bAllowFocus = false;
		else
			m_pMyProps.bAllowFocus = true;

		m_pMyProps.bVisible = true;
		m_pMyProps.bSkipColumn = false;
		m_mapcolumninfo[szID] = m_pMyProps;
	}

	RedrawAll();
}

//Helper function to return the visible status of a column
//As part of fixing Defect ID 1-28429, PGP(11-04-2007)
bool CCMSGrid::IsColumnVisible(__int32 n32Column)const
{
	bool bReturn = false;
	CString szID;
	szID.Format(_T("%d"), n32Column);
	COLPROPS props;
	if (m_mapcolumninfo.Lookup(szID, props) == TRUE)
		bReturn = props.bVisible == TRUE ? true : false;
	return bReturn;
}

// Function name   : CCMSGrid::ChangeColumnHeading
// Description     : Change column heading on the fly.
// Return type     : void
// Argument        : __int32 n32Col
// Argument        : CString szHeadingText
void CCMSGrid::ChangeColumnHeading(__int32 n32Col, CString szHeadingText)
{
	CUGCell	Hdcell;
	CString szID;
	// set ID
	szID.Format(_T("%d"), n32Col);
	// Get properties.
	m_mapcolumninfo.Lookup(szID, m_pMyProps);
	// Set heading text.
	m_pMyProps.szHeadingText = szHeadingText;
	// Set property.
	m_mapcolumninfo[szID] = m_pMyProps;
	// Set heading cell text.
	Hdcell.SetText(m_pMyProps.szHeadingText);
	// Get current color
	COLORREF myClr = Hdcell.GetBackColor();
	// if the color is not blue then make it dark gray.
	if (!(myClr == RGB(0, 0, 255)))
		Hdcell.SetBackColor(RGB(130, 130, 130));
	// Set defaults.
	Hdcell.SetAlignment((short)m_pMyProps.nAlignment);
	Hdcell.SetFont(&si->Drawing.Fonts.Normal);
	Hdcell.SetBorder(UG_BDR_LTHIN);     // (get left line)
	Hdcell.SetBorder(UG_BDR_RTHIN);     // (get right line)
	Hdcell.SetBorderColor(&si->Drawing.Pens.Gray); // (set line to white)
	// Set cell with properties.
	SetCell(m_pMyProps.nOrder, -1, &Hdcell);
	// re-draw all
	RedrawAll();
}

/////////////////////////////////////////////////////////////////////////////
// OnSetup -
void CCMSGrid::OnSetup()
{
	//Defect ID 1-10902, Design document: Standards.doc - 04/05/2004
	//PGP(05/18/2004) - Enable hints in grid. See CCMSGrid::OnHint. If tooltips need
	//to be turned off for any specific grid, call UseHints(FALSE) after calling CCMSGrid::OnSetup.
	UseHints(TRUE);

	//will force the font you specify to the default setting without having to set each cell individually AES
	CUGCell    cell;
	GetGridDefault(&cell);
	cell.SetFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
	SetGridDefault(&cell);
	EnableCellOverLap(FALSE);
	EnableMenu(TRUE);
}

//
bool CCMSGrid::InitPropertiesToAllCell()
{
	try
	{
		for (int j = 0; j <= m_nRows; j++)
		{
			InitPropertiesToRow(j);
		}
	}
	catch (_com_error& e)
	{
		// if problems, handle and display errors.
		CGBLForm::HandleError(e);
		return false;
	}
	return true;
}

bool CCMSGrid::InitPropertiesToRow(long lRow)
{
	try
	{
		CString	  szID(_T(""));
		CUGCell  cell;
		CMapColumnInfo& map = m_mapcolumninfo;
		POSITION  pos = map.GetStartPosition();

		while (pos)
		{	//set the cells header text and size

			map.GetNextAssoc(pos, szID, m_pMyProps);

			InitPropertiesToCell(m_pMyProps.nOrder, lRow);
		}
	}
	catch (_com_error& e)
	{
		// if problems, handle and display errors.
		CGBLForm::HandleError(e);
		return false;
	}
	return true;
}

bool CCMSGrid::InitPropertiesToColumn(int nCol)
{
	/*try
	{
		for (int j = 0; j <= m_nRows; j++)
		{
			InitPropertiesToCell(nCol, j)
		}
	}
	catch (_com_error& e)
	{
		 if problems, handle and display errors.
		CGBLForm::HandleError(e);
		return false;
	}*/
	return true;
}

bool CCMSGrid::InitPropertiesToCell(int nCol, long lRow)
{
	try
	{
		CUGCell  cell;
		cell.SetAlignment((short)m_pMyProps.nAlignment);
		cell.SetDataType((short)CGBLForm::GetCellDataType(m_pMyProps.nDataType));
		cell.SetCellType(colprops.nCellType);
		cell.SetBackColor(m_pMyProps.nCellBackColor/*si->Drawing.Colors.White*/);
		cell.SetFont(&si->Drawing.Fonts.Normal);
		cell.SetText(_T(""));
		SetCell(nCol, lRow, &cell);
	}
	catch (_com_error& e)
	{
		// if problems, handle and display errors.
		CGBLForm::HandleError(e);
		return false;
	}
	return true;
}

/////////////////////////////////////////////////////////////////////////////
// OnVScroll - pass all scroll messages over to the scroll child 	window
void CCMSGrid::OnVScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar)
{
	//Scrolling, DON'T SHOW VALIDATION ERRORS!
	if (nSBCode != SB_ENDSCROLL)
	{
		AddToExclusionMap(m_CUGGrid->GetSafeHwnd());
	}

	UNREFERENCED_PARAMETER(pScrollBar);
	m_CUGVScroll->VScroll(nSBCode, nPos);

	//End Scrolling, SHOW VALIDATION ERRORS AGAIN!
	if (nSBCode == SB_ENDSCROLL)
	{
		RemoveFromExclusionMap(m_CUGGrid->GetSafeHwnd());
		m_pCtrlHelper->ParentScrolled();
	}
}

/////////////////////////////////////////////////////////////////////////////
// OnHScroll - pass all scroll messages over to the scroll child window
void CCMSGrid::OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar)
{
	//Scrolling, DON'T SHOW VALIDATION ERRORS!
	if (nSBCode != SB_ENDSCROLL)
	{
		AddToExclusionMap(m_CUGGrid->GetSafeHwnd());
	}

	//Defect ID 1-9444, Commented the nPos = 2 line.PGP(12/29/2003)
	//nPos=2;
	UNREFERENCED_PARAMETER(pScrollBar);
	m_CUGHScroll->HScroll(nSBCode, nPos);

	//End Scrolling, SHOW VALIDATION ERRORS AGAIN!
	if (nSBCode == SB_ENDSCROLL)
	{
		RemoveFromExclusionMap(m_CUGGrid->GetSafeHwnd());
		//Defect ID 1-4059, PGP(10/12/2004) - Moved scroll notification to helper
		//here so that we do it only when scroll ends.
		m_pCtrlHelper->ParentScrolled();
	}
}

/////////////////////////////////////////////////////////////////////////////
// OnEditStart - called at the beginning of the cell editing
//Defect ID 1-9801, PGP(02/05/2004), Removed calls to SetDirtyColumn on edit start.
int CCMSGrid::OnEditStart(int col, long row, CWnd** edit)
{
	// 1-7838, DTG, 11.4.2003, If bk color is gray return, (read-only cell)
	CUGCell cell;
	//******* Get cell 0,0 background color
	GetCell(col, row, &cell);
	if (cell.GetBackColor() == si->Drawing.Colors.Gray)
		return FALSE;

	// mask edit control will be set once a cell has mask string set
	// we always want the initials to be in uppercase, modify the style of
	// the edit control itself
	GetCell(col, row, &cell);
	CString szID;
	m_bDirtyCell = false;
	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	if (m_mapcolumninfo.Lookup(szID, m_pMyProps) == FALSE)
		return FALSE;

	if (!m_pMyProps.bAllowEdit)
		return FALSE;

	switch (CGBLForm::GetCellDataType(m_pMyProps.nDataType))
	{
	case UGCELLDATA_NUMBER:
	{
		CCMSNumericEdit* pEdit = NULL;
		if (m_pMyProps.nDataType == UGCELLDATA_NUMBER)
			pEdit = m_pNumericEditControl;
		else
			pEdit = m_pNumericLookupControl;

		ASSERT(pEdit->GetSafeHwnd() != NULL);
		m_pFocusEditControl = pEdit;

		// 1-10358, DTG, 2.24.2004, turn off negative number if set in column setup.
		//PTR.04.01.2005.1-16402 - Allow negatives if specified in the column setup.
		pEdit->m_bNoNegativeNumber = !m_pMyProps.bAllowNegNumbers;

		pEdit->m_bNegativeValue = false;
		pEdit->SetDecimalDigitCount(m_pMyProps.nDecimalDigitCount);
		pEdit->SetFractionalDigitCount(m_pMyProps.nFractionalDigitCount);
		pEdit->SetShowLeadingZero(true);
		// DG - 1-4664, 4/25/2003, add this if block.
		// if negative number input from user then change colors.
		if (m_pMyProps.nDataType == UGCELLDATA_NUMBER)
		{
			pEdit->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black, true);
			pEdit->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
			pEdit->SetNegativeTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
			if (bNeg) // bNeg is a private member.
				//PTR.04.01.2005 - Duplicate Code.
				//{
				//	pEdit->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black,true) ;
				//	pEdit->SetNegativeTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;
				//	pEdit->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;

				bNeg = false; // toggle back to normal.
			//}
			//else
			//{
			//	pEdit->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black,true) ;
			//	pEdit->SetNegativeTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;
			//	pEdit->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;
			//}
		}
		else
		{
			if (bNeg) // bNeg is a private member.
				bNeg = false; // toggle back to normal.
		}
		if (m_pMyProps.bPercentEdit)
			pEdit->SetMask(_T("#%"));
		else
			pEdit->SetMask(_T("#"));
	}
	break;
	case UGCELLDATA_CURRENCY:
	{
		CCMSCurrencyEdit* pEdit = NULL;
		if (m_pMyProps.nDataType == UGCELLDATA_CURRENCY)
			pEdit = m_pCurrencyEditControl;
		else
			pEdit = m_pGridCurrencyLookupControl;

		ASSERT(pEdit->GetSafeHwnd() != NULL);
		m_pFocusEditControl = pEdit;

		// 1-10358, DTG, 2.24.2004, turn off negative number if set in column setup.
		if (m_pMyProps.bAllowNegNumbers)
		{
			pEdit->SetNegativeFormat(si->Localization.CurrencyNegativeTemplate);	//PTR.07.18.2005.1-20173
			pEdit->m_bNoNegativeNumber = false;	// begbert 05-09-2008 : this was missing
		}
		else
			pEdit->m_bNoNegativeNumber = true;

		CString szText;
		cell.GetText(&szText);
		pEdit->m_bNegativeValue = (szText.Find(_T("(")) != -1);
		pEdit->SetDecimalDigitCount(m_pMyProps.nDecimalDigitCount);
		//if you put this line of code in and it is not working right because I took it out come and talk to me Andy Swanson. 12/8/03
		//m_pCurEdit->SetDecimalDigitCount(g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalDigits) ;
		//this if what is should be AES
		//PTR.04.26.2005.1-16392 - See comments in .h for more info.
		if (m_bCurrencyFractionalCount)
		{
			pEdit->SetFractionalDigitCount(m_pMyProps.nFractionalDigitCount);
		}
		else
		{
			pEdit->SetFractionalDigitCount(g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalDigits);
			//Added to change the decimal count from default of 2 to 4 when needed.
			if (m_pMyProps.nFractionalDigitCount > 2)//if the property is set to more then 2, use it. AES
			{
				pEdit->SetFractionalDigitCount(m_pMyProps.nFractionalDigitCount);
			}
		}

		//Peter Ringering - 12/30/2004 - Currency Lookups look like normal autofill edits.
		if (m_pMyProps.nDataType == UGCELLDATA_CURRENCY)
		{
			// DG - 1-4664, 4/25/2003, add this if block.
			// if negative number input from user then change colors.
			if (bNeg) // bNeg is a private member.
				//PTR.04.01.2005 - Duplicate Code.
				//{
				//	pEdit->SetNegativeTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;
				//	pEdit->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black,true) ;
				//	pEdit->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White,true) ;

				bNeg = false; // toggle back to normal.
			//}
			//else
			//{
			pEdit->SetNegativeTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
			pEdit->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black, true);
			pEdit->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
			//}
			// DG
		}
		else
		{
			if (bNeg) // bNeg is a private member.
				bNeg = false; // toggle back to normal.
		}

		pEdit->SetShowLeadingZero(true);
	}
	break;
	case GRD_MASKEDSTRING:
	case GRD_MASKEDNUMBER:
	{
		COXMaskedEdit* pEdit = m_pStringMaskedEditControl;
		UINT uiID = IDC_GRIDEDIT;
		if (CGBLForm::GetCellDataType(m_pMyProps.nDataType) == GRD_MASKEDNUMBER)
		{
			pEdit = m_pNumericMaskedEditControl;
			uiID = IDC_GRIDMASKEDNUMBER;
		}
		ASSERT(pEdit->GetSafeHwnd() != NULL);
		m_pFocusEditControl = pEdit;

		/////////////////////////////////////////////////////////////
		// DTG, 7.14.2004, Change edit control alignment on the fly.
		//                 Could be used for other style changes as well.
		//                 Could also be made into a method.
		/////////////////////////////////////////////////////////////
		DWORD dwExtraFlags = 0;

		INT32 nControlAlignment = UG_ALIGNLEFT;
		DWORD dwStyle = pEdit->GetStyle();

		if (dwStyle & ES_LEFT)
			nControlAlignment = UG_ALIGNLEFT;
		else if (dwStyle & ES_RIGHT)
			nControlAlignment = UG_ALIGNRIGHT;
		else if (dwStyle & ES_CENTER)
			nControlAlignment = UG_ALIGNCENTER;

		if (nControlAlignment != m_pMyProps.nAlignment)
		{
			// Find and reset current alignment for the window.
			if (m_pMyProps.nAlignment == UG_ALIGNRIGHT)
				dwExtraFlags |= ES_RIGHT;
			else if (m_pMyProps.nAlignment == UG_ALIGNCENTER)
				dwExtraFlags |= ES_CENTER;
			else if (m_pMyProps.nAlignment == UG_ALIGNLEFT)
				dwExtraFlags |= ES_LEFT;
			//PTR.04.01.2005.1-16402
			//if (CGBLForm::GetCellDataType(m_pMyProps.nDataType) == GRD_MASKEDNUMBER)
			//	dwExtraFlags |= ES_NUMBER ;

			// new window rect
			CRect clsRect;
			// Get current rect
			pEdit->GetWindowRect(&clsRect);
			// adjust to client
			ScreenToClient(&clsRect);
			// destroy existing window and create a new one with the correct alignment.
			pEdit->DestroyWindow();
			// Recreate window
			pEdit->CreateEx(WS_EX_CLIENTEDGE, _T("EDIT"), _T(""), WS_CHILD | ES_WANTRETURN | dwExtraFlags, clsRect, this, uiID);
			pEdit->SetFont(&si->Drawing.Fonts.Normal);
			/////////////////////////////////////////////////////////////////
		}
		pEdit->SetLimitText((UINT)m_pMyProps.nMaxDataWidth);

		// EK - 11/18/03 - 1-8957 - Set Edit Box style to Upper Case if the column property "ForceUpperCase" is set
		//Defect ID 1-9889, PGP(02/05/2004), force to uppercase if uppercase is available,
		//else remove ES_UPPERCASE style. do not force lowercase otherwise.
		//pEdit->ModifyStyle(0, m_pMyProps.bForceUpperCase?ES_UPPERCASE:ES_LOWERCASE) ;
		if (m_pMyProps.bForceUpperCase)
			pEdit->ModifyStyle(0, ES_UPPERCASE);
		else
			pEdit->ModifyStyle(ES_UPPERCASE, 0);

		pEdit->EmptyData();
		pEdit->SetWindowText(_T(""));
		pEdit->SetMask(m_pMyProps.szMask);
	}
	break;
	case UGCELLDATA_STRING:
	{
		ASSERT(m_pStringEditControl->GetSafeHwnd() != NULL);
		m_pFocusEditControl = m_pStringEditControl;

		/////////////////////////////////////////////////////////////
		// DTG, 7.14.2004, Change edit control alignment on the fly.
		//                 Could be used for other style changes as well.
		//                 Could also be made into a method.
		/////////////////////////////////////////////////////////////
		DWORD dwExtraFlags = 0;

		INT32 nControlAlignment = UG_ALIGNLEFT;
		DWORD dwStyle = m_pStringEditControl->GetStyle();

		if (dwStyle & ES_LEFT)
			nControlAlignment = UG_ALIGNLEFT;
		else if (dwStyle & ES_RIGHT)
			nControlAlignment = UG_ALIGNRIGHT;
		else if (dwStyle & ES_CENTER)
			nControlAlignment = UG_ALIGNCENTER;

		if (nControlAlignment != m_pMyProps.nAlignment)
		{
			// Find and reset current alignment for the window.
			if (m_pMyProps.nAlignment == UG_ALIGNRIGHT)
				dwExtraFlags |= ES_RIGHT;
			else if (m_pMyProps.nAlignment == UG_ALIGNCENTER)
				dwExtraFlags |= ES_CENTER;
			else if (m_pMyProps.nAlignment == UG_ALIGNLEFT)
				dwExtraFlags |= ES_LEFT;

			// new window rect
			CRect clsRect;
			// Get current rect
			m_pStringEditControl->GetWindowRect(&clsRect);
			// adjust to client
			ScreenToClient(&clsRect);
			// destroy existing window and create a new one with the correct alignment.
			m_pStringEditControl->DestroyWindow();
			// Recreate window
			m_pStringEditControl->CreateEx(WS_EX_CLIENTEDGE, _T("EDIT"), _T(""), WS_CHILD | ES_MULTILINE | ES_AUTOVSCROLL | ES_WANTRETURN | dwExtraFlags, clsRect, this, IDC_GRIDEDIT);
			m_pStringEditControl->SetFont(&si->Drawing.Fonts.Normal);
			/////////////////////////////////////////////////////////////////
		}
		m_pStringEditControl->SetLimitText((UINT)m_pMyProps.nMaxDataWidth);

		// EK - 11/18/03 - 1-8957 - Set Edit Box style to Upper Case if the column property "ForceUpperCase" is set
		//Defect ID 1-9889, PGP(02/05/2004), force to uppercase if uppercase is available,
		//else remove ES_UPPERCASE style. do not force lowercase otherwise.
		//m_pStringEditControl->ModifyStyle(0, m_pMyProps.bForceUpperCase?ES_UPPERCASE:ES_LOWERCASE) ;
		if (m_pMyProps.bForceUpperCase)
			m_pStringEditControl->ModifyStyle(0, ES_UPPERCASE);
		else
			m_pStringEditControl->ModifyStyle(ES_UPPERCASE, 0);

		m_pStringEditControl->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black, true);
		m_pStringEditControl->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
	}
	break;
	}
	return TRUE;
}

int CCMSGrid::OnEditFinish(int col, long row, CWnd* edit, LPCTSTR string, BOOL cancelFlag)
{
	//	int		lastCol = m_nCols-1;
	//	int		firstCol = 0;
	//	int		nColCheck = GetCurrentCol();

#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnEditFinish  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif

	CUGCell cell;
	GetCell(col, row, &cell);

	CString szID;
	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	if (m_mapcolumninfo.Lookup(szID, m_pMyProps))
		if (!m_pMyProps.szMask.IsEmpty())
			cell.SetMask(m_pMyProps.szMask);

	cell.SetBackColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White);
	cell.SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black);
	SetCell(col, row, &cell);
	RedrawCell(col, row);
	m_bEditCell = false;

	RedrawAll();

	return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// SetDirtyColumn - set the 1st column of the grid to:
//					"" if no data is in the row,
//					"0" if unchanged data is in the row, as after filling from database
//					"1" if a previously empty row now has data - will cause an "Insert"
//					"2" if a row had unchanged data, but is now changed - will cause an "Update"
//		Note: any insert ("1") will force the 1st row to a "1". This will cause the database to
//			drop all existing rows and Insert all the rows as new. This makes it so that we don't
//			need to try to synchronize inserted, updated, and deleted rows between the database
//			and the grid
void CCMSGrid::SetDirtyColumn(long row)	// row to work on
{
	CString szValue;
	CUGCell cell;
	GetCell(0, row, &cell);
	cell.GetText(&szValue);// get the value of the cell on the selected row

	if (szValue == "0")
	{					// was unchanged data
		cell.SetText(_T("2"));		// set to 'update'
		SetCell(0, row, &cell);
	}
	else if (szValue != "2")	// anything but 'update'
	{
		cell.SetText(_T("1"));
		SetCell(0, row, &cell);
		// set the 1st row to a 1 to force a  'delete' and insert of the whole grid
		GetCell(0, 0, &cell);				// the rest of the rows will be handled by the CXML object
		cell.SetText(_T("1"));
		SetCell(0, 0, &cell);
	}
	else if (szValue == "3") // 1-7844, DTG
	{
		cell.SetText(_T("3"));
		SetCell(0, row, &cell);
		// set the 1st row to a 1 to force a  'delete' and insert of the whole grid
		GetCell(0, 0, &cell);				// the rest of the rows will be handled by the CXML object
		cell.SetText(_T("3"));
		SetCell(0, 0, &cell);

	}

	*m_pbParentDirty = true;	// indirect reference to the dirty flag in the parent/buttons
	m_bDirtyCell = true;
	RedrawCell(0, row);
}

/////////////////////////////////////////////////////////////////////////////
// OnSetFocus - called when the grid gets focus
void CCMSGrid::OnSetFocus(int section)
{
	//1-8708 1-8719 AES It needs to get the focus of the lookup to make sure there is no child forms left open.
	//if(m_pLookup != NULL){
	//	if(m_pLookup->GetSafeHwnd()){									//is there a lookup
	//		if(m_pLookup->m_bCanceled){
	//			m_pLookup=NULL;											//cleanup set to null
	//		}else if(m_pLookup->ValidateChildForm()){							//call valid from lookup
	//			m_pLookup->GetParent()->PostMessage(WM_CLOSE, 0, 0);	//all good so close it
	//			m_pLookup=NULL;											//cleanup set to null
	//		}
	//	}
	//}
	//Conditional call to virtual function denoting true setfocus from an
	//outside control. PGP(12/23/2003)

	//PTR.03.12.2005 - multi-select mode is false when grid gets focus.
	if (m_GI && m_GI->m_multiSelectFlag)
	{
		SetMultiSelectMode(FALSE);
		ClearSelections();
	}

	RestoreFocus();

	if (!m_bHasFocus)
		NotifySetFocus();

	//	int		lastCol = m_nCols-1;
	//	int		firstCol = 0;
	int i;
	//int col,row,i;
	long lrow;
	CUGCell cell;
	//GetCell(col,row,&cell);
	int			col = GetCurrentCol();
	long		row = GetCurrentRow();

	//col=GetCurrentCol();
	//row=GetCurrentRow();
	lrow = GetCurrentRow();
	CString szID;
	int num_cols;
	CString szWindowText;
	num_cols = GetNumberCols();
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnSetFocus  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif
	szID.Format(_T("%d"), col);
	// if the main form is in a mode that allows setting focus the the grid
	if ((m_bEditMode) || (m_CanView))
	{
		//if(!bComboBoxLost){
		for (i = 0; i < num_cols; i++)
		{					// highlight the headers

			for (int j = 1; j <= m_nHeaders; j++)
			{
				GetCell(i, (-1 * j), &cell);
				cell.SetBackColor(RGB(24, 104, 128));	// begbert 10-04-2018 PBI 47270 : Change the header to a more cyan shade of blue.
				cell.SetTextColor(si->Drawing.Colors.White);
				cell.SetBorderColor(&si->Drawing.Pens.Blue);
				if (m_nHeaders > 1)
				{
					cell.SetBorder(/*UG_BDR_RTHIN|UG_BDR_LTHIN|*/UG_BDR_TTHIN | UG_BDR_BTHIN);
				}
				SetCell(i, (-1 * j), &cell);
			}
		}
		//}
		// get the column properties from the column map
		m_mapcolumninfo.Lookup(szID, m_pMyProps);
		if (m_bHighlightRow)
		{						// highlight the row
			CUGCell Newcell;
			//****** Declare all variables
			int rowValue;
			//****** Get the value of the current row
			GotoCol(m_nFirstViewableCol);
			rowValue = GetCurrentRow();
			for (int x = 0; x < m_nCols; x++)
			{
				if (rowValue >= 0)
				{
					GetCell(x, rowValue, &Newcell);
					Newcell.SetBackColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black);
					Newcell.SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White);
					SetCell(x, rowValue, &Newcell);
				}
			}
		}
		else
		{
			//do this when grid is receiving focus for first time
			//PGP(04/03/2003)
			if (m_bFirstTimeFocus)
			{
				//Add Scrollbars to map
				AddToExclusionMap(m_CUGHScroll->GetSafeHwnd());
				AddToExclusionMap(m_CUGVScroll->GetSafeHwnd());

				//move to the first col that is viewable AES
				//If first column is changed during first time, change the
				//lookup key for map and current column too.
				//PTR.03.21.2005.1-16703
				if (m_bCMSGridEntry)
				{
					m_bFirstTimeFocus = false;
					GotoTopLeftCell();
					SetLeftCol(0);
					col = m_nFirstViewableCol = GetCurrentCol();
					row = GetCurrentRow();
				}
				else
				{
					if (GotoCol(m_nFirstViewableCol) == UG_SUCCESS)
					{
						szID.Format(_T("%d"), m_nFirstViewableCol);
						col = m_nFirstViewableCol;
					}
					GotoRow(0);
					row = GetCurrentRow();
					m_bFirstTimeFocus = false;
				}
			}

			//Add MaintFormView Buttons to exclusion map if they exist and have not been added already
			if (!m_bButtonsAddedToExclusion)
				AddButtonsToExclusionMap();

			m_mapcolumninfo.Lookup(szID, m_pMyProps);

			//m_bInCallBack is set to true when OnEditFinish or OnEditStart
			//is being called from within CtrlHelper. Derived classes showing messageboxes
			//or dialogs within these calls will cause focus problems and multiple calls otherwise.
			//<TODO> make ctrlhelper handle this within.
			if (!m_bHasFocus)
			{
				//PGP(11/11/2005) CMSGridEntry responds to NotifySetFocus and
				//calls InitEmbeddedControls which leads to a minor recursion.
				//Set the focus flag to true to prevent that.
				if (m_bCMSGridEntry)
					m_bHasFocus = true;
				if (!m_pCtrlHelper->m_bInCallBack)
				{
					m_pCtrlHelper->HideVisibleCtrl();
					m_pCtrlHelper->ShowCtrl(col, row);
				}
				else
				{
					CWnd* pWnd = m_pCtrlHelper->GetVisibleCtrl();
					if (pWnd->GetSafeHwnd())
						pWnd->SetFocus();
				}
			}
			else//embedded ctrl is visible, but has no focus(scroll, click on header etc)
			{
				CWnd* pWnd = m_pCtrlHelper->GetVisibleCtrl();
				if (pWnd->GetSafeHwnd())
					pWnd->SetFocus();
			}

			//change cell type to drop list and extended property hidebutton PGP(07/11/2003)
			if (m_pMyProps.nCellType == UGCT_DROPLIST && row >= 0)
			{
				QuickSetCellType(col, row, UGCT_DROPLIST);
				QuickSetCellTypeEx(col, row, UGCT_DROPLISTHIDEBUTTON);
			}
		}
	}
	else
	{	// else focus can't be on the grid
		KillFocus();
	}

	//PTR.04.06.2005.1-16554
	//RedrawAll();
	__super::OnSetFocus(section);
	PostMessage(WM_CMSGRID_INVALIDATE);

	m_bHasFocus++;
}

/////////////////////////////////////////////////////////////////////////////
//
void CCMSGrid::KillFocus()
{

}

/////////////////////////////////////////////////////////////////////////////
//
void CCMSGrid::OnKillFocus(int section)
{
	if (m_pCtrlHelper->m_bInCallBack)
		return;
	//If the window which gained focus is a child of grid, no need to go further.
	//PGP(07/01/2003)
	HWND hWndFocus = ::GetFocus();
	if (hWndFocus != NULL && (::IsChild(m_hWnd, hWndFocus)))
		return;
	if (hWndFocus == m_hWnd)
		return;
	// begbert 07-18-2011 1-35977 : This was preventing the grid from detecting
	//   when the user tabbed out of it to another control on the same form.
	//if(hWndFocus != NULL && !(::IsChild(GetParentFrame()->m_hWnd, hWndFocus)))
	//	return ;

	m_pCtrlHelper->HideVisibleCtrl();

	//reset has focus variable and call virtual function to notify killfocus.
	ResetHasFocus();
	NotifyKillFocus();

	// 1-5786, DTG, added this flag to allow derived class to control the colors.
	if (m_bKeepColor)
		return;

	int col, row, i;
	CUGCell cell;
	int num_cols;
	num_cols = GetNumberCols();
	//GetCell(col,row,&cell);
	col = GetCurrentCol();
	row = GetCurrentRow();
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnKillFocus  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif

	CString szID;

	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	//change celltype to normal on killfocus. PGP(07/11/2003)
	if (row >= 0 && m_pMyProps.nCellType == UGCT_DROPLIST)
	{
		QuickSetCellType(col, row, UGCT_NORMAL);
	}

	if (!m_bEditCell)
	{
		for (i = 0; i < num_cols; i++)
		{
			//JKC  Do Not do this for CMSDateCtrl
//if((m_pMyProps.nDataType!=GRD_COMBOBOX) && (m_pMyProps.nDataType != GRD_GRIDDATEPICKER)) {
//if(!bComboBoxLost){
			for (int j = 1; j <= m_nHeaders; j++)
			{
				GetCell(i, (-1 * j), &cell);
				//cell.SetBackColor(RGB(0,0,125));
				cell.SetBackColor(si->Drawing.Colors.DkGray);
				cell.SetTextColor(si->Drawing.Colors.Black);
				cell.SetBorderColor(&si->Drawing.Pens.DkGray);
				if (m_nHeaders > 1)
				{
					cell.SetBorder(/*UG_BDR_RTHIN|UG_BDR_LTHIN|*/UG_BDR_TTHIN | UG_BDR_BTHIN);
				}
				SetCell(i, (-1 * j), &cell);
			}
			RedrawRow(-1);

			//Defect ID-1-4682 Header color changing to white when losing focus.
			//Added checking to see if current row is a header. PGP(04/23/2003)
			if (m_bHighlightRow)
			{
				if (row >= 0)
				{
					GetCell(i, row, &cell);
					//my_Color=cell.GetBackColor();
					// BK 5/14/03 - commented out so cells can be colored gray if disabled
					//MLG - Turns cells black and can't see the text in the cells if this is uncommented out.
					//AES - This is needed - 12/12/2003
					cell.SetBackColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White);
					cell.SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black);
					SetCell(i, row, &cell);
					RedrawRow(row);
				}
			}
		}
	}
	m_bShiftKey = false;
	RedrawAll();
}

/////////////////////////////////////////////////////////////////////////////
//This method is use to set the grid to no focus, because of the outside controls that are Embedded AES 12.15.2003
void CCMSGrid::ResetHeaderToNoFocus()
{
	if (m_pCtrlHelper->GetVisibleCtrl() != NULL)
		return;

	int col = 0, row, i;
	CUGCell cell;
	int num_cols;
	CString szID = "0";
	num_cols = GetNumberCols();
	//GetCell(col,row,&cell);
	//col=GetCurrentCol();
	row = GetCurrentRow();
	for (i = 0; i < num_cols; i++)
	{
		szID = CGBLForm::ToString(i);
		m_mapcolumninfo.Lookup(szID, m_pMyProps);
		for (int j = 1; j <= m_nHeaders; j++)
		{
			GetCell(i, (-1 * j), &cell);
			//cell.SetBackColor(RGB(0,0,125));
			cell.SetBackColor(si->Drawing.Colors.DkGray);
			cell.SetTextColor(si->Drawing.Colors.Black);
			cell.SetBorderColor(&si->Drawing.Pens.DkGray);
			if (m_nHeaders > 1)
			{
				cell.SetBorder(/*UG_BDR_RTHIN|UG_BDR_LTHIN|*/UG_BDR_TTHIN | UG_BDR_BTHIN);
			}
			SetCell(i, (-1 * j), &cell);
			////if the col has a control hide it
			//switch(m_pMyProps.nDataType){
			//	case GRD_COMBOBOX:
			//		m_pCombobox->ShowWindow(SW_HIDE);
			//		break;
			//	case GRD_GRIDAUTOFILL:
			//		m_pAutoFillEditControl->ShowWindow(SW_HIDE);
			//		break;
			//	case GRD_GRIDACCTCTRL:
			//		m_pAccountControl->ShowWindow(SW_HIDE);
			//		break;
			//	case GRD_GRIDDATEPICKER:
			//		m_pDatePickerCtrl->ShowWindow(SW_HIDE);
			//		break;
			//}
		}

	}
	RedrawAll();
}

////////////////////////////////////////////////////////////////////////////
// OnCharDown - Sent when grid received a WM_CHAR message, usually as a result
//				of a user pressing any key that represents a printable character.
void CCMSGrid::OnCharDown(UINT* vcKey,		//virtual key code of the key user has pressed
	BOOL processed)	//indicates if current event was processed by other control in the grid
{
	int col = GetCurrentCol(); 						// get current column and row for work
	long row = GetCurrentRow();						//   with the specific cell
	CUGCell cell;									// working cell object

	CString szID;
	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	//Defect ID 1-5398, PGP(06/03/2003), Added checking for Esc key
	if ((*vcKey == VK_TAB) || (*vcKey == VK_RETURN) || (*vcKey == VK_ESCAPE))//Do nothing.
	{
	}
	else
	{
		if ((m_bEditMode))
		{
			if (m_pCtrlHelper->HasCtrl(col))
			{
				m_pCtrlHelper->ShowCtrl(col, row);
				m_pCtrlHelper->SendKeyToCurrentCtrl(*vcKey);
				SetDirtyColumn(row);
			}
			else if ((*vcKey == VK_SPACE) && (m_pMyProps.nCellType == UGCT_CHECKBOX))
			{
				SetDirtyColumn(row);
			}
			//else if(m_pMyProps.nDataType == GRD_GRIDACCTCTRL)//check for new datatype to start edit, PGP
			//{
			//	m_bAccountReady = false;
			//	if(m_pCtrlHelper->HasCtrl(col))
			//	{
			//		m_pCtrlHelper->ShowCtrl(col, row) ;
			//		m_pCtrlHelper->SendKeyToCurrentCtrl(*vcKey) ;
			//	}

			//	SetDirtyColumn(row) ;
			//}
			//else if(m_pMyProps.nDataType == GRD_COMBOBOX)
			//{
			//	if(m_pCtrlHelper->HasCtrl(col))
			//	{
			//	}

			//	SetDirtyColumn(row) ;
			//}
			else
			{
				// DG, 1-4664, 4/25/2003, allow user to set neg numbers
				// check for neg key
				switch (*vcKey)
				{
				case VK_INSERT:
				{
					// set flag
					bNeg = true;
				}
				}
				// start edit
				m_bEditCell = true;
				StartEdit((int)*vcKey);
			}
		}
	}

#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnCharDown  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif
}

/////////////////////////////////////////////////////////////////////////////
//
void CCMSGrid::OnKeyDown(UINT* vcKey, BOOL processed)
{
	int		col = GetCurrentCol();
	long	row = GetCurrentRow();
	CUGCell cell;
	CString szID;
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnKeyDown  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif
	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	//Peter Ringering - 01/03/2005 - There's no reason to not allow insert or delete when not in
	//edit mode.  This is especially necessary in sales entry detail grid so the user can delete
	//a serial number by hitting CTRL-DEL on the line.
	if (m_bEditMode)
	{
		if (*vcKey == VK_APPS)
			OnGridContextMenu();
	}
	if ((*vcKey == VK_DELETE) && m_bDeleteRow && (GetKeyState(VK_CONTROL) & 0x80))
		OnDeleteRow(row);
	if ((*vcKey == VK_INSERT) && m_bInsertRow && (GetKeyState(VK_CONTROL) & 0x80))
		OnInsertRow(row);

	//PGP(07/02/2004) - Added to make grid act as a normal windows
	//control in tabbing order.
	if (m_bDisableTabWithinGrid && *vcKey == VK_TAB)
	{
		TabOut(GetKeyState(VK_SHIFT) <= 0);
		return;
	}

	if (!m_bDisableTab)
	{
		switch (*vcKey)
		{
		case VK_TAB:
			MoveToCell(vcKey);
			break;
		case VK_RETURN:					//vk_enter I had to use the int define because VK_ENTER would not work. AES
			m_bShiftKey = false;
			MoveToCell(vcKey);
			break;
		case VK_SHIFT:
			m_bShiftKey = true;
			break;
		case VK_RIGHT:
			//PTR.03.05.2005 - m_bCMSGridEntry needs to use its own logic.
			if (m_bCMSGridEntry)
			{
				int nNewCol(-1);
				long lNewRow(-1);
				Entry_MoveRight(CMSGRID_N_MOVERIGHT, col, row, nNewCol, lNewRow, true);
				*vcKey = 0;
				return;
			}
			if (NotifyOnCanMove(col, row, col + 1, row) == FALSE)
			{
				MoveCurrentColEx(UG_COLRIGHT);
				*vcKey = 0;									//add for movement because of Combobox AES is stop the parent from moveing the to a cell agian AES
			}
			break;
		case VK_LEFT:
			//PTR.03.05.2005 - m_bCMSGridEntry needs to use its own logic.
			if (m_bCMSGridEntry)
			{
				int nNewCol(-1);
				long lNewRow(-1);
				Entry_MoveLeft(CMSGRID_N_MOVELEFT, col, row, nNewCol, lNewRow, true);
				*vcKey = 0;
				return;
			}
			if (NotifyOnCanMove(col, row, col - 1, row) == FALSE)
			{
				MoveCurrentColEx(UG_COLLEFT);
				*vcKey = 0;									//add for movement because of Combobox AES is stop the parent from moveing the to a cell agian AES
			}
			break;
		case VK_DOWN:
			//PTR.03.05.2005
			if (GetIsGridEntry())
			{
				long lRow(GetCurrentRow()), lNewRow(-1);
				int nCol(GetCurrentCol()), nNewCol(-1);
				Entry_MoveDownTo(lRow + 1, nCol, lRow, nNewCol, lNewRow, true);
				*vcKey = 0;
				return;
			}
		case VK_UP:
			//PTR.03.05.2005
			if (GetIsGridEntry())
			{
				long lRow(GetCurrentRow()), lNewRow(-1);
				int nCol(GetCurrentCol()), nNewCol(-1);
				Entry_MoveUpTo(lRow - 1, nCol, lRow, nNewCol, lNewRow, true);
				*vcKey = 0;
				return;
			}
		}
	}

	//Check level for skipping disabled rows
	if (m_nSkipRowLevel > 0 && (*vcKey == VK_UP || *vcKey == VK_DOWN))
	{
		SkipDisabledRows(vcKey, col, row);
	}
}

//<TODO>change m_nSkipRowLevel to take in unique values like -1
//to indicate that it needs to extend till all rows.
void CCMSGrid::SkipDisabledRows(UINT* vcKey, int col, long row)
{
	long lRows = GetNumberRows();
	//Pre-Condition: Check if this grid is configured to skip rows.
	if (m_nSkipRowLevel == 0)
		return;
	//Pre-Condition: Only interested if moving down or up.
	if (*vcKey != VK_UP && *vcKey != VK_DOWN)
		return;
	//Pre-Condition: If we are moving up, skip is valid only if we
	//are currently on row 2 or greater.
	if (*vcKey == VK_UP && row < 2)
		return;
	//Pre-Condition: If we are moving down, skip is valid only if we
	//are currently on atleast 2 less than the last row.
	if (*vcKey == VK_DOWN && row >= lRows - 1)
		return;

	INT32 nLevel = 0;
	if (*vcKey == VK_UP)
	{
		if (NotifyOnCanMove(col, row, col, row - 1) == FALSE)
		{
			nLevel = min(m_nSkipRowLevel, row - 1);
			for (int i = 0; i <= nLevel; i++)
			{
				if (NotifyOnCanMove(col, row, col, row - 1 - i))
				{
					GotoCell(col, row - 1 - i);
					*vcKey = 0;//change key so grid wouldnt jump one more!
					break;
				}
			}
		}
	}
	else if (*vcKey == VK_DOWN)
	{
		if (NotifyOnCanMove(col, row, col, row + 1) == FALSE)
		{
			nLevel = min(m_nSkipRowLevel, lRows - row);
			for (int i = 0; i <= nLevel; i++)
			{
				if (NotifyOnCanMove(col, row, col, row + 1 + i))
				{
					GotoCell(col, row + 1 + i);
					*vcKey = 0;//change key so grid wouldnt jump one more!
					break;
				}
			}
		}
	}
}

/////////////////////////////////////////////////////////////////////////////
//
void CCMSGrid::OnKeyUp(UINT* vcKey, BOOL processed)
{
	switch (*vcKey)
	{
	case VK_SHIFT:
		m_bShiftKey = false;
		break;
	}

}

///////////////////////////////////////////////////////////////////////////////////
//BEGIN Functions to manage Tab and enter key behavior for CMSGrid  PGP 03/05/2003
///////////////////////////////////////////////////////////////////////////////////

//Starts movements to left or right of current cell.
void CCMSGrid::MoveToCell(UINT* vcKey)
{
	if (*vcKey == VK_TAB || *vcKey == VK_RETURN)
	{
		m_bTabKeyOn = true;
		//PTR.03.05.2005 - Grid entry keystrokes.
		if (GetKeyState(VK_SHIFT) < 0)
			MoveToPrevCell(m_bCMSGridEntry ? CMSGRID_N_SHIFT_TAB : 0);
		else
			MoveToNextCell(m_bCMSGridEntry ? CMSGRID_N_TAB : 0);
		m_bTabKeyOn = false;
	}
}

//Starts a movement to the right of current cell.
//This can move to the next row if current cell is
//the last movable cell in this row. Calls back to
//parent to obtain a pointer to the next window if
//current cell is the last movable cell in grid.
//Peter Ringering - 02/07/2005 - Added notification code so we
//know what keystroke generated this message.
void CCMSGrid::MoveToNextCell(int nNotifyCode/* = 0*/)
{
	//PTR.03.04.2005
	if (m_bCMSGridEntry)
	{
		long lNewRow = -1;
		int nNewCol = -1;
		Entry_MoveRight(nNotifyCode, GetCurrentCol(), GetCurrentRow(), nNewCol, lNewRow, true);
		return;
	}
	//can move to right?
	//Peter Ringering - 02/07/2005 - Don't set focus to the next row if we're at the
	//last column and we're hitting the right arrow key - per 16-bit standards in
	//AP Enter Bills, OE Enter Sales, and GL Journal Entry.
	if (MoveCurrentColEx(UG_COLRIGHT) == UG_ERROR && nNotifyCode != CMSGRID_N_MOVERIGHT)
	{
		//can move down?
		int nCol = FindMoveableCol(GetCurrentRow() + 1, true);
		if (nCol != -1)
			GotoCell(nCol, GetCurrentRow() + 1);
		else
		{
			CWnd* pWnd = NULL;
			//If derived class overrode OnCanExit and supplied a window ptr, set focus to that window
			if (!OnCanExit(&pWnd))
				return;
			if (pWnd->GetSafeHwnd())
				pWnd->SetFocus();
			else//follow normal dlg tab order.
				GetParent()->SendMessage(WM_NEXTDLGCTL);
			HandleCtrlNotification(CMSGRID_N_LOSTFOCUS);
		}
	}
}

//Starts a movement to the left of current cell.
//This can move to the previous row if current cell is
//the first movable cell in this row. Calls back to
//parent to obtain a pointer to the previous window if
//current cell is the first movable cell in the grid.
//Peter Ringering - 02/07/2005 - Added notification code so we
//know what keystroke generated this message.
void CCMSGrid::MoveToPrevCell(int nNotifyCode/* = 0*/)
{
	//PTR.03.04.2005
	if (m_bCMSGridEntry)
	{
		long lNewRow = -1;
		int nNewCol = -1;
		Entry_MoveLeft(nNotifyCode, GetCurrentCol(), GetCurrentRow(), nNewCol, lNewRow, true);
		return;
	}
	//can move to left?
	//Peter Ringering - 02/07/2005 - Don't set focus to the previous row if we're at the
	//first column and we're hitting the left arrow key - per 16-bit standards in
	//AP Enter Bills, OE Enter Sales, and GL Journal Entry.
	if (MoveCurrentColEx(UG_COLLEFT) == UG_ERROR && nNotifyCode != CMSGRID_N_MOVELEFT)
	{
		//can move up?
		int nCol = FindMoveableCol(GetCurrentRow() - 1, false);
		if (nCol != -1)
			GotoCell(nCol, GetCurrentRow() - 1);
		else
		{
			CWnd* pWnd = NULL;
			//If derived class overrode OnCanExit and supplied a window ptr, set focus to that window
			if (!OnCanExit(&pWnd))
				return;
			if (pWnd->GetSafeHwnd())
				pWnd->SetFocus();
			else//follow normal dlg tab order.
				GetParent()->SendMessage(WM_NEXTDLGCTL, TRUE/*previous ctrl in tab order*/);
			HandleCtrlNotification(CMSGRID_N_LOSTFOCUS);
		}
	}
}

// BK 1/20/05 sales entry header need to skip columns when user is tabbing thru the grid
// added this per Priyesh to skip columns when skipcolumn is set to true
BOOL CCMSGrid::ShouldSkip(CCMSGrid& grd, int nCol)
{
	CString szID;
	szID.Format(_T("%d"), nCol);
	CCMSGrid::COLPROPS colprops;
	if (grd.m_mapcolumninfo.Lookup(szID, colprops))
		return colprops.bSkipColumn;
	return false;
}

int CCMSGrid::MoveCurrentColEx(int nFlag)
{
	int nCurrentCol = GetCurrentCol();
	long lCurrentRow = GetCurrentRow();
	int nResult = UG_SUCCESS;
	int nMaxCols = GetNumberCols();
	BOOL bCanMove = FALSE;
	int nNextCol = 0;
	switch (nFlag)
	{
	case UG_COLLEFT:
		nNextCol = nCurrentCol - 1;
		break;
	case UG_COLRIGHT:
		nNextCol = nCurrentCol + 1;
		break;
	}
	if (nNextCol < 0 || nNextCol == nMaxCols)
		bCanMove = FALSE;
	else
		bCanMove = NotifyOnCanMove(nCurrentCol, lCurrentRow, nNextCol, lCurrentRow);
	if (bCanMove && ShouldSkip(*this, nNextCol) == FALSE)
		nResult = MoveCurrentCol(nFlag);
	else
	{
		switch (nFlag)
		{
		case UG_COLRIGHT:
			nResult = DoMoveToCol(nCurrentCol + 1, true);
			break;
		case UG_COLLEFT:
			nResult = DoMoveToCol(nCurrentCol - 1, false);
			break;
		case UG_LEFT:
			nResult = DoMoveToCol(0, false);
			break;
		case UG_RIGHT:
			nResult = DoMoveToCol(GetNumberCols(), false);
			break;
		}
	}
	return nResult;
}

int CCMSGrid::MoveCurrentRowEx(int nFlag)
{
	int nCurrentCol = GetCurrentCol();
	long lCurrentRow = GetCurrentRow();

	int nResult = UG_SUCCESS;
	long lMaxRows = GetNumberRows();
	BOOL bCanMove = FALSE;
	long lNextRow = 0;
	switch (nFlag)
	{
	case UG_LINEDOWN:
		lNextRow = lCurrentRow + 1;
		break;
	case UG_LINEUP:
		lNextRow = lCurrentRow - 1;
		break;
	}
	if (lNextRow < 0 || lNextRow == lMaxRows)
		bCanMove = FALSE;
	else
		bCanMove = NotifyOnCanMove(nCurrentCol, lCurrentRow, nCurrentCol, lNextRow);

	if (bCanMove)
		nResult = MoveCurrentRow(nFlag);
	else
	{
		switch (nFlag)
		{
		case UG_LINEDOWN:
			nResult = DoMoveToRow(lCurrentRow + 1, true);
			break;
		case UG_LINEUP:
			nResult = DoMoveToRow(lCurrentRow - 1, false);
			break;
		case UG_BOTTOM:
			nResult = DoMoveToRow(GetNumberRows(), true);
			break;
		case UG_TOP:
			nResult = DoMoveToRow(0, true);
			break;
		}
	}
	return nResult;
}

int CCMSGrid::DoMoveToCol(int nCol, bool bMoveRight)
{
	if (bMoveRight)
	{
		int nMaxCols = GetNumberCols();
		for (int nNextCol = nCol; nNextCol < nMaxCols; nNextCol++)
		{
			if (ShouldSkip(*this, nNextCol))
				continue;
			if (GotoCol(nNextCol) == UG_SUCCESS)
				return UG_SUCCESS;
		}
		return UG_ERROR;
	}
	else
	{
		for (int nPrevCol = nCol; nPrevCol >= 0; nPrevCol--)
		{
			if (ShouldSkip(*this, nPrevCol))
				continue;
			if (GotoCol(nPrevCol) == UG_SUCCESS)
				return UG_SUCCESS;
		}
		return UG_ERROR;
	}
}

int CCMSGrid::DoMoveToRow(long nRow, bool bMoveDown)
{
	if (bMoveDown)
	{
		int nMaxRows = GetNumberRows();
		for (long nNextRow = nRow; nNextRow < nMaxRows; nNextRow++)
		{
			if (GotoRow(nNextRow) == UG_SUCCESS)
				return UG_SUCCESS;
		}
		return UG_ERROR;
	}
	else
	{
		for (int nPrevRow = nRow; nPrevRow >= 0; nPrevRow--)
		{
			if (GotoRow(nPrevRow) == UG_SUCCESS)
				return UG_SUCCESS;
		}
		return UG_ERROR;
	}
}

//Helper function used with tab key navigation
//Finds a column in the given row that is okay to move to.
//Checks using OnCanMove.
//Returns column index of movable column.
//Returns -1 on error. PGP(06/10/2003)
int CCMSGrid::FindMoveableCol(long lRow, bool bStartFromLeftMost)
{
	//Defect ID 1-5895, PGP(06/24/2003) Move out on last row.
	if (lRow < 0 || lRow >= GetNumberRows())
		return -1;

	int nNextCol = -1;
	int nCurrentCol = GetCurrentCol();
	long lCurrentRow = GetCurrentRow();
	int nColCount = GetNumberCols();

	if (bStartFromLeftMost)
	{
		for (int i = 0; i < nColCount; i++)
		{
			if (NotifyOnCanMove(nCurrentCol, lCurrentRow, i, lRow))
			{
				nNextCol = i;
				break;
			}
		}
	}
	else
	{
		for (int i = nColCount - 1; i >= 0; i--)
		{
			if (NotifyOnCanMove(nCurrentCol, lCurrentRow, i, lRow))
			{
				nNextCol = i;
				break;
			}
		}
	}
	return nNextCol;
}

/////////////////////////////////////////////////////////////////////////////////
//END Functions to manage Tab and enter key behavior for CMSGrid  PGP 03/05/2003
/////////////////////////////////////////////////////////////////////////////////
void CCMSGrid::MovePage(bool bUp)
{
	CRect rc;
	m_CUGGrid->GetClientRect(rc);
	long lCurrentRow = GetCurrentRow();
	int nCurrentCol = GetCurrentCol();

	if (bUp)
	{
		int height = m_GI->m_gridHeight - m_GI->m_lockRowHeight;
		height -= m_GI->m_hScrollHeight;
		long row = m_GI->m_dragRow;
		while (height >= 0)
		{
			if (row >= 0)
				height -= GetRowHeight(row);
			else
				height -= m_GI->m_defRowHeight;
			row--;
			if (GetRowHeight(row) > height)
			{
				if (height == 0)
					row++;
				break;
			}
		}
		//PTR.03.04.2005
		if (m_bCMSGridEntry)
		{
			if (row < 0)
				row = 0;
			else
			{
				while (row < lCurrentRow && !CanCellGetFocus(nCurrentCol, row, GF_ARROW))
					++row;
			}
			if (row != lCurrentRow)
				GotoRow(row);
		}
		else
		{
			//Defect ID 1-11083, PGP(11/10/2004)
			//If a GotoRow call fails, loop till we reach the current row.
			//GotoRow queries derived grids using OnCanMove. Derived grids
			//implement new row validations there.
			while (row <= lCurrentRow && GotoRow(row) != UG_SUCCESS)
				++row;
		}
	}
	else
	{
		int height = m_GI->m_gridHeight - m_GI->m_lockRowHeight;
		height -= m_GI->m_hScrollHeight;

		long row = m_GI->m_dragRow;
		while (height >= 0)
		{
			if (row < m_GI->m_numberRows)
				height -= GetRowHeight(row);
			else
				height -= m_GI->m_defRowHeight;
			row++;
			if (GetRowHeight(row) > height)
			{
				if (height == 0)
					row--;
				break;
			}
		}
		//PTR.03.04.2005
		if (m_bCMSGridEntry)
		{
			long lLastRow = GetTrueRowCount() - 1;
			if (row > lLastRow)
				row = lLastRow;
			while (row > lCurrentRow && !CanCellGetFocus(nCurrentCol, row, GF_ARROW))
				--row;
			if (row != lCurrentRow)
				GotoRow(row);
		}
		else
		{
			//Defect ID 1-11083, PGP(11/10/2004)
			//If a GotoRow call fails, loop till we reach the current row.
			//GotoRow queries derived grids using OnCanMove. Derived grids
			//implement new row validations there.
			while (row >= lCurrentRow && GotoRow(row) != UG_SUCCESS)
				--row;
		}
	}
}

/////////////////////////////////////////////////////////////////////////////
// OnCellTypeNotify - This notification is called when the user has performed a special cell type event
int CCMSGrid::OnCellTypeNotify(long ID,		// cell type ID (identifies the cell type that is processing this event).
	int col,		// column value of the cell processing the message.
	long row,		// row value of the cell processing the message.
	long msg,		// specific message being sent. ( e.g. – UGCT_SPINBUTTONUP)
	long param)	// Any additional information (or object) that might be needed.
{
	/*int number;
	bool bValue;*/
	CString szTrace;
	CString szID;
	// get the column properties from the column map
//m_mapcolumninfo.Lookup(szID, m_pMyProps);
//if(ID==UGCT_DROPLIST && msg==UGCT_DROPLISTSTART){
//	if(m_bEditMode==false)
//		return false;										// do nothing
//	if(m_pMyProps.nTranslateType == GRD_XLAT_ACCOUNTNMBR)	//check to see if it is an account ctrl
//		LookupAccount(row);
//}else

// DTG, 12.18.2003, Set dirty column for check box change.
	if (ID == UGCT_CHECKBOX && msg == UGCT_CHECKBOXSET)
	{
		if (m_bEditMode == false)
		{
			//UT-2284, PGP(08/19/2004) - Hack to escape some issues.
			//Checkboxes need to be set to read only to avoid being changed by click/keyboard(space)
			//That means editable checkbox's read only needs to be set/reset accordingly
			//Set the cell's bool property back to original. Does not work for 3-State checkboxes.
			CUGSmartCell cell(col, row, this);
			cell.SetNumber((param + 1) % 2);

			return false;
		}
		else
			CGBLForm::SendMessageToParent(this, WM_DIRTY);
		SetDirtyColumn(row);
		szTrace = QuickGetText(col, row);
	}

	if (ID == UGCT_DROPLIST && msg == UGCT_DROPLISTSELECT)
	{
		if (m_bEditMode == false)
			return false;							// do nothing
		SetDirtyColumn(row);						// set row dirty// no matter what set dirty on the select
	}

	return true;
}

//sb - to prevent embedded control sizing problems, take focus off the control
void	CCMSGrid::OnColSizing(int col, int* width)
{
	__super::OnColSizing(col, width);
	//Commented code below, sizing is taken care of in OnColSized. PGP(05/27/2005)
	//if (m_bolColSizing) return;
	//m_intColSizingCol = GetCurrentCol();

	//if (col != m_intColSizingCol) return;

	//m_bolColSizing = true;
	//m_lngColSizingRow = GetCurrentRow();

	//if (m_pCtrlHelper && m_pCtrlHelper->GetVisibleCtrl() ) m_pCtrlHelper->OnColSizing();
	//CGBLForm::SendKeys(VK_TAB);
}

//sb - column sizing done, set focus back on the cell we were on when sizing started.
void	CCMSGrid::OnColSized(int col, int* width)
{
	//m_bolColSizing = false;
	//if (col != m_intColSizingCol) return;

	//GotoCell(__max(m_intColSizingCol, 0), __max(m_lngColSizingRow, 0) );
	//m_intColSizingCol = -1;
	//m_lngColSizingRow = -1;
	//PostMessage(WM_SETFOCUS);
	//Defect ID 1-18717, PGP(05/27/2005)
	__super::OnColSized(col, width);
	if (m_pCtrlHelper)
		m_pCtrlHelper->ParentScrolled();
}

/////////////////////////////////////////////////////////////////////////////
//
void CCMSGrid::OnCellChange(int oldcol, int newcol, long oldrow, long newrow)
{
	m_bStartEditOnLClick = false;//cell changed, delay edit by one click

	int		col = newcol;
	long	row = newrow;
	CUGCell cell;
	CString szID, szWindowText;
	//	int nIndex=0;

#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnCellChange  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif
	szID.Format(_T("%d"), oldcol);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	//changed for extended property PGP(07/11/2003)
	if (m_pMyProps.nCellType == UGCT_DROPLIST)
	{
		GetCell(oldcol, oldrow, &cell);
		cell.SetCellType(UGCT_DROPLIST);
		cell.SetCellTypeEx(UGCT_DROPLISTHIDEBUTTON);
		SetCell(oldcol, oldrow, &cell);
	}

	//Hides any visible control.
	m_pCtrlHelper->HideVisibleCtrl(false);

	szID.Format(_T("%d"), newcol);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	//Check if this column has a control
	// begbert 06-20-2006 1-20175 : The check for m_bFirstTimeFocus seems to
	//   have been an attempt to avoid the focus momentarily flickering to the
	//   default cell before moving to the correct cell, when you click in the
	//   cell.  Unfortunately, it also prevents the default cell from initializing
	//   properly when it IS the one that you clicked on.  The flicker is the
	//   lesser of two evils, I think.
//	if(!m_bFirstTimeFocus && m_pCtrlHelper->HasCtrl(newcol))

	// InTimeTec: 10/18/2013: HS: Bug 610:D_AR - AR Enter Payments/Adjustments grid shows incorrect amount when using up arrow
	// If we are deleting the last row and the vertical scroll-bar is visible, then do not show the embedded control.
	// This will be done when deletion of the last row is done (OnDeleteEndRow() in GridEntry class)
	// This is because, when we are deleting the last row with no of rows more than the form height, the dundas adjust the form & Scroll again
	// but the visible control was not getting updated, thus it appeared in the row above it while actually it should be in the row below it.
	// Set the flag m_bHideLastVisibleControl in the grid class where you find this issue.
	if (m_bHideLastVisibleControl && m_bDeletingLastRow)
	{
		RedrawAll();
		return;
	}
	// InTimeTec: End

	if (m_pCtrlHelper->HasCtrl(newcol) && m_bEditMode)	//sb - don't show the control if we are not in edit mode
		m_pCtrlHelper->ShowCtrl(newcol, newrow);
	else
	{
		GetCell(newcol, newrow, &cell);
		cell.SetCellType(m_pMyProps.nCellType);
		//changed for extended property PGP(07/11/2003)
		if (m_pMyProps.nCellType == UGCT_DROPLIST)
			cell.SetCellTypeEx(UGCT_DROPLISTHIDEBUTTON);
		cell.SetLabelText(m_pMyProps.szDropList);
		if (newrow >= 0)
			SetCell(newcol, newrow, &cell);
		//Defect ID 1-10243, PGP(06/01/2004)
		//When we switch from a cell that had an embedded control
		//to a cell that did not have any embedded controls,
		if (m_pCtrlHelper->HasCtrl(oldcol))
			SetFocus();
	}
	////Defect ID 1-8881, PGP(12/23/2003)
	//SetFocus() ;

	RedrawAll();
}

int CCMSGrid::OnCanMove(int oldcol, long oldrow, int newcol, long newrow)
{
	//PTR.03.04.2005 - m_bCMSGridEntry traps keystrokes and mouse clicks and then determines
	//where focus can go.  So if code execution gets here, then it's OK to move to the cell.
	if (m_bCMSGridEntry)
		return TRUE;

	int col, row;
	CUGCell cell;
	//GetCell(col,row,&cell);
	col = newcol;
	row = newrow;
	//	int		firstCol = 0;
	//	int		lastCol = m_nCols-1;
	CString szID;
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnCanMove  col=%d row=%ld"), col, row);
	EventTrace(szTrace);
#endif

	szID.Format(_T("%d"), col);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	GetCell(newcol, newrow, &cell);
	//Add checking the color of the cell gray back color is a disabled cell. AES 11.6.03
	if ((m_pMyProps.bAllowFocus == false) || (cell.GetBackColor() == si->Drawing.Colors.Gray) || m_pCtrlHelper->GetValidationFailed())
	{

		return FALSE;
	}

	if (col == m_nFirstViewableCol && m_CUGHScroll->GetScrollPos() > 0)
	{
		OnHScroll(SB_LEFT, 1, NULL);
	}
	return TRUE;

}

/////////////////////////////////////////////////////////////////////////////
//
int CCMSGrid::OnEditVerify(int col, long row, CWnd* edit, UINT* vcKey)
{
	return true;
}

/////////////////////////////////////////////////////////////////////////////
//
int CCMSGrid::OnEditContinue(int oldcol, long oldrow, int* newcol, long* newrow)
{

	int	nCol = GetCurrentCol();
	long lRow = GetCurrentRow();
	UINT vcKey = 0;
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnEditContinue  nCol=%d lRow=%ld"), nCol, lRow);
	EventTrace(szTrace);
#endif

	CUGCell cell;
	CString szID;
	szID.Format(_T("%d"), nCol);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);

	if (m_pMyProps.nSpecialControl == 1 && m_szTempAcctNumber != _T(""))
	{	// cell is a Account Control
		GetCell(nCol, lRow, &cell);		// get the account number in column 2
		CString strCellTxtt;

		cell.SetText(m_szTempAcctNumber);
		SetCell(nCol, lRow, &cell);
		RedrawCell(nCol, lRow);
	}

	m_bEditCell = false;
	////AES 5.27.2003 1-3808 After edit move depending on which key is pressed
	/*UINT vcKey = VK_TAB ;
	MoveToCell(&vcKey) ;
	*/
	////Do action of a Tab so that next cell is selected.
//	int it = GetKeyState(VK_TAB);
	if (GetKeyState(VK_TAB) < 0)
	{
		vcKey = VK_TAB;
		MoveToCell(&vcKey);
	}
	else if (GetKeyState(VK_UP) < 0)
	{
		MoveCurrentRowEx(UG_LINEUP);
	}
	else if (GetKeyState(VK_DOWN) < 0)
	{
		MoveCurrentRowEx(UG_LINEDOWN);
	}
	else
	{
		vcKey = VK_TAB;
		MoveToCell(&vcKey);
	}

	//m_szTempAcctNumber
	return false;
}

/////////////////////////////////////////////////////////////////////////////
//	OnDrawFocusRect
//		Called when the focus rect needs to be painted.
//	Params:
//		dc		- pointer to the current CDC object
//		rect	- rect of the cell that requires the focus rect
//	Return:
//		<none>
void CCMSGrid::OnDrawFocusRect(CDC* dc, RECT* rect)
{
	//Defect ID 1-9855, PGP(04/27/2004)
	//Dundas implementation of drawfocusrect does not seem to worry about
	//a rectangle where width or height is zero, but the offsets in the internal
	//drawing seems to bump it in such a way that a 1 pixel rectangle is drawn at (0, 0)
	//Experimental disabling call to base when width or height of the focus rectangle is 0
	if (m_bDrawRec && ((rect->bottom - rect->top) != 0) && ((rect->right - rect->left) != 0))
	{
		DrawExcelFocusRect(dc, rect);
#ifdef _DEBUG
		CString szTrace;
		szTrace.Format(_T("CCMSGrid::OnDrawFocusRect rect.top=%ld"), rect->top);
		EventTrace(szTrace);
#endif
	}
}

void CCMSGrid::OnRowChange(long oldrow, long newrow)
{
#ifdef _DEBUG
	CString szTrace;
	szTrace.Format(_T("CCMSGrid::OnRowChange oldrow=%d newrow=%ld"), oldrow, newrow);
	EventTrace(szTrace);
#endif

	if (m_bHighlightRow)
	{
		CUGCell Newcell;
		CUGCell Oldcell;
		//****** Declare all variables
		int rowValue;

		//****** Get the value of the current row
		rowValue = GetCurrentRow();

		for (int x = 0; x < m_nCols; x++)
		{
			if (oldrow >= 0)
			{
				GetCell(x, oldrow, &Oldcell);
				//Oldcell.SetBackColor(RGB(255,255,255));
				//Oldcell.SetTextColor(RGB(0,0,0));
				Oldcell.SetBackColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White);
				Oldcell.SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black);
				SetCell(x, oldrow, &Oldcell);
			}
			if (newrow >= 0)
			{
				GetCell(x, newrow, &Newcell);
				//Newcell.SetBackColor(RGB(m_nCellBackColorRed,m_nCellBackColorGreen,m_nCellBackColorBlue));
				//Newcell.SetTextColor(RGB(m_nFontColorRed,m_nFontColorGreen,m_nFontColorBlue));
				Newcell.SetBackColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black);
				Newcell.SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White);
				SetCell(x, newrow, &Newcell);
			}
		}
	}

	RedrawAll();
}

/////////////////////////////////////////////////////////////////////////////
//
bool CCMSGrid::CreateCurrencyEdit(void)
{
	//This is the only place where m_pNumEdit is getting allocated.
	//so if the ptr was null, there is no edit yet.
	//Makes sure multiple calls to this function does not
	//create more edit boxes.		PGP(03/18/2003)
	if (m_pCurEdit == NULL)
	{
		m_pCurEdit = new CCMSOXCurrencyEdit();
		if (m_pCurEdit->Create(WS_CHILD | ES_AUTOHSCROLL, CRect(0, 0, 0, 0), this, 12) == 0)
		{
			TRACE("CCMSGrid::CreateCurrencyEdit - Failed to create Edit control\n");
			return false;//Failed to create
		}
		m_pCurEdit->m_bNegativeValue = true;
		//m_pCurEdit->SetControlFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
		m_pCurEdit->SetHighlightOnSetFocus(TRUE);
		m_pCurEdit->m_bNoNegativeNumber = m_bNoNegativeNumber;
		//JKC Changed variable name to match Microsoft
		//m_pCurEdit->SetDecimalDigitCount(g_pGBLSystemInformationGBLForms->Localization.NumberOfDecimals) ;
		//if(g_pGBLSystemInformationGBLForms->Localization.DecimalSeparator.GetLength()>0)
		//	m_pCurEdit->SetDecimalSeparator(g_pGBLSystemInformationGBLForms->Localization.DecimalSeparator.GetAt(0)) ;
		//m_pCurEdit->SetCurrencyName(g_pGBLSystemInformationGBLForms->Localization.CurrencySymbol) ;
		m_pCurEdit->SetDecimalDigitCount(g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalDigits);
		if (g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalSeparator.GetLength() > 0)
			m_pCurEdit->SetDecimalSeparator(g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalSeparator.GetAt(0));
		m_pCurEdit->SetCurrencyName(g_pGBLSystemInformationGBLForms->Localization.CurrencySymbol);

		m_pCurEdit->SetDecimalDigitCount(11);
	}
	return true;
}

CString CCMSGrid::FormatToCurrencyString(int nCol, CString szNumberValue)
{
	if (m_pCurEdit == NULL)
		CreateCurrencyEdit();
	CString szID;
	szID.Format(_T("%d"), nCol);
	// get the column properties from the column map
	m_mapcolumninfo.Lookup(szID, m_pMyProps);
	m_pCurEdit->SetDecimalDigitCount(m_pMyProps.nDecimalDigitCount);
	m_pCurEdit->SetFractionalDigitCount(m_pMyProps.nFractionalDigitCount);
	m_pCurEdit->SetValue(_tstof(szNumberValue));
	m_pCurEdit->GetWindowText(szNumberValue);

	return szNumberValue;
}

/////////////////////////////////////////////////////////////////////////////
//
bool CCMSGrid::CreateNumberEdit(void)
{
	//This is the only place where m_pNumEdit is getting allocated.
	//so if the ptr was null, there is no edit yet.
	//Makes sure multiple calls to this function does not
	//create more edit boxes.		PGP(03/18/2003)
	if (m_pNumEdit == NULL)
	{
		m_pNumEdit = new CCMSOXNumericEdit();
		if (m_pNumEdit->Create(WS_CHILD | ES_AUTOHSCROLL, CRect(0, 0, 0, 0), this, 126) == 0)
		{
			TRACE("CCMSGrid::CreateNumberEdit - Failed to create Edit control\n");
			return false;//Failed to create
		}
		//m_pNumEdit->SetControlFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
		m_pNumEdit->SetShowLeadingZero(FALSE);
		m_pNumEdit->SetHighlightOnSetFocus(TRUE);
		m_pNumEdit->m_bNoNegativeNumber = m_bNoNegativeNumber;

	}
	return true;
}

void CCMSGrid::ComboTextToCell(int Col, long Row)
{
	CUGCell cell;
	CString szID, szWindowText;
	GetCell(Col, Row, &cell);
	m_pCombobox->GetWindowText(szWindowText);
	cell.SetText(szWindowText);
	SetCell(Col, Row, &cell);
}

void CCMSGrid::ResetComboBox(CString szList)
{
}

bool CCMSGrid::OnMessageCombo(int nMessage)
{
	CUGCell cell;
	CString szWindowText = "";
	UINT key = 0;
	switch (nMessage)
	{
	case WM_ARROWKEY_LEFT:
		//CGBLDrawing::ShowCMSToolTip(this,"Left Arrow");
		if (GetMessage(nMessage))
		{
			SetFocus();
		}
		break;
	case WM_ARROWKEY_DOWN:
		if (GetMessage(nMessage))
		{
			if (MoveCurrentRowEx(UG_LINEDOWN) == UG_ERROR)
			{

			}
			SetFocus();
		}
		break;
	case WM_ARROWKEY_RIGHT:
		//CGBLDrawing::ShowCMSToolTip(this,"Right Arrow");
		if (GetMessage(nMessage))
		{
			SetFocus();
		}							// return the focus to the grid
		break;
	case WM_ARROWKEY_UP:
		if (GetMessage(nMessage))
		{
			if (MoveCurrentRowEx(UG_LINEUP) == UG_ERROR)
			{

			}
			SetFocus();
		}
		break;
	case WM_SEL_CHANGE:
		//	CGBLDrawing::ShowCMSToolTip(this,"Select change");
		//	GetCell(nCol,lRow,&cell);
		///	m_pCombobox->GetWindowText(szWindowText);
		//	cell.SetText(szWindowText);
		//	SetCell(1,0, &cell);
			//added to set the dirty flag when a new select is made in the combobox AES
		*m_pbParentDirty = true;	// indirect reference to the dirty flag in the parent/buttons
		m_bDirtyCell = true;
		GetMessage(nMessage);
		break;
		//Commented because this works from Ctrl+Delete in EmbeddedGridCtrl PGP(01/23/2004)
		//case VK_DELETE:
		//	m_bDeleteRow = false;
		//	key = VK_DELETE;
		//	OnKeyDown(&key,TRUE);
		//	break;
	}
	return true;
}

//Create embedded ComboBox for use in grid.
bool CCMSGrid::CreateComboBox(int nCol)
{
	COLPROPS clsColProps;
	CString szID;

	// Get column properties from map.
	szID.Format(_T("%d"), nCol);
	m_mapcolumninfo.Lookup(szID, clsColProps);

	if (m_pCombobox == NULL)
	{
		//		int nListHeight = 0;
		CEmbeddedGridCtrl<CGridComboBox>* pTempCtrl = new CEmbeddedGridCtrl<CGridComboBox>(this, IDC_GRIDCOMBOBOX);
		m_pCombobox = pTempCtrl;
		pTempCtrl->m_unKeyFlags &= ~(EMB_KEY_UP | EMB_KEY_DOWN | EMB_KEY_PAGEUP | EMB_KEY_PAGEDOWN);
		pTempCtrl->SetParentGrid(this);

		if (m_pCombobox->Create(WS_CHILD | CBS_AUTOHSCROLL | CBS_HASSTRINGS | CBS_DROPDOWNLIST,
								CRect(0, 0, 0, 138), this, IDC_GRIDCOMBOBOX) == 0)
		{
			TRACE("CCMSGrid::CreateComboBox - Failed to create Edit control\n");
			return false;//Failed to create
		}
		// Set text alignment.
		switch (clsColProps.nAlignment)
		{
		case UG_ALIGNLEFT:
			m_pCombobox->ModifyStyleEx(0, WS_EX_LEFT);
			break;
		case UG_ALIGNCENTER:
			m_pCombobox->ModifyStyleEx(0, WS_EX_LEFT);
			break;
		case UG_ALIGNRIGHT:
			m_pCombobox->ModifyStyleEx(0, WS_EX_RIGHT);
			break;
		}
		//
		m_pCombobox->SetFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
		m_pCombobox->m_bUsedInGrid = true;
		m_pCtrlHelper->SetColCtrl(nCol, GRD_COMBOBOX, m_pCombobox);
	}
	return true;
}

//Create embedded AutoFill for use in grid.
bool CCMSGrid::CreateAutoFillControl(int nCol, CEdit* pEdit)
{
	COLPROPS clsColProps;
	CString szID;

	// Get column properties from map.
	szID.Format(_T("%d"), nCol);
	m_mapcolumninfo.Lookup(szID, clsColProps);

	if (!pEdit)
	{
		UINT uiControl = 0;
		switch (clsColProps.nDataType)
		{
		case GRD_GRIDAUTOFILL:
			uiControl = IDC_GRIDAUTOFILL;
			m_pAutoFillEditControl = new CEmbeddedGridCtrl<CCMSGridAutoFillEdit>(this, uiControl);
			pEdit = m_pAutoFillEditControl;
			break;
		case GRD_NUMERICLOOKUP:
			uiControl = IDC_GRIDNUMBERLOOKUP;
			m_pNumericLookupControl = new CEmbeddedGridCtrl<CCMSGridNumericLookup>(this, uiControl);
			pEdit = m_pNumericLookupControl;
			break;
		case GRD_CURRENCYLOOKUP:
			uiControl = IDC_GRIDCURRENCYLOOKUP;
			m_pGridCurrencyLookupControl = new CEmbeddedGridCtrl<CCMSGridCurrencyLookup>(this, uiControl);
			pEdit = m_pGridCurrencyLookupControl;
			break;
		}
		// Set text alignment.
		UINT unCreateFlags = WS_CHILD | ES_AUTOHSCROLL | ES_MULTILINE;	//<--This has to be multi-line in order for SetRect to work.
		switch (clsColProps.nAlignment)
		{
		case UG_ALIGNLEFT:
			unCreateFlags |= ES_LEFT;
			break;
		case UG_ALIGNCENTER:
			unCreateFlags |= ES_CENTER;
			break;
		case UG_ALIGNRIGHT:
			unCreateFlags |= ES_RIGHT;
			break;
		}
		if (pEdit->CreateEx(WS_EX_CLIENTEDGE, _T("EDIT"), _T(""), unCreateFlags, CRect(0, 0, 0, 0), this, uiControl) == 0)
		{
			TRACE("CCMSGrid::CreateAutoFillControl - Failed to create AutoFillEdit control\n");
			return false;//Failed to create
		}
		//
		pEdit->SetFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
	}

	m_pCtrlHelper->SetColCtrl(nCol, clsColProps.nDataType, pEdit);

	return true;
}

//Create embedded DatePickerCtrl for use in grid.
bool CCMSGrid::CreateDatePickerCtrl(int nCol)
{
	if (m_pDatePickerCtrl == NULL)
	{
		m_pDatePickerCtrl = new CEmbeddedGridCtrl<CCMSDateCtrl>(this, IDC_GRIDDATEPICKER);
		if (m_pDatePickerCtrl->Create(_T("CMSDATECTRL"), _T(""), WS_CHILD, CRect(0, 0, 0, 0), this, IDC_GRIDDATEPICKER) == 0)
		{
			TRACE("CCMSGrid::CreateDatePickerCtrl - Failed to create Edit control\n");
			return false;//Failed to create
		}
		m_pDatePickerCtrl->SetGridMode(true);

		// begbert 03-13-2014 PBI 18004 : Exposed the ability to disable the date drop down calendar functionality
		m_pDatePickerCtrl->ShowDropDownButton(m_bShowDateCtrlDropDowns);

		// begbert 03-28-2014 Bug 18571 : Prevents dates in the grid from displaying validation messages
		m_pDatePickerCtrl->BlockDisplayOfValidationMessage(m_bBlockDateCtrlValidationMessage);

		//Set the control in helper map.
		m_pCtrlHelper->SetColCtrl(nCol, GRD_GRIDDATEPICKER, m_pDatePickerCtrl);
	}
	return true;
}

//Create embedded account control for use in grid.
bool CCMSGrid::CreateAccountControl(int nAccountCol)
{
	if (m_pAccountControl == NULL)//create only if was null. multiple calls cause leak otherwise. PGP(03/18/2003)
	{
		m_pAccountControl = new CEmbeddedGridCtrl<CAccountControl>(this, IDC_GRIDACCTCTRL);			// reference to the account control class
		//m_pAccountControl->m_unMsgFlags &= ~EMB_MSG_KILLFOCUS ;
		m_pAccountControl->BindControltoGrid(this, IDC_GRIDACCTCTRL);
		// DTG, 12.30.2003, Control behavior is set by the control itself based upon GL Integration.
		// Removed lines that set AllowAutoFill and AllowLookups from here.
		m_pAccountControl->ShowWindow(SW_HIDE);
		//Set the control in helper map.
		m_pCtrlHelper->SetColCtrl(nAccountCol, GRD_GRIDACCTCTRL, m_pAccountControl);
	}
	return true;
}

// begbert 03-22-2011 1-35267 : Create embedded account control that doesn't show the fund segment for use in grid.
bool CCMSGrid::CreateAccountControlNoFund(int nAccountCol)
{
	if (m_pAccountControlNoFund == NULL)//create only if was null. multiple calls cause leak otherwise. PGP(03/18/2003)
	{
		m_pAccountControlNoFund = new CEmbeddedGridCtrl<CAccountControl>(this, IDC_GRIDACCTCTRL);			// reference to the account control class
		m_pAccountControlNoFund->SetHideFundSegment(true);
		//m_pAccountControl->m_unMsgFlags &= ~EMB_MSG_KILLFOCUS ;
		m_pAccountControlNoFund->BindControltoGrid(this, IDC_GRIDACCTCTRL);
		// DTG, 12.30.2003, Control behavior is set by the control itself based upon GL Integration.
		// Removed lines that set AllowAutoFill and AllowLookups from here.
		m_pAccountControlNoFund->ShowWindow(SW_HIDE);
		//Set the control in helper map.
		m_pCtrlHelper->SetColCtrl(nAccountCol, GRD_GRIDACCTCTRLNOFUND, m_pAccountControlNoFund);
	}
	return true;
}

/////////////////////////////////////////////////////////////////////////////
//
bool CCMSGrid::CreateCharEdit(void)
{
	//This is the only place where m_pCharEdit is getting allocated.
	//so if the ptr was null, there is no edit yet.
	//Makes sure multiple calls to this function does not
	//create more edit boxes.		PGP(03/18/2003)
	if (m_pCharEdit == NULL)
	{
		// character edit text box
		m_pCharEdit = new CCMSOXEdit();
		if (m_pCharEdit->Create(WS_CHILD | ES_AUTOHSCROLL, CRect(0, 0, 0, 0), this, 127) == 0)
		{
			TRACE("CCMSGrid::CreateCharEdit - Failed to create Edit control\n");
			return false;//Failed to create
		}
		//m_pCharEdit->SetControlFont(&g_pGBLSystemInformationGBLForms->Drawing.Fonts.Normal);
		m_pCharEdit->SetHighlightOnSetFocus(TRUE);
	}
	return true;
}

/////////////////////////////////////////////////////////////////////////////
//
BOOL CCMSGrid::PreTranslateMessage(MSG* pMsg)
{
	//JKC 05/04/04 DefectID: 1-11076 Need to check if ok to close (validation check)
	if (pMsg->message == WM_KEYDOWN && pMsg->wParam == VK_ESCAPE)
	{
		//Is this a return from a successful validation check?
		if (m_bEscKeyAllowed)
		{
			//Yes!
			m_bEscKeyAllowed = false;
		}
		else
		{
			//No!
			//Post message to self to check validation
			PostMessage(WM_ESCAPE_KEY_PRESS);
			return TRUE;
		}
	}

	//PTR.03.08.2005 - When focus returns from a lookup on standardized
	//grids, then call FetchRecordFromLookup.  This makes it so every parent
	//dialog no longer has to call the FetchRecordFromLookup routine in its
	//OnSetFocus handler.
	if (pMsg->message == WM_NEXTDLGCTL && m_bCMSGridEntry)
		FetchRecordFromLookup();

	//	CWnd* pWnd = GetParent();
	return CUGCtrl::PreTranslateMessage(pMsg);
	//	pWnd = GetParent();
}

//Apply column properties to text. $, % etc. could do it by overriding OnSetCell,
//but it hits for all cell properties.
void CCMSGrid::OnSetCellText(int nCol, long lRow, LPCTSTR lpszText)
{
	CString szID;
	szID.Format(_T("%d"), nCol);
	COLPROPS colprops;
	if (m_mapcolumninfo.Lookup(szID, colprops) == FALSE)
		return;

	CString szTemp;
	switch (colprops.nDataType)
	{
	case UGCELLDATA_CURRENCY:
	case GRD_CURRENCYLOOKUP:
		//szTemp.Format(_T("%s%s"), si->Localization.CurrencySymbol, lpszText) ;
		//QuickSetText(nCol, lRow, CGBLForm::NumericToCurrency(lpszText)) ;
		// begbert 04-02-2008 1-29395 : switched to an improved conversion-to-currency method, that takes into account nFractionalDigitCount.
		QuickSetText(nCol, lRow, CGBLForm::ValueToCurrency(_tstof(lpszText), colprops.nFractionalDigitCount));
		break;
	case UGCELLDATA_TIME: // DTG, 2.26.2004, Added date conversion.
	case GRD_GRIDDATEPICKER: // begbert 08-15-2016 Bug 34320 : Added the other kind of date field.
		szTemp = lpszText;
		//UT-2845, PGP(08/13/2004) - did empty string checking (date conversion returns // if empty
		//sets cell text to empty if incoming string is empty.
		QuickSetText(nCol, lRow, szTemp.GetLength() > 0 ? CMS::FormatDateFromServer(szTemp) : szTemp);
		break;
	default:
		QuickSetText(nCol, lRow, lpszText);
	}
}

/////////////////////////////////////////////////////////////////////////////
// OnNotify - EmbeddedGridCtrl initiated messages.
BOOL CCMSGrid::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	NMHDR* pMessage = (NMHDR*)lParam;

	switch (pMessage->code)
	{
	case WM_DIRTY:
		SetDirtyColumn(GetCurrentRow());
		CGBLForm::SendMessageToParent(this, WM_DIRTY);
		break;
	case CMSGRID_N_DELETE_ROW:
		if (m_bDeleteRow)
		{
			OnDeleteRow(GetCurrentRow());
		}
		break;
	case CMSGRID_N_INSERT_ROW:
		if (m_bInsertRow)
		{
			OnInsertRow(GetCurrentRow());
		}
		break;
	case CMSGRID_N_SET_CELLTEXT:
	{
		LPNMGRDAUTOFILLHDR lpnmgrdhdr = (LPNMGRDAUTOFILLHDR)lParam;
		OnSetCellText(lpnmgrdhdr->nCol, lpnmgrdhdr->lRow, lpnmgrdhdr->lpszString);
		return TRUE;
	}
	break;
	// 1-31676 BK 1/12/09 don't set dirty flag before lookup is shown, user may cancel lookup without making any changes to form
	//case WM_NOTIFY_BEFORE_LOOKUP:
	//	CGBLForm::SendMessageToParent(this, WM_DIRTY) ;
	//	break ;
	}

	//Handle embedded control notification in a separate function
	if (pMessage->idFrom >= IDC_EMBEDDED_CTRL_FIRST || pMessage->idFrom <= IDC_EMBEDDED_CTRL_LAST)
	{
		if (HandleCtrlNotification(pMessage->code))
			return TRUE;
		else
		{
			//other control messages handled here.
			switch (pMessage->code)
			{
			case GRIDCOMBO_NOTIFY_MESSAGE:
			{
				LPNMGRIDCOMBOHDR lpHdr = (LPNMGRIDCOMBOHDR)lParam;
				OnMessageCombo(lpHdr->nCboMessage);
				return TRUE;
			}
			case CMSGRID_N_PAINT_INACTIVE_HEADER:
				HighlightHeader(false);
				break;
			case CMSGRID_N_PAINT_ACTIVE_HEADER:
				HighlightHeader(true);
				break;
			}
		}
	}
	return CUGCtrl::OnNotify(wParam, lParam, pResult);
}

//Handler for embedded control notification.
bool CCMSGrid::HandleCtrlNotification(UINT unCode)
{
	bool bProcessed = true;
	switch (unCode)
	{
	case CMSGRID_N_TAB:
	case CMSGRID_N_SHIFT_TAB:
	case CMSGRID_N_MOVERIGHT:
	case CMSGRID_N_MOVELEFT:
	case CMSGRID_N_DISCARD:
	case CMSGRID_N_SETVAL:
	case CMSGRID_N_MOVEUP:
	case CMSGRID_N_MOVEDOWN:
	case CMSGRID_N_PAGEUP://UT-2801, PGP(08/11/2004)
	case CMSGRID_N_PAGEDOWN://UT-2801, PGP(08/11/2004)
		m_pCtrlHelper->HandleCtrlNotify((int)unCode);
		break;
	case CMSGRID_N_LOSTFOCUS:
		m_pCtrlHelper->HandleCtrlNotify((int)unCode);
		//m_pCtrlHelper->HideVisibleCtrl() ;
		//Reset has focus variable and call virtual function to notify kill focus.
		if (m_pCtrlHelper->GetValidationFailed())
		{
			//JKC Validation failed, we still need the visible control!
			m_pCtrlHelper->ResetValidationFailed();
			if (m_pCtrlHelper->GetVisibleCtrl())	// begbert 12-01-2008 : unless no such control exists
				m_pCtrlHelper->GetVisibleCtrl()->SetFocus();
			return true;
		}
		ResetHasFocus();
		NotifyKillFocus();

		ResetHeaderToNoFocus();
		break;
	case WM_NOTIFY_BEFORE_LOOKUP:
		HasLookup(true);
		bProcessed = false;
		break;

	default:
		bProcessed = false;

	}
	return bProcessed;
}

//Since grid shows child controls within, the overridden OnKillFocus
//false triggers most of the time. This method sends a notification message to
//grid so that derived classes can listen to provide special behavior if needed.
//PGP(12/23/2003
void CCMSGrid::NotifyKillFocus()
{
	//no default base behavior.
}

void CCMSGrid::NotifySetFocus()
{
	//no default base behavior.
}

/////////////////////////////////////////////////////////////////////////////
// utilities
#ifdef _DEBUG
void CCMSGrid::EventTrace(CString szParam)
{
#ifdef _CMSGRID_TRACE
	COleDateTime dateTest;
	dateTest = COleDateTime::GetCurrentTime();
	CString szDate = dateTest.Format(_T("%H:%M:%S")) + "..." + (LPCTSTR)szParam + "\n";
	TRACE((LPCTSTR)szDate);
#endif
}
#endif

bool CCMSGrid::OnCanExit(CWnd** pWnd)
{
	UNREFERENCED_PARAMETER(**pWnd);
	return true;
}

void CCMSGrid::CheckCanExit(int nCol)
{
}

/////////////////////////////////////////////////////////////////////////////
// AddRows [virtual] - add rows to the grid - should be implemented in derived class (would force with a pure but don't want to turn this into an abstract class)
bool CCMSGrid::AddRows(long lStart)
{
	return false;	// in case the derived class did not implement the code
}

void CCMSGrid::SetDataToText(CString szID, CString szData, CString szText)
{
	datatotext.szID = szID;
	datatotext.szData = szData;
	datatotext.szText = szText;
	m_MapDataToText[(szID + szData)] = datatotext;				// add the col props to map array

	DATATOTEXT			m_datatotext;
}

void CCMSGrid::LockCtrlsAndSetFocus()
{
	//	m_pCtrlHelper->m_bLockShow = true ;
	SetFocus();
	//	m_pCtrlHelper->m_bLockShow = false ;
}

//Should be called after SetUpColInformation is done for grids with
//embedded controls.PGP(07/23/2003)
//Need to do an on-demand creation of controls, so embedded controls
//would work without an initialization contract like this.
void CCMSGrid::InitEmbeddedControls(bool bForceRefresh)
{
	//enforce normal one time entry, override if bForceRefresh is set.
	if (!bForceRefresh && m_bEmbeddedInitDone)
		return;

	//Disable focus rectangle if we are changing controls after startup.
	//Value is restored at end of function.
	bool bTempDrawRec = m_bDrawRec;
	if (m_bEmbeddedInitDone)
		m_bDrawRec = false;

	//Pre-Condition: Purge current controls from helper map
	m_pCtrlHelper->ClearControlMap();

	COLPROPS clsColProps;
	int nCols = GetNumberCols();
	CString szID;
	for (int nColIndex = 0; nColIndex < nCols; nColIndex++)
	{
		szID.Format(_T("%d"), nColIndex);
		m_mapcolumninfo.Lookup(szID, clsColProps);

		switch (clsColProps.nDataType)
		{
		case GRD_GRIDACCTCTRL:
			CreateAccountControl(nColIndex);
			//if(!m_pCtrlHelper->HasCtrl(nColIndex))
			m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDACCTCTRL, m_pAccountControl);
			break;
		case GRD_GRIDACCTCTRLNOFUND:	// begbert 03-22-2011 1-35267 : a variant type of account control that doesn't show the fund segment
			CreateAccountControlNoFund(nColIndex);
			//if(!m_pCtrlHelper->HasCtrl(nColIndex))
			m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDACCTCTRLNOFUND, m_pAccountControlNoFund);
			break;
		case GRD_COMBOBOX:
			CreateComboBox(nColIndex);
			//if(!m_pCtrlHelper->HasCtrl(nColIndex))
			m_pCtrlHelper->SetColCtrl(nColIndex, GRD_COMBOBOX, m_pCombobox);
			break;
		case GRD_GRIDAUTOFILL:
			CreateAutoFillControl(nColIndex, m_pAutoFillEditControl);
			break;
		case GRD_GRIDDATEPICKER:
			CreateDatePickerCtrl(nColIndex);
			//if(!m_pCtrlHelper->HasCtrl(nColIndex))
			m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDDATEPICKER, m_pDatePickerCtrl);
			break;
		case UGCELLDATA_NUMBER:
			if (clsColProps.nCellType == UGCT_NORMAL)//changes edit for normal cell types now.
			{
				if (!m_pNumericEditControl)
				{
					m_pNumericEditControl = new CEmbeddedGridCtrl<CCMSNumericEdit>(this, IDC_GRIDNUMBEREDIT);
					DWORD dwExtraFlags = 0;
					if (clsColProps.nAlignment == UG_ALIGNRIGHT)
						dwExtraFlags |= ES_RIGHT;
					else if (clsColProps.nAlignment == UG_ALIGNCENTER)
						dwExtraFlags |= ES_CENTER;

					//Defect ID 1-11147, 1-11142, Changed from CreateEx to Create. Reason: There is an InitControl
					//being called from COXEdit base, which happens only on OnCreate, there is no override
					//for OnCreateEx in base class, so rather than changing the base, correcting our creation.
					m_pNumericEditControl->Create(WS_CHILD | ES_MULTILINE | ES_AUTOVSCROLL | ES_WANTRETURN | dwExtraFlags, CRect(0, 0, 0, 0), this, IDC_GRIDNUMBEREDIT);
					m_pNumericEditControl->ModifyStyleEx(0, WS_EX_CLIENTEDGE);
					m_pNumericEditControl->SetFont(&si->Drawing.Fonts.Normal);
					m_pNumericEditControl->SetHighlightOnSetFocus(TRUE);
				}
				m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDEDIT, m_pNumericEditControl);
			}
			break;
		case UGCELLDATA_CURRENCY:
			if (clsColProps.nCellType == UGCT_NORMAL)//changes edit for normal cell types now.
			{
				if (!m_pCurrencyEditControl)
				{
					m_pCurrencyEditControl = new CEmbeddedGridCtrl<CCMSCurrencyEdit>(this, IDC_GRIDCURRENCYEDIT);
					DWORD dwExtraFlags = 0;
					if (clsColProps.nAlignment == UG_ALIGNRIGHT)
						dwExtraFlags |= ES_RIGHT;
					else if (clsColProps.nAlignment == UG_ALIGNCENTER)
						dwExtraFlags |= ES_CENTER;

					//Defect ID 1-11147, Changed from CreateEx to Create. Reason: There is an InitControl
					//being called from COXEdit base, which happens only on OnCreate, there is no override
					//for OnCreateEx in base class, so rather than changing the base, correcting our creation.
					// InTimeTec: 09/20/2013 : HS : Denali Test Automation GL Test Case 6258, 6277, 6278
					// GL Allocation Code form having two grids, the CodedUI was failing to distinguish between the Dollar Amount Column
					// Created another control ID to use in second grid
					m_pCurrencyEditControl->Create(WS_CHILD | ES_AUTOVSCROLL | ES_WANTRETURN | dwExtraFlags, CRect(0, 0, 0, 0), this, clsColProps.bUseDiffID ? (UINT)IDC_GRIDCURRENCYEDIT2 : (UINT)IDC_GRIDCURRENCYEDIT);
					m_pCurrencyEditControl->ModifyStyleEx(0, WS_EX_CLIENTEDGE);
					m_pCurrencyEditControl->SetFont(&si->Drawing.Fonts.Normal);
					//m_pCurrencyEditControl->SetHighlightOnSetFocus(TRUE) ;
					m_pCurrencyEditControl->SetFractionalDigitCount(0);
					m_pCurrencyEditControl->SetDecimalDigitCount(5);
					*m_pCurrencyEditControl += this;
				}
				m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDEDIT, m_pCurrencyEditControl);
			}
			break;
		case GRD_NUMERICLOOKUP:
			CreateAutoFillControl(nColIndex, m_pNumericLookupControl);
			break;
		case GRD_CURRENCYLOOKUP:
			CreateAutoFillControl(nColIndex, m_pGridCurrencyLookupControl);
			break;
		case UGCELLDATA_STRING:
			if (clsColProps.nCellType == UGCT_NORMAL)//changes edit for normal cell types now.
			{
				if (!m_pStringEditControl)
				{
					DWORD dwExtraFlags = 0;
					if (clsColProps.nAlignment == UG_ALIGNRIGHT)
						dwExtraFlags |= ES_RIGHT;
					else if (clsColProps.nAlignment == UG_ALIGNCENTER)
						dwExtraFlags |= ES_CENTER;

					m_pStringEditControl = new CEmbeddedGridCtrl<CCMSWndProcPublisher2<COXEdit> >(this, IDC_GRIDEDIT);
					m_pStringEditControl->CreateEx(WS_EX_CLIENTEDGE, _T("EDIT"), _T(""),
						WS_CHILD | ES_MULTILINE | ES_AUTOVSCROLL | ES_WANTRETURN | dwExtraFlags, CRect(0, 0, 0, 0), this, IDC_GRIDEDIT);
					m_pStringEditControl->SetFont(&si->Drawing.Fonts.Normal);
				}
				m_pCtrlHelper->SetColCtrl(nColIndex, GRD_GRIDEDIT, m_pStringEditControl);
			}
			break;
		case GRD_MASKEDSTRING:
		case GRD_MASKEDNUMBER:
		{
			COXMaskedEdit* pEdit = m_pStringMaskedEditControl;
			UINT uiID = IDC_GRIDMASKEDSTRING;
			if (clsColProps.nDataType == GRD_MASKEDNUMBER)
			{
				pEdit = m_pNumericMaskedEditControl;
				uiID = IDC_GRIDMASKEDNUMBER;
			}

			if (!pEdit)
			{
				DWORD dwExtraFlags = 0;
				if (clsColProps.nAlignment == UG_ALIGNRIGHT)
					dwExtraFlags |= ES_RIGHT;
				else if (clsColProps.nAlignment == UG_ALIGNCENTER)
					dwExtraFlags |= ES_CENTER;

				//PTR.04.01.2005.1-16402
				//if (clsColProps.nDataType == GRD_MASKEDNUMBER)
				//	dwExtraFlags |= ES_NUMBER ;
				if (clsColProps.nDataType == GRD_MASKEDNUMBER)
				{
					m_pNumericMaskedEditControl = new CEmbeddedGridCtrl<CCMSNumericMaskedEdit>(this, uiID);
					m_pNumericMaskedEditControl->SetBkColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.Black, true);
					m_pNumericMaskedEditControl->SetTextColor(g_pGBLSystemInformationGBLForms->Drawing.Colors.White, true);
					pEdit = m_pNumericMaskedEditControl;
				}
				else
				{
					m_pStringMaskedEditControl = new CEmbeddedGridCtrl<COXMaskedEdit>(this, uiID);
					pEdit = m_pStringMaskedEditControl;
				}

				//PTR.04.14.2005.1-17495
				//PGP(04/15/2005) - Changed style from ES_AUTOVSCROLL to ES_AUTOHSCROLL (confirmed w. Peter)
				//so that the masked edit would grow horizontally till the end of the client area and
				//autohscroll after.
				pEdit->CreateEx(WS_EX_CLIENTEDGE, _T("EDIT"), _T(""),
					WS_CHILD | ES_WANTRETURN | ES_AUTOHSCROLL | dwExtraFlags, CRect(0, 0, 0, 0), this, uiID);
				pEdit->SetFont(&si->Drawing.Fonts.Normal);
			}
			m_pCtrlHelper->SetColCtrl(nColIndex, clsColProps.nDataType, pEdit);
		}
		break;
		}
	}
	//Show the current col ctrl. This is needed
	//because the current col ctrl is hidden before we purge and reconstruct
	//the ctrl helper map.
	if (m_bEmbeddedInitDone)
	{
		INT32 nCol = GetCurrentCol();
		long lRow = GetCurrentRow();
		if (lRow > -1 && m_pCtrlHelper->HasCtrl(nCol))
		{
			//Get the current focus window, if grid or none of the
			//child windows in grid has focus, do not show the embedded ctrl. PGP(06/28/2004)
			CWnd* pWndFocus = GetFocus();
			if (pWndFocus && (pWndFocus == m_CUGGrid || pWndFocus->IsChild(this)))
				m_pCtrlHelper->ShowCtrl(nCol, lRow);
		}
	}
	m_bDrawRec = bTempDrawRec;
	m_bEmbeddedInitDone = true;
}

void CCMSGrid::FetchRecordFromLookup(void)
{
	HasLookup(false);
	if (m_pAutoFillEditControl) m_pAutoFillEditControl->DoFetchRecordFromLookup();
	PostMessage(WM_SETFOCUS);
	//	GotoCell(m_pAutoFillEditControl->GetColumn(), m_pAutoFillEditControl->GetRow() );
}

// DTG. 5.25.2004
// Function name   : CCMSGrid::DeleteRow
// Description     : Delete row.
// Return type     : void
void CCMSGrid::DeleteGridRow(long lRow)
{
	//CUGCtrl does not call OnCellChange even though
	//there is a cell change involved here. We need
	//to generate one to ensure correct embedded control behavior. PGP(01/06/2004)
	long lOldRow = GetCurrentRow();
	int nOldCol = GetCurrentCol();

	//Guard flag to prevent ctrlhelper from setting any text in.
	m_pCtrlHelper->SetDeleteRowFlag(true);
	DeleteRow(lRow);
	m_pCtrlHelper->SetDeleteRowFlag(false);

	long lNewRow = GetCurrentRow();
	int nNewCol = GetCurrentCol();
	OnCellChange(nOldCol, nNewCol, lOldRow, lNewRow);
	//<TODO>Maintenance point. This is not complete if a blank row is deleted.
	m_pCtrlHelper->UpdateVisibleCtrlText();

	m_pCtrlHelper->ParentScrolled();
}

//Called in response to CMSGRID_N_DELETE_ROW notification message
//override to prevent deletion or for post/pre delete processing.
void CCMSGrid::OnDeleteRow(long lRow)
{
	if (!m_bEditMode)
		return;

	long lAddedRow = GetNumberRows() - 1;

	// DTG, 5.25.2004, moved code to a method.
	DeleteGridRow(lRow);

	InsertRow(lAddedRow);
	InitColumn_RowProperties(lAddedRow);
	//do same code as in OnKeyDown to set the dirty column as 1
	//in order to force a delete on detail record.
	QuickSetText(0, 0, _T("1"));
	*m_pbParentDirty = true;	// indirect reference to the dirty flag in the parent/buttons
	m_bDirtyCell = true;
	// DTG, 5.25.2004, commented out
	//m_pCtrlHelper->ParentScrolled() ;	//AES Controls were not redrawing on scroll.
}

//Called in response to CMSGRID_N_INSERT_ROW notification message
//override.
void CCMSGrid::OnInsertRow(long lRow)
{
	if (!m_bEditMode)
		return;

	InsertRow(lRow);
	InitColumn_RowProperties(lRow);
	//do same code as in OnKeyDown to set the dirty column as 1
	//in order to force a delete on detail record.
	QuickSetText(0, 0, _T("1"));
	*m_pbParentDirty = true;	// indirect reference to the dirty flag in the parent/buttons
	m_bDirtyCell = true;
	// DTG, 5.25.2004, commented out
	//m_pCtrlHelper->ParentScrolled() ;	//AES Controls were not redrawing on scroll.
}

//Assign properties to the embedded AutoFill used in grid.
void CCMSGrid::AssignAutoFillConfigurationData(int nCol, CCMSGridAutoFillEdit& clsGridAutoFill)
{
	ASSERT(m_pAutoFillEditControl);
	m_pAutoFillEditControl->AddAutoFillConfigurationData(nCol, clsGridAutoFill);
}

void CCMSGrid::InitColumn_RowProperties(long lRow)
{
	CString		szID(_T(""));
	CUGCell		cell;
	CMapColumnInfo& map = m_mapcolumninfo;
	POSITION	pos = map.GetStartPosition();

	while (pos)
	{	//set the cells header text and size
		map.GetNextAssoc(pos, szID, m_pMyProps);
		cell.SetAlignment((short)m_pMyProps.nAlignment);
		cell.SetDataType((short)CGBLForm::GetCellDataType(m_pMyProps.nDataType));
		cell.SetBackColor(m_pMyProps.nCellBackColor);
		cell.SetFont(&si->Drawing.Fonts.Normal);
		cell.SetText(_T(""));
		SetCell(m_pMyProps.nOrder, lRow, &cell);
	}
}

//Start menu
void CCMSGrid::OnRClicked(int col, long row, int updn, RECT* rect, POINT* point, BOOL processed)
{
	OnGridContextMenu(point);
}

//Context menu popup for grid. <TODO> phase this in so that all menu code will be in one place.
//Wait for a design document which covers all areas on this.
void CCMSGrid::OnGridContextMenu(LPPOINT lpPoint)
{
	if (!m_bEditMode || !m_bDeleteRow)
		return;

	//
	LPARAM lParam = 0;
	if (lpPoint == NULL)
	{
		RECT rc;
		long lRow = GetCurrentRow();
		int nCol = GetCurrentCol();
		GetCellRect(&nCol, &lRow, &rc);
		lParam = MAKELPARAM(rc.left + ((rc.right - rc.left) / 2), rc.top + ((rc.bottom - rc.top) / 2));
	}
	else
		lParam = MAKELPARAM(lpPoint->x, lpPoint->y);

	//Before we show a context menu, check if the underlying cell has a control
	INT32 nCol = 0;
	long lRow = 0;
	if (GetAbsoluteCellFromPoint(lpPoint->x, lpPoint->y, &nCol, &lRow) == UG_SUCCESS)
	{
		//If there is a control, embeddedgridctrl shows menus.
		if (m_pCtrlHelper->HasCtrl(nCol))
			return;
	}

	CGridContextMenuHelper clsMenuHelper(m_hWnd, lParam);
	RedrawAll();
}

//Does Window Handle exist in Validation Exclusion Map
bool CCMSGrid::IsInExclusionMap(HWND hWnd)
{
	HWND hWnd2 = NULL;
	m_mapValidationExclusion.Lookup(hWnd, hWnd2);

	return (hWnd2 != NULL);
}

//Add Window Handle to Validation Exclusion Map
void CCMSGrid::AddToExclusionMap(HWND hWnd)
{
	m_mapValidationExclusion.SetAt(hWnd, hWnd);
}

//Remove Window Handle from Validation Exclusion Map
void CCMSGrid::RemoveFromExclusionMap(HWND hWnd)
{
	m_mapValidationExclusion.RemoveKey(hWnd);
}

//Add MaintFormView Buttons to exclusion map if they exist
void CCMSGrid::AddButtonsToExclusionMap()
{
	CFrameWnd* pFrame = GetParentFrame();
	//PGP(06/30/2004) - Added DYNAMIC_DOWNCAST so that code only
	//executes for maintenanceforms.
	CMaintFormView* pMFV = DYNAMIC_DOWNCAST(CMaintFormView, pFrame->GetActiveView());
	if (pMFV != NULL && pMFV->m_dlgCMSControlButtons.GetSafeHwnd())
	{
		//Add Control Buttons to Exclusion Map
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnBack.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnCancel.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnClear.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnEdit.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnFind.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnForward.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnHelp.GetSafeHwnd());
		AddToExclusionMap(pMFV->m_dlgCMSControlButtons.m_btnPrint.GetSafeHwnd());
		m_bButtonsAddedToExclusion = true;
	}
}

//JKC 05/04/04 DefectID: 1-11076 Need to check if ok to close (send through helper validation)
LRESULT CCMSGrid::OnEscKey(WPARAM wParam, LPARAM lParam)
{
	//CWnd* pWnd = m_pCtrlHelper->GetVisibleCtrl() ;

	SetFocus();

	if (!m_pCtrlHelper->GetValidationFailed())
	{
		//Validation successful...set flag and send Escape Key again!
		m_bEscKeyAllowed = true;
		CGBLForm::SendKeys(VK_ESCAPE);
		RedrawAll();
	}
	else
	{
		//Validation Failed!
		m_bEscKeyAllowed = false;
	}

	return TRUE;
}

//void CCMSGrid::OnLButtonDown(UINT nFlags, CPoint point)
//{
//	if(m_editInProgress)
//	return;
//
//	int col = -1;
//	long row = -1;
//	RECT rect;
//	BOOL processed = FALSE;
//
//	if(GetCellFromPoint(point.x,point.y,&col,&row,&rect) == UG_SUCCESS){
//		if (GotoCell(col,row) == 2){
//			//Grid refused in OnCanMove
//			return;
//		}
//	}
//	__super::OnLButtonDown(nFlags, point);
//}

IMPLEMENT_DYNAMIC(CCMSUGGridHelper, CUGGrid)

CCMSUGGridHelper::CCMSUGGridHelper()
{
	m_bMouseActivating = false;
}

CCMSUGGridHelper::~CCMSUGGridHelper()
{
}

BEGIN_MESSAGE_MAP(CCMSUGGridHelper, CUGGrid)
	ON_WM_MOUSEMOVE()
	ON_WM_MOUSEACTIVATE()
	ON_WM_LBUTTONDOWN()
END_MESSAGE_MAP()

void CCMSUGGridHelper::OnMouseMove(UINT nFlags, CPoint point)
{
	if (nFlags & MK_LBUTTON) return;
	__super::OnMouseMove(nFlags, point);
}

int CCMSUGGridHelper::OnMouseActivate(CWnd* pDesktopWnd, UINT unHitTest, UINT message)
{
	m_bMouseActivating = true;
	int nResult = CUGGrid::OnMouseActivate(pDesktopWnd, unHitTest, message);
	m_bMouseActivating = false;
	return nResult;
}

void CCMSUGGridHelper::OnLButtonDown(UINT nFlags, CPoint point)
{
	CCMSGrid* pGrid = (CCMSGrid*)m_ctrl;
	//1-28291, PGP(10-27-2007) I think a lot of issues are caused by allowing the
	//mouse initiated focus changes to happen when an embedded control's validation
	//fails.
	if (pGrid->m_pCtrlHelper->GetValidationFailed())
	{
		//Reset flag
		pGrid->m_pCtrlHelper->ResetValidationFailed();
		ReleaseCapture();
		return;
	}
	if (pGrid->GetIsGridEntry())
	{
		int nNewCol = -1;
		long lNewRow = -1;
		RECT rect;
		if (m_ctrl->GetCellFromPoint(point.x, point.y, &nNewCol, &lNewRow, &rect) == UG_SUCCESS)
		{
			long lCurRow = pGrid->GetCurrentRow();
			long lLastRow = pGrid->GetTrueRowCount() - 1;
			if (lCurRow != lNewRow && lCurRow >= 0)
			{
				// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lCurRow.
				bool bRowWasDeleted = false;
				if (!pGrid->CanLeaveRow(lCurRow, nNewCol, &bRowWasDeleted))
				{
					if (bRowWasDeleted && lCurRow >= lLastRow) lCurRow--;
					// 1-33911 BK
					if (lCurRow < 0) lCurRow = 0;
					// InTimeTec: 10/25/2013 : TKG : Bug 9608: DEV_CT_Custom Options tab, Module Preferences form, Location/File Name field focus not moving using mouse click on next detail line
					// If moving up from the last row and the grid won't delete the last row, as validation has failed, do nothing
					if (pGrid->m_bPreventTabOut) return;
					// InTimeTec: End
					if (lCurRow == lLastRow)
					{
						pGrid->GotoCell(nNewCol, lNewRow);
						pGrid->PostMessage(WM_DELETE_END_ROW, (WPARAM)lLastRow);
					}
					else
						return;
				}
				else
				{
					// 1-33911 BK
					if (bRowWasDeleted)
					{
						lCurRow = pGrid->GetCurrentRow();
						lLastRow = pGrid->GetTrueRowCount() - 1;
						if (lCurRow > lLastRow) lCurRow = lLastRow;
						pGrid->GotoCell(nNewCol, lCurRow);
					}
				}
			}

			if (lCurRow == lLastRow && lNewRow > lLastRow)
			{
				//Trying to set focus to a filler row when the current
				//row is the last row.  Let's see if we can add a row
				//and if we can, then we'll set focus to the new row.
				lNewRow = lLastRow + 1;
				if (!pGrid->CheckNewRow(lCurRow, lNewRow))
					//New row wasn't added.  So, stop.
					return;
			}
			else if (pGrid->m_bEditMode && lNewRow == lLastRow + 1)	//sb - if trying to jump from a row other than the last row to a row which is 1 + the last row, check if okay and (maybe) add new row
			{
				if (!pGrid->CheckNewRow(lCurRow, lNewRow))
					//New row wasn't added.  So, stop.
					return;
				else if (!pGrid->AddNewRowAtEnd(lCurRow, lNewRow))
					//New row wasn't added.  So, stop.
					return;
			}
			else if (lNewRow > lLastRow)
				//Can't set focus to a filler row.
				return;

			if (pGrid->CanCellGetFocus(nNewCol, lNewRow, GF_MOUSECLICK))
			{
				pGrid->GotoCell(nNewCol, lNewRow);
				if (lNewRow < lLastRow)
				{
					// InTimeTec: 10/18/2013: HS: Bug 610:D_AR - AR Enter Payments/Adjustments grid shows incorrect amount when using up arrow
					// if this is the last row we are going to delete and the vertical scroll bar is visible, set the flag.
					if (pGrid->m_bHideLastVisibleControl && pGrid->IsVScrollVisible())
					{
						pGrid->m_bDeletingLastRow = true;
					}

					pGrid->PostMessage(WM_DELETE_END_ROW, (WPARAM)lLastRow);
				}
			}
			else
				return;
		}
	}
	__super::OnLButtonDown(nFlags, point);
}

//
void CCMSUGGridHelper::OnKeyDown(UINT nChar, UINT nRepCnt, UINT nFlags)
{
	CCMSGrid* pGrid = (CCMSGrid*)m_ctrl;
	if (nChar == VK_PRIOR)
	{
		pGrid->MovePage(true);
		return;
	}
	else if (nChar == VK_NEXT)
	{
		pGrid->MovePage(false);
		return;
	}
	__super::OnKeyDown(nChar, nRepCnt, nFlags);
}

//PTR.03.08.2005 - Debugging purposes only right now.
LRESULT CCMSUGGridHelper::WindowProc(UINT message, WPARAM wParam, LPARAM lParam)
{
	return __super::WindowProc(message, wParam, lParam);
}

//**************************************************************************
//* Procedure:     QuickGetText
//*
//* Description:   Shadows CUGCtrl QuickGetText method to allow a derived
//*                grid (like the Sales Entry Detail Grid) to determine what will be
//*                returned.
//*
//* Parameters:    col - Column Index
//*                row - Row Index
//*
//* Returns:       LPCTSTR
//*
//* Date Created:  05/05/2004 by Peter Ringering
//**************************************************************************
LPCTSTR CCMSGrid::QuickGetText(int col, long row)
{
	return __super::QuickGetText(col, row);
}

int	CCMSGrid::QuickGetText(int col, long row, CString* string)
{
	return __super::QuickGetText(col, row, string);
}

//Defect ID 1-10902, Design document: Standards.doc - 04/05/2004
//PGP(05/18/2004) - Check if the width of cell text is greater than
//cell rectangle. If so, show tooltips.
int CCMSGrid::OnHint(int col, long row, int section, CString* string)
{
	CRect rcCell;
	if (section == UG_GRID && GetCellRect(col, row, rcCell) == UG_SUCCESS)
	{
		CRect rcText;
		CDC* pDC = m_CUGGrid->GetDC();
		QuickGetText(col, row, string);
		//Calculate area to draw this text.
		pDC->DrawText(*string, rcText, DT_CALCRECT);
		m_CUGGrid->ReleaseDC(pDC);
		if (rcText.Width() > rcCell.Width())
			return TRUE;
	}
	return FALSE;
}

//bFocus = false: Header rows are painted gray
//bFocus = true : Header rows are painted blue.
void CCMSGrid::HighlightHeader(bool bFocus)
{
	CUGCell cell;
	int nCols = GetNumberCols();
	for (INT32 i = 0; i < nCols; i++)
	{
		for (int j = 1; j <= m_nHeaders; j++)
		{
			GetCell(i, (-1 * j), &cell);
			if (bFocus)
			{
				cell.SetBackColor(RGB(0, 144, 175));
				cell.SetTextColor(si->Drawing.Colors.White);
				cell.SetBorderColor(&si->Drawing.Pens.Blue);
			}
			else
			{
				cell.SetBackColor(si->Drawing.Colors.DkGray);
				cell.SetTextColor(si->Drawing.Colors.Black);
				cell.SetBorderColor(&si->Drawing.Pens.DkGray);
			}
			if (m_nHeaders > 1)
				cell.SetBorder(UG_BDR_TTHIN | UG_BDR_BTHIN);
			SetCell(i, (-1 * j), &cell);
		}

	}
	RedrawAll();
	//Defect ID 1-16554, PGP(04/07/2005) - Default ugctrl paint fills in
	//dialog background and somehow fails to erase it when grid gets focus from
	//an overlapping toplevel window.
	m_CUGGrid->Invalidate();
}

LRESULT CCMSGrid::OnEmbeddedCharDown(WPARAM wParam, LPARAM lParam)
{
	//Get current row and column.
	lParam = 0;
	CGBLForm::SendMessageToParent(this, WM_DIRTY);
	return OnCtrlCharDown((UINT)wParam, GetCurrentRow(), GetCurrentCol());
}

LRESULT CCMSGrid::OnEmbeddedKeyDown(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(lParam);
	return OnCtrlKeyDown((UINT)wParam, GetCurrentRow(), GetCurrentCol());
}

void CCMSGrid::TabOut(bool bNext)
{
	GetParent()->PostMessage(WM_NEXTDLGCTL, (WPARAM)!bNext);
	//PTR.07.21.2005.1-20018 - I know this is "patch code" but there's nothing else that
	//can be done with the way the grid was originally coded.  I hate to do it but I see
	//no other way to do this so we can tab out of a date cell in the Advanced Sales Info
	//grid yet not run into any errors in Sales Entry tender dialog.
	switch (m_pCtrlHelper->GetCtrlType(GetCurrentCol()))
	{
	case GRD_GRIDDATEPICKER:
	case GRD_GRIDACCTCTRL:
	case GRD_COMBOBOX:
		m_pCtrlHelper->HideVisibleCtrl(false);
		break;
	}
}

//UT-2602, PGP(06/30/2004) - When a cell with style UGCT_CHECKBOX is
//encountered, set an extended style of UGCT_CHECKBOXCHECKMARK to
//display a Tick mark instead of a cross.
void CCMSGrid::OnSetCell(int col, long row, CUGCell* cell)
{
	//Check for UGCT_CHECKMARK in the celltype property
	if (cell->IsPropertySet(UGCELL_CELLTYPE_SET) && cell->GetCellType() == UGCT_CHECKBOX)
	{
		long lExType = cell->GetCellTypeEx() | UGCT_CHECKBOXUSEALIGN;
		cell->SetCellTypeEx(lExType | UGCT_CHECKBOXCHECKMARK);
	}
	__super::OnSetCell(col, row, cell);
}

//Remove (), currency separators etc from currency strings.
//this function from CXML::GetGridData.
void CCMSGrid::GetCurrencyValue(CString& szValue)
{
	CGBLText::StripCurrencySymbols(szValue, si);
	szValue.Remove('%');
}

//
void CCMSGrid::GetNumericValue(CString& szValue)
{
	//JKC changed localization name to match Microsoft region names
	CGBLText::StripNumberSymbols(szValue, si);
	szValue.Remove('%');	// remove the percent sign no matter what
}

//Override to return the number of rows
//to update when SetDBValue function is called.
long CCMSGrid::GetValidRowCount()
{
	CString szText;
	long lRowCount = GetNumberRows();
	for (long lRow = 0; lRow < lRowCount; ++lRow)
	{
		szText.Empty();
		QuickGetText(0, lRow, &szText);
		if (szText.IsEmpty())
			return lRow;
	}
	return lRowCount;
}

//Restores column properties on all rows.
void CCMSGrid::ResetGrid()
{
	CString szID;
	CUGCell	cell;
	POSITION pos = m_mapcolumninfo.GetStartPosition();
	long lRowCount = GetNumberRows();

	COLPROPS colprops;
	// set the cells header text and size
	while (pos != NULL)
	{
		m_mapcolumninfo.GetNextAssoc(pos, szID, colprops);
		// set the cell with the column properties
		for (long lRow = 0; lRow <= lRowCount; lRow++)
		{
			cell.ClearAll();
			GetCell(colprops.nOrder, lRow, &cell);
			cell.SetAlignment((short)colprops.nAlignment);
			cell.SetDataType((short)CGBLForm::GetCellDataType(colprops.nDataType));
			cell.SetFont(&si->Drawing.Fonts.Normal);
			cell.SetText(_T(""));
			//This is where you will add code to suppress row line below is an exp.AES
			if (m_bNoHorizontalLines)
			{
				if (lRow < lRowCount)
				{						//remove the row lines
					cell.SetBorder(UG_BDR_TTHIN);	//get top line
					cell.SetBorder(UG_BDR_BTHIN);	//get bottom line
					cell.SetBorderColor(&si->Drawing.Pens.White);	//set line to white
				}
			}
			SetCell(colprops.nOrder, lRow, &cell);
		}
	}
	RedrawAll();
}

//Set header text from COLPROPS' szHeadingText, szHeadingText2 and szHeadingText3
//depending on how many header columns are setup.
void CCMSGrid::ResetHeader()
{
	CUGCell clsCell;
	COLPROPS clsProps;
	CMapColumnInfo& map = m_mapcolumninfo;
	POSITION pos = map.GetStartPosition();
	CString szID;
	while (pos != NULL)
	{	//set the cells header text and size
		map.GetNextAssoc(pos, szID, clsProps);
		SetColWidth(clsProps.nOrder, clsProps.bVisible ? clsProps.nDefaultColumnWidth : 0);

		clsCell.SetText(clsProps.szHeadingText);
		clsCell.SetBackColor(si->Drawing.Colors.DkGray);
		clsCell.SetAlignment(UG_ALIGNCENTER);
		clsCell.SetBorderColor(&si->Drawing.Pens.DkGray);
		clsCell.SetBorder(/*UG_BDR_RTHIN|UG_BDR_LTHIN|*/UG_BDR_TTHIN | UG_BDR_BTHIN);
		clsCell.SetFont(&si->Drawing.Fonts.Normal);

		SetCell(clsProps.nOrder, -1, &clsCell);
		//some grids have support for more than one header rows,
		//COLPROPS has szHeadingText1 and szHeadingText2 members for that purpose.
		if (m_GI->m_numberTopHdgRows > 1)
		{
			clsCell.SetText(clsProps.szHeadingText1);
			SetCell(clsProps.nOrder, -2, &clsCell);
		}

		if (m_GI->m_numberTopHdgRows > 2)
		{
			clsCell.SetText(clsProps.szHeadingText2);
			SetCell(clsProps.nOrder, -3, &clsCell);
		}
	}
}

//Uses COLPROPS::fWidthPercent to figure out what percent of the
//grid's width should be allocated to a column, then changes column widths
//using that value.
void CCMSGrid::AdjustColumnsToFit()
{
	//Get the grid's current width and adjust column headings to fit
	CRect rcGrid;
	GetWindowRect(rcGrid);
	//Account for vertical scrollwidth
	int nGridWidth = rcGrid.Width() - (m_GI->m_vScrollRect.right - m_GI->m_vScrollRect.left) - m_GI->m_sideHdgWidth;

	const INT32 nColCount = GetNumberCols();
	COLPROPS clsProps;
	CString szID;
	for (int i = 0; i < nColCount; i++)
	{
		szID.Format(_T("%d"), i);
		if (m_mapcolumninfo.Lookup(szID, clsProps))
			SetColWidth(i, (int)(clsProps.fWidthPercent * (float)nGridWidth));
	}
	AdjustComponentSizes();
	RedrawAll();
}

//Set number of grid rows to fit a page.
void CCMSGrid::AdjustRowsToFit()
{
	SetNumberRows(100);//Init to a max number rows before adjusting.
	int height = m_GI->m_gridHeight - m_GI->m_lockRowHeight;
	//height -= m_GI->m_hScrollHeight ;

	long row = m_GI->m_dragRow;
	while (height >= 0)
	{
		if (row < m_GI->m_numberRows)
			height -= GetRowHeight(row);
		else
			height -= m_GI->m_defRowHeight;
		row++;
		if (GetRowHeight(row) > height)
		{
			if (height == 0)
				row--;
			break;
		}
	}
	SetNumberRows(row);
}

//
void CCMSGrid::TranslateValue(const COLPROPS& clsProps, CString& szResult, const CString& szSource)
{
	switch (clsProps.nTranslateType)
	{
	case GRD_XLAT_NOTHING:
		break;
	case GRD_XLAT_DEBITCREDIT:									// from true/false ->debit/credit
		CGBLForm::TranslateDebitCredit(szResult, true);		// direction relative to the client (true=to the grid, false=from the grid)
		break;
	case GRD_XLAT_ACCTCLASSIF:									// from number to account classification description (Asset,...)
		CGBLForm::TranslateAcctClassif(szResult, true);		// direction relative to the client (true=to the grid, false=from the grid)
		break;
	case GRD_XLAT_ENCUMBCHECK:									// nothing at this time
		CGBLForm::TranslateEncumber(szResult, true);			// direction relative to the client (true=to the grid, false=from the grid)
		break;
	case GRD_XLAT_ACCOUNTNMBR:									// adds segment separators to the account number
		CGBLForm::TranslateAcctNumber(szResult, true);			// direction relative to the client (true=to the grid, false=from the grid)
		break;
	case GRD_XLAT_MORELESS:									// from true/false to less/more
		CGBLForm::TranslateMoreLess(szResult, true);			// direction relative to the client (true=to the grid, false=from the grid)
		break;
	case GRD_DATATOTEXT:
	{
		CCMSGrid::DATATOTEXT clsValue;
		if (m_MapDataToText.Lookup((clsProps.szID + szResult), clsValue) == TRUE) //lookup control in the map by map ID and element name AES
			szResult = clsValue.szText;
	}
	break;
	case STATIC_DATETYPE:
		szResult.Format(_T("%s/%s/%s"), szSource.Mid(0, 4), szSource.Mid(5, 2), szSource.Mid(8, 2));
		break;
	}
}

//Fill grid from a CDataSet object.
//branch for different formats and call appropriate format fns.
void CCMSGrid::FormatForGridCell(const CString& szSource, CString& szResult, const COLPROPS& clsProps)
{
	switch (CGBLForm::GetCellDataType(clsProps.nDataType))
	{
	case UGCELLDATA_NUMBER:
		CGBLForm::MT_FormatNumber(szSource, szResult, clsProps.nFractionalDigitCount, clsProps.bAllowNegNumbers);
		break;
	case UGCELLDATA_CURRENCY:
		CGBLForm::MT_FormatCurrency(szSource, szResult, clsProps.nFractionalDigitCount, clsProps.bAllowNegNumbers);
		break;
	case UGCELLDATA_TIME:
	case GRD_GRIDDATEPICKER:
	case GRD_TXTDATETIME:
		CGBLForm::MT_FormatXMLDateTime(szSource, szResult);
		break;
	case GRD_TXTSMALLDATETIME:
		CGBLForm::MT_FormatXMLDateTime(szSource, szResult, true);
		break;
	default:
	{
		szResult = szSource;
		TranslateValue(clsProps, szResult, szSource);
	}
	}
}

//
void CCMSGrid::SetCellValue(CUGCell& cell, long lRow, const COLPROPS& clsColProps, const CString& szText, CString& szConverted)
{
	static const CString STR_TRUE = _T("true");

	szConverted.Empty();

	cell.ClearAll();
	GetCell(clsColProps.nOrder, lRow, &cell);


	if (szText.GetLength() > 0)
	{
		//Apply formats before we set data to cells.
		FormatForGridCell(szText, szConverted, clsColProps);

		//If cell type is boolean, compare to true and set value
		if (clsColProps.nDataType == UGCELLDATA_BOOL)
			cell.SetBool(szText == STR_TRUE);
		else
			cell.SetText(szConverted);
	}

	cell.SetAlignment((short)clsColProps.nAlignment);								//	set cell alignment
	//need to set the cell type too, or it was cause an error by setting the wrong cell type to the cells. AES 2.3.04
	cell.SetCellType(clsColProps.nCellType);
	cell.SetDataType((short)CGBLForm::GetCellDataType(clsColProps.nDataType));									//	set data type
	cell.SetFont(&si->Drawing.Fonts.Normal);	//	set cell font

	if (m_bNoHorizontalLines)
	{																	//	check to see if grid has horizontal lines
		cell.SetBorder(UG_BDR_TTHIN);									//	get top line
		cell.SetBorder(UG_BDR_BTHIN);									//	get bottom line
		cell.SetBorderColor(&si->Drawing.Pens.White);	//	set line to white
	}
	cell.SetBackColor(clsColProps.nCellBackColor);

	SetCell(clsColProps.nOrder, lRow, &cell);
}

//
void CCMSGrid::PopulateFrom(CDataSet& clsDataSet, const CString& szXMLReturnTable)
{
	CDataTable clsDataTable;
	CDataRow clsDR;
	CUGCell cell;
	CString szText, szValue, szTemp;

	//Clear before filling.
	ResetGrid();

	//Pre-Condition: Check if table exists.
	if (!clsDataSet.TableExists(szXMLReturnTable))
		return;

	clsDataSet.GetTable(szXMLReturnTable, &clsDataTable);

	long lRowCount = clsDataTable.getRowCount();

	//Adjust number of rows before data fill.
	if (GetNumberRows() < lRowCount)
		SetNumberRows(lRowCount);

	CCMSGrid::COLPROPS clsDirtyColProps;
	CCMSGrid::COLPROPS clsColProps;

	CString szID;
	bool bValidDirtyColumn = false;
	szID.Format(_T("%d"), 0);
	if (m_mapcolumninfo.Lookup(szID, clsDirtyColProps))
		bValidDirtyColumn = true;

	INT32 nCols = GetNumberCols();
	for (long lRow = 0; lRow < lRowCount; lRow++)
	{
		//Update dirty column
		if (bValidDirtyColumn)
			SetCellValue(cell, lRow, clsDirtyColProps, _T("0"), szText);

		clsDataTable.GetRow(lRow, &clsDR);
		for (int nCol = 1; nCol < nCols; nCol++)
		{
			szID.Format(_T("%d"), nCol);
			if (m_mapcolumninfo.Lookup(szID, clsColProps) == FALSE)
			{
				ASSERT(FALSE);
				continue;
			}
			//Validation is turned to false here on purpose for reasons as shown below:
			//1. Datasets might skip null value fields and validation will popup an error
			//2. Derived grids can have invisible columns for calculations and temp storage.
			szTemp = clsDR.XMLStr(clsColProps.szField, false);

			SetCellValue(cell, lRow, clsColProps, szTemp, szText);
		}
		//Virtual fn indicating a row fill.
		OnRowFill(lRow);
	}
	RedrawAll();
	//Notification indicating successful fill.
	//GetParent()->SendMessage(WM_CTRLPOPULATED) ;
}

//
void CCMSGrid::RemoveTranslation(const COLPROPS& clsProps, CString& szText)
{
	switch (clsProps.nTranslateType)
	{
	case GRD_XLAT_NOTHING:
		break;
	case GRD_XLAT_DEBITCREDIT:
		CGBLForm::TranslateDebitCredit(szText, false);
		break;
	case GRD_XLAT_ACCTCLASSIF:
		break;
	case GRD_XLAT_ENCUMBCHECK:
		CGBLForm::TranslateDebitCredit(szText, false);
		break;
	case GRD_XLAT_ACCOUNTNMBR:
		CGBLForm::TranslateAcctNumber(szText, false);
		break;
	case GRD_XLAT_MORELESS:
		CGBLForm::TranslateMoreLess(szText, false);
		break;
	case GRD_DATATOTEXT:
	{
		CCMSGrid::DATATOTEXT clsDataToText;
		CString szIDData;
		POSITION posData = m_MapDataToText.GetStartPosition();
		while (posData != NULL)
		{
			m_MapDataToText.GetNextAssoc(posData, szIDData, clsDataToText);
			int nLength = clsProps.szID.GetLength();
			if ((clsDataToText.szText == szText) && (clsProps.szID == szIDData.Left(nLength)))
				szText = clsDataToText.szData;
		}
	}
	break;
	}
}

//
void CCMSGrid::GetCellValue(long lRow, const COLPROPS& clsProps, CString& szText)
{
	switch (CGBLForm::GetCellDataType(clsProps.nDataType))
	{
	case UGCELLDATA_NUMBER:
		GetNumericValue(szText);
		break;
	case UGCELLDATA_CURRENCY:
		GetCurrencyValue(szText);
		break;
	default:
		RemoveTranslation(clsProps, szText);
	}
}

//
void CCMSGrid::PopulateTo(CXMLDocument& docXMLData, const CString& szXMLDataTable) const
{
	CCMSGrid* const pSelf = const_cast<CCMSGrid*>(this);

	COLPROPS colprops;
	CString szText, szID;
	CUGCell cell;
	if (!docXMLData.RootExists())
		docXMLData.SetRoot(_T("ROOT"));

	CXMLElement eleRoot = docXMLData.GetDocumentElement();

	//Add a </DELETE> node
	eleRoot.AddNewChild(_T("DELETE"));

	//Add an <UPDATE> node
	CXMLElement eleUpdate = eleRoot.AddNewChild(_T("UPDATE"));

	INT32 nCols = pSelf->GetNumberCols();
	long lRowCount = pSelf->GetValidRowCount();
	for (long lRow = 0; lRow < lRowCount; lRow++)
	{
		CXMLElement eleTable = eleUpdate.AddNewChild(szXMLDataTable);
		for (int nCol = 1; nCol < nCols; nCol++)
		{
			szText.Empty();
			szID.Format(_T("%d"), nCol);
			if (m_mapcolumninfo.Lookup(szID, colprops) == FALSE)
			{
				ASSERT(FALSE);
				continue;
			}
			pSelf->GetCell(nCol, lRow, &cell);
			cell.GetText(&szText);
			pSelf->GetCellValue(lRow, colprops, szText);
			eleTable.AddNewChild(colprops.szField, szText);
		}
	}
}

LRESULT	CCMSGrid::OnGetICMSGrid(WPARAM wParam, LPARAM lParam)
{
	CGETICMSGRID* pInput = (CGETICMSGRID*)lParam;
	pInput->m_pGrid = this;
	return 0;
}

//PTR.03.03.2005 - Dundas classes should be the only classes calling OnCanMove to determine
//if the user can go to a cell.  But since existing code is doing it, we'll keep it.  However
//CCMSGridEntry needs to know if the message came from a Dundas class or a CMS class so it can
//respond appropriately and avoid a tangled cell focus mess with CCMSGrid and/or Dundas.  Therefore
//CMS should only be calling NotifyOnCanMove and not OnCanMove.
int	CCMSGrid::NotifyOnCanMove(int oldcol, long oldrow, int newcol, long newrow)
{
	m_bCMSOnCanMove = true;
	int nReturn = OnCanMove(oldcol, oldrow, newcol, newrow);
	m_bCMSOnCanMove = false;
	return nReturn;
}

//New grid focus logic.
//PTR.03.04.2005 - This is only used by grids that set m_bCMSGridEntry = true.
//and use the line-type architecture of CCMSGridEntry or the sales grids.
//This is the new focus handling logic that does not use OnCanMove to set focus.
//Dundas's grid code works best when its classes are the only code that calls OnCanMove.
//I'm keeping this in CCMSGrid and not putting it into CCMSGridEntry because
//the sales grids need to use this.  They use line-type architecture but it's a
//little different than the one in CCMSGridEntry.

//These methods are responsible for setting the focus to a cell when the user tabs or goes
//left or right.  Derived classes are free to override these methods to force focus to go
//wherever they think it should go.  If bMove = false, then this will not set focus
//but instead fill nNewCol and lNewRow with what it would have set focus to.
void CCMSGrid::Entry_MoveRight(int nNotifyCode, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove/* = true*/)
{
	DWORD dwFlags = GF_ARROW;
	if (nNotifyCode == CMSGRID_N_TAB)
		dwFlags = GF_TAB;
	if (lCurRow < 0)
		lCurRow = 0;
	nNewCol = nCurCol;
	lNewRow = lCurRow;
	long lLastRow = GetTrueRowCount() - 1;
	int nNextCol = GetNextMoveableCol(nCurCol, lCurRow, dwFlags);
	if (nNextCol >= 0)
	{
		nNewCol = nNextCol;
		if (bMove)
			GotoCell(nNewCol, lNewRow);
		return;
	}

	//At this point there are no more columns to the right of this column that can get focus
	//since nNextCol = -1.
	if (nNotifyCode == CMSGRID_N_TAB)
	{
		// InTimeTec: 10/31/2013 : HS : Bug 9608: DEV_CT_Custom Options tab, Module Preferences form, Location/File Name field focus not moving using mouse click on next detail line
		// added flag m_bPreventTabOut. If tabbing to the next row and this is not the last row, validate if can move
		if (lCurRow >= lLastRow || m_bPreventTabOut)
		{
			// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lCurRow.
			bool bRowWasDeleted = false;
			//This will force the grid to either add a new row or tab out.
			if (!CheckLeaveRow(lCurRow, nNewCol, lNewRow, bMove, &bRowWasDeleted))
				return;
			if (bRowWasDeleted && lCurRow > 0) lCurRow--;	// begbert 01-06-2009 1-33911 : don't push it below 0.
			if (!CheckNewRow(lCurRow, lCurRow + 1))
			{
				//New row wasn't added.  So, tab out.
				nNewCol = lNewRow = -1;
				if (bMove)
					TabOut(true);
				return;
			}
		}
		//Goto next row.
		//nNewCol = 0;
		lNewRow++;
		nCurCol = -1;
		lCurRow = lNewRow;
		Entry_MoveRight(nNotifyCode, nCurCol, lCurRow, nNewCol, lNewRow, bMove);
	}
}

int CCMSGrid::GetNextMoveableCol(int nCurCol, long lCurRow, DWORD dwFlags)
{
	int nLastCol = GetTrueColCount() - 1;
	if (nCurCol == nLastCol)
		return -1;

	//Loop from next column to last column.
	int nStartCol = nCurCol + 1;
	for (int nCol = nStartCol; nCol <= nLastCol; nCol++)
	{
		if (CanCellGetFocus(nCol, lCurRow, dwFlags))
			return nCol;
	}

	return -1;
}

void CCMSGrid::Entry_MoveLeft(int nNotifyCode, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove/* = true*/)
{
	DWORD dwFlags = GF_ARROW;
	if (nNotifyCode == CMSGRID_N_SHIFT_TAB)
		dwFlags = GF_TAB;
	if (lCurRow < 0)
		lCurRow = 0;
	nNewCol = nCurCol;
	lNewRow = lCurRow;
	int nPrevCol = GetPrevMoveableCol(nCurCol, lCurRow, dwFlags);
	if (nPrevCol >= 0)
	{
		nNewCol = nPrevCol;
		if (bMove)
			GotoCell(nPrevCol, lNewRow);
		return;
	}
	//At this point there are no more columns to the left of this column that can get focus.
	//since nPrevCol = -1.
	if (nNotifyCode == CMSGRID_N_SHIFT_TAB)
	{
		// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lCurRow.
		bool bRowWasDeleted = false;
		if (!CheckLeaveRow(lCurRow, nNewCol, lNewRow, bMove, &bRowWasDeleted))
			return;

		if (bRowWasDeleted) lCurRow--;
		// 1-33911 BK
		if (lCurRow < 0) lCurRow = 0;

		if (lCurRow == 0)
		{
			//first row
			//tab out.
			nNewCol = lNewRow = -1;
			if (bMove)
			{
				TabOut(false);
				SetLeftCol(0);
			}
			return;
		}
		//Goto previous row.
		nNewCol = GetTrueColCount() - 1;
		lNewRow--;
		nCurCol = GetTrueColCount();
		lCurRow = lNewRow;
		Entry_MoveLeft(nNotifyCode, nCurCol, lCurRow, nNewCol, lNewRow, bMove);
	}
}

int CCMSGrid::GetPrevMoveableCol(int nCurCol, long lCurRow, DWORD dwFlags)
{
	if (nCurCol == 0)
		return -1;

	//Loop from next column to last column.
	int nStartCol = nCurCol - 1;
	for (int nCol = nStartCol; nCol >= 0; nCol--)
	{
		if (CanCellGetFocus(nCol, lCurRow, dwFlags))
			return nCol;
	}

	return -1;
}

//OnCanMove will take care of the logic for moving up or down since MovePage is not
//calling OnCanMove and all other cell movement is being handled by Dundas with
//its built-in OnCanMove architecture.  These methods are called by this class's OnCanMove
//method when m_bCMSGridEntry is turned on.

//These methods are responsible for setting the focus from one row to another.  Derived
//classes are free to override these methods to force focus to go where ever they think it
//should go.  If bMove = false, then this will not set focus but instead fill nNewCol and
//lNewRow with what it would have set focus to.
void CCMSGrid::Entry_MoveDownTo(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove/* = true*/)
{
	nNewCol = nCurCol;
	lNewRow = lCurRow;

	// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lCurRow.
	bool bRowWasDeleted = false;
	if (!CheckLeaveRow(lCurRow, nNewCol, lNewRow, bMove, &bRowWasDeleted))
		return;

	if (bRowWasDeleted) lCurRow--;
	// 1-33911 BK
	if (lCurRow < 0) lCurRow = 0;

	long lLastRow = GetTrueRowCount() - 1;
	if (lCurRow == lLastRow)
	{
		if (!CheckNewRow(lCurRow, lCurRow + 1))
		{
			//New row wasn't added.  So, stop.
			return;
		}
	}
	if (CanCellGetFocus(nNewCol, lToRow, GF_ARROW))
	{
		lNewRow = lToRow;
		if (bMove)
			GotoCell(nNewCol, lNewRow);
		return;
	}
	else if (CheckNoUpDownFocusCol(lToRow, nCurCol, lCurRow, nNewCol, lNewRow, bMove))
	{
		return;
	}

	//We can't get focus to the next row below this one so recurse down until we
	//get to a row that can get focus or we get to the end.
	while (lCurRow != lLastRow)
	{
		lCurRow++;
		lNewRow = lCurRow;
		if (CanCellGetFocus(nNewCol, lNewRow, GF_ARROW))
		{
			GotoCell(nNewCol, lNewRow);
			return;
		}
		else if (CheckNoUpDownFocusCol(lNewRow, nCurCol, lCurRow - 1, nNewCol, lNewRow, bMove))
		{
			return;
		}
	}

	//The cells for this column in all rows below the starting row don't allow focus.  Focus does not change.
	lNewRow = nNewCol = -1;
}

void CCMSGrid::Entry_MoveUpTo(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove/* = true*/)
{
	if (lCurRow == 0)
	{
		lNewRow = nNewCol = -1;
		return;
	}
	nNewCol = nCurCol;
	lNewRow = lCurRow;

	// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lCurRow.
	bool bRowWasDeleted = false;
	if (!CheckLeaveRow(lCurRow, nNewCol, lNewRow, bMove, &bRowWasDeleted))
		return;

	if (bRowWasDeleted) lCurRow--;

	if (CanCellGetFocus(nNewCol, lToRow, GF_ARROW))
	{
		lNewRow = lToRow;
		if (bMove)
			GotoCell(nNewCol, lNewRow);
		return;
	}
	else if (CheckNoUpDownFocusCol(lToRow, nCurCol, lCurRow, nNewCol, lNewRow, bMove))
	{
		return;
	}

	//We can't get focus to the row above this one so recurse up until we
	//get to a row that can get focus or we get to the beginning.
	while (lCurRow != 0)
	{
		lCurRow--;
		lNewRow = lCurRow;
		if (CanCellGetFocus(nNewCol, lNewRow, GF_ARROW))
		{
			GotoCell(nNewCol, lNewRow);
			return;
		}
		else if (CheckNoUpDownFocusCol(lNewRow, nCurCol, lCurRow + 1, nNewCol, lNewRow, bMove))
		{
			return;
		}
	}

	//The cells for this column in all rows above the starting row don't allow focus.  Focus does not change.
	lNewRow = nNewCol = -1;
}

bool CCMSGrid::CheckNoUpDownFocusCol(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove)
{
	int nCheckCol = GetNoUpDownFocusCol(lToRow, nCurCol, lCurRow);
	if (nCheckCol >= 0)
	{
		nNewCol = nCheckCol;
		lNewRow = lToRow;
		if (bMove)
			GotoCell(nNewCol, lNewRow);
		return true;
	}
	return false;
}

void CCMSGrid::Entry_GoRight(int nCurCol, long lCurRow)
{
	int nNewCol(-1);
	long lNewRow(-1);
	Entry_MoveRight(CMSGRID_N_TAB, nCurCol, lCurRow, nNewCol, lNewRow);
}

void CCMSGrid::Entry_GoLeft(int nCurCol, long lCurRow)
{
	int nNewCol(-1);
	long lNewRow(-1);
	Entry_MoveLeft(CMSGRID_N_SHIFT_TAB, nCurCol, lCurRow, nNewCol, lNewRow);
}

void CCMSGrid::Entry_GoDown(int nCurCol, long lCurRow)
{
	int nNewCol(-1);
	long lNewRow(-1);
	Entry_MoveDownTo(lCurRow + 1, nCurCol, lCurRow, nNewCol, lNewRow);
}

void CCMSGrid::Entry_GoUp(int nCurCol, long lCurRow)
{
	int nNewCol(-1);
	long lNewRow(-1);
	Entry_MoveUpTo(lCurRow - 1, nCurCol, lCurRow, nNewCol, lNewRow);
}

void CCMSGrid::Entry_MoveNearestInRow(int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove/* = true*/, bool bCheckUp/* = true*/)
{
	//First let's see if we can go to the current cell.
	if (CanCellGetFocus(nCurCol, lCurRow, GF_ARROW))
	{
		//Whoohoo!  We're out of here.
		nNewCol = nCurCol;
		lNewRow = lCurRow;
		if (bMove)
			GotoCell(nNewCol, lNewRow);
		return;
	}

	//OK, we can't go to the current cell.  Let's see if we can go to the left.  That's the next best thing.
	nNewCol = nCurCol - 1;
	while (nNewCol >= 0)
	{
		if (CanCellGetFocus(nNewCol, lCurRow, GF_ARROW))
		{
			//This will do.
			lNewRow = lCurRow;
			if (bMove)
				GotoCell(nNewCol, lNewRow);
			return;
		}
		nNewCol--;
	}

	//OK, we can't go to the left of the current cell.  Let's see if we can go to the right.
	nNewCol = nCurCol + 1;
	int nLastCol = GetTrueColCount() - 1;
	while (nNewCol <= nLastCol)
	{
		if (CanCellGetFocus(nNewCol, lCurRow, GF_ARROW))
		{
			//This will do.
			lNewRow = lCurRow;
			if (bMove)
				GotoCell(nNewCol, lNewRow);
			return;
		}
		nNewCol++;
	}

	//Well, it looks like this row is totally disabled.
	if (!bCheckUp || lCurRow <= 0)
	{
		//We're out of here.  No success.
		nNewCol = lNewRow = -1;
		return;
	}

	//Let's keep on walking up.
	Entry_MoveNearestInRow(nCurCol, lCurRow - 1, nNewCol, lNewRow, bMove, true);
}

bool CCMSGrid::CheckLeaveRow(long lCurRow, int& nNewCol, long& lNewRow, bool bMove, bool* pbRowWasDeleted /*=NULL*/)
{
	int nNewColTemp(-1);
	// begbert 12-16-2009 1-33911 : Added bRowWasDeleted and the resulting adjustment to lNewRow.
	if (CanLeaveRow(lCurRow, nNewColTemp, pbRowWasDeleted))
		return true;

	if (pbRowWasDeleted && *pbRowWasDeleted && lNewRow >= lCurRow) lNewRow--;
	// 1-33911 BK
	if (lNewRow < 0) lNewRow = 0;

	if (nNewColTemp < 0)
	{
		lNewRow = nNewCol = -1;
		return false;
	}
	lNewRow = lCurRow;
	nNewCol = nNewColTemp;
	if (bMove)
		GotoCell(nNewCol, lNewRow);

	return false;
}

//The purpose of this method is to ask: "Can I set focus to this cell?"

//***WARNING! WARNING! DO NOT PUT IN ANY GOTOCELL CODE HERE!!!***

//dwFlags can contain the flags:
//GF_TAB(this is from a TAB keystroke)
//GF_MOUSECLICK(this is from a mouse click).
//GF_ARROW(this is from an arrow button or page up/down button).
bool CCMSGrid::CanCellGetFocus(int nCol, long lRow, DWORD dwFlags)
{
	DWORD dwStyle = GetCellStyle(nCol, lRow);
	bool bSetFocus = (dwStyle & CMSCS_SETFOCUS) ? true : false;
	if (!bSetFocus)
		return false;

	if (dwFlags & GF_TAB)
	{
		bool bTabStop = (dwStyle & CMSCS_TABSTOP) ? true : false;
		if (!bTabStop)
			return false;
	}
	return true;
}

DWORD CCMSGrid::GetCellStyle(int nCol, long lRow)
{
	return CMSCS_EDITABLE | CMSCS_TABSTOP | CMSCS_SETFOCUS;
}

//Returns the number of rows in this grid minus any "filler" rows that are used to make an empty
//grid look like a grid to the user.  Override this to subtract out whatever filler rows you
//have setup.
long CCMSGrid::GetTrueRowCount()
{
	return GetNumberRows();
}

//Returns the number of columns in this grid minus any "filler" columns that are used to make an empty
//grid look like a grid to the user.  Override this to subtract out whatever filler columns you
//have setup.
int CCMSGrid::GetTrueColCount()
{
	return GetNumberCols();
}

bool CCMSGrid::CheckNewRow(long lOldRow, long lNewRow)
{
	if (lOldRow == lNewRow)
		return true;

	if (!m_bEditMode)
		return false;

	if (lOldRow >= GetTrueRowCount() - 1)
		return AddNewRowAtEnd(lOldRow, lNewRow);

	return true;
}

//PTR.03.11.2005 - Message sent when the top header is clicked before the grid gets focus.
LRESULT	CCMSGrid::OnCMS_THClicked(WPARAM wParam, LPARAM lParam)
{
	return 0;
}

//PTR.03.11.2005 - This is so if we ever decide to change the top header colors,
//then all we need to do is change this function.
//dwStyle can be a combination of any of the CMSTH_ flags in cmsdll/GBLConstants.h.
void CCMSGrid::GetTHColor(DWORD dwStyle, COLORREF& clsBackColor, COLORREF& clsTextColor, CPen*& pBorderColor)
{
	if (dwStyle & CMSTH_FOCUSED)
	{
		clsBackColor = si->Drawing.Colors.Blue;
		clsTextColor = si->Drawing.Colors.White;
		pBorderColor = &si->Drawing.Pens.Blue;
	}
	else
	{
		clsBackColor = si->Drawing.Colors.DkGray;
		clsTextColor = si->Drawing.Colors.Black;
		pBorderColor = &si->Drawing.Pens.DkGray;
	}
}

//PTR.03.21.2005.1-16703
void CCMSGrid::GotoTopLeftCell()
{
	int nNewCol(-1);
	long lNewRow(-1);
	Entry_MoveRight(CMSGRID_N_TAB, -1, 0, nNewCol, lNewRow, true);
}

LRESULT CCMSGrid::OnCMS_Invalidate(WPARAM wParam, LPARAM lParam)
{
	Invalidate();
	return 0;
}

//PTR.07.19.2005.1-18802 - Returns the passed in text formatted using the passed-in mask.
CString CCMSGrid::FormatFromMask(const CString& szText, const CString& szMask)
{
	return CGBLForm::FormatFromMask(szText, szMask, m_txtMasker);
}

// begbert 05-01-2008 1-29610 : make invisible columns unsizable
int CCMSGrid::OnCanSizeCol(int col)
{
	if (!IsColumnVisible(col)) return FALSE;
	return __super::OnCanSizeCol(col);
}

double CCMSGrid::GetDPI()
{
	if (m_dpi < 0)
	{
		CDC* screen = GetDC();
		m_dpi = screen->GetDeviceCaps(LOGPIXELSX);
		ReleaseDC(screen);
	}
	return m_dpi;
}

// Helper function for dealing with hi-res monitor scaling
int CCMSGrid::Scale(int length)
{
	return (int)(length * GetDPI() / 96 + 0.5);
}

//---------------------------------------------------------------
//PTR.04.01.2005.1-16402 - Need to subclass masked edit for numeric masked edit.
IMPLEMENT_DYNAMIC(CCMSNumericMaskedEdit, COXMaskedEdit)
CCMSNumericMaskedEdit::CCMSNumericMaskedEdit(LPCTSTR pszMask/*=_T("")*/)
	: COXMaskedEdit(pszMask)
	, m_nFractionalCount(4)
	, m_clrText(::GetSysColor(COLOR_WINDOWTEXT))
	, m_clrBack(::GetSysColor(COLOR_WINDOW))
{
}

BEGIN_MESSAGE_MAP(CCMSNumericMaskedEdit, COXMaskedEdit)
	ON_WM_CHAR()
	ON_WM_CTLCOLOR_REFLECT()
END_MESSAGE_MAP()

void CCMSNumericMaskedEdit::OnChar(UINT nChar, UINT nRepCnt, UINT nFlags)
{
	UINT nDecimal = UINT(g_pGBLSystemInformationGBLForms->Localization.CurrencyDecimalSeparator.GetAt(0));
	UINT nNegative = UINT(g_pGBLSystemInformationGBLForms->Localization.NegativeSign.GetAt(0));
	if (nChar < '0' || nChar > '9')
	{
		//nChar is not Numeric.
		if (nChar == nDecimal)
		{
			//If no decimals are allowed then the decimal char is invalid.
			if (m_nFractionalCount <= 0)
				return InvalidBeep();
		}
		else if (!(nChar == VK_BACK || nChar == nNegative))
		{
			//All characters except 0-9, VK_BACK, and the negative sign are invalid.
			return InvalidBeep();
		}
	}

	__super::OnChar(nChar, nRepCnt, nFlags);
}

void CCMSNumericMaskedEdit::InvalidBeep()
{
	::MessageBeep(MB_ICONEXCLAMATION);
}

void CCMSNumericMaskedEdit::SetBkColor(COLORREF clrBack, BOOL bRedraw/*=TRUE*/)
{
	m_clrBack = clrBack;
	//	if(bRedraw && GetSafeHwnd())
	//		RedrawWindow();
}

void CCMSNumericMaskedEdit::SetTextColor(COLORREF clrText, BOOL bRedraw/*=TRUE*/)
{
	m_clrText = clrText;
	//	if(bRedraw && GetSafeHwnd())
	//		RedrawWindow();
}

// Handle reflected WM_CTLCOLOR to set custom control color and font.
HBRUSH CCMSNumericMaskedEdit::CtlColor(CDC* pDC, UINT nCtlColor)
{
	UNREFERENCED_PARAMETER(nCtlColor);

	COLORREF clrText = GetTextColor();
	COLORREF clrBk = GetBkColor();
	if (!IsWindowEnabled())
	{
		clrText = ::GetSysColor(COLOR_GRAYTEXT);
		clrBk = ::GetSysColor(COLOR_BTNFACE);
	}
	pDC->SetTextColor(clrText);
	pDC->SetBkColor(clrBk);

	static CBrush brush;
	if ((HBRUSH)brush != NULL)
		brush.DeleteObject();
	brush.CreateSolidBrush(clrBk);

	return (HBRUSH)brush;
}

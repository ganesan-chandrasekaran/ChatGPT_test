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
 *******************************************************************************
 * Initial code - sbarber
 ******************************************************************************/

#include "stdafx.h"
#include "..\cmsdll\DoubleString.h"
#include "..\gblforms\CMSNotifyEnabledGrid.h"
#include "APEnterBillsConstants.h"
#include "APLineTypeFactory.h"
#include "APEnterBillsLineManager.h"
#include "APEnterBillsMessages.h"
#include "APEnterBillsHelpers.h"
#include "PPG_APEnterBillsDetail.h"
#include "..\cmsdll\CMSTaskScheduler.h"
#include "APEnterBillsTotalSharer.h"
#include "..\cmsdll\GBLText.h"

using namespace APEnterBills;

class CScrollGridTask : public CCMSTaskBase
{
public:
	CScrollGridTask(CCMSGrid* pGrid) : m_pGrid(pGrid) {};
	CScrollGridTask(const CScrollGridTask& rhs) : m_pGrid(rhs.m_pGrid) {};
	virtual ~CScrollGridTask(void) {};

	const CScrollGridTask& operator= (const CScrollGridTask& rhs)
	{
		if (this != &rhs)		m_pGrid = rhs.m_pGrid;
		return *this;
	}

	virtual ICMSTask* Clone(void)
	{
		return new CScrollGridTask(*this);
	}

	virtual bool	Execute(ICMSTaskProcessor* pProcessor)
	{
		ASSERT(m_pGrid);
		ASSERT(pProcessor);

		//Defect ID 1-25044, PGP(07/18/2006) - WM_HSCROLL and WM_VSCROLL send SetFocus messages to grid.
		//So remember the current focus and give it back at end.
		HWND hWnd = GetFocus();
		m_pGrid->SendMessage(WM_HSCROLL, MAKEWORD(SB_LEFT, NULL), NULL);
		m_pGrid->SendMessage(WM_HSCROLL, MAKEWORD(SB_ENDSCROLL, NULL), NULL);
		pProcessor->Scheduler->Remove(this);
		//
		if (hWnd)
			PostMessage(GetParent(hWnd), WM_NEXTDLGCTL, (WPARAM)hWnd, TRUE);

		return true;
	}

protected:

private:
	CCMSGrid* m_pGrid;
};

//------------------------------------------------------------------------------
CAPEnterBillsLineManager::CAPEnterBillsLineManager(void)
	: m_objLineTypes()
	, m_objPublisher()
	, m_objIDGenerator()
	, m_bolLineError(FALSE)
	, m_szErrorCaption(_T(""))
	, m_szErrorMsg(_T(""))
	, m_intErrorColumn(-1)
	, m_lngErrorRow(-1)
	, m_bolDirtyTotal(FALSE)
	, m_bolRefreshLine(FALSE)
	, si(g_pGBLSystemInformationAPForms)
	, m_bAlwaysShow1099(false)	// begbert 03-29-2010 1-34191 : Added this
	, m_bFromOnResetGrid(false)	// 10/24/2019 CJB - PBI 51252
{
	CAPLineIDGenerator::Reset();

	CAPLineTypePtr objAutoPtr;

	//create the line type objects on the heap, place the pointers inside of std::auto_ptr objects
	//(this is so the objects will be deleted automatically when the manager's destructor fires)
	//and store the auto_ptr's in a map for easy reference by line type. Also make the
	//manager subscribe to any messages from each line type (using the += operator).
	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::Direct));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::PrePaid));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::Future));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::Inventory));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::Landing));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::Allocation));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::AllocationAdjustment));
	*objAutoPtr += this;
	m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;

	if (CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::AdjustPosted)
	{
		objAutoPtr.reset(CAPLineTypeFactory::Create(DetailLineTypes::None));
		*objAutoPtr += this;
		m_objLineTypes[objAutoPtr->Caption()] = objAutoPtr;
	}

	CAPEnterBillsTotalSharer::RegisterListener(this, [this]() { OnTotalsChanged(); });
}

//------------------------------------------------------------------------------
CAPEnterBillsLineManager::~CAPEnterBillsLineManager(void)
{
	CAPEnterBillsTotalSharer::UnregisterListener(this);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::Notify(CCMSMessage& objMessage)
{
	//capture messages from the grid and perform the correct action based on the type of notification
	switch (objMessage.GetClassID())
	{
	case ID_CMSMSG_GRIDXMLPARAMS:	//grid messages are of class id ID_CMSMSG_GRIDXMLPARAMS; ignore anything else
		CCMSGridMessage* const p_objMsg = (CCMSGridMessage*)&objMessage;

		switch (p_objMsg->GetMessageType())
		{
		case CMSUIGrid::eCanMove:
			OnCanMove(*p_objMsg);
			break;
		case CMSUIGrid::eSetFocusSection:
			OnSetFocus(*p_objMsg);
			break;
		case CMSUIGrid::eKillFocusSection:
			OnKillFocus(*p_objMsg);
			break;
		case CMSUIGrid::eColumnChange:
			OnKillFocusColumn(*p_objMsg);
			OnSetFocusColumn(*p_objMsg);
			break;
		case CMSUIGrid::eRowChange:
			OnKillFocusRow(*p_objMsg);
			OnSetFocusRow(*p_objMsg);
			break;
		case CMSUIGrid::eCellTypeNotify:
			OnCellTypeNotify(*p_objMsg);
			break;
		case CMSUIGrid::eGetMessage:
			OnGetMessage(*p_objMsg);
			break;
		case CMSUIGrid::eDeleteRow:
			OnDeleteRow(*p_objMsg);
			break;
		case CMSUIGrid::eAfterDeleteRow:
			OnAfterDeleteRow(*p_objMsg);
			break;
		case CMSUIGrid::eCanExit:
			OnCanExit(*p_objMsg);
			break;
		case CMSUIGrid::eAutoFillConfigure:
			OnAutoFillConfigure(*p_objMsg);
			break;
		case CMSUIGrid::eControlPopulated:
			OnGridPopulated(*p_objMsg);
			break;
		case CMSUIGrid::eFetchSuccess:
			OnFetchSuccess(*p_objMsg);
			break;
		case CMSUIGrid::eFetchFail:
			OnFetchFail(*p_objMsg);
			break;
		case CMSUIGrid::eOnChar:
			OnCtrlCharDown(*p_objMsg);
			break;
		case CMSUIGrid::eResetGrid:
		case ID_CMSMSG_AP_ENTERBILLS_RESETGRID:
			OnResetGrid(*p_objMsg);
			break;
		case CMSUIGrid::eValidate:
			OnValidateContents(*p_objMsg);
			break;
		case CMSUIGrid::eOnVendorChange:	// begbert 11-05-2009 1-30187: Added this handler
			OnVendorChange(*p_objMsg);
			break;
		case CMSUIGrid::eEditFinish:
			OnEditFinish(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_GETHEADERDATA:
			m_objPublisher.Notify(objMessage);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_RESETLINE:
			OnResetLine(*p_objMsg);
			break;
			//Defect ID 1-28429, PGP(11-04-2007) Added message to report discount column details.
		case ID_CMSMSG_AP_ENTERBILLS_GETDCOLDETAILS:
		{
			CCMSMessageAPEnterBillsGetColDetails* const pMsg = (CCMSMessageAPEnterBillsGetColDetails*)p_objMsg;
			OnGetColDetails(*pMsg);
		}
		break;
		case ID_CMSMSG_AP_ENTERBILLS_SETDISPLAYCOLUMN:
		{
			CCMSMessageAPEnterBillsDisplayColumn* const pMsg = (CCMSMessageAPEnterBillsDisplayColumn*)p_objMsg;
			OnShowColumn(*pMsg);
		}
		break;
		case ID_CMSMSG_AP_ENTERBILLS_CALCTOTAL:
			RecalculateTotal(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_SETUPDATEDETAIL:
		{
			CCMSMessageAPEnterBillsUpdateDetail* const pMsg = (CCMSMessageAPEnterBillsUpdateDetail*)p_objMsg;
			OnRollupCosts(*pMsg);
		}
		break;
		case ID_CMSMSG_AP_ENTERBILLS_PUSHHEADERDATA:
		{
			CCMSMessageAPEnterBillsPushHeader* const pMsg = (CCMSMessageAPEnterBillsPushHeader*)p_objMsg;
			OnChangeColumns(*pMsg);
		}
		break;
		case ID_CMSMSG_AP_ENTERBILLS_PREPAID_QUERY:
		{
			CCMSMessageAPEnterBillsPrepaidQuery* const pMsg = (CCMSMessageAPEnterBillsPrepaidQuery*)p_objMsg;
			OnHasPrepaids(*pMsg);
		}
		break;
		case ID_CMSMSG_AP_ENTERBILLS_SAVE_GRID:
			OnSaveGrid(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_SENDTO_CELL:
			OnGotoCell(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_BEFORE_SAVE:	// begbert 06-14-2006 1-14701
			OnBeforeSave(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_GOTO_CELL:
			m_objPublisher.Notify(*p_objMsg);
			break;
		case ID_CMSMSG_AP_ENTERBILLS_SETMODE:
			InitLineFooter(*p_objMsg);
			break;
			// InTimeTec: 12/23/2013: HS: 13840 - D_AP_GL Account Validation, Fund and Non-fund - D - Condition 8
		case ID_CMSMSG_AP_ENTERBILLS_ENABLE_GLACCOUNTS:
			// Only process if this is Adjust posted item window.
			if (CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::AdjustPosted)
			{
				EnableGLAccounts(*p_objMsg);
			}
			break;
			// InTimeTec: End
		};
	};
}

// InTimeTec: 12/23/2013: HS: 13840 - D_AP_GL Account Validation, Fund and Non-fund - D - Condition 8
// Call the appropriate line type class to validate and enable the GL account.
void CAPEnterBillsLineManager::EnableGLAccounts(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CString szLineType(_T(""));
	const long lngRows = GetPopulatedRowCount(*p_objGrid);

	for (long lngRow = lngRows - 1; lngRow > -1; lngRow--)
	{
		//get the line type object that maps to this line type
		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		ASSERT(!szLineType.IsEmpty());
		if (szLineType == CGBLResources::GetResourceString(LineTypeStringIDs::PrePaid) || szLineType == CGBLResources::GetResourceString(LineTypeStringIDs::Future))
		{
			LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
			if (iter != m_objLineTypes.end())
			{
				objMessage.SetRow(lngRow);
				iter->second->EnableGLAccounts(objMessage);
			}
		}
	}
}
// InTimeTec: End

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnCanMove(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (objMessage.GetNewRow() == -1)
	{
		objMessage.SetReturnStatus(FALSE);
		return;
	}
	else if (objMessage.GetNewCol() > DetailColumns::LotExpiryDate)
	{
		objMessage.SetReturnStatus(FALSE);
		return;
	}
	else
	{
		CUGCell	cell;
		p_objGrid->GetCell(objMessage.GetNewCol(), objMessage.GetNewRow(), &cell);

		if (cell.GetBackColor() == si->Drawing.Colors.Gray)
		{
			objMessage.SetReturnStatus(FALSE);
			return;
		}
	}

	CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetNewRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	//if we are not in edit mode, don't allow the user to navigate to an empty line in the grid
	if (!p_objGrid->m_bEditMode && objMessage.GetNewRow() > -1 && szLineType.IsEmpty())
	{
		//Part of fixing UT-2284, PGP(08/19/2004) caused assert when moving up from an empty line.
		objMessage.SetReturnStatus(FALSE);
		return;
	}
	// begbert 07-25-2018 Bug 43683 : If we're in posting adjustment mode you can't move to an empty line (and thus add more lines) either.
	if (CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::AdjustPosted && szLineType.IsEmpty())
	{
		objMessage.SetReturnStatus(FALSE);
		return;
	}
	//if we are trying to move to the first line in the grid, it's okay
	else if (objMessage.GetOldRow() < 0 && objMessage.GetNewRow() == 0)
		return;
	//if we are just moving from one cell to another on the same row, it's okay if the line type says it's okay
	else if (objMessage.GetOldRow() == objMessage.GetNewRow())
	{
		ASSERT(iter != m_objLineTypes.end());
		iter->second->OnCanMove(objMessage);
		return;
	}
	//if we are trying to move from the header row to another line other than the first line, it's not okay
	else if (objMessage.GetOldRow() < 0 && objMessage.GetNewRow() > 0)
	{
		objMessage.SetReturnStatus(FALSE);
		return;
	}
	else if (!p_objGrid->m_bEditMode && objMessage.GetNewRow() < GetPopulatedRowCount(*p_objGrid))
		return;
	//if a row validation error was raised earlier, we can't move
	else if (HaveRaisedError())
	{
		objMessage.SetReturnStatus(FALSE);
		return;
	}

	if (p_objGrid->m_pDatePickerCtrl) p_objGrid->m_pDatePickerCtrl->DisableValidation(true);

	//all the following functions will operate on the row returned by CCMSGridMessage::GetRow.
	//so we save off it's contents and then change the row to the row we are leaving.
	//we will restore the contents before returning to the caller
	const long lngRow = objMessage.GetRow();
	objMessage.SetRow(objMessage.GetOldRow());

	//locate the line type object which should operate on this row
	szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow());
	if (szLineType.IsEmpty())
	{
		szLineType = CGBLResources::GetResourceString(LineTypeStringIDs::Direct);
		p_objGrid->QuickSetText(DetailColumns::LineType, objMessage.GetRow(), szLineType);
		InitializeLine(objMessage);
	}

	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	//find out how many populated rows are in the grid and...
	const long lngRows = GetPopulatedRowCount(*p_objGrid);

	//if we are moving up the grid...
	if (objMessage.GetOldRow() > objMessage.GetNewRow())
	{
		if (objMessage.GetOldRow() == lngRows)
		{
			//if this is the last empty line in the grid, we can move there
			if (iter->second->IsEmptyLine(objMessage))
			{
				objMessage.SetRow(lngRow);
				return;
			}
		}
	}
	else if (objMessage.GetOldRow() < objMessage.GetNewRow())
	{
		if (objMessage.GetNewRow() > lngRows)
		{
			objMessage.SetReturnStatus(FALSE);
			return;
		}
	}

	if (objMessage.GetReturnStatus())
	{
		//this will validate all columns.
		CString szErrorCaption(_T(""));
		CString szErrorMessage(_T(""));
		int intErrorCol = -1;
		if (m_bFromOnResetGrid == false)	// 10/24/2019 CJB - PBI 51252 - When resetting the grid, do not validate grid lines, just clear the grid
		{
			intErrorCol = iter->second->IsValidLine(objMessage, szErrorCaption, szErrorMessage);	//this method returns the index of the column with a problem
		}
		objMessage.SetReturnStatus(intErrorCol < 0);

		//if we are trying to change rows...
		if (objMessage.GetOldRow() != objMessage.GetNewRow())
		{
			//was the row valid?
			if (!objMessage.GetReturnStatus() && !HaveRaisedError())		//raise the error only once. RaiseError's flag will be reset by OnSetFocusRow/OnSetFocus.
			{
				const BOOL bolEmptyLine = iter->second->IsEmptyLine(objMessage);		//was the row just empty?
				//if it was not empty or if it was and the row we are moving from is not the last row in the grid, flag an error. the error is displayed in OnExit.
				if (!bolEmptyLine || (bolEmptyLine && objMessage.GetOldRow() < GetPopulatedRowCount(*p_objGrid) - 1))
				{
					CGBLForm::CMSMessageBox(p_objGrid, 0, 0, MB_OK | MB_ICONERROR, szErrorMessage, szErrorCaption);
					RaisedError(TRUE);
					SetErrorColumn(intErrorCol);
					SetErrorRow(objMessage.GetOldRow());
					p_objGrid->PostMessage(WM_SETFOCUS);
				}
			}
		}

		if (objMessage.GetNewCol() == DetailColumns::LineType) SendScrollMessage(objMessage);
	}

	// begbert 05-15-2009 1-32616 : Moved this after the field validation because we want to
	//   make sure we have a valid starting serial before generating others based on it.
	if (objMessage.GetReturnStatus())
		iter->second->OnCanMove(objMessage);	//this will validate the column we are leaving


	objMessage.SetRow(lngRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnSetFocus(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	RaisedError(FALSE);	//we are setting focus on the grid so we will clear any previous errors so the user can navigate

	if (p_objGrid->m_pAccountControl) p_objGrid->m_pAccountControl->SetHandleSelectionFromLookup(true);

	//is this line empty? if so...
	// begbert 07-25-2018 Bug 43683 : ...normally you'd created a Direct line when an empty is clicked on, but we don't if we're in Adjust Posted mode.
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	if (CAPLineTypeFactory::GetMode() != CAPLineTypeFactory::AdjustPosted && szLineType.IsEmpty())
	{
		//get the direct line type object and tell it to initialize the row
		LineTypes::const_iterator	iter = m_objLineTypes.find(CGBLResources::GetResourceString(LineTypeStringIDs::Direct));
		ASSERT(iter != m_objLineTypes.end());
		iter->second->InitializeLine(objMessage);
	}

	const long lngRow = objMessage.GetNewRow();
	objMessage.SetNewRow(objMessage.GetRow());
	objMessage.SetNewRow(lngRow);

	p_objGrid->m_bDeleteRow = p_objGrid->m_bEditMode && IsDeletableLine(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnKillFocus(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	if (iter != m_objLineTypes.end()) iter->second->OnKillFocus(objMessage);

	//has someone deleted a line or changed the contents of a cell which affects the invoice total? if so, recalculate the invoice total
	if (GetRecalculateTotal()) RecalculateTotal(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnSetFocusRow(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetNewRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.end();

	if (!szLineType.IsEmpty() && !p_objGrid->m_bEditMode)
	{
		iter = m_objLineTypes.find(szLineType);
		if (iter != m_objLineTypes.end()) iter->second->DisplayColumnHeader(objMessage);
	}

	NotifyLineChange(objMessage);		//notify parent that we have changed lines so it can display the grid line status

	//don't perform any editing actions if we are in view mode
	if (!p_objGrid->m_bEditMode) return;

	RaisedError(FALSE);						//reset the error flag. obviously the last row was valid since we are here. we will validate this row when we try to leave it.
	if (GetRecalculateTotal()) RecalculateTotal(objMessage);		//has someone deleted a line or changed the contents of a cell which affects the invoice total?

	const long lngRow = objMessage.GetRow();
	const long lngGridRows = p_objGrid->GetNumberRows();
	const long lngNewRow = objMessage.GetNewRow();

	//if we just moved to the last row on the grid, create a new empty row
	if (lngNewRow == lngGridRows - 1) p_objGrid->SetNumberRows(lngGridRows + 1);

	//if this is a new line, initialize it
	if (szLineType.IsEmpty())
	{
		// begbert 12-03-2014 PBI 11538 : If there's a row above this one borrow its line type, else make it a direct line
		iter = m_objLineTypes.find(lngNewRow > 0 ? p_objGrid->QuickGetText(DetailColumns::LineType, lngNewRow - 1) : RESSTRING(LineTypeStringIDs::Direct));
		ASSERT(iter != m_objLineTypes.end());
		objMessage.SetRow(objMessage.GetNewRow());
		iter->second->InitializeLine(objMessage);
	}
	//else, find the line type object for this row and let it perform any needed actions on this row before we begin editing it
	else
	{
		iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		objMessage.SetRow(objMessage.GetNewRow());
		iter->second->OnSetFocusRow(objMessage);
	}

	//is this row deletable? it is if we are in edit mode and the line is not an allocation child row
	p_objGrid->m_bDeleteRow = p_objGrid->m_bEditMode && IsDeletableLine(objMessage);

	objMessage.SetRow(lngRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnKillFocusRow(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//don't perform any editing actions if we are in view mode
	if (!p_objGrid->m_bEditMode || objMessage.GetOldRow() < 0) return;

	//has someone deleted a line or changed the contents of a cell which affects the invoice total? if so, recalculate the invoice total
	if (GetRecalculateTotal()) RecalculateTotal(objMessage);

	const long lngRow = objMessage.GetRow();

	//get the line type object for the row we are leaving
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetOldRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	objMessage.SetRow(objMessage.GetOldRow());

	//if we are moving up in the grid...
	if (objMessage.GetNewRow() < objMessage.GetOldRow())
	{
		//ask the line type object if the row we are leaving is empty
		if (iter->second->IsEmptyLine(objMessage))
		{
			//the row is unused. is it the last used row in the grid?
			const long lngRows = GetPopulatedRowCount(*p_objGrid);
			if (objMessage.GetOldRow() == lngRows)
			{
				//if there are any child lines associated with this row, remove them (there should not be since it is an unused row)
				DeleteChildLines(objMessage);
				iter->second->MakeEmpty(objMessage);	//reset the line's display properties so there is no text displayed and the cell backgrounds are white
			}
		}
	}

	//this is a valid row; let the line type object perform any needed actions before leaving the row
	iter->second->OnKillFocusRow(objMessage);
	objMessage.SetRow(lngRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnSetFocusColumn(CCMSGridMessage& objMessage)
{
	if (objMessage.GetRow() < 0) return;

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//if we are not in edit mode, don't change anything in the grid
	if (!p_objGrid->m_bEditMode) return;

	//reinitialize the line if the line type in the combo box has changed.
	RefreshLine(objMessage);

	//find the line type object for this row
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	if (szLineType.IsEmpty()) return;

	const int intCol = objMessage.GetCol();
	objMessage.SetCol(objMessage.GetNewCol());

	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	if (iter == m_objLineTypes.end()) return;

	//if the user moves to the fixed line type column, then scroll the movable part of the grid  all the way to the left.
	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	// The last column is now Lot Expiration
	if (objMessage.GetCol() == DetailColumns::LineType || objMessage.GetCol() > DetailColumns::LotExpiryDate)
		SendScrollMessage(objMessage);

	//let line type object perform any required setup actions before editing this cell.
	iter->second->OnSetFocusCell(objMessage);

	objMessage.SetCol(intCol);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnKillFocusColumn(CCMSGridMessage& objMessage)
{
	if (objMessage.GetRow() < 0) return;

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//if we are not in edit mode, don't change anything in the grid
	if (!p_objGrid->m_bEditMode) return;

	//has someone deleted a line or changed the contents of a cell which affects the invoice total? if so, recalculate the invoice total
	if (GetRecalculateTotal()) RecalculateTotal(objMessage);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	if (szLineType.IsEmpty()) return;

	const int intCol = objMessage.GetCol();
	objMessage.SetCol(objMessage.GetOldCol());

	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	//let line type object perform any required actions before leaving this cell.
	iter->second->OnKillFocusCell(objMessage);

	objMessage.SetCol(intCol);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnCellTypeNotify(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	//mark this line as containing some user input. this means that, if the user wants to
	//leave this row, but they have not filled in all the required inputs they will have to
	//do so or they will have to delete the row before they can navigate in the grid.
	//when a row is not populated and the user leaves the row (provided it is the
	//last row in the grid), we remove the row for them.
	iter->second->SetPopulated(objMessage, TRUE);
	iter->second->OnCellTypeNotify(objMessage);

	//combo box on grid changed. notify parent that the grid has changed.
	CGBLForm::SendMessageToParent(p_objGrid, WM_DIRTY);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnGetMessage(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	//did the user change the line type?
	if (objMessage.GetCol() == DetailColumns::LineType)
		m_bolRefreshLine = TRUE;

	//combo box on grid changed. notify parent that the grid has changed.
	CGBLForm::SendMessageToParent(p_objGrid, WM_DIRTY);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnDeleteRow(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
	if (iter != m_objLineTypes.end())
	{
		if (iter->second->IsEmptyLine(objMessage))
		{
			objMessage.SetReturnStatus(FALSE);
			return;
		}
	}

	//if there are any child lines attached to this row, delete them
	DeleteChildLines(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnAfterDeleteRow(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	RaisedError(FALSE);	//setting focus on the grid so clear any previous errors so the user can navigate

	//if deleting this row has left the grid with less than 5 rows, then add empty rows;
	long lngRows = p_objGrid->GetNumberRows();
	if (lngRows < 5) p_objGrid->SetNumberRows(5);

	//if we just deleted the bottom row from the grid, move the cursor to the previous row (or row zero)
	const long lngSaveRow = objMessage.GetRow();
	lngRows = GetPopulatedRowCount(*p_objGrid) - 1;
	if (lngRows < 0)
	{
		p_objGrid->GotoCell(DetailColumns::LineType, 0);
		objMessage.SetRow(0);
	}

	CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.end();

	//if the deletion left the grid with no initialized lines, create a Direct line type
	if (lngRows < 0 || szLineType.IsEmpty())
	{
		//get the direct line type object and tell it to initialize the row
		iter = m_objLineTypes.find(CGBLResources::GetResourceString(LineTypeStringIDs::Direct));
		ASSERT(iter != m_objLineTypes.end());
		iter->second->InitializeLine(objMessage);
	}
	//else, manually force the line we are going to move to do it's own setup since the grid's OnSetFocusRow may not fire
	else
	{
		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow());
		LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());
		if (iter != m_objLineTypes.end()) iter->second->OnSetFocusRow(objMessage);
	}

	NotifyLineChange(objMessage);		//notify parent that we have changed lines so it can display the grid line status
	RecalculateTotal(objMessage);		//recalculate the total and notify the parent so it can display the total

	FormatUnusedGrid(objMessage);	//format the remaining part of the grid so that there is no text or special cell coloring

	objMessage.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnExit(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	//get the line type for this row and how many rows in the grid are populated.
	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));

	//try and find a line type object for this row. if we can't find one, then it is an empty row and focus can leave the grid
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	if (iter == m_objLineTypes.end()) return;

	//if this is an empty line and it is the last line in the grid, then focus can leave the grid
	if (iter->second->IsEmptyLine(objMessage) && objMessage.GetRow() == lngRows) return;

	objMessage.SetReturnStatus(FALSE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnAutoFillConfigure(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	//get the line type for this row
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	if (szLineType.IsEmpty()) return;

	//find the correct line type object
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	//tell the line type object to set up this cell's AutoFillEdit control
	iter->second->OnAutoFillConfigure(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnFetchSuccess(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	//autofill fetched back a row. need to flag that the invoice total will need to be recalculated
	SetRecalculateTotal(TRUE);

	const int intCol = objMessage.GetCol();
	const long lngRow = objMessage.GetRow();
	BOOL bolContinueFetch = FALSE;
	CString szFetchedValue(_T(""));

	//we need to get the value that was fetched back from lookup and place it in the grid
	//cell manually. the mechanisms that normally take care of this have not fired yet
	//and the remainder of this process (creating any allocation child lines) depends
	//on finding the allocation code in it's grid cell. that is why we are doing this manually.
	ASSERT(objMessage.GetAutoFillControl());
	objMessage.GetAutoFillControl()->GetWindowText(szFetchedValue);

	const CString szTemp(p_objGrid->QuickGetText(DetailColumns::DescOrStock, lngRow));

	switch (intCol)
	{
	case DetailColumns::DescOrStock:
		p_objGrid->QuickSetText(DetailColumns::DescOrStock, lngRow, szFetchedValue);
		bolContinueFetch = TRUE;
		break;
	case DetailColumns::SerialNumber:
		p_objGrid->QuickSetText(DetailColumns::SerialNumber, lngRow, szFetchedValue);
		bolContinueFetch = TRUE;
		break;
	};

	if (bolContinueFetch)
	{
		//find the line type object
		const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, lngRow));
		ASSERT(!szLineType.IsEmpty());

		LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		//let the line type object perform any needed actions on the row
		iter->second->SetRegenerateChildLines(TRUE);
		iter->second->OnFetchSuccess(objMessage);
		iter->second->SetPopulated(objMessage, TRUE);
		FormatUnusedGrid(objMessage);
	}
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnFetchFail(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();

	if (!p_objGrid->m_bEditMode) return;
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//autofill failed to fetch back a row
	const int intCol = objMessage.GetCol();
	const long lngRow = objMessage.GetRow();

	switch (intCol)
	{
	case DetailColumns::DescOrStock:
	case DetailColumns::SerialNumber:
		//find the line type object
		const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, lngRow));
		ASSERT(!szLineType.IsEmpty());

		LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		//let the line type object perform any needed actions on the row
		iter->second->OnFetchFail(objMessage);
		iter->second->SetPopulated(objMessage, TRUE);
		break;
	};
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnCanExit(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	//has OnCanMove found an error on the row we are trying to leave?
	if (HaveRaisedError())
	{
		//the error has been displayed so we just need to send the cursor back to the cell with the problem
		const int intCol = GetErrorColumn();
		const long lngRow = GetErrorRow();
		if (intCol > -1 && lngRow > -1) p_objGrid->GotoCell(intCol, lngRow);
	}
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnCtrlCharDown(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode) return;

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	if (iter == m_objLineTypes.end()) return;

	iter->second->SetPopulated(objMessage, TRUE);

	switch (objMessage.GetCol())
	{
	case DetailColumns::DescOrStock:
		iter->second->SetRegenerateChildLines(TRUE);
		break;

		//someone typed a character into one of these columns so we will need to recalculate the invoice total when we leave the cell
	case DetailColumns::CostPerUnit:
	case DetailColumns::Discount:
	case DetailColumns::Quantity:
		SetRecalculateTotal(TRUE);
		break;
	}

	iter->second->OnCtrlCharDown(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnShowColumn(CCMSMessageAPEnterBillsDisplayColumn& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	switch (objMessage.GetColumn())
	{
	case DetailColumns::Type1099:
		Display1099(*p_objGrid, objMessage.GetDisplayStatus());
		break;

	case DetailColumns::Discount:
		DisplayDiscountColumn(*p_objGrid, objMessage.GetDisplayStatus());
		break;

	case DetailColumns::AllowDiscount:
		DisplayAllowDiscountColumn(*p_objGrid, objMessage.GetDisplayStatus());
		break;
	};

	CUGCell cell;
	CString szLineType(_T(""));
	LineTypes::const_iterator iter = m_objLineTypes.end();
	const long lngSaveRow = objMessage.GetRow();
	const long lngRows = GetPopulatedRowCount(*p_objGrid);

	if (lngRows == 0)
	{
		switch (objMessage.GetColumn())
		{
		case DetailColumns::Discount:
			p_objGrid->QuickSetText(DetailColumns::Discount, 0, CGBLForm::ConvertDoubleToString(0.0));

		case DetailColumns::AllowDiscount:
			p_objGrid->GetCell(DetailColumns::AllowDiscount, 0, &cell);
			cell.SetBool(objMessage.GetDisplayStatus());
			p_objGrid->SetCell(DetailColumns::AllowDiscount, 0, &cell);
			p_objGrid->QuickSetText(DetailColumns::AllowDiscount, 0, objMessage.GetDisplayStatus() ? _T("1") : _T("0"));
			break;
		};
	}
	else if (objMessage.GetResetDiscount())
	{
		switch (objMessage.GetColumn())
		{
		case DetailColumns::Discount:
			for (long lngRow = 0; lngRow < lngRows; lngRow++)
			{
				szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
				iter = m_objLineTypes.find(szLineType);
				ASSERT(iter != m_objLineTypes.end());

				objMessage.SetRow(lngRow);
				iter->second->SetDiscount(objMessage, 0.0);
			}

		case DetailColumns::AllowDiscount:
			for (long lngRow = 0; lngRow < lngRows; lngRow++)
			{
				szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
				iter = m_objLineTypes.find(szLineType);
				ASSERT(iter != m_objLineTypes.end());

				objMessage.SetRow(lngRow);
				iter->second->SetAllowDiscount(objMessage, objMessage.GetDisplayStatus());
			}
			break;
		};
	}

	p_objGrid->RedrawAll();
	objMessage.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnValidateContents(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	BOOL bolStatus = TRUE;
	const long lngSaveRow = objMessage.GetRow();
	const long lngRows = GetPopulatedRowCount(*p_objGrid);	// This is for the detail grid only
	const double dblInvoiceAmt = CAPEnterBillsTotalSharer::TotalAmountDouble();
	const double dblMaxInvoiceAmt = 99999999999.99;
	BOOL bolHasPurchaseLines = FALSE;
	BOOL bolHasLandingLines = FALSE;

	CString szLineType(_T(""));
	LineTypes::const_iterator	iter = m_objLineTypes.end();

	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		//find the line type object that maps to this kind of line
		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		objMessage.SetRow(lngRow);

		iter->second->SetDirty(objMessage, TRUE);
		iter->second->SetDetailNumber(objMessage, lngRow + 1);
		if (!si->ModulesInstalled.MultiLocationInventory.IsUsable) iter->second->SetMLILocation(objMessage, si->CompanySettings.DefaultLocation);

		//trap whether or not the grid has purchase lines and landing lines. this is
		//important because, if it has landing lines, it must contain at least one purchase line.
		if (!bolHasPurchaseLines) bolHasPurchaseLines = (iter->second->LineType() != DetailLineTypes::Landing && iter->second->GetExtension(objMessage) > 0.0);
		if (!bolHasLandingLines) bolHasLandingLines = (iter->second->LineType() == DetailLineTypes::Landing);

		//UT-2869, PGP(08/18/2004)
		//Using a different function which will fill in the
		//error column in objMessage and return a true/false for error.
		bolStatus = IsValidLineForSave(objMessage);

		if (!bolStatus)
		{
			objMessage.SetReturnStatus(bolStatus);

			if (!objMessage.ErrorMsg.IsEmpty())
				CGBLForm::CMSMessageBox(p_objGrid, 0, 0, MB_OK | MB_ICONERROR, objMessage.ErrorMsg, objMessage.ErrorCaption);
			else
			{
				const CString szLine(CGBLForm::ToString(lngRow + 1));
				CGBLForm::CMSMessageBox(p_objGrid, IDS_MSG_INCOMPLETE_DETAIL, IDS_INCOMPLETE_DETAIL, MB_OK | MB_ICONERROR, szLine);
			}
			RaisedError(TRUE);
			SetErrorColumn(objMessage.GetCol());
			SetErrorRow(objMessage.GetRow());

			CCMSMessageAPEnterBillsGotoCell objMsg(ID_CMSMSG_AP_ENTERBILLS_SENDTO_CELL, objMessage.GetRow(), objMessage.GetCol());
			m_objPublisher.Notify(objMsg);

			p_objGrid->PostMessage(WM_SETFOCUS);
			return;
		}
	}

	//Get header data to check if this is an immediate / payment type.
	CCMSMessageAPEnterBillsRequestHeader objHeader;
	Publish(objHeader);

	if (bolHasLandingLines)
	{
		if (!bolHasPurchaseLines)
		{
			CGBLForm::CMSMessageBox(p_objGrid, IDS_AP_LANDING_ERROR_MSG, IDS_LANDING_DETAIL_INVALID, MB_OK | MB_ICONERROR);
			bolStatus = FALSE;
		}
	}
	// begbert 10-16-2009 1-31116 : checking the line count is a superior way to test for this than checking against 0.0 Invoice amount.
	// begbert 10-31-2017 PBI 36450 : If we have either detail or JC Lines we're good.
	// begbert 07-25-2018 Bug 43683 : If we're in posting adjustment mode we're also cool with having no lines.
	else if (CAPLineTypeFactory::GetMode() != CAPLineTypeFactory::AdjustPosted && lngRows == 0 && CAPEnterBillsTotalSharer::NumJobCostLines() == 0)
	{
		CGBLForm::CMSMessageBox(p_objGrid, IDS_MSG_INCOMPLETE_DETAIL, IDS_INCOMPLETE_DETAIL, MB_OK | MB_ICONERROR, _T("1"));
		bolStatus = FALSE;
	}
	else if (dblInvoiceAmt <= 0.0 && objHeader.GetImmediate() == TRUE)
	{
		//UT-2869, PGP(08/18/2004) Checking for Immediate
		// begbert 10-16-2009 1-31116 : This used to also check for if there were no lines; replaced that with a more correct test just above.
		CGBLForm::CMSMessageBox(p_objGrid, IDS_AP_MSG_TOTALMORETHAN0, IDS_INVALID_AMOUNT_HEADER, MB_OK | MB_ICONERROR);
		bolStatus = FALSE;
	}
	else if (dblInvoiceAmt > dblMaxInvoiceAmt || dblInvoiceAmt < -dblMaxInvoiceAmt)
	{
		// begbert 10-16-2009 1-31116 : added to the conditional to apply this limit to negative amounts as well.
		CGBLForm::CMSMessageBox(p_objGrid, IDS_AP_EXCEEDED_MAX_INVOICE_AMT, IDS_INVALID_QUANTITY, MB_OK | MB_ICONERROR);
		bolStatus = FALSE;
	}

	objMessage.SetRow(lngSaveRow);
	objMessage.SetReturnStatus(bolStatus);
	if (bolStatus == FALSE)
	{
		RaisedError(TRUE);
		SetErrorColumn(objMessage.GetCol());
		SetErrorRow(objMessage.GetRow());
		p_objGrid->PostMessage(WM_SETFOCUS);
	}
}

// begbert 02-23-2009 1-32086 : This class is used in the CAPEnterBillsLineManager::OnVendorChange function below.
class CStockKey
{
public:
	CString m_szStock;
	CString m_szMLILocation;
	CString m_szLocation;

	bool operator < (const CStockKey& rhs) const
	{
		return	m_szStock != rhs.m_szStock ? m_szStock < rhs.m_szStock :
			m_szMLILocation != rhs.m_szMLILocation ? m_szMLILocation < rhs.m_szMLILocation :
			m_szLocation < rhs.m_szLocation;
	}
};

//------------------------------------------------------------------------------
// begbert 11-05-2009 1-30187 : This function updates each line's last cost with the current vendor
void CAPEnterBillsLineManager::OnVendorChange(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	std::map<CStockKey, double> mapLastCosts;
	std::map<CStockKey, double>::const_iterator costiter;

	OnGridPopulated(objMessage, true);	// begbert 10-31-2017 PBI 36450 : On vendor change don't mark additional lines as populated.

	//	PBI 32068	02/22/2016	mvt - Set 1099 Type column to the default value for the newly selected vendor
	CCMSMessageAPEnterBillsRequestHeader	objMsg1099Type;
	m_objPublisher.Notify(objMsg1099Type);
	CString szFirst1099Type = objMsg1099Type.Get1099Type();
	CString szDefaultExpenseAcct = objMsg1099Type.GetDefaultExpenseAcct();
	CString szDefaultCostCenter = objMsg1099Type.GetDefaultCostCenter();
	const long lngInitialRowCount = GetInitialRowCount(*p_objGrid);
	CUGCell cell;

	for (int i = 0; i < lngInitialRowCount; ++i)
	{
		p_objGrid->GetCell(DetailColumns::Type1099, i, &cell);
		cell.SetText(szFirst1099Type);
		p_objGrid->SetCell(DetailColumns::Type1099, i, &cell);
	}

	// When the vendor is changed, call the validation function on each row
	//   so it can update any alternate vendor last costs that there may be.
	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		objMessage.SetRow(lngRow);

		// begbert 02-23-2009 1-32086 : Replaced the call to IsValidLineForSave, which no longer
		//   updated the last costs anyway, with a much faster algorithm which only collects the
		//   cost for each different stock item once.

		//find the line type object that maps to this line
		const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, lngRow));
		LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
		if (iter == m_objLineTypes.end()) continue;

		if (iter->first == _T("Inventory"))
		{
			CAPInventoryLine* pLine = (CAPInventoryLine*)iter->second.get();

			CStockKey key;
			key.m_szStock = pLine->GetStock(objMessage);
			key.m_szLocation = pLine->GetLocation(objMessage);
			key.m_szMLILocation = si->ModulesInstalled.MultiLocationInventory.IsUsable ? pLine->GetMLILocation(objMessage) : key.m_szLocation;

			bool bWasVariant = false;

			costiter = mapLastCosts.find(key);
			if (costiter == mapLastCosts.end())
			{
				pLine->IsValidStockItem(objMessage, true, bWasVariant);
				mapLastCosts[key] = pLine->GetCostPerUnit(objMessage);
			}
			else
				pLine->SetCostPerUnit(objMessage, mapLastCosts[key]);

		}

		// begbert 05-5-2017 Bug 41292 : Update the expense account to the new default suggested by the customer, except on inventory and child lines.
		if (!iter->second->IsChildLine(objMessage) && iter->second->LineType() != DetailLineTypes::Inventory)
		{
			iter->second.get()->SetExpenseAccount(objMessage, szDefaultExpenseAcct, true);
			iter->second.get()->SetCostCenter(objMessage, szDefaultCostCenter);
		}

		//		IsValidLineForSave(objMessage);
	}

	RecalculateTotal(objMessage);		//calculate and display the invoice total
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnGridPopulated(CCMSGridMessage& objMessage, bool bDontDoUnpopulated /*=false*/)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	TRACE(_T("CAPEnterBillsLineManager::OnGridPopulated - BEFORE - LINE TYPE ROW 0 IS %s\n"), p_objGrid->QuickGetText(DetailColumns::LineType, 0));

	//turn painting off while we format all the rows and columns
	p_objGrid->SetPaintMode(FALSE);

	//don't allow the grids embedded controls to dump on the grid's contents
	p_objGrid->BlockGridCtrlHelperGetSetData(TRUE);

	m_dblRememberedJCTotal = m_dblRememberedJCDiscount = 0.0;
	// begbert 07-25-2018 Bug 43683 : If we're in Adjust Posted mode make sure no Job Cost lines try to slip into the grid
	if (CAPLineTypeFactory::GetMode() == CAPLineTypeFactory::AdjustPosted)
		for (int i = GetInitialRowCount(*p_objGrid); i--;)
			if (m_objLineTypes.find(p_objGrid->QuickGetText(DetailColumns::LineType, i)) == m_objLineTypes.end())
			{
				m_dblRememberedJCTotal += (CCMSDouble)CGBLForm::ValueToCurrency(ToDouble(p_objGrid->QuickGetText(DetailColumns::Quantity, i)) * ToDouble(p_objGrid->QuickGetText(DetailColumns::CostPerUnit, i)), 2);
				m_dblRememberedJCDiscount += ToDouble(p_objGrid->QuickGetText(DetailColumns::Discount, i));
				p_objGrid->DeleteRow(i);
			}

	const long lngOrigRow = objMessage.GetRow();
	const long lngRows = GetInitialRowCount(*p_objGrid);
	const CString szLineTypeRow0(p_objGrid->QuickGetText(DetailColumns::LineType, 0));
	const CString szLineTypeLastRow = lngRows > 0 ? p_objGrid->QuickGetText(DetailColumns::LineType, lngRows - 1) : RESSTRING(LineTypeStringIDs::Direct);
	CString szLineType(_T(""));
	LineTypes::const_iterator	iter = m_objLineTypes.end();
	CUGCell cell;

	InitLineFooter(objMessage);
	//we need to see if there are any allocation lines with children and map the children back to the parent.
	//this is so that, if the parent line is deleted we can also delete the children from the grid.
	for (long lngOuterRow = 0; lngOuterRow < lngRows;)
	{
		// begbert 10-31-2017 PBI 36450 : When the vendor is changing we want to respect when lines are marked as not Populated.
		if (bDontDoUnpopulated && CString(p_objGrid->QuickGetText(DetailColumns::Populated, lngOuterRow)).IsEmpty()) break;

		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngOuterRow);
		if (szLineType.IsEmpty()) continue;

		//1-24578 AES Need to change inv item to direct if IN is not Integrated
		if (si->ModuleSettings.APSettings.INIntegration < 1 && szLineType == CGBLResources::GetResourceString(LineTypeStringIDs::Inventory))
		{
			p_objGrid->QuickSetText(DetailColumns::LineType, lngOuterRow, CGBLResources::GetResourceString(LineTypeStringIDs::Direct));
		}
		p_objGrid->GetCell(DetailColumns::AllowDiscount, lngOuterRow, &cell);
		cell.SetBool(ToBool(p_objGrid->QuickGetText(DetailColumns::AllowDiscount, lngOuterRow)));
		p_objGrid->SetCell(DetailColumns::AllowDiscount, lngOuterRow, &cell);

		// Bug 313 (1-36735) BK 2/5/13 recalled invoice, added hidden column to hold expense account so won't get cleared if the same stock is re-entered
		CString szAccount = p_objGrid->QuickGetText(DetailColumns::GLExpenseAccount, lngOuterRow);
		p_objGrid->QuickSetText(DetailColumns::HoldExpenseAccount, lngOuterRow, szAccount);

		//find the line type object that maps to this kind of line
		iter = m_objLineTypes.find(szLineType);
		if (iter == m_objLineTypes.end())
		{
			lngOuterRow++;
			continue;
		}

		objMessage.SetRow(lngOuterRow);
		iter->second->SetPopulated(objMessage, TRUE);		//mark row as containing data and requiring validation
		iter->second->InitializeDescription(objMessage);		//move description information from the appropriate cell to the DescStock cell via a virtual function

		//is the line type object an allocation type?
		if (iter->second->LineType() == DetailLineTypes::Allocation || iter->second->LineType() == DetailLineTypes::AllocationAdjustment)
		{
			iter->second->SetExtension(objMessage, 0.0);

			//assign a unique id to this line
			iter->second->SetUniqueID(objMessage, m_objIDGenerator += 1);

			//now find any children for this line
			long lngInnerRow = lngOuterRow + 1;
			for (; lngInnerRow < lngRows; lngInnerRow++)
			{
				//get the line type object for this line
				szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngInnerRow);
				if (szLineType.IsEmpty()) continue;

				iter = m_objLineTypes.find(szLineType);
				ASSERT(iter != m_objLineTypes.end());

				objMessage.SetRow(lngInnerRow);
				iter->second->SetPopulated(objMessage, TRUE);
				iter->second->InitializeDescription(objMessage);
				iter->second->SetExtension(objMessage, iter->second->GetCostPerUnit(objMessage) * iter->second->GetQuantity(objMessage));

				//is the line type object a direct type and does the line have it's allocation child flag set?
				if (iter->second->LineType() != DetailLineTypes::Direct || !iter->second->GetAllocationChildFlag(objMessage)) break;
				iter->second->SetUniqueID(objMessage, m_objIDGenerator);
			}

			lngOuterRow = lngInnerRow;
		}
		else
		{
			iter->second->SetExtension(objMessage, iter->second->GetCostPerUnit(objMessage) * iter->second->GetQuantity(objMessage));
			lngOuterRow++;
		}
	}

	//xml has populated the grid. now draw each cell with the correct display characteristics for the type of line each is
	objMessage.SetRow(lngOrigRow);
	FormatGrid(objMessage);

	//if the number of rows loaded is less than 5, add rows to bring it up to five
	if (lngRows < 5) p_objGrid->SetNumberRows(5);
	FormatUnusedGrid(objMessage);

	// begbert 12-06-2017 PBI 36450 : This now will create the a blank line (of the correct type) whenever it's necessary, regardless of whether the grid is blank or not.
	// begbert 07-25-2018 Bug 43683 : If we're in Adjust Posted mode then we don't want to be creating new lines ever.
	int newrowcount = GetInitialRowCount(*p_objGrid);
	if (CAPLineTypeFactory::GetMode() != CAPLineTypeFactory::AdjustPosted &&
		(newrowcount == 0 || newrowcount < lngRows))
	{
		iter = m_objLineTypes.find(szLineTypeLastRow);
		ASSERT(iter != m_objLineTypes.end());
		objMessage.SetRow(newrowcount);
		iter->second->InitializeLine(objMessage);
		objMessage.SetRow(lngOrigRow);
	}

	//scroll the movable part of the grid all the way to the left
	SendScrollMessage(objMessage);

	RecalculateTotal(objMessage);		//calculate and display the invoice total

	//enable the grid's embedded controls to dump on the grid's contents
	p_objGrid->BlockGridCtrlHelperGetSetData(FALSE);
	const int intSel = p_objGrid->m_pCombobox->FindString(-1, szLineTypeRow0);
	if (intSel > CB_ERR) p_objGrid->m_pCombobox->SetCurSel(intSel);

	//turn painting back on
	p_objGrid->SetPaintMode(TRUE);
	p_objGrid->RedrawAll();

	TRACE(_T("CAPEnterBillsLineManager::OnGridPopulated - AFTER - LINE TYPE ROW 0 IS %s\n"), p_objGrid->QuickGetText(DetailColumns::LineType, 0));
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnResetGrid(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//disable validation because the SendMessage here can cause the date picker to lose
	//focus which causes it to try and validate and i already know the data in it is invalid
	p_objGrid->m_pDatePickerCtrl->DisableValidation(true);

	//turn off painting while the grid resets itself
	p_objGrid->SetPaintMode(FALSE);
	m_bFromOnResetGrid = true;	// 10/24/2019 CJB - PBI 51252 - When resetting the grid, do not validate grid lines, just clear the grid
	p_objGrid->GotoCell(DetailColumns::LineType, 0);
	m_bFromOnResetGrid = false;
	FormatGrid(*p_objGrid);

	// begbert 07-25-2018 Bug 43683 : If we're in Adjust Posted mode then we don't want to be creating new lines.
	if (CAPLineTypeFactory::GetMode() != CAPLineTypeFactory::AdjustPosted)
	{
		//initialize the first line to be a direct line using the direct line type object
		const long lngSaveRow = objMessage.GetRow();
		const CString szLineType(CGBLResources::GetResourceString(LineTypeStringIDs::Direct));
		p_objGrid->QuickSetText(DetailColumns::LineType, 0, szLineType);
		objMessage.SetRow(0);
		InitializeLine(objMessage);
		objMessage.SetRow(lngSaveRow);
	}

	//hide the allow discount checkbox column
	DisplayAllowDiscountColumn(*p_objGrid, FALSE);
	SendScrollMessage(p_objGrid);
	RecalculateTotal(objMessage);		//calculate and display the invoice total
	InitLineFooter(objMessage);
	//turn painting back on
	p_objGrid->SetPaintMode(TRUE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnResetLine(CCMSGridMessage& objMessage)
{
	//this line has had it's type changed. if it had any child lines, remove them
	DeleteChildLines(objMessage);

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//find out what type the line changed to
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	//tell the line type object to initialize this line as it's type
	if (iter != m_objLineTypes.end())
		iter->second->InitializeLine(objMessage);

	//if we couldn't find a line type object, initialize the line as a direct type
	else
	{
		iter = m_objLineTypes.find(CGBLResources::GetResourceString(LineTypeStringIDs::Direct));
		ASSERT(iter != m_objLineTypes.end());
		iter->second->InitializeLine(objMessage);
	}

	iter->second->FormatLine(objMessage);
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::IsDeletableLine(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//find the line type object that maps to this line
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	//if we didn't find one then, yeah, this line can be deleted
	if (iter == m_objLineTypes.end())
		return TRUE;
	//else ask the line type object if it is okay to delete this line
	else if (iter->second->IsDeletable(objMessage))
		return TRUE;

	return FALSE;
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::IsEmptyLine(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//find the line type object that maps to this line
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	//if we didn't find one then, yeah, this line is definitely empty
	if (iter == m_objLineTypes.end())
		return TRUE;
	//else ask the line type object if this line is empty
	else if (iter->second->IsEmptyLine(objMessage))
		return TRUE;

	return FALSE;
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::IsValidLine(CCMSGridMessage& objMessage) const
{
	if (objMessage.GetRow() < 0) return TRUE;

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//find the line type object that maps to this line
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	//if we didn't find one then, yeah, this line is definitely NOT valid
	if (iter == m_objLineTypes.end()) return FALSE;

	CString szErrorCaption(_T(""));
	CString szErrorMessage(_T(""));

	//ask the line type object if this line is valid
	const int intColumn = iter->second->IsValidLine(objMessage, szErrorCaption, szErrorMessage);
	if (intColumn < 0) return TRUE;

	//this line is not valid. display the appropriate error message and set focus back to the grid
	CGBLForm::CMSMessageBox(p_objGrid, 0, 0, MB_OK | MB_ICONERROR, szErrorMessage, szErrorCaption);

	return FALSE;
}

//Returns true / false based on line validity.
//no message boxes
//populate col value with error col, UT-2869, PGP(08/18/2004)
bool CAPEnterBillsLineManager::IsValidLineForSave(CCMSGridMessage& objMessage) const
{
	if (objMessage.GetRow() < 0) return true;

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//find the line type object that maps to this line
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	//if we didn't find one then, yeah, this line is definitely NOT valid
	if (iter == m_objLineTypes.end()) return false;

	CString szErrorCaption(_T(""));
	CString szErrorMessage(_T(""));

	//ask the line type object if this line is valid
	// begbert 02-23-2009 1-32086 : but, since we're saving, have the inventory line type refrain
	//   from doing all its slow server calls, which are redundant to the server-side save code anyway.
	int intColumn;
	if (iter->first == _T("Inventory"))
		intColumn = ((CAPInventoryLine*)iter->second.get())->IsValidLine(objMessage, szErrorCaption, szErrorMessage, false);
	else
		intColumn = iter->second->IsValidLine(objMessage, szErrorCaption, szErrorMessage);
	if (intColumn < 0)
		return true;
	else
	{
		objMessage.SetCol(intColumn);
		objMessage.ErrorMsg = szErrorMessage;
		objMessage.ErrorCaption = szErrorCaption;
	}

	return false;
}
//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::FormatGrid(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//get the paint mode so we can restore it later and then turn painting off
	const BOOL bolPaintMode = p_objGrid->GetPaintMode();
	p_objGrid->SetPaintMode(FALSE);

	//ask for the header data (immediate, discount percentage, default accounts) so we can set up the grid's display properties
	//this message will get routed all the way back to CMFV_APEnterBills::Notify who will fill the data request.
	CCMSMessageAPEnterBillsRequestHeader objHeader;
	Publish(objHeader);

	//is this a 1099 valid type? display the 1099 grid column
	if (objHeader.Get1099())
		Display1099(*p_objGrid, TRUE);
	else
		Display1099(*p_objGrid, FALSE);

	//display the correct column based on the discount type
	switch (objHeader.GetDiscountType())
	{
	case enuDollars:
		if (objHeader.GetDiscountAmt() == 0.0)
			DisplayDiscountColumn(*p_objGrid, TRUE);
		break;

	case enuPercent:
		DisplayAllowDiscountColumn(*p_objGrid, TRUE);
		break;
	}

	CString szLineType(_T(""));
	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	const long lngSaveRow = objMessage.GetRow();

	//set up each line's display properties based on what kind of line it is.
	//formatting from the bottom up so that the last line object invoked will
	//be for line zero. see, as each line object is invoked, it formats the
	//DescOrStock column to reflect the item type for that line. by running
	//the object for line zero last we get the header row updated correctly
	//without any additional overhead of invoking a line number zero line type
	//object twice.
	for (long lngRow = lngRows - 1; lngRow > -1; lngRow--)
	{
		//get the line type object that maps to this line type
		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		ASSERT(!szLineType.IsEmpty());

		LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
		if (iter != m_objLineTypes.end())
		{
			objMessage.SetRow(lngRow);

			//let the object format the line
			iter->second->FormatLine(objMessage);
		}
	}

	//add one extra line so that, if the user switches to edit mode, a line will be available for adding data.
	p_objGrid->SetNumberRows(lngRows + 1);

	//restore the paint mode on the grid
	p_objGrid->SetPaintMode(bolPaintMode);
	p_objGrid->RedrawAll();

	objMessage.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::Display1099(CCMSGrid& objGrid, BOOL bolDisplay) const
{
	// begbert 03-29-2010 1-34191 : check the flag before hiding the field.
	objGrid.ShowColumn(DetailColumns::Type1099, m_bAlwaysShow1099 || bolDisplay ? SW_NORMAL : SW_HIDE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::DisplayDiscountColumn(CCMSGrid& objGrid, BOOL bolDisplay) const
{
	// begbert 06-07-2006 1-24468 : having logic in here's not a bad idea, but the logic in here was
	//   incorrect, and already handled everywhere else, since no one expected this function to do it.
	objGrid.ShowColumn(DetailColumns::Discount, bolDisplay ? SW_NORMAL : SW_HIDE);
	//	objGrid.ShowColumn(DetailColumns::AllowDiscount, !bolDisplay ? SW_NORMAL : SW_HIDE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::DisplayAllowDiscountColumn(CCMSGrid& objGrid, BOOL bolDisplay) const
{
	// begbert 06-07-2006 1-24468 : having logic in here's not a bad idea, but the logic in here was
	//   incorrect, and already handled everywhere else, since no one expected this function to do it.
	objGrid.ShowColumn(DetailColumns::AllowDiscount, bolDisplay ? SW_NORMAL : SW_HIDE);
	//	CCMSMessageAPEnterBillsRequestHeader objMessage;
	//	Publish(objMessage);

	//	objGrid.ShowColumn(DetailColumns::AllowDiscount, bolDisplay && objMessage.GetDiscountPct() != 0.0 ? SW_NORMAL : SW_HIDE);
	//	objGrid.ShowColumn(DetailColumns::Discount, !bolDisplay ? SW_NORMAL : SW_HIDE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::FormatGrid(CCMSGrid& objGrid) const
{
	long lngRows = objGrid.GetNumberRows();
	for (long lngRow = lngRows - 1; lngRow > 5; lngRow--)
		objGrid.DeleteRow(lngRow);

	lngRows = objGrid.GetNumberRows();
	for (long lngRow = 0; lngRow < 6; lngRow++)
	{
		if (lngRow > lngRows) objGrid.InsertRow(lngRow);
		if (lngRow == 0) objGrid.InitColumn_RowProperties(lngRow);

		for (int intCol = DetailColumns::Start + 1; intCol < DetailColumns::End; intCol++)
		{
			objGrid.QuickSetText(intCol, lngRow, _T(""));
			objGrid.QuickSetBackColor(intCol, lngRow, si->Drawing.Colors.White);
			if (lngRow > 0 && intCol == DetailColumns::AllowDiscount) objGrid.QuickSetCellType(DetailColumns::AllowDiscount, lngRow, UGCT_NORMAL);
		}
	}
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::ToBool(const CString& szValue)
{
	CString value(szValue);
	if ((value.Trim().CompareNoCase(_T("TRUE")) == 0) || (value.Trim().CompareNoCase(_T("T")) == 0) || (value.Trim() == _T("1")))
		return TRUE;
	else
		return FALSE;
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::InitializeLine(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//get the line type object that maps to this line type
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	if (iter == m_objLineTypes.end()) return;

	//let the object initialize the line
	iter->second->InitializeLine(objMessage);

	//set the flag that we need to recalculate the invoice total since qty's and amt's have probably changed
	SetRecalculateTotal(TRUE);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::ResetLine(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//get the line type object that maps to this line type
	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	if (iter == m_objLineTypes.end()) return;

	//let the object reset the line
	iter->second->Reset(objMessage);

	//set the flag that we need to recalculate the invoice total since qty's and amt's have probably changed
	SetRecalculateTotal(TRUE);
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::IsParentLine(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	if (iter == m_objLineTypes.end()) return FALSE;

	//is this an allocation line type? right now they are the only lines which act as parents
	return iter->second->IsParentLine(objMessage);
}

//------------------------------------------------------------------------------
BOOL CAPEnterBillsLineManager::IsChildLine(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	if (iter == m_objLineTypes.end()) return FALSE;

	//is this a direct line type with the allocation child flag set? right
	//now they are the only lines which act children to allocation lines
	return iter->second->IsChildLine(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::DeleteChildLines(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//this action will affect the invoice total. set the flag to indicate that we are
	//going to have to recalculate it when we get focus on the next row
	SetRecalculateTotal(TRUE);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	if (iter == m_objLineTypes.end()) return;

	//find and delete all child lines which have the same unique id as this parent line
	iter->second->DeleteChildLines(objMessage);
	RecalculateTotal(objMessage);
}
//------------------------------------------------------------------------------
// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
void CAPEnterBillsLineManager::NotifyLineChange(CCMSGridMessage& objMessage) const
{
	//send a notification to the parent form that indicates the grid's status. the parent form will display this message
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CString szText;
	szText.Format(_T("/ %s %d /"), CGBLResources::GetResourceString(IDS_LINE), objMessage.GetNewRow() + 1);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetNewRow()));
	BOOL bolStatus = !szLineType.IsEmpty();

	if (bolStatus)
	{
		LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
		bolStatus = (iter != m_objLineTypes.end());

		if (bolStatus)
		{
			const long lngRow = objMessage.GetRow();
			objMessage.SetRow(objMessage.GetNewRow());
			const CString szNewMessage(iter->second->MakeStatusMessage(objMessage));
			if (!szNewMessage.IsEmpty()) szText = szNewMessage;
			objMessage.SetRow(lngRow);
		}
	}

	CAPEnterBillsTotalSharer::SetDetailLine(szText);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::NotifyTotalChange(CCMSGridMessage& objMessage, double dblInvoiceTotal, double dblDiscountTotal) const
{
	// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
	CAPEnterBillsTotalSharer::SetDetailTotals(dblInvoiceTotal, dblDiscountTotal);
}

//------------------------------------------------------------------------------
const CAPLineTypePtr& CAPEnterBillsLineManager::GetLineType(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);

	ASSERT(iter != m_objLineTypes.end());

	return iter->second;
}

//------------------------------------------------------------------------------
long CAPEnterBillsLineManager::GetPopulatedRowCount(CCMSGrid& objGrid) const
{
	CString	 szText(_T(""));
	long		lngRow = objGrid.GetNumberRows() - 1;

	//how many lines have data in them which the user entered versus empty lines
	for (; lngRow > -1; lngRow--)
	{
		szText = objGrid.QuickGetText(DetailColumns::Populated, lngRow);
		if (!szText.IsEmpty()) break;
	}

	return ++lngRow;
}

//------------------------------------------------------------------------------
long CAPEnterBillsLineManager::GetInitialRowCount(CCMSGrid& objGrid) const
{
	CString	 szText(_T(""));
	long		lngRow = objGrid.GetNumberRows() - 1;

	//how many lines did xml populate when restoring data from the database
	for (; lngRow > -1; lngRow--)
	{
		szText = objGrid.QuickGetText(DetailColumns::LineType, lngRow);
		if (!szText.IsEmpty()) break;
	}

	return ++lngRow;
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::RecalculateTotal(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CCMSDouble dblInvoiceTotal = 0.0;
	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	const long lngSaveRow = objMsg.GetRow();
	CString szLineType(_T(""));
	LineTypes::const_iterator	iter = m_objLineTypes.end();
	CCMSDouble dblExtendedCost = 0.0;
	CCMSDouble dblDiscountAmt = 0.0;

	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		objMsg.SetRow(lngRow);
		CalculateExtendedCost(objMsg);	//calculate the extended cost for this row

		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		iter = m_objLineTypes.find(szLineType);
		if (iter == m_objLineTypes.end()) continue;

		//we don't count allocation type as their cost is in the child lines which we will count.
		if (iter->second->LineType() == DetailLineTypes::Allocation) continue;

		objMsg.SetRow(lngRow);
		dblExtendedCost = iter->second->GetExtension(objMsg);
		dblInvoiceTotal += dblExtendedCost;

		dblDiscountAmt += iter->second->GetDiscount(objMsg);
	}

	dblInvoiceTotal += m_dblRememberedJCTotal;
	dblDiscountAmt += m_dblRememberedJCDiscount;

	NotifyTotalChange(objMsg, dblInvoiceTotal, dblDiscountAmt);
	SetRecalculateTotal(FALSE);

	objMsg.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::CalculateExtendedCost(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (!p_objGrid->m_bEditMode)
		return;
	else if (objMsg.GetRow() < 0)
	{
		const double dblExtendedCost = 0.0;
		p_objGrid->QuickSetText(DetailColumns::Extension, 0, CGBLForm::ValueToCurrency(dblExtendedCost, 4));
		return;
	}

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMsg.GetRow()));
	if (szLineType.IsEmpty()) return;

	LineTypes::const_iterator	iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	//we don't count allocation type as their cost is in the child lines which we will count.
	if (iter->second->LineType() != DetailLineTypes::Allocation)
	{
		const double dblUnitCost = iter->second->GetCostPerUnit(objMsg);
		const double dblQuantity = iter->second->GetQuantity(objMsg);

		iter->second->SetExtension(objMsg, dblQuantity * dblUnitCost);
	}
}

//------------------------------------------------------------------------------
double CAPEnterBillsLineManager::ToDouble(const CString& szValue)
{
	CString value(szValue);
	CGBLText::StripCurrencySymbols(value, g_pGBLSystemInformationAPForms);
	return  _tstof(value);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::FormatUnusedGrid(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//format all the unpopulated rows in the grid so they have a white cell background and no special controls displayed (ie. checkboxes)
	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	for (long lngRow = lngRows; lngRow < p_objGrid->GetNumberRows(); lngRow++)
	{
		for (int intCol = DetailColumns::Start + 1; intCol < DetailColumns::End; intCol++)
		{
			p_objGrid->QuickSetText(intCol, lngRow, _T(""));
			p_objGrid->QuickSetBackColor(intCol, lngRow, si->Drawing.Colors.White);

			if (lngRow > 0 && intCol == DetailColumns::AllowDiscount) p_objGrid->QuickSetCellType(DetailColumns::AllowDiscount, lngRow, UGCT_NORMAL);
		}
	}

	p_objGrid->m_pCombobox->SetWindowText(_T(""));
}

//------------------------------------------------------------------------------
double CAPEnterBillsLineManager::RoundUp(double dblAmount)
{
	double dblTemp = (dblAmount * 100);	// + .5;
	CString szTemp(_T(""));
	szTemp.Format(_T("%.2f"), dblTemp / 100);
	return ToDouble(szTemp);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::RaisedError(BOOL bolError, const CString& szErrorCaption, const CString& szErrorMsg)
{
	m_bolLineError = bolError;
	m_szErrorCaption = szErrorCaption;
	m_szErrorMsg = szErrorMsg;

	if (!m_bolLineError)
	{
		m_intErrorColumn = -1;
		m_lngErrorRow = -1;
	}
};

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::RaisedError(BOOL bolError)
{
	m_bolLineError = bolError;
	m_szErrorCaption.Empty();
	m_szErrorMsg.Empty();

	if (!m_bolLineError)
	{
		m_intErrorColumn = -1;
		m_lngErrorRow = -1;
	}
};

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnChangeColumns(CCMSMessageAPEnterBillsPushHeader& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bol1099ReadOnly = !objMessage.Get1099();
	const CString sz1099Type(objMessage.Get1099Type());
	const CString szExpenseAccount(objMessage.GetDefaultExpenseAcct());
	const CString szCostCenter(objMessage.GetDefaultCostCenter());
	const long lngSaveRow = objMessage.GetRow();
	const long lngRows = GetPopulatedRowCount(*p_objGrid);

	CString szLineType(_T(""));
	LineTypes::const_iterator	iter = m_objLineTypes.end();
	long lngRow = 0;

	objMessage.SetRow(lngRow);

	if (bol1099ReadOnly)
		p_objGrid->QuickSetBackColor(DetailColumns::Type1099, lngRow, si->Drawing.Colors.Gray);
	else
		p_objGrid->QuickSetBackColor(DetailColumns::Type1099, lngRow, si->Drawing.Colors.White);

	szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
	iter = m_objLineTypes.find(szLineType);
	if (iter == m_objLineTypes.end()) return;

	// begbert 08-29-2013 Bug 4932 : Don't overwrite the 1099 code unless it's blank.
	//   (SetExpenseAccount has a default parameter set to give a similar effect here.)
	if (iter->second->GetType1099(objMessage) == EMPTY_STRING)
		iter->second->SetType1099(objMessage, sz1099Type);
	iter->second->SetExpenseAccount(objMessage, szExpenseAccount);


	for (lngRow = 1; lngRow < lngRows; lngRow++)
	{
		if (bol1099ReadOnly)
			p_objGrid->QuickSetBackColor(DetailColumns::Type1099, lngRow, si->Drawing.Colors.Gray);
		else
			p_objGrid->QuickSetBackColor(DetailColumns::Type1099, lngRow, si->Drawing.Colors.White);
	}

	objMessage.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnHasPrepaids(CCMSMessageAPEnterBillsPrepaidQuery& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//are there any prepaid lines in the grid? futures and prepaids count.
	objMessage.SetHasPrepaids(FALSE);

	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	CString szLineType(_T(""));
	LineTypes::const_iterator iter = m_objLineTypes.end();

	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		switch (iter->second->LineType())
		{
		case DetailLineTypes::Future:
		case DetailLineTypes::PrePaid:
			objMessage.SetHasPrepaids(TRUE);
			break;
		};

		if (objMessage.HasPrepaids()) break;
	}
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnRollupCosts(CCMSMessageAPEnterBillsUpdateDetail& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//summarize all the costs so they can be written to the header table.

	const CString szVendor(objMessage.GetVendor());
	const CString szInvoice(objMessage.GetInvoice());
	const CString szTransaction(objMessage.GetTransaction());
	const CString szBatchCode(objMessage.GetBatchCode());
	const long lngBatchType = objMessage.GetBatchType();
	const BOOL bolHeaderAllowDiscount = (objMessage.GetDiscountType() == 0 && objMessage.GetDiscountAmt() > 0.0);

	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	const long lngSaveRow = objMessage.GetRow();
	CString szLineType(_T(""));
	LineTypes::const_iterator iter = m_objLineTypes.end();

	long lngTotalLines = 0;
	long lngPurchaseLines = 0;
	long lngReturnLines = 0;
	long lngLandingLines = 0;
	long lngLandingDistLines = 0;

	double dblPurchaseAmt = 0.0;
	double dblReturnAmt = 0.0;
	double dblLandingAmt = 0.0;
	double dblSubTotal = 0.0;

	//set the values for the key fields on each of the detail lines and also summarize the lines.
	//this method is the last one fired before the data is sent to the database. That's why we
	//are setting the key values here that will be written to the detail table.
	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		objMessage.SetRow(lngRow);

		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		iter->second->SetVendor(objMessage, szVendor);
		iter->second->SetInvoiceNumber(objMessage, szInvoice);
		iter->second->SetTransactionNumber(objMessage, szTransaction);
		iter->second->SetBatchCode(objMessage, szBatchCode);
		iter->second->SetBatchType(objMessage, lngBatchType);
		iter->second->SetLocation(objMessage, si->CompanySettings.DefaultLocation);
		if (!si->ModulesInstalled.MultiLocationInventory.IsUsable) iter->second->SetMLILocation(objMessage, si->CompanySettings.DefaultLocation);
		if (iter->second->GetDate(objMessage) == _T("00/00/0000")) iter->second->SetDate(objMessage, _T(""));

		const double dblQty(iter->second->GetQuantity(objMessage));

		//if the header does not have a dollar discount and this detail line allows a discount, calculate
		//the total discount for the qty of items billed for. the discount percentage comes from the header.
		//exclude returns from applying a discount.
		if (!bolHeaderAllowDiscount && iter->second->GetAllowDiscount(objMessage) && dblQty > 0.0)
		{
			const double dblUnitCost(iter->second->GetCostPerUnit(objMessage));
			const double dblDiscountPct(objMessage.GetDiscountPct() / 100);
			const double dblDiscountCost((dblUnitCost * dblDiscountPct) * dblQty);
			iter->second->SetDiscount(objMessage, dblDiscountCost);
		}
		else if (dblQty < 0.0)
		{
			iter->second->SetAllowDiscount(objMessage, FALSE);
			iter->second->SetDiscount(objMessage, 0.0);
		}

		switch (iter->second->LineType())
		{
		case DetailLineTypes::Allocation:
		case DetailLineTypes::AllocationAdjustment:
			break;	//we will only count the children of these lines. they show up as direct lines

		case DetailLineTypes::Direct:
		case DetailLineTypes::Future:
		case DetailLineTypes::PrePaid:
		case DetailLineTypes::Inventory:
			//RS 04/08/2021 PBI 57450 - EFT Payment Incorrect with Negatives
			if (dblQty < 0.0)
			{
				dblSubTotal -= abs(iter->second->GetExtension(objMessage));
			}
			else
			{
				dblSubTotal += abs(iter->second->GetExtension(objMessage));
			}

			if (iter->second->GetQuantity(objMessage) < 0)
			{
				lngReturnLines++;
			}
			else
			{
				lngPurchaseLines++;
				dblPurchaseAmt += iter->second->GetExtension(objMessage);
			}

			lngLandingDistLines++;
			break;
		case DetailLineTypes::Landing:
			lngLandingLines++;
			dblLandingAmt += iter->second->GetExtension(objMessage);
			break;
		}

		lngTotalLines++;
	}

	objMessage.SetTotalLines(lngTotalLines);
	objMessage.SetPurchaseLines(lngPurchaseLines);
	objMessage.SetReturnLines(lngReturnLines);
	objMessage.SetLandingLines(lngLandingLines);

	//RS 04/08/2021 PBI 57450 - EFT Payment Incorrect with Negatives
	objMessage.SetTotalAmt((dblSubTotal)+dblLandingAmt);
	objMessage.SetPurchaseAmt(dblPurchaseAmt);
	objMessage.SetReturnAmt(dblReturnAmt);
	objMessage.SetLandingAmt(dblLandingAmt);

	const int intDiscountType = objMessage.GetDiscountType();
	const double dblDiscountPct = objMessage.GetDiscountPct();

	//calculate amount of discount on each line.
	if (intDiscountType == enuPercent && dblDiscountPct != 0.0)
	{
		//distribute discount across detail lines
		for (long lngRow = 0; lngRow < lngRows; lngRow++)
		{
			objMessage.SetRow(lngRow);

			szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
			iter = m_objLineTypes.find(szLineType);
			ASSERT(iter != m_objLineTypes.end());

			//do not apply the discount to allocation lines or their children and only if the discount is allowed on this line.
			if (iter->second->LineType() != DetailLineTypes::Allocation
				&& iter->second->LineType() != DetailLineTypes::AllocationAdjustment)
			{
				if (!iter->second->GetAllocationChildFlag(objMessage))
				{
					if (iter->second->GetAllowDiscount(objMessage))
						iter->second->SetDiscount(objMessage, RoundUp(iter->second->GetExtension(objMessage) * (dblDiscountPct / 100)));
					else  // RS 06/08/21 PBI 57450 - AP_EFT Payment Incorrect with Negatives and Discount Amount
						iter->second->SetDiscount(objMessage, 0.0);
				}
				else
					iter->second->SetCostPercent(objMessage, iter->second->GetCostPerUnit(objMessage));
			}
		}
	}

	//Used to resolve any differences due to rounding. Defect ID 1-24621, PGP(06/20/2006)
	double dblDistributedLandingTotal = 0.0;
	long lLastDistributedRow = -1;
	//distribute landing costs across detail lines
	for (long lngRow = 0; lngRow < lngRows; lngRow++)
	{
		objMessage.SetRow(lngRow);

		szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, lngRow);
		iter = m_objLineTypes.find(szLineType);
		ASSERT(iter != m_objLineTypes.end());

		switch (iter->second->LineType())
		{
		case DetailLineTypes::Allocation:	//discounts and landing costs do not apply to these items
		case DetailLineTypes::AllocationAdjustment:
		case DetailLineTypes::Landing:
			continue;

		case DetailLineTypes::Direct:
		case DetailLineTypes::Future:
		case DetailLineTypes::PrePaid:
		case DetailLineTypes::Inventory:
			if (dblSubTotal > 0)
			{
				//PGP(06/09/2006) - Landing calculation changes.
				//Find out what percentage of total is contributed by this line.
				double dblLinePercent = abs(iter->second->GetExtension(objMessage)) / dblSubTotal;
				//Apply the above percentage to the total landing and divide by the quantity.
				//to get the landing that needs to be applied to the line item.
				double dblLineLanding = dblLandingAmt * dblLinePercent;

				iter->second->SetLandingPerUnit(objMessage, dblLineLanding);
				//Note that there is indirect rounding when data is set to grid cell, so get it back and
				//accumulate to adjust later.
				dblDistributedLandingTotal += iter->second->GetLandingPerUnit(objMessage);
				//Not sure if there will be lines with 0 amounts, but if there is, skip them
				//for adjustment because it might not be desirable to adjust 0 amounts.
				if (dblLineLanding > 0.0)
					lLastDistributedRow = lngRow;
			}
			else
				iter->second->SetLandingPerUnit(objMessage, 0.0);

			break;
		}
	}
	//Get the rounded difference and apply to the last distributed line.
	if (dblSubTotal > 0 && lLastDistributedRow >= 0)
	{
		const double dblDiff = (dblLandingAmt - dblDistributedLandingTotal);
		if (dblDiff != 0)
		{
			objMessage.SetRow(lLastDistributedRow);
			iter->second->SetLandingPerUnit(objMessage, iter->second->GetLandingPerUnit(objMessage) + dblDiff);
		}
	}

	objMessage.SetRow(lngSaveRow);
}

//UT-2863, PGP(08/18/2004)
//Sonny, i tried to use the APLineType validation, but the issue
//here is that when edit finishes in cost/discount columns, the line is still not
//valid on some other columns. so a validate cell method might be more appropriate.
//i added code to correct this UT issue here. You could revise and move it to
//APLineType later if you find it appropriate.
void CAPEnterBillsLineManager::OnEditFinish(CCMSGridMessage& objMessage)
{
	CString szCellText(_T(""));
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//Doing a validation for the max invoice amount when edit is about to
	//complete for cost per unit or discount columns.
	INT32 nCol = objMessage.GetCol();

	//AR - 02/03/2022 - Bug 59756 - Added validation here to avoid blowup error
	// see for reference https://developercommunity.visualstudio.com/t/visual-studio-2019-1672-exception-comparing-object/1159538?viewtype=all
	szCellText = p_objGrid->QuickGetText(nCol, objMessage.GetRow());
	// begbert 01-21-2009 1-31641 : If nothing's changed, do nothing.
	if (szCellText == objMessage.GetTextValue())
	{
		// Bug 313 (1-36735) BK 2/4/13 retrieve saved expense account when same stock number is entered
		// was exiting here if user entered the same data (1-31641) which avoids several other errors but
		// clears expense account and when a stock is re-entered with no way of retrieving it without making another server call
		if (objMessage.GetTextValue() != EMPTY_STRING)
		{
			CString szLineType = p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow());

			LineTypes::const_iterator iter = m_objLineTypes.end();
			iter = m_objLineTypes.find(szLineType);
			if (iter == m_objLineTypes.end()) return;

			if (iter->second->LineType() == DetailLineTypes::Inventory)
			{
				if (nCol == DetailColumns::DescOrStock)
				{
					CString szData = p_objGrid->QuickGetText(DetailColumns::HoldExpenseAccount, objMessage.GetRow());
					p_objGrid->QuickSetText(DetailColumns::GLExpenseAccount, objMessage.GetRow(), szData);
				}
			}
		}
		return;	// begbert 01-21-2009 1-31641 : If nothing's changed, do nothing.
	}

	switch (nCol)
	{
	case DetailColumns::CostPerUnit:
	case DetailColumns::Quantity:
	{
		//Set the cell text before doing validation since validation gets
		//text from grid cells and the cell being edited now does not update grid
		//text till the edit succeeds.
		p_objGrid->QuickSetText(nCol, objMessage.GetRow(), objMessage.GetTextValue());

		const double dblInvoiceAmt = CAPEnterBillsTotalSharer::TotalAmountDouble();
		static const double dblMaxInvoiceAmt = 99999999999.99;

		if (dblInvoiceAmt > dblMaxInvoiceAmt)
		{
			//Display error message
			CGBLForm::CMSMessageBox(p_objGrid, IDS_AP_EXCEEDED_MAX_INVOICE_AMT, IDS_INVALID_QUANTITY, MB_OK | MB_ICONERROR);
			ASSERT(objMessage.GetEditControl());
			objMessage.GetEditControl()->SetWindowText(CGBLForm::ConvertDoubleToString(0.0));
			p_objGrid->QuickSetText(nCol, objMessage.GetRow(), CGBLForm::ValueToCurrency(0.0, 4));
			SetRecalculateTotal(TRUE);

			//Set the return status to true so that focus will leave this cell and...
			objMessage.SetReturnStatus(TRUE);

			//send a message to the maintenance form to let it know that it needs to post a
			//message which will cause the grid cell focus to move to the quantity cell.
			CCMSMessageAPEnterBillsGotoCell	objMsg(objMessage.GetRow(), DetailColumns::Quantity);
			m_objPublisher.Notify(objMsg);
		}
		else if (nCol == DetailColumns::CostPerUnit)
		{
			const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
			LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
			if (iter != m_objLineTypes.end()) iter->second->OnEditFinish(objMessage);
		}

	}
	break;

	case DetailColumns::Discount:
	case DetailColumns::DescOrStock:
	case DetailColumns::CostCenter:
	{
		const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
		LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
		if (iter != m_objLineTypes.end()) iter->second->OnEditFinish(objMessage);
	}
	break;
	};
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnSaveGrid(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const long lngRows = GetPopulatedRowCount(*p_objGrid);
	for (long lngRow = 0; lngRow < lngRows; lngRow++)
		p_objGrid->QuickSetText(DetailColumns::Dirty, lngRow, _T("2"));
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnGotoCell(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
	if (iter != m_objLineTypes.end() && iter->second->IsDeletedLineType()) return;

	p_objGrid->GotoCell(objMessage.GetCol(), objMessage.GetRow());
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::OnBeforeSave(CCMSGridMessage& objMessage) const
{
	// begbert 06-14-2006 1-14701
	//   This function is called before the record saving process gets started and exists
	// ONLY to allow serialized inventory items to generate more serial numbers if
	// necessary.  Though this does cancel saving, it should NOT be used to prevent saves
	// on invalid data;  use the various IsValidLine functions for that.  The only reason
	// that method wasn't used in this case was because problems occurred due to the
	// serial number process generating additional lines mid-validate.

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szLineType(p_objGrid->QuickGetText(DetailColumns::LineType, objMessage.GetRow()));
	LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
	if (iter == m_objLineTypes.end() || iter->second->IsDeletedLineType()) return;

	if (iter->first == _T("Inventory"))
		((CAPInventoryLine*)iter->second.get())->OnBeforeSave(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::RefreshLine(CCMSGridMessage& objMessage)
{
	if (!m_bolRefreshLine) return;	//this value is set by OnGetMessage

	m_bolRefreshLine = FALSE;

	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	ASSERT_VALID(p_objGrid->m_pCombobox);

	//if there are any child lines attached to this row, delete them
	DeleteChildLines(objMessage);

	//the line type has changed. get the new line type object and tell it to initialize this line
	CString szLineType(_T(""));
	p_objGrid->m_pCombobox->GetWindowText(szLineType);
	LineTypes::const_iterator iter = m_objLineTypes.find(szLineType);
	ASSERT(iter != m_objLineTypes.end());

	iter->second->InitializeLine(objMessage);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::SendScrollMessage(CCMSGridMessage& objMessage) const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	SendScrollMessage(p_objGrid);
}

//------------------------------------------------------------------------------
void CAPEnterBillsLineManager::SendScrollMessage(CCMSGrid* pGrid) const
{
	CMS_VALID_POINTER(pGrid, CCMSGrid);
	ASSERT(pGrid);

	if (!pGrid->IsKindOf(RUNTIME_CLASS(CCMSNotifyEnabledGrid))) return;

	CScrollGridTask	task(pGrid);
	static_cast<CCMSNotifyEnabledGrid*>(pGrid)->Processor.Schedule(&task);
}

//Update the line footer display - Defect ID 1-24775, PGP(06/26/2006)
void CAPEnterBillsLineManager::InitLineFooter(CCMSGridMessage& objMessage)
{
	long lTempNewRow = objMessage.GetNewRow();
	objMessage.SetNewRow(0);
	NotifyLineChange(objMessage);
	objMessage.SetNewRow(lTempNewRow);
}

//
void CAPEnterBillsLineManager::OnGetColDetails(CCMSMessageAPEnterBillsGetColDetails& objMessage)const
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	if (p_objGrid->GetSafeHwnd())
	{
		objMessage.m_bVisible = p_objGrid->IsColumnVisible(objMessage.m_intColumn);
		CUGCell clsCell;
		p_objGrid->GetCell(objMessage.m_intColumn, 0, &clsCell);
		objMessage.m_datatype = (short)clsCell.GetDataType();
	}
}

// begbert 03-29-2010 1-34191 : Added this
void CAPEnterBillsLineManager::SetAlwaysShow1099(bool bAlwaysShow1099)
{
	m_bAlwaysShow1099 = bAlwaysShow1099;
}

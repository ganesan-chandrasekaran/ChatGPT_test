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
#include "StdAfx.h"
#include "CMSNotifyEnabledGrid.h"

 //------------------------------------------------------------------------------
CCMSNotifyEnabledGrid::CCMSNotifyEnabledGrid(void)
	: m_processor()
{
}

//------------------------------------------------------------------------------
CCMSNotifyEnabledGrid::~CCMSNotifyEnabledGrid(void)
{
}

BEGIN_MESSAGE_MAP(CCMSNotifyEnabledGrid, CCMSMTGrid)
	ON_MESSAGE(WM_CTRLPOPULATED, &CCMSNotifyEnabledGrid::OnControlPopulated)
	ON_MESSAGE(WM_CMSGRID_CLEARGRID, &CCMSNotifyEnabledGrid::OnResetGrid)
	ON_MESSAGE(WM_CHANGE_MODE, &CCMSNotifyEnabledGrid::OnChangeMode)
	ON_CMSAUTOFILLEDIT_FETCH_SUCCESS(IDC_GRIDAUTOFILL, &CCMSNotifyEnabledGrid::OnAutoFillFetchSuccess)
	ON_CMSAUTOFILLEDIT_FETCH_FAIL(IDC_GRIDAUTOFILL, &CCMSNotifyEnabledGrid::OnAutoFillFetchFail)
	ON_MESSAGE(WM_IDLEUPDATECMDUI, &CCMSNotifyEnabledGrid::OnKickIdle)
END_MESSAGE_MAP()

//------------------------------------------------------------------------------
LRESULT CCMSNotifyEnabledGrid::OnKickIdle(WPARAM wParam, LPARAM lParam)
{
	m_processor.Notifier->Process();
	return 0;
}

//Called during Grid.Attach()
//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::OnSetup()
{
	__super::OnSetup();
	//	CCMSMessage cmsMessage = CCMSMessageGridSetup();	//sb - 8/9/2004 - this is wrong. Message must be type CCMSMessageGridSetup.
																										//what this line does is calls the CCMSMessage copy contructor passing in a temporary
																										//CCMSMessageGridSetup instance. Then the CCMSMessage instance is passed off to Notify.
																										//However the message must be of type CCMSMessageGridSetup else the recepient at the
																										//other end of the notify will not know that an action to setup the grid must take place.
																										//The recepient knows what action to carry out by calling the message's ClassID method
																										//and switching on it based on a list of known ID's which indicate what action to perform.
																										//CCMSMessage (as the base for all message types) has a class id of zero. The recipient
																										//is not looking for this type and so it just returns control without doing anything.
	CCMSMessageGridSetup cmsMessage;
	m_clsDelegate.Notify(cmsMessage);
	//m_clsDelegate.Notify(CCMSMessageGridSetup() ) ;
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnCharDown(UINT *vcKey, BOOL processed)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eCharDown, *this);
	objMsg.SetKey(vcKey);
	objMsg.SetKeyProcessed(processed);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		__super::OnCharDown(vcKey, processed);
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnKeyDown(UINT *vcKey, BOOL processed)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eKeyDown, *this);
	objMsg.SetKey(vcKey);
	objMsg.SetKeyProcessed(processed);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		__super::OnKeyDown(vcKey, processed);
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnEditStart(int nCol, long row, CWnd **edit)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eEditStart, *this);;
	objMsg.SetReturnStatus(__super::OnEditStart(nCol, row, edit));

	objMsg.SetCol(nCol);
	objMsg.SetRow(row);
	objMsg.SetEditControl(edit);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnEditVerify(int col, long row, CWnd* edit, UINT* vcKey)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eEditVerify, *this);
	objMsg.SetReturnStatus(__super::OnEditVerify(col, row, edit, vcKey));

	objMsg.SetCol(col);
	objMsg.SetRow(row);
	objMsg.SetEditControl(&edit);
	objMsg.SetKey(vcKey);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnEditFinish(int col, long row, CWnd* edit, LPCTSTR string, BOOL cancelFlag)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eEditFinish, *this);
	objMsg.SetReturnStatus(__super::OnEditFinish(col, row, edit, string, cancelFlag));

	objMsg.SetCol(col);
	objMsg.SetRow(row);
	objMsg.SetEditControl(&edit);
	if (m_pAutoFillEditControl) objMsg.SetAutoFillControl(*m_pAutoFillEditControl);
	objMsg.SetTextValue(string);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnEditContinue(int oldcol, long oldrow, int* newcol, long* newrow)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eEditContinue, *this);
	objMsg.SetReturnStatus(__super::OnEditContinue(oldcol, oldrow, newcol, newrow));

	objMsg.SetOldCol(oldcol);
	objMsg.SetOldRow(oldrow);
	objMsg.SetNewCol(*newcol);
	objMsg.SetNewRow(*newrow);
	BuildGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
	BuildGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		*newcol = objMsg.GetNewCol();
		*newrow = objMsg.GetNewRow();
		UnloadGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
		UnloadGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	}

	return bolStatus;
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnKillFocus(int section)
{
	__super::OnKillFocus(section);

	CCMSGridMessage	objMsg(CMSUIGrid::eKillFocusSection, *this);
	objMsg.SetSection(section);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnSetFocus(int section)
{
	__super::OnSetFocus(section);

	CCMSGridMessage	objMsg(CMSUIGrid::eSetFocusSection, *this);

	const int intCol = GetCurrentCol() < m_nFirstViewableCol ? m_nFirstViewableCol : GetCurrentCol();
	const long lngRow = GetCurrentRow() < 0 ? 0 : GetCurrentRow();

	objMsg.SetSection(section);
	objMsg.SetCol(intCol);
	objMsg.SetRow(lngRow);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnCellChange(int oldcol, int newcol, long oldrow, long newrow)
{
	__super::OnCellChange(oldcol, newcol, oldrow, newrow);

	CCMSGridMessage	objMsg(CMSUIGrid::eCellChange, *this);;
	objMsg.SetOldCol(oldcol);
	objMsg.SetOldRow(oldrow);
	objMsg.SetNewCol(newcol);
	objMsg.SetNewRow(newrow);
	BuildGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
	BuildGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
		UnloadGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	}
}
//AES
void CCMSNotifyEnabledGrid::OnMTRowFill(long lRow)
{

	CCMSGridMessage	objMsg(CMSUIGrid::eOnMTRowFill, *this);
	objMsg.SetOldCol(GetCurrentCol());
	objMsg.SetOldRow(lRow);
	objMsg.SetNewCol(GetCurrentCol());
	objMsg.SetNewRow(lRow);
	BuildGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
	BuildGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	m_clsDelegate.Notify(objMsg);

	BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
		UnloadGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());

		//bolStatus = __super::OnCanMove(oldcol, oldrow, newcol, newrow);
	}
}
//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnCanMove(int oldcol, long oldrow, int newcol, long newrow)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eCanMove, *this);
	objMsg.SetOldCol(oldcol);
	objMsg.SetOldRow(oldrow);
	objMsg.SetNewCol(newcol);
	objMsg.SetNewRow(newrow);
	BuildGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
	BuildGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	m_clsDelegate.Notify(objMsg);

	BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
		UnloadGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());

		bolStatus = __super::OnCanMove(oldcol, oldrow, newcol, newrow);
	}

	return bolStatus;
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnColChange(int oldCol, int newCol)
{
	__super::OnColChange(oldCol, newCol);

	CCMSGridMessage	objMsg(CMSUIGrid::eColumnChange, *this);
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetOldCol(oldCol);
	objMsg.SetNewCol(newCol);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnRowChange(long oldrow, long newrow)
{
	__super::OnRowChange(oldrow, newrow);

	CCMSGridMessage	objMsg(CMSUIGrid::eRowChange, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetOldRow(oldrow);
	objMsg.SetNewRow(newrow);
	BuildGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
	BuildGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetOldRow(), objMsg.GetOldGridRow());
		UnloadGridRow(objMsg.GetNewRow(), objMsg.GetNewGridRow());
	}
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::OnCellTypeNotify(long ID, int col, long row, long msg, long param)
{
	//As part of fixing UT-2284, PGP(08/19/2004) - Changed message type from rowchange to celltypenotify.
	CCMSGridMessage	objMsg(CMSUIGrid::eCellTypeNotify, *this);
	objMsg.SetReturnStatus(__super::OnCellTypeNotify(ID, col, row, msg, param));

	objMsg.SetID(ID);
	objMsg.SetCol(col);
	objMsg.SetRow(row);
	objMsg.SetMessage(msg);
	objMsg.SetParam(param);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnSetCellText(int nCol, long lRow, LPCTSTR lpszText)
{
	__super::OnSetCellText(nCol, lRow, lpszText);

	CCMSGridMessage	objMsg(CMSUIGrid::eSetCellText, *this);
	objMsg.SetCol(nCol);
	objMsg.SetRow(lRow);
	objMsg.SetTextValue(lpszText);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
int		CCMSNotifyEnabledGrid::GetMessage(int nMessage)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eGetMessage, *this);
	objMsg.SetReturnStatus(__super::GetMessage(nMessage));

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetMessage(nMessage);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnDeleteRow(long lRow)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eDeleteRow, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(lRow);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
		__super::OnDeleteRow(lRow);

		objMsg.SetMessageType(CMSUIGrid::eAfterDeleteRow);
		objMsg.SetCol(GetCurrentCol());
		objMsg.SetRow(GetCurrentRow());
		BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
		m_clsDelegate.Notify(objMsg);
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::OnInsertRow(long lRow)
{
	__super::OnInsertRow(lRow);

	CCMSGridMessage	objMsg(CMSUIGrid::eInsertRow, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(lRow);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
bool	CCMSNotifyEnabledGrid::OnCanExit(CWnd** pWnd)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eCanExit, *this);
	objMsg.SetReturnStatus(__super::OnCanExit(pWnd));

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetEditControl(pWnd);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus ? true : false;
}

//------------------------------------------------------------------------------
BOOL CCMSNotifyEnabledGrid::OnCtrlCharDown(UINT unKey, long lRow, int nCol)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eOnChar, *this);
	objMsg.SetReturnStatus(__super::OnCtrlCharDown(unKey, lRow, nCol));

	objMsg.SetCol(nCol);
	objMsg.SetRow(lRow);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return objMsg.GetReturnStatus();
}

//------------------------------------------------------------------------------
BOOL CCMSNotifyEnabledGrid::ValidateContents(void)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eValidate, *this);

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return objMsg.GetReturnStatus();
}

//------------------------------------------------------------------------------
BOOL CCMSNotifyEnabledGrid::OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eNotify, *this);
	objMsg.SetReturnStatus(__super::OnNotify(wParam, lParam, pResult));

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetWParam(wParam);
	objMsg.SetLParam(lParam);
	objMsg.SetLResult(pResult);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());

	return bolStatus;
}

//------------------------------------------------------------------------------
LRESULT CCMSNotifyEnabledGrid::OnControlPopulated(WPARAM wParam, LPARAM lParam)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eControlPopulated, *this);
	m_clsDelegate.Notify(objMsg);
	return (LRESULT)objMsg.GetReturnStatus();
}

//------------------------------------------------------------------------------
LRESULT CCMSNotifyEnabledGrid::OnResetGrid(WPARAM wParam, LPARAM lParam)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eResetGrid, *this);
	m_clsDelegate.Notify(objMsg);
	return (LRESULT)objMsg.GetReturnStatus();
}

//------------------------------------------------------------------------------
LRESULT CCMSNotifyEnabledGrid::OnChangeMode(WPARAM wParam, LPARAM lParam)
{
	const enmFormModes eMode = (enmFormModes)wParam;

	switch (eMode)
	{
	case MODE_ADD:
		OnResetGrid(wParam, lParam);
		GotoCell(m_nFirstViewableCol, 0);
		m_bEditMode = true;
		break;

	case MODE_EDIT:
		m_bEditMode = true;
		break;

	case MODE_VIEW:
		m_bEditMode = false;
		break;
	};

	return 1;
}

//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::OnAutoFillFetchSuccess(void)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eFetchSuccess, *this);

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetAutoFillControl(*m_pAutoFillEditControl);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::OnAutoFillFetchFail(void)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eFetchFail, *this);

	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetAutoFillControl(*m_pAutoFillEditControl);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus) UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::operator() (CCMSGridAutoFillEdit& clsAutoFill)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eAutoFillConfigure, *this);
	objMsg.SetAutoFillControl(clsAutoFill);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::ClearFields()
{
	CCMSGridMessage	objMsg(CMSUIGrid::eClearFields, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::FieldValueCallBack(LPCTSTR lpszField, LPCTSTR lpszValue)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eFieldValue, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetFieldName(lpszField);
	objMsg.SetFieldValue(lpszValue);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::HookGetData(CXML& clsXML, const CString& szControlID)
{
	UNREFERENCED_PARAMETER(szControlID);
	CCMSGridMessage	objMsg(CMSUIGrid::eGetData, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetXML(clsXML);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void	CCMSNotifyEnabledGrid::HookSaveData(CXML& clsXML)
{
	CCMSGridMessage	objMsg(CMSUIGrid::eSaveData, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	objMsg.SetXML(clsXML);
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::FetchRecordFromLookup(void)
{
	__super::FetchRecordFromLookup();

	CCMSGridMessage	objMsg(CMSUIGrid::eFetchRecord, *this);
	objMsg.SetCol(GetCurrentCol());
	objMsg.SetRow(GetCurrentRow());
	BuildGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	m_clsDelegate.Notify(objMsg);

	const BOOL bolStatus = objMsg.GetReturnStatus();
	if (bolStatus)
	{
		UnloadGridRow(objMsg.GetRow(), objMsg.GetGridRow());
	}
}

//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::BuildGridRow(long nRow, CMSUIGrid::grid_row& objRow)
{
	objRow.erase(objRow.begin(), objRow.end());

	if (nRow < 0) return;

	CString szTextValue(_T(""));
	for (int nCol = 0; nCol < GetNumberCols() - 1; nCol++)
	{
		szTextValue = QuickGetText(nCol, nRow);
		objRow[nCol] = std::make_pair(szTextValue, FALSE);
	}
}

//------------------------------------------------------------------------------
void CCMSNotifyEnabledGrid::UnloadGridRow(long nRow, CMSUIGrid::grid_row& objRow)
{
	if (nRow < 0) return;

	CMSUIGrid::grid_value_type	objValue;

	for (int nCol = 0; nCol < GetNumberCols() - 1; nCol++)
	{
		objValue = objRow[nCol];
		if (objValue.second)
		{
			QuickSetText(nCol, nRow, objValue.first);

			if (m_bEditMode)
			{
				QuickSetText(0, nRow, _T("1"));
				SetDirtyColumn(nRow);
			}
		}
	}
}

//------------------------------------------------------------------------------
CCMSNotifyEnabledGrid& operator+= (CCMSNotifyEnabledGrid& objPublisher, CMS::ISubscriber * pSubscriber)		//equivalent to Subscribe
{
	objPublisher.Subscribe(pSubscriber);
	return objPublisher;
}

//------------------------------------------------------------------------------
CCMSNotifyEnabledGrid& operator-= (CCMSNotifyEnabledGrid& objPublisher, CMS::ISubscriber * pSubscriber)		//equivalent to Unsubscribe
{
	objPublisher.Unsubscribe(pSubscriber);
	return objPublisher;
}

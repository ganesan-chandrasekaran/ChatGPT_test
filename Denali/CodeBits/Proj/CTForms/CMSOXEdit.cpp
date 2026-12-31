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
#include <math.h>
#include <stdlib.h>

 //////////////////////////////////////////////////
 //////////////////////////////////////////////////

IMPLEMENT_DYNAMIC(CCMSOXEdit, CEdit)

BEGIN_MESSAGE_MAP(CCMSOXEdit, CEdit)
	//{{AFX_MSG_MAP(CCMSOXEdit)
	ON_WM_CTLCOLOR_REFLECT()
	ON_WM_SIZE()
	ON_WM_DESTROY()
	ON_WM_KEYDOWN()
	ON_WM_CHAR()
	ON_WM_SETFOCUS()
	ON_WM_LBUTTONDOWN()
	ON_MESSAGE(WM_CUT, &CCMSOXEdit::OnCut)
	ON_MESSAGE(WM_COPY, &CCMSOXEdit::OnCopy)
	ON_MESSAGE(WM_PASTE, &CCMSOXEdit::OnPaste)
	ON_MESSAGE(WM_CLEAR, &CCMSOXEdit::OnClear)
	ON_MESSAGE(WM_SETTEXT, &CCMSOXEdit::OnSetText)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

///////////////////
// Constructor
//
// --- In  :
// --- Out :
// --- Returns :
// --- Effect : Constructs the object
CCMSOXEdit::CCMSOXEdit() : CUGEditBase()
{
	m_clrText = ::GetSysColor(COLOR_WINDOWTEXT);
	m_clrBack = ::GetSysColor(COLOR_WINDOW);
	m_clrReadOnlyBack = ::GetSysColor(COLOR_BTNFACE);
	m_clrReadOnlyFont = ::GetSysColor(COLOR_GRAYTEXT);

	m_bInsertMode = TRUE;

	TCHAR chMask[2]{};
	chMask[0] = CMS_OXEDITABLETEXT_SYMBOL;
	chMask[1] = _T('\0');
	VERIFY(SetMask(chMask));

	m_bInitialized = FALSE;

	m_nSetTextSemaphor = 0;
	m_bNotifyParent = TRUE;

	m_bHighlightOnSetFocus = FALSE;

	m_bNoSaveFont = FALSE;
}

void CCMSOXEdit::SetTextColor(COLORREF clrText, BOOL bRedraw/*=TRUE*/)
{
	if (m_clrText != clrText)
	{
		m_clrText = clrText;
		if (bRedraw)
			RedrawWindow();
	}
}

void CCMSOXEdit::SetBkColor(COLORREF clrBack, BOOL bRedraw/*=TRUE*/)
{
	if (m_clrBack != clrBack)
	{
		m_clrBack = clrBack;
		if (bRedraw)
			RedrawWindow();
	}
}

void CCMSOXEdit::SetAlignment(DWORD dwAlignment)
{
	m_dwAlignment = dwAlignment;
	if (this->GetSafeHwnd())
	{

	}
}

BOOL CCMSOXEdit::SetToolTipText(LPCTSTR sText)
{
	//create tooltip window if not created before.
	if (!m_ttc.GetSafeHwnd())
	{
		CRect rect;
		GetClientRect(rect);
		m_ttc.Create(this);
		m_ttc.AddTool(this, sText, rect, ID_CMSOXEDIT_TOOLTIP);
	}
	if (::IsWindow(m_ttc.GetSafeHwnd()))
	{
		m_sToolTipText = sText;
		m_ttc.UpdateTipText(m_sToolTipText, this, ID_CMSOXEDIT_TOOLTIP);

		return TRUE;
	}

	return FALSE;
}

//////////////////
// Handle reflected WM_CTLCOLOR to set custom control color and font.
HBRUSH CCMSOXEdit::CtlColor(CDC* pDC, UINT nCtlColor)
{
	UNREFERENCED_PARAMETER(nCtlColor);

	COLORREF clrText = GetTextColor();
	COLORREF clrBk = GetBkColor();
	if (!IsWindowEnabled())
	{
		clrText = ::GetSysColor(COLOR_GRAYTEXT);
		clrBk = ::GetSysColor(COLOR_BTNFACE);
	}
	else if (GetStyle() & ES_READONLY)
	{
		clrText = m_clrReadOnlyFont;
		clrBk = m_clrReadOnlyBack;
	}
	pDC->SetTextColor(clrText);
	pDC->SetBkColor(clrBk);


	if ((HFONT)m_font == NULL)
		SaveFont();

	if ((HFONT)m_font != NULL)
	{
		pDC->SelectObject(&m_font);
	}

	static CBrush brush;
	if ((HBRUSH)brush != NULL)
		brush.DeleteObject();
	brush.CreateSolidBrush(clrBk);

	return (HBRUSH)brush;
}

// handle it to pass a mouse message to a tool tip control for processing
BOOL CCMSOXEdit::PreTranslateMessage(MSG* pMsg)
{
	if (::IsWindow(m_ttc.GetSafeHwnd()))
	{
		m_ttc.Activate(TRUE);
		m_ttc.RelayEvent(pMsg);
	}
	return CEdit::PreTranslateMessage(pMsg);
}

// handle it to initialize tooltip control and save the original size
// of edit control window
void CCMSOXEdit::PreSubclassWindow()
{
	_AFX_THREAD_STATE* pThreadState = AfxGetThreadState();
	// hook not already in progress
	if (pThreadState->m_pWndInit == NULL && !m_bInitialized)
	{
		if (!InitControl())
			TRACE(_T("CCMSOXEdit::PreSubclassWindow: failed to initialize edit control\n"));
	}

	CEdit::PreSubclassWindow();
}

// handle it to update original size of window and if m_bFitToText is TRUE then
// resize it to fit to its text
void CCMSOXEdit::OnSize(UINT nType, int cx, int cy)
{
	CEdit::OnSize(nType, cx, cy);

	// update the original size of the edit control window
	CRect rect;
	GetWindowRect(rect);
	CWnd* pParent = GetParent();
	if (pParent != NULL)
	{
		pParent->ScreenToClient(rect);
	}

	// Change information about window's rect in tooltip control
	if (::IsWindow(m_ttc.GetSafeHwnd()))
	{
		CToolInfo toolInfo{};
		if (m_ttc.GetToolInfo(toolInfo, this, ID_CMSOXEDIT_TOOLTIP))
		{
			toolInfo.rect.left = 0;
			toolInfo.rect.top = 0;
			toolInfo.rect.right = rect.Width();
			toolInfo.rect.bottom = rect.Height();
			m_ttc.SetToolInfo(&toolInfo);
		}
	}
}

BOOL CCMSOXEdit::InitControl()
{
	ASSERT(::IsWindow(GetSafeHwnd()));

	GetLocaleSettings();

	//Delay creation of tooltip till SetToolTipText is called.
	//to avoid junk tooltips
	//PGP(07/30/2003)
	//// Create the tooltip
	//CRect rect;
	//GetClientRect(rect);
	//m_ttc.Create(this);
	//m_ttc.AddTool(this, m_sToolTipText, rect, ID_CMSOXEDIT_TOOLTIP);

	// save font
	VERIFY(SaveFont());

	CString sText;
	GetWindowText(sText);
	EmptyData();
	SetInputData(sText);

	m_bInitialized = TRUE;

	return TRUE;
}

BOOL CCMSOXEdit::Create(DWORD dwStyle, const RECT& rect,
	CWnd* pParentWnd, UINT nID)
{
	BOOL bResult = CEdit::Create(dwStyle, rect, pParentWnd, nID);
	if (bResult)
	{
		// Initialize edit control
		if (!InitControl())
		{
			TRACE(_T("CCMSOXEdit::Create: failed to initialize edit control"));
			return FALSE;
		}
	}

	return bResult;
}

void CCMSOXEdit::OnDestroy()
{
	if (::IsWindow(m_ttc.GetSafeHwnd()))
	{
		m_ttc.DelTool(this, ID_CMSOXEDIT_TOOLTIP);
		m_ttc.DestroyWindow();
	}

	CEdit::OnDestroy();
}

BOOL CCMSOXEdit::SaveFont()
{
	LOGFONT lf;
	CFont* pFont = GetFont();
	if (pFont != NULL)
	{
		if (!pFont->GetLogFont(&lf))
			return FALSE;
	}

	if ((HFONT)m_font != NULL)
		m_font.DeleteObject();
	if (pFont != NULL)
	{
		if (!m_font.CreateFontIndirect(&lf))
			return FALSE;
	}

	return TRUE;
}

void CCMSOXEdit::OnKeyDown(UINT nChar, UINT nRepCnt, UINT nFlags)
{
	// Keep the OnKeyDown processing to a minimum.  This is because the edit
	// control does lots of processing before OnChar() is sent and we want
	// to let it continue.

	if ((GetStyle() & ES_READONLY) == ES_READONLY)
	{
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		return;
	}

	BOOL bIsShiftKeyDown = ::GetAsyncKeyState(VK_SHIFT) < 0;
	BOOL bIsCtrlKeyDown = ::GetAsyncKeyState(VK_CONTROL) < 0;
	if (nChar == VK_DELETE)
	{
		MakeDirty();//PGP(03/04/2004)
		if (bIsShiftKeyDown)//cut operation
		{
			CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
			return;
		}
		int nSelectionStart = 0;
		int nSelectionEnd = 0;
		GetSel(nSelectionStart, nSelectionEnd);
		// Delete has two functions, it can delete the selection and
		// it can delete characters to the right.
		if (nSelectionStart == nSelectionEnd)
		{
			nSelectionEnd++; // Do the equivalent of a selection.
			if (DeleteRange(nSelectionStart, nSelectionEnd))
			{
				Update(nSelectionStart);
			}
			else	// Must be on a literal, so continue moving to right
					// and re-attempting the delete until we either delete
					// a character or run out of characters.
			{
				while (nSelectionEnd <=
					m_arrLeftLiterals.GetSize() + m_arrInputData.GetSize())
				{
					nSelectionStart++;
					nSelectionEnd++; // Do the equivalent of a selection.
					if (DeleteRange(nSelectionStart, nSelectionEnd))
					{
						Update(nSelectionStart);
						break;
					}
				}
			}
		}
		else if (DeleteRange(nSelectionStart, nSelectionEnd))
		{
			Update(nSelectionStart);
		}
		else	// Must be on a literal, so continue moving to right
				// and reattempting the delete until we either delete
				// a character or run out of characters.
		{
			while (nSelectionEnd <=
				m_arrLeftLiterals.GetSize() + m_arrInputData.GetSize())
			{
				nSelectionStart++;
				nSelectionEnd++; // Do the equivalent of a selection.
				if (DeleteRange(nSelectionStart, nSelectionEnd))
				{
					Update(nSelectionStart);
					break;
				}
			}
		}
	}
	else if (nChar == VK_HOME)
	{
		// If the shift key is not down, then HOME is a navigation and we need to
		// move the insertion point to the first available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			if (!IsInputPosition(nSelectionStart))
				UpdateInsertionPointForward(nSelectionStart);
		}
	}
	else if (nChar == VK_END)
	{
		// If the shift key is not down, then HOME is a navigation and we need to
		// move the insertion point to the first available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			if (!IsInputPosition(nSelectionStart))
				UpdateInsertionPointBackward(nSelectionStart);
		}
	}
	else if (nChar == VK_LEFT)
	{
		// If the shift key is not down, then LEFT is a navigation and we need to
		// move the insertion point to the previous available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			UpdateInsertionPointBackward(nSelectionStart);
		}
	}
	else if (nChar == VK_UP)
	{
		// If the shift key is not down, then UP is a navigation and we need to
		// move the insertion point to the previous available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			UpdateInsertionPointBackward(nSelectionStart);
		}
	}
	else if (nChar == VK_RIGHT)
	{
		// If the shift key is not down, then RIGHT is a navigation and we need to
		// move the insertion point to the next available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			UpdateInsertionPointForward(nSelectionStart);
		}
	}
	else if (nChar == VK_DOWN)
	{
		// If the shift key is not down, then DOWN is a navigation and we need to
		// move the insertion point to the next available position.
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
		if (!bIsShiftKeyDown)
		{
			int nSelectionStart = 0;
			int nSelectionEnd = 0;
			GetSel(nSelectionStart, nSelectionEnd);
			UpdateInsertionPointForward(nSelectionStart);
		}
	}
	else if (nChar == VK_INSERT)
	{

		if (!bIsShiftKeyDown && !bIsCtrlKeyDown)
		{
			// The standard CEdit control does not support over-typing.
			// This flag is used to manage over-typing internally.
			SetInsertMode(!GetInsertMode());
		}
		else
			CEdit::OnKeyDown(nChar, nRepCnt, nFlags);//copy or paste
	}
	else
	{
		CEdit::OnKeyDown(nChar, nRepCnt, nFlags);
	}
}

//CMS added method. Sends a notification to parent.
//called from OnChar and OnPaste. This message is used to set dirty flag
//in parent forms. PGP(11/03/2003)
void CCMSOXEdit::MakeDirty()
{
	// begbert 05-08-2012 1-34673 : Added m_bCanDirty.
	if (m_bCanDirty)
	{
		NMHDR nmhdr{};
		nmhdr.code = CMS_WM_DIRTY;
		nmhdr.hwndFrom = m_hWnd;
		nmhdr.idFrom = (UINT_PTR)GetDlgCtrlID();
		GetParent()->SendMessage(WM_NOTIFY, nmhdr.idFrom, (LPARAM)&nmhdr);
	}
}

void CCMSOXEdit::OnChar(UINT nChar, UINT nRepCnt, UINT nFlags)
{
	if ((GetStyle() & ES_READONLY) == ES_READONLY)
	{
		CEdit::OnChar(nChar, nRepCnt, nFlags);
		return;
	}

	int nSelectionStart = 0;
	int nSelectionEnd = 0;
	GetSel(nSelectionStart, nSelectionEnd);

	BOOL bAcceptReturnKey = (GetStyle() & ES_MULTILINE) && (GetStyle() & ES_WANTRETURN);
	if (nChar == 10)
	{
		nChar = VK_RETURN;
		bAcceptReturnKey = (BOOL)(GetStyle() & ES_MULTILINE);
	}

	// If character value is above 32, then it is ANSI or Extended.
	// Below 32 are control and navigation characters.
	if (nChar >= 32 || (nChar == VK_RETURN && bAcceptReturnKey))
	{
		if (nSelectionStart == nSelectionEnd)
		{
			if (GetStyle() & ES_NUMBER && nChar != VK_RETURN &&
				(nChar<_T('0') || nChar>_T('9')))
			{
				CEdit::OnChar(nChar, nRepCnt, nFlags);
				return;
			}

			MakeDirty();

			if (IsInputPosition(nSelectionStart))
			{
				int nActualInsertionPoint = nSelectionStart;
				if (m_bInsertMode)
				{
					if (nChar == VK_RETURN)
					{
						// InsertAt will return -1 if the character cannot be inserted here.
						nActualInsertionPoint = InsertAt(nSelectionStart, _T('\r'));
						if (nActualInsertionPoint >= 0)
						{
							nSelectionStart = nActualInsertionPoint + 1;
							nActualInsertionPoint = InsertAt(nSelectionStart, _T('\n'));
						}
					}
					else
					{
						nActualInsertionPoint = InsertAt(nSelectionStart, (TCHAR)nChar);
					}
				}
				else
				{
					if (nChar == VK_RETURN)
					{
						nActualInsertionPoint = SetAt(nSelectionStart, _T('\r'));
						// SetAt will return -1 if the character cannot be set here.
						if (nActualInsertionPoint >= 0)
						{
							nSelectionStart = nActualInsertionPoint + 1;
							nActualInsertionPoint = SetAt(nSelectionStart, _T('\n'));
						}
					}
					else
					{
						nActualInsertionPoint = SetAt(nSelectionStart, (TCHAR)nChar);
					}
				}

				// InsertAt will return -1 if the character cannot be inserted here.
				if (nActualInsertionPoint >= 0)
					nSelectionStart = nActualInsertionPoint + 1;
				else
					ValidationError();

				Update(nSelectionStart);
			}
			else
			{
				// Beep if trying to type over a literal.
				ValidationError();
				UpdateInsertionPointForward(nSelectionStart);
			}
		}
		else
		{
			// First delete the remaining selection.
			// The function will return a valid count if
			// some input characters were deleted. We use
			// this value to determine if it makes sense to insert.
			if (DeleteRange(nSelectionStart, nSelectionEnd, TRUE))
			{
				GetSel(nSelectionStart, nSelectionEnd);
				if (!IsInputPosition(nSelectionStart))
					UpdateInsertionPointForward(nSelectionStart);
				PostMessage(WM_CHAR, nChar, MAKELONG(nRepCnt, nFlags));
				return;
			}
			else  // Must be on a literal, so beep and move to a valid location.
			{
				ValidationError();
				UpdateInsertionPointForward(nSelectionStart);
			}
		}
	}
	else
	{
		if (nChar == VK_BACK)
		{
			// Backspace performs two functions, if there is a selection,
			// then the backspace is the same as deleting the selection.
			// If there is no selection, then the backspace deletes the
			// first non-literal character to the left.
			if (nSelectionStart == nSelectionEnd)
			{
				if (nSelectionStart >= 1)
				{
					while (nSelectionStart > 0)
					{
						nSelectionStart--; // Do the equivalent of a backspace.

						if (DeleteRange(nSelectionStart, nSelectionEnd))
						{
							Update(nSelectionStart);
							break;
						}

						nSelectionEnd--;
					}
				}
			}
			else if (DeleteRange(nSelectionStart, nSelectionEnd))
			{
				Update(nSelectionStart);
			}
			else	// Must be on a literal, so continue moving to left
					// and re-attempting the delete until we either delete
					// a character or run out of characters.
			{
				if (nSelectionStart >= 1)
				{
					while (nSelectionStart > 0)
					{
						nSelectionStart--; // Do the equivalent of a backspace.

						if (DeleteRange(nSelectionStart, nSelectionEnd))
						{
							Update(nSelectionStart);
							break;
						}

						nSelectionEnd--;
					}
				}
			}
		}
		else
			// let edit control to do its job
			CEdit::OnChar(nChar, nRepCnt, nFlags);
	}
}

void CCMSOXEdit::OnSetFocus(CWnd* pOldWnd)
{
	CEdit::OnSetFocus(pOldWnd);

	if (!GetHighlightOnSetFocus())
	{
		// The default behavior is to highlight the entire string.
		// If this is the case, then move the insertion to the first input position.
		int nSelectionStart = 0;
		int nSelectionEnd = 0;
		GetSel(nSelectionStart, nSelectionEnd);
		if ((nSelectionStart == 0) && (nSelectionEnd == GetWindowTextLength()))
		{
			// Only update the insertion point if the entire string is selected.
			// This will allow the mouse to be used to set the cursor without
			// our interfering.
			UpdateInsertionPointForward(0);
		}
	}

	m_bNoSaveFont = TRUE;

	// update to handle setting the font on the control
	//if (!m_pFont){
	SetFont(&m_font);
	//}
	//else
	//{
	//	SetFont(m_pFont);
	//}

	m_bNoSaveFont = FALSE;
}

LRESULT CCMSOXEdit::OnCut(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(wParam);
	UNREFERENCED_PARAMETER(lParam);

	int nSelectionStart = 0;
	int nSelectionEnd = 0;
	GetSel(nSelectionStart, nSelectionEnd);

	// Before updating, let the control do its normal thing.
	// This will save us the effort of filling the clipboard.
	CEdit::Default();

	// First do our version of the cut.
	int nDeleteCount = DeleteRange(nSelectionStart, nSelectionEnd);

	// Now we update with our standard mask.
	Update(nSelectionStart);
	if (nDeleteCount == 0)
	{
		// I don't think we want to beep if no input characters were cut.
		//ValidationError();
	}

	return 0;
}

LRESULT CCMSOXEdit::OnCopy(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(wParam);
	UNREFERENCED_PARAMETER(lParam);

	// Just let copy do its thing and copy the selected text.
	CEdit::Default();

	return 0;
}

LRESULT CCMSOXEdit::OnPaste(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(wParam);
	UNREFERENCED_PARAMETER(lParam);

	int nSelectionStart = 0;
	int nSelectionEnd = 0;
	GetSel(nSelectionStart, nSelectionEnd);

	CEdit::Default();

	// This is a real dump paste routine that expects SetInputData do
	// do the filtering.  There is probably no easy solution to this
	// task because anything can be pasted.  We could try and match
	// the literals, but maybe we will get to that later.
	CString sNewString;
	GetWindowText(sNewString);

	if (nSelectionStart != nSelectionEnd)
	{
		CString sLeftLiterals = GetLeftLiterals();
		CString sRightLiterals = GetRightLiterals();

		if (sNewString.Find(sLeftLiterals) == 0)
			sNewString = sNewString.Mid(sLeftLiterals.GetLength());
		int nPosition = sNewString.Find(sRightLiterals);
		if (nPosition != -1 &&
			nPosition + sRightLiterals.GetLength() == sNewString.GetLength())
			sNewString = sNewString.Left(nPosition);
	}

	EmptyData(TRUE);
	SetInputData(sNewString, 0);
	// Setting the insertion point after a paste is tricky because the
	// expected location is after the last valid pasted character.
	// Try and determine this location by setting the insertion point
	// to the first empty location after the specified starting point.
	int nNewInsertionPoint = GetNextInputLocation(nSelectionStart);
	SetSel(nNewInsertionPoint, nNewInsertionPoint);

	return 0;
}

LRESULT CCMSOXEdit::OnClear(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(wParam);
	UNREFERENCED_PARAMETER(lParam);

	TRACE(_T("CCMSOXEdit::OnClear\n"));

	int nSelectionStart = 0;
	int nSelectionEnd = 0;
	GetSel(nSelectionStart, nSelectionEnd);

	// Before updating, let the control do its normal thing.
	CEdit::Default();

	// First do our version of the cut.
	int nDeleteCount = DeleteRange(nSelectionStart, nSelectionEnd);

	// Now we update with our standard mask.
	if (nDeleteCount > 0)
		Update(nSelectionStart);

	return 0;
}

void CCMSOXEdit::OnLButtonDown(UINT nFlags, CPoint point)
{
	CEdit::OnLButtonDown(nFlags, point);

	int nSelectionStart = 0;
	int nSelectionEnd = 0;
	GetSel(nSelectionStart, nSelectionEnd);
	if (nSelectionStart == nSelectionEnd && !IsInputPosition(nSelectionStart))
		UpdateInsertionPointForward(0);
}

LRESULT CCMSOXEdit::OnSetText(WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(wParam);
	UNREFERENCED_PARAMETER(lParam);

	if (m_nSetTextSemaphor > 0)
	{
		LRESULT result = CEdit::Default();
		NotifyParent(EN_UPDATE);
		if (m_bNotifyParent)
			NotifyParent(EN_CHANGE);
		return result;
	}
	else
	{
		ASSERT(m_nSetTextSemaphor == 0);
		CString sText = (LPCTSTR)lParam;
		//	EmptyData(TRUE);
		m_arrInputData.RemoveAll();
		m_bNotifyParent = FALSE;
		SetInputData(sText, 0);
		m_bNotifyParent = TRUE;
		return TRUE;
	}
}

BOOL CCMSOXEdit::SetMask(LPCTSTR lpszMask)
{
	CString sMask = lpszMask;
	if (sMask.IsEmpty() || sMask.Find(CMS_OXEDITABLETEXT_SYMBOL) == -1)
		return FALSE;

	DeleteContents();

	BOOL bLeftLiteral = TRUE;
	for (int nIndex = 0; nIndex < sMask.GetLength(); nIndex++)
	{
		BOOL bSaveLiteral = TRUE;
		TCHAR chSymbol = sMask[nIndex];
		TCHAR chSpecialSymbol = CMS_OXEDITABLETEXT_SYMBOL;
		if (chSymbol == chSpecialSymbol && (nIndex == sMask.GetLength() - 1 ||
			sMask[nIndex + 1] != chSpecialSymbol))
		{
			bSaveLiteral = FALSE;
			bLeftLiteral = FALSE;
		}
		else if (chSymbol == chSpecialSymbol && nIndex < sMask.GetLength() - 1 &&
			sMask[nIndex + 1] == chSpecialSymbol)
		{
			nIndex++;
		}

		if (bSaveLiteral)
		{
			if (bLeftLiteral)
				m_arrLeftLiterals.Add(chSymbol);
			else
				m_arrRightLiterals.Add(chSymbol);
		}
	}

	if (bLeftLiteral)
	{
		VERIFY(SetMask(GetMask()));
		return FALSE;
	}

	m_sMask = sMask;
	//	UpdateMask();

		//ValidateInput();
	Validate();

	Update();

	return TRUE;
}

void CCMSOXEdit::DeleteContents()
{
	m_arrLeftLiterals.RemoveAll();
	m_arrRightLiterals.RemoveAll();
	m_arrInputData.RemoveAll();
}

CString CCMSOXEdit::GetInputData()const
{
	CString sInputData;
	for (int nIndex = 0; nIndex < m_arrInputData.GetSize(); nIndex++)
	{
		sInputData += m_arrInputData[nIndex];
	}
	return sInputData;
}

BOOL CCMSOXEdit::SetInputData(LPCTSTR pszInputData, int nBeginPos/*=0*/)
{
	if (nBeginPos<0 || nBeginPos>m_arrInputData.GetSize())
		return FALSE;

	CString sInputData = pszInputData;
	for (int nIndex = 0; nIndex < sInputData.GetLength(); nIndex++)
	{
		if (GetInsertMode())
			m_arrInputData.InsertAt(nBeginPos + nIndex, sInputData[nIndex]);
		else
			m_arrInputData.SetAtGrow(nBeginPos + nIndex, sInputData[nIndex]);
	}

	//	ValidateInput();
	Validate();

	Update(-1);

	return TRUE;
}

void CCMSOXEdit::EmptyData(BOOL bOnlyInput/*=FALSE*/)
{
	if (bOnlyInput)
		m_arrInputData.RemoveAll();
	else
		DeleteContents();

	Update();
}

BOOL CCMSOXEdit::GetInsertMode() const
{
	// The standard CEdit control does not support over-typing.
	// This flag is used to manage over-typing internally.
	return m_bInsertMode;
}

void CCMSOXEdit::SetInsertMode(BOOL bInsertMode)
{
	// The standard CEdit control does not support over-typing.
	// This flag is used to manage over-typing internally.
	m_bInsertMode = bInsertMode;
}

CString CCMSOXEdit::GetFormattedText() const
{
	CString sFormattedText;
	int nIndex; // begbert 02-15-2006 VS8: pulled loop counter out of loop scope for later use.
	for (nIndex = 0; nIndex < m_arrLeftLiterals.GetSize(); nIndex++)
		sFormattedText += m_arrLeftLiterals[nIndex];
	for (nIndex = 0; nIndex < m_arrInputData.GetSize(); nIndex++)
		sFormattedText += m_arrInputData[nIndex];
	for (nIndex = 0; nIndex < m_arrRightLiterals.GetSize(); nIndex++)
		sFormattedText += m_arrRightLiterals[nIndex];

	return sFormattedText;
}

BOOL CCMSOXEdit::IsInputData(int nPosition) const
{
	// We frequently need to know if a position refers to
	// input data or to a literal.
	return((nPosition >= m_arrLeftLiterals.GetSize() &&
		nPosition < m_arrLeftLiterals.GetSize() +
		m_arrInputData.GetSize()) ? TRUE : FALSE);
}

BOOL CCMSOXEdit::IsInputPosition(int nPosition) const
{
	// We frequently need to know if a position refers to
	// input data or to a literal.
	return ((nPosition >= m_arrLeftLiterals.GetSize() &&
		nPosition <= m_arrLeftLiterals.GetSize() +
		m_arrInputData.GetSize()) ? TRUE : FALSE);
}

int CCMSOXEdit::DeleteRange(int& nSelectionStart, int& nSelectionEnd, BOOL)
{
	int nDeleteCount = 0;
	TCHAR chLastDeleted = _T('\0');
	TCHAR chFirstDeleted = _T('\0');
	int nIndex; // begbert 02-15-2006 VS8: pulled loop counter out of loop scope for later use.
	for (nIndex = nSelectionEnd - 1; nIndex >= nSelectionStart; nIndex--)
	{
		if (IsInputData(nIndex))
		{
			if (chFirstDeleted == _T('\0'))
				chFirstDeleted = m_arrInputData[RPtoLP(nIndex)];
			chLastDeleted = m_arrInputData[RPtoLP(nIndex)];
			m_arrInputData.RemoveAt(RPtoLP(nIndex));
			nDeleteCount++;
		}
	}
	if (chLastDeleted == _T('\r') && RPtoLP(nIndex + 1) != -1 &&
		m_arrInputData[RPtoLP(nIndex + 1)] == _T('\n'))
	{
		m_arrInputData.RemoveAt(RPtoLP(nIndex + 1));
		nDeleteCount++;
	}
	if (chFirstDeleted == _T('\n') && RPtoLP(nSelectionStart - 1) != -1 &&
		m_arrInputData[RPtoLP(nSelectionStart - 1)] == _T('\r'))
	{
		m_arrInputData.RemoveAt(RPtoLP(nSelectionStart - 1));
		nDeleteCount++;
		nSelectionStart--;
	}

	if (nDeleteCount)
		Update(-1);

	// return the deleted count so that an error can be generated
	// if none were deleted.
	return nDeleteCount;
}

int CCMSOXEdit::InsertAt(int nSelectionStart, TCHAR chNewChar)
{
	int nInsertionPoint = nSelectionStart;
	if (!IsInputPosition(nInsertionPoint))
	{
		nInsertionPoint = GetNextInputLocation(nInsertionPoint + 1);
		ASSERT(IsInputPosition(nInsertionPoint));
	}

	m_arrInputData.InsertAt(RPtoLP(nInsertionPoint), chNewChar);

	//nInsertionPoint += ValidateInput();
	nInsertionPoint += Validate();

	Update(-1);

	return nInsertionPoint;
}

int CCMSOXEdit::SetAt(int nSelectionStart, TCHAR chNewChar)
{
	int nInsertionPoint = nSelectionStart;
	if (!IsInputData(nInsertionPoint))
	{
		nInsertionPoint = GetNextInputLocation(nInsertionPoint + 1);
		if (!IsInputData(nInsertionPoint))
			return -1;
	}

	m_arrInputData.SetAt(RPtoLP(nInsertionPoint), chNewChar);

	nInsertionPoint += Validate();

	Update(-1);

	return nInsertionPoint;
}

int CCMSOXEdit::GetNextInputLocation(int nSelectionStart)
{
	int nNextInputLocation = nSelectionStart;
	if (!IsInputPosition(nNextInputLocation))
	{
		nNextInputLocation = (int)(m_arrLeftLiterals.GetSize() +
			m_arrInputData.GetSize());
		for (int nIndex = nSelectionStart;
			nIndex < (int)(m_arrInputData.GetSize() + m_arrLeftLiterals.GetSize());
			nIndex++)
		{
			if (IsInputPosition(nIndex))
			{
				nNextInputLocation = nIndex;
				break;
			}
		}
	}

	ASSERT(IsInputPosition(nNextInputLocation));
	return nNextInputLocation;
}

int CCMSOXEdit::GetPreviousInputLocation(int nSelectionStart)
{
	int nPreviousInputLocation = nSelectionStart;
	if (!IsInputPosition(nPreviousInputLocation))
	{
		nPreviousInputLocation = (int)m_arrLeftLiterals.GetSize();
		for (int nIndex = nSelectionStart;
			nIndex >= (int)m_arrLeftLiterals.GetSize();
			nIndex--)
		{
			if (IsInputPosition(nIndex))
			{
				nPreviousInputLocation = nIndex;
				break;
			}
		}
	}

	ASSERT(IsInputPosition(nPreviousInputLocation));
	return nPreviousInputLocation;
}

void CCMSOXEdit::Update(int nSelectionStart/*=0*/)
{
	// Update the edit control if it exists.
	if (::IsWindow(GetSafeHwnd()))
	{
		m_nSetTextSemaphor++;
		SetWindowText(GetFormattedText());
		m_nSetTextSemaphor--;
		SetModify(TRUE);
		// We usually need to update the insertion point.
		if (nSelectionStart >= 0)
			UpdateInsertionPointForward(nSelectionStart);
	}
}

void CCMSOXEdit::UpdateInsertionPointForward(int nSelectionStart)
{
	int nNewInsertionPoint = GetNextInputLocation(nSelectionStart);
	SetSel(nNewInsertionPoint, nNewInsertionPoint);
}

void CCMSOXEdit::UpdateInsertionPointBackward(int nSelectionStart)
{
	int nNewInsertionPoint = GetPreviousInputLocation(nSelectionStart);
	SetSel(nNewInsertionPoint, nNewInsertionPoint);
}

int CCMSOXEdit::RPtoLP(int nRealPos)const
{
	// All CCMSOXEdit functions that take cursor position as argument interpret it
	// as real position within edit control(taking into account all symbols including
	// literals). But sometimes we want to know which non-literal symbol is at
	// particular real position. In that case this function is really useful

	if (nRealPos < (int)m_arrLeftLiterals.GetSize() ||
		nRealPos >(int)(m_arrLeftLiterals.GetSize() + m_arrInputData.GetSize()))
		return -1;
	else
		return (int)(nRealPos - m_arrLeftLiterals.GetSize());
}

int CCMSOXEdit::LPtoRP(int nLogicalPos)const
{
	if (nLogicalPos < 0 || nLogicalPos >(int)m_arrInputData.GetSize())
		return -1;
	else
		return (int)(nLogicalPos + m_arrLeftLiterals.GetSize());
}

void CCMSOXEdit::ValidationError()
{
	::MessageBeep(MB_ICONEXCLAMATION);
}

CString CCMSOXEdit::GetLeftLiterals() const
{
	CString sLeftLiterals;
	for (int nIndex = 0; nIndex < m_arrLeftLiterals.GetSize(); nIndex++)
	{
		sLeftLiterals += m_arrLeftLiterals[nIndex];
	}
	return sLeftLiterals;
}

CString CCMSOXEdit::GetRightLiterals() const
{
	CString sRightLiterals;
	for (int nIndex = 0; nIndex < m_arrRightLiterals.GetSize(); nIndex++)
	{
		sRightLiterals += m_arrRightLiterals[nIndex];
	}
	return sRightLiterals;
}

BOOL CCMSOXEdit::NotifyParent(UINT nNotificationID)
{
	CWnd* pParentWnd = GetParent();
	if (pParentWnd == NULL)
		return FALSE;

	pParentWnd->SendMessage(WM_COMMAND, MAKEWPARAM(GetDlgCtrlID(), nNotificationID),
		(LPARAM)GetSafeHwnd());
	return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
////////////////
// CCMSOXNumericEdit implements a edit control which numeric values.
//
//////////////////////////////////////////////////
//////////////////////////////////////////////////

IMPLEMENT_DYNAMIC(CCMSOXNumericEdit, CCMSOXEdit)

BEGIN_MESSAGE_MAP(CCMSOXNumericEdit, CCMSOXEdit)
	//{{AFX_MSG_MAP(CCMSOXNumericEdit)
	ON_WM_CTLCOLOR_REFLECT()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

///////////////////
// Constructor
CCMSOXNumericEdit::CCMSOXNumericEdit() : CCMSOXEdit()
{
	m_eNumericControlType = enmNumericControlType::Numeric;
	m_bNegativeValue = FALSE;

	m_clrTextNegative = m_clrText;

	m_bForceToUsePeriod = TRUE;

	// default values
	//
	m_nDecimalDigitCount = -1;
	m_chGroupSeparator = _T(',');
	m_nGroupLength = 3;
	m_chDecimalSeparator = _T('.');
	m_bShowLeadingZero = TRUE;
	m_nFractionalDigitCount = 2;
	m_sFormatNegative = _T("-1.1");
	m_sFormatPositive = _T("1.1");

	m_nDecimalDigitCountDefault = m_nDecimalDigitCount;
	m_chGroupSeparatorDefault = m_chGroupSeparator;
	m_nGroupLengthDefault = m_nGroupLength;
	m_chDecimalSeparatorDefault = m_chDecimalSeparator;
	m_bShowLeadingZeroDefault = m_bShowLeadingZero;
	m_nFractionalDigitCountDefault = m_nFractionalDigitCount;
	m_sFormatNegativeDefault = m_sFormatNegative;
	m_sFormatPositiveDefault = m_sFormatPositive;
	//
	//////////////////////

	m_bNoNegativeNumber = false;		//added for no neg number AES

	GetLocaleSettings();
}

BOOL CCMSOXNumericEdit::InitControl()
{
	if (!CCMSOXEdit::InitControl())
		return FALSE;

	return TRUE;
}

void CCMSOXNumericEdit::DeleteContents()
{
	CCMSOXEdit::DeleteContents();
	m_dValue = 0.0;
}

int CCMSOXNumericEdit::InsertAt(int nSelectionStart, TCHAR chNewChar)
{
	return TranslateSymbol(nSelectionStart, chNewChar, FALSE);
}

int CCMSOXNumericEdit::SetAt(int nSelectionStart, TCHAR chNewChar)
{
	return TranslateSymbol(nSelectionStart, chNewChar, TRUE);
}

int CCMSOXNumericEdit::DeleteRange(int& nSelectionStart, int& nSelectionEnd, BOOL bInsert)
{
	ASSERT(nSelectionStart >= 0);
	ASSERT(nSelectionStart <= nSelectionEnd);

	int nDeletedCount = 0;
	int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
	if (nDecimalDelimiterPos == -1 || nDecimalDelimiterPos < nSelectionStart ||
		nDecimalDelimiterPos > nSelectionEnd)
	{
		nDeletedCount = CCMSOXEdit::DeleteRange(nSelectionStart, nSelectionEnd);
		if (nDeletedCount > 0)
		{
			if (!bInsert)
				Validate();
		}
	}
	else
	{
		if (nDecimalDelimiterPos < nSelectionEnd)
		{
			int nPosition = nDecimalDelimiterPos + 1;
			nDeletedCount = CCMSOXEdit::DeleteRange(nPosition, nSelectionEnd);
		}
		if (nDecimalDelimiterPos > nSelectionStart)
		{
			nDeletedCount += CCMSOXEdit::DeleteRange(nSelectionStart,
				nDecimalDelimiterPos);
		}
		if (nDeletedCount > 0)
			Validate();
	}

	return nDeletedCount;
}

CString CCMSOXNumericEdit::GetInputData()const
{
	CString sInputData = CCMSOXEdit::GetInputData();
	if (GetGroupLength() > 0)
	{
#if _MFC_VER>0x0421
		sInputData.Remove(GetGroupSeparator());
#else
		RemoveCharFromString(sInputData, GetGroupSeparator());
#endif
	}
	return sInputData;
}

BOOL CCMSOXNumericEdit::IsInputData(int nPosition) const
{
	if (!CCMSOXEdit::IsInputData(nPosition))
		return FALSE;
	if (m_arrInputData[RPtoLP(nPosition)] == GetDecimalSeparator() ||
		m_arrInputData[RPtoLP(nPosition)] == GetGroupSeparator())
		return FALSE;
	return TRUE;
}

BOOL CCMSOXNumericEdit::GetLocaleSettings()
{
	int nLength;
	CGBLSystemInformation* si = CMS::GetSI();

	// Is this a Numeric Type Control?
	bool NTC = m_eNumericControlType == enmNumericControlType::Numeric;

	m_chDecimalSeparator = (NTC ? si->Localization.NumberDecimalSeparator : si->Localization.PercentDecimalSeparator).GetAt(0);

	m_chGroupSeparator = (NTC ? si->Localization.NumberGroupSeparator : si->Localization.PercentGroupSeparator).GetAt(0);
	m_chGroupSeparatorDefault = m_chGroupSeparator;

	m_nGroupLength = _tstoi((NTC ? si->Localization.CurrencyGroupSizes : si->Localization.PercentGroupSizes).GetAt(0));
	m_nGroupLengthDefault = m_nGroupLength;

	m_nFractionalDigitCount = NTC ? si->Localization.NumberDecimalDigits : si->Localization.PercentDecimalDigits;
	m_nFractionalDigitCountDefault = m_nFractionalDigitCount;

	m_sFormatPositive = NTC ? _T("1.1") : si->Localization.PercentPositiveTemplate;
	m_sFormatPositiveDefault = m_sFormatPositive;

	m_sFormatNegative = NTC ? si->Localization.NumberNegativeTemplate : si->Localization.PercentNegativeTemplate;
	m_sFormatNegativeDefault = m_sFormatNegative;

	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SDECIMAL, NULL, 0);
	if (nLength)
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SDECIMAL, &m_chDecimalSeparatorDefault, nLength);

	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_STHOUSAND, NULL, 0);
	if (nLength)
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_STHOUSAND, &m_chGroupSeparatorDefault, nLength);

	TCHAR* buffer;
	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_ILZERO, NULL, 0);
	if (nLength)
	{
		buffer = new TCHAR[(size_t)nLength];
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_ILZERO, (LPTSTR)buffer, nLength);
		m_bShowLeadingZeroDefault = (BOOL)_ttoi(buffer);
		delete[] buffer;
	}

	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SGROUPING, NULL, 0);
	if (nLength)
	{
		buffer = new TCHAR[(size_t)nLength];
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SGROUPING, (LPTSTR)buffer, nLength);
		CString sGrouping = buffer;
		int nPosition = sGrouping.Find(_T(";0"));
		if (nPosition != -1)
		{
			ASSERT(nPosition > 0);
			sGrouping = sGrouping.Left(nPosition);
			m_nGroupLengthDefault = _ttoi(sGrouping);
		}
		delete[] buffer;
	}

	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_IDIGITS, NULL, 0);
	if (nLength)
	{
		buffer = new TCHAR[(size_t)nLength];
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_IDIGITS, (LPTSTR)buffer, nLength);
		m_nFractionalDigitCountDefault = _ttoi(buffer);
		delete[] buffer;
	}

	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_INEGNUMBER, NULL, 0);
	if (nLength)
	{
		buffer = new TCHAR[(size_t)nLength];
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_INEGNUMBER, (LPTSTR)buffer, nLength);
		int nNegativeNumberFormatType = _ttoi(buffer);
		switch (nNegativeNumberFormatType)
		{
		case 0:
			m_sFormatNegativeDefault = _T("(1.1)");
			break;
		case 1:
			m_sFormatNegativeDefault = _T("-1.1");
			break;
		case 2:
			m_sFormatNegativeDefault = _T("- 1.1");
			break;
		case 3:
			m_sFormatNegativeDefault = _T("1.1-");
			break;
		case 4:
			m_sFormatNegativeDefault = _T("1.1 -");
			break;
		}
		delete[] buffer;
	}

	return TRUE;
}

int CCMSOXNumericEdit::FindSymbol(TCHAR chSymbol) const
{
	int nPosition = -1;
	for (int nIndex = 0; nIndex < m_arrInputData.GetSize(); nIndex++)
	{
		if (m_arrInputData[nIndex] == chSymbol)
		{
			nPosition = LPtoRP(nIndex);
			break;
		}
	}

	return nPosition;
}

int CCMSOXNumericEdit::ValidateInput()
{
	int nSymbolsBefore = (int)m_arrInputData.GetSize();

	BOOL bSetToNegative = FALSE;
	BOOL bDecimalSeparatorFound = FALSE;
	for (int nIndex = (int)(m_arrInputData.GetSize() - 1); nIndex >= 0; nIndex--)
	{
		if (!(m_arrInputData[nIndex] >= _T('0') && m_arrInputData[nIndex] <= _T('9')))
		{
			if (nIndex == 0 && m_arrInputData[nIndex] == _T('-'))
				bSetToNegative = TRUE;

			if (m_arrInputData[nIndex] == m_chDecimalSeparator)
			{
				if (!bDecimalSeparatorFound)
					bDecimalSeparatorFound = TRUE;
				else
					m_arrInputData.RemoveAt(nIndex);
			}
			else
				m_arrInputData.RemoveAt(nIndex);
		}
	}

	int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
	int nDecimalDigitsInserted = GetDecimalDigitsInserted();
	int nFractionalDigitsInserted = GetFractionalDigitsInserted();

	for (; m_arrInputData.GetSize() > 0;)
	{
		if (m_arrInputData[0] == _T('0') && nDecimalDigitsInserted > 1)
		{
			m_arrInputData.RemoveAt(0);
			nDecimalDigitsInserted--;
			if (nDecimalDelimiterPos != -1)
				nDecimalDelimiterPos--;
		}
		else
			break;
	}

	BOOL bUpdate = FALSE;

	int nFractionalOvertypedCount =
		nFractionalDigitsInserted - GetFractionalDigitCount();
	if (nFractionalOvertypedCount > 0)
	{
		for (int nIndex = 0; nIndex < nFractionalOvertypedCount; nIndex++)
			m_arrInputData.RemoveAt(m_arrInputData.GetSize() - 1);
		bUpdate = TRUE;
	}

	if (m_arrInputData.GetSize() > 0 && GetDecimalDigitCount() != -1)
	{
		if (m_arrInputData[0] != _T('0'))
		{
			int nDecimalOvertypedCount = nDecimalDigitsInserted - GetDecimalDigitCount();
			if (nDecimalOvertypedCount > 0)
			{
				for (int nIndex = 0; nIndex < nDecimalOvertypedCount; nIndex++)
				{
					m_arrInputData.RemoveAt(0);
					nDecimalDigitsInserted--;
					if (nDecimalDelimiterPos != -1)
						nDecimalDelimiterPos--;
				}
				bUpdate = TRUE;
			}
		}
		else
		{
			ASSERT(nDecimalDigitsInserted == 1);
		}
	}

	if (GetFractionalDigitCount() != 0)
	{
		if (nDecimalDelimiterPos == -1)
			m_arrInputData.InsertAt(m_arrInputData.GetSize(), GetDecimalSeparator());

		if (GetFractionalDigitCount() > nFractionalDigitsInserted)
		{
			for (int nIndex = nFractionalDigitsInserted;
				nIndex < GetFractionalDigitCount();
				nIndex++)
			{
				m_arrInputData.InsertAt(m_arrInputData.GetSize(), _T('0'));
			}
		}

		if (nDecimalDigitsInserted == 0 && GetShowLeadingZero())
			m_arrInputData.InsertAt(0, _T('0'));

		if (nDecimalDigitsInserted == 1 && !GetShowLeadingZero()
			&& m_arrInputData[0] == _T('0'))
		{
			m_arrInputData.RemoveAt(0);
			nDecimalDigitsInserted--;
			if (nDecimalDelimiterPos != -1)
				nDecimalDelimiterPos--;
		}
	}
	else
	{
		if (nDecimalDelimiterPos != -1)
		{
			m_arrInputData.RemoveAt(RPtoLP(nDecimalDelimiterPos));
			nDecimalDelimiterPos = -1;
		}

		if (nDecimalDigitsInserted == 0 && GetShowLeadingZero())
			m_arrInputData.InsertAt(0, _T('0'));
	}

	if (GetGroupLength() > 0)
	{
		int nDecimalDelimiterPos = RPtoLP(FindSymbol(m_chDecimalSeparator));
		nDecimalDelimiterPos = (nDecimalDelimiterPos == -1) ?
			(int)m_arrInputData.GetSize() : nDecimalDelimiterPos;

		int nDigitsInRow = 0;
		for (int nIndex = nDecimalDelimiterPos - 1; nIndex >= 0; nIndex--)
		{
			if (nDigitsInRow == GetGroupLength())
			{
				if (m_arrInputData[nIndex] != GetGroupSeparator())
				{
					m_arrInputData.InsertAt(nIndex + 1, GetGroupSeparator());
					bUpdate = TRUE;
				}
				nDigitsInRow = 1;
			}
			else
			{
				if (m_arrInputData[nIndex] != GetGroupSeparator())
					nDigitsInRow++;
			}
		}
	}

	if (bSetToNegative)
		ChangeSign(bSetToNegative);
	else
		ChangeSign(IsNegativeValue());

	if (bUpdate)
		Update(-1);

	CString sInputData = GetInputData();
	if (GetGroupLength() > 0)
	{
#if _MFC_VER>0x0421
		sInputData.Remove(GetGroupSeparator());
		sInputData.Replace(GetDecimalSeparator(), _T('.'));
#else
		RemoveCharFromString(sInputData, GetGroupSeparator());
		ReplaceCharInString(sInputData, GetDecimalSeparator(), _T('.'));
#endif
	}
	TCHAR* pchStop;
	m_dValue = _tcstod(sInputData, &pchStop);
	if (IsNegativeValue())
		m_dValue *= -1;

	int nSymbolsAfter = (int)m_arrInputData.GetSize();

	return nSymbolsAfter - nSymbolsBefore;
}

int CCMSOXNumericEdit::ChangeSign(BOOL bNegative)
{
	//this is was added to no allow negative number for input. AES
	// DG 1-3603, 1-3604, 5/8/2003, uncommented line below.
	m_bNegativeValue = bNegative;   //commented out aes

	if (m_bNoNegativeNumber)
	{
		m_bNegativeValue = false;
	}
	else
	{
		m_bNegativeValue = bNegative;
	}

	CString sMask = GetMask();
	int nPosInputData = sMask.Find(CMS_OXEDITABLETEXT_SYMBOL);
	CString sLeftLiterals = (nPosInputData > 0 ? sMask.Left(nPosInputData) : _T(""));
	CString sRightLiterals = (nPosInputData == -1 ?
		_T("") : sMask.Mid(nPosInputData + 1));

	int nLeftLiteralsBefore = (int)m_arrLeftLiterals.GetSize();

	m_arrLeftLiterals.RemoveAll();
	m_arrRightLiterals.RemoveAll();

	int nIndex; // begbert 02-15-2006 VS8: pulled loop counter out of loop scope for later use.
	for (nIndex = 0; nIndex < sLeftLiterals.GetLength(); nIndex++)
	{
		m_arrLeftLiterals.InsertAt(m_arrLeftLiterals.GetSize(),
			sLeftLiterals[nIndex]);
	}

	if (m_bNegativeValue)
	{
		int nPosInNegative = m_sFormatNegative.Find(CMS_OXNUMERICVALUE_PLACEHOLDER);
		CString sLeftNegativeLiterals = (nPosInNegative > 0 ?
			m_sFormatNegative.Left(nPosInNegative) : _T(""));
		CString sRightNegativeLiterals = (nPosInNegative == -1 ?
			_T("") : m_sFormatNegative.Mid(nPosInNegative +
				CMS_OXNUMERICVALUE_PLACEHOLDER_LENGTH));

		for (nIndex = 0; nIndex < sLeftNegativeLiterals.GetLength(); nIndex++)
		{
			m_arrLeftLiterals.InsertAt(m_arrLeftLiterals.GetSize(),
				sLeftNegativeLiterals[nIndex]);
		}
		for (nIndex = 0; nIndex < sRightNegativeLiterals.GetLength(); nIndex++)
		{
			m_arrRightLiterals.InsertAt(m_arrRightLiterals.GetSize(),
				sRightNegativeLiterals[nIndex]);
		}
	}
	else
	{
		int nPosInPositive = m_sFormatPositive.Find(CMS_OXNUMERICVALUE_PLACEHOLDER);
		CString sLeftPositiveLiterals = (nPosInPositive > 0 ?
			m_sFormatPositive.Left(nPosInPositive) : _T(""));
		CString sRightPositiveLiterals = (nPosInPositive == -1 ?
			_T("") : m_sFormatPositive.Mid(nPosInPositive +
				CMS_OXNUMERICVALUE_PLACEHOLDER_LENGTH));

		for (nIndex = 0; nIndex < sLeftPositiveLiterals.GetLength(); nIndex++)
		{
			m_arrLeftLiterals.InsertAt(m_arrLeftLiterals.GetSize(),
				sLeftPositiveLiterals[nIndex]);
		}
		for (nIndex = 0; nIndex < sRightPositiveLiterals.GetLength(); nIndex++)
		{
			m_arrRightLiterals.InsertAt(m_arrRightLiterals.GetSize(),
				sRightPositiveLiterals[nIndex]);
		}
	}

	for (nIndex = 0; nIndex < sRightLiterals.GetLength(); nIndex++)
	{
		m_arrRightLiterals.InsertAt(m_arrRightLiterals.GetSize(),
			sRightLiterals[nIndex]);
	}

	UpdateMask();

	Update(-1);

	if ((m_bNegativeValue && m_dValue >= 0) || (!m_bNegativeValue && m_dValue < 0))
		m_dValue *= -1;

	return (int)(m_arrLeftLiterals.GetSize() - nLeftLiteralsBefore);
}

BOOL CCMSOXNumericEdit::SetDecimalDigitCount(int nDecimalDigitCount)
{
	if (nDecimalDigitCount < -1)
	{
		TRACE(_T("CCMSOXNumericEdit::SetDecimalDigitCount: invalid decimal digit count has been specified\n"));
		return FALSE;
	}

	if (m_nDecimalDigitCount == nDecimalDigitCount)
		return TRUE;

	CString sInputData = GetInputData();
	m_nDecimalDigitCount = nDecimalDigitCount;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetDecimalSeparator(TCHAR chDecimalSeparator)
{
	if ((chDecimalSeparator >= _T('0') && chDecimalSeparator <= _T('9')) ||
		chDecimalSeparator == _T('-') || chDecimalSeparator == GetGroupSeparator() ||
		chDecimalSeparator == NULL)
	{
		TRACE(_T("CCMSOXNumericEdit::SetDecimalSeparator: invalid decimal separator has been specified\n"));
		return FALSE;
	}

	int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
	m_chDecimalSeparator = chDecimalSeparator;
	if (nDecimalDelimiterPos != -1)
	{
		m_arrInputData.SetAt(RPtoLP(nDecimalDelimiterPos), chDecimalSeparator);
		Update(-1);
	}

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetFractionalDigitCount(int nFractionalDigitCount)
{
	if (nFractionalDigitCount < 0)
	{
		TRACE(_T("CCMSOXNumericEdit::SetFractionalDigitCount: invalid fractional digit count has been specified\n"));
		return FALSE;
	}

	if (m_nFractionalDigitCount == nFractionalDigitCount)
		return TRUE;

	CString sInputData = GetInputData();
	m_nFractionalDigitCount = nFractionalDigitCount;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetGroupLength(int nGroupLength)
{
	if (nGroupLength < 0)
	{
		TRACE(_T("CCMSOXNumericEdit::SetGroupLength: invalid group length has been specified\n"));
		return FALSE;
	}

	if (m_nGroupLength == nGroupLength)
		return TRUE;

	CString sInputData = GetInputData();
	m_nGroupLength = nGroupLength;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetGroupSeparator(TCHAR chGroupSeparator)
{
	if ((chGroupSeparator >= _T('0') && chGroupSeparator <= _T('9')) ||
		chGroupSeparator == _T('-') || chGroupSeparator == GetDecimalSeparator() ||
		chGroupSeparator == NULL)
	{
		TRACE(_T("CCMSOXNumericEdit::SetGroupSeparator: invalid group separator has been specified\n"));
		return FALSE;
	}

	if (m_chGroupSeparator == chGroupSeparator)
		return TRUE;

	CString sInputData = GetInputData();
	m_chGroupSeparator = chGroupSeparator;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetNegativeFormat(LPCTSTR lpszFormatNegative)
{
	ASSERT(lpszFormatNegative != NULL);

	CString sNegativeFormat = lpszFormatNegative;
	if (sNegativeFormat.Find(CMS_OXNUMERICVALUE_PLACEHOLDER) == -1)
	{
		TRACE(_T("CCMSOXNumericEdit::SetNegativeFormat: invalid format for displaying negative value has been specified\n"));
		return FALSE;
	}

	m_sFormatNegative = sNegativeFormat;
	ChangeSign(IsNegativeValue());

	return TRUE;
}

BOOL CCMSOXNumericEdit::SetPositiveFormat(LPCTSTR lpszFormatPositive)
{
	ASSERT(lpszFormatPositive != NULL);

	CString sPositiveFormat = lpszFormatPositive;
	if (sPositiveFormat.Find(CMS_OXNUMERICVALUE_PLACEHOLDER) == -1)
	{
		TRACE(_T("CCMSOXNumericEdit::SetPositiveFormat: invalid format for displaying positive value has been specified\n"));
		return FALSE;
	}

	m_sFormatPositive = sPositiveFormat;
	ChangeSign(IsNegativeValue());

	return TRUE;
}

//PGP(05/21/2004) - I have kept the function SetValue commented
//below. Due to the incompatibilities between fcvt and CString::Format,
//this function is almost a rewrite of SetValue to keep the
//previous logic intact and work with Format.
BOOL CCMSOXNumericEdit::SetValue(double dValue)
{
	m_dValue = dValue;
	m_bNegativeValue = (m_dValue < 0 ? TRUE : FALSE);
	BOOL bSetNegative = m_bNegativeValue;

	CString szBuffer, szFormat;
	szFormat.Format(_T("%%.%df"), GetFractionalDigitCount());
	szBuffer.Format(szFormat, m_dValue);

	//Replace decimal char with the overridden decimal char here.
	TCHAR chDecimalSeparator(46);
	szBuffer.Replace(chDecimalSeparator, m_chDecimalSeparator);

	EmptyData(TRUE);
	VERIFY(SetInputData(szBuffer));

	ChangeSign(bSetNegative);

	return TRUE;
}

void CCMSOXNumericEdit::SetShowLeadingZero(BOOL bShowLeadingZero)
{
	if (m_bShowLeadingZero == bShowLeadingZero)
	{
		return;
	}

	CString sInputData = GetInputData();
	m_bShowLeadingZero = bShowLeadingZero;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return;
}

void CCMSOXNumericEdit::SetNegativeTextColor(COLORREF clrTextNegative,
	BOOL bRedraw/*=TRUE*/)
{
	if (m_clrTextNegative != clrTextNegative)
	{
		m_clrTextNegative = clrTextNegative;
		if (bRedraw && IsNegativeValue())
		{
			RedrawWindow();
		}
	}
}

int CCMSOXNumericEdit::TranslateSymbol(int nSelectionStart,
	TCHAR chNewChar, BOOL bReplaceExisting)
{
	if ((chNewChar >= _T('0') && chNewChar <= _T('9')) ||
		chNewChar == m_chDecimalSeparator || chNewChar == _T('-') ||
		(m_bForceToUsePeriod && chNewChar == _T('.')))
	{
		if (chNewChar == _T('-'))
		{
			nSelectionStart += ChangeSign(!IsNegativeValue()) - 1;
			return nSelectionStart;
		}

		if (chNewChar == m_chDecimalSeparator ||
			(m_bForceToUsePeriod && chNewChar == _T('.')))
		{
			if (GetFractionalDigitCount() == 0)
				return -1;
			int nPos = FindSymbol(m_chDecimalSeparator);
			if (nPos == -1)
			{
				nSelectionStart = (int)(m_arrLeftLiterals.GetSize() + m_arrInputData.GetSize());
				return CCMSOXEdit::InsertAt(nSelectionStart, chNewChar);
			}
			else
				return GetNextInputLocation(nPos);
		}

		if (m_arrInputData.GetSize() > 0 && chNewChar == _T('0') &&
			RPtoLP(nSelectionStart) == 0 && IsInputData(nSelectionStart))
		{
			if (bReplaceExisting)
			{
				m_arrInputData.RemoveAt(0);
				//ValidateInput();
				Validate();
				if (m_arrInputData[0] == _T('0') ||
					m_arrInputData[0] == GetDecimalSeparator())
				{
					return nSelectionStart;
				}
				else
				{
					return -1;
				}
			}
			else
			{
				return -1;
			}
		}

		if (m_arrInputData.GetSize() > 0 && RPtoLP(nSelectionStart) == 0)
		{
			if (bReplaceExisting && m_arrInputData[0] == GetDecimalSeparator())
			{
				return CCMSOXEdit::InsertAt(nSelectionStart, chNewChar);
			}
			else if (!bReplaceExisting && m_arrInputData[0] == _T('0'))
			{
				return CCMSOXEdit::SetAt(nSelectionStart, chNewChar);
			}
		}

		int nInsertedAtPos = -1;
		if (bReplaceExisting)
		{
			nInsertedAtPos = CCMSOXEdit::SetAt(nSelectionStart, chNewChar);
		}
		else
		{
			int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
			if (nDecimalDelimiterPos == -1 || nDecimalDelimiterPos >= nSelectionStart)
			{
				if (nDecimalDelimiterPos == -1 && GetDecimalDigitsInserted() == 1 &&
					m_arrInputData[0] == _T('0'))
				{
					nInsertedAtPos = CCMSOXEdit::SetAt(nSelectionStart - 1, chNewChar);
				}
				else if (GetDecimalDigitsInserted() < GetDecimalDigitCount() ||
					GetDecimalDigitCount() == -1)
				{
					nInsertedAtPos = CCMSOXEdit::InsertAt(nSelectionStart, chNewChar);
				}
				else
				{
					nInsertedAtPos = CCMSOXEdit::SetAt(nSelectionStart, chNewChar);
				}
			}
			else
			{
				if (GetFractionalDigitsInserted() < GetFractionalDigitCount())
				{
					nInsertedAtPos = CCMSOXEdit::InsertAt(nSelectionStart, chNewChar);
				}
				else
				{
					nInsertedAtPos = CCMSOXEdit::SetAt(nSelectionStart, chNewChar);
				}
			}
		}
		return nInsertedAtPos;
	}
	return -1;
}

int CCMSOXNumericEdit::GetDecimalDigitsInserted() const
{
	int nCount = 0;
	int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
	nDecimalDelimiterPos = (nDecimalDelimiterPos == -1 ?
		(int)m_arrInputData.GetSize() : RPtoLP(nDecimalDelimiterPos));
	for (int nIndex = 0; nIndex < nDecimalDelimiterPos; nIndex++)
	{
		if (m_arrInputData[nIndex] >= _T('0') && m_arrInputData[nIndex] <= _T('9'))
		{
			nCount++;
		}
	}
	return nCount;
}

int CCMSOXNumericEdit::GetFractionalDigitsInserted() const
{
	int nCount = 0;
	int nDecimalDelimiterPos = FindSymbol(GetDecimalSeparator());
	nDecimalDelimiterPos = (nDecimalDelimiterPos == -1 ?
		(int)m_arrInputData.GetSize() : RPtoLP(nDecimalDelimiterPos));
	for (int nIndex = nDecimalDelimiterPos + 1; nIndex < m_arrInputData.GetSize(); nIndex++)
	{
		if (m_arrInputData[nIndex] >= _T('0') && m_arrInputData[nIndex] <= _T('9'))
		{
			nCount++;
		}
	}
	return nCount;
}

//////////////////
// Handle reflected WM_CTLCOLOR to set custom control color and font.
//
HBRUSH CCMSOXNumericEdit::CtlColor(CDC* pDC, UINT nCtlColor)
{
	HBRUSH hBrush = CCMSOXEdit::CtlColor(pDC, nCtlColor);
	if (IsNegativeValue())
	{
		pDC->SetTextColor(GetNegativeTextColor());
	}
	return hBrush;
}

void CCMSOXNumericEdit::SetForceToUsePeriod(BOOL bForceToUsePeriod)
{
	CString sInputData = GetInputData();
	m_bNegativeValue = bForceToUsePeriod;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));
}

void CCMSOXNumericEdit::SetControlType(CCMSOXNumericEdit::enmNumericControlType eNumericControlType)
{
	if (m_eNumericControlType == eNumericControlType) return;
	CString sInputData = GetInputData();
	m_eNumericControlType = eNumericControlType;
	EmptyData(TRUE);
	GetLocaleSettings();
	VERIFY(SetInputData(sInputData));
}

// global:
void AFXAPI DDX_CMSOXNumericEdit(CDataExchange* pDX, int nIDC, double& dValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXNumericEdit* pEdit = (CCMSOXNumericEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXNumericEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		dValue = pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue(dValue);
	}
}

void AFXAPI DDX_CMSOXNumericEdit(CDataExchange* pDX, int nIDC, float& fValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXNumericEdit* pEdit = (CCMSOXNumericEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXNumericEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		fValue = (float)pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue((double)fValue);
	}
}

void AFXAPI DDX_CMSOXNumericEdit(CDataExchange* pDX, int nIDC, int& nValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXNumericEdit* pEdit = (CCMSOXNumericEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXNumericEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		nValue = (int)pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue((double)nValue);
	}
}

void AFXAPI DDX_CMSOXNumericEdit(CDataExchange* pDX, int nIDC, long& nValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXNumericEdit* pEdit = (CCMSOXNumericEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXNumericEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		nValue = (long)pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue((double)nValue);
	}
}

/////////////////////////////////////////////////////////////////////////////
////////////////
// CCMSOXCurrencyEdit implements a edit control which numeric values.
//
//////////////////////////////////////////////////
//////////////////////////////////////////////////

IMPLEMENT_DYNAMIC(CCMSOXCurrencyEdit, CCMSOXNumericEdit)

BEGIN_MESSAGE_MAP(CCMSOXCurrencyEdit, CCMSOXNumericEdit)
	//{{AFX_MSG_MAP(CCMSOXCurrencyEdit)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

///////////////////
// Constructor
CCMSOXCurrencyEdit::CCMSOXCurrencyEdit() : CCMSOXNumericEdit()
{
	//Init all to localization standards
	m_nDecimalDigitCount = -1;
	m_chGroupSeparator = _T(',');
	m_nGroupLength = 3;
	m_chDecimalSeparator = _T('.');
	m_bShowLeadingZero = TRUE;
	m_nFractionalDigitCount = 2;
	m_sFormatNegative = _T("($1.1)");
	m_sFormatPositive = _T("$1.1");
	m_sCurrency = _T("$");

	m_nDecimalDigitCountDefault = m_nDecimalDigitCount;
	m_chGroupSeparatorDefault = m_chGroupSeparator;
	m_nGroupLengthDefault = m_nGroupLength;
	m_chDecimalSeparatorDefault = m_chDecimalSeparator;
	m_bShowLeadingZeroDefault = m_bShowLeadingZero;
	m_nFractionalDigitCountDefault = m_nFractionalDigitCount;
	m_sFormatNegativeDefault = m_sFormatNegative;
	m_sFormatPositiveDefault = m_sFormatPositive;
	m_sCurrencyDefault = m_sCurrency;

	GetLocaleSettings();
}

BOOL CCMSOXCurrencyEdit::GetLocaleSettings()
{
	int nLength;
	BOOL bSetNewValue;

	CGBLSystemInformation* si = CGBLForm::GetSystemInformationPointer();

	m_chDecimalSeparator = si->Localization.CurrencyDecimalSeparator.GetAt(0);

	//PGP(05/21/2004) - Assign the locale decimal separator to the default variable.
	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SMONDECIMALSEP, NULL, 0);
	if (nLength)
	{
		CString sExisting(m_chDecimalSeparator);
		CString sDefault(m_chDecimalSeparatorDefault);
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SMONDECIMALSEP, &m_chDecimalSeparatorDefault, nLength);
	}

	m_chGroupSeparator = si->Localization.CurrencyGroupSeparator.GetAt(0);
	m_chGroupSeparatorDefault = m_chGroupSeparator;

	TCHAR* buffer;
	nLength = ::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_ILZERO, NULL, 0);
	if (nLength)
	{
		bSetNewValue = (m_bShowLeadingZero == m_bShowLeadingZeroDefault);
		buffer = new TCHAR[(size_t)nLength];
		::GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_ILZERO, (LPTSTR)buffer, nLength);
		m_bShowLeadingZeroDefault = (BOOL)_ttoi(buffer);
		delete[] buffer;
		if (bSetNewValue)
		{
			m_bShowLeadingZero = m_bShowLeadingZeroDefault;
		}
	}

	m_nGroupLength = _tstoi(si->Localization.CurrencyGroupSizes.GetAt(0));
	m_nGroupLengthDefault = m_nGroupLength;

	m_nFractionalDigitCount = si->Localization.CurrencyDecimalDigits;
	m_nFractionalDigitCountDefault = m_nFractionalDigitCount;

	m_sCurrency = si->Localization.CurrencySymbol;
	m_sCurrencyDefault = m_sCurrency;

	m_sFormatPositive = si->Localization.CurrencyPositiveTemplate;
	m_sFormatPositiveDefault = m_sFormatPositive;

	m_sFormatNegative = si->Localization.CurrencyNegativeTemplate;
	m_sFormatNegativeDefault = m_sFormatNegative;

	return TRUE;
}

BOOL CCMSOXCurrencyEdit::SetCurrencyName(LPCTSTR lpszCurrency)
{
	if (lpszCurrency == NULL)
		return FALSE;

	CString sCurrency = lpszCurrency;
	if (sCurrency.GetLength() == 0)
		return FALSE;

	CString sInputData = GetInputData();
	m_sCurrency = sCurrency;
	EmptyData(TRUE);
	VERIFY(SetInputData(sInputData));

	return TRUE;
}

BOOL CCMSOXCurrencyEdit::SetNegativeFormat(LPCTSTR lpszFormatNegative)
{
	ASSERT(lpszFormatNegative != NULL);

	CString sNegativeFormat = lpszFormatNegative;
	if (sNegativeFormat.Find(CMS_OXNUMERICVALUE_PLACEHOLDER) == -1 ||
		sNegativeFormat.Find(_T("$")) == -1)
	{
		TRACE(_T("CCMSOXCurrencyEdit::SetNegativeFormat: invalid format for displaying negative value has been specified\n"));
		return FALSE;
	}

	return CCMSOXNumericEdit::SetNegativeFormat(lpszFormatNegative);
}

BOOL CCMSOXCurrencyEdit::SetPositiveFormat(LPCTSTR lpszFormatPositive)
{
	ASSERT(lpszFormatPositive != NULL);

	CString sPositiveFormat = lpszFormatPositive;
	if (sPositiveFormat.Find(CMS_OXNUMERICVALUE_PLACEHOLDER) == -1 ||
		sPositiveFormat.Find(_T("$")) == -1)
	{
		TRACE(_T("CCMSOXCurrencyEdit::SetPositiveFormat: invalid format for displaying positive value has been specified\n"));
		return FALSE;
	}

	return CCMSOXNumericEdit::SetPositiveFormat(lpszFormatPositive);
}

void CCMSOXCurrencyEdit::UpdateMask()
{
	CCMSOXNumericEdit::UpdateMask();

	CString sCurrency = GetCurrencyName();
	ASSERT(sCurrency.GetLength() > 0);

	CString sFormat = (IsNegativeValue() ? GetNegativeFormat() : GetPositiveFormat());
	int nPosCurrency = sFormat.Find(CMS_OXCURRENCY_SYMBOL);
	ASSERT(nPosCurrency != -1);
	int nPosValue = sFormat.Find(CMS_OXNUMERICVALUE_PLACEHOLDER);
	ASSERT(nPosValue != -1);

	CString sMask = GetMask();
	int nPosInputData = sMask.Find(CMS_OXEDITABLETEXT_SYMBOL);

	if (nPosCurrency < nPosValue)
	{
		CString sLeftLiterals = (nPosInputData == -1 ? _T("") : sMask.Left(nPosInputData));
		ASSERT(m_arrLeftLiterals[sLeftLiterals.GetLength() + nPosCurrency] ==
			CMS_OXCURRENCY_SYMBOL);
		m_arrLeftLiterals.RemoveAt(sLeftLiterals.GetLength() + nPosCurrency);
		for (int nIndex = 0; nIndex < sCurrency.GetLength(); nIndex++)
		{
			m_arrLeftLiterals.InsertAt(sLeftLiterals.GetLength() +
				nPosCurrency + nIndex, sCurrency[nIndex]);
		}
	}
	else
	{
		nPosCurrency -= nPosValue + CMS_OXNUMERICVALUE_PLACEHOLDER_LENGTH;
		CString sRightLiterals = (nPosInputData == -1 ? _T("") : sMask.Mid(nPosInputData + 1));
		ASSERT(m_arrRightLiterals[nPosCurrency] == CMS_OXCURRENCY_SYMBOL);
		m_arrRightLiterals.RemoveAt(nPosCurrency);
		for (int nIndex = 0; nIndex < sCurrency.GetLength(); nIndex++)
		{
			m_arrRightLiterals.InsertAt(nPosCurrency + nIndex, sCurrency[nIndex]);
		}
	}
}

// global:
void AFXAPI DDX_CMSOXCurrencyEdit(CDataExchange* pDX, int nIDC, CString& szValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXCurrencyEdit* pEdit = (CCMSOXCurrencyEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXCurrencyEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		szValue.Format(_T("%f"), pEdit->GetValue());
	}
	else
	{
		// set data
		if (szValue.Find(pEdit->m_sCurrency) == -1)
		{
			double 	dValue = _tstof(szValue);
			pEdit->SetValue(dValue);
		}
		else
		{
			pEdit->SetWindowText(szValue);
		}
	}

}

void AFXAPI DDX_CMSOXCurrencyEdit(CDataExchange* pDX, int nIDC, double& dValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXCurrencyEdit* pEdit = (CCMSOXCurrencyEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXCurrencyEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		dValue = pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue(dValue);
	}
}

void AFXAPI DDX_CMSOXCurrencyEdit(CDataExchange* pDX, int nIDC, float& fValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXCurrencyEdit* pEdit = (CCMSOXCurrencyEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXCurrencyEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		fValue = (float)pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue((double)fValue);
	}
}

void AFXAPI DDX_CMSOXCurrencyEdit(CDataExchange* pDX, int nIDC, int& nValue)
{
	// be sure that the control is a CCMSOXNumericEdit
	CCMSOXCurrencyEdit* pEdit = (CCMSOXCurrencyEdit*)pDX->m_pDlgWnd->GetDlgItem(nIDC);
	ASSERT(pEdit->IsKindOf(RUNTIME_CLASS(CCMSOXCurrencyEdit)));
	ASSERT_VALID(pEdit);
	if (pDX->m_bSaveAndValidate)
	{
		// retrieve data
		nValue = (int)pEdit->GetValue();
	}
	else
	{
		// set data
		pEdit->SetValue((double)nValue);
	}
}

///////////////////////////////////////////////////////////////////////////////
int CCMSOXEdit::Validate()
{
	static CString sFullText;
	int nRet = ValidateInput();

	CString sNewText = GetInputData();
	if ((::IsWindow(m_hWnd)) && (UINT)sNewText.GetLength() > GetLimitText())
	{
		INT_PTR n; // begbert 02-15-2006 VS8: pulled loop counter out of loop scope for later use.
		for (n = 0; n < (INT_PTR)sFullText.GetLength(); n++)
			m_arrInputData.SetAtGrow(n, sFullText.GetAt((int)n));
		m_arrInputData.SetAtGrow(n, NULL);
	}
	sFullText = CCMSOXEdit::GetInputData();
	return nRet;
}

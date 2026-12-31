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
#pragma once

#include "..\cmsdll\ICMSGrid.h"
#include "..\cmsdll\cmscontrolsubjectobserver.h"
#include "..\gblforms\CMSFocusManager.h"
#include "..\gblforms\GridComboBox.h"
#include "..\GBLForms\CMSDateCtrl.h"
#include "..\GBLForms\AccountControl.h"
#include "..\GBLForms\LookupButton.h"
#include "..\gblforms\ICMSGridAutoFillEdit.h"
#include "..\gblforms\CMSGridAutoFillEdit.h"
#include "..\gblforms\CMSGridNumericLookup.h"
#include "..\gblforms\CMSGridCtrlHelper.h"

 //PGP(06/19/2003)
 //Rely on C++ destructors to automatically set cell and redraw cell
 //when falling out of scope.
 //Note: Do not make member variables of this type.(grid ptr might not be valid)
 //Just a helper, use responsibly.
 //Eg: for code like					Use:
 //CUGCell clsCell ;					CUGSmartCell clsCell(COL, ROW, this/*must be ptr to grid*/) ;
 //GetCell(COL, ROW, &clsCell) ;		//constructor takes enough arguments to call GetCell.
 //clsCell.SetText("xxx") ;			clsCell.SetText("xxx") ;//use member fns from CUGCell.
 //SetCell(COL, ROW, &clsCell) ;		//Called when object destructs.
 //RedrawCell(COL, ROW) ;			//called when object destructs.
class CUGSmartCell : public CUGCell
{
public:
	CUGSmartCell(int nCol, long lRow, CUGCtrl* pGrid)
	{
		m_nCol = nCol;
		m_lRow = lRow;
		m_pGrid = pGrid;
		pGrid->GetCell(m_nCol, m_lRow, this);
	}
	~CUGSmartCell()
	{
		if (m_pGrid)
		{
			m_pGrid->SetCell(m_nCol, m_lRow, this);
			m_pGrid->RedrawCell(m_nCol, m_lRow);
		}
	}
public:
	int m_nCol;
	long m_lRow;
	CUGCtrl* m_pGrid;
};

//Peter Ringering - 10/30/2003 - 1-8590 - Subclassed CUGGrid to prevent the grid focus from moving when the mouse is dragged.
class __declspec(dllexport) CCMSUGGridHelper : public CUGGrid
{
	DECLARE_DYNAMIC(CCMSUGGridHelper);
public:
	CCMSUGGridHelper();
	~CCMSUGGridHelper();
	bool IsMouseActivating() const { return m_bMouseActivating; }
protected:
	bool m_bMouseActivating;
protected:
	afx_msg int OnMouseActivate(CWnd* pDesktopWnd, UINT unHitTest, UINT message);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	afx_msg void OnKeyDown(UINT nChar, UINT nRepCnt, UINT nFlags);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	DECLARE_MESSAGE_MAP()

	//PTR.03.08.2005 - Debugging purposes only right now.
	virtual LRESULT WindowProc(UINT message, WPARAM wParam, LPARAM lParam);
};

//PTR.04.01.2005.1-16402 - Need to subclass masked edit for numeric masked edit.
class AFX_EXT_CLASS CCMSNumericMaskedEdit : public COXMaskedEdit
{
	DECLARE_DYNAMIC(CCMSNumericMaskedEdit);
public:
	CCMSNumericMaskedEdit(LPCTSTR pszMask = _T(""));
	~CCMSNumericMaskedEdit() {}

protected:
	afx_msg void OnChar(UINT nChar, UINT nRepCnt, UINT nFlags);
	afx_msg HBRUSH CtlColor(CDC* pDC, UINT nCtlColor);
	DECLARE_MESSAGE_MAP()

protected:
	int m_nFractionalCount;
	// color of text
	COLORREF m_clrText;
	// background color
	COLORREF m_clrBack;

public:
	const int GetFractionalDigitCount() const { return m_nFractionalCount; }
	void SetFractionalDigitCount(int nValue) { m_nFractionalCount = nValue; }
	void SetTextColor(COLORREF clrText, BOOL bRedraw = TRUE);
	void SetBkColor(COLORREF clrBack, BOOL bRedraw = TRUE);
	COLORREF GetTextColor() const { return m_clrText; }
	COLORREF GetBkColor() const { return m_clrBack; }

protected:
	void InvalidBeep();
};

//
class CCMSGridCtrlHelper;
class COXEdit;
class COXNumericEdit;
class COXCurrencyEdit;

class __declspec(dllexport) CCMSGrid
	: public CUGCtrl
	, public ICMSGrid
	, public CCMSFocusManager
	, public CCMSSubscriber<CCMSGrid>
	, public CCMSSubject
{
public:
	typedef GRDCOLPROPS COLPROPS;
	typedef GRDDATATOTEXT DATATOTEXT;
	typedef CGrdMapColumnInfo CMapColumnInfo;
	typedef CGrdMapDataToText CMapDataToText;

public:
	//Adjusts grid columns using fWidthPercent member in COLPROPS.
	void AdjustColumnsToFit();
	//Adjust rows so that grid has enough rows to fit the current page size.
	void AdjustRowsToFit();
	//Helper function to draw active / inactive header.
	void HighlightHeader(bool bFocus);
	//Does Window Handle exist in Validation Exclusion Map
	virtual bool IsInExclusionMap(HWND hWnd);
	//Add Window Handle to Validation Exclusion Map
	virtual void AddToExclusionMap(HWND hWnd);
	//Remove Window Handle from Validation Exclusion Map
	virtual void RemoveFromExclusionMap(HWND hWnd);
	//Add MaintFormView Buttons to exclusion map if they exist
	virtual void AddButtonsToExclusionMap();

	//Embedded control variables. Move to CtrlHelper and provide
	//access functions when possible. - too many derived classes access these public variables
	CGridComboBox* m_pCombobox;
	CCMSDateCtrl* m_pDatePickerCtrl;
	CAccountControl* m_pAccountControl;
	CAccountControl* m_pAccountControlNoFund;	// begbert 03-22-2011 1-35267 : added this
	CCMSWndProcPublisher2<COXEdit>* m_pStringEditControl;
	CCMSGridAutoFillEdit* m_pAutoFillEditControl;
	CCMSCurrencyEdit* m_pCurrencyEditControl;
	CCMSNumericEdit* m_pNumericEditControl;
	CCMSGridNumericLookup* m_pNumericLookupControl;
	CCMSGridCurrencyLookup* m_pGridCurrencyLookupControl;
	COXMaskedEdit* m_pStringMaskedEditControl;
	CCMSNumericMaskedEdit* m_pNumericMaskedEditControl;

	//specialized create functions for embedded controls.
	bool CreateComboBox(int nCol);
	bool CreateDatePickerCtrl(int nCol);
	bool CreateAccountControl(int nAccountCol);
	bool CreateAccountControlNoFund(int nAccountCol);	// begbert 03-22-2011 1-35267 : added this
	bool CreateAutoFillControl(int nCol, CEdit* pEdit);

	//manages embedded controls.
	CCMSGridCtrlHelper* m_pCtrlHelper;
	void LockCtrlsAndSetFocus();

protected:
	//Called by UGCtrl before a cell is set to datasource.
	void OnSetCell(int col, long row, CUGCell* cell);
	// Delete row.
	void DeleteGridRow(long lRow);
public:
	// ctr
	CCMSGrid();
	// dstr
	virtual ~CCMSGrid();

	//1-8475 AES Lookup pointer. It causes an error when the form are closing in a cascading closer.
	CLookup* m_pLookup;

	// Show or Hide Columns on the fly - mode = SW_SHOW or SW_NORMAL.
	void ShowColumn(__int32 n32Column, __int32 mode);
	//Return true if column is visible, false if not.
	bool IsColumnVisible(__int32 n32Column)const;
	// Change the column heading on the fly.
	void ChangeColumnHeading(__int32 n32Col, CString szHeadingText);

	void ResetHeaderToNoFocus();

	// the specific cell type for the CMS Account Control
	static const int CMSCELLDATA_ACCOUNTCONTROL = 10;
	// Setup grid.
	virtual void	OnSetup();

	//added formating of currency on the fly AES
	CString FormatToCurrencyString(int nCol, CString szNumberValue);
	// 7/11/03 Added Variable to detect if TAB key was pressed
	bool m_bTabKeyOn;
	int m_nNumberofListItems;
	void	ResetComboBox(CString szList);
	bool OnMessageCombo(int nMessage);
	virtual int GetMessage(int nMessage)
	{
		nMessage = 0; // compiler warning fix.
		return true;
	};

	//helper routines for navigation  PGP
	//
	// DTG, 12.12.2003, Made method virtual.
	//Starts a move to cell to the right of current cell

	//PTR.03.03.2005 - Kept virtual.  CCMSGridEntry will override all grid focus operations.
	virtual void			MoveToNextCell(int nNotifyCode = 0);
	//Starts a move to cell to the left of current cell.
	virtual void			MoveToPrevCell(int nNotifyCode = 0);
	void					MovePage(bool bUp);

	//PTR.03.04.2005 - New grid focus logic.  Only works if m_bGridEntry = true.  See .cpp file for more information.
	virtual void			Entry_MoveRight(int nNotifyCode, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove = true);
	virtual void			Entry_MoveLeft(int nNotifyCode, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove = true);
	bool					CanCellGetFocus(int nCol, long lRow, DWORD dwFlags);
	virtual void			Entry_MoveDownTo(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove = true);
	virtual void			Entry_MoveUpTo(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove = true);
	virtual void			Entry_MoveNearestInRow(int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove = true, bool bCheckUp = true);
	virtual DWORD			GetCellStyle(int nCol, long lRow);
	virtual long			GetTrueRowCount();
	virtual int				GetTrueColCount();
	virtual bool			AddNewRowAtEnd(long lOldRow, long lNewRow) { return true; }
	bool					CheckNewRow(long lOldRow, long lNewRow);
	virtual bool			CanLeaveRow(long lRow, int& nNewCol, bool* pbRowWasDeleted = NULL) { return true; }	// begbert 12-16-2009 1-33911 : Added bRowWasDeleted out parameter
	//PTR.03.23.2005 - This is sent by Entry_MoveDownTo and Entry_MoveUpTo when the user hits the
	//up/down arrow button and as a result is unable to get focus to the new row.  This gives a chance
	//for the new row to say "OK, you can't get focus to this row at nCurCol but instead set focus
	//to the returned column."
	virtual int				GetNoUpDownFocusCol(long lToRow, int nCurCol, long lCurRow) { return -1; }
	bool					CheckNoUpDownFocusCol(long lToRow, int nCurCol, long lCurRow, int& nNewCol, long& lNewRow, bool bMove);
	bool					CheckLeaveRow(long lCurRow, int& nNewCol, long& lNewRow, bool bMove, bool* pbRowWasDeleted = NULL);	// begbert 12-16-2009 1-33911 : Added bRowWasDeleted out parameter
	void					GotoTopLeftCell();
	void					Entry_GoRight(int nCurCol, long lCurRow);
	void					Entry_GoLeft(int nCurCol, long lCurRow);
	void					Entry_GoDown(int nCurCol, long lCurRow);
	void					Entry_GoUp(int nCurCol, long lCurRow);
	int						GetNextMoveableCol(int nCurCol, long lCurRow, DWORD dwFlags);
	int						GetPrevMoveableCol(int nCurCol, long lCurRow, DWORD dwFlags);

	//Moves the current column in the given direction
	//so that it skips columns in which OnCanMove returns false.
	int						MoveCurrentColEx(int nFlag);
	//Moves the current row in the given direction
	//so that it skips columns in which OnCanMove returns false.
	int						MoveCurrentRowEx(int nFlag);
	//Does the actual move to column
	int						DoMoveToCol(int nCol, bool bMoveRight);
	//Does the actual move to row
	int						DoMoveToRow(long nRow, bool bMoveDown);
	//Find a column that is okay to move to.
	int						FindMoveableCol(long lRow, bool bStartFromLeftMost);
	// ?
	int						m_nHeaders;

	//end helper routines for navigation

	// routines responsible for editing
	// On key press down event
	virtual	void			OnCharDown(UINT* vcKey, BOOL processed);
	// On key press down event
	virtual void			OnKeyDown(UINT* vcKey, BOOL processed);
	// Start editing event.
	virtual int				OnEditStart(int nCol, long row, CWnd** edit);
	// Verify key strokes event.
	virtual int				OnEditVerify(int col, long row, CWnd* edit, UINT* vcKey);
	// Finish editing event
	virtual int				OnEditFinish(int col, long row, CWnd* edit, LPCTSTR string, BOOL cancelFlag);
	// Continue editing event
	virtual int				OnEditContinue(int oldcol, long oldrow, int* newcol, long* newrow);
	// ?  event
	virtual void			OnKillFocus(int section);
	// set focus event
	virtual void			OnSetFocus(int section);
	// Cell change event
	virtual void			OnCellChange(int oldcol, int newcol, long oldrow, long newrow);
	// ?
	virtual void			OnDrawFocusRect(CDC* dc, RECT* rect);
	// Can move event
	virtual int				OnCanMove(int oldcol, long oldrow, int newcol, long newrow);
	// Key up event
	virtual void			OnKeyUp(UINT* vcKey, BOOL processed);
	// Move to cell event
	virtual void			MoveToCell(UINT* vcKey = NULL);
	// Row change event
	virtual void			OnRowChange(long oldrow, long newrow);
	// ?
	virtual	void			KillFocus();
	// set dirty column flags
	virtual void			SetDirtyColumn(long row);
	// Cell type notify event
	virtual int				OnCellTypeNotify(long ID, int col, long row, long msg, long param);
	virtual void			OnColSizing(int col, int* width);
	virtual void			OnColSized(int col, int* width);
	virtual void			InitColumn_RowProperties(long lRow);

	bool						HasLookup(void) const { return m_bHasLookup; }
	void						HasLookup(bool bHasLookup) { m_bHasLookup = bHasLookup; }
	virtual void			FetchRecordFromLookup(void);
	virtual void			OnSetCellText(int nCol, long lRow, LPCTSTR lpszText);

	//virtual int		OnCellTypeNotify(long ID, int col,long row, long msg, long param);

	bool					InitPropertiesToAllCell();
	bool					InitPropertiesToRow(long lRow);
	bool					InitPropertiesToColumn(int nCol);
	virtual bool			InitPropertiesToCell(int nCol, long lRow);

	void put_EditMode(bool bolMode) { m_bGridEditMode = bolMode; }
	bool get_EditMode(void) const { return m_bGridEditMode; }

	void put_ShowControl(bool bolShow) { m_bGridShowCtrl = bolShow; }
	bool get_ShowControl(void) const { return m_bGridShowCtrl; }

	__declspec(property(get = get_EditMode, put = put_EditMode))			bool	m_bEditMode;
	__declspec(property(get = get_ShowControl, put = put_ShowControl))		bool	m_bShowCtrl;

	//column properties
	//
	// shift key flag
	bool m_bShiftKey;

	// Column properties object
	COLPROPS				m_pMyProps, colprops;
	// CMap - typedef.
	typedef CMap<CString, LPCTSTR, COLPROPS, COLPROPS> CMapColumnInfo;
	// CMap object.
	CMapColumnInfo			m_mapcolumninfo;

	// using CMS edit class
	// numeric edit
	CCMSOXNumericEdit* m_pNumEdit;
	// character edit
	CCMSOXEdit* m_pCharEdit;
	// currency edit
	CCMSOXCurrencyEdit* m_pCurEdit;
	// window to put the account control in - UGCell derives from CObject
	CCMSOXEdit* m_pACWindow;
	CCMSUGGridHelper* m_pclsUGGridHelper;	//Peter Ringering - 10/30/2003 - 1-8590
	//CWnd* m_pACWindow;	// window to put the account control in - UGCell derives from CObject

	// Data 2 text object
	DATATOTEXT				m_datatotext, datatotext;
	// CMap - data to text - typedef
	typedef CMap<CString, LPCTSTR, DATATOTEXT, DATATOTEXT> CMapDataToText;
	// Data to text - CMap object.
	CMapDataToText			m_MapDataToText;
	// variables to manage the column information
	void					SetDataToText(CString szID, CString szData, CString szText);
	//CMapColumnInfo	&map;

	// ID string
	CString					m_szID;
	// Order columns string array
	CArray<CString, CString> m_arOrderedColumns;

	//CArray			<CString, CString>	&ptArray;

	// max columns
	int						m_nMaxCols;

	// Set for the number of row in grid+
	int						m_nRows;
	//set for the number of column in grid.
	int						m_nCols;
	//The section is for the row highlight, default cell is white and font is black.
	bool					m_bHighlightRow;
	// private member negative flag.
	bool					bNeg;
	//This set the grid to view.
	bool					m_CanView;
	//This set the grid to edit mode;
	bool					m_bGridEditMode;
	//EK 12/23/03 - This allows the grid to open controls when not in edit mode;
	bool					m_bGridShowCtrl;
	//This a variable to help with scrolling if the first column is not 0 then use this member.
	int						m_nFirstViewableCol;
	//set the to draw rec around the cell
	bool					m_bDrawRec;
	//Editing an cell;
	bool					m_bEditCell;
	//set to disable the tab button
	bool					m_bDisableTab;
	//used to turn off the horizontal lines in the grid
	bool					m_bNoHorizontalLines;
	//This the cell in which you would like to start clearing
	CString					m_szStartClear;
	//Set when the cell has been data changed or added AES
	bool					m_bDirtyCell;
	//use to set if the row is delete when the delete key is pressed AES
	bool					m_bDeleteRow;
	//Peter Ringering - 05/26/2004 - use to set if a row is to be inserted.
	bool					m_bInsertRow;
	// pointer to the dirty flag in the parent, or the Activity buttons if attached
	bool* m_pbParentDirty;

	// allow text color change for kill focus.
	bool					m_bKeepColor;
	bool					m_bHasLookup;

	// temporary account number
	CString					m_szTempAcctNumber;

	//bool    m_bNewAccount;			// the account control is editing a new account

	// the account control is done and the account number is ready to be used
	bool					m_bAccountReady;
	//Used to not use negative number in the grids
	bool					m_bNoNegativeNumber;

	// Create currency edit box
	bool					CreateCurrencyEdit(void);
	// Create number edit box?
	bool					CreateNumberEdit(void);
	// Create character edit box.
	bool					CreateCharEdit(void);

	// conditions are ok for exiting to the right
	bool					m_bOkToExitRight;
	// conditions are ok for exiting to the left
	bool					m_bOkToExitLeft;

	// InTimeTec: 10/18/2013: HS: Bug 610:D_AR - AR Enter Payments/Adjustments grid shows incorrect amount when using up arrow
	// Added two new flags to make possible hiding the embedded control if we are deleting the last row
	bool					m_bDeletingLastRow;
	bool					m_bHideLastVisibleControl;
	// InTimeTec: End

	// begbert 03-13-2014 PBI 18004 : Exposed the ability to disable the date drop down calendar functionality
	bool					m_bShowDateCtrlDropDowns;

	// begbert 03-28-2014 Bug 18571 : Prevents dates in the grid from displaying validation messages
	bool					m_bBlockDateCtrlValidationMessage;

	//
	virtual BOOL			PreTranslateMessage(MSG* pMsg);

	bool					m_bLeftClick;
	CString					m_szWindowText;
	void					ComboTextToCell(int Col, long Row);
	void					CellTextToCombo(int Col, long Row);
	bool					m_bCMBAttached;

	//JKC - Needed for DatePicker control
	void					DPTextToCell(int Col, long Row);
	void					CellTextToDP(int Col, long Row);

	bool	m_bEscKeyAllowed;
	LRESULT OnEscKey(WPARAM wParam, LPARAM lParam);
	void AssignAutoFillConfigurationData(int nCol, CCMSGridAutoFillEdit& clsGridAutoFill);
	void BlockGridCtrlHelperGetSetData(BOOL bolBlock = TRUE) { if (m_pCtrlHelper) m_pCtrlHelper->BlockGetSetData(bolBlock); }
	BOOL IsGridCtrlHelperGetSetDataBlocked(void) const { if (m_pCtrlHelper) return m_pCtrlHelper->IsGetSetDataBlocked(); else  return FALSE; }
	//PTR.03.01.2005 - Need to know when a combo selection changes.  I'm not using OnEditFinish because
	//it could cause problems with other grids and create a lot of new errors.  Return false if we want to
	//not allow the user to leave the cell.
	virtual BOOL OnComboFinish(int col, long row, CWnd* pCombo, int& nSelection, const CString& szText) { return TRUE; }
	bool GetDoOnComboFinish() const { return m_bOnComboFinish; }
	//PTR.07.19.2005.1-18802 - Need a separate OnEditFinish for masked edits so we get the formatted and unformatted values
	//at the same time.
	virtual BOOL OnMaskedEditFinish(int col, long row, CWnd* pEdit, const CString& szFormattedText, const CString& szUnformattedData, BOOL cancelFlag) { return TRUE; }
	//Must Override this if you are using masked edits in the grid.  What's coming from QuickGetText is the
	//formatted value.  We need to set the cell control's input data instead of window text.
	virtual CString GetMaskedEditData(int col, long row) { ASSERT(FALSE); return _T(""); }

	// InTimeTec: 10/18/2013: HS: Bug 610:D_AR - AR Enter Payments/Adjustments grid shows incorrect amount when using up arrow
	virtual bool IsVScrollVisible() { return false; }
	// InTimeTec: End

	// InTimeTec: 10/31/2013 : HS : Bug 9608: DEV_CT_Custom Options tab, Module Preferences form, Location/File Name field focus not moving using mouse click on next detail line
	bool			m_bPreventTabOut;

	bool EmbeddedInitDone() const { return m_bEmbeddedInitDone; }	// begbert 10-31-2017 PBI 36450 : Added this, because I needed to know.
	//InTimeTec: End
protected:
	CString	m_szField;
	CString m_szCtrlSetText;

	bool  m_bButtonsAddedToExclusion;
	//Window Focus change exclusion map
	CMap <HWND, HWND, HWND, HWND>  m_mapValidationExclusion;

	//{{AFX_MSG(CGRDTAXCODEDETAIL)
	afx_msg void			OnVScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	afx_msg void			OnHScroll(UINT nSBCode, UINT nPos, CScrollBar* pScrollBar);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
	afx_msg LRESULT			OnCanDeleteRow(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnGetContextMenu(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnContextMenuCommand(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnGetICMSGrid(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnCMS_THClicked(WPARAM wParam, LPARAM lParam);	//PTR.03.11.2005
	afx_msg LRESULT			OnCMS_Invalidate(WPARAM wParam, LPARAM lParam);	//PTR.04.06.2005.1-16554
	afx_msg LRESULT			OnGotoCell(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnListItemChecked(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnListItemsSelected(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT			OnListItemsFilter(WPARAM wParam, LPARAM lParam);

	virtual bool			HandleCtrlNotification(UINT unCode);
	virtual BOOL			OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult);
	CGBLSystemInformation* si;					// Global System Information
	//flag to indicate if grid is included as one control in tab order.
	//false by default. When turned on, tab key within grid would set focus to
	//the next control in tab order instead of moving to the next available cell within grid.
	//PGP(07/02/2004) as part of fixing UT-2631
	bool					m_bDisableTabWithinGrid;
	//Indicates that a one time initialize on embedded controls is done.
	bool					m_bEmbeddedInitDone;
	//Flag to indicate if grid has focus at the moment.
	bool					m_bHasFocus;
	// first time flag
	bool					m_bFirstTimeFocus;
	//
	INT32					m_nSkipRowLevel;
	bool					m_bolColSizing;
	int						m_intColSizingCol;
	long					m_lngColSizingRow;
	void					ResetHasFocus() { m_bHasFocus = false; }

	//override to listen to a true setfocus event from grid. PGP(12/23/2003)
	virtual void NotifySetFocus();
	//override to listen to a true killfocus event from grid. PGP(12/23/2003)
	virtual void NotifyKillFocus();
	//override to listen to a callback from grid before delete row.
	virtual void OnDeleteRow(long lRow);
	//Peter Ringering - 05/26/2004 - Insert a row override and get menu override.
	virtual void OnInsertRow(long lRow);
	virtual void GetContextMenu(CMenu*, long, int) {}
	virtual int OnCMSMenuCommand(int, long, int) { return 0; }
	virtual BOOL OnCtrlCharDown(UINT, long, int) { return TRUE; }
	virtual BOOL OnCtrlKeyDown(UINT, long, int) { return TRUE; }

	virtual void OnRClicked(int col, long row, int updn, RECT* rect, POINT* point, BOOL processed);
	void OnGridContextMenu(LPPOINT lpPoint = NULL);
	void OnCommandDeleteRow();
	LRESULT OnEmbeddedCharDown(WPARAM wParam, LPARAM lParam);
	LRESULT OnEmbeddedKeyDown(WPARAM wParam, LPARAM lParam);
	//Message handler to underline column headings on lookup enabled columns.
	LRESULT OnUnderLineColHeading(WPARAM wParam, LPARAM lParam);

	virtual void ResetGrid();
	virtual void OnRowFill(long lRow) {}
	virtual long GetValidRowCount();

	void ResetHeader();
	//Peter Ringering - 12/27/2004 - Called every time an embedded control is initialized.
	//If this returns true, then that means the derived grid initialized the custom
	//control and this class doesn't need to do anything.
	virtual BOOL OnInitEmbeddedCtrl(int nColIndex) { return FALSE; }
	//PTR.03.11.2005 - See .cpp for more information.
	void GetTHColor(DWORD dwStyle, COLORREF& clsBackColor, COLORREF& clsTextColor, CPen*& pBorderColor);

	int Scale(int);
	double GetDPI();

	// attributes
	//PTR.03.01.2005
	bool					m_bOnComboFinish;
	//PTR.03.03.2005 - Is OnCanMove being called by a non-Dundas class?
	bool					m_bCMSOnCanMove;
	//PTR.03.03.2005 - Is this a CCMSGridEntry type class?
	bool					m_bCMSGridEntry;
	//PTR.04.26.2005.1-16392 - Instead of breaking all the grids, I'm putting in this
	//property.  If this is true, then decimal count for currency edits always equals
	//m_pMyProps.nFractionalDigitCount.  Else do what grid has been doing all along.
	bool m_bCurrencyFractionalCount;
	CWnd* m_pFocusEditControl;
	COXMaskedEdit			m_txtMasker;		//PTR.07.19.2005.1-18802

private:
	double					m_dpi;
	//
	void SkipDisabledRows(UINT* vcKey, int col, long row);

	//flag to check if focus has already been in a cell (to delay edit start by mouse click)PGP
	bool					m_bStartEditOnLClick;
	// dummy dirty flag
	bool					m_bDummyDirty;
	// flag the attachment of the account control since we multi-pass OnStartEdit
	bool					m_bAttached;
	// retain the column of the account control since it may change during account number edit - the row stays the same
	int						m_nAcctCtrlCol;
	// retain the row of the account control since it may change during account number edit
	long					m_lAcctCtrlRow;
	// ?
	void					EventTrace(CString szParam);

	//Functions optimized for performance.. There are extra parameters passed in as references,
	//those are to avoid construction and destruction of objects when called in a loop.
	void					FormatForGridCell(const CString& szSource, CString& szResult, const COLPROPS& clsProps);
	void					SetCellValue(CUGCell& cell, long lRow, const COLPROPS& clsColProps, const CString& szText, CString& szConverted);
	void					GetCellValue(long lRow, const COLPROPS& colprops, CString& szText);
	void					RemoveTranslation(const COLPROPS& clsProps, CString& szText);
	void					TranslateValue(const COLPROPS& clsProps, CString& szText, const CString& szSource);
	void					GetNumericValue(CString& szValue);
	void					GetCurrencyValue(CString& szValue);
	// to skip columns when skipcolumn is set to true
	BOOL					ShouldSkip(CCMSGrid& grd, int nCol);

public:

	// Can exit event
	virtual bool			OnCanExit(CWnd** pWnd);
	// Check can exit
	virtual void			CheckCanExit(int nCol);
	// Add rows to ?
	virtual bool			AddRows(long lStart);
	//Called on onsetfocus, guarded using m_bEmbeddedInitDone flag.
	//Normally, one time entry, use bForceRefresh = true if control map changed and needs re-assign.
	void					InitEmbeddedControls(bool bForceRefresh = false);
	//helper function to call on OnSetFocus() to determine if the focus is set from an outside control.PGP(12/23/2003)
	bool					HasFocus() const { return m_bHasFocus; }
	bool					GetIsGridEntry() const { return m_bCMSGridEntry; }

	//Set the number of rows to iterate to skip disabled rows.
	void					SetSkipRowLevel(const INT32& nLevel) { m_nSkipRowLevel = nLevel; }

	//Shadows CUGCtrl QuickGetText method to allow a derived grid (like the
	//Sales Entry Grid) to determine what will be returned.
	virtual LPCTSTR				QuickGetText(int col, long row);
	virtual int					QuickGetText(int col, long row, CString* string);
	virtual int					QuickSetText(int col, long row, LPCTSTR string) { return __super::QuickSetText(col, row, string); }
	virtual int					OnHint(int col, long row, int section, CString* string);
	bool						IsTabDisabledWithinGrid() const { return m_bDisableTabWithinGrid; }
	//Tabs out in a direction indicated by bNext, true - next, false - previous.
	virtual void				TabOut(bool bNext);	//PTR.03.22.2005 - Made virtual for Sales Entry header and detail grids.

	virtual void				PopulateFrom(CDataSet& clsDataSet, const CString& szXMLDataTable);
	virtual void				PopulateTo(CXMLDocument& docXMLData, const CString& szXMLDataTable) const;

	//PTR.03.03.2005 - See .cpp for more info on this method.
	int							NotifyOnCanMove(int oldcol, long oldrow, int newcol, long newrow);
	void						SetEditMode(bool bValue) { m_bEditMode = bValue; }
	bool						GetEditMode() const { return m_bEditMode; }
	// InTimeTec: 02/11/2014 : TKG : Bug 13359 : D_IN_Double IN Invalid Alias when saving a duplicate alias
	// In form view when we use hot keys to cancel the window then the grid does not call onEditFinish method
	// In some grid (ex. stock alias), we need to call the onEditFinish method to validate the grid
	bool                    m_bForceEditFinish;
	void						SetForceEditFinish(bool bValue) { m_bForceEditFinish = bValue; }
	bool						GetForceEditFinish() const { return m_bForceEditFinish; }
	// InTimeTec: End
public:
	//ICMSGrid implementation
	virtual bool* CMSGetIsParentDirty() { return m_pbParentDirty; }
	virtual long				CMSGetNumberRows() { return m_nRows; }
	virtual CUGCtrl& CMSGetBaseClass() { return *this; }
	virtual CGrdMapColumnInfo& CMSGetMapColumnInfo() { return m_mapcolumninfo; }
	virtual CGrdMapDataToText& CMSGetMapDataToText() { return m_MapDataToText; }
	virtual GRDCOLPROPS& CMSGetColProps() { return m_pMyProps; }
	virtual GRDDATATOTEXT& CMSGetDataToText() { return m_datatotext; }
	virtual bool				CMSGetNoHorizontalLines() { return m_bNoHorizontalLines; }
	virtual const CString& CMSGetStartClear() { return m_szStartClear; }
	CCMSFocusManager* GetFocusManager(void) { return this; }
	virtual void				Notify(CCMSMessage& objMsg) {};
	virtual void				Notify(void) {};
	CString						FormatFromMask(const CString& szText, const CString& szMask);
	virtual int					OnCanSizeCol(int col);	// begbert 05-01-2008 1-29610 : make invisible columns unsizable

	void						SetCtrlSetText(const CString& szCtrlSetText) { m_szCtrlSetText = szCtrlSetText; }
	const CString& GetCtrlSetText(void) const { return m_szCtrlSetText; }
};

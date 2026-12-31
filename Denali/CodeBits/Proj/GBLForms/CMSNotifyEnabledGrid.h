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

#include "..\cmsdll\CMSStandardTaskProcessor.h"

 //Extends CMSGrid to implement a Publisher interface.
 //This class sends out notifications to subscribers
 //with custom message structures when user interface or
 //data changes occur in a CMSGrid type.
class AFX_EXT_CLASS CCMSNotifyEnabledGrid : public CCMSMTGrid
	, public CMS::IPublisher
	, public ICMSAutoFillConfigurator
	, public IXMLDataCallBackProvider
	, public IXMLDataHookProvider
{
protected:
	mutable CCMSPublisherDelegate m_clsDelegate;

public:
	CCMSNotifyEnabledGrid(void);
	~CCMSNotifyEnabledGrid(void);

	virtual void	OnSetup();
	virtual void	FetchRecordFromLookup(void);

protected:
	virtual BOOL OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult);
	afx_msg LRESULT OnControlPopulated(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnResetGrid(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnChangeMode(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnKickIdle(WPARAM wParam, LPARAM lParam);
	afx_msg void OnAutoFillFetchSuccess(void);
	afx_msg void OnAutoFillFetchFail(void);

	DECLARE_MESSAGE_MAP()

	virtual void	OnCharDown(UINT *vcKey, BOOL processed);
	virtual void	OnKeyDown(UINT *vcKey, BOOL processed);
	virtual int		OnEditStart(int nCol, long row, CWnd **edit);
	virtual int		OnEditVerify(int col, long row, CWnd* edit, UINT* vcKey);
	virtual int		OnEditFinish(int col, long row, CWnd* edit, LPCTSTR string, BOOL cancelFlag);
	virtual int		OnEditContinue(int oldcol, long oldrow, int* newcol, long* newrow);
	virtual void	OnKillFocus(int section);
	virtual void	OnSetFocus(int section);
	virtual void	OnCellChange(int oldcol, int newcol, long oldrow, long newrow);
	virtual int		OnCanMove(int oldcol, long oldrow, int newcol, long newrow);
	virtual void	OnRowChange(long oldrow, long newrow);
	virtual void	OnColChange(int oldcol, int newcol);
	virtual int		OnCellTypeNotify(long ID, int col, long row, long msg, long param);
	virtual void	OnSetCellText(int nCol, long lRow, LPCTSTR lpszText);
	virtual int		GetMessage(int nMessage);
	virtual void	OnDeleteRow(long lRow);
	virtual void	OnInsertRow(long lRow);
	virtual bool	OnCanExit(CWnd** pWnd);
	virtual BOOL OnCtrlCharDown(UINT unKey, long lRow, int nCol);
	virtual BOOL ValidateContents(void);
	virtual void	operator() (CCMSGridAutoFillEdit& clsAutoFill);
	virtual void	ClearFields();
	virtual void	FieldValueCallBack(LPCTSTR lpszField, LPCTSTR lpszValue);
	virtual void	HookGetData(CXML& clsXML, const CString& szControlID);
	virtual void	HookSaveData(CXML& clsXML);
	virtual void OnMTRowFill(long lRow);							//AES

	void BuildGridRow(long nRow, CMSUIGrid::grid_row& objRow);
	void UnloadGridRow(long nRow, CMSUIGrid::grid_row& objRow);

	//IPublisher interface implementation
public:
	friend __declspec(dllexport) CCMSNotifyEnabledGrid& operator+= (CCMSNotifyEnabledGrid& objPublisher, CMS::ISubscriber * pSubscriber);	//equivalent to Subscribe
	friend __declspec(dllexport) CCMSNotifyEnabledGrid& operator-= (CCMSNotifyEnabledGrid& objPublisher, CMS::ISubscriber * pSubscriber);		//equivalent to Unsubscribe

	virtual void Subscribe(CMS::ISubscriber* pSubscriber) { m_clsDelegate.Subscribe(pSubscriber); }
	virtual void Unsubscribe(CMS::ISubscriber* pSubscriber) { m_clsDelegate.Unsubscribe(pSubscriber); }

	CCMSStandardTaskProcessor& GetProcessor(void) { return m_processor; }
	__declspec(property(get = GetProcessor))	CCMSStandardTaskProcessor& Processor;

private:
	CCMSStandardTaskProcessor	m_processor;
};

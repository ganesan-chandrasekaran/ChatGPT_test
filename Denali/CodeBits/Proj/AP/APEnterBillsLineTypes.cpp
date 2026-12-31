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
#include "..\gblforms\CMSIDBase.h"
#include "..\gblforms\CMSGridAutoFillEdit.h"
#include "..\gblforms\CMSNotifyEnabledGrid.h"
#include "APEnterBillsConstants.h"
#include "APEnterBillsMessages.h"
#include "APEnterBillsHelpers.h"
#include "APEnterBillsLineTypes.h"
#include "PPG_APEnterBillsDetail.h"
#include "APEnterBillsTotalSharer.h"
#include "..\cmsdll\GBLText.h"

using namespace APEnterBills;

//------------------------------------------------------------------------------
CAPLineType::CAPLineType(long lngType)
	: si(g_pGBLSystemInformationAPForms)
	, m_lngType(lngType)
	, m_szCaption(_T(""))
	, m_objCellProperties()
	, m_objPublisher()
	, m_bolInitControls(TRUE)
{
	//establish what the base column properties should be for all line types. children may override these values.
	m_objCellProperties[DetailColumns::Dirty].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Dirty].Title = _T("DIRTY");
	m_objCellProperties[DetailColumns::Dirty].Editable = FALSE;
	m_objCellProperties[DetailColumns::Dirty].Visible = FALSE;
	m_objCellProperties[DetailColumns::Dirty].ControlType = enuNormal;

	m_objCellProperties[DetailColumns::LineType].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::LineType].Title = CGBLResources::GetResourceString(IDS_SA_LINETYPE);
	m_objCellProperties[DetailColumns::LineType].Editable = TRUE;
	m_objCellProperties[DetailColumns::LineType].Visible = TRUE;
	m_objCellProperties[DetailColumns::LineType].Value = CGBLResources::GetResourceString(LineTypeStringIDs::Direct);

	m_objCellProperties[DetailColumns::DescOrStock].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::DescOrStock].Title = CGBLResources::GetResourceString(IDS_DESCRIPTION);
	m_objCellProperties[DetailColumns::DescOrStock].Editable = TRUE;
	m_objCellProperties[DetailColumns::DescOrStock].Visible = TRUE;
	m_objCellProperties[DetailColumns::DescOrStock].ControlType = enuNormal;

	m_objCellProperties[DetailColumns::MLILocation].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::MLILocation].Title = CGBLResources::GetResourceString(IDS_LBL_LOCATION);
	m_objCellProperties[DetailColumns::MLILocation].Editable = FALSE;
	m_objCellProperties[DetailColumns::MLILocation].Visible = si->ModulesInstalled.MultiLocationInventory.IsUsable ? TRUE : FALSE;
	m_objCellProperties[DetailColumns::MLILocation].ControlType = enuAutoFill;

	// 02/29/2012 CJB - AP Add List Price to Enter Bills  1000009
	m_objCellProperties[DetailColumns::ListPrice].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::ListPrice].Title = CGBLResources::GetResourceString(IDS_CSD_LIST_PRICE);
	m_objCellProperties[DetailColumns::ListPrice].Editable = FALSE;
	if (CMS::GetSI()->CustomModInstalled(AP_ADD_LIST_PRICE_TO_ENTER_BILLS))
	{
		m_objCellProperties[DetailColumns::ListPrice].Visible = TRUE;
		m_objCellProperties[DetailColumns::ListPrice].Value = _T("");
	}
	else
	{
		m_objCellProperties[DetailColumns::ListPrice].Visible = FALSE;
	}
	m_objCellProperties[DetailColumns::ListPrice].ControlType = enuAutoFill;

	m_objCellProperties[DetailColumns::Quantity].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::Quantity].Title = CGBLResources::GetResourceString(IDS_QUANTITY);
	m_objCellProperties[DetailColumns::Quantity].Editable = TRUE;
	m_objCellProperties[DetailColumns::Quantity].Visible = TRUE;
	m_objCellProperties[DetailColumns::Quantity].Value = CGBLForm::ToString(0.0, 4);

	m_objCellProperties[DetailColumns::CostPerUnit].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::CostPerUnit].Title = CGBLResources::GetResourceString(IDS_APCOSTPERUNIT);
	m_objCellProperties[DetailColumns::CostPerUnit].Editable = TRUE;
	m_objCellProperties[DetailColumns::CostPerUnit].Visible = TRUE;
	m_objCellProperties[DetailColumns::CostPerUnit].Value = CGBLForm::ValueToCurrency(0.0, 4);

	m_objCellProperties[DetailColumns::Extension].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Extension].Title = CGBLResources::GetResourceString(IDS_EXTENSION);
	m_objCellProperties[DetailColumns::Extension].Editable = FALSE;
	m_objCellProperties[DetailColumns::Extension].Visible = TRUE;
	m_objCellProperties[DetailColumns::Extension].Value = CGBLForm::ValueToCurrency(0.0, 4);

	m_objCellProperties[DetailColumns::Type1099].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::Type1099].Title = CGBLResources::GetResourceString(IDS_AP_1099_TYPE);
	m_objCellProperties[DetailColumns::Type1099].Editable = FALSE;
	m_objCellProperties[DetailColumns::Type1099].Visible = FALSE;

	m_objCellProperties[DetailColumns::AllowDiscount].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::AllowDiscount].Title = CGBLResources::GetResourceString(IDS_DISCOUNT);
	m_objCellProperties[DetailColumns::AllowDiscount].Editable = FALSE;
	m_objCellProperties[DetailColumns::AllowDiscount].Visible = FALSE;
	m_objCellProperties[DetailColumns::AllowDiscount].Value = _T("false");
	m_objCellProperties[DetailColumns::AllowDiscount].ControlType = enuCheckBox;

	m_objCellProperties[DetailColumns::Discount].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::Discount].Title = CGBLResources::GetResourceString(IDS_DISCOUNT);
	m_objCellProperties[DetailColumns::Discount].Editable = TRUE;
	m_objCellProperties[DetailColumns::Discount].Visible = TRUE;
	m_objCellProperties[DetailColumns::Discount].Value = CGBLForm::ValueToCurrency(0.0, 4);

	m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor =
		CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly() ? si->Drawing.Colors.White : si->Drawing.Colors.Gray;

	m_objCellProperties[DetailColumns::GLExpenseAccount].Title = CGBLResources::GetResourceString(IDS_GLEXPACCOUNT);
	m_objCellProperties[DetailColumns::GLExpenseAccount].Editable = FALSE;
	m_objCellProperties[DetailColumns::GLExpenseAccount].Visible = CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly();

	m_objCellProperties[DetailColumns::GLPrePaidAccount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::GLPrePaidAccount].Title = CGBLResources::GetResourceString(IDS_GLPREPAIDACCOUNT);
	m_objCellProperties[DetailColumns::GLPrePaidAccount].Editable = FALSE;
	m_objCellProperties[DetailColumns::GLPrePaidAccount].Visible = CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly();

	m_objCellProperties[DetailColumns::CostCenter].Title = CGBLResources::GetResourceString(IDS_COST_CENTER);
	m_objCellProperties[DetailColumns::CostCenter].Editable = FALSE;
	m_objCellProperties[DetailColumns::CostCenter].Visible = si->ModulesInstalled.CostCenter.IsUsable && (CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly());

	m_objCellProperties[DetailColumns::ExpiryOrPayDate].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::ExpiryOrPayDate].Title = CGBLResources::GetResourceString(IDS_APEXPDATE);
	m_objCellProperties[DetailColumns::ExpiryOrPayDate].Editable = FALSE;
	m_objCellProperties[DetailColumns::ExpiryOrPayDate].Visible = TRUE;

	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	m_objCellProperties[DetailColumns::LotExpiryDate].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::LotExpiryDate].Title = CGBLResources::GetResourceString(IDS_LOT_EXPIRATION);
	m_objCellProperties[DetailColumns::LotExpiryDate].Editable = FALSE;
	m_objCellProperties[DetailColumns::LotExpiryDate].Visible = TRUE;
	// InTimeTec: End

	m_objCellProperties[DetailColumns::SerialNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::SerialNumber].Title = CGBLResources::GetResourceString(IDS_AP_SERIALNO);
	m_objCellProperties[DetailColumns::SerialNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::SerialNumber].Visible = TRUE;

	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	m_objCellProperties[DetailColumns::LotNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::LotNumber].Title = CGBLResources::GetResourceString(IDS_LOT_NUMBER);
	m_objCellProperties[DetailColumns::LotNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::LotNumber].Visible = TRUE;
	// InTimeTec: End

	m_objCellProperties[DetailColumns::Populated].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Populated].Title = _T("POPULATED");
	m_objCellProperties[DetailColumns::Populated].Editable = FALSE;
	m_objCellProperties[DetailColumns::Populated].Visible = FALSE;

	// Bug 313 (1-36735) BK 2/4/13 added hidden column to hold expense account so won't get cleared if the same stock is re-entered
	m_objCellProperties[DetailColumns::HoldExpenseAccount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::HoldExpenseAccount].Title = _T("HoldExpenseAccount");
	m_objCellProperties[DetailColumns::HoldExpenseAccount].Editable = FALSE;
	m_objCellProperties[DetailColumns::HoldExpenseAccount].Visible = FALSE;

	m_objCellProperties[DetailColumns::AllocationPercent].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::AllocationPercent].Title = _T("ALLOCATION PCT");
	m_objCellProperties[DetailColumns::AllocationPercent].Editable = FALSE;
	m_objCellProperties[DetailColumns::AllocationPercent].Visible = FALSE;

	m_objCellProperties[DetailColumns::CostPercent].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::CostPercent].Title = _T("COST PCT");
	m_objCellProperties[DetailColumns::CostPercent].Editable = FALSE;
	m_objCellProperties[DetailColumns::CostPercent].Visible = FALSE;

	m_objCellProperties[DetailColumns::AllocationChildFlag].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::AllocationChildFlag].Title = _T("ALLOCATION CHILD");
	m_objCellProperties[DetailColumns::AllocationChildFlag].Editable = FALSE;
	m_objCellProperties[DetailColumns::AllocationChildFlag].Visible = FALSE;

	m_objCellProperties[DetailColumns::JCActivated].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::JCActivated].Title = _T("JC ACTICVATED");
	m_objCellProperties[DetailColumns::JCActivated].Editable = FALSE;
	m_objCellProperties[DetailColumns::JCActivated].Visible = FALSE;

	m_objCellProperties[DetailColumns::Serialized].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Serialized].Title = _T("SERIALIZED");
	m_objCellProperties[DetailColumns::Serialized].Editable = FALSE;
	m_objCellProperties[DetailColumns::Serialized].Visible = FALSE;

	m_objCellProperties[DetailColumns::BatchType].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::BatchType].Title = _T("BATCH TYPE");
	m_objCellProperties[DetailColumns::BatchType].Editable = FALSE;
	m_objCellProperties[DetailColumns::BatchType].Visible = FALSE;

	m_objCellProperties[DetailColumns::ActualInventoryCost].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::ActualInventoryCost].Title = _T("ACTUAL INV COST");
	m_objCellProperties[DetailColumns::ActualInventoryCost].Editable = FALSE;
	m_objCellProperties[DetailColumns::ActualInventoryCost].Visible = FALSE;

	m_objCellProperties[DetailColumns::LandingPerUnit].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::LandingPerUnit].Title = _T("LANDING PER UNIT");
	m_objCellProperties[DetailColumns::LandingPerUnit].Editable = FALSE;
	m_objCellProperties[DetailColumns::LandingPerUnit].Visible = FALSE;

	m_objCellProperties[DetailColumns::DetailNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::DetailNumber].Title = _T("DETAIL NO");
	m_objCellProperties[DetailColumns::DetailNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::DetailNumber].Visible = FALSE;

	m_objCellProperties[DetailColumns::JCReversalDetailNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::JCReversalDetailNumber].Title = _T("JC REVERSAL DETAIL NO");
	m_objCellProperties[DetailColumns::JCReversalDetailNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::JCReversalDetailNumber].Visible = FALSE;

	m_objCellProperties[DetailColumns::JCWIPDetailNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::JCWIPDetailNumber].Title = _T("JC WIP DETAIL NO");
	m_objCellProperties[DetailColumns::JCWIPDetailNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::JCWIPDetailNumber].Visible = FALSE;

	m_objCellProperties[DetailColumns::TransactionNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::TransactionNumber].Title = _T("TRANSACTION NO");
	m_objCellProperties[DetailColumns::TransactionNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::TransactionNumber].Visible = FALSE;

	m_objCellProperties[DetailColumns::AllocationCode].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::AllocationCode].Title = _T("ALLOCATION CODE");
	m_objCellProperties[DetailColumns::AllocationCode].Editable = FALSE;
	m_objCellProperties[DetailColumns::AllocationCode].Visible = FALSE;
	m_objCellProperties[DetailColumns::AllocationCode].ControlType = enuAutoFill;

	m_objCellProperties[DetailColumns::BatchCode].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::BatchCode].Title = _T("BATCH CODE");
	m_objCellProperties[DetailColumns::BatchCode].Editable = FALSE;
	m_objCellProperties[DetailColumns::BatchCode].Visible = FALSE;

	m_objCellProperties[DetailColumns::CostCode].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::CostCode].Title = _T("COST CODE");
	m_objCellProperties[DetailColumns::CostCode].Editable = FALSE;
	m_objCellProperties[DetailColumns::CostCode].Visible = FALSE;

	m_objCellProperties[DetailColumns::Description].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Description].Title = _T("DESCRIPTION");
	m_objCellProperties[DetailColumns::Description].Editable = FALSE;
	m_objCellProperties[DetailColumns::Description].Visible = FALSE;

	m_objCellProperties[DetailColumns::InvoiceNumber].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::InvoiceNumber].Title = _T("INVOICE NO");
	m_objCellProperties[DetailColumns::InvoiceNumber].Editable = FALSE;
	m_objCellProperties[DetailColumns::InvoiceNumber].Visible = FALSE;

	m_objCellProperties[DetailColumns::Job].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Job].Title = _T("JOB");
	m_objCellProperties[DetailColumns::Job].Editable = FALSE;
	m_objCellProperties[DetailColumns::Job].Visible = FALSE;

	m_objCellProperties[DetailColumns::Location].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Location].Title = _T("LOCATION");
	m_objCellProperties[DetailColumns::Location].Editable = FALSE;
	m_objCellProperties[DetailColumns::Location].Visible = FALSE;

	m_objCellProperties[DetailColumns::Phase].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Phase].Title = _T("PHASE");
	m_objCellProperties[DetailColumns::Phase].Editable = FALSE;
	m_objCellProperties[DetailColumns::Phase].Visible = FALSE;

	m_objCellProperties[DetailColumns::Stock].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Stock].Title = _T("STOCK");
	m_objCellProperties[DetailColumns::Stock].Editable = FALSE;
	m_objCellProperties[DetailColumns::Stock].Visible = FALSE;
	m_objCellProperties[DetailColumns::Stock].ControlType = enuAutoFill;

	m_objCellProperties[DetailColumns::Vendor].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Vendor].Title = _T("VENDOR");
	m_objCellProperties[DetailColumns::Vendor].Editable = FALSE;
	m_objCellProperties[DetailColumns::Vendor].Visible = FALSE;

	m_objCellProperties[DetailColumns::ExpenseAccountDescription].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::ExpenseAccountDescription].Title = _T("EXP ACCT DESC");
	m_objCellProperties[DetailColumns::ExpenseAccountDescription].Editable = FALSE;
	m_objCellProperties[DetailColumns::ExpenseAccountDescription].Visible = FALSE;

	m_objCellProperties[DetailColumns::PrePaidAccountDescription].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::PrePaidAccountDescription].Title = _T("PP ACCT DESC");
	m_objCellProperties[DetailColumns::PrePaidAccountDescription].Editable = FALSE;
	m_objCellProperties[DetailColumns::PrePaidAccountDescription].Visible = FALSE;

	m_objCellProperties[DetailColumns::UniqueID].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::UniqueID].Title = _T("UNIQUE ID");
	m_objCellProperties[DetailColumns::UniqueID].Editable = FALSE;
	m_objCellProperties[DetailColumns::UniqueID].Visible = FALSE;
}

//------------------------------------------------------------------------------
void CAPLineType::InitializeLine(CCMSGridMessage& objMsg)
{
	SetLineType(objMsg, Caption());
	Reset(objMsg);
}

//------------------------------------------------------------------------------
void CAPLineType::Reset(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	CMS_VALID_POINTER(p_objGrid->m_pDatePickerCtrl, CCMSDateCtrl);

	CCMSMessageAPEnterBillsRequestHeader	objMessage;
	m_objPublisher.Notify(objMessage);

	if (GetInitControls())
	{
		p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, m_objCellProperties[DetailColumns::DescOrStock].Title);

		// begbert 07-06-2009 1-32644 : removed some code setting the visibility of the discount columns;
		//   that is now handled exclusively by CMFV_APEnterBills::ShowOrHideDiscountColumns().
	}

	SetPopulated(objMsg, FALSE);

	const long lngRow = objMsg.GetRow();

	for (int intCol = DetailColumns::DescOrStock; intCol < DetailColumns::End; intCol++)
	{
		if (GetInitControls())
		{
			CUGCell cell;
			p_objGrid->GetCell(intCol, lngRow, &cell);
			cell.SetReadOnly(p_objGrid->m_bEditMode && m_objCellProperties[intCol].Editable);

			switch (intCol)
			{
			case DetailColumns::AllowDiscount:
				cell.SetBool(objMessage.GetDiscountType() == enuPercent && objMessage.GetDiscountPct() > 0.0);
				break;
			};

			p_objGrid->SetCell(intCol, lngRow, &cell);
		}

		p_objGrid->QuickSetText(intCol, lngRow, m_objCellProperties[intCol].Value);
	}

	FormatLine(objMsg);

	if (GetInitControls())
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = m_objCellProperties[DetailColumns::DescOrStock].ControlType;

		p_objGrid->InitEmbeddedControls(true);
		p_objGrid->m_bDeleteRow = p_objGrid->m_bEditMode;		//if we are in edit mode, then we can delete this row from the grid
	}

	// begbert 07-18-2016 Bug 35268 : Unlike other lines, Allocation lines default to zero quantity.
	SetQuantity(objMsg, GetLineType(objMsg) == L"Allocation" ? 0.0 : 1.0);
	SetCostPerUnit(objMsg, 0.0);
	SetExtension(objMsg, 0.0);
	SetDiscount(objMsg, 0.0);
	SetExpenseAccount(objMsg, objMessage.GetDefaultExpenseAcct());
	SetCostCenter(objMsg, objMessage.GetDefaultCostCenter());
	SetAllowDiscount(objMsg, objMessage.GetDiscountType() == enuPercent && objMessage.GetDiscountPct() > 0.0);
	SetType1099(objMsg, objMessage.Get1099Type());

	p_objGrid->m_pDatePickerCtrl->SetDisplayMode(CCMSDateCtrl::CMSDATE_DISP_MODE_SHOWDATE);

	p_objGrid->RedrawRow(lngRow);
}

//------------------------------------------------------------------------------
BOOL CAPLineType::IsEmptyLine(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//if the user has not changed any of the data, then the Populated column will be empty.
	//any keystrokes are trapped by the grid and sent to the line manager which then sets a
	//character in the populated cell on the correct row to indicate that the user has modified this row.
	const CString szValue(p_objGrid->QuickGetText(DetailColumns::Populated, objMsg.GetRow()));
	return szValue.IsEmpty();
}

//------------------------------------------------------------------------------
//returns -1 if line is valid, else number of invalid column
INT32 CAPLineType::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CCMSMessageAPEnterBillsRequestHeader objMessage;
	m_objPublisher.Notify(objMessage);


	if (objMessage.GetDiscountType() != enuPercent &&	//percentage discounts are automatically okay
		GetExtension(objMsg) > 0)							//as are returns
	{
		const double dblDiscountAmt = GetDiscount(objMsg);
		const double dblExtendedAmt = GetExtension(objMsg);

		if (dblDiscountAmt > dblExtendedAmt)	//but, if it is a straight dollar discount, the discount may not exceed the extended cost.
		{
			szMessage.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_AP_ERR_MSG_LINEDISCOUNT_RANGE));
			return DetailColumns::Discount;
		}
	}

	return -1;	// Everything's fine; return -1
}

//------------------------------------------------------------------------------
CString CAPLineType::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//construct a message which can be sent to the parent so it may display what line we are on in the grid
	CString szMessage(_T(""));
	CString szDescription(_T(""));

	switch (objMsg.GetCol())
	{
	case DetailColumns::GLExpenseAccount:
		szDescription = GetExpenseAccountDescription(objMsg);
		szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);
		break;

	case DetailColumns::GLPrePaidAccount:
		szDescription = GetPrePaidAccountDescription(objMsg);
		szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);
		break;
	};

	return szMessage;
}

//------------------------------------------------------------------------------
void CAPLineType::InitializeDescription(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), GetDescription(objMsg));
}

//------------------------------------------------------------------------------
void	CAPLineType::DisplayColumnHeader(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, m_objCellProperties[DetailColumns::DescOrStock].Title);
}

//------------------------------------------------------------------------------
void	CAPLineType::FormatLine(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//request information about the header's state so that we can setup the detail section appropriately
	CCMSMessageAPEnterBillsRequestHeader objMessage;
	m_objPublisher.Notify(objMessage);

	const long lngRow = objMsg.GetRow();

	p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, m_objCellProperties[DetailColumns::DescOrStock].Title);

	//format the cell color/alignment properties for each cell on this row.
	for (int intCol = DetailColumns::DescOrStock; intCol < DetailColumns::End; intCol++)
	{
		CUGCell cell;
		p_objGrid->GetCell(intCol, lngRow, &cell);

		if (m_objCellProperties[intCol].ControlType == enuCheckBox)
			cell.SetReadOnly(p_objGrid->m_bEditMode && m_objCellProperties[intCol].Editable);

		switch (intCol)
		{
			// 03/15/2012 CJB - AP Add List Price to Enter Bills  1000009
		case DetailColumns::ListPrice:
			if (CMS::GetSI()->CustomModInstalled(AP_ADD_LIST_PRICE_TO_ENTER_BILLS))
			{
				cell.SetDataType(UGCELLDATA_CURRENCY);
				cell.SetAlignment(UG_ALIGNRIGHT);
			}
			else
			{
				cell.SetDataType(UGCELLDATA_STRING);
				cell.SetAlignment(UG_ALIGNLEFT);
			}
			break;

		case DetailColumns::CostPerUnit:
		case DetailColumns::Extension:
		case DetailColumns::Discount:
			cell.SetDataType(UGCELLDATA_CURRENCY);
			cell.SetAlignment(UG_ALIGNRIGHT);
			break;

		case DetailColumns::Quantity:
			cell.SetDataType(UGCELLDATA_NUMBER);
			cell.SetAlignment(UG_ALIGNRIGHT);
			break;

		case DetailColumns::AllowDiscount:
			cell.SetCellType(UGCT_CHECKBOX);
			cell.SetDataType(UGCELLDATA_BOOL);
			cell.SetAlignment(UG_ALIGNCENTER);
			break;

		default:
			cell.SetDataType(UGCELLDATA_STRING);
			cell.SetAlignment(UG_ALIGNLEFT);
			break;
		};

		p_objGrid->SetCell(intCol, lngRow, &cell);

		p_objGrid->QuickSetBackColor(intCol, lngRow, m_objCellProperties[intCol].BackColor);
	}

	p_objGrid->QuickSetBackColor(DetailColumns::Type1099, lngRow, si->Drawing.Colors.White);

	if (GetQuantity(objMsg) < 0) p_objGrid->QuickSetBackColor(DetailColumns::Discount, lngRow, si->Drawing.Colors.Gray);
}

//------------------------------------------------------------------------------
void	CAPLineType::MakeEmpty(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const long lngRow = objMsg.GetRow();

	//format each cell on this row so that it will appear to be empty with no special colors or cell properties
	for (int intCol = DetailColumns::Start + 1; intCol < DetailColumns::End; intCol++)
	{
		p_objGrid->QuickSetText(intCol, lngRow, _T(""));
		p_objGrid->QuickSetBackColor(intCol, lngRow, si->Drawing.Colors.White);
		if (lngRow > 0 && intCol == DetailColumns::AllowDiscount) p_objGrid->QuickSetCellType(DetailColumns::AllowDiscount, lngRow, UGCT_NORMAL);
	}
}

//------------------------------------------------------------------------------
BOOL CAPLineType::IsValidAccount(CCMSGridMessage& objMsg, int nCol) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CString szAccount(_T(""));
	BOOL bolStatus = TRUE;

	//validate the account column and, if valid, set the account description
	// 1-29323 BK 3/28/08 during row validation correct column isn't be validated, added param nCol to send column to validate
	if (nCol < 0)
		nCol = objMsg.GetCol();
	switch (nCol)
		//switch (objMsg.GetCol() )
	{
	case DetailColumns::GLExpenseAccount:
		SetExpenseAccountDescription(objMsg, _T(""));
		if (!CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly()) goto XIT;

		szAccount = GetExpenseAccount(objMsg);
		p_objGrid->m_pAccountControl->SetAccount(szAccount, true);
		bolStatus = p_objGrid->m_pAccountControl->IsAccountValid();
		if (bolStatus) SetExpenseAccountDescription(objMsg, p_objGrid->m_pAccountControl->GetDescription());
		break;

	case DetailColumns::GLPrePaidAccount:
		SetPrePaidAccountDescription(objMsg, _T(""));
		if (!CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly()) goto XIT;

		szAccount = GetPrePaidAccount(objMsg);
		p_objGrid->m_pAccountControl->SetAccount(szAccount, true);
		bolStatus = p_objGrid->m_pAccountControl->IsAccountValid();
		if (bolStatus) SetPrePaidAccountDescription(objMsg, p_objGrid->m_pAccountControl->GetDescription());
		break;
	};

XIT:	return bolStatus;
}

//------------------------------------------------------------------------------
BOOL CAPLineType::IsValidCostCenter(CCMSGridMessage& objMsg)
{
	CString szCostCenter = GetCostCenter(objMsg);
	if (szCostCenter.IsEmpty()) return TRUE;	// Blank cost centers are valid.

	if (!si->ModulesInstalled.CostCenter.IsUsable || !CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly())
		return TRUE;	// If the column isn't visible and integrated then we don't care what's in it.

	BOOL bolValid = false;
	CCMSDataAdapter	objDA(CMSStrings::XMLTags::GET, IDS_GL_MODULE, L"GL_CostCenters");

	CStringArray szarrValues;
	szarrValues.Add(L"strCostCenter");
	szarrValues.Add(szCostCenter);

	CDataSet objDS;
	if (objDA.GetData(objDS, szarrValues) != rcSuccess)
		return false;

	if (objDS.TableExists(CMSStrings::XMLTags::Table))
	{
		CDataTable objDT;
		objDS.GetTable(CMSStrings::XMLTags::Table, &objDT);

		if (objDT.getRowCount() && objDT.getColumnCount())
		{
			bolValid = true;
		}
		objDT.Dispose();
	}
	objDS.Dispose();
	return bolValid;
}

//------------------------------------------------------------------------------
BOOL CAPLineType::OnSetFocusRow(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	CMS_VALID_POINTER(p_objGrid->m_pDatePickerCtrl, CCMSDateCtrl);

	const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
	CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
	colprops.nDataType = m_objCellProperties[DetailColumns::DescOrStock].ControlType;

	p_objGrid->InitEmbeddedControls(true);

	p_objGrid->m_bDeleteRow = p_objGrid->m_bEditMode;		//if we are in edit mode, then we can delete this row from the grid

	FormatLine(objMsg);

	return TRUE;
}

//------------------------------------------------------------------------------
BOOL CAPLineType::OnKillFocusRow(CCMSGridMessage& objMsg)
{
	const CString szDescription(GetDescription(objMsg));
	SetDescription(objMsg, szDescription);
	return TRUE;
}

//------------------------------------------------------------------------------
BOOL CAPLineType::OnSetFocusCell(CCMSGridMessage& objMsg)
{
	const int intCol = objMsg.GetCol();
	objMsg.SetCol(objMsg.GetNewCol());

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//send a notification to the parent form that indicates the grid's status. the parent form will display this message
	// begbert 10-31-2017 PBI 36450 : Improved line/totals updating method.
	CString szText = MakeStatusMessage(objMsg);
	if (szText.IsEmpty()) szText.Format(_T("/ %s %d /"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1);
	CAPEnterBillsTotalSharer::SetDetailLine(szText);

	objMsg.SetCol(intCol);

	return TRUE;
}

//------------------------------------------------------------------------------
BOOL CAPLineType::OnKillFocusCell(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//if we are leaving the combination Description/Stock No/Allocation code column, get
	//the value entered and then copy it to whatever columns need the value. this works
	//because the SetDescription is virtual and will copy the value where it needs to go.
	switch (objMsg.GetCol())
	{
	case DetailColumns::LineType:
		if (IsEmptyLine(objMsg)) Reset(objMsg);
		break;
	case DetailColumns::DescOrStock:
	{
		const CString szText(p_objGrid->QuickGetText(DetailColumns::DescOrStock, objMsg.GetRow()));
		SetDescription(objMsg, szText);
	}
	break;
	case DetailColumns::Quantity:
		if (GetQuantity(objMsg) < 0)
		{
			p_objGrid->QuickSetBackColor(DetailColumns::Discount, objMsg.GetRow(), si->Drawing.Colors.Gray);
			if (p_objGrid->m_bEditMode) SetDiscount(objMsg, 0.0);
		}
		break;
	};

	return TRUE;
}

BOOL CAPLineType::OnEditFinish(CCMSGridMessage& objMsg)
{
	// begbert 03-09-2016 Bug 32003 : Because there are ways of leaving the cell without it thinking
	//   it lost focus (like by going to a control outside the grid's property page), we have the grid
	//   do its KillFocus stuff every time editing finishes on the DescOrStock column.
	if (objMsg.GetCol() == DetailColumns::DescOrStock)
		objMsg.GetGrid()->QuickSetText(objMsg.GetCol(), objMsg.GetRow(), objMsg.GetTextValue());
	this->OnKillFocusCell(objMsg);

	if (objMsg.GetCol() == DetailColumns::CostCenter)
	{
		CString szPrevText = GetCostCenter(objMsg);
		SetCostCenter(objMsg, objMsg.GetTextValue());

		if (!IsValidCostCenter(objMsg))
		{
			CGBLForm::CMSMessageBox(objMsg.GetGrid(), 0, 0, MB_OK + MB_ICONERROR, L"The Cost Center that you have specified is not a valid Cost Center.", L"Error", false);

			// Roll back the changes
			SetCostCenter(objMsg, szPrevText);
			if (objMsg.GetAutoFillControl())
				objMsg.GetAutoFillControl()->SetWindowText(GetCostCenter(objMsg));

			// Mark the row as being populated, since it partially is and if we don't flag it as such the incomplete row will not be properly validated.
			SetPopulated(objMsg, TRUE);

			//objMsg.GetAutoFillControl()->SetFocus();
			//objMsg.GetGrid()->GotoCell(objMsg.GetCol(), objMsg.GetRow());

			return FALSE;
		}
	}

	return TRUE;
}

//------------------------------------------------------------------------------
CString CAPLineType::GetLineType(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::LineType, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::DescOrStock, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetMLILocation(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::MLILocation, objMsg.GetRow());
}

//------------------------------------------------------------------------------
double	CAPLineType::GetQuantity(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToNDouble(p_objGrid->QuickGetText(DetailColumns::Quantity, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetCostPerUnit(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToCDouble(p_objGrid->QuickGetText(DetailColumns::CostPerUnit, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetExtension(CCMSGridMessage& objMsg) const
{
	return (CCMSDouble)ToCDouble(ToCurrency(GetQuantity(objMsg) * GetCostPerUnit(objMsg))); // begbert 07-20-2006 1-24942 : added 'ToCurrency'.
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetType1099(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Type1099, objMsg.GetRow());
}

//------------------------------------------------------------------------------
BOOL	CAPLineType::GetAllowDiscount(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::AllowDiscount, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetDiscount(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToCDouble(p_objGrid->QuickGetText(DetailColumns::Discount, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetExpenseAccount(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::GLExpenseAccount, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetPrePaidAccount(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::GLPrePaidAccount, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetCostCenter(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::CostCenter, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetDate(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::ExpiryOrPayDate, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetSerialNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::SerialNumber, objMsg.GetRow());
}

//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
CString	CAPLineType::GetLotNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::LotNumber, objMsg.GetRow());
}
// InTimeTec: End

//------------------------------------------------------------------------------
double	CAPLineType::GetAllocationPercent(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToPDouble(p_objGrid->QuickGetText(DetailColumns::AllocationPercent, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetCostPercent(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToPDouble(p_objGrid->QuickGetText(DetailColumns::CostPercent, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
bool	CAPLineType::GetAllocationChildFlag(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::AllocationChildFlag, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
BOOL	CAPLineType::GetJCActivated(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::JCActivated, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
BOOL	CAPLineType::GetUsingVariants(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::UsingVariants, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
BOOL	CAPLineType::GetSerialized(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::Serialized, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
BOOL	CAPLineType::GetLotNumbered(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToBool(p_objGrid->QuickGetText(DetailColumns::LotNumbered, objMsg.GetRow()));
}
//-------------------------------------------------------------------------------

CString	CAPLineType::GetLotExpiryDate(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::LotExpiryDate, objMsg.GetRow());
}
// InTimeTec: End

//------------------------------------------------------------------------------
long	CAPLineType::GetBatchType(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return _tstol(p_objGrid->QuickGetText(DetailColumns::BatchType, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetActualInventoryCost(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToCDouble(p_objGrid->QuickGetText(DetailColumns::ActualInventoryCost, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
double	CAPLineType::GetLandingPerUnit(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return ToCDouble(p_objGrid->QuickGetText(DetailColumns::LandingPerUnit, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
long	CAPLineType::GetDetailNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return _tstol(p_objGrid->QuickGetText(DetailColumns::DetailNumber, objMsg.GetRow()));
}

//------------------------------------------------------------------------------
CString	CAPLineType::GetJCReversalDetailNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::JCReversalDetailNumber, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetJCWIPDetailNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::JCWIPDetailNumber, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetTransactionNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::TransactionNumber, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetAllocationCode(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::AllocationCode, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetAllocationDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Description, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetBatchCode(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::BatchCode, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetCostCode(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::CostCode, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetInvoiceNumber(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::InvoiceNumber, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetJob(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Job, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetLocation(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Location, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetPhase(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Phase, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetStock(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Stock, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetVendor(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Vendor, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetExpenseAccountDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	// 1-29323 BK 3/28/08 during validation correct column isn't be validated, added param nCol to send GLExpenseAccount column to validate
	IsValidAccount(objMsg, DetailColumns::GLExpenseAccount);	//force the description to be updated
	return p_objGrid->QuickGetText(DetailColumns::ExpenseAccountDescription, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPLineType::GetPrePaidAccountDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	// 1-29323 BK 3/28/08 during validation correct column isn't be validated, added param nCol to send GLPrePaidAccount column to validate
	IsValidAccount(objMsg, DetailColumns::GLPrePaidAccount);	//force the description to be updated
	return p_objGrid->QuickGetText(DetailColumns::PrePaidAccountDescription, objMsg.GetRow());
}

//------------------------------------------------------------------------------
ULONG CAPLineType::GetUniqueID(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	const CString szUniqueID(p_objGrid->QuickGetText(DetailColumns::UniqueID, objMsg.GetRow()));
	return _tcstoul(szUniqueID, NULL, 10);
}

//------------------------------------------------------------------------------
void CAPLineType::SetLineType(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::LineType, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetPopulated(CCMSGridMessage& objMsg, BOOL bolStatus)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Populated, objMsg.GetRow(), bolStatus ? _T("-1") : _T(""));
}

//------------------------------------------------------------------------------
void CAPLineType::SetDirty(CCMSGridMessage& objMsg, BOOL bolStatus)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Dirty, objMsg.GetRow(), bolStatus ? _T("1") : _T("0"));
}

//------------------------------------------------------------------------------
void CAPLineType::SetDetailNo(CCMSGridMessage& objMsg, long lngDetailNo)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::DetailNumber, objMsg.GetRow(), CGBLForm::ToString(lngDetailNo));
}

//------------------------------------------------------------------------------
void CAPLineType::SetDescription(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), szData);
	p_objGrid->QuickSetText(DetailColumns::Description, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetMLILocation(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::MLILocation, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetQuantity(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Quantity, objMsg.GetRow(), ToString(dblData, 4));
}

//------------------------------------------------------------------------------
void CAPLineType::SetCostPerUnit(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::CostPerUnit, objMsg.GetRow(), ToCurrency(dblData, 4));//Defect ID 1-24904, PGP(07/11/2006)
}

//------------------------------------------------------------------------------
void CAPLineType::SetExtension(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Extension, objMsg.GetRow(), ToCurrency(dblData, si->Localization.CurrencyDecimalDigits));
}

//------------------------------------------------------------------------------
void CAPLineType::SetType1099(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString sz1099(GetType1099(objMsg));
	CCMSMessageAPEnterBillsRequestHeader objHeader;
	m_objPublisher.Notify(objHeader);

	//Change text if incoming text is different from existing text. PGP(08/20/2004)
	if (objHeader.GetMode() != MODE_VIEW && (sz1099 != szData))//sz1099.IsEmpty()
		p_objGrid->QuickSetText(DetailColumns::Type1099, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetAllowDiscount(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::AllowDiscount, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetDiscount(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Discount, objMsg.GetRow(), ToCurrency(dblData, si->Localization.CurrencyDecimalDigits));
}

//------------------------------------------------------------------------------
void CAPLineType::SetExpenseAccount(CCMSGridMessage& objMsg, const CString& szData, bool bOverwrite /*=false*/)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szAccount(GetExpenseAccount(objMsg));
	CString szFormattedAccountNumber = szAccount;
	CCMSMessageAPEnterBillsRequestHeader objHeader;
	m_objPublisher.Notify(objHeader);

	// begbert 02-23-2009 1-32085 : Now a caller is able to overwrite this value, if they so desire.
	if (objHeader.GetMode() != MODE_VIEW && (szAccount.IsEmpty() || bOverwrite))
	{
		if (CGBLModuleIntegrationHelper::IsGLIntegrated() && p_objGrid->m_pAccountControl)
		{
			p_objGrid->m_pAccountControl->SetAccount(szData, true);
			p_objGrid->m_pAccountControl->FetchDescription();

			// Bug 313 (1-36735) BK 2/4/13 added variable to get formatted account number and use below
			szFormattedAccountNumber = p_objGrid->m_pAccountControl->GetAccountAsDisplayed();
			p_objGrid->QuickSetText(DetailColumns::GLExpenseAccount, objMsg.GetRow(), szFormattedAccountNumber);

			SetExpenseAccountDescription(objMsg, p_objGrid->m_pAccountControl->GetDescription());
		}
		else
		{
			p_objGrid->QuickSetText(DetailColumns::GLExpenseAccount, objMsg.GetRow(), szData);
			SetExpenseAccountDescription(objMsg, _T(""));
		}
	}
	// Bug 313 (1-36735) BK 2/4/13 set expense account into invisible column so it can be retrieved if the same stock number is entered
	p_objGrid->QuickSetText(DetailColumns::HoldExpenseAccount, objMsg.GetRow(), szFormattedAccountNumber);
}

//------------------------------------------------------------------------------
void CAPLineType::SetPrePaidAccount(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (CGBLModuleIntegrationHelper::IsGLIntegrated() && p_objGrid->m_pAccountControl)
	{
		p_objGrid->m_pAccountControl->SetAccount(szData, true);
		p_objGrid->m_pAccountControl->FetchDescription();
		p_objGrid->QuickSetText(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), p_objGrid->m_pAccountControl->GetAccountAsDisplayed());
		SetPrePaidAccountDescription(objMsg, p_objGrid->m_pAccountControl->GetDescription());
	}
	else
	{
		p_objGrid->QuickSetText(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), szData);
		SetPrePaidAccountDescription(objMsg, _T(""));
	}
}

//------------------------------------------------------------------------------
void CAPLineType::SetCostCenter(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::CostCenter, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetDate(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::ExpiryOrPayDate, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetSerialNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::SerialNumber, objMsg.GetRow(), szData);
}


//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
void CAPLineType::SetLotNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::LotNumber, objMsg.GetRow(), szData);

	// begbert 08-15-2016 Bug 34320 : When the lot number changes we need to fetch its expiration date.
	if (szData == m_szLotWeLastGotAnExpirationFor) return;
	m_szLotWeLastGotAnExpirationFor = szData;

	CXMLParams	clsXMLCommand;
	CXMLParams	clsXMLData;
	CXMLParams	clsSortBy;
	CXMLParams	clsKeyInfo;
	CDataSet	objDS;
	CDataTable	objDT;
	CDataRow	objDR;

	clsKeyInfo.SetRoot(L"KEY_INFORMATION");
	clsKeyInfo.MakeParam(L"strStock", GetStock(objMsg));
	clsKeyInfo.MakeParam(L"strMLILocation", si->ModulesInstalled.MultiLocationInventory.IsUsable ? GetMLILocation(objMsg) : GetLocation(objMsg));
	clsKeyInfo.MakeParam(L"strLocation", GetLocation(objMsg));
	clsXMLData += clsKeyInfo;
	clsSortBy.SetRoot(L"SORTBY");
	clsSortBy.MakeParam(L"strLotNumber", 0);
	clsXMLData += clsSortBy;
	clsXMLData.MakeParam(L"ROWCOUNT", 9999999);

	CXMLParams::MakeXMLCommand(&clsXMLCommand, L"LOOKUP", L"IN", L"LKP_IN_COST_QTY_LOTS");
	CXMLParams::AppendXMLConnection(&clsXMLData, CXMLParams::CN_COMPANY);
	CXMLParams::AppendCompanyInfo(&clsXMLData);

	stuErrorReturn clsErrorReturn;
	CXML clsXML;
	CString szResult = (LPCTSTR)clsXML.SendXML(clsXMLCommand.GetXML(), clsXMLData.GetXML(), clsErrorReturn);

	if (clsErrorReturn.uiErrorID != rcSuccess) return;
	objDS.LoadFromXML(szResult);
	if (!objDS.TableExists(_T("LKP_IN_COST_QTY_LOTS"))) return;
	objDS.GetTable(_T("LKP_IN_COST_QTY_LOTS"), &objDT);
	for (int i = 0; i < objDT.getRowCount(); i++)
	{
		objDT.GetRow(i, &objDR);
		if (objDR.XMLStr(L"strLotNumber") != szData) continue;
		SetLotExpiryDate(objMsg, objDR.XMLDate(L"dteLotExpiration").Format(VAR_DATEVALUEONLY));
	}
}
// InTimeTec: End

//------------------------------------------------------------------------------
void CAPLineType::SetAllocationPercent(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::AllocationPercent, objMsg.GetRow(), ToString(dblData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetCostPercent(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::CostPercent, objMsg.GetRow(), ToString(dblData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetAllocationChildFlag(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::AllocationChildFlag, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetJCActivated(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::JCActivated, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
void CAPLineType::SetUsingVariants(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::UsingVariants, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetSerialized(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Serialized, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
void CAPLineType::SetLotNumbered(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::LotNumbered, objMsg.GetRow(), ToString(bolData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetLotExpiryDate(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::LotExpiryDate, objMsg.GetRow(), szData);
}
// InTimeTec: End

//------------------------------------------------------------------------------
void CAPLineType::SetBatchType(CCMSGridMessage& objMsg, long lngData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::BatchType, objMsg.GetRow(), ToString(lngData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetActualInventoryCost(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::ActualInventoryCost, objMsg.GetRow(), ToCurrency(dblData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetLandingPerUnit(CCMSGridMessage& objMsg, double dblData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::LandingPerUnit, objMsg.GetRow(), ToCurrency(dblData, 2));
}

//------------------------------------------------------------------------------
void CAPLineType::SetDetailNumber(CCMSGridMessage& objMsg, long lngData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::DetailNumber, objMsg.GetRow(), CGBLForm::ToString(lngData));
}

//------------------------------------------------------------------------------
void CAPLineType::SetJCReversalDetailNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::JCReversalDetailNumber, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetJCWIPDetailNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::JCWIPDetailNumber, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetTransactionNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::TransactionNumber, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetAllocationCode(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::AllocationCode, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetAllocationDescription(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Description, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetBatchCode(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::BatchCode, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetCostCode(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::CostCode, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetInvoiceNumber(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::InvoiceNumber, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetJob(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Job, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetLocation(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Location, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetPhase(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Phase, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetStock(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), szData);
	p_objGrid->QuickSetText(DetailColumns::Stock, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetVendor(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Vendor, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetExpenseAccountDescription(CCMSGridMessage& objMsg, const CString& szData) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::ExpenseAccountDescription, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetPrePaidAccountDescription(CCMSGridMessage& objMsg, const CString& szData) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::PrePaidAccountDescription, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
void CAPLineType::SetUniqueID(CCMSGridMessage& objMsg, ULONG lngData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::UniqueID, objMsg.GetRow(), CGBLForm::ToString(lngData));
}

//------------------------------------------------------------------------------
double CAPLineType::ToCDouble(const CString& szValue)
{
	CString value(szValue);
	CGBLText::StripCurrencySymbols(value, g_pGBLSystemInformationAPForms);
	return  _tstof(value);
}

//------------------------------------------------------------------------------
double CAPLineType::ToNDouble(const CString& szValue)
{
	CString value(szValue);
	CGBLText::StripNumberSymbols(value, g_pGBLSystemInformationAPForms);
	return  _tstof(value);
}

//------------------------------------------------------------------------------
double CAPLineType::ToPDouble(const CString& szValue)
{
	CString value(szValue);
	CGBLText::StripPercentSymbols(value, g_pGBLSystemInformationAPForms);
	return  _tstof(value);
}

//------------------------------------------------------------------------------
BOOL CAPLineType::ToBool(const CString& szValue)
{
	CString value(szValue);
	//1-24548 AES Removing the 0 will still cause the value to pass back a FALSE so that is not a problem, I need to remove
	//the 0 and . because sometimes the value that comes from the grid cell is 1.000.
	value.Remove('0');
	value.Remove('.');
	if ((value.Trim().CompareNoCase(_T("TRUE")) == 0) || (value.Trim().CompareNoCase(_T("T")) == 0) || (value.Trim() == _T("1")))
		return TRUE;
	else
		return FALSE;
}

//------------------------------------------------------------------------------
CString	CAPLineType::ToString(double dblValue, int nDecimals/*=4*/)
{
	return CGBLForm::ToString(dblValue, nDecimals);
}

//------------------------------------------------------------------------------
CString	CAPLineType::ToString(BOOL bolValue)
{
	return (bolValue ? _T("1") : _T("0"));
}

//------------------------------------------------------------------------------
CString	CAPLineType::ToCurrency(double dblValue, int nDecimals/*=2*/)
{
	return CGBLForm::ValueToCurrency(dblValue, nDecimals);
}

//------------------------------------------------------------------------------
CString	CAPLineType::ToPercent(double dblValue, int nDecimals/*=4*/)
{
	return CGBLForm::ToPercent(dblValue, nDecimals);
}

//------------------------------------------------------------------------------
CString CAPLineType::MakeErrorCaption(long lngRow)
{
	CString szCaption(CGBLResources::GetResourceString(IDS_AP_CAP_DETAILLINEINCOMPLETE));
	szCaption.Replace(_T("<TEXT1>"), CGBLForm::ToString(lngRow + 1));
	return szCaption;
}

//------------------------------------------------------------------------------
CString CAPLineType::MakeErrorMessage(const CAPLineType::error_list& list, const CString& szHeading)
{
	CString szErrors(_T(""));

	if (list.size() > 0)
	{
		szErrors = szHeading;
		error_list::const_iterator iter = list.begin();
		for (; iter != list.end(); iter++) szErrors += *iter;
	}

	return szErrors;
}

//------------------------------------------------------------------------------
CAPDirectLine::CAPDirectLine(void)
	: CAPLineType(DetailLineTypes::Direct)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Direct);
}

//------------------------------------------------------------------------------
BOOL CAPDirectLine::OnSetFocusRow(CCMSGridMessage& objMsg)
{
	const BOOL bolStatus = __super::OnSetFocusRow(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//we can delete this row if the grid is in edit mode and this is not a child line.
	p_objGrid->m_bDeleteRow = !IsChildLine(objMsg) && p_objGrid->m_bEditMode;

	return bolStatus;
}

//------------------------------------------------------------------------------
BOOL CAPDirectLine::IsDeletable(CCMSGridMessage& objMsg) const
{
	return !GetAllocationChildFlag(objMsg);
}

//------------------------------------------------------------------------------
INT32 CAPDirectLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	error_list	Errors;

	szCaption.Empty();
	szMessage.Empty();

	CString szData(_T(""));
	//Defect ID 1-25063, PGP(07/19/2006) - Added code to consider report only mode too to mandate expense account.
	const bool bolGLIntegrated = CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly();
	double dblValue = GetCostPerUnit(objMsg);
	long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;
	BOOL bolDescriptionRequired = FALSE;

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	if (dblValue == 0.0)	//cost per unit may not be zero
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::CostPerUnit;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_APCOSTPERUNIT));
		Errors.push_back(szData);
		bolDescriptionRequired = TRUE;
	}

	if (!bolGLIntegrated && bolDescriptionRequired)		//if we are not integrated, we must have either a description, a cost or both for a valid line
	{
		szData = GetDescription(objMsg);
		if (szData.IsEmpty())
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::DescOrStock;;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_DESCRIPTION));
			Errors.push_back(szData);
		}
	}
	else if (bolGLIntegrated)		//if we are integrated, we require an expense account and a cost to make a valid line
	{
		// validate GL account in GLExpenseAccount column
		szData = GetExpenseAccount(objMsg);
		// 1-29323 BK 3/28/08 during validation correct column isn't be validated, added param nCol to send column to validate
		//if (szData.IsEmpty() || !IsValidAccount(objMsg) )
		if (szData.IsEmpty() || !IsValidAccount(objMsg, DetailColumns::GLExpenseAccount))
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::GLExpenseAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_GLEXPACCOUNT));
			Errors.push_back(szData);
		}
	}

	szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_DIRECTEXPENSE_REQUIRE));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPDirectLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CAPLineType::InitializeLine(objMsg);
}

//------------------------------------------------------------------------------
void CAPDirectLine::Reset(CCMSGridMessage& objMsg)
{
	if (IsChildLine(objMsg)) return;	//if this is an allocation code child line, only the allocation line may directly change this line
	CAPLineType::Reset(objMsg);
}

//------------------------------------------------------------------------------
CString CAPDirectLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	CString szDescription(_T(""));

	//construct a status message that the parent may display to indicate where we are in the grid.
	if (GetAllocationChildFlag(objMsg))
		szDescription = GetAllocationDescription(objMsg);
	else
		szDescription = GetDescription(objMsg);

	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);

	return szMessage;
}

//------------------------------------------------------------------------------
void CAPDirectLine::FormatLine(CCMSGridMessage& objMsg)
{
	__super::FormatLine(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//format this line with the proper cell colors/alignment for display
	if (GetAllocationChildFlag(objMsg))
	{
		const long lngRow = objMsg.GetRow();

		p_objGrid->QuickSetBackColor(DetailColumns::LineType, lngRow, si->Drawing.Colors.Gray);
		p_objGrid->QuickSetBackColor(DetailColumns::DescOrStock, lngRow, si->Drawing.Colors.Gray);
		p_objGrid->QuickSetBackColor(DetailColumns::Quantity, lngRow, si->Drawing.Colors.Gray);
		if (GetQuantity(objMsg) < 0) p_objGrid->QuickSetBackColor(DetailColumns::Discount, lngRow, si->Drawing.Colors.Gray);
	}
}

//------------------------------------------------------------------------------
BOOL CAPDirectLine::IsChildLine(CCMSGridMessage& objMsg) const
{
	//is this line a child line which belongs to an allocation line?
	return GetAllocationChildFlag(objMsg) && GetUniqueID(objMsg) != 0;
}

//------------------------------------------------------------------------------
CString CAPDirectLine::GetDescription(CCMSGridMessage& objMsg) const
{
	if (GetAllocationChildFlag(objMsg))
		return __super::GetAllocationCode(objMsg);
	else
		return __super::GetDescription(objMsg);
}

//------------------------------------------------------------------------------
void CAPDirectLine::SetDescription(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (GetAllocationChildFlag(objMsg))
	{
		p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), szData);
		__super::SetAllocationCode(objMsg, szData);
	}
	else
		__super::SetDescription(objMsg, szData);
}

//------------------------------------------------------------------------------
void CAPDirectLine::SetUniqueID(CCMSGridMessage& objMsg, ULONG lngData)
{
	__super::SetUniqueID(objMsg, lngData);
	__super::SetAllocationChildFlag(objMsg, lngData != 0);
}

//------------------------------------------------------------------------------
CAPPrepaidLine::CAPPrepaidLine(void)
	: CAPLineType(DetailLineTypes::PrePaid)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::PrePaid);

	m_objCellProperties[DetailColumns::GLPrePaidAccount].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::ExpiryOrPayDate].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::CostCenter].BackColor = si->Drawing.Colors.Gray;
}

//------------------------------------------------------------------------------
void CAPPrepaidLine::OnCanMove(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (objMsg.GetOldCol() == DetailColumns::ExpiryOrPayDate)
	{
		CCMSDateCtrl* const p_objDateCtrl = p_objGrid->m_pDatePickerCtrl;
		CMS_VALID_POINTER(p_objDateCtrl, CCMSDateCtrl);

		COleDateTime dte;
		p_objDateCtrl->GetDate(dte);

		if (dte.GetStatus() == COleDateTime::invalid)
		{
			objMsg.SetReturnStatus(FALSE);

			dte = COleDateTime::GetCurrentTime();
			SetDate(objMsg, dte.Format(VAR_DATEVALUEONLY));

			CGBLForm::CMSMessageBox(p_objGrid, IDS_GL_ERR_MSG_INVALID_DATE, IDS_ERR_CAP_INVALID_DATE, MB_OK + MB_ICONERROR);

			p_objDateCtrl->SetDate(dte);

			CCMSMessageAPEnterBillsGotoCell	objNotify(ID_CMSMSG_AP_ENTERBILLS_GOTO_CELL, objMsg.GetOldRow(), objMsg.GetOldCol());
			objNotify.SetGrid(*p_objGrid);

			m_objPublisher.Notify(objNotify);
		}
	}
}

//------------------------------------------------------------------------------
INT32 CAPPrepaidLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	error_list	Errors;

	szCaption.Empty();
	szMessage.Empty();

	const bool bolGLIntegrated = CGBLModuleIntegrationHelper::IsGLIntegrated();
	const long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;
	COleDateTime	dtDate;
	CString szData(GetDate(objMsg));
	CString szDateError = EMPTY_STRING;

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	if (szData.IsEmpty() || !dtDate.ParseDateTime(szData, VAR_DATEVALUEONLY))
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::ExpiryOrPayDate;
		szDateError.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_ERR_AP_POSTINGVALIDATION_PREPDEXP_INVALID_DATE));
	}
	else if (!szData.IsEmpty() && dtDate.GetStatus() == COleDateTime::valid)
	{
		// 10/07/2019 CJB - PBI 51252 - Do not allow expense date before start of fiscal calendar
		COleDateTime odtStartDate = si->FiscalCalendar.StartDate;
		COleDateTime odtBlockDate = si->FiscalCalendar.BlockDate;
		CSimpleDate dteBlock(odtBlockDate.Format(VAR_DATEVALUEONLY));
		dteBlock.AddDays(1);
		COleDateTime odtBlockDateAdd(dteBlock.GetYear(), dteBlock.GetMonth(), dteBlock.GetDay(), 0, 0, 0);

		if (odtBlockDate < odtStartDate)
		{
			//Validate that the Prepaid Expense Date is >= the FC Start
			if (dtDate < odtStartDate)
			{
				if (intErrorColumn == -1) intErrorColumn = DetailColumns::ExpiryOrPayDate;
				// "The Prepaid Expense Date of <EXPENSEDATE> is before the fiscal calendar start date of <FCSTARTDATE>."
				szDateError.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_ERR_AP_POSTINGVALIDATION_PREPDEXP_DATEBEFOREFCSTARTDATE));
				szDateError.Replace(_T("<EXPENSEDATE>"), dtDate.Format(VAR_DATEVALUEONLY));
				szDateError.Replace(_T("<FCSTARTDATE>"), odtStartDate.Format(VAR_DATEVALUEONLY));
			}
		}
		else
		{
			//Validate that the Prepaid Expense Date is > the FC Block Date
			if (dtDate < odtBlockDateAdd)
			{
				if (intErrorColumn == -1) intErrorColumn = DetailColumns::ExpiryOrPayDate;
				// "The Prepaid Expense Date of <EXPENSEDATE> is before or on the fiscal calendar block date of <FCBLOCKDATE>."
				szDateError.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_ERR_AP_POSTINGVALIDATION_PREPDEXP_DATEBEFOREFCBLOCKDATE));
				szDateError.Replace(_T("<EXPENSEDATE>"), dtDate.Format(VAR_DATEVALUEONLY));
				szDateError.Replace(_T("<FCBLOCKDATE>"), odtBlockDate.Format(VAR_DATEVALUEONLY));
			}
		}
	}

	szData = GetDescription(objMsg);
	if (szData.IsEmpty())
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::DescOrStock;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_DESCRIPTION));
		Errors.push_back(szData);
	}

	if (bolGLIntegrated)
	{
		szData = GetExpenseAccount(objMsg);
		// 1-29323 BK 3/28/08 during validation correct column isn't be validated, added param nCol to send GLExpenseAccount column to validate
		if (szData.IsEmpty() || !IsValidAccount(objMsg, DetailColumns::GLExpenseAccount))
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::GLExpenseAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_GLEXPACCOUNT));
			Errors.push_back(szData);
		}

		szData = GetPrePaidAccount(objMsg);
		if (szData.IsEmpty() || !IsValidPrepaidAccount(objMsg))
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::GLPrePaidAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_GLPREPAIDACCOUNT));
			Errors.push_back(szData);
		}
	}

	// 10/07/2019 CJB - PBI 51252 - Do not allow expense date before start of fiscal calendar
	bool bolJustDate = false;
	if (!szDateError.IsEmpty())
	{
		if (Errors.size() == 0)
		{
			bolJustDate = true;
			szMessage = szDateError;
		}
		else
		{
			bolJustDate = false;
			szData.Format(_T("\n%s"), szDateError);
			Errors.push_back(szData);
		}
	}

	if (bolJustDate == false) szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_PREPAIDREQUIRES));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPPrepaidLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CAPLineType::InitializeLine(objMsg);
	SetDate(objMsg, si->ApplicationSettings.SystemDate.Format(VAR_DATEVALUEONLY));
	SetCostCenter(objMsg, L"");
}

//------------------------------------------------------------------------------
void CAPPrepaidLine::Reset(CCMSGridMessage& objMsg)
{
	CAPLineType::Reset(objMsg);
	SetDate(objMsg, si->ApplicationSettings.SystemDate.Format(VAR_DATEVALUEONLY));
}

//------------------------------------------------------------------------------
CString CAPPrepaidLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	// begbert 07-05-2006 1-24811 : display the Description as well
	CString szDescription(GetDescription(objMsg));
	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);

	//	szMessage.Format(_T("/ %s %d"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1);
	return szMessage;
}

//------------------------------------------------------------------------------
// InTimeTec: 12/23/2013: HS: 13840 - D_AP_GL Account Validation, Fund and Non-fund - D - Condition 8
void CAPPrepaidLine::EnableGLAccounts(CCMSGridMessage& objMsg)
{
	if (!IsValidAccount(objMsg, DetailColumns::GLExpenseAccount))
	{
		m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.White;
		m_objCellProperties[DetailColumns::GLExpenseAccount].Editable = TRUE;

		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CUGCell cell;
		p_objGrid->GetCell(DetailColumns::GLExpenseAccount, objMsg.GetRow(), &cell);
		cell.SetReadOnly(!p_objGrid->m_bEditMode || IsDeletedLineType());
		p_objGrid->SetCell(DetailColumns::GLExpenseAccount, objMsg.GetRow(), &cell);

		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bVisible = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bAllowEdit = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bAllowFocus = !IsDeletedLineType();
		p_objGrid->QuickSetBackColor(DetailColumns::GLExpenseAccount, objMsg.GetRow(), SI()->Drawing.Colors.White);
		if (IsDeletedLineType()) p_objGrid->QuickSetBackColor(DetailColumns::GLExpenseAccount, objMsg.GetRow(), SI()->Drawing.Colors.Gray);
	}

	if (!IsValidAccount(objMsg, DetailColumns::GLPrePaidAccount))
	{
		m_objCellProperties[DetailColumns::GLPrePaidAccount].BackColor = si->Drawing.Colors.White;
		m_objCellProperties[DetailColumns::GLPrePaidAccount].Editable = TRUE;

		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CUGCell cell;
		p_objGrid->GetCell(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), &cell);
		cell.SetReadOnly(!p_objGrid->m_bEditMode || IsDeletedLineType());
		p_objGrid->SetCell(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), &cell);

		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bVisible = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bAllowEdit = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bAllowFocus = !IsDeletedLineType();
		p_objGrid->QuickSetBackColor(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), SI()->Drawing.Colors.White);
		if (IsDeletedLineType()) p_objGrid->QuickSetBackColor(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), SI()->Drawing.Colors.Gray);
	}
}
// InTimeTec: End

//------------------------------------------------------------------------------
BOOL CAPPrepaidLine::IsValidPrepaidAccount(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	SetPrePaidAccountDescription(objMsg, _T(""));
	if (!CGBLModuleIntegrationHelper::IsGLIntegrated() || CGBLModuleIntegrationHelper::IsGLReportOnly()) return TRUE;	//!p_objGrid->m_pAccountControl) return TRUE;

	const CString szAccount(GetPrePaidAccount(objMsg));
	p_objGrid->m_pAccountControl->SetAccount(szAccount, true);

	const BOOL bolStatus = p_objGrid->m_pAccountControl->IsAccountValid();
	if (bolStatus) SetPrePaidAccountDescription(objMsg, p_objGrid->m_pAccountControl->GetDescription());

	return bolStatus;
}

//------------------------------------------------------------------------------
CAPFutureLine::CAPFutureLine(void)
	: CAPLineType(DetailLineTypes::Future)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Future);
	m_objCellProperties[DetailColumns::ExpiryOrPayDate].BackColor = si->Drawing.Colors.White;
	m_objCellProperties[DetailColumns::CostCenter].BackColor = si->Drawing.Colors.Gray;
}

//------------------------------------------------------------------------------
INT32 CAPFutureLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	error_list	Errors;

	szCaption.Empty();
	szMessage.Empty();

	const bool bolGLIntegrated = CGBLModuleIntegrationHelper::IsGLIntegrated();
	CString szData(GetDate(objMsg));
	long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;
	COleDateTime	dtDate;

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	//RS 02/06/2024 - Bug 63213 - Added check for Update Zero Payment Date
	if ((szData.IsEmpty() || szData == _T("00/00/0000")) && !si->ModuleSettings.APSettings.UpdateZeroPaymentDate)	//it's okay to not set the data on a future line
	{
		if (!dtDate.ParseDateTime(szData, VAR_DATEVALUEONLY))
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::ExpiryOrPayDate;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_APEXPDATE));
			Errors.push_back(szData);
		}
	}

	if (bolGLIntegrated)
	{
		szData = GetExpenseAccount(objMsg);
		// 1-29323 BK 3/28/08 during validation correct column isn't be validated, added param nCol to send GLExpenseAccount column to validate
		if (szData.IsEmpty() || !IsValidAccount(objMsg, DetailColumns::GLExpenseAccount))
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::GLExpenseAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_GLEXPACCOUNT));
			Errors.push_back(szData);
		}
	}

	szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_FUTURE_LIABILITY_REQUIRE));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPFutureLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CAPLineType::InitializeLine(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	CMS_VALID_POINTER(p_objGrid->m_pDatePickerCtrl, CCMSDateCtrl);

	SetDate(objMsg, _T("00/00/0000"));
	p_objGrid->m_pDatePickerCtrl->SetDisplayMode(CCMSDateCtrl::CMSDATE_DISP_MODE_SHOWZEROS);
	SetCostCenter(objMsg, L"");
}

//------------------------------------------------------------------------------
void CAPFutureLine::Reset(CCMSGridMessage& objMsg)
{
	CAPLineType::Reset(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	CMS_VALID_POINTER(p_objGrid->m_pDatePickerCtrl, CCMSDateCtrl);

	SetDate(objMsg, _T("00/00/0000"));
	p_objGrid->m_pDatePickerCtrl->SetDisplayMode(CCMSDateCtrl::CMSDATE_DISP_MODE_SHOWZEROS);
}

//------------------------------------------------------------------------------
BOOL CAPFutureLine::OnSetFocusRow(CCMSGridMessage& objMsg)
{
	__super::OnSetFocusRow(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	CMS_VALID_POINTER(p_objGrid->m_pDatePickerCtrl, CCMSDateCtrl);

	p_objGrid->m_pDatePickerCtrl->SetDisplayMode(CCMSDateCtrl::CMSDATE_DISP_MODE_SHOWZEROS);
	if (GetDate(objMsg).IsEmpty()) SetDate(objMsg, _T("00/00/0000"));

	return TRUE;
}

//------------------------------------------------------------------------------
void	CAPFutureLine::FormatLine(CCMSGridMessage& objMsg)
{
	__super::FormatLine(objMsg);
	if (GetDate(objMsg).IsEmpty()) SetDate(objMsg, _T("00/00/0000"));
}

//------------------------------------------------------------------------------
CString CAPFutureLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	// begbert 07-05-2006 1-24811 : display the Description as well
	CString szDescription(GetDescription(objMsg));
	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);

	//	szMessage.Format(_T("/ %s %d"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1);
	return szMessage;
}

// InTimeTec: 12/23/2013: HS: 13840 - D_AP_GL Account Validation, Fund and Non-fund - D - Condition 8
// validate the GL accounts and enable the columns if they are not.
void CAPFutureLine::EnableGLAccounts(CCMSGridMessage& objMsg)
{
	if (!IsValidAccount(objMsg, DetailColumns::GLExpenseAccount))
	{
		m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.White;
		m_objCellProperties[DetailColumns::GLExpenseAccount].Editable = TRUE;

		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CUGCell cell;
		p_objGrid->GetCell(DetailColumns::GLExpenseAccount, objMsg.GetRow(), &cell);
		cell.SetReadOnly(!p_objGrid->m_bEditMode || IsDeletedLineType());
		p_objGrid->SetCell(DetailColumns::GLExpenseAccount, objMsg.GetRow(), &cell);

		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bVisible = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bAllowEdit = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLExpenseAccount)].bAllowFocus = !IsDeletedLineType();
		p_objGrid->QuickSetBackColor(DetailColumns::GLExpenseAccount, objMsg.GetRow(), SI()->Drawing.Colors.White);
		if (IsDeletedLineType()) p_objGrid->QuickSetBackColor(DetailColumns::GLExpenseAccount, objMsg.GetRow(), SI()->Drawing.Colors.Gray);
	}

	if (!IsValidAccount(objMsg, DetailColumns::GLPrePaidAccount))
	{
		m_objCellProperties[DetailColumns::GLPrePaidAccount].BackColor = si->Drawing.Colors.White;
		m_objCellProperties[DetailColumns::GLPrePaidAccount].Editable = TRUE;

		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CUGCell cell;
		p_objGrid->GetCell(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), &cell);
		cell.SetReadOnly(!p_objGrid->m_bEditMode || IsDeletedLineType());
		p_objGrid->SetCell(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), &cell);

		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bVisible = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bAllowEdit = TRUE;
		p_objGrid->m_mapcolumninfo[CGBLForm::ToString(DetailColumns::GLPrePaidAccount)].bAllowFocus = !IsDeletedLineType();
		p_objGrid->QuickSetBackColor(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), SI()->Drawing.Colors.White);
		if (IsDeletedLineType()) p_objGrid->QuickSetBackColor(DetailColumns::GLPrePaidAccount, objMsg.GetRow(), SI()->Drawing.Colors.Gray);
	}
}
// InTimeTec: End

//------------------------------------------------------------------------------
CAPInventoryLine::CAPInventoryLine(void)
	: CAPLineType(DetailLineTypes::Inventory)
	, m_szarrAutoFillExtraData()
	, m_vecSerialNumber()
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Inventory);
	m_objCellProperties[DetailColumns::DescOrStock].Title = CGBLResources::GetResourceString(IDS_LBL_STOCKNO);
	m_objCellProperties[DetailColumns::DescOrStock].ControlType = enuAutoFill;
	m_objCellProperties[DetailColumns::MLILocation].BackColor = si->ModulesInstalled.MultiLocationInventory.IsUsable ? si->Drawing.Colors.White : si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::MLILocation].Editable = si->ModulesInstalled.MultiLocationInventory.IsUsable ? TRUE : FALSE;
	m_objCellProperties[DetailColumns::MLILocation].Visible = si->ModulesInstalled.MultiLocationInventory.IsUsable ? TRUE : FALSE;
	m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.White;
	m_AlreadyInOnEditFinish = false; // begbert 06-28-2007 1-28070 : added this
}

//------------------------------------------------------------------------------
INT32 CAPInventoryLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	return IsValidLine(objMsg, szCaption, szMessage, true);
}
INT32 CAPInventoryLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage, bool bDoServerCalls)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	error_list	Errors;

	szCaption.Empty();
	szMessage.Empty();
	//1-24844 AES Inventory does not valid expense account. This is done in posting
//	const bool bolGLIntegrated = CGBLModuleIntegrationHelper::IsGLIntegrated();
	CString szData(GetStock(objMsg));
	long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	double dBuyConversion = 1.0;
	bool bWasVariant = false;
	// begbert 03-07-2009 1-32017 : We need the buy conversion, so call IsValidStockItem regardless of bDoServerCalls.
	if (szData.IsEmpty() || !IsValidStockItem(objMsg, false, bWasVariant, &dBuyConversion))
	{
		if (bWasVariant)
		{
			szCaption = L"Error";
			szMessage = L"You cannot purchase inventory variant items in AP.";
			SetStock(objMsg, L"");
			return DetailColumns::DescOrStock;
		}
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::DescOrStock;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_INVENTORY_STOCK));
		Errors.push_back(szData);
	}

	// begbert 05-19-2009 1-32616 : Pulled the check for blank out of the fix to 1-32086,
	//   because the check against blank doesn't do a server call and thus isn't a speed issue.
	if (GetSerialized(objMsg) && GetSerialNumber(objMsg).IsEmpty())
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::SerialNumber;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_NO_SERIAL_NUMBER));
		Errors.push_back(szData);
	}
	else
		// begbert 02-23-2009 1-32086 : There is now a passed-in parameter which allows this validation to be
		//   skipped, for use when all the lines are being saved and doing these on each line is slow and redundant.
		if (bDoServerCalls)
		{
			if (GetSerialized(objMsg) && !IsValidSerialNumber(objMsg, szData))
			{
				if (intErrorColumn == -1) intErrorColumn = DetailColumns::SerialNumber;
				Errors.push_back(szData);
			}
		}

	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	if (GetLotNumbered(objMsg) && GetLotNumber(objMsg).IsEmpty())
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::LotNumber;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_A_LOT_NUMBER));
		Errors.push_back(szData);
	}
	// InTimeTec: End

	szData = GetLotExpiryDate(objMsg);
	COleDateTime	dtDate;
	if (GetLotNumbered(objMsg) && (szData.IsEmpty() || !dtDate.ParseDateTime(szData, VAR_DATEVALUEONLY)))
	{
		if (intErrorColumn == -1) intErrorColumn = DetailColumns::ExpiryOrPayDate;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_LOT_EXPIRATION));
		Errors.push_back(szData);
	}

	// begbert 03-07-2009 1-32017 : Validate that the buy conversion doesn't push the unit cost out of range.

	double dCostPerUnit = GetCostPerUnit(objMsg);
	double dMax = 99999999.9999;
	double dMin = 0.0001;

	dMax *= dBuyConversion;
	dMin *= dBuyConversion;

	if (abs(dCostPerUnit) > abs(dMax))
	{
		CString szMaxVal, szMsg = RESSTRING(IDS_ERR_MAX_VALUE_EXCEEDED_MSG);

		dCostPerUnit = floor(dMax * 10000) / 10000;
		int nDecimalPlaces = 4;
		if (nDecimalPlaces == -1) nDecimalPlaces = CMS::GetSI()->Localization.CurrencyDecimalDigits;
		szMaxVal = CCMSDouble::GetFormattedValue(dCostPerUnit, nDecimalPlaces);

		szMsg.Replace(_T("<NAME OF FIELD>"), RESSTRING(IDS_AP_ENTERBILLS_COSTPER_UNIT));
		szMsg.Replace(_T("<MAXIMUM VALUE>"), szMaxVal);

		//CGBLForm::CMSMessageBox(NULL, 0, IDS_ERR_MAX_VALUE_EXCEEDED, MB_OK | MB_ICONEXCLAMATION, szMsg);
		SetCostPerUnit(objMsg, dCostPerUnit);
		p_objGrid->m_pCtrlHelper->UpdateVisibleCtrlText();
		intErrorColumn = DetailColumns::CostPerUnit;
		Errors.push_back(szMsg);
	}
	else if (dCostPerUnit != 0.0 && abs(dCostPerUnit) < abs(dMin))
	{
		CString szMinVal, szMsg = RESSTRING(IDS_ERR_MIN_VALUE_EXCEEDED_MSG);

		dCostPerUnit = ceil(dMin * 10000) / 10000;
		int nDecimalPlaces = 4;
		if (nDecimalPlaces == -1) nDecimalPlaces = CMS::GetSI()->Localization.CurrencyDecimalDigits;
		szMinVal = CCMSDouble::GetFormattedValue(dCostPerUnit, nDecimalPlaces);

		szMsg.Replace(_T("<NAME OF FIELD>"), RESSTRING(IDS_AP_ENTERBILLS_COSTPER_UNIT));
		szMsg.Replace(_T("<MINIMUM VALUE>"), szMinVal);

		//CGBLForm::CMSMessageBox(NULL, 0, IDS_ERR_MIN_VALUE_EXCEEDED, MB_OK | MB_ICONEXCLAMATION, szMsg);
		SetCostPerUnit(objMsg, dCostPerUnit);
		p_objGrid->m_pCtrlHelper->UpdateVisibleCtrlText();
		intErrorColumn = DetailColumns::CostPerUnit;
		Errors.push_back(szMsg);
	}


	//1-24844 AES Inventory does not valid expense account. This is done in posting
	/*if (bolGLIntegrated)
	{
		szData = GetExpenseAccount(objMsg);
		if (szData.IsEmpty() || !IsValidAccount(objMsg) )
		{
			if (intErrorColumn == -1) intErrorColumn = DetailColumns::GLExpenseAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_GLEXPACCOUNT) );
			Errors.push_back(szData);
		}
	}*/

	szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_INVENTORY_REQUIRE));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPInventoryLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CAPLineType::InitializeLine(objMsg);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, CGBLResources::GetResourceString(IDS_LBL_STOCKNO));
	SetCostCenter(objMsg, L"");
}

//------------------------------------------------------------------------------
void CAPInventoryLine::Reset(CCMSGridMessage& objMsg)
{
	CAPLineType::Reset(objMsg);
}

//------------------------------------------------------------------------------
CString CAPInventoryLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	// begbert 07-05-2006 1-24811 : display the Description as well
	// begbert 11-09-2012 PBI 1130 : display the ACTUAL description - the "GetDescription" function gets the stock number.
	CString szDescription(GetStockDescription(objMsg));
	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);

	//	szMessage.Format(_T("/ %s %d"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1);
	return szMessage;
}

//------------------------------------------------------------------------------
void CAPInventoryLine::OnSetFocus(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	__super::OnSetFocus(objMessage);

	InitStockColumn(objMessage);
	InitMLILocationColumn(objMessage);
	InitSerialNumberColumn(objMessage);

	p_objGrid->InitEmbeddedControls(true);

	GetSerialNumbers(objMessage);
}

//------------------------------------------------------------------------------
BOOL CAPInventoryLine::OnSetFocusRow(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolStatus = __super::OnSetFocusRow(objMsg);

	objMsg.SetCol(objMsg.GetNewCol());

	if (bolStatus)
	{
		InitStockColumn(objMsg);
		InitMLILocationColumn(objMsg);
		InitSerialNumberColumn(objMsg);

		p_objGrid->InitEmbeddedControls(true);
	}

	GetSerialNumbers(objMsg);

	return bolStatus;
}

//------------------------------------------------------------------------------
BOOL CAPInventoryLine::OnKillFocusCell(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolStatus = __super::OnKillFocusCell(objMsg);
	const int intCol = objMsg.GetOldCol();
	const CString szKey(CGBLForm::ToString(intCol));

	switch (intCol)
	{
	case DetailColumns::DescOrStock:
	{
		m_szLotWeLastGotAnExpirationFor = L"";	// begbert 08-15-2016 Bug 34320 : When the stock number changes, information for any previous lot number is no longer valid.

		const CString szValue(p_objGrid->QuickGetText(DetailColumns::DescOrStock, objMsg.GetRow()));
		SetDescription(objMsg, szValue);

		const BOOL bolSerialized = GetSerialized(objMsg);
		if (bolSerialized)
			p_objGrid->QuickSetBackColor(DetailColumns::SerialNumber, objMsg.GetRow(), si->Drawing.Colors.White);
		else
			p_objGrid->QuickSetBackColor(DetailColumns::SerialNumber, objMsg.GetRow(), si->Drawing.Colors.Gray);

		// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
		const BOOL bolLotNumbered = GetLotNumbered(objMsg);
		p_objGrid->QuickSetBackColor(DetailColumns::LotNumber, objMsg.GetRow(), bolLotNumbered ? si->Drawing.Colors.White : si->Drawing.Colors.Gray);
		p_objGrid->QuickSetBackColor(DetailColumns::LotExpiryDate, objMsg.GetRow(), bolLotNumbered ? si->Drawing.Colors.White : si->Drawing.Colors.Gray);
		if (!bolLotNumbered || GetLotExpiryDate(objMsg).IsEmpty())
			SetLotExpiryDate(objMsg, bolLotNumbered ? si->ApplicationSettings.SystemDate.Format(VAR_DATEVALUEONLY) : L"");
		// InTimeTec: End
	}
	break;

	case DetailColumns::CostPerUnit:
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::CostPerUnit));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		//RS - 01/24/2023 - Bug 61268 - Do not allow negative Cost Per Unit
		colprops.bAllowNegNumbers = false;
	}
	break;
	case DetailColumns::LotNumber:
	{
		SetLotNumber(objMsg, GetLotNumber(objMsg));
	}
	break;
	};

	return bolStatus;
}

//------------------------------------------------------------------------------
BOOL CAPInventoryLine::OnSetFocusCell(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolStatus = __super::OnSetFocusCell(objMsg);

	if (bolStatus)
	{
		const int intCol = objMsg.GetCol();
		objMsg.SetCol(objMsg.GetNewCol());

		switch (objMsg.GetNewCol())
		{
		case DetailColumns::DescOrStock:
			InitStockColumn(objMsg);
			break;
		case DetailColumns::MLILocation:
			InitMLILocationColumn(objMsg);
			break;
		case DetailColumns::SerialNumber:
			InitSerialNumberColumn(objMsg);
			GetSerialNumbers(objMsg);
			break;
			// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
		case DetailColumns::LotNumber:
			InitLotNumberColumn(objMsg);
			m_szLotWeLastGotAnExpirationFor = GetLotNumber(objMsg);	// begbert 08-18-2016 Bug 34320 : The value that's in here when we enter the cell is assumed to have previously had its expiry fetched.
			break;
			// InTimeTec: End
		case DetailColumns::CostPerUnit://Defect ID 1-30265, PGP(07-13-2009)
		{
			const CString szKey(CGBLForm::ToString(DetailColumns::CostPerUnit));
			ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

			CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
			colprops.bAllowNegNumbers = false;
		}
		break;
		};

		p_objGrid->InitEmbeddedControls(true);

		objMsg.SetCol(intCol);
	}

	return bolStatus;
}

//------------------------------------------------------------------------------
void CAPInventoryLine::OnAutoFillConfigure(CCMSGridMessage& objMsg)
{
	CCMSGridAutoFillEdit* const pEdit = objMsg.GetAutoFillControl();
	CMS_VALID_POINTER(pEdit, CCMSGridAutoFillEdit);

	switch (objMsg.GetCol())
	{
	case DetailColumns::SerialNumber:
		pEdit->SetFilterID(_T("LKP_SERIAL"));
		pEdit->SetFilterParams(_T("strStock"), GetDescription(objMsg));
		pEdit->SetFilterParams(_T("strLocation"), si->CompanySettings.DefaultLocation);
		break;
	}

	m_szarrAutoFillExtraData.RemoveAll();

	m_szarrAutoFillExtraData.Add(_T("strStock"));
	m_szarrAutoFillExtraData.Add(GetDescription(objMsg));
	m_szarrAutoFillExtraData.Add(_T("strLocation"));
	m_szarrAutoFillExtraData.Add(si->CompanySettings.DefaultLocation);
	m_szarrAutoFillExtraData.Add(_T("strMLILocation"));

	if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
	{
		m_szarrAutoFillExtraData.Add(GetMLILocation(objMsg));
		pEdit->SetFilterParams(_T("strMLILocation"), GetMLILocation(objMsg));
	}
	else
	{
		m_szarrAutoFillExtraData.Add(si->CompanySettings.DefaultLocation);
		pEdit->SetFilterParams(_T("strMLILocation"), si->CompanySettings.DefaultLocation);
	}
	pEdit->SetDataExtraFields(&m_szarrAutoFillExtraData);
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::OnFetchSuccess(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//force formatting on the fetched account number
	const CString szAccount(GetExpenseAccount(objMsg));
	// Bug 313 (1-36735) BK 2/4/13 added true so when a record is retrieved the account number will be updated
	SetExpenseAccount(objMsg, szAccount, true);
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::OnCanMove(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (objMsg.GetOldCol() == DetailColumns::LotExpiryDate)
	{
		CCMSDateCtrl* const p_objDateCtrl = p_objGrid->m_pDatePickerCtrl;
		CMS_VALID_POINTER(p_objDateCtrl, CCMSDateCtrl);

		COleDateTime dte;
		p_objDateCtrl->GetDate(dte);

		if (p_objDateCtrl->IsWindowVisible() && dte.GetStatus() == COleDateTime::invalid)
		{
			objMsg.SetReturnStatus(FALSE);

			CGBLForm::CMSMessageBox(p_objGrid, IDS_GL_ERR_MSG_INVALID_DATE, IDS_ERR_CAP_INVALID_DATE, MB_OK + MB_ICONERROR);

			dte = COleDateTime::GetCurrentTime();
			p_objDateCtrl->SetDate(dte);

			CCMSMessageAPEnterBillsGotoCell	objNotify(ID_CMSMSG_AP_ENTERBILLS_GOTO_CELL, objMsg.GetOldRow(), objMsg.GetOldCol());
			objNotify.SetGrid(*p_objGrid);

			m_objPublisher.Notify(objNotify);
		}
	}

	if (!objMsg.GetReturnStatus())
		return;
	else if (objMsg.GetOldRow() != objMsg.GetNewRow())
	{
		const long lngSaveRow = objMsg.GetRow();
		objMsg.SetRow(objMsg.GetOldRow());
		if (abs(GetQuantity(objMsg)) > 1) GenerateSerialLines(objMsg);
		objMsg.SetRow(lngSaveRow);
	}
}

//------------------------------------------------------------------------------
BOOL CAPInventoryLine::OnEditFinish(CCMSGridMessage& objMsg)
{
	// begbert 06-28-2007 1-28070 : Prevent recursive OnEditFinish() calls occurring if/when the error message box is shown.
	if (m_AlreadyInOnEditFinish) return TRUE;
	m_AlreadyInOnEditFinish = true;

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	BOOL bolStatus = __super::OnEditFinish(objMsg);

	if (bolStatus && objMsg.GetCol() == DetailColumns::DescOrStock)
	{
		CString szControlText(_T(""));
		CMS_VALID_POINTER(objMsg.GetAutoFillControl(), CCMSGridAutoFillEdit);
		if (objMsg.GetAutoFillControl()) objMsg.GetAutoFillControl()->GetWindowText(szControlText);

		if (!szControlText.IsEmpty())
		{
			bool bWasVariant = false;

			SetStock(objMsg, szControlText);
			// begbert 01-21-2009 1-31641 : Added 'true' parameter to tell it to also
			//   populate the row's fields with the data from the found stock item.
			objMsg.SetReturnStatus(bolStatus = IsValidStockItem(objMsg, true, bWasVariant));

			if (!bolStatus)
			{
				if (bWasVariant)
					CGBLForm::CMSMessageBox(p_objGrid, 0, 0, MB_OK | MB_ICONERROR, L"You cannot purchase inventory variant items in AP.", L"Error");
				else
					CGBLForm::CMSMessageBox(p_objGrid, IDS_VAL_INV_STOCK_ITEM, IDS_INVALID_STKNUMBER, MB_OK + MB_ICONERROR);

				szControlText = L"";	// Clear the field.
				if (objMsg.GetAutoFillControl())
					objMsg.GetAutoFillControl()->SetWindowText(_T(""));	// Clear the visible control

				// begbert 12-16-2020 PBI 55984 : Mark the row as being populated, since it partially is
				//   and if we don't flag it as such the incomplete row will not be properly validated.
				SetPopulated(objMsg, TRUE);
			}
			else if (objMsg.GetAutoFillControl())
			{
				objMsg.GetAutoFillControl()->SetWindowText(GetStock(objMsg));
				objMsg.GetAutoFillControl()->DoFetch();	// begbert 09-21-2007 1-28272 : do a fetch to update associated fields.
			}

			//Defect ID 1-25059, PGP(07/19/2006)
			SetStock(objMsg, szControlText);
		}
	}

	m_AlreadyInOnEditFinish = false;	// begbert 06-28-2007 1-28070 : restore value to true, allowing subsequent OnEditFinish() calls.
	return bolStatus;
}


void CAPInventoryLine::OnBeforeSave(CCMSGridMessage& objMsg)
{
	// begbert 06-14-2006 1-14701
	//   This function is called before the record saving process gets started and
	// exists ONLY to allow serialized inventory items to generate more serial numbers
	// if necessary.
	// Though this does cancel saving, it should NOT be used to prevent saves on invalid
	// data;  use the various IsValidLine functions for that.  The only reason that
	// method wasn't used in this case was because problems occurred due to the serial
	// number process generating additional lines mid-validate.

	// begbert 05-19-2009 1-32616 : If the field is completely *blank*, though, let if
	// fall through and fail validation due to that.  When they give us a serial to work
	// with, *then* we can generate others from it.
	if (GetSerialized(objMsg) &&
		abs(GetQuantity(objMsg)) > 1 &&
		GetSerialNumber(objMsg) != EMPTY_STRING)
	{
		GenerateSerialLines(objMsg);
		((CCMSMessageAPEnterBillsBeforeSave*)&objMsg)->SetCancelSave(true);
	}
}

//------------------------------------------------------------------------------
// begbert 11-09-2012 PBI 1130 : Added this function which returns the stock item description.
CString CAPInventoryLine::GetStockDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Description, objMsg.GetRow());
}

//------------------------------------------------------------------------------
CString CAPInventoryLine::GetDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::DescOrStock, objMsg.GetRow());
}

//------------------------------------------------------------------------------
void CAPInventoryLine::SetDescription(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::Stock, objMsg.GetRow(), szData);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
CString CAPInventoryLine::GetStock(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::Stock, objMsg.GetRow());
}

//------------------------------------------------------------------------------
void CAPInventoryLine::SetStock(CCMSGridMessage& objMsg, const CString& szData)
{
	SetDescription(objMsg, szData);
}

//------------------------------------------------------------------------------
void CAPInventoryLine::FormatLine(CCMSGridMessage& objMsg)
{
	__super::FormatLine(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolSerialized(GetSerialized(objMsg));
	p_objGrid->QuickSetBackColor(DetailColumns::SerialNumber, objMsg.GetRow(), bolSerialized ? si->Drawing.Colors.White : si->Drawing.Colors.Gray);

	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	const BOOL bolLotNumbered(GetLotNumbered(objMsg));
	p_objGrid->QuickSetBackColor(DetailColumns::LotNumber, objMsg.GetRow(), bolLotNumbered ? si->Drawing.Colors.White : si->Drawing.Colors.Gray);
	p_objGrid->QuickSetBackColor(DetailColumns::LotExpiryDate, objMsg.GetRow(), bolLotNumbered ? si->Drawing.Colors.White : si->Drawing.Colors.Gray);
	// InTimeTec: End

	const long nRow = objMsg.GetRow();
	CUGCell cell;

	p_objGrid->GetCell(DetailColumns::GLExpenseAccount, nRow, &cell);
	cell.SetReadOnly(true);
	p_objGrid->SetCell(DetailColumns::GLExpenseAccount, nRow, &cell);

	p_objGrid->QuickSetBackColor(DetailColumns::GLExpenseAccount, nRow, si->Drawing.Colors.Gray);
	p_objGrid->QuickSetBackColor(DetailColumns::CostCenter, nRow, si->Drawing.Colors.Gray);
}

//------------------------------------------------------------------------------
void CAPInventoryLine::InitializeDescription(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), GetStock(objMsg));
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::InitStockColumn(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
	ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

	CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
	colprops.nDataType = GRD_GRIDAUTOFILL;

	CCMSGridAutoFillEdit clsAutoFill;

	clsAutoFill.SetDataModuleName(_T("IN"));
	clsAutoFill.SetDataModuleID(IDS_IN_MODULE);
	clsAutoFill.SetDataFormName(_T("IN_MASTERAPSTYLE"));
	clsAutoFill.SetDataAutoFillName(_T("IN_MASTER"));
	clsAutoFill.SetDataLookupID(LKP_IN_STOCKNUMBER_PURCH); //LKK 6/3/08 1-29911 new lookup
	clsAutoFill.SetAutoFillKey(_T("strStock"));
	clsAutoFill.SetDataFetchRecord(false);
	// 1-29495 BK 4/18/08 added filter for MLI and non-MLI lookup
	clsAutoFill.SetFilterParams(_T("STRLOCATION"), CMS::GetSI()->CompanySettings.DefaultLocation);

	if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
	{
		//LKK 6/3/08 1-29911 new lookup
		//clsAutoFill.SetDataLookupID(LKP_IN_STOCKNUMBER_AP_LOC); //1-29911
		clsAutoFill.SetDataLookupID(LKP_IN_STOCKNUMBER_MLI_PURCH);
		clsAutoFill.MapFieldToGridColumn(_T("strMLILocation"), DetailColumns::MLILocation);
		clsAutoFill.SetFlagFillExtraParamsFromLookup(true);
	}
	clsAutoFill.MapFieldToGridColumn(_T("strGLControlAcct"), DetailColumns::GLExpenseAccount);
	clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
	clsAutoFill.MapFieldToGridColumn(_T("bolUseVariants"), DetailColumns::UsingVariants);
	clsAutoFill.MapFieldToGridColumn(_T("bolSerializedFlag"), DetailColumns::Serialized);
	// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
	clsAutoFill.MapFieldToGridColumn(_T("bolLotInventoryFlag"), DetailColumns::LotNumbered);
	clsAutoFill.MapFieldToGridColumn(_T("strLotNumber"), DetailColumns::LotNumber);
	clsAutoFill.MapFieldToGridColumn(_T("dteLotExpiration"), DetailColumns::LotExpiryDate);
	// InTimeTec: End
	//clsAutoFill.MapFieldToGridColumn(_T("curLastCost"), DetailColumns::CostPerUnit);
	clsAutoFill.MapFieldToGridColumn(_T("strLocation"), DetailColumns::Location);
	// 03/05/2012 CJB - AP Add List Price to Enter Bills  1000009
	if (CMS::GetSI()->CustomModInstalled(AP_ADD_LIST_PRICE_TO_ENTER_BILLS))
	{
		clsAutoFill.MapFieldToGridColumn(_T("curPrice1"), DetailColumns::ListPrice);
	}
	clsAutoFill.m_bAddOnFly = true;
	clsAutoFill.m_bViewForm = true;
	clsAutoFill.AssignConfigurator((CCMSNotifyEnabledGrid*)p_objGrid);

	p_objGrid->AssignAutoFillConfigurationData(DetailColumns::DescOrStock, clsAutoFill);
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::InitMLILocationColumn(CCMSGridMessage& objMsg) const
{
	if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
	{
		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CMS_VALID_POINTER(p_objGrid, CCMSGrid);

		const CString szKey(CGBLForm::ToString(DetailColumns::MLILocation));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = GRD_GRIDAUTOFILL;

		CCMSGridAutoFillEdit clsAutoFill;

		clsAutoFill.SetDataModuleName(_T("IN"));
		clsAutoFill.SetDataModuleID(IDS_IN_MODULE);
		clsAutoFill.SetDataFormName(_T("IN_MASTERAPSTYLE"));
		clsAutoFill.SetDataAutoFillName(_T("IN_MASTER.strMLILocation.STOCKLOC_AUTO"));
		clsAutoFill.SetDataLookupID(LKP_IN_LOCATION);
		clsAutoFill.SetAutoFillKey(_T("strMLILocation"));
		clsAutoFill.AddKeyInfoColumn(DetailColumns::DescOrStock, _T("strStock"));
		clsAutoFill.MapFieldToGridColumn(_T("strGLControlAcct"), DetailColumns::GLExpenseAccount);
		clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
		clsAutoFill.MapFieldToGridColumn(_T("bolUseVariants"), DetailColumns::UsingVariants);
		clsAutoFill.MapFieldToGridColumn(_T("bolSerializedFlag"), DetailColumns::Serialized);
		// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
		clsAutoFill.MapFieldToGridColumn(_T("bolLotInventoryFlag"), DetailColumns::LotNumbered);
		// begbert 08-16-2016 Bug 34320 : These fields aren't returned by the IN_MASTERAPSTYLE call, so
		//   this stuff was erroneously blanking the fields out.  Actually MOST of the fields here aren't
		//   returned by that call; who knows what the past coders were thinking, but only these two are
		//   causing known problems at the moment so these are the only two I'm removing right now.
//		clsAutoFill.MapFieldToGridColumn(_T("strLotNumber"), DetailColumns::LotNumber);
//		clsAutoFill.MapFieldToGridColumn(_T("dteLotExpiration"), DetailColumns::LotExpiryDate);
		// InTimeTec: End
		// begbert 01-21-2009 1-31641 : Don't populate CostPerUnit here; it needs special handling
		//clsAutoFill.MapFieldToGridColumn(_T("curLastCost"),DetailColumns::CostPerUnit);
		clsAutoFill.m_bAddOnFly = false;
		clsAutoFill.m_bViewForm = false;
		clsAutoFill.AssignConfigurator((CCMSNotifyEnabledGrid*)p_objGrid);

		p_objGrid->AssignAutoFillConfigurationData(DetailColumns::MLILocation, clsAutoFill);
	}
}

//------------------------------------------------------------------------------
void CAPInventoryLine::InitSerialNumberColumn(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	InitStockColumn(objMsg);
	InitMLILocationColumn(objMsg);

	const double dblQuantity = GetQuantity(objMsg);
	if (dblQuantity < 0.0 && GetSerialized(objMsg))
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::SerialNumber));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = GRD_GRIDAUTOFILL;

		CCMSGridAutoFillEdit clsAutoFill;

		clsAutoFill.SetDataModuleName(_T("IN"));
		clsAutoFill.SetDataModuleID(IDS_IN_MODULE);
		clsAutoFill.SetDataFormName(_T("IN_CostQuntity"));
		clsAutoFill.SetDataFetchRecord(false);
		clsAutoFill.SetAutoFillKey(_T("strSerialNumber"));

		if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
		{
			clsAutoFill.SetDataLookupID(LKP_AP_SERIAL);
			clsAutoFill.SetDataAutoFillName(_T("IN_COSTQUANTITY.STRSERIALNUMBER.ID_SERIAL_NUM"));
		}
		else
		{
			clsAutoFill.SetDataLookupID(LKP_AP_SERIAL_NON_MLI);
			clsAutoFill.SetDataAutoFillName(_T("IN_COSTQUANTITY.STRSERIALNUMBER.ID_SERIAL_NUM_NON_MLI"));
		}

		clsAutoFill.m_bAddOnFly = true;
		clsAutoFill.m_bViewForm = true;
		clsAutoFill.AssignConfigurator((CCMSNotifyEnabledGrid*)p_objGrid);
		p_objGrid->AssignAutoFillConfigurationData(DetailColumns::SerialNumber, clsAutoFill);
	}
	else
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::SerialNumber));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = UGCELLDATA_STRING;
		colprops.bForceUpperCase = true;//Defect ID 1-24716, PGP(06/22/2006)
		colprops.nMaxDataWidth = 20; // begbert 07-06-2009 1-32645 : limit serial number width
	}
}

//------------------------------------------------------------------------------
// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
void CAPInventoryLine::InitLotNumberColumn(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const CString szKey(CGBLForm::ToString(DetailColumns::LotNumber));
	ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

	CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
	colprops.nDataType = GRD_GRIDAUTOFILL;

	CCMSGridAutoFillEdit clsAutoFill;
	clsAutoFill.SetDataLookupID(LKP_IN_LOTNUMBERS);
	clsAutoFill.SetDataModuleName(_T("IN"));
	clsAutoFill.SetDataModuleID(IDS_IN_MODULE);
	clsAutoFill.SetDataFormName(_T("IN_COSTQUANTITY.STRLOTNUMBER.FLT_LOT_NUMBERS_DEFAULT"));
	clsAutoFill.SetDataFetchRecord(false);
	clsAutoFill.SetAutoFillKey(_T("strLotNumber"));
	clsAutoFill.SetFilterID(_T("FLT_LOT_NUMBERS_DEFAULT"));
	clsAutoFill.m_bAddOnFly = true;
	clsAutoFill.m_bViewForm = true;
	clsAutoFill.SetFilterParams(_T("strStock"), GetStock(objMsg));
	clsAutoFill.SetFilterParams(_T("STRLOCATION"), CMS::GetSI()->CompanySettings.DefaultLocation);

	clsAutoFill.AssignConfigurator((CCMSNotifyEnabledGrid*)p_objGrid);
	p_objGrid->AssignAutoFillConfigurationData(DetailColumns::LotNumber, clsAutoFill);
}



//------------------------------------------------------------------------------
BOOL CAPInventoryLine::IsValidStockItem(CCMSGridMessage& objMsg, bool bPopulateRow, bool& bWasItAVariant, double* pBuyConversion /*=NULL*/)
{
	bWasItAVariant = false;

	// begbert 08-10-2016 Bug 34662 : Blank stock numbers are not valid.
	if (GetStock(objMsg) == L"") return false;

	bool							bolStatus = false;
	CCMSDataAdapter	objDA(CMSStrings::XMLTags::GET, _T("IN"), _T("IN_MASTER"));

	CStringArray	szarrValues;
	szarrValues.Add(_T("strStock"));
	szarrValues.Add(GetStock(objMsg));

	szarrValues.Add(_T("strMLILocation"));
	szarrValues.Add(si->ModulesInstalled.MultiLocationInventory.IsUsable ? GetMLILocation(objMsg) : GetLocation(objMsg));

	szarrValues.Add(_T("strLocation"));
	szarrValues.Add(GetLocation(objMsg));

	CDataSet		objDS;
	if (objDA.GetData(objDS, szarrValues) != rcSuccess) return false;

	if (objDS.TableExists(CMSStrings::XMLTags::Table))
	{
		CDataTable	objDT;
		objDS.GetTable(CMSStrings::XMLTags::Table, &objDT);

		if (objDT.getRowCount() && objDT.getColumnCount())
		{
			CDataRow	objDR;
			objDT.GetRow(0, &objDR);

			if (objDR.XMLBOOL(L"bolUseVariants", false))
			{
				bWasItAVariant = true;
				return false;
			}

			// begbert 03-07-2009 1-32017 : Set the BuyConversion variable
			//   even if we're not populating the rest of the row.
			double dblBuyConversion = objDR.XMLDbl(_T("decBuyConversion"), false);
			dblBuyConversion = dblBuyConversion == 0.0 ? 1.0 : dblBuyConversion;
			if (pBuyConversion) *pBuyConversion = dblBuyConversion;

			// begbert 03-17-2017 Bug 36136 : moved this above the 'bPopulateRow' check because we need aliases to be replaced.
			SetStock(objMsg, objDR.XMLStr(_T("strStock"), false));
			SetMLILocation(objMsg, objDR.XMLStr(_T("strMLILocation"), false));
			SetLocation(objMsg, objDR.XMLStr(_T("strLocation"), false));

			// begbert 03-07-2009 1-32017 : moved this in here so that the
			//   BuyConversion variable will be set regardless of bPopulateRow.
			if (!bPopulateRow)
			{
				objDR.Dispose();
				objDT.Dispose();
				objDS.Dispose();
				return true;	// begbert 01-20-2009 1-31641 : No need to continue; we now know it's valid.
			}


			double dblCurLastCost = objDR.XMLDbl(_T("curLastCost"), false);

			// begbert 11-05-2009 1-30187 : check for an alternate vendor to use the last cost from if available.
			dblCurLastCost = GetINAltVendorInfoLastCost(objMsg, dblCurLastCost);

			//Defect ID 1-29910, PGP(08-03-2009) Calculate cost per unit using buy conversion.
			// begbert 01-21-2009 1-31641 : removed an unnecessary and incorrect conditional.
			SetCostPerUnit(objMsg, dblCurLastCost / dblBuyConversion);

			objDR.Dispose();

			bolStatus = true;
		}

		objDT.Dispose();
	}

	objDS.Dispose();

	return bolStatus;
}

//------------------------------------------------------------------------------
// begbert 11-04-2009 1-30187 : Largely duplicated from CLTDetailBase::GetINAltVendorInfo
//   Get the last cost from the Alternate Vendor record, if one exists for this vendor and stock item.
CCMSDouble CAPInventoryLine::GetINAltVendorInfoLastCost(CCMSGridMessage& objMsg, CCMSDouble dLastCost)
{
	ASSERT(this != NULL);
	if (this == NULL) return false;

	using namespace CMSStrings;

	CCMSDouble dUnitCost, dTax, dFreight, dDiscount;
	CString    szVenStock = EMPTY_STRING;

	const CString szAccount(GetExpenseAccount(objMsg));
	CCMSMessageAPEnterBillsRequestHeader objHeader;
	m_objPublisher.Notify(objHeader);

	CDataSet     objDS;
	CXMLDocument xmlDoc(XMLTags::Root);
	CXMLElement	 eleRoot = xmlDoc.GetDocumentElement();
	CXMLElement  eleTable = eleRoot.AddNewChild(XMLTags::TABLE);
	CXMLElement  eleRecord = eleTable.AddNewChild(XMLTags::Record);

	eleRoot.AddNewChild(CMSStrings::XMLTags::Direction, CMSStrings::XMLTags::Current);
	eleRecord.AddNewChild(_T("strVendor"), objHeader.GetVendor());
	eleRecord.AddNewChild(_T("strStock"), GetStock(objMsg));
	eleRecord.AddNewChild(_T("strLocation"), GetLocation(objMsg));
	if (CMS::GetSI()->ModulesInstalled.MultiLocationInventory.IsUsable)
		eleRecord.AddNewChild(_T("strMLILocation"), GetMLILocation(objMsg));
	else
		eleRecord.AddNewChild(_T("strMLILocation"), GetLocation(objMsg));

	CCMSWaitCursor c;
	CCMSDataAdapter	objDA(XMLTags::GET, _T("IN"), _T("IN_AlternateVendor"));
	if (objDA.GetData(xmlDoc, objDS) == rcSuccess)
	{
		if (objDS.TableExists(XMLTags::Table))
		{
			CDataTable	objDT;
			objDS.GetTable(XMLTags::Table, &objDT);
			if (objDT.getRowCount() && objDT.getColumnCount())
			{
				CDataRow objDR;
				objDT.GetRow(0, &objDR);
				dLastCost = objDR.XMLDbl(_T("curLastCost"));
				objDR.Dispose();
			}
			objDT.Dispose();
		}
		objDS.Dispose();
	}
	c.Restore();


	return dLastCost;
}

//------------------------------------------------------------------------------
BOOL	CAPInventoryLine::IsValidSerialNumber(CCMSGridMessage& objMsg, CString& szErrorMessage)
{
	CXML objXML;
	const CString szSerialNumber(GetSerialNumber(objMsg));
	const double dblQuantity = GetQuantity(objMsg);

	GetSerialNumbers(objMsg, TRUE);

	if (CGBLModuleIntegrationHelper::IsINIntegrated())
	{
		objXML.MakeXMLCommand(_T("GET"), _T("AP"), _T("GETSERIALNUMBER"));
		objXML.MakeXMLConnection(_T("Connection"), _T("10"), _T("300"), CTY_COMPANYSERVER);
		objXML.MakeCOMPANYINFO();

		objXML.MakeNode(_T("DIRECTION"), _T("CURRENT"), 1, XML_ATTRIBUTE, true);
		objXML.MakeNode(_T("TABLE"), _T(""), 1, XML_STARTELEMENT);				//	need a table node
		objXML.MakeNode(_T("RECORD"), _T(""), 2, XML_STARTELEMENT);			//	need a record node
		objXML.MakeNode(_T("strStock"), GetStock(objMsg), 3, XML_ATTRIBUTE, true);
		objXML.MakeNode(_T("strSerialNumber"), szSerialNumber, 3, XML_ATTRIBUTE, true);

		if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
		{
			objXML.MakeNode(_T("strMLILocation"), GetMLILocation(objMsg), 3, XML_ATTRIBUTE, true);
		}

		objXML.MakeNode(_T("RECORD"), _T(""), 2, XML_ENDELEMENT);				//	complete the ending node record
		objXML.MakeNode(_T("TABLE"), _T(""), 1, XML_ENDELEMENT);					//	complete the end node table
		objXML.GetXMLFormat();
	}

	const CString szValidationText(_T("<strSerialNumber>") + szSerialNumber + _T("</strSerialNumber>"));
	const CString szResult(CGBLModuleIntegrationHelper::IsINIntegrated() ? objXML.SendXML().copy() : (dblQuantity > 0 ? _T("") : szValidationText));
	BOOL bolStatus = FALSE;
	std::vector<CString>::const_iterator iter = m_vecSerialNumber.end();

	if (dblQuantity > 0.0)
	{
		//m_vecSerialNumber is built on entering the serial number cell
		iter = std::find(m_vecSerialNumber.begin(), m_vecSerialNumber.end(), szSerialNumber);
		//purchasing material, must be a new serial number so we don't want to find this serial number
		bolStatus = (szResult.Find(szValidationText) < 0 && iter == m_vecSerialNumber.end() && !szSerialNumber.IsEmpty());
		if (!bolStatus) szErrorMessage.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_NEW_SERIAL_NUMBER));
	}
	else
	{
		//m_vecSerialNumber is built on entering the serial number cell
		iter = std::find(m_vecSerialNumber.begin(), m_vecSerialNumber.end(), szSerialNumber);
		//returning material, so serial number must exist but it can't duplicate another serial number in the grid
		bolStatus = (szResult.Find(szValidationText) > -1 && iter == m_vecSerialNumber.end() && !szSerialNumber.IsEmpty());
		if (!bolStatus)
		{
			szErrorMessage = CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_SERIAL_NO_MISSING);
			szErrorMessage.Replace(_T("<TEXT1>"), szSerialNumber);
		}
	}

	return bolStatus;
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::GetSerialNumbers(CCMSGridMessage& objMsg, BOOL bolEraseVec)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//empty the vector in which we will store the serial numbers
	if (bolEraseVec) m_vecSerialNumber.erase(m_vecSerialNumber.begin(), m_vecSerialNumber.end());

	//if this stock item is not serialized, no point in getting serial numbers.
	//also, we will only get them just before we enter the serial number cell.
	//we want to capture these for use in validation when we exit the serial number cell
	if (!GetSerialized(objMsg)) return;

	//add any serial numbers currently used in the grid which are attached to
	const long lngSaveRow = objMsg.GetRow();
	CString szSerialNumber(_T(""));
	CString szLineType(_T(""));
	CString szStock(_T(""));
	CString szLocation(_T(""));
	CString szMLILocation(_T(""));
	const CString szCurrentStock(GetDescription(objMsg));
	const CString szCurrentLocation(GetLocation(objMsg));
	const CString szCurrentMLILocation(GetMLILocation(objMsg));
	std::vector<CString>::const_iterator iter = m_vecSerialNumber.end();

	for (long lngRow = 0; lngRow < p_objGrid->GetNumberRows(); lngRow++)
	{
		if (lngRow == lngSaveRow) continue;	//skip myself (the row currently being edited)

		objMsg.SetRow(lngRow);
		szLineType = GetLineType(objMsg);
		if (szLineType.IsEmpty()) break;

		szStock = GetDescription(objMsg);
		szLocation = GetLocation(objMsg);
		szMLILocation = GetMLILocation(objMsg);

		//we only want to capture serial numbers where the same stock item is duplicated in the grid.
		//must be same stock number and location and, optionally, the same MLI location.
		if (!GetSerialized(objMsg) || szStock != szCurrentStock || szLocation != szCurrentLocation) continue;
		if (si->ModulesInstalled.MultiLocationInventory.IsUsable && szMLILocation != szCurrentMLILocation) continue;

		//don't add duplicate serial numbers
		szSerialNumber = GetSerialNumber(objMsg);
		iter = std::find(m_vecSerialNumber.begin(), m_vecSerialNumber.end(), szSerialNumber);
		if (iter == m_vecSerialNumber.end())
			m_vecSerialNumber.push_back(szSerialNumber);
	}

	objMsg.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::GenerateSerialLines(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	//if this stock item is not serialized, don't continue
	if (!GetSerialized(objMsg)) return;

	const double dblQuantity = GetQuantity(objMsg);
	const long lngRows = (long)abs(dblQuantity);
	const BOOL bolPurchase = (dblQuantity > 0);
	const long lngSaveRow = objMsg.GetRow();
	CString szSerialNumber(GetSerialNumber(objMsg));

	//if user entered a quantity greater than one on a serialized item then we have to create additional lines for each item
	if (lngRows > 1)
	{
		CString szMessage(CGBLResources::GetResourceString(dblQuantity > 0 ? (UINT)IDS_SERIALIZED_LINES : (UINT)IDS_SERIALIZED_RETURN_LINES));
		szMessage.Replace(_T("<TEXT1>"), CGBLForm::ToString(lngRows));
		const int intAnswer = CGBLForm::CMSMessageBox(p_objGrid, 0, IDS_AP_SERIALIZED_INV, MB_OKCANCEL | MB_ICONINFORMATION, szMessage);

		if (intAnswer == IDCANCEL)
		{
			SetQuantity(objMsg, bolPurchase ? 1 : -1);
			// begbert 06-14-2006 1-14701 : so the OnBeginSave can reposition the focus properly.
			objMsg.SetNewCol(DetailColumns::Quantity);
			objMsg.SetNewRow(lngSaveRow);

			//tell the line manager that we need to recalculate the total invoice amount
			CCMSMessageAPEnterBillsCalcTotal objDispatch(*p_objGrid, objMsg.GetRow(), objMsg.GetCol());
			m_objPublisher.Notify(objDispatch);
			return;
		}

		//we need to get serial numbers from the database which occur after the one
		//entered to assign to the created lines and in the grid so that we can check for duplications
		RetrieveSerialNumbers(objMsg, TRUE);
		if (bolPurchase) GetSerialNumbers(objMsg, FALSE);

		//how many rows are we going to create? if this is a purchase, create all of them.
		//otherwise create only as many lines as we have serial numbers available.
		std::vector<CString>::const_iterator iter = std::find(m_vecSerialNumber.begin(), m_vecSerialNumber.end(), szSerialNumber);
		if (!bolPurchase && iter == m_vecSerialNumber.end())
		{
			objMsg.SetReturnStatus(FALSE);
			return;
		}

		//if we are creating return lines, are there enough serial numbers available for assignment to each created line?
		BOOL bolEnoughLines = (bolPurchase ? TRUE : (m_vecSerialNumber.end() - iter >= lngRows));
		const long lngCreateRowCount = (long)(bolEnoughLines ? lngRows : m_vecSerialNumber.end() - iter);

		long lngGridRow = lngSaveRow;
		CCMSGridMessage	objMessage(CMSUIGrid::eEND, *p_objGrid);
		//	PBI 27562	07/28/2015	mvt - Corrected incrementing of serial numbers.
		//		BOOL bolStatus = TRUE;
		BOOL bolCreatedLine = FALSE;
		CString szStatus(_T(""));
		CString szDescription(_T(""));
		long lngRow = 1;
		BOOL bolSerialNumberExists = FALSE;
		long lngCreatedSerialCnt = 0;

		for (; lngRow < lngCreateRowCount; lngRow++)
		{
			if (bolPurchase)
			{
				//generate a new serial number
				//	PBI 27562	07/13/2015	mvt - Corrected incrementing of serial numbers
//				szSerialNumber = CCMSIDBase::IncrementValue(LeftZeroPad(szSerialNumber), &bolStatus, szStatus);
//				szSerialNumber = CCMSIDBase::IncrementValue(szSerialNumber, &bolStatus, szStatus);
//				szSerialNumber = StripZeroPad(szSerialNumber);
				CAPSerialNumber clsSerialNo(szSerialNumber);
				szSerialNumber = ++clsSerialNo;

				//is it a duplicate of anything we have previously seen?
				if (std::find(m_vecSerialNumber.begin(), m_vecSerialNumber.end(), szSerialNumber) != m_vecSerialNumber.end())
				{
					bolSerialNumberExists = TRUE;
					bolEnoughLines = FALSE;
					SetQuantity(objMsg, GetQuantity(objMsg) - 1);
					continue;
				}
				//	PBI 27562	07/28/2015	mvt - Add serial number to vector so it isn't duplicated.
				else
					m_vecSerialNumber.push_back(szSerialNumber);

				lngCreatedSerialCnt++;
			}

			p_objGrid->InsertRow(++lngGridRow);
			objMessage.SetRow(lngGridRow);
			InitializeLine(objMessage);

			SetDescription(objMessage, GetDescription(objMsg));
			szDescription = p_objGrid->QuickGetText(DetailColumns::Description, objMsg.GetRow());
			p_objGrid->QuickSetText(DetailColumns::Description, objMessage.GetRow(), szDescription);
			SetCostCode(objMessage, GetCostCode(objMsg));
			SetCostPercent(objMessage, GetCostPercent(objMsg));
			SetCostPerUnit(objMessage, GetCostPerUnit(objMsg));
			SetDiscount(objMessage, GetDiscount(objMsg));
			SetExpenseAccount(objMessage, GetExpenseAccount(objMsg), true);	// begbert 02-23-2009 1-32085 : Pass a parameter telling it to overwrite the value, even if it's already been set.
			SetLocation(objMessage, GetLocation(objMsg));
			SetMLILocation(objMessage, GetMLILocation(objMsg));
			SetQuantity(objMessage, bolPurchase ? 1 : -1);
			SetUsingVariants(objMessage, GetUsingVariants(objMsg));
			SetSerialized(objMessage, GetSerialized(objMsg));
			// InTimeTec: 2/28/2014 : TKG : IN Lot Number Tracking
			SetLotNumbered(objMessage, GetLotNumbered(objMsg));
			SetType1099(objMessage, GetType1099(objMsg));
			SetPopulated(objMessage, TRUE);
			SetLotNumber(objMessage, GetLotNumber(objMsg));
			SetLotExpiryDate(objMessage, GetLotExpiryDate(objMsg));
			// InTimeTec: End

			if (bolPurchase)
				SetSerialNumber(objMessage, szSerialNumber);
			else
				//get the next serial number from the table
				SetSerialNumber(objMessage, *(++iter));

			SetLineType(objMessage, Caption());
			FormatLine(objMessage);

			bolCreatedLine = TRUE;
		}

		//adjust the quantity on the original line to one since we have distributed the original quantity across multiple lines.
		SetQuantity(objMsg, bolPurchase ? 1 : -1);

		if (bolCreatedLine)
		{
			CMS_VALID_POINTER(p_objGrid->m_pCombobox, CGridComboBox);
			p_objGrid->QuickSetText(DetailColumns::LineType, lngSaveRow + 1, Caption());
			p_objGrid->m_pCombobox->SetCurSel(DetailLineTypes::Inventory - 1);
			p_objGrid->m_pCombobox->SetWindowText(Caption());
		}

		//display a success or a serial number shortfall message as needed. if we are
		//returning inventory, then there may not be enough serial numbers available to
		//create the requested number of serialized inventory lines; hence a shortfall message.
		if (bolEnoughLines)
		{
			szMessage = CGBLResources::GetResourceString(IDS_AP_SERIAL_NUMBERS_GENERATED);
			szMessage.Replace(_T("<TEXT1>"), CGBLForm::ToString(lngRows));
			CGBLForm::CMSMessageBox(p_objGrid, 0, IDS_PROCESS_COMPLETED, MB_OK | MB_ICONEXCLAMATION, szMessage);
		}
		else if (bolSerialNumberExists)
		{
			szMessage = CGBLResources::GetResourceString(IDS_AP_UNGENERATEDNUMBERS);
			szMessage.Replace(_T("<TEXT1>"), CGBLForm::ToString(lngCreatedSerialCnt));
			szMessage.Replace(_T("<TEXT2>"), CGBLForm::ToString(lngCreateRowCount));
			CGBLForm::CMSMessageBox(p_objGrid, 0, IDS_PROCESS_COMPLETED, MB_OK | MB_ICONEXCLAMATION, szMessage);
		}
		else
		{
			szMessage = CGBLResources::GetResourceString(IDS_AP_UNGENERATEDNUMBERS);
			szMessage.Replace(_T("<TEXT1>"), CGBLForm::ToString(lngRow));
			szMessage.Replace(_T("<TEXT2>"), CGBLForm::ToString(lngRows));
			CGBLForm::CMSMessageBox(p_objGrid, 0, IDS_PROCESS_COMPLETED, MB_OK | MB_ICONEXCLAMATION, szMessage);
		}

		// begbert 06-14-2006 1-14701 : so the OnBeginSave can reposition the focus properly.
		objMsg.SetNewCol(DetailColumns::SerialNumber);
		objMsg.SetNewRow(lngSaveRow + lngCreatedSerialCnt);

		//tell the line manager that we need to recalculate the total invoice amount
		CCMSMessageAPEnterBillsCalcTotal objDispatch(*p_objGrid, objMessage.GetRow(), objMessage.GetCol());
		m_objPublisher.Notify(objDispatch);
	}
}

//------------------------------------------------------------------------------
void	CAPInventoryLine::RetrieveSerialNumbers(CCMSGridMessage& objMsg, BOOL bolEraseVec)
{
	//empty the vector in which we will store the serial numbers
	if (bolEraseVec) m_vecSerialNumber.erase(m_vecSerialNumber.begin(), m_vecSerialNumber.end());

	//if this stock item is not serialized, no point in getting serial numbers.
	if (!GetSerialized(objMsg)) return;

	//make the command to select the available serial numbers for this stock item
	CXML objXML;
	const CString szSerialNumber(GetSerialNumber(objMsg));

	objXML.MakeXMLCommand(_T("GET"), _T("AP"), _T("GETSERIALNUMBER"));
	objXML.MakeXMLConnection(_T("Connection"), _T("10"), _T("300"), CTY_COMPANYSERVER);
	objXML.MakeCOMPANYINFO();

	objXML.MakeNode(_T("DIRECTION"), _T("CURRENT"), 1, XML_ATTRIBUTE, true);
	objXML.MakeNode(_T("TABLE"), _T(""), 1, XML_STARTELEMENT);			//	need a table node
	objXML.MakeNode(_T("RECORD"), _T(""), 2, XML_STARTELEMENT);			//	need a record node
	objXML.MakeNode(_T("strStock"), GetStock(objMsg), 3, XML_ATTRIBUTE, true);
	objXML.MakeNode(_T("strSerialNumber"), _T(""), 3, XML_ATTRIBUTE, true);

	if (si->ModulesInstalled.MultiLocationInventory.IsUsable)
		objXML.MakeNode(_T("strMLILocation"), GetMLILocation(objMsg), 3, XML_ATTRIBUTE, true);

	objXML.MakeNode(_T("RECORD"), _T(""), 2, XML_ENDELEMENT);				//	complete the ending node record
	objXML.MakeNode(_T("TABLE"), _T(""), 1, XML_ENDELEMENT);					//	complete the end node table
	objXML.GetXMLFormat();

	//send the command and check for errors
	const CString szResult(objXML.SendXML().copy());
	if (szResult.Find(CMSStrings::XMLTags::Error) > -1 || szResult.Find(CMSStrings::XMLTags::NoData) > -1) return;

	//load the serial numbers into the vector so they will be available to use
	//in validating against when we try to leave a serialized inventory line
	CDataSet objDataSet;
	objDataSet.LoadFromXML(szResult);

	CDataTable	objDataTable;
	objDataSet.GetTable(_T("Table"), &objDataTable);

	m_vecSerialNumber.reserve((size_t)objDataTable.getRowCount());

	CDataRow	objDataRow;
	for (long lngRow = 0; lngRow < objDataTable.getRowCount(); lngRow++)
	{
		objDataTable.GetRow(lngRow, &objDataRow);
		m_vecSerialNumber.push_back(objDataRow.XMLStr(_T("strSerialNumber")));
	}

	objDataRow.Dispose();
	objDataTable.Dispose();
	objDataSet.Dispose();
}

//------------------------------------------------------------------------------
CString CAPInventoryLine::LeftZeroPad(const CString& szText) const
{
	CString szTmp(szText);
	szTmp.Trim();

	const TCHAR Zero = _T('0');
	int intPos = szTmp.GetLength();
	szTmp.GetBufferSetLength(50);

	for (; intPos < 50; intPos++)
		szTmp = Zero + szTmp;

	szTmp.ReleaseBuffer();

	return szTmp;
}

//------------------------------------------------------------------------------
CString CAPInventoryLine::StripZeroPad(const CString& szText) const
{
	CString szTmp(szText);
	szTmp.Trim();

	TCHAR ch = NULL;
	const TCHAR Zero = _T('0');

	for (; !szTmp.IsEmpty();)
	{
		ch = szTmp.GetAt(0);

		if (ch == Zero)
			szTmp = szTmp.Mid(1);
		else
			break;
	}

	szTmp.Trim();

	return szTmp;
}

//------------------------------------------------------------------------------
CAPLandingLine::CAPLandingLine(void)
	: CAPLineType(DetailLineTypes::Landing)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Landing);

	m_objCellProperties[DetailColumns::Type1099].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::CostCenter].BackColor = si->Drawing.Colors.Gray;
}

//------------------------------------------------------------------------------
INT32 CAPLandingLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	error_list	Errors;

	szMessage.Empty();

	CString szData(_T(""));
	long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;

	const double dblCost = GetCostPerUnit(objMsg);
	const BOOL bolDescriptionRequired = (dblCost == 0.0);

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	if (bolDescriptionRequired)
	{
		szData = GetDescription(objMsg);
		if (szData.IsEmpty())
		{
			if (intErrorColumn < 0) intErrorColumn = DetailColumns::GLExpenseAccount;
			szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_DESCRIPTION));
			Errors.push_back(szData);
		}
	}

	szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_LANDING_REQUIRE));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPLandingLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CAPLineType::InitializeLine(objMsg);

	SetExpenseAccount(objMsg, _T(""));
	SetCostCenter(objMsg, L"");
	SetType1099(objMsg, CGBLResources::GetResourceString(Detail1099StringIDs::NonEmployeeCompensation));
}

//------------------------------------------------------------------------------
void CAPLandingLine::Reset(CCMSGridMessage& objMsg)
{
	CAPLineType::Reset(objMsg);

	SetExpenseAccount(objMsg, _T(""));
	SetCostCenter(objMsg, L"");
	SetType1099(objMsg, CGBLResources::GetResourceString(Detail1099StringIDs::NonEmployeeCompensation));
}

//------------------------------------------------------------------------------
void	CAPLandingLine::FormatLine(CCMSGridMessage& objMsg)
{
	__super::FormatLine(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	p_objGrid->QuickSetBackColor(DetailColumns::Type1099, objMsg.GetRow(), si->Drawing.Colors.Gray);
}

//------------------------------------------------------------------------------
BOOL CAPLandingLine::OnSetFocusCell(CCMSGridMessage& objMsg)
{
	const BOOL bolReturn = __super::OnSetFocusCell(objMsg);

	if (objMsg.GetNewCol() == DetailColumns::Quantity)
	{
		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CMS_VALID_POINTER(p_objGrid, CCMSGrid);
		//
		const CString szKey(CGBLForm::ToString(DetailColumns::Quantity));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.bAllowNegNumbers = false;
	}

	return bolReturn;
}

//------------------------------------------------------------------------------
BOOL CAPLandingLine::OnKillFocusCell(CCMSGridMessage& objMsg)
{
	const BOOL bolReturn = __super::OnKillFocusCell(objMsg);

	if (objMsg.GetOldCol() == DetailColumns::Quantity)
	{
		CCMSGrid* const p_objGrid = objMsg.GetGrid();
		CMS_VALID_POINTER(p_objGrid, CCMSGrid);
		//
		const CString szKey(CGBLForm::ToString(DetailColumns::Quantity));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.bAllowNegNumbers = true;
	}

	return bolReturn;
}

//------------------------------------------------------------------------------
CString CAPLandingLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	// begbert 07-05-2006 1-24811 : display the Description as well
	CString szDescription(GetDescription(objMsg));
	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);

	//	szMessage.Format(_T("/ %s %d"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1);
	return szMessage;
}

//------------------------------------------------------------------------------
CAPAllocationLine::CAPAllocationLine(void)
	: CAPLineType(DetailLineTypes::Allocation)
	, m_bolRegenerateChildLines(FALSE)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Allocation);
	m_objCellProperties[DetailColumns::DescOrStock].Title = CGBLResources::GetResourceString(IDS_ALLOCATIONCODE);
	m_objCellProperties[DetailColumns::DescOrStock].ControlType = enuAutoFill;
	m_objCellProperties[DetailColumns::Quantity].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Discount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::CostCenter].BackColor = si->Drawing.Colors.Gray;
}

//------------------------------------------------------------------------------
CAPAllocationLine::CAPAllocationLine(INT32 intLineType)
	: CAPLineType(intLineType)
	, m_bolRegenerateChildLines(FALSE)
	, m_dblCurrentCostPerUnit(0.0)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::Allocation);
	m_objCellProperties[DetailColumns::DescOrStock].Title = CGBLResources::GetResourceString(IDS_ALLOCATIONCODE);
	m_objCellProperties[DetailColumns::DescOrStock].ControlType = enuAutoFill;
	m_objCellProperties[DetailColumns::Quantity].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::Discount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::GLExpenseAccount].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::CostCenter].BackColor = si->Drawing.Colors.Gray;
}

//------------------------------------------------------------------------------
INT32 CAPAllocationLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	error_list	Errors;

	szCaption.Empty();
	szMessage.Empty();

	CString szData(GetDescription(objMsg));
	long lngErrorRow = objMsg.GetRow();
	INT32 intErrorColumn = -1;

	intErrorColumn = __super::IsValidLine(objMsg, szCaption, szMessage);
	if (intErrorColumn != -1)
		Errors.push_back(szMessage);

	if (szData.IsEmpty() || !ValidAllocationCode(objMsg))
	{
		if (intErrorColumn < 0) intErrorColumn = DetailColumns::DescOrStock;
		szData.Format(_T("%s\n"), CGBLResources::GetResourceString(IDS_ALLOCATIONCODE));
		Errors.push_back(szData);
		lngErrorRow = (lngErrorRow == DetailColumns::Start ? DetailColumns::DescOrStock : lngErrorRow);
	}

	szMessage = MakeErrorMessage(Errors, CGBLResources::GetResourceString(IDS_AP_ENTERBILLS_ALLOCATION_REQUIRE));
	if (!szMessage.IsEmpty()) szCaption = MakeErrorCaption(lngErrorRow);

	return intErrorColumn;
}

//------------------------------------------------------------------------------
void CAPAllocationLine::InitializeLine(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CAPLineType::InitializeLine(objMsg);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, CGBLResources::GetResourceString(IDS_ALLOCATIONCODE));
	p_objGrid->QuickSetBackColor(DetailColumns::Discount, objMsg.GetRow(), si->Drawing.Colors.Gray);
	SetCostCenter(objMsg, L"");

	CUGCell cell;
	p_objGrid->GetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);
	cell.SetBool(FALSE);
	p_objGrid->SetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);

	SetQuantity(objMsg, 0.0);

	FormatLine(objMsg);

	CString szColumn(CGBLForm::ToString(DetailColumns::DescOrStock));
	ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szColumn));

	CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szColumn];
	colprops.nDataType = GRD_GRIDAUTOFILL;

	CCMSGridAutoFillEdit	clsAutoFill;
	clsAutoFill.SetDataModuleName(si->ApplicationSettings.ModuleStringID.GetString());
	clsAutoFill.SetDataModuleID(IDS_AP_MODULE);
	clsAutoFill.SetDataFormName(_T("AP_AllocationCodeHeader"));
	clsAutoFill.SetDataLookupID(LKP_AP_ALLOCATION_CODES);
	clsAutoFill.SetAutoFillKey(_T("strAllocationCode"));
	//clsAutoFill.SetLimitText(6);
	clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
	clsAutoFill.MapFieldToGridColumn(_T("curAmount"), DetailColumns::CostPerUnit);
	clsAutoFill.m_bAddOnFly = true;
	clsAutoFill.m_bViewForm = true;

	p_objGrid->AssignAutoFillConfigurationData(DetailColumns::DescOrStock, clsAutoFill);
	p_objGrid->InitEmbeddedControls(true);
}

//------------------------------------------------------------------------------
void CAPAllocationLine::Reset(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CAPLineType::Reset(objMsg);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, CGBLResources::GetResourceString(IDS_ALLOCATIONCODE));
	p_objGrid->QuickSetBackColor(DetailColumns::Discount, objMsg.GetRow(), si->Drawing.Colors.Gray);

	SetQuantity(objMsg, 0.0);
	SetDate(objMsg, si->ApplicationSettings.SystemDate.Format(VAR_DATEVALUEONLY));
}

//------------------------------------------------------------------------------
CString CAPAllocationLine::MakeStatusMessage(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CString szMessage(__super::MakeStatusMessage(objMsg));
	if (!szMessage.IsEmpty()) return szMessage;

	const CString szDescription(p_objGrid->QuickGetText(DetailColumns::Description, objMsg.GetRow()));
	szMessage.Format(_T("/ %s %d / %s"), CGBLResources::GetResourceString(IDS_LINE), objMsg.GetRow() + 1, szDescription);
	return szMessage;
}

//------------------------------------------------------------------------------
void CAPAllocationLine::OnSetFocus(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	__super::OnSetFocus(objMessage);

	//reset the DescOrStock column to be an autofill with a lookup
	if (p_objGrid->m_bEditMode)
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = GRD_GRIDAUTOFILL;

		CCMSGridAutoFillEdit	clsAutoFill;
		clsAutoFill.SetDataModuleName(si->ApplicationSettings.ModuleStringID.GetString());
		clsAutoFill.SetDataModuleID(IDS_AP_MODULE);
		clsAutoFill.SetDataFormName(_T("AP_AllocationCodeHeader"));
		clsAutoFill.SetDataLookupID(LKP_AP_ALLOCATION_CODES);
		clsAutoFill.SetAutoFillKey(_T("strAllocationCode"));
		clsAutoFill.SetLimitText(6);
		clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
		clsAutoFill.MapFieldToGridColumn(_T("curAmount"), DetailColumns::CostPerUnit);
		clsAutoFill.m_bAddOnFly = true;
		clsAutoFill.m_bViewForm = true;
		p_objGrid->AssignAutoFillConfigurationData(DetailColumns::DescOrStock, clsAutoFill);

		p_objGrid->InitEmbeddedControls(true);
	}
}

//------------------------------------------------------------------------------
BOOL CAPAllocationLine::OnSetFocusRow(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolStatus = __super::OnSetFocusRow(objMsg);

	//reset the DescOrStock column to be an autofill with a lookup
	if (bolStatus && p_objGrid->m_bEditMode)
	{
		const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
		ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

		CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
		colprops.nDataType = GRD_GRIDAUTOFILL;

		CCMSGridAutoFillEdit	clsAutoFill;
		clsAutoFill.SetDataModuleName(si->ApplicationSettings.ModuleStringID.GetString());
		clsAutoFill.SetDataModuleID(IDS_AP_MODULE);
		clsAutoFill.SetDataFormName(_T("AP_AllocationCodeHeader"));
		clsAutoFill.SetDataLookupID(LKP_AP_ALLOCATION_CODES);
		clsAutoFill.SetAutoFillKey(_T("strAllocationCode"));
		clsAutoFill.SetMaxTextLen(6);
		clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
		clsAutoFill.MapFieldToGridColumn(_T("curAmount"), DetailColumns::CostPerUnit);
		clsAutoFill.m_bAddOnFly = true;
		clsAutoFill.m_bViewForm = true;
		p_objGrid->AssignAutoFillConfigurationData(DetailColumns::DescOrStock, clsAutoFill);
		p_objGrid->InitEmbeddedControls(true);
	}

	return bolStatus;
}

//------------------------------------------------------------------------------
BOOL CAPAllocationLine::OnSetFocusCell(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const BOOL bolStatus = __super::OnSetFocusCell(objMsg);

	if (bolStatus && p_objGrid->m_bEditMode)
	{
		//reset the DescOrStock column to be an autofill with a lookup
		switch (objMsg.GetNewCol())
		{
		case DetailColumns::CostPerUnit:
			m_dblCurrentCostPerUnit = GetCostPerUnit(objMsg);
			break;
		case DetailColumns::DescOrStock:
			const CString szKey(CGBLForm::ToString(DetailColumns::DescOrStock));
			ASSERT(p_objGrid->m_mapcolumninfo.PLookup(szKey));

			CCMSGrid::COLPROPS& colprops = p_objGrid->m_mapcolumninfo[szKey];
			colprops.nDataType = GRD_GRIDAUTOFILL;

			CCMSGridAutoFillEdit	clsAutoFill;
			clsAutoFill.SetDataModuleName(si->ApplicationSettings.ModuleStringID.GetString());
			clsAutoFill.SetDataModuleID(IDS_AP_MODULE);
			clsAutoFill.SetDataFormName(_T("AP_AllocationCodeHeader"));
			clsAutoFill.SetDataLookupID(LKP_AP_ALLOCATION_CODES);
			clsAutoFill.SetAutoFillKey(_T("strAllocationCode"));
			//clsAutoFill.SetLimitText(6);
			clsAutoFill.MapFieldToGridColumn(_T("strDescription"), DetailColumns::Description);
			clsAutoFill.MapFieldToGridColumn(_T("curAmount"), DetailColumns::CostPerUnit);
			clsAutoFill.m_bAddOnFly = true;
			clsAutoFill.m_bViewForm = true;
			p_objGrid->AssignAutoFillConfigurationData(DetailColumns::DescOrStock, clsAutoFill);
			p_objGrid->InitEmbeddedControls(true);

			break;
		};
	}

	return bolStatus;
}
//------------------------------------------------------------------------------
//Defect ID 1-2444, PGP(06/02/2006)
BOOL CAPAllocationLine::OnEditFinish(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	if (objMsg.GetCol() == DetailColumns::CostPerUnit)
	{
		const double dblCostPerUnitEdited = GetCostPerUnit(objMsg);
		if (dblCostPerUnitEdited != m_dblCurrentCostPerUnit)
		{
			CStringArray	szarrValues;
			szarrValues.Add(_T("strAllocationCode"));
			//	PBI 37648	03/27/2017	mvt - If a parameter contains an ampersand and it isn't already escaped, escape it now.
			CString szAllocationCode = GetDescription(objMsg);
			if (szAllocationCode.Find(L"&") >= 0 && szAllocationCode.Find(L"&amp;") < 0 && szAllocationCode.Find(L"&lt;") < 0 && szAllocationCode.Find(L"&gt;") < 0)
			{
				szAllocationCode.Replace(L"&", L"&amp;");
			}
			szarrValues.Add(szAllocationCode);

			CXML clsXML;
			CMS::MakeXMLCommand(clsXML, _T("AP"), _T("AP_AllocationCodeHeader"), RECORD_CURRENT, szarrValues);

			// Send XML to the server, get back result.
			const CString szResultXML(clsXML.SendXML(false).copy());

			CDataSet objDataSet;
			objDataSet.LoadFromXML(szResultXML);

			const CCMSDouble	dblTotalAllocation(GetCostPerUnit(objMsg), 4);
			const BOOL bolAdjustment = (LineType() == DetailLineTypes::AllocationAdjustment);
			CCMSGridMessage	objMessage(CMSUIGrid::eEND, *p_objGrid);
			CDataTable	objDataTable;
			CDataRow	objDataRow;
			bool	bolDollarAmt = true;
			CCMSDouble dblAllocation(0.0, 4);
			CCMSDouble dblAmountRemaining = dblTotalAllocation;
			CCMSDouble dblPercentageUsed = 0.0;
			CCMSDouble dblPercentageAllocated = 0.0;
			long lngGridRow = objMsg.GetRow();
			long lTableCount = objDataSet.getTableCount();
			//starting at index 1 because we want to skip the table with allocation header data.
			//we just want to look at the detail lines which have the distribution.
			for (long lngTable = 1; lngTable < lTableCount; lngTable++)
			{
				objDataSet.GetTable(lngTable, &objDataTable);
				long lRowCount = objDataTable.getRowCount();
				for (long lngRow = 0; lngRow < lRowCount; lngRow++)
				{
					objDataTable.GetRow(lngRow, &objDataRow);
					bolDollarAmt = objDataTable.XMLBOOL(lngRow, _T("bolAmountTypeDollarPercent"), false);

					objMessage.SetRow(lngGridRow + lngRow + 1);

					if (bolAdjustment)
						SetQuantity(objMessage, abs(GetQuantity(objMessage)) * -1);	// begbert 06-12-2017 Bug 33186 : Make the value negative, regardless of its prior sign.

					if (objDataRow.ColumnExists(_T("curAmount")))
					{
						dblAllocation = objDataRow.XMLDbl(_T("curAmount"));
						if (!bolDollarAmt && dblAllocation != 0.0)
						{
							// begbert 12-10-2015 Bug 31171 : Altered this calculation to avoid every line rounding up or down irrespective of the running total.
							//   It now rounds based on the total percentage used by percentage lines, and then allocates the difference since the last percentage line.
							dblPercentageUsed += dblAllocation;
							dblAllocation = ToCurrency((double)dblTotalAllocation * ((double)dblPercentageUsed / 100) - dblPercentageAllocated);
							dblPercentageAllocated += dblAllocation;
						}

						// begbert 07-11-2006 1-24905 : fix to make the totals work out (matching 16-bit).
						if (dblAllocation > dblAmountRemaining ||
							lngRow == objDataTable.getRowCount() - 1)
						{
							dblAllocation = ToCurrency(dblAmountRemaining, 4);
						}
						dblAmountRemaining -= dblAllocation;

						SetCostPerUnit(objMessage, dblAllocation);
					}
				}
			}
			objDataRow.Dispose();
			objDataTable.Dispose();
			objDataSet.Dispose();
		}
		m_dblCurrentCostPerUnit = dblCostPerUnitEdited;
	}
	if (objMsg.GetCol() == DetailColumns::AllowDiscount)
	{
		const CString szValue = p_objGrid->QuickGetText(DetailColumns::AllowDiscount, objMsg.GetRow());
		SetAllowDiscount(objMsg, true);
	}

	return TRUE;
}
//------------------------------------------------------------------------------
void	CAPAllocationLine::OnFetchSuccess(CCMSGridMessage& objMsg)
{
	__super::OnFetchSuccess(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CString szAllocationCode(GetDescription(objMsg));
	const BOOL bolAdjustment = (LineType() == DetailLineTypes::AllocationAdjustment);
	const CCMSDouble	dblTotalAllocation = ToCurrency(GetCostPerUnit(objMsg));
	CAPLineIDGenerator objLineIDGenerator;

	//do we need to create child lines for this allocation code?
	//we will need to if the allocation line is new or if we have
	//changed the allocation code. if neither of these is true,
	//then exit. the regenerate flag will be set to true when
	//the contents of the combo box change or a character
	//is typed into the DescStock column.
	if (!GetRegenerateChildLines()) return;

	DeleteChildLines(objMsg);

	//assign a unique id to this line. this id will also be assigned to any child line which is created to tie it back to this parent line.
	SetUniqueID(objMsg, objLineIDGenerator += 1);

	CStringArray	szarrValues;
	szarrValues.Add(_T("strAllocationCode"));
	//	PBI 37648	03/27/2017	mvt - If a parameter contains an ampersand and it isn't already escaped, escape it now.
	if (szAllocationCode.Find(L"&") >= 0 && szAllocationCode.Find(L"&amp;") < 0 && szAllocationCode.Find(L"&lt;") < 0 && szAllocationCode.Find(L"&gt;") < 0)
	{
		CString szEscaped = szAllocationCode;
		szEscaped.Replace(L"&", L"&amp;");
		szarrValues.Add(szEscaped);
	}
	else
		szarrValues.Add(szAllocationCode);

	CXML clsXML;
	CMS::MakeXMLCommand(clsXML, _T("AP"), _T("AP_AllocationCodeHeader"), RECORD_CURRENT, szarrValues);

	// Send XML to the server, get back result.
	const CString szResultXML(clsXML.SendXML(false).copy());
	objMsg.SetReturnStatus(szResultXML.Find(CMSStrings::XMLTags::Error) < 0 && szResultXML.Find(CMSStrings::XMLTags::NoData) < 0);

	if (objMsg.GetReturnStatus())
	{
		std::auto_ptr<CAPDirectLine>	pDirect(new CAPDirectLine);
		pDirect->SetInitControls(FALSE);

		CDataSet objDataSet;
		objDataSet.LoadFromXML(szResultXML);

		CDataTable	objDataTable;
		CDataRow	objDataRow;
		CCMSGridMessage	objMessage(CMSUIGrid::eEND, *p_objGrid);
		long lngGridRow = objMsg.GetRow();
		bool	bolDollarAmt = true;
		CCMSDouble dblAllocation = 0.0;
		CCMSDouble dblAmountRemaining = dblTotalAllocation;	// begbert 07-11-2006 1-24905
		CCMSDouble dblPercentageUsed = 0.0;
		CCMSDouble dblPercentageAllocated = 0.0;
		//				PBI 32068	02/22/2016	mvt - Changed 1099 type to match first line instead of defaulting to Non-Employee Compensation
		CCMSMessageAPEnterBillsRequestHeader	objMsg1099Type;
		m_objPublisher.Notify(objMsg1099Type);
		CString szFirst1099Type = objMsg1099Type.Get1099Type();

		//starting at index 1 because we want to skip the table with allocation header data.
		//we just want to look at the detail lines which have the distribution.
		for (long lngTable = 1; lngTable < objDataSet.getTableCount(); lngTable++)
		{
			objDataSet.GetTable(lngTable, &objDataTable);

			for (long lngRow = 0; lngRow < objDataTable.getRowCount(); lngRow++)
			{
				objDataTable.GetRow(lngRow, &objDataRow);
				bolDollarAmt = objDataTable.XMLBOOL(lngRow, _T("bolAmountTypeDollarPercent"), false);

				p_objGrid->InsertRow(++lngGridRow);
				//Defect ID 1-25028, PGP(07/19/2006).
				if (lngGridRow >= p_objGrid->GetNumberRows())
					p_objGrid->SetNumberRows(lngGridRow + 1);

				objMessage.SetRow(lngGridRow);
				pDirect->InitializeLine(objMessage);

				if (bolAdjustment) SetQuantity(objMessage, GetQuantity(objMessage) * -1);

				if (objDataRow.ColumnExists(_T("curAmount")))
				{
					dblAllocation = objDataRow.XMLDbl(_T("curAmount"));
					if (!bolDollarAmt && dblAllocation != 0.0)
					{
						// begbert 12-10-2015 Bug 31171 : Altered this calculation to avoid every line rounding up or down irrespective of the running total.
						//   It now rounds based on the total percentage used by percentage lines, and then allocates the difference since the last percentage line.
						dblPercentageUsed += dblAllocation;
						dblAllocation = ToCurrency((double)dblTotalAllocation * ((double)dblPercentageUsed / 100) - dblPercentageAllocated);
						dblPercentageAllocated += dblAllocation;
					}

					// begbert 07-11-2006 1-24905 : fix to make the totals work out (matching 16-bit).
					if (dblAllocation > dblAmountRemaining ||
						lngRow == objDataTable.getRowCount() - 1)
					{
						dblAllocation = ToCurrency(dblAmountRemaining, 4);
					}
					dblAmountRemaining -= dblAllocation;

					SetCostPerUnit(objMessage, dblAllocation);
				}

				if (objDataRow.ColumnExists(_T("strGLExpenseAccount")))
					SetExpenseAccount(objMessage, objDataRow.XMLStr(_T("strGLExpenseAccount")));

				if (objDataRow.ColumnExists(_T("strCostCenter")))
					SetCostCenter(objMessage, objDataRow.XMLStr(_T("strCostCenter")));

				//				PBI 32068	02/22/2016	mvt - Changed 1099 type to match first line instead of defaulting to Non-Employee Compensation
				//				SetType1099(objMessage, CGBLResources::GetResourceString(Detail1099StringIDs::NonEmployeeCompensation) );
				SetType1099(objMessage, szFirst1099Type);
				SetAllocationChildFlag(objMessage, TRUE);
				SetUniqueID(objMessage, objLineIDGenerator);
				SetPopulated(objMessage, TRUE);
				pDirect->SetDescription(objMessage, szAllocationCode);
				if (objDataRow.ColumnExists(_T("strDescription"))) pDirect->SetAllocationDescription(objMessage, objDataRow.XMLStr(_T("strDescription")));
				pDirect->FormatLine(objMessage);
			}
		}

		objDataRow.Dispose();
		objDataTable.Dispose();
		objDataSet.Dispose();

		p_objGrid->QuickSetText(DetailColumns::DescOrStock, -1, CGBLResources::GetResourceString(IDS_ALLOCATIONCODE));
	}

	SetRegenerateChildLines(FALSE);

	//this action will affect the invoice total. tell the line manager
	//that we will need it to recalculate the total invoice amount
	CCMSMessageAPEnterBillsCalcTotal objDispatch(*p_objGrid, objMsg.GetRow(), objMsg.GetCol());
	m_objPublisher.Notify(objDispatch);
}

//------------------------------------------------------------------------------
void CAPAllocationLine::DeleteChildLines(CCMSGridMessage& objMessage)
{
	CCMSGrid* const p_objGrid = objMessage.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	const ULONG lngID = GetUniqueID(objMessage);
	if (lngID == 0) return;

	SetRegenerateChildLines(TRUE);

	//this action will affect the invoice total. tell the line manager
	//that we will need to recalculate the total invoice amount
	CCMSMessageAPEnterBillsCalcTotal objMsg(*p_objGrid, objMessage.GetRow(), objMessage.GetCol());
	m_objPublisher.Notify(objMsg);

	const long	lngRows = p_objGrid->GetNumberRows();
	const long	lngSaveRow = objMessage.GetRow();
	long				lngRow = objMessage.GetRow() + 1;

	for (; lngRow < lngRows;)
	{
		objMessage.SetRow(lngRow);

		//if we don't have a line type for this row, then we are clearly outside the populated region of the grid.
		if (GetLineType(objMessage).IsEmpty()) break;

		if (IsMyChildLine(objMessage, lngID))
			p_objGrid->DeleteRow(lngRow);
		else
			lngRow++;
	}

	objMessage.SetRow(lngSaveRow);
}

//------------------------------------------------------------------------------
void	CAPAllocationLine::FormatLine(CCMSGridMessage& objMsg)
{
	__super::FormatLine(objMsg);

	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CUGCell cell;
	p_objGrid->GetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);
	cell.SetReadOnly(TRUE);
	cell.SetBackColor(si->Drawing.Colors.Gray);
	p_objGrid->SetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);
}

//------------------------------------------------------------------------------
void	CAPAllocationLine::OnAutoFillConfigure(CCMSGridMessage& objMsg)
{
	CCMSGridAutoFillEdit* const pEdit = objMsg.GetAutoFillControl();
	CMS_VALID_POINTER(pEdit, CCMSGridAutoFillEdit);

	pEdit->m_bAddOnFly = true;
	pEdit->m_bViewForm = true;
}

//------------------------------------------------------------------------------
BOOL CAPAllocationLine::IsParentLine(CCMSGridMessage& objMsg) const
{
	return !GetAllocationChildFlag(objMsg) && GetUniqueID(objMsg) != 0;
}

//------------------------------------------------------------------------------
BOOL CAPAllocationLine::IsMyChildLine(CCMSGridMessage& objMsg, ULONG lngUniqueID) const
{
	return GetUniqueID(objMsg) == lngUniqueID;
}

//------------------------------------------------------------------------------
CString CAPAllocationLine::GetDescription(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::DescOrStock, objMsg.GetRow());
}

//------------------------------------------------------------------------------
void CAPAllocationLine::SetDescription(CCMSGridMessage& objMsg, const CString& szData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	p_objGrid->QuickSetText(DetailColumns::AllocationCode, objMsg.GetRow(), szData);
	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), szData);
}

//------------------------------------------------------------------------------
CString CAPAllocationLine::GetAllocationCode(CCMSGridMessage& objMsg) const
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);
	return p_objGrid->QuickGetText(DetailColumns::AllocationCode, objMsg.GetRow());
}

//------------------------------------------------------------------------------
void CAPAllocationLine::InitializeDescription(CCMSGridMessage& objMsg)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	p_objGrid->QuickSetText(DetailColumns::DescOrStock, objMsg.GetRow(), GetAllocationCode(objMsg));
}

//------------------------------------------------------------------------------
void CAPAllocationLine::SetAllocationCode(CCMSGridMessage& objMsg, const CString& szData)
{
	SetDescription(objMsg, szData);
}

//------------------------------------------------------------------------------
void CAPAllocationLine::SetAllowDiscount(CCMSGridMessage& objMsg, BOOL bolData)
{
	CCMSGrid* const p_objGrid = objMsg.GetGrid();
	CMS_VALID_POINTER(p_objGrid, CCMSGrid);

	CUGCell cell;
	p_objGrid->GetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);

	cell.SetBool(FALSE);
	cell.SetReadOnly(TRUE);
	p_objGrid->SetCell(DetailColumns::AllowDiscount, objMsg.GetRow(), &cell);

	p_objGrid->QuickSetText(DetailColumns::AllowDiscount, objMsg.GetRow(), ToString(FALSE));
	p_objGrid->QuickSetBackColor(DetailColumns::AllowDiscount, objMsg.GetRow(), si->Drawing.Colors.Gray);
}

//------------------------------------------------------------------------------
BOOL CAPAllocationLine::ValidAllocationCode(CCMSGridMessage& objMsg) const
{
	CStringArray	szarrValues;
	szarrValues.Add(_T("strAllocationCode"));
	//	PBI 37648	03/27/2017	mvt - If a parameter contains an ampersand and it isn't already escaped, escape it now.
	CString szAllocationCode = GetDescription(objMsg);
	if (szAllocationCode.Find(L"&") >= 0 && szAllocationCode.Find(L"&amp;") < 0 && szAllocationCode.Find(L"&lt;") < 0 && szAllocationCode.Find(L"&gt;") < 0)
	{
		szAllocationCode.Replace(L"&", L"&amp;");
	}
	szarrValues.Add(szAllocationCode);

	CXML clsXML;
	CMS::MakeXMLCommand(clsXML, _T("AP"), _T("AP_AllocationCodeHeader"), RECORD_CURRENT, szarrValues);

	// Send XML to the server, get back result.
	const CString szResultXML(clsXML.SendXML(false).copy());

	return (szResultXML.Find(CMSStrings::XMLTags::Error) == -1 && szResultXML.Find(CMSStrings::XMLTags::NoData) == -1);
}

//------------------------------------------------------------------------------
CAPAllocationAdjLine::CAPAllocationAdjLine(void)
	: CAPAllocationLine(DetailLineTypes::AllocationAdjustment)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::AllocationAdjustment);

	m_objCellProperties[DetailColumns::Quantity].BackColor = si->Drawing.Colors.Gray;
	m_objCellProperties[DetailColumns::DescOrStock].ControlType = enuAutoFill;
}

//------------------------------------------------------------------------------
CAPDeletedLine::CAPDeletedLine(void)
	: CAPLineType(DetailLineTypes::None)
{
	Caption() = CGBLResources::GetResourceString(LineTypeStringIDs::None);

	cell_properties::iterator iter = m_objCellProperties.begin();
	for (; iter != m_objCellProperties.end(); iter++)
	{
		iter->second.BackColor = si->Drawing.Colors.Gray;
		iter->second.Editable = false;
	}
}

//------------------------------------------------------------------------------
INT32 CAPDeletedLine::IsValidLine(CCMSGridMessage& objMsg, CString& szCaption, CString& szMessage)
{
	return DetailColumns::Start;
}
//------------------------------------------------------------------------------
//	PBI 27562	07/28/2015	mvt - Corrected incrementing of serial numbers.  This class was copied from CINSerialNumber.
bool CAPSerialNumber::IsValidForQuantity(const INT32& nQty)
{
	CString szTemp;
	szTemp.Format(_T("%d"), nQty);
	return szTemp.GetLength() <= m_arDigitPos.GetCount();
}

//Sieve for digits, update an internal position
//array of where we found a digit. This is done from right to
//left so we could operate on the index array from left to right
//at all other places. (Increment goes 011, 012, .. 019, 020 so right to left comes handy)
void CAPSerialNumber::ParseDigits()
{
	m_arDigitPos.RemoveAll();
	INT32 nLength = m_szData.GetLength();
	_TCHAR chIndex;
	for (INT32 nIndex = nLength - 1; nIndex >= 0; nIndex--)
	{
		chIndex = m_szData.GetAt(nIndex);
		if (chIndex >= '0' && chIndex <= '9')
			m_arDigitPos.Add((UINT)nIndex);
	}
}

//Increment the internal buffer following serial number
//increment rules as stated in header. Returns the incremented string.
const CString& CAPSerialNumber::operator ++()
{
	INT_PTR nCount = GetDigitCount();
	bool bDone = false;
	_TCHAR chIndex;
	UINT unDigitIndex = 0;
	//Note: We are operating on the buffer directly here.
	//the increment logic does not increase string length,
	//it is an array position update. GetAt and SetAt
	//calls will include additional overhead which can be
	//bypassed here as long as the string boundaries are respected.
	LPTSTR strBuff = m_szData.GetBuffer();
	for (INT32 nIndex = 0; (!bDone && (nIndex < nCount)); nIndex++)
	{
		unDigitIndex = m_arDigitPos[nIndex];
		chIndex = strBuff[unDigitIndex];
		chIndex++;
		if (chIndex > '9')
			chIndex = '0';
		else
			bDone = true;
		strBuff[unDigitIndex] = chIndex;
	}
	return m_szData;
}

//
CAPSerialNumber& CAPSerialNumber::operator = (const CString& szSerialNo)
{
	m_szData = szSerialNo;
	ParseDigits();
	return *this;
}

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
#include "CMSAP32.h"
#include "MainFrm.h"
#include "..\CMSInclude\GBLDataVersion.h"
#include "..\cmsdll\dataset.h"
#include "..\APForms\DLG_APDiscountMessage.h"
#include "..\APForms\SetGlobalsAPForms.h"
#include "..\GBLForms\SetGlobalsGBLForms.h"
#include "..\APForms\APDllFormManager.h"
#include "..\BRForms\BRDllFormManager.h"
#include "..\GBLForms\CMSMaintDoc.h"
#include "..\GBLForms\GBLStartup.h"
#include "..\GLForms\GLDllFormManager.h"
#include "..\GBLForms\CMSMDIChildWnd.h"
#include "..\INForms\INDllFormManager.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif

 // The one and only CCMSAP32App object
CCMSAP32App				theApp;
CGBLSystemInformation	g_GBLSystemInformation;

// -------------------------------------------------------------
BEGIN_MESSAGE_MAP(CCMSAP32App, CCMSWinApp)
END_MESSAGE_MAP()

// -------------------------------------------------------------
CCMSAP32App::CCMSAP32App()
{
}

// -------------------------------------------------------------
BOOL CCMSAP32App::InitInstance()
{
	__super::InitInstance();

	// InitCommonControls() is required on Windows XP if an application
	// manifest specifies use of ComCtl32.dll version 6 or later to enable
	// visual styles.  Otherwise, any window creation will fail.
	InitCommonControls();

	//Give APForms information about its globals
	CSetGlobalsAPForms clsSetGlobalsAPForms(&g_GBLSystemInformation);
	CSetGlobalsGBLForms	clsSetGlobalsGBLForms(&g_GBLSystemInformation);

	//KPM.2005.05.24 Uniquely identify this executable
	g_GBLSystemInformation.ApplicationSettings.StartupModule = CAppSettings::CMSAP; // begbert 02-17-2006 VS8: warning C4482
	g_GBLSystemInformation.pChildFrame = RUNTIME_CLASS(CCMSMDIChildWnd);
	g_GBLSystemInformation.pDocument = RUNTIME_CLASS(CCMSMaintDoc);

	CGBLStartup clsStartup(IDS_AP_MODULE, &g_GBLSystemInformation, &theApp);
	if (!clsStartup.StartupBeforeMainFrame()) return FALSE;

	// create main MDI Frame window
	CMainFrame* const pMainFrame = new CMainFrame;
	if (!pMainFrame->LoadFrame(IDR_MAINFRAME))
	{
		//sb - changed to use AfxMessageBox since, if LoadFrame fails, g_GBLSystemInformation.ApplicationMainFrame
		//will not be valid for CMSMessageBox to use.
		::AfxMessageBox(CGBLResources::GetResourceString(IDS_GL_FAILED_TO_CREATE_MAINFRM), MB_OK | MB_ICONERROR);
		PostQuitMessage(1);
	}

	//Set the startup class values
	m_pMainWnd = pMainFrame;
	clsStartup.SetFrameWnd(pMainFrame);

	//Call DllFormManager to register all forms within this module. PGP(12/08/2003)
	//Cleanup is done in CMSWinApp destructor.
	m_pFormManager.reset(new CAPDllFormManager(this));
	if (!m_pFormManager->AddDocTemplates()) return FALSE;

	//Create objects of DllFormManagers of modules from which
	//shared forms are used.
	AddSharedDocTemplates();

	// 1-5920, DTG, Set application icons to globals, big and small both.
	//pMainFrame->SetIcon(g_GBLSystemInformation.Drawing.Icons.AP16(), TRUE); // small icon
	pMainFrame->SetIcon(g_GBLSystemInformation.Drawing.Icons.AP32(), TRUE);	// big icon

	// begbert 11-08-2010 1-35067 : Added the bClosing flag to let us know not to spend time starting the DUI.
	bool bClosing = false;
	//Finish the startup routine
	if (!clsStartup.StartupAfterMainFrame())
	{
		PostQuitMessage(1);
		bClosing = true;
	}

	//1-13428 BK 8/31/04 display Discount Message if any invoices have discounts that apply and if not disabled in Mod Prefs
	if (!g_GBLSystemInformation.ModuleSettings.APSettings.DisableDiscountMessage)
		DisplayDiscountMessage();

	// 1-34044 BK 1/8/10 Print Inventory Labels only visible when IN is installed
	pMainFrame->ModifyMenuForLicenseServer();

	// begbert 08-19-2010 1-34292 : show the Denali Office Interface pane if the CT Module Preferences don't say not to.
	// begbert 11-09-2010 1-34979 : Altered to use combo files.
	// begbert 11-12-2010 1-35115 : Moved the check for whether we're in classic view inside CreateDenaliOfficeView.
	if (!bClosing)
		((CCMSMDIMainFrame*)m_pMainWnd)->CreateDenaliOfficeView(_T("AccountsPayableCOMBO.XML"));

	return TRUE;
}

//---------------------------------------------------------------------------
// 1-13429 BK 8/31/04 make server call to see if there are any discounts that have time left before the discount date
void CCMSAP32App::DisplayDiscountMessage()
{
	CXML clsXML;
	CXMLParams clsXMLCommand;
	CXMLParams clsXMLData;
	CXMLParams clsXMLTable(true);
	CDataSet   clsDataSet;

	// Command & Connection string
	clsXMLCommand.MakeXMLCommand(&clsXMLCommand, _T("GET"), _T("AP"), _T("AP_DiscountTotal"));
	clsXMLCommand.AppendXMLConnection(&clsXMLData, CXMLParams::CN_COMPANY);
	// Params
	clsXMLTable.SetRoot(_T("TABLE"));
	clsXMLTable.MakeParam(_T("dteDate"), g_GBLSystemInformation.ApplicationSettings.SystemDate.Format(VAR_DATEVALUEONLY));
	clsXMLData.AppendXMLParam(&clsXMLTable);
	clsXML.m_szXMLCommand = clsXMLCommand.GetXML();
	clsXML.m_szXMLData = clsXMLData.GetXML();
	clsDataSet.LoadFromXML(clsXML.SendXML());

	// Get data from query results
	CDataTable	clsDataTable;
	CDataRow	clsDataRow;

	// if table exists get table and row
	if (!clsDataSet.TableExists(_T("Table")))	return;
	clsDataSet.GetTable(_T("Table"), &clsDataTable);
	clsDataTable.GetRow(0, &clsDataRow);
	if (clsDataRow.ColumnExists(_T("DiscountTotal")))
	{
		const double dDiscount = clsDataRow.XMLDbl(_T("DiscountTotal"), false);
		if (dDiscount != 0)
		{
			CDLG_APDiscountMessage clsMsg(dDiscount);
			clsMsg.DoModal();
		}
	}
}

//---------------------------------------------------------------------------
//Shared forms from other modules.
void CCMSAP32App::AddSharedDocTemplates()
{
	//Add Shared forms from Inventory
	CINDllFormManager clsINDllFormManager(this);
	m_pFormManager->RegisterSharedFormsFrom(clsINDllFormManager);

	CGLDllFormManager clsGLDllFormManager(this);
	m_pFormManager->RegisterSharedFormsFrom(clsGLDllFormManager);

	CBRDllFormManager clsBRDllFormManager(this);
	m_pFormManager->RegisterSharedFormsFrom(clsBRDllFormManager);
	//<TODO>Add Shared forms from other modules.
}

//---------------------------------------------------------------------------
int CCMSAP32App::ExitInstance()
{
	if (g_GBLSystemInformation.RunningInVirtualUI)
	{
		g_GBLSystemInformation.VUI->Stop();
	}
	if (m_pMainWnd && ::IsWindow(m_pMainWnd->GetSafeHwnd())) m_pMainWnd->SendMessage(WM_DESTROY);
	Sleep(100);
	return __super::ExitInstance();
}

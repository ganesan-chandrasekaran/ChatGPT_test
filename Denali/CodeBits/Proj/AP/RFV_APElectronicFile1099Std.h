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

#include "../apforms/resource.h"
#include "../apforms/RFV_APBasicStd.h"
#include "../gblforms/gblmiscprintdlg.h"
#include "../gblforms/DurWrapper.h"
#include "../GBLForms/CMSCountryComboBox.h"	//RS - 09/24/2025 - PBI 64621 - Added IRIS

const int NBR_FED_STATE = 56;	// Number of Fed/State fields
const int MAX_SERVER_CALLS = 250;	// 1-33838 BK 12/02/09 IRS limits file to 2.5 million records (server code returns up to 10,001 records with each server call - 10,000 will be written to file while the last record (10,001) will be used only making the next server call)
const int MAX_SERVER_RECORDS = 10000;	// 1-33838 BK 12/02/09 server code returns up to 10,001 records with each server call - 10,000 will be written to file while the last record (10,001) will be used only making the next server call
const int SERVER_BEGIN = 0;		// 1-33838 BK 12/02/09 m_nServerStatus = first server call
const int SERVER_CONTINUE = 1;		// 1-33838 BK 12/02/09 m_nServerStatus = need make additional server call
const int SERVER_FINISHED = 2;		// 1-33838 BK 12/02/09 m_nServerStatus = don't need any more server calls
const int PAYMENT_YEAR_2013 = 2013;	//RCG - 10/31/2023 - PBI 62409 - Added
const int PAYMENT_YEAR_2015 = 2015;	//RCG - 10/31/2023 - PBI 62409 - Added
const int PAYMENT_YEAR_2018 = 2018;	//RCG - 10/31/2023 - PBI 62409 - Added
const int PAYMENT_YEAR_2020 = 2020;	//RS - 11/25/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
const int PAYMENT_YEAR_2021 = 2021;	//RS - 11/17/2021 - PBI 59039 - Added 1099 to Electronic File for 2021
const int PAYMENT_YEAR_2023 = 2023;	//RCG - 10/20/2023 - PBI 62409 - Added DC and PA to Combined Federal/State Filing Program for 2023
const int PAYMENT_YEAR_2024 = 2024;	//RCG - 11/21/2024 - PBI 64417 - Added RI to Combined Federal/State Filing Program for 2024
const int PAYMENT_YEAR_2025 = 2025;	//RS - 09/30/2025 - PBI 65630 - Added OR to Combined Federal/State Filing Program for 2025
const int CURRENT_PAYMENT_YEAR = 2025;	//RCG - 11/04/2022 - PBI 60862 - Added for holding the current payment year. ***This year will need to be incremented each year going forward***

class AFX_EXT_CLASS CRFV_APElectronicFile1099Std : public CRFV_APBasicStd
{
	DECLARE_DYNCREATE(CRFV_APElectronicFile1099Std)
	//static const CString TAXFILENAME;
	//RS - 11/14/2025 - PBI 64621
	static const CString TAXFILEMISC;
	static const CString TAXFILENEC;
	static const CString TAXFILEFIRE;

protected:
	CRFV_APElectronicFile1099Std();           // protected constructor used by dynamic creation
	virtual ~CRFV_APElectronicFile1099Std();
	afx_msg void SelectDestDir();//Dir button handler
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual void OnFakeOK();
	CStatic m_lbl1099Form;	//RCG - 09/24/2025 - PBI 64621 - Added IRIS

	DECLARE_MESSAGE_MAP()
public:
	enum { IDD = IDD_APF_RFV_AP_MAGNETIC_MEDIA_1099_MISC_STD };
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	//Controls
	CCMSEdit						m_txtPath;

	//RCG - 09/24/2025 - PBI 64621 - Added IRIS
	CCMSComboBox					m_cboEFileWith;
	CCMSComboBox					m_cbo1099Form;
	//RCG - 10/27/2023 - PBI 63016 - Changed Payment Year from textbox to drop-down listbox
	CCMSComboBox					m_cboPaymentYear;
	COXCoolCtrl<CCMSCurrencyEdit>	m_txtBreakAmount;
	CCMSEdit						m_txtPayerTIN;
	//	PBI 41369	10/20/2017	mvt - Added State taxpayer ID
	CCMSEdit						m_txtPayerStateID;
	CCMSEdit						m_txtPayerNameCtrl;
	CCMSEdit						m_lblPayerStateID;

	//Vendor Number
	CCMSAutoFillEditEx				m_txtStartVendorNumber;
	CCMSAutoFillEditEx				m_txtEndVendorNumber;

	//Checkboxes
	CCMSCoolButton					m_chkUseLastYear;
	CCMSCoolButton					m_chkTestIndicator;
	CCMSCoolButton					m_chkServiceBureauIndicator;
	CCMSCoolButton					m_chkLastFilingIndicator;
	CCMSCoolButton					m_chkCartridgeTapeFileIndicator;
	CCMSCoolButton					m_chkCombinedFederalState;

	//Values
	//RCG - 09/24/2025 - PBI 64621 - Added IRIS
	CString			m_szEFileWith;
	CString			m_sz1099Form;
	CString			m_szPath;
	CString			m_szPaymentYear;
	CString			m_szBreakAmount;
	CString			m_szPayerTIN;
	//	PBI 41369	10/20/2017	mvt - Added State taxpayer ID
	CString			m_szPayerStateID;
	CString			m_szPayerNameCtrl;
	CString			m_szStartVendorNumber;
	CString			m_szEndVendorNumber;

	BOOL			m_bchkUseLastYear;
	BOOL			m_bchkTestIndicator;
	BOOL			m_bchkServiceBureauIndicator;
	BOOL			m_bchkLastFilingIndicator;
	BOOL			m_bchkCartridgeTapeFileIndicator;
	BOOL			m_bchkCombinedFederalState;

	virtual bool	Validate(void);
	afx_msg void OnEnKillfocusApfTxtPath();
	afx_msg void OnEnKillfocusApfTxtPayerNameCtrl();
	void LoadCombinedFedStateMap();

private:
	virtual void		LoadResources();
	virtual void		InitControls();
	virtual void		SetupLayoutManager();
	virtual void		SetControlSizes();
	virtual void		GetFormBounds(CWnd*& pRightBound, CWnd*& pBottomBound);
	//	virtual void		SetReportValues(CMSGBL::IReportInstantiator * pReportInstantiator);

	//	void FillControlMap();
	void InitAutofillFields(void);
	void SetControlTextLimits(void);
	//RCG - 10/27/2023 - PBI 63016 - Changed Payment Year from textbox to drop-down listbox
	void LoadComboBox(void);
	void ResetTotals(void);			//12/10/2007 CJB - 1-28229
	bool ValidateMagMedia(UINT& nMsg);

	CString PadLeft(CString szStringToPad, int nFinalLength, CString szPadString, bool bMakeExact = true);
	CString PadRight(CString szStringToPad, int nFinalLength, CString szPadString, bool bMakeExact = true);
	CString FormatNumber(double dNumber, int nFinalLength);
	CString GetCombCode(CString szState);	//12/06/2007 CJB - 1-28229  //State from Vendor Master Table for Combined Federal/State Code
	bool ReformatPhoneNumber(CString &szPhoneNumber);

	bool 		Load1099Data();					//Loads 1099 Data from Server
	bool 		Write1099Data();					//Write T, [A, B, C, K] for 1099-MISC, [A, B, C] for 1099-NEC, and F records to file
	bool		FileWrite(CString szData);			//Write Data to File
	bool		CheckNewDisk();					//Check to make sure removable disk is blank
	bool 		Write1099T();						//Write T record to file
	bool		Write1099A();						//Write A record to file
	//RS - 11/25/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
	bool		Write1099B_MISC();					//Write B records for 1099-MISC to file
	bool		Write1099C_MISC();					//Write C record for 1099-MISC to file
	bool		Write1099K();						//Write K record to file
	//RS - 11/25/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
	bool		Write1099B_NEC();					//Write B records for 1099-NEC to file
	bool		Write1099C_NEC();					//Write C record for 1099-NEC to file
	bool		Write1099F();						//Write F record to file
	//RS - 09/24/2025 - PBI 64621 - Added IRIS
	bool		Write_IRIS_1099_MISC();
	bool		Write_IRIS_1099_NEC();
	//RS - 1/15/2026 - PBI 64621 - Added CSV UTF-8 for IRIS
	void		WriteCsvUtf8_WithBOM(const CString& filePath, const CString& data);
	bool		IsValidEntityName(const CString& str);
	bool		IsValidPersonName(const CString& str);
	bool		IsValidAddress(const CString& str, int maxLen);
	bool		IsValidRecipientAddress(const CString& str, int maxLen);
	bool		IsValidCity(const CString& str, int maxLen);
	bool		IsValidRecipientCity(const CString& str, int maxLen);
	bool		IsValidState(const CString& str);
	bool		IsValidPostalCode(const CString& str);
	bool		isValidBoxAmount(double amount);
	bool		Do1099ErrorReport(const CStringArray& arrErrors);
	CCMSCountryComboBox		m_cboCountry;
	CString		GetCountryCode(CString szCountryCode);
	//RCG - 12/07/2016 - PBI 30627 - Removed Form 4804 functionality
	//bool 		Create4804Report() ;				// 4804 Report.
	//bool 		Load4804DATA(CDurWrapper *pDW) ;	// Runs 4804 by Calling I32 Functions.

	bool	m_bNewDisk;					//Tracks if we are starting the process
	bool	m_bRemovableDrive;			//Tracks whether drive is removable or not...
	int		m_nFilecount;				//Tracks which file we are on...increments if saving to removable drive.
	//RS - 11/21/2024 - PBI 64417 - Added
	int		m_nNumberARecords;			//Tracks number of A Records
	//RS - 12/18/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
	int		m_nNumberBMiscRecords;		//Tracks number of valid B Records (FedID != "") for 1099-MISC
	int		m_nNumberBNecRecords;		//Tracks number of valid B Records (FedID != "") for 1099-NEC
	bool	m_b1099NEC;					//Tracks if creating records for 1099-NEC or 1099-MISC
	int		m_nRecordSequenceNumber;	//Tracks record sequence number
	int		m_nServerCallCount;			// 1-33838 BK 12/02/09 count server calls
	int		m_nServerStatus;			// 1-33838 BK 12/02/09 status of server calls (SERVER_BEGIN, SERVER_CONTINUE, SERVER_FINISHED)
	CString m_szNextVendor;				// 1-33838 BK 12/02/09 save the last vendor to reset server call
	
	CDataSet m_ds1099DataSet;
	CDataTable m_dtTable;
	CDataTable m_dtBMiscRecords;
	CDataTable m_dtBNecRecords;         //RS - 11/25/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
	CMap<CString, LPCTSTR, CString, LPCTSTR>  mapCombinedFedState;

	double m_dMiscType1Total;		//Total Amount for 1099-MISC Type 1 
	double m_dMiscType2Total;		//Total Amount for 1099-MISC Type 2
	double m_dMiscType3Total;		//Total Amount for 1099-MISC Type 3
	double m_dMiscType4Total;		//Total Amount for 1099-MISC Type 4
	double m_dMiscType5Total;		//Total Amount for 1099-MISC Type 5
	double m_dMiscType6Total;		//Total Amount for 1099-MISC Type 6
	double m_dMiscType8Total;		//Total Amount for 1099-MISC Type 8
	double m_dMiscType9Total;		//Total Amount for 1099-MISC Type 9 currently always 0.
	double m_dMiscTypeATotal;		//Total Amount for 1099-MISC Type A
	double m_dMiscTypeBTotal;		//Total Amount for 1099-MISC Type B
	double m_dMiscTypeCTotal;		//Total Amount for 1099-MISC Type C
	double m_dMiscTypeDTotal;		//Total Amount for 1099-MISC Type D
	double m_dMiscTypeETotal;		//Total Amount for 1099-MISC Type E
	double m_dMiscTypeFTotal;		//Total Amount for 1099-MISC Type F
	double m_dMiscTypeGTotal;		//Total Amount for 1099-MISC Type G
	//RS - 11/17/2021 - PBI 59039 - Added 1099 to Electronic File for 2021
	double m_dMiscTypeHTotal;		//Total Amount for 1099-MISC Type H
	double m_dMiscTypeJTotal;		//Total Amount for 1099-MISC Type J
	//RS - 11/25/2020 - PBI 56232 - Added 1099-NEC to Electronic File for 2020
	double m_dNecType1Total;		//Total Amount for 1099-NEC Type 1
	double m_dNecType4Total;		//Total Amount for 1099-NEC Type 4

//12/05/2007 CJB - 1-28229  //Added Combined Federal/State Filing Program
	struct _tagElectronicFileKrecord
	{
		bool		bUsed;					//This State has B Records
		CString		szState;				//2 Character State abbreviation
		CString		szFedStateCode;			//Combined Federal/State Filing Code
		int			nNumberStateBRecords;	//Tracks number of valid B Records for a specific State
		double		dType1StateTotal;		//Total Amount for Type 1 for a specific State
		double		dType2StateTotal;		//Total Amount for Type 2 for a specific State
		double		dType3StateTotal;		//Total Amount for Type 3 for a specific State
		double		dType4StateTotal;		//Total Amount for Type 4 for a specific State
		double		dType5StateTotal;		//Total Amount for Type 5 for a specific State
		double		dType6StateTotal;		//Total Amount for Type 6 for a specific State
		double		dType8StateTotal;		//Total Amount for Type 8 for a specific State
		double		dType9StateTotal;		//Total Amount for Type 9 for a specific State currently always 0.
		double		dTypeAStateTotal;		//Total Amount for Type A for a specific State
		double		dTypeBStateTotal;		//Total Amount for Type B for a specific State
		double		dTypeCStateTotal;		//Total Amount for Type C for a specific State
		double		dTypeDStateTotal;		//Total Amount for Type D for a specific State
		double		dTypeEStateTotal;		//Total Amount for Type E for a specific State
		double		dTypeFStateTotal;		//Total Amount for Type F for a specific State
		double		dTypeGStateTotal;		//Total Amount for Type G for a specific State
		double		dTypeHStateTotal;		//Total Amount for Type H for a specific State
		double		dTypeJStateTotal;		//Total Amount for Type J for a specific State
	};

	_tagElectronicFileKrecord		m_ElectronicFileKrecordTotals[NBR_FED_STATE + 1];

public:
	afx_msg void OnCbnSelchangeApfCboPaymentYear();
	afx_msg void OnCbnSelchangeApfCboEfileWith();	//RCG - 09/24/2025 - PBI 64621 - Added IRIS
};

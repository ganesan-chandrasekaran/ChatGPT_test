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
 ******************************************************************************
 * PBI 4082 BK 4/8/13 removed old commented out code from C++
 ******************************************************************************/

// Ignore Spelling: Authorizer

using System;
using System.Data;
using System.Xml.Linq;
using CMCommon.Enumerators;
using CMCommon.Utilities;

namespace CMCommon.Settings
{
    /// <summary>
    ///
    /// </summary>
    public partial class CMModuleSettings
        : IDisposable
    {
        #region Constructors =====================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="CMModuleSettings"/> class.
        /// </summary>
        public CMModuleSettings(SystemInformation _SiObject = null)
        {
            SiObject = _SiObject;
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="CMModuleSettings"/> class.
        /// </summary>
        ~CMModuleSettings()
        {
            Dispose(false);
        }

        #endregion

        #region Methods ==========================================================

        /// <summary>
        /// Set the default values for the class
        /// </summary>
        protected virtual void Preset()
        {
            APIntegration = 0;
            ARIntegration = 0;
            BRIntegration = 0;
            GLIntegration = 0;
            INIntegration = 0;
            JCIntegration = 0;
            POIntegration = 0;
            PRIntegration = 0;
            SAIntegration = 0;
            PostingNumber = 0;
            MultipleUsers = false;
            LastBatch = string.Empty;
            MultiBatchMode = 0;
            CsvPath = string.Empty;
            CsvWarning = false;
        }

        /// <summary>
        /// Next batch.
        /// </summary>
        /// <param name="module">The module.</param>
        /// <returns></returns>
        public virtual string NextBatch(Module module = Module.Current)	// Next Batch Number
        {
            // PBI 28073 jhicks 07/01/2015 added module
            if (module == Module.Current || module == Module.Invalid) module = si.ApplicationSettings.Module;

            // PBI 3922 jhicks 04/11/2013 Added to increment the Last Batch code by 1
            // Set default batch code if not found
            var lastBatch = "AAAAAA";
            switch (module)
            {
                case Module.AccountsPayable:
                    lastBatch = si.ModuleSettings.APSettings.LastBatch;
                    break;
                case Module.JobCost:
                    lastBatch = si.ModuleSettings.JCSettings.LastBatch;
                    break;
                case Module.Payroll:
                    lastBatch = si.ModuleSettings.PRSettings.LastBatch;
                    break;
                case Module.Sales:
                    lastBatch = si.ModuleSettings.OESettings.LastBatch;
                    break;
                default:
                    lastBatch = SystemInformation.si.ModuleSettings.CurrentSettings.LastBatch;
                    break;
            }

            lastBatch = string.IsNullOrEmpty(lastBatch) ? "AAAAAA" : GBLMath.PadBase26(GBLMath.Base10To26(GBLMath.Base26To10(lastBatch) + 1), 6);

            return lastBatch;
        }

        /// <summary>
        /// Parse a row of data and fill the class variables from it.
        /// </summary>
        /// <param name="xeResult"></param>
        public virtual void Parse(XElement xeResult)
        {
            Preset();

            // PBI 15173 BK 1/20/13 if the entire data set is passed in get the TABLE
            var xe = xeResult;
            if (xeResult.Name == "NewDataSet")
                xe = Xml.Child(xeResult, "TABLE");

            if (si.ModulesInstalled.AccountsPayable.IsUsable)
                APIntegration = Xml.Short(xe, "bytAPIntegration", APIntegration);
            if (si.ModulesInstalled.AccountsReceivable.IsUsable)
                ARIntegration = Xml.Short(xe, "bytARIntegration", ARIntegration);
            if (si.ModulesInstalled.BankReconciliation.IsUsable)
                BRIntegration = Xml.Short(xe, "bytBRIntegration", BRIntegration);
            // PBI 18352 BK 3/20/14 get GL integration even if it's not installed, can still be report only
            GLIntegration = Xml.Short(xe, "bytGLIntegration", GLIntegration);
            if (!si.ModulesInstalled.GeneralLedger.IsUsable && (GLIntegration < 10 || GLIntegration > 12))
                GLIntegration = 0;
            if (si.ModulesInstalled.Inventory.IsUsable)
                INIntegration = Xml.Short(xe, "bytINIntegration", INIntegration);
            if (si.ModulesInstalled.JobCost.IsUsable)
                // PBI 27594 jhicks 08/19/2015 set JC module JC Integration to on
                JCIntegration = si.ApplicationSettings.Module == Module.JobCost ? (short)1 : Xml.Short(xe, "bytJCIntegration", JCIntegration);
            if (si.ModulesInstalled.PurchaseOrder.IsUsable)
                POIntegration = Xml.Short(xe, "bytPOIntegration", POIntegration);
            if (si.ModulesInstalled.Payroll.IsUsable)
                PRIntegration = Xml.Short(xe, "bytPRIntegration", PRIntegration);
            if (si.ModulesInstalled.SalesEntry.IsUsable)
                SAIntegration = Xml.Short(xe, "bytSAIntegration", SAIntegration);

            Location = Xml.String(xe, "strLocation", Location);
            PostingNumber = Xml.Long(xe, "intPostingNumber", PostingNumber);
            LastBatch = Xml.String(xe, "strLastBatch", LastBatch);
            MultipleUsers = Xml.Boolean(xe, "bolMultipleUsersInBatch", MultipleUsers);
            // PBI 24305 jhicks 10/28/2014 verify that MultiBatchMode exists in XML and use different field if not found
            MultiBatchMode = Xml.Enum(xe, Xml.Exists(xe, "bytBatchMode") ? "bytBatchMode" : "bolBatchType", MultiBatchMode);
            CsvPath = Xml.String(xe, "strCsvPath", CsvPath);
            CsvWarning = Xml.Boolean(xe, "bolCsvWarn", CsvWarning);
        }

        /// <summary>
        /// load User Defined Fields (UDF) Captions from data base
        /// </summary>
        /// <param name="xe"></param>
        public virtual void LoadDataUDFCaptions(
            XElement xe)
        {
            var UDFCaptions = new string[10];
            for (var n = 0; n < 10; n++)
            {
                var fieldName = "strUDF" + Convert.ToString(n + 1) + "Caption";
                UDFCaptions[n] = Xml.String(xe, fieldName, string.Empty);
            }
        }

        /// <summary>
        /// Loads the data UDF sales.
        /// </summary>
        /// <param name="xe"></param>
        public virtual void LoadDataUDFSales(
            XElement xe)
        {
            // called at startup from Sales (OE and POS) to fill global struct
        }

        /// <summary>
        /// Load UDFs for the current module
        /// </summary>
        /// <param name="xe"></param>
        /// <returns></returns>
        public virtual bool LoadUDFSettings(XElement xe)
        {
            var n = 0;
            si.ModuleSettings.UserDefinedFields.Clear();

            foreach (var row in Xml.Children(xe, "TABLE1"))
            {
                if (Xml.String(row, "strModule") == si.ApplicationSettings.Module.Code())
                    si.ModuleSettings.UserDefinedFields[n].Load(row);
                n++;
            }
            return false;
        }

        /// <summary>
        /// Loads the default printer settings.
        /// </summary>
        /// <returns>
        /// Return true if everything loaded OK.
        /// </returns>
        public virtual bool LoadDefaultPrinterSettings()
        {
            /*
            Report Types in PrintOptions
            eREPORTS			= 1;		// Reports		(OE Reports)
            ePOSTING			= 2;		// Posting		(OE Posting)
            ePAYROLLCHECKS		= 3;		// Payroll Checks
            eIMMEDIATECHECKS	= 4;		// Immediate Checks
            ePAYBILLSCHECKS		= 5;		// Pay Bills Checks
            ePURCHASEORDERS		= 6;		// Purchase Orders
            eSTATEMENTS			= 7;		// Statements
            eCHECKS				= 8;		// Checks
            eCOMBINED			= 9;		// Combined Reports

            Report Types in PrintOptionsPOS
            eREPORTS			= 1;		// Reports		(POS Reports)
            ePOSTING			= 2;		// Posting		(POS Posting)
            eCOMBINED			= 9;		// Combined Reports

            */
            // set ReportTypes array with the report types that are needed by each module
            int[] abReportTypes = { 1, 2, 0, 0 };
            //bool bCombinedReports = false;
            bool bSalesModule = false;

            switch (si.ApplicationSettings.Module)
            {
                case Module.AccountsReceivable:
                    abReportTypes[2] = 7;
                    break;
                case Module.AccountsPayable:
                    abReportTypes[2] = 4;
                    abReportTypes[3] = 5;
                    break;
                case Module.BankReconciliation:
                    abReportTypes[2] = 8;
                    break;
                case Module.Payroll:
                    abReportTypes[2] = 3;
                    break;
                case Module.PurchaseOrder:
                    abReportTypes[2] = 6;
                    break;
                case Module.Sales_Entry:
                case Module.OrderEntry:
                case Module.PointOfSale:
                    bSalesModule = true;
                    // if both OE and POS are installed add Combined reports element to array
                    if (si.ModulesInstalled.OrderEntry.IsUsable
                        && si.ModulesInstalled.PointOfSale.IsUsable)
                    {
                        abReportTypes[2] = 9;
                        //bCombinedReports = true;
                    }
                    break;
            }
            // add defaults for each report type
            for (int n8Cntr = 0; n8Cntr < 4; n8Cntr++)
            {
                // hit code 0 so done and exit
                if (abReportTypes[n8Cntr] == 0) break;

                SetDefaultPrintOptions(si.UserInformation.PrintOptions, n8Cntr, abReportTypes[n8Cntr]);
                // 1-24922 BK 7/12/06 only load POS print options if in the sales module
                // 1-24851 BK 7/06/06 if PointOfSale is installed load POS print options should not be dependent on whether OE is installed or not
                if (bSalesModule && si.ModulesInstalled.PointOfSale.IsUsable)
                    //if (bCombinedReports)
                    SetDefaultPrintOptions(si.UserInformation.PrintOptionsPOS, n8Cntr, abReportTypes[n8Cntr]);
            }
            return true;
        }

        private void SetDefaultPrintOptions(Accessor<PrintOptionsSettings> printOptions, int n8Idx, int v)
        {
            printOptions[n8Idx].ReportType = ReportTypes.Reports;
            printOptions[n8Idx].OutputType = PrintOutput.Printer;
            printOptions[n8Idx].Format = PrinterTypes.Laser;
            printOptions[n8Idx].PrinterSettings.Copies = 1;
            printOptions[n8Idx].Printer = "Default";
            printOptions[n8Idx].ExportType = ExportFormatType.WordForWindows;
            printOptions[n8Idx].Edit = true;
            printOptions[n8Idx].PrintReportParameters = true;
        }

        /// <summary>
        /// Loads the current printer settings.
        /// </summary>
        /// <param name="p_Table">The Table.</param>
        /// <returns></returns>
        public virtual bool LoadCurrentPrinterSettings(
            DataTable p_Table)
        {
            var bolReturn = true;
            var intRow = 0;
            try
            {
                foreach (DataRow dr in p_Table.Rows)
                {
                    if (Data.String(dr, "strModule") == si.ApplicationSettings.Module.Code())
                    {
                        si.UserInformation.PrintOptions[intRow].Load(dr);
                        intRow++;
                    }
                }
            }
            catch
            {
                bolReturn = false;
            }

            return bolReturn;
        }

        /// <summary>
        /// This Module Settings is of type...
        /// </summary>
        /// <value>
        /// This class is for this module.
        /// </value>
        public virtual CMCommon.Enumerators.Module IsForModule
        {
            get
            {
                return Enumerators.Module.Invalid;
            }
        }

        /// <summary>
        /// Gets the current authorizer settings.
        /// </summary>
        /// <param name="XMLCreditCardSettings">The XML credit card settings.</param>
        /// <param name="szFileName">Name of the sz file.</param>
        /// <returns></returns>
        public virtual string GetCurrentAuthorizerSettings(
            string XMLCreditCardSettings,
            string szFileName)
        {
            return string.Empty;
        }

        //void			SetDefaultPrintOptions(CGBLUserInfo::prnOptions* pPrintOptions, __int8 n8Idx, __int8 n8ReportType);
        //void			SetPrintOptions(CGBLUserInfo::prnOptions* pPrintOptions, __int8 n8Idx, CDataRow* pRow);

        #endregion

        #region Settings =========================================================

        /// <summary>
        /// Default Poll Location
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Last Posting Number
        /// </summary>
        public long PostingNumber { get; set; }

        /// <summary>
        /// Last Used Batch Number
        /// </summary>
        public string LastBatch { get; set; }

        /// <summary>
        /// AP Integration Level
        /// </summary>
        public short APIntegration { get; set; }

        /// <summary>
        /// AR Integration Level
        /// </summary>
        public short ARIntegration { get; set; }

        /// <summary>
        /// BR Integration Level
        /// 0=Not Integrated
        /// 1=Integrated Detail
        /// 2=Integrated Summary
        /// </summary>
        public short BRIntegration { get; set; }

        /// <summary>
        /// GL Integration Level
        /// </summary>
        public short GLIntegration { get; set; }

        /// <summary>
        /// IN Integration Level
        /// </summary>
        public short INIntegration { get; set; }

        /// <summary>
        /// JC Integration Level
        /// </summary>
        public short JCIntegration { get; set; }

        /// <summary>
        /// PO Integration Level
        /// </summary>
        public short POIntegration { get; set; }

        /// <summary>
        /// PR Integration Level
        /// </summary>
        public short PRIntegration { get; set; }

        /// <summary>
        /// SA Integration Level
        /// </summary>
        public short SAIntegration { get; set; }

        /// <summary>
        /// Multiple Users per Batch
        /// </summary>
        public bool MultipleUsers { get; set; }

        /// <summary>
        /// Single/Multi batch mode
        /// </summary>
        public Enumerators.MultiBatch MultiBatchMode
        {
            get
            {
                return App.MultiBatchMode;
            }
            set
            {
                App.MultiBatchMode = value;
            }
        }

        /// <summary>
        /// Default path to exporting csv files
        /// </summary>
        public string CsvPath { get; set; }

        /// <summary>
        /// Warn before overwriting csv files
        /// </summary>
        public bool CsvWarning { get; set; }

        /// <summary>
        /// Old UDF captions
        /// </summary>
        public string[] UDFCaptions { get; set; }

        #region Local Settings ===================================================

        /// <summary>
        /// The si object for use by this class or one inheriting from it.
        /// </summary>
        protected SystemInformation SiObject;

        /// <summary>
        /// Gets the proper System Information object.
        /// </summary>
        /// <value>
        /// The proper System Information object.
        /// </value>
        protected SystemInformation si
        {
            get
            {
                return SiObject ?? SystemInformation.si;
            }
        }

        /// <summary>
        /// Application Settings reference
        /// </summary>
        protected Settings.AppSettings App
        {
            get
            {
                return si.ApplicationSettings;
            }
        }

        #endregion

        #endregion

        #region Local Variables ==================================================

        //CCMSUserDefinedFields SelectedUDFs ;

        #endregion

        #region IDisposable Members ==============================================

        // Track whether Dispose has been called.
        private bool disposed = false;

        /// <summary>
        /// Disposal Routine
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// internal Disposal routine
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(
            bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if (disposing)
                {
                    SiObject = null;
                    // Dispose managed resources.
                }

                // Call the appropriate methods to clean up
                // unmanaged resources here.
                // If disposing is false,
                // only the following code is executed.
                //CloseHandle(handle);
                //handle = IntPtr.Zero;

                // Note disposing has been done.
                disposed = true;
            }
        }

        #endregion
    }
}

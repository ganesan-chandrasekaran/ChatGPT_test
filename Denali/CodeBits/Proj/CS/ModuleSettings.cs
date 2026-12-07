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

using System;
using CMCommon.Utilities;

namespace CMCommon.Settings
{
    /// <summary>
    /// Module Settings
    /// </summary>
    public class ModuleSettings
        : IDisposable
    {
        #region Constructor ======================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleSettings" /> class.
        /// </summary>
        /// <param name="_SiObject">The si object to use if we do not want to use the singleton.</param>
        internal ModuleSettings(SystemInformation _SiObject = null)
        {
            SiObject = _SiObject;
            Preset();
        }

        /// <summary>
        /// Releases unmanaged resources and performs other cleanup operations before the
        /// <see cref="ModuleSettings"/> is reclaimed by garbage collection.
        /// </summary>
        ~ModuleSettings()
        {
            Dispose(false);
        }

        #endregion

        #region Private Methods ==================================================

        /// <summary>
        /// Presets this instance.
        /// </summary>
        private void Preset()
        {

        }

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

        #endregion

        #region Settings =========================================================

        /// <summary>
        /// Gets or sets the current settings.
        /// </summary>
        /// <value>
        /// The current settings.
        /// </value>
        public CMModuleSettings CurrentSettings { get; set; }

        /// <summary>
        /// Controller Settings
        /// </summary>
        public ModuleSettingsCT CTSettings
        {
            get
            {
                _CTSettings = _CTSettings ?? new ModuleSettingsCT(SiObject);
                return _CTSettings;
            }
        }

        /// <summary>
        /// Accounts Payable Settings
        /// </summary>
        public ModuleSettingsAP APSettings
        {
            get
            {
                _APSettings = _APSettings ?? new ModuleSettingsAP(SiObject);
                return _APSettings;
            }
        }

        /// <summary>
        /// Accounts Receivable Settings
        /// </summary>
        public ModuleSettingsAR ARSettings
        {
            get
            {
                _ARSettings = _ARSettings ?? new ModuleSettingsAR(SiObject);
                return _ARSettings;
            }
        }

        /// <summary>
        /// Bank Reconciliation Settings
        /// </summary>
        public ModuleSettingsBR BRSettings
        {
            get
            {
                _BRSettings = _BRSettings ?? new ModuleSettingsBR(SiObject);
                return _BRSettings;
            }
        }

        /// <summary>
        /// General Ledger Settings
        /// </summary>
        public ModuleSettingsGL GLSettings
        {
            get
            {
                _GLSettings = _GLSettings ?? new ModuleSettingsGL(SiObject);
                return _GLSettings;
            }
        }

        /// <summary>
        /// Inventory Settings
        /// </summary>
        public ModuleSettingsIN INSettings
        {
            get
            {
                _INSettings = _INSettings ?? new ModuleSettingsIN(SiObject);
                return _INSettings;
            }
        }

        /// <summary>
        /// Job Cost Settings
        /// </summary>
        public ModuleSettingsJC JCSettings
        {
            get
            {
                _JCSettings = _JCSettings ?? new ModuleSettingsJC(SiObject);
                return _JCSettings;
            }
        }

        /// <summary>
        /// Purchase Order Settings
        /// </summary>
        public ModuleSettingsPO POSettings
        {
            get
            {
                _POSettings = _POSettings ?? new ModuleSettingsPO(SiObject);
                return _POSettings;
            }
        }

        /// <summary>
        /// Payroll Settings
        /// </summary>
        public ModuleSettingsPR PRSettings
        {
            get
            {
                _PRSettings = _PRSettings ?? new ModuleSettingsPR(SiObject);
                return _PRSettings;
            }
        }

        /// <summary>
        /// Sales - Order Entry
        /// </summary>
        public ModuleSettingsOE OESettings
        {
            get
            {
                _OESettings = _OESettings ?? new ModuleSettingsOE(SiObject);
                return _OESettings;
            }
        }

        /// <summary>
        /// User Defined Fields Settings
        /// </summary>
        public Accessor<UserDefinedFields> UserDefinedFields
        {
            get
            {
                _UserDefinedFields = _UserDefinedFields ?? new Accessor<UserDefinedFields>();
                return _UserDefinedFields;
            }
        }

        //public CAPSystemInformation	APSettings;
        //public CARSystemInformation	ARSettings;
        //public CBRSystemInformation	BRSettings;
        //public CCTSystemInformation	CTSettings;
        //public CDXSystemInformation	DXSettings;
        //public CGLSystemInformation	GLSettings;
        //public CINSystemInformation	INSettings;
        //public CJCSystemInformation	JCSettings;
        //public COESystemInformation	OESettings;
        //public CPOSystemInformation	POSettings;
        //public CPSSystemInformation	PSSettings;
        //public CPRSystemInformation	PRSettings;
        //public CSASystemInformation	SASettings;
        //public ISalesSystemInterfacePtr	GetSalesInterface(uint nModuleID);
        //public ISalesSystemInterfacePtr	GetCurrentSalesInterface();

        #endregion

        #region Local Variables ==================================================

        private ModuleSettingsCT _CTSettings;
        private ModuleSettingsAR _ARSettings;
        private ModuleSettingsAP _APSettings;
        private ModuleSettingsBR _BRSettings;
        private ModuleSettingsGL _GLSettings;
        private ModuleSettingsIN _INSettings;
        private ModuleSettingsJC _JCSettings;
        private ModuleSettingsPO _POSettings;
        private ModuleSettingsPR _PRSettings;
        private ModuleSettingsOE _OESettings;

        private Accessor<UserDefinedFields> _UserDefinedFields;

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
                    if (_CTSettings != null)
                        _CTSettings.Dispose();
                    _CTSettings = null;

                    if (_APSettings != null)
                        _APSettings.Dispose();
                    _APSettings = null;

                    if (_BRSettings != null)
                        _BRSettings.Dispose();
                    _BRSettings = null;

                    if (_GLSettings != null)
                        _GLSettings.Dispose();
                    _GLSettings = null;

                    if (_PRSettings != null)
                        _PRSettings.Dispose();
                    _PRSettings = null;

                    // PBI 24305 jhicks 10/28/2014 added AR & IN Settings
                    if (_ARSettings != null)
                        _ARSettings.Dispose();
                    _ARSettings = null;

                    if (_INSettings != null)
                        _INSettings.Dispose();
                    _INSettings = null;

                    // Dispose managed resources.
                    if (_UserDefinedFields != null)
                        _UserDefinedFields.Dispose(); // Clear will dispose of items.
                    _UserDefinedFields = null;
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

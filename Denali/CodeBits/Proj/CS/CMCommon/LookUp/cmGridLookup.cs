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
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.AutoFill;
using CMCommon.Enumerators;
using CMCommon.Lookup.Enumerators;
using CMCommon.Lookup.LookupDictionary;
using CMCommon.Utilities;
using Telerik.WinControls.UI;

namespace CMCommon.Lookup
{
    /// <summary>
    /// Lookup grid control used in lookup and to view records such as history records
    /// </summary>
    public partial class cmGridLookup
        : UserControl
    {
        #region Constructor ======================================================

        /// <summary>
        /// Initializes a new instance of the <see cref="cmGridLookup"/> class
        /// </summary>
        public cmGridLookup()
        {
            InitializeComponent();

            // default grid settings for the lookup
            cmGrid.AllowAddNewRow = false;
            cmGrid.AllowAutoSizeColumns = false;
            cmGrid.EnableFiltering = true;
            cmGrid.ShowColumnHeaders = true;
            cmGrid.ShowFilteringRow = true;
            cmGrid.ShowGroupedColumns = true;
            cmGrid.ShowGroupPanel = true;
            cmGrid.AllowColumnHeaderContextMenu = true;
            cmGrid.ReadOnly = false;
            cmGrid.AllowEditRow = false;
            cmGrid.EnableSorting = true;
            cmGrid.AllowRowReorder = true;
            cmGrid.AllowColumnReorder = true;
           
            UpdateUI();
            si.ApplicationSettings.CultureChanged += UpdateUI;
        }

        #endregion

        #region Grid column formatting and data retrieval ========================

        /// <summary>
        /// Server call to layout grid and get lookup records
        /// </summary>
        public int ShowLookup()
        {
            if (LookupID != null && _formInfo != null)
            {
                if (LookupID == "LKP_GL_SEGMENT")
                {
                    cmGrid.ShowColumnHeaders = false;
                    cmGrid.ShowGroupPanel = false;
                }

                // begbert 10-10-2013 Bug 8684 : Store the sort by in a member variable so it's available during a reload.
                xeSortBy = new XElement("SORTBY");
                if (LookupID == "LKP_UDF_TYPES")
                {
                    XElement el = new XElement("SORTBY");
                    el.Add(new XElement("strCaption", 0));
                    xeSortBy = el;
                }
                XElement xe = XElement.Parse(_formInfo.ColumnXML);
                CreateColumns(xe);
                cmGrid.DoLayout();
                // PBI 18568 BK 4/4/14 multi-segment account numbers needs autofill turned off in lookup so filter will work
                if (acctControl != null && si.SegmentSetup.NumberOfSegments > 1)
                    acctControl.AllowAutofill = false;

                //// PBI 13780 BK 10/10/14 if data is sent directly to lookup load it up and skip the server call
                //if (DirectData != null)
                //{
                //    LoadDataDirectly();
                //    return;
                //}

                // begbert 10-10-2013 Bug 8684 : Extracted the server call out into its own function
                DoServerCall();
                return cmGrid.RowCount;
            }
            return 0;
        }

        /// <summary>
        /// Does the server call and loads the grid.
        /// </summary>
        /// <remarks>
        /// begbert 10-10-2013 Bug 8684 : Refactored this into its own function so it could be used to refresh the lookup's contents after an add/view.
        /// </remarks>
        public void DoServerCall()
        {
            // PBI 13780 BK 10/10/14 if data is sent directly to lookup load it up and skip the server call
            if (DirectData != null && DirectData.HasElements)
            {
                LoadDataDirectly();
                return;
            }

            DataSet ds = null;
            ServerCall sc = null;
            try
            {
                sc = ServerCall.New();

                if (_formInfo.Module == Module.Global)
                    sc.ConnectionType = CMCommon.Enumerators.ConnectionType.Primary;
                else
                    sc.ConnectionType = CMCommon.Enumerators.ConnectionType.Company;
                sc.Command = ServerCommand.LOOKUP;
                sc.Module = _formInfo.Module;
                sc.Object = LookupID;

                Xml.Add(sc.DataRoot, xeSortBy);
                Xml.Add(sc.DataRoot, "ROWCOUNT", "9999999");

                // PBI 1713 BK 3/8/13 added filterID parameter to filter data displayed
                if (!string.IsNullOrEmpty(LookupFilterID))
                    Xml.Add(sc.DataRoot, "FILTERID", LookupFilterID);

                // primary key information and filtered by info
                if (LookupKeyInfo != null)
                {
                    var lki = new XElement("KEY_INFORMATION");
                    foreach (var keyinfo in LookupKeyInfo)
                        Xml.Add(lki, keyinfo);
                    Xml.Add(sc.DataRoot, lki);
                }

                NetDLLConnector.Instance.DoXMLCommand(ref sc, false);
                if (sc.Errors.HasErrors)
                    sc.Errors.DisplayErrors();
                else
                {
                    //AR 09/09/2025 Bug 65702 - Added try catch for out of memory
                    try
                    {
                        ds = Xml.XMLToDataset(sc.Return);
                    }
                    catch (OutOfMemoryException ex)
                    {
                        Errors.LogException(ex);
                        CMMessageBox.Show(this, "IDS_INSUFFICIENT_MEMORY_MSG", "IDS_INSUFFICIENT_MEMORY", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                  
                 if (ds != null)
                {                    
                    //Virtual Mode will be reimplemented when updating the Telerik.
                    //see for reference https://docs.telerik.com/devtools/winforms/knowledge-base/high-performance-with-radgridview
                    // VirtualMode is faster grouping, filtering large data sets
                    //cmGrid.VirtualMode = false;
                    //if (ds.Tables[0].Rows.Count > 100000)
                    //    cmGrid.VirtualMode = true;

                    cmGrid.DataSource = null;
                    cmGrid.DataSource = ds.Tables[LookupID];

                    // select row
                    if (cmGrid.RowCount > 0 && FindSeedValue() < 0)
                        cmGrid.Rows[0].IsSelected = true;

                    if (cmGrid.RowCount == 0)
                        ds = null;
                    ds = null;
                }
                cmGrid.InvalidateGrid();
            }
            catch (Exception ex)
            {
                CMCommon.Errors.LogException(ex);
            }
            finally
            {
                if (ds != null)
                    ds.Dispose();
                ds = null;
                if (sc != null)
                    sc.Dispose();
                sc = null;
            }
        }

        // PBI 13780 BK 10/10/14 Load data directly into the grid, bypassing a server call
        private void LoadDataDirectly()
        {
            if (DirectData == null) return;

            DataSet ds = new DataSet();
            //AR 09/09/2025 Bug 65702 - Added try catch for out of memory.
            try
            {
                ds = Xml.XMLToDataset(DirectData.ToString());
            }
            catch (OutOfMemoryException ex)
            {
                Errors.LogException(ex);
                CMMessageBox.Show(this, "IDS_INSUFFICIENT_MEMORY_MSG", "IDS_INSUFFICIENT_MEMORY", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ds.Locale = System.Globalization.CultureInfo.InvariantCulture;
            
            //Virtual Mode will be reimplemented when updating the Telerik.
            //see for reference https://docs.telerik.com/devtools/winforms/knowledge-base/high-performance-with-radgridview
            // VirtualMode is faster grouping, filtering large data sets
            //cmGrid.VirtualMode = false;
            //if (ds.Tables[0].Rows.Count > 100000)
            //    cmGrid.VirtualMode = true;
           
            cmGrid.DataSource = null;
            cmGrid.DataSource = ds.Tables[0];

            // select row
            if (cmGrid.RowCount > 0 && FindSeedValue() < 0)
                cmGrid.Rows[0].IsSelected = true;

            cmGrid.InvalidateGrid();
            ds = null;
        }

        /// <summary>
        /// Create lookup columns based on COLUMNINFO xml generated from dictionary
        /// </summary>
        /// <param name="xe">XElement element</param>
        /// <remarks>
        /// begbert 10-10-2013 Bug 8684 : removed the xeSortBy parameter since it's now a member variable.
        /// </remarks>
        private void CreateColumns(
            XElement xe)
        {
            foreach (var xeCol in xe.Elements("COLUMNINFO"))
            {
                string dbField = Xml.String(xeCol, "strField");
                bool primaryKey = Xml.Boolean(xeCol, "bolPrimaryKey");
                var formatType = Xml.Enum(xeCol, "intFormatType", ColumnType.Invalid);
                int width = Xml.Int(xeCol, "intWidth");
                string resourceID = Xml.String(xeCol, "ResourceID");

                // when display is unchecked in dictionary must set the width to 0 to hide the column
                if (dbField == "" || width == 0) continue;

                // PBI 2594 BK 8/23/13 removed references that were setting columns to Readonly
                // replaced by setting whole grid to ReadOnly or by setting AllowEditRows = false
                switch (formatType)
                {
                    case ColumnType.Currency:
                    case ColumnType.Currency4:
                    case ColumnType.Numeric4:
                    case ColumnType.Integer:
                    case ColumnType.Size:
                    case ColumnType.TransNumber:
                        cmGrid.AddNumber().With(c =>
                        {
                            c.Name = dbField;
                            c.FieldName = dbField;
                            c.HeaderText = resourceID.ResString();
                            c.Width = width * ColumnWidthMultiplyer;
                            c.TextAlignment = ContentAlignment.MiddleRight;
                            c.NumericControl.AllowThousands = true;
                            switch (formatType)
                            {
                                case ColumnType.Currency:
                                    c.NumericControl.NumericFormat = NumberFormat.Currency;
                                    c.NumericControl.DigitsRight = 2;
                                    break;
                                case ColumnType.Currency4:
                                    c.NumericControl.NumericFormat = NumberFormat.Currency;
                                    c.NumericControl.DigitsRight = 4;
                                    break;
                                case ColumnType.Numeric4:
                                    c.NumericControl.NumericFormat = NumberFormat.Decimal;
                                    c.NumericControl.DigitsRight = 4;
                                    break;
                                default:
                                    c.NumericControl.NumericFormat = NumberFormat.Decimal;
                                    c.NumericControl.DigitsRight = 0;
                                    break;
                            }
                        });
                        break;
                    case ColumnType.Date:
                        // PBI 1958 BK 3/18/2015 replaced DateTime column with date column, since I removed DateTime column from grid
                        cmGrid.AddDate().With(c =>
                        {
                            c.Name = dbField;
                            c.FieldName = dbField;
                            c.HeaderText = resourceID.ResString();
                            c.Width = width * ColumnWidthMultiplyer;
                            c.TextAlignment = ContentAlignment.MiddleCenter;
                            // PBI 11089 jhicks 10/18/2013 Modified format string to display date correctly
                            c.FormatString = "{0:d}";
                        });
                        break;

                    case ColumnType.GLAccount:
                        cmGrid.AddGLAccount().With(c =>
                        {
                            c.Name = dbField;
                            c.FieldName = dbField;
                            c.HeaderText = resourceID.ResString();
                            c.Width = width * ColumnWidthMultiplyer;
                            c.WrapText = false;
                            c.TextAlignment = ContentAlignment.MiddleLeft;
                            // PBI 18568 BK 4/4/14 get ref (pointer) to GL account control in this column
                            acctControl = c.GridAccountControl;
                        });
                        break;
                    case ColumnType.Batch:
                        //        coldef.DisplayFormatFunc = GridColumnDefinition.FormatBatchDisplay;
                        break;
                    case ColumnType.CreditDebit:
                        //        coldef.DisplayFormatFunc = GridColumnDefinition.FormatCreditDebitDisplay;
                        break;
                    case ColumnType.YesNo:
                    case ColumnType.ComboType:
                        FormatEncodedDisplay(LookupID, dbField, resourceID, width);
                        break;
                    // case ColumnType.YesNo:
                    case ColumnType.TrueFalse:
                    default:
                        cmGrid.AddTextBox().With(c =>
                        {
                            c.Name = dbField;
                            c.FieldName = dbField;
                            c.HeaderText = resourceID.ResString();
                            c.Width = width * ColumnWidthMultiplyer;
                            c.WrapText = false;
                            if (formatType == ColumnType.UnformattedNumber)
                                c.TextAlignment = ContentAlignment.MiddleRight;
                            else
                                c.TextAlignment = ContentAlignment.MiddleLeft;
                        });
                        break;
                }

                if (primaryKey)
                {
                    if (string.IsNullOrWhiteSpace(KeyField))
                        KeyField = dbField;
                    xeSortBy.Add(new XElement(dbField, "0"));
                }
            }
        }

        // number formats - localization
        // http://msdn.microsoft.com/en-us/library/system.globalization.numberformatinfo.aspx
        // http://msdn.microsoft.com/en-us/library/dwhawy9k.aspx
        private string GetNumberFormat(
            ColumnType formatType)
        {
            switch (formatType)
            {
                case ColumnType.Currency:
                    return "{0:C}";
                case ColumnType.Currency4:
                    return "{0:C4}";
                case ColumnType.Numeric4:
                    return "{0:N4}";
                case ColumnType.Integer:
                case ColumnType.UnformattedNumber:
                    return "{0:N}";
                default:
                    return string.Empty;
            }
        }
        #endregion

        #region Find Row =========================================================

        // Locate a record in the grid and highlight the row
        private int FindSeedValue()
        {
            int rowIndex = -1;
            if (!string.IsNullOrEmpty(seedValue) && !string.IsNullOrEmpty(KeyField))
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    foreach (GridViewRowInfo row in cmGrid.Rows)
                    {
                        // PBI 16412 BK 4/4/12 added trim() and toUpper() to grid value and seed value to make search more accurate
                        string currentValue = row.Cells[KeyField].Value.ToString().Trim().ToUpper();
                        string searchSeedValue = seedValue.Trim().ToUpper();
                        //RS - 10/14/21 - Bug 55834 - Corrected so PR Transaction Number Lookup highlights correct item
                        if (string.Compare(currentValue, searchSeedValue) == 0)
                        {
                            rowIndex = row.Index;
                            break;
                        }
                    }
                    // if row wasn't found move to last row
                    if (rowIndex < 0 && cmGrid.Rows.Count > 0)
                        rowIndex = cmGrid.Rows.Count - 1;

                    SelectRow(rowIndex);
                }
                catch (Exception ex)
                {
                    CMCommon.Errors.LogException(ex);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
            return rowIndex;
        }

        // highlight the selected row
        private void SelectRow(int rowIndex)
        {
            cmGrid.ClearSelection();
            cmGrid.Rows[rowIndex].IsSelected = true;
            cmGrid.Rows[rowIndex].IsCurrent = true;
        }

        #endregion

        #region Event Management =================================================

        /// <summary>
        /// Update UI event handler that is called when the Culture Changes
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        void UpdateUI(object sender, EventArgs e)
        {
            UpdateUI();
        }

        /// <summary>
        /// Update the controls on the control
        /// </summary>
        protected void UpdateUI()
        {
            foreach (Control controlA in Controls)
            {
                CMUIHelper.ProcessSingleControl(controlA);
            }
        }

        /// <summary>
        /// Handles the CellDoubleClick event of the cmGrid control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmGrid_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (SelectMe != null)
            {
                SelectMe(this, null);
            }
        }

        // PBI 1506 BK 5/2/13 lookup selection is made when user clicks enter key
        private void cmGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && SelectMe != null)
            {
                SelectMe(this, null);
            }
        }

        #endregion

        #region Public Properties ================================================

        /// <summary>
        /// Returns record of the selected value from the lookup
        /// </summary>
        public XElement SelectedRecord
        {
            get
            {
                XElement xeRecord = new XElement("RECORD");

                GridViewRowInfo ri = cmGrid.CurrentRow;
                if (ri != null && ri.DataBoundItem != null)
                {
                    DataRow dr = ((DataRowView)ri.DataBoundItem).Row;
                    // begbert 05-22-2013 PBI 2391 : Switched to a data-retrieving method that works with hidden columns.
                    for (int i = 0; i < dr.ItemArray.Length; i++)
                    {
                        string name = dr.Table.Columns[i].ColumnName;
                        string value = dr.ItemArray[i].ToString();
                        Xml.Add(xeRecord, name, value);
                    }
                }
                return xeRecord;
            }
        }

        /// <summary>
        /// Returns the selected value from the lookup
        /// </summary>
        public string SelectedValue
        {
            get
            {
                // PBI 1947 BK 7/25/13 when user adds new code or edits code in maintenance form, opened from add
                // or view buttons, don't search for code in lookup just pass it through, autofill will get the record
                if (!fromAddViewMaintForm)
                {
                    selectedValue = string.Empty;

                    GridViewRowInfo ri = cmGrid.CurrentRow;
                    if (ri != null && !string.IsNullOrEmpty(KeyField) && ri.Cells[KeyField].Value != null)
                        selectedValue = ri.Cells[KeyField].Value.ToString();
                }
                //JB - 10/21/21 - Bug 51142
                //fromAddViewMaintForm = false;
                return selectedValue;
            }
            // set value sent in from autofill to select row in lookup
            set { seedValue = value; }
        }

        /// <summary>
        /// Set selected value from the maintenance form
        /// </summary>
        public string SelectedValueAddView
        {
            set
            {
                // PBI 1947 BK 7/25/13 implemented opening maintenance form from lookup Add/View buttons
                fromAddViewMaintForm = true;
                selectedValue = value;
                SelectMe(this, null);
            }
        }

        /// <summary>
        /// Fill lookup will with data passed in instead of from a database table
        /// </summary>
        public XElement DirectData { get; set; }

        /// <summary>
        /// Lookup ID that was generated from dictionary
        /// </summary>
        public string LookupID { get; set; }

        /// <summary>
        /// Database field used to retrieve SelectedValue from lookup
        /// </summary>
        public string KeyField { get; set; }

        /// <summary>
        /// Filter ID as appears in dictionary
        /// </summary>
        public string LookupFilterID { get; set; }

        /// <summary>
        /// Value returned to autofill control
        /// </summary>
        public IEnumerable<XElement> LookupKeyInfo { get; set; }

        /// <summary>
        /// Form and column info generated from dictionary
        /// </summary>
        public LookupFormInfo FormInfo
        {
            get { return _formInfo; }
            set { _formInfo = value; }
        }

        /// <summary>
        /// Gets the si.
        /// </summary>
        protected CMCommon.Settings.SystemInformation si
        {
            get
            {
                return CMCommon.Settings.SystemInformation.si;
            }
        }

        /// <summary>
        /// Select a particular record from the items on the grid
        /// </summary>
        public event EventHandler<EventArgs> SelectMe;

        #endregion

        #region Private Data =====================================================

        private LookupFormInfo _formInfo;
        private string seedValue = null;
        private string selectedValue = null;
        private bool fromAddViewMaintForm = false;
        private cmAutoFillGLAcct acctControl = null;

        private const int ColumnWidthMultiplyer = 7;

        private XElement xeSortBy; // begbert 10-10-2013 Bug 8684 : Added this to use while reloading the grid.

        #endregion
    }
}

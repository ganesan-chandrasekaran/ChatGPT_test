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
 ******************************************************************************
 PBI 2496 BK 3/15/2013 changed edit control from RadMaskEdit, that was being used temporarily, back to RadTextbox and removed all code that tried to change the mask
        RadMaskEdit wasn't the solution to using the control as a numeric control because when control needs to display Start or End (as in a range control) bad things happened
        Also added code to only allow input of numbers in the textbox when being used as a numeric control
        Also removed old commented out code that was trying to adjust control when embedded in grid, this code was replaced with better code earlier

 PBI 2188 BK 6/19/13 updated TextBoxItem_KeyDown event to contain same numeric characters to be entered as numeric control, except for decimal and minus

 PBI 6405 BK 8/7/13 removed FetchExtraData, PopulateExtraData that was unnecessary and caused problems opening a form from the Add/View buttons
        FetchExtraData was also forcing 2 server calls.  Instead set FetchRecord = true and register AutoFill.LookupSelected to add
        an event to your code to get the record selected.

 PBI 7494/2594 BK 9/11/13 Added code (AutoFill.Embedded) to exit got / lost focus events when control is used in grid,
        to avoid extra work after control is removed from the cell

 ******************************************************************************/

// Ignore Spelling: mea

using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Xml.Linq;
using CMCommon.Enumerators;
using CMCommon.Lookup.EventArguments;
using Telerik.WinControls.Design;
using Telerik.WinControls.UI;

namespace CMCommon.AutoFill
{
    /// <summary>
    /// An edit control offering lookup and autofill functionality.
    /// </summary>
    [ToolboxItem(true)]
    public partial class cmAutoFill
        : cmAutoFillBase
    {
        #region Construction/Initialization ======================================

        /// <summary>
        /// Initializes a new instance of the <see cref="cmAutoFill" /> class.
        /// </summary>
        public cmAutoFill()
        {
            InitializeComponent();
            AutoFill = new AutoFillCore(this);

            AutoFill.OnLookupSelect += OnLookupSelect;
            AutoFill.OnLookupActive += UpdateMouseCursor;
            AutoFill.MaxLengthEvent += new EventHandler(OnMaxLength_Handler);
            AutoFill.DefaultTextEvent += new EventHandler(OnDefaultTextEvent_Handler);
            AutoFill.EmbeddedControl += new EventHandler(OnEmbeddedControl_Handler);

            textbox.TextBoxElement.TextBoxItem.DoubleClick += new EventHandler(TextBoxItem_DoubleClick);
            textbox.TextBoxElement.TextBoxItem.KeyDown += new KeyEventHandler(TextBoxItem_KeyDown);
            textbox.TextBoxElement.TextBoxItem.KeyUp += new KeyEventHandler(TextBoxItem_KeyUp);
            textbox.TextBoxElement.TextBoxItem.GotFocus += new EventHandler(TextBoxItem_GotFocus);
            textbox.TextBoxElement.TextBoxItem.LostFocus += new EventHandler(TextBoxItem_LostFocus);
            textbox.TextBoxElement.TextBoxItem.Click += new System.EventHandler(TextBoxItem_Click);
            textbox.MaxLength = AutoFill.MaxLength;
            textbox.TextChanged += (sender, e) => OnTextChanged(e);
        }

        /// <summary>
        /// Called when lookup select event is triggered.
        /// </summary>
        /// <param name="lookup">The lookup.</param>
        private void OnLookupSelect(Lookup.LookupForm lookup)
        {
            // save lookup record so autofill knows we used the lookup to get data
            lookupRecord = lookup.SelectedRecord;

            var selectedRecord = lookup.SelectedRecord;
            if (selectedRecord == null) return;

            // set property with lookup info selection (SelectedRecord = data from lookup only)
            if (AutoFill.FetchRecord)
                AutoFill.RetrieveSelectedRecord = selectedRecord;

            // set text and description, if required
            // begbert 09-27-2016 Bug 36625 : We set last known text here, because values coming from the lookup don't trigger autofill lostFocus actions
            lastKnownText = Text = lookup.SelectedValue;

            // PBI 6405 BK 8/8/13 if add/view button was clicked on lookup don't notify form of the selection
            if (lookup.ButtonClickedAdd || lookup.ButtonClickedView) return;

            PopulateDescription(selectedRecord);

            // return message to form that lookup has been selected
            LookupEventArgs args = new LookupEventArgs();
            args.SelectedRecord = selectedRecord;
            AutoFill.OnLookupSelected(this, args);

            // send message to code form to fill controls
            AutoFill.OnForceLoadOfData(true);

            // move focus to the next control
            // begbert 08-14-2020 Bug 55236 : And make sure we don't do it more than once per text
            //   value, because apparently this function gets called way more often than it should.
            if (lastSentKeysText != Text)
            {
                lastSentKeysText = Text;
                SendKeys.Send(((char)Keys.Tab).ToString());
            }
        }

        #endregion

        #region Event Management =================================================

        // autofill control lost focus
        private void cmAutoFill_Leave(object sender, EventArgs e)
        {
            lastSentKeysText = "";

            if (AutoFill.Embedded) return;

            // range control - fill end control with text if required (PBI 5174 BK 10/2/13 when lost focus)
            if (AutoFill.RangeCompanionControl != null && AutoFill.RangeStartControl && AutoFill.RangeFillEndControl)
            {
                string endText = ((cmAutoFill)AutoFill.RangeCompanionControl).Text;
                if (string.IsNullOrEmpty(endText) || endText == "0")
                    ((cmAutoFill)AutoFill.RangeCompanionControl).Text = Text;
            }

            // send event to form that autofill is finished all it's work and has lost focus
            if (!AutoFill.IsLookupShowing)
                AutoFill.OnLostFocus();
        }

        // autofill control got focus
        private void cmAutoFill_Enter(object sender, EventArgs e)
        {
            lastSentKeysText = "";

            if (AutoFill.Embedded) return;
            lastKnownText = Text;

            // underline caption
            if (AutoFill.AllowAutofill)
            {
                AutoFill.UnderlineLabelText(AutoFill.LabelCaption, true);
                AutoFill.UnderlineLabelText(AutoFill.LabelColumnHeader, true);
            }
        }

        // Event handler to set maximum length of characters that can be entered into textbox
        private void OnMaxLength_Handler(object sender, EventArgs e)
        {
            textbox.MaxLength = AutoFill.MaxLength;
        }

        // Event handler to set null text (start, end, etc)
        private void OnDefaultTextEvent_Handler(object sender, EventArgs e)
        {
            textbox.NullText = AutoFill.RangeTextID.ResString();
        }

        // Event handler to set padding on control when it's embedded into another control, such as the grid
        private void OnEmbeddedControl_Handler(
            object sender,
            EventArgs e)
        {
            if (AutoFill.Embedded)
            {
                // Removed top & bottom padding, when control is embedded in grid
                ((Telerik.WinControls.UI.RadTextBoxElement)(textbox.GetChildAt(0))).Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            }
        }

        #endregion

        #region Public Methods ===================================================

        /// <summary>
        /// This carries out the autofill server call normally done when the control loses focus.
        /// </summary>
        public void DoAutofill(bool evenIfUnchanged = false)
        {
            // Do server call when:
            // Autofill control is the KeyLookup control on form
            // FetchRecord flag is on, user has typed entry into textbox (lookup was not used to set text)
            // Note: No server call is made after the lookup is closed only fields defined in the lookup are returned
            if (AutoFill.KeyFieldOnForm || (AutoFill.FetchRecord && (!AutoFill.IsTextboxInLookupMode || !string.IsNullOrEmpty(AutoFill.AddViewFormClass))))
            {
                // PBI 1947 BK 7/29/13 when returning from code form opened from lookup Add/View buttons
                // and using fetch record (because form requires more fields) make call to DoAutofill first then
                // regular server call. This is necessary because of TaxCode that requires knowing the tax type to fetch the record
                if (AutoFill.FetchRecord && !string.IsNullOrEmpty(AutoFill.AddViewFormClass))
                    AutoFill.DoAutofill(Text);

                XElement returnData = AutoFill.DoServerCall(Text);
                LookupEventArgs args = new LookupEventArgs();
                args.SelectedRecord = returnData;
                PopulateDescription(returnData);

                // return message to form that lookup or autofill have been selected
                AutoFill.OnLookupSelected(this, args);
                AutoFill.OnForceLoadOfData(true);
            }
            // begbert 03-11-2016 Bug 33438 : If we've been asked to do lookup calls after autofills and we haven't
            //   fetched/reported the lookup selection for the current value yet, go get the fields and report them.
            else if (AutoFill.DoLookupCallAfterAutofill && (evenIfUnchanged || AutoFill.HaveReportedLookupSelectionFor != Text))
            {
                AutoFill.RetrieveSelectedRecord = AutoFill.DoLookupServerCall(Text);
                LookupEventArgs args = new LookupEventArgs();
                args.SelectedRecord = AutoFill.RetrieveSelectedRecord;
                PopulateDescription(AutoFill.RetrieveSelectedRecord);

                // return message to form that lookup or autofill have been selected
                AutoFill.OnLookupSelected(this, args);
                AutoFill.OnForceLoadOfData(true);
            }
            // PBI 27685 BK 2/20/15 added code to send back null if autofill entry made but AutoFill.FetchRecord = false
            // Need this because there was no notification if and person typed in a code when AutoFill.FetchRecord = false
            // Whenever LookupSelected is used the programmer MUST check for null before trying to use it
            else if (lookupRecord == null)
            {
                LookupEventArgs args = new LookupEventArgs();
                args.SelectedRecord = null;
                AutoFill.OnLookupSelected(this, args);
            }
            lookupRecord = null;
        }

        /// <summary>
        /// Validate data in the control, display error message, and set focus to the control
        /// </summary>
        /// <param name="displayMessage">display a message box?</param>
        /// <param name="allowEmpty">allow control to be empty?</param>
        /// <param name="pageView">for setting focus to RadPageView tab control</param>
        /// <param name="page">for setting focus to selected page in the tab control</param>
        /// <param name="module">current module</param>
        /// <param name="ignoreCase"><c>true</c> to ignore case during the comparison; otherwise, <c>false</c>.</param>
        /// <returns>
        ///   <c>true</c> if the specified display message is valid; otherwise, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// PBI 8474 BK 8/29/13 added this validation, PBI 13297 BK 2/19/14 added pageView and page to set focus to control
        /// </remarks>
        public bool IsValid(bool displayMessage = true, bool allowEmpty = false, RadPageView pageView = null, RadPageViewPage page = null, Module module = Module.Current, bool ignoreCase = false)
        {
            string text = textbox.Text;

            // control is empty
            if (string.IsNullOrEmpty(text))
            {
                if (allowEmpty) return true;
                if (displayMessage)
                {
                    if (pageView != null && page != null)
                        pageView.SelectedPage = page;
                    return CMMessageBox.ShowValidationControlBlank(Parent, this, AutoFill.LabelCaption.Text, module);
                }
                return false;
            }

            // validate data entered into the control
            if (string.Compare(AutoFill.DoAutofill(text), text, ignoreCase) != 0)
            {
                if (displayMessage)
                {
                    if (pageView != null && page != null)
                        pageView.SelectedPage = page;
                    return CMMessageBox.ShowValidationControlInvalid(Parent, this, AutoFill.LabelCaption.Text, text);
                }
                return false;
            }
            // passed the tests all is good
            return true;
        }

        /// <summary>
        /// Validate control is not blank, display validation error message, and set focus to the control
        /// </summary>
        /// <param name="pageView">for setting focus to RadPageView tab control</param>
        /// <param name="page">for setting focus to selected page in the tab control</param>
        /// <param name="module">current module</param>
        /// <returns></returns>
        public bool IsNotBlank(RadPageView pageView = null, RadPageViewPage page = null, Module module = Module.Current)
        {
            // control is empty
            if (string.IsNullOrEmpty(textbox.Text.Trim()))
            {
                if (pageView != null && page != null)
                    pageView.SelectedPage = page;
                CMMessageBox.ShowValidationControlBlank(Parent, this, AutoFill.LabelCaption.Text, module);
                return false;
            }
            // passed the tests all is good
            return true;
        }

        /// <summary>
        /// Called from grid to DoAutofill before control is cleared and removed, in order to get the entire record in case info from other fields is needed
        /// </summary>
        public void Control_LostFocusGrid()
        {
            // PBI 7494 BK 9/11/13 fixed focus issue in grid custom columns
            if (!string.IsNullOrEmpty(textbox.Text))
                DoAutofill();
        }

        /// <summary>
        /// Setting this resizes the control to fit the given length of text.
        /// </summary>
        public void SizeToFit(int maxSize)
        {
            if (maxSize <= 0) return;   // Gotta be positive

            System.Drawing.Size size = TextRenderer.MeasureText(new String('N', maxSize), Font);
            size.Width += 6;//10;
            size.Height += 6;

            MinimumSize = MaximumSize = Size = size;
        }

        #endregion

        #region Private Methods ==================================================

        /// <summary>
        /// This function updates the mouse cursor to show a magnifying glass if lookups are enabled, and the I-beam otherwise.
        /// </summary>
        private void UpdateMouseCursor(bool lookupEnabled)
        {
            Cursor cursor = CMRESX.ResourceRoutine.ResourceCursor("Magnify.cur");
            if (cursor == null || !lookupEnabled) cursor = Cursors.IBeam;
            textbox.TextBoxElement.TextBoxItem.HostedControl.Cursor = cursor;
        }

        // Populates the description if the LabelDescription and LabelDescField have been set and FetchRecord = true
        private void PopulateDescription(XElement record)
        {
            if (AutoFill.LabelDescription == null || AutoFill.LabelDescField == null) return;
            AutoFill.LabelDescription.Text = Xml.Exists(record, AutoFill.LabelDescField) ? Xml.String(record, AutoFill.LabelDescField) : Text != "" && record == null ? AutoFill.LabelInvalidDescription.ResString() : "";

            // PBI 16677 BK 2/21/14 exit if range companion control
            if (AutoFill.RangeCompanionControl == null) return;

            // PBI 4365 BK 2/14/14 copy same description to range control end control
            if (AutoFill.RangeCompanionControl.AutoFill.LabelDescription != null && AutoFill.RangeCompanionControl.AutoFill.LabelDescField != null)
                // PBI 17532 jhicks 03/10/2014 Only set the Range Companion Label Description when it's null or empty
                if (string.IsNullOrWhiteSpace(AutoFill.RangeCompanionControl.AutoFill.LabelDescription.Text) &&
                    string.IsNullOrWhiteSpace(((cmAutoFill)AutoFill.RangeCompanionControl).Text))
                {
                    AutoFill.RangeCompanionControl.AutoFill.LabelDescription.Text = AutoFill.LabelDescription.Text;
                }
        }

        // PBI 2484 BK 10/2/13 selected text when control is clicked
        private void TextBoxItem_Click(object sender, EventArgs e)
        {
            textbox.SelectionStart = 0;
            textbox.SelectionLength = (textbox.Text ?? "").Length;
        }

        // Textbox got focus
        private void TextBoxItem_GotFocus(object sender, EventArgs e)
        {
            if (AutoFill.Embedded) return;

            textbox.SelectionStart = 0;
            textbox.SelectionLength = (textbox.Text ?? "").Length;  // begbert 03-11-2013 PBI 1713 : Prevent crash when Text = null
        }

        // TextBoxItem lost focus event, remove underline and get record
        private void TextBoxItem_LostFocus(object sender, EventArgs e)
        {
            Text = Text.Trim();

            // PBI 8687 BK 9/25/13 if clipboard has text and it's been pasted into textbox, verify it's a valid number
            if (AutoFill.IsNumeric && System.Windows.Clipboard.ContainsText())
            {
                // determine if paste is a number and meets property criteria of the control's settings (length, allow negative, etc)
                string number = ConvertClipboardText(textbox.Text);
                textbox.Text = number;
                if (number == null)
                    return;
            }

            if (AutoFill.Embedded) return;

            //Debug.WriteLine("TextBoxItem_LostFocus");
            if (AutoFill.AllowAutofill && !AutoFill.IsLookupShowing)
            {
                AutoFill.UnderlineLabelText(AutoFill.LabelCaption, false);
                AutoFill.UnderlineLabelText(AutoFill.LabelColumnHeader, false);
            }

            // begbert 09-27-2016 Bug 36625 : If the text has been manually changed since entering the lookup, do the autofill LostFocus actions.
            if (lastKnownText != Text)
                DoAutofill();
        }

        // PBI 8687 BK 9/25/13 Try to convert input pasted from clipboard, to an acceptable number, returns null if unable to convert
        private string ConvertClipboardText(string input)
        {
            // return false if string is empty
            if (String.IsNullOrEmpty(input)) return null;
            int number = 0;

            try
            {
                // try to convert pasted text to an integer number (removes (), minus sign, currency symbol and commas)
                if (!int.TryParse(input, out number))
                    return null;

                // if not allowing negatives but the text contains a negative sign return false
                input = number.ToString();
                if (input.Length > AutoFill.MaxLength)
                    return null;
            }
            catch (Exception)
            {
                return null;
            }
            return input;
        }

        /// <summary>
        /// TextBoxItem key down event, if F5 is pressed shows lookup
        /// </summary>
        /// <remarks>
        /// begbert 04-18-2019 PBI 49849 : Made this public so that the CMGridView version of the control can pass the keystrokes it captures along.
        /// </remarks>
        public void TextBoxItem_KeyDown(object sender, KeyEventArgs e)
        {
            // PBI 27131 BK 6/23/15 added LookupOnly so the lookup will open whenever a person presses a key
            // special circumstances = the autofill on phase control in the JC cost activity doesn't work correctly because the primary key value is unknown
            if (e.KeyCode == Keys.F5 || (AutoFill.LookupOnly && e.KeyCode != Keys.Delete && e.KeyCode != Keys.Enter && e.KeyCode != Keys.Shift && e.KeyCode != Keys.ShiftKey))
            {
                AutoFill.DoLookup(Text);
                e.SuppressKeyPress = true;
                return;
            }
            // PBI 2496 BK 3/15/2013 if control is used as numeric only allow input of numbers
            if (AutoFill.IsNumeric)
            {
                // PBI 8687 BK 9/25/13 allow ctrl+C and ctrl+V and ctrl+X and ctrl+A for copy and paste
                if (ModifierKeys == Keys.Control && (e.KeyCode == Keys.A || e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
                    return;

                if (ModifierKeys == Keys.Shift)
                {
                    // PBI 10105 BK 9/25/13 changed this code to allow selection of text with shift + arrow keys, home and end keys, etc (disallow shift+numbers, etc)
                    if (Char.IsDigit(e.KeyCode.ToChar()) || e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract || e.KeyCode == Keys.Decimal || e.KeyCode == Keys.OemPeriod)
                    {
                        e.SuppressKeyPress = true;
                        return;
                    }
                }

                // keys allowed:
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return ||          // enter
                    e.KeyCode == Keys.Back ||                                       // backspace
                   (e.KeyCode >= Keys.PageUp && e.KeyCode <= Keys.Down) ||          // pgup, pgdn, left, right, up, down
                   (e.KeyCode >= Keys.Insert && e.KeyCode <= Keys.D9) ||            // insert, delete, help, 0 - 9
                   (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))        // number pad 0 - 9
                    e.SuppressKeyPress = false;
                else
                {
                    e.SuppressKeyPress = true;
                    return;
                }
            }
        }

        /// <summary>
        /// Handles the KeyUp event of the TextBoxItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="KeyEventArgs" /> instance containing the event data.</param>
        private void TextBoxItem_KeyUp(object sender, KeyEventArgs e)
        {
            // do autofill when these keys are pressed: all letters, numbers, punctuation, and space
            if (e.KeyCode == Keys.Space || (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.Z) ||
               (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.Divide) || (e.KeyCode >= Keys.Oem1 && e.KeyCode <= Keys.OemBackslash))

                // PBI 22150 BK 9/15/14 check if using autofill before calling code to get the autofill code
                if (Settings.SystemInformation.si.ApplicationSettings.AutoFill)
                {
                    string returned = AutoFill.DoAutofill(Text);
                    if (returned != null && !String.Equals(returned, Text, StringComparison.OrdinalIgnoreCase))
                    {
                        int curPos = Text.Length;
                        Text = returned;
                        textbox.SelectionStart = curPos;
                        textbox.SelectionLength = returned.Length - curPos;
                    }
                }

            // PBI 4680 BK 5/21/13 notify grid of key up events
            if (NotifyKeyPress != null) NotifyKeyPress(this, e);
        }

        /// <summary>
        /// User is double clicking on the field
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void TextBoxItem_DoubleClick(
            object sender,
            EventArgs e)
        {
            MouseEventArgs mea = e as MouseEventArgs;
            if (mea.Button == MouseButtons.Left)
                AutoFill.DoLookup(Text);
        }

        #endregion

        #region Public Properties ================================================

        /// <summary>
        /// Autofill and lookup property settings
        /// </summary>
        [Category("CMS Control Properties")]
        [Description("Autofill and lookup property settings")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public new AutoFillCore AutoFill
        {
            get { return (AutoFillCore)base.AutoFill; }
            set
            {
                if (AutoFill != null)
                {
                    AutoFill.ctlAutofill = null;
                    AutoFill.OnLookupSelect -= OnLookupSelect;
                    AutoFill.OnLookupActive -= UpdateMouseCursor;
                    AutoFill.MaxLengthEvent -= new EventHandler(OnMaxLength_Handler);
                    AutoFill.DefaultTextEvent -= new EventHandler(OnDefaultTextEvent_Handler);
                    AutoFill.EmbeddedControl -= new EventHandler(OnEmbeddedControl_Handler);
                }

                base.AutoFill = (AutoFillCore)value;

                if (AutoFill != null)
                {
                    AutoFill.ctlAutofill = this;
                    AutoFill.OnLookupSelect += OnLookupSelect;
                    AutoFill.OnLookupActive += UpdateMouseCursor;
                    AutoFill.MaxLengthEvent += new EventHandler(OnMaxLength_Handler);
                    AutoFill.DefaultTextEvent += new EventHandler(OnDefaultTextEvent_Handler);
                    AutoFill.EmbeddedControl += new EventHandler(OnEmbeddedControl_Handler);

                    textbox.MaxLength = AutoFill.MaxLength;
                }
            }
        }

        /// <summary>
        /// Allows access to textbox on the control
        /// </summary>
        [Browsable(false)]
        public RadTextBox TextBox
        {
            get { return textbox; }
        }

        /// <summary>
        /// Gets or sets the displayed text
        /// </summary>
        /// <returns>The text associated with this control.</returns>
        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [Description("Gets or sets the displayed text.")]
        [DefaultValue("")]
        public override string Text
        {
            get { return textbox.Text; }
            set { textbox.Text = value; }
        }

        /// <summary>
        /// Width of the section between the Start and the End control
        /// </summary>
        [Category("CMS Range Control")]
        [DefaultValue(CharacterCasing.Upper)]
        [Description("Whether the control converts characters to uppercase")]
        public System.Windows.Forms.CharacterCasing CharacterCasing
        {
            get { return textbox.CharacterCasing; }
            set { textbox.CharacterCasing = value; }
        }

        /// <summary>
        /// Exposes the TextChanged event.
        /// </summary>
        public new event EventHandler TextChanged
        {
            add { textbox.TextChanged += value; }
            remove { textbox.TextChanged -= value; }
        }

        /// <summary>
        /// Exposes the LostFocus event
        /// </summary>
        public new event EventHandler LostFocus
        {
            add { textbox.LostFocus += value; }
            remove { textbox.LostFocus -= value; }
        }

        /// <summary>
        /// Gets or sets the text that is displayed when the ComboBox
        /// contains a null reference.
        /// </summary>
        /// <value>
        /// The text to show when the value is Null.
        /// </value>
        [Category("Behavior")]
        [Localizable(true)]
        [RadDefaultValue("NullText", typeof(RadTextBoxItem))]
        public string NullText
        {
            get { return textbox.NullText; }
            set { textbox.NullText = value; }
        }

        /// <summary>
        /// Internal event that's triggered with KeyUp event to notify the grid or other control that's needs the info
        /// </summary>
        [Browsable(false)]
        public event EventHandler<KeyEventArgs> NotifyKeyPress;

        #endregion

        #region Private Properties ===============================================

        XElement lookupRecord;
        string lastKnownText;   // begbert 09-27-2016 Bug 36625 : Used to determine whether we need to do autofill LostFocus actions due to the text being changed.
        string lastSentKeysText;

        #endregion
    }
}

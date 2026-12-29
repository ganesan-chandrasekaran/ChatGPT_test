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
namespace CMCommon.Lookup
{
    partial class LookupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpPrimary = new System.Windows.Forms.TableLayoutPanel();
            this.tlpButtonSection = new System.Windows.Forms.TableLayoutPanel();
            this.btnHelp = new Telerik.WinControls.UI.RadButton();
            this.btnCancel = new Telerik.WinControls.UI.RadButton();
            this.btnView = new Telerik.WinControls.UI.RadButton();
            this.btnExport = new Telerik.WinControls.UI.RadButton();
            this.btnSelect = new Telerik.WinControls.UI.RadButton();
            this.btnAdd = new Telerik.WinControls.UI.RadButton();
            this.tlpMainSection = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescription = new Telerik.WinControls.UI.RadLabel();
            this.cmGridLookup = new CMCommon.Lookup.cmGridLookup();
            this.tlpPrimary.SuspendLayout();
            this.tlpButtonSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnHelp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnExport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).BeginInit();
            this.tlpMainSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            //
            // tlpPrimary
            //
            this.tlpPrimary.ColumnCount = 1;
            this.tlpPrimary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrimary.Controls.Add(this.tlpButtonSection, 0, 1);
            this.tlpPrimary.Controls.Add(this.tlpMainSection, 0, 0);
            this.tlpPrimary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrimary.Location = new System.Drawing.Point(0, 0);
            this.tlpPrimary.Name = "tlpPrimary";
            this.tlpPrimary.RowCount = 2;
            this.tlpPrimary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrimary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpPrimary.Size = new System.Drawing.Size(757, 364);
            this.tlpPrimary.TabIndex = 7;
            //
            // tlpButtonSection
            //
            this.tlpButtonSection.ColumnCount = 8;
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtonSection.Controls.Add(this.btnHelp, 7, 1);
            this.tlpButtonSection.Controls.Add(this.btnCancel, 6, 1);
            this.tlpButtonSection.Controls.Add(this.btnView, 5, 1);
            this.tlpButtonSection.Controls.Add(this.btnExport, 0, 1);
            this.tlpButtonSection.Controls.Add(this.btnSelect, 3, 1);
            this.tlpButtonSection.Controls.Add(this.btnAdd, 4, 1);
            this.tlpButtonSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpButtonSection.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlpButtonSection.Location = new System.Drawing.Point(3, 319);
            this.tlpButtonSection.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.tlpButtonSection.Name = "tlpButtonSection";
            this.tlpButtonSection.RowCount = 2;
            this.tlpButtonSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpButtonSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpButtonSection.Size = new System.Drawing.Size(751, 42);
            this.tlpButtonSection.TabIndex = 1;
            //
            // btnHelp
            //
            this.btnHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHelp.EnableKeyMap = true;
            this.btnHelp.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelp.Location = new System.Drawing.Point(666, 15);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(82, 24);
            this.btnHelp.TabIndex = 6;
            this.btnHelp.Tag = "IDS_HELP";
            this.btnHelp.Text = "IDS_HELP";
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.EnableKeyMap = true;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(578, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 24);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Tag = "IDS_CANCEL";
            this.btnCancel.Text = "IDS_CANCEL";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnView
            //
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.EnableKeyMap = true;
            this.btnView.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.Location = new System.Drawing.Point(490, 15);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(82, 24);
            this.btnView.TabIndex = 4;
            this.btnView.Tag = "IDS_VIEW";
            this.btnView.Text = "IDS_VIEW";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.EnableKeyMap = true;
            this.btnExport.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.Location = new System.Drawing.Point(3, 15);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(94, 24);
            this.btnExport.TabIndex = 1;
            this.btnExport.TabStop = true;
            this.btnExport.Tag = "IDS_EXPORT_RECORDS";
            this.btnExport.Text = "IDS_EXPORT_RECORDS";
            this.btnExport.Visible = false;
            //
            // btnSelect
            //
            this.btnSelect.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSelect.EnableKeyMap = true;
            this.btnSelect.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.Location = new System.Drawing.Point(314, 15);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(82, 24);
            this.btnSelect.TabIndex = 2;
            this.btnSelect.Tag = "IDS_SELECT";
            this.btnSelect.Text = "IDS_SELECT";
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.EnableKeyMap = true;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(402, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(82, 24);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Tag = "IDS_ADD";
            this.btnAdd.Text = "IDS_ADD";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // tlpMainSection
            //
            this.tlpMainSection.ColumnCount = 1;
            this.tlpMainSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMainSection.Controls.Add(this.lblDescription, 0, 0);
            this.tlpMainSection.Controls.Add(this.cmGridLookup, 0, 1);
            this.tlpMainSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMainSection.Location = new System.Drawing.Point(3, 3);
            this.tlpMainSection.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.tlpMainSection.Name = "tlpMainSection";
            this.tlpMainSection.RowCount = 2;
            this.tlpMainSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpMainSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainSection.Size = new System.Drawing.Size(751, 316);
            this.tlpMainSection.TabIndex = 0;
            //
            // lblDescription
            //
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescription.Location = new System.Drawing.Point(3, 3);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(745, 18);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "IDS_DESCRIPTION";
            //
            // cmGridLookup
            //
            this.cmGridLookup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmGridLookup.FormInfo = null;
            this.cmGridLookup.KeyField = null;
            this.cmGridLookup.Location = new System.Drawing.Point(3, 27);
            this.cmGridLookup.LookupFilterID = null;
            this.cmGridLookup.LookupID = null;
            this.cmGridLookup.LookupKeyInfo = null;
            this.cmGridLookup.Name = "cmGridLookup";
            this.cmGridLookup.SelectedValue = "";
            this.cmGridLookup.Size = new System.Drawing.Size(745, 286);
            this.cmGridLookup.TabIndex = 1;
            //
            // LookupForm
            //
            this.AcceptButton = this.btnSelect;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoTabOnEnter = false;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(757, 364);
            this.Controls.Add(this.tlpPrimary);
            this.HelpID = "PR_Lookup_window";
            this.KeyPreview = false;
            this.Name = "LookupForm";
            //
            //
            //
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "LookupForm";
            this.ThemeName = "ControlDefault";
            this.Load += new System.EventHandler(this.LookupForm_Load);
            this.tlpPrimary.ResumeLayout(false);
            this.tlpButtonSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnHelp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnExport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).EndInit();
            this.tlpMainSection.ResumeLayout(false);
            this.tlpMainSection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrimary;
        private System.Windows.Forms.TableLayoutPanel tlpButtonSection;
        private Telerik.WinControls.UI.RadButton btnHelp;
        private Telerik.WinControls.UI.RadButton btnCancel;
        private Telerik.WinControls.UI.RadButton btnView;
        private Telerik.WinControls.UI.RadButton btnExport;
        private Telerik.WinControls.UI.RadButton btnSelect;
        private Telerik.WinControls.UI.RadButton btnAdd;
        private System.Windows.Forms.TableLayoutPanel tlpMainSection;
        private Telerik.WinControls.UI.RadLabel lblDescription;
        private cmGridLookup cmGridLookup;
    }
}

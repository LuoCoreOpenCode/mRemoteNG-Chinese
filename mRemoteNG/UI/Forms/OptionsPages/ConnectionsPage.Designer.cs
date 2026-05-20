using mRemoteNG.UI.Controls;
using mRemoteNG.Resources.Language;

namespace mRemoteNG.UI.Forms.OptionsPages
{

    public sealed partial class ConnectionsPage : OptionsPage
    {

        //UserControl overrides dispose to clean up the component list.
        [System.Diagnostics.DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        //Required by the Windows Form Designer
        private System.ComponentModel.Container components = null;

        //NOTE: The following procedure is required by the Windows Form Designer
        //It can be modified using the Windows Form Designer.
        //Do not modify it using the code editor.
        [System.Diagnostics.DebuggerStepThrough()]
        private void InitializeComponent()
        {
            numRDPConTimeout = new MrngNumericUpDown();
            lblRDPConTimeout = new MrngLabel();
            lblRdpReconnectionCount = new MrngLabel();
            numRdpReconnectionCount = new MrngNumericUpDown();
            chkSingleClickOnConnectionOpensIt = new MrngCheckBox();
            chkHostnameLikeDisplayName = new MrngCheckBox();
            chkSingleClickOnOpenedConnectionSwitchesToIt = new MrngCheckBox();
            lblAutoSave1 = new MrngLabel();
            numAutoSave = new MrngNumericUpDown();
            pnlConfirmCloseConnection = new System.Windows.Forms.Panel();
            lblClosingConnections = new MrngLabel();
            radCloseWarnAll = new MrngRadioButton();
            radCloseWarnMultiple = new MrngRadioButton();
            radCloseWarnExit = new MrngRadioButton();
            radCloseWarnNever = new MrngRadioButton();
            chkSaveConnectionsAfterEveryEdit = new MrngCheckBox();
            chkUseFilterSearch = new MrngCheckBox();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            chkPlaceSearchBarAboveConnectionTree = new MrngCheckBox();
            chkConnectionTreeTrackActiveConnection = new MrngCheckBox();
            chkDoNotTrimUsername = new MrngCheckBox();
            chkSlowClickRename = new MrngCheckBox();
            pnlOptions = new System.Windows.Forms.Panel();
            lblRegistrySettingsUsedInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)numRDPConTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRdpReconnectionCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAutoSave).BeginInit();
            pnlConfirmCloseConnection.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            pnlOptions.SuspendLayout();
            SuspendLayout();
            // 
            // numRDPConTimeout
            // 
            numRDPConTimeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numRDPConTimeout.Location = new System.Drawing.Point(277, 29);
            numRDPConTimeout.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            numRDPConTimeout.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            numRDPConTimeout.Name = "numRDPConTimeout";
            numRDPConTimeout.Size = new System.Drawing.Size(53, 22);
            numRDPConTimeout.TabIndex = 1;
            numRDPConTimeout.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblRDPConTimeout
            // 
            lblRDPConTimeout.Dock = System.Windows.Forms.DockStyle.Top;
            lblRDPConTimeout.Location = new System.Drawing.Point(3, 26);
            lblRDPConTimeout.Name = "lblRDPConTimeout";
            lblRDPConTimeout.Size = new System.Drawing.Size(268, 26);
            lblRDPConTimeout.TabIndex = 0;
            lblRDPConTimeout.Text = "RDP 连接超时";
            lblRDPConTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRdpReconnectionCount
            // 
            lblRdpReconnectionCount.Dock = System.Windows.Forms.DockStyle.Top;
            lblRdpReconnectionCount.Location = new System.Drawing.Point(3, 0);
            lblRdpReconnectionCount.Name = "lblRdpReconnectionCount";
            lblRdpReconnectionCount.Size = new System.Drawing.Size(268, 26);
            lblRdpReconnectionCount.TabIndex = 0;
            lblRdpReconnectionCount.Text = "RDP 重新连接次数";
            lblRdpReconnectionCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numRdpReconnectionCount
            // 
            numRdpReconnectionCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numRdpReconnectionCount.Location = new System.Drawing.Point(277, 3);
            numRdpReconnectionCount.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numRdpReconnectionCount.Name = "numRdpReconnectionCount";
            numRdpReconnectionCount.Size = new System.Drawing.Size(53, 22);
            numRdpReconnectionCount.TabIndex = 1;
            numRdpReconnectionCount.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // chkSingleClickOnConnectionOpensIt
            // 
            chkSingleClickOnConnectionOpensIt._mice = MrngCheckBox.MouseState.OUT;
            chkSingleClickOnConnectionOpensIt.AutoSize = true;
            chkSingleClickOnConnectionOpensIt.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkSingleClickOnConnectionOpensIt.Location = new System.Drawing.Point(6, 3);
            chkSingleClickOnConnectionOpensIt.Name = "chkSingleClickOnConnectionOpensIt";
            chkSingleClickOnConnectionOpensIt.Size = new System.Drawing.Size(206, 17);
            chkSingleClickOnConnectionOpensIt.TabIndex = 0;
            chkSingleClickOnConnectionOpensIt.Text = "单击连接即可打开";
            chkSingleClickOnConnectionOpensIt.UseVisualStyleBackColor = true;
            // 
            // chkHostnameLikeDisplayName
            // 
            chkHostnameLikeDisplayName._mice = MrngCheckBox.MouseState.OUT;
            chkHostnameLikeDisplayName.AutoSize = true;
            chkHostnameLikeDisplayName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkHostnameLikeDisplayName.Location = new System.Drawing.Point(6, 72);
            chkHostnameLikeDisplayName.Name = "chkHostnameLikeDisplayName";
            chkHostnameLikeDisplayName.Size = new System.Drawing.Size(355, 17);
            chkHostnameLikeDisplayName.TabIndex = 2;
            chkHostnameLikeDisplayName.Text = "创建新连接时将主机名设置为显示名称";
            chkHostnameLikeDisplayName.UseVisualStyleBackColor = true;
            // 
            // chkSingleClickOnOpenedConnectionSwitchesToIt
            // 
            chkSingleClickOnOpenedConnectionSwitchesToIt._mice = MrngCheckBox.MouseState.OUT;
            chkSingleClickOnOpenedConnectionSwitchesToIt.AutoSize = true;
            chkSingleClickOnOpenedConnectionSwitchesToIt.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkSingleClickOnOpenedConnectionSwitchesToIt.Location = new System.Drawing.Point(6, 26);
            chkSingleClickOnOpenedConnectionSwitchesToIt.Name = "chkSingleClickOnOpenedConnectionSwitchesToIt";
            chkSingleClickOnOpenedConnectionSwitchesToIt.Size = new System.Drawing.Size(492, 17);
            chkSingleClickOnOpenedConnectionSwitchesToIt.TabIndex = 1;
            chkSingleClickOnOpenedConnectionSwitchesToIt.Text = Language.SingleClickOnOpenConnectionSwitchesToIt;
            chkSingleClickOnOpenedConnectionSwitchesToIt.UseVisualStyleBackColor = true;
            // 
            // lblAutoSave1
            // 
            lblAutoSave1.Dock = System.Windows.Forms.DockStyle.Top;
            lblAutoSave1.Location = new System.Drawing.Point(3, 52);
            lblAutoSave1.Name = "lblAutoSave1";
            lblAutoSave1.Size = new System.Drawing.Size(268, 26);
            lblAutoSave1.TabIndex = 0;
            lblAutoSave1.Text = "自动保存间隔（分钟，0 表示禁用）";
            lblAutoSave1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numAutoSave
            // 
            numAutoSave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numAutoSave.Location = new System.Drawing.Point(277, 55);
            numAutoSave.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numAutoSave.Name = "numAutoSave";
            numAutoSave.Size = new System.Drawing.Size(53, 22);
            numAutoSave.TabIndex = 1;
            // 
            // pnlConfirmCloseConnection
            // 
            pnlConfirmCloseConnection.Controls.Add(lblClosingConnections);
            pnlConfirmCloseConnection.Controls.Add(radCloseWarnAll);
            pnlConfirmCloseConnection.Controls.Add(radCloseWarnMultiple);
            pnlConfirmCloseConnection.Controls.Add(radCloseWarnExit);
            pnlConfirmCloseConnection.Controls.Add(radCloseWarnNever);
            pnlConfirmCloseConnection.Dock = System.Windows.Forms.DockStyle.Top;
            pnlConfirmCloseConnection.Location = new System.Drawing.Point(0, 315);
            pnlConfirmCloseConnection.Name = "pnlConfirmCloseConnection";
            pnlConfirmCloseConnection.Size = new System.Drawing.Size(610, 133);
            pnlConfirmCloseConnection.TabIndex = 6;
            // 
            // lblClosingConnections
            // 
            lblClosingConnections.AutoSize = true;
            lblClosingConnections.Location = new System.Drawing.Point(3, 12);
            lblClosingConnections.Name = "lblClosingConnections";
            lblClosingConnections.Size = new System.Drawing.Size(147, 13);
            lblClosingConnections.TabIndex = 0;
            lblClosingConnections.Text = "关闭连接时：";
            // 
            // radCloseWarnAll
            // 
            radCloseWarnAll.AutoSize = true;
            radCloseWarnAll.BackColor = System.Drawing.Color.Transparent;
            radCloseWarnAll.Location = new System.Drawing.Point(16, 34);
            radCloseWarnAll.Name = "radCloseWarnAll";
            radCloseWarnAll.Size = new System.Drawing.Size(209, 17);
            radCloseWarnAll.TabIndex = 1;
            radCloseWarnAll.TabStop = true;
            radCloseWarnAll.Text = "关闭连接时警告我";
            radCloseWarnAll.UseVisualStyleBackColor = false;
            // 
            // radCloseWarnMultiple
            // 
            radCloseWarnMultiple.AutoSize = true;
            radCloseWarnMultiple.BackColor = System.Drawing.Color.Transparent;
            radCloseWarnMultiple.Location = new System.Drawing.Point(16, 57);
            radCloseWarnMultiple.Name = "radCloseWarnMultiple";
            radCloseWarnMultiple.Size = new System.Drawing.Size(279, 17);
            radCloseWarnMultiple.TabIndex = 2;
            radCloseWarnMultiple.TabStop = true;
            radCloseWarnMultiple.Text = "仅关闭多个连接时警告我";
            radCloseWarnMultiple.UseVisualStyleBackColor = false;
            // 
            // radCloseWarnExit
            // 
            radCloseWarnExit.AutoSize = true;
            radCloseWarnExit.BackColor = System.Drawing.Color.Transparent;
            radCloseWarnExit.Location = new System.Drawing.Point(16, 80);
            radCloseWarnExit.Name = "radCloseWarnExit";
            radCloseWarnExit.Size = new System.Drawing.Size(233, 17);
            radCloseWarnExit.TabIndex = 3;
            radCloseWarnExit.TabStop = true;
            radCloseWarnExit.Text = "仅退出 mRemoteNG 时警告我";
            radCloseWarnExit.UseVisualStyleBackColor = false;
            // 
            // radCloseWarnNever
            // 
            radCloseWarnNever.AutoSize = true;
            radCloseWarnNever.BackColor = System.Drawing.Color.Transparent;
            radCloseWarnNever.Location = new System.Drawing.Point(16, 103);
            radCloseWarnNever.Name = "radCloseWarnNever";
            radCloseWarnNever.Size = new System.Drawing.Size(246, 17);
            radCloseWarnNever.TabIndex = 4;
            radCloseWarnNever.TabStop = true;
            radCloseWarnNever.Text = "关闭连接时不警告我";
            radCloseWarnNever.UseVisualStyleBackColor = false;
            // 
            // chkSaveConnectionsAfterEveryEdit
            // 
            chkSaveConnectionsAfterEveryEdit._mice = MrngCheckBox.MouseState.OUT;
            chkSaveConnectionsAfterEveryEdit.AutoSize = true;
            chkSaveConnectionsAfterEveryEdit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkSaveConnectionsAfterEveryEdit.Location = new System.Drawing.Point(6, 95);
            chkSaveConnectionsAfterEveryEdit.Name = "chkSaveConnectionsAfterEveryEdit";
            chkSaveConnectionsAfterEveryEdit.Size = new System.Drawing.Size(194, 17);
            chkSaveConnectionsAfterEveryEdit.TabIndex = 7;
            chkSaveConnectionsAfterEveryEdit.Text = "每次编辑后保存连接";
            chkSaveConnectionsAfterEveryEdit.UseVisualStyleBackColor = true;
            // 
            // chkUseFilterSearch
            // 
            chkUseFilterSearch._mice = MrngCheckBox.MouseState.OUT;
            chkUseFilterSearch.AutoSize = true;
            chkUseFilterSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkUseFilterSearch.Location = new System.Drawing.Point(6, 118);
            chkUseFilterSearch.Name = "chkUseFilterSearch";
            chkUseFilterSearch.Size = new System.Drawing.Size(230, 17);
            chkUseFilterSearch.TabIndex = 8;
            chkUseFilterSearch.Text = "在连接树中筛选搜索匹配";
            chkUseFilterSearch.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(numRdpReconnectionCount, 1, 0);
            tableLayoutPanel2.Controls.Add(numAutoSave, 1, 2);
            tableLayoutPanel2.Controls.Add(lblRdpReconnectionCount, 0, 0);
            tableLayoutPanel2.Controls.Add(lblAutoSave1, 0, 2);
            tableLayoutPanel2.Controls.Add(lblRDPConTimeout, 0, 1);
            tableLayoutPanel2.Controls.Add(numRDPConTimeout, 1, 1);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            tableLayoutPanel2.Location = new System.Drawing.Point(0, 236);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            tableLayoutPanel2.Size = new System.Drawing.Size(610, 79);
            tableLayoutPanel2.TabIndex = 9;
            // 
            // chkPlaceSearchBarAboveConnectionTree
            // 
            chkPlaceSearchBarAboveConnectionTree._mice = MrngCheckBox.MouseState.OUT;
            chkPlaceSearchBarAboveConnectionTree.AutoSize = true;
            chkPlaceSearchBarAboveConnectionTree.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkPlaceSearchBarAboveConnectionTree.Location = new System.Drawing.Point(6, 141);
            chkPlaceSearchBarAboveConnectionTree.Name = "chkPlaceSearchBarAboveConnectionTree";
            chkPlaceSearchBarAboveConnectionTree.Size = new System.Drawing.Size(226, 17);
            chkPlaceSearchBarAboveConnectionTree.TabIndex = 8;
            chkPlaceSearchBarAboveConnectionTree.Text = "将搜索栏放在连接树上方";
            chkPlaceSearchBarAboveConnectionTree.UseVisualStyleBackColor = true;
            // 
            // chkConnectionTreeTrackActiveConnection
            // 
            chkConnectionTreeTrackActiveConnection._mice = MrngCheckBox.MouseState.OUT;
            chkConnectionTreeTrackActiveConnection.AutoSize = true;
            chkConnectionTreeTrackActiveConnection.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkConnectionTreeTrackActiveConnection.Location = new System.Drawing.Point(6, 49);
            chkConnectionTreeTrackActiveConnection.Name = "chkConnectionTreeTrackActiveConnection";
            chkConnectionTreeTrackActiveConnection.Size = new System.Drawing.Size(262, 17);
            chkConnectionTreeTrackActiveConnection.TabIndex = 10;
            chkConnectionTreeTrackActiveConnection.Text = "在连接树中跟踪活动连接";
            chkConnectionTreeTrackActiveConnection.UseVisualStyleBackColor = true;
            // 
            // chkDoNotTrimUsername
            // 
            chkDoNotTrimUsername._mice = MrngCheckBox.MouseState.OUT;
            chkDoNotTrimUsername.AutoSize = true;
            chkDoNotTrimUsername.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkDoNotTrimUsername.Location = new System.Drawing.Point(6, 165);
            chkDoNotTrimUsername.Name = "chkDoNotTrimUsername";
            chkDoNotTrimUsername.Size = new System.Drawing.Size(143, 17);
            chkDoNotTrimUsername.TabIndex = 11;
            chkDoNotTrimUsername.Text = "不要修剪用户名";
            chkDoNotTrimUsername.UseVisualStyleBackColor = true;
            // 
            // chkSlowClickRename
            // 
            chkSlowClickRename._mice = MrngCheckBox.MouseState.OUT;
            chkSlowClickRename.AutoSize = true;
            chkSlowClickRename.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            chkSlowClickRename.Location = new System.Drawing.Point(6, 188);
            chkSlowClickRename.Name = "chkSlowClickRename";
            chkSlowClickRename.Size = new System.Drawing.Size(290, 17);
            chkSlowClickRename.TabIndex = 12;
            chkSlowClickRename.Text = "使用慢速双击重命名项目（资源管理器风格）";
            chkSlowClickRename.UseVisualStyleBackColor = true;
            // 
            // pnlOptions
            // 
            pnlOptions.Controls.Add(chkSingleClickOnConnectionOpensIt);
            pnlOptions.Controls.Add(chkDoNotTrimUsername);
            pnlOptions.Controls.Add(chkSlowClickRename);
            pnlOptions.Controls.Add(chkSingleClickOnOpenedConnectionSwitchesToIt);
            pnlOptions.Controls.Add(chkConnectionTreeTrackActiveConnection);
            pnlOptions.Controls.Add(chkHostnameLikeDisplayName);
            pnlOptions.Controls.Add(chkSaveConnectionsAfterEveryEdit);
            pnlOptions.Controls.Add(chkPlaceSearchBarAboveConnectionTree);
            pnlOptions.Controls.Add(chkUseFilterSearch);
            pnlOptions.Dock = System.Windows.Forms.DockStyle.Top;
            pnlOptions.Location = new System.Drawing.Point(0, 30);
            pnlOptions.Name = "pnlOptions";
            pnlOptions.Size = new System.Drawing.Size(610, 206);
            pnlOptions.TabIndex = 12;
            // 
            // lblRegistrySettingsUsedInfo
            // 
            lblRegistrySettingsUsedInfo.BackColor = System.Drawing.SystemColors.ControlLight;
            lblRegistrySettingsUsedInfo.Dock = System.Windows.Forms.DockStyle.Top;
            lblRegistrySettingsUsedInfo.ForeColor = System.Drawing.SystemColors.ControlText;
            lblRegistrySettingsUsedInfo.Location = new System.Drawing.Point(0, 0);
            lblRegistrySettingsUsedInfo.Name = "lblRegistrySettingsUsedInfo";
            lblRegistrySettingsUsedInfo.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            lblRegistrySettingsUsedInfo.Size = new System.Drawing.Size(610, 30);
            lblRegistrySettingsUsedInfo.TabIndex = 13;
            lblRegistrySettingsUsedInfo.Text = "某些设置由管理员配置。请联系管理员获取更多信息。";
            lblRegistrySettingsUsedInfo.Visible = false;
            // 
            // ConnectionsPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(pnlConfirmCloseConnection);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(pnlOptions);
            Controls.Add(lblRegistrySettingsUsedInfo);
            Name = "ConnectionsPage";
            Size = new System.Drawing.Size(610, 513);
            ((System.ComponentModel.ISupportInitialize)numRDPConTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRdpReconnectionCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAutoSave).EndInit();
            pnlConfirmCloseConnection.ResumeLayout(false);
            pnlConfirmCloseConnection.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            pnlOptions.ResumeLayout(false);
            pnlOptions.PerformLayout();
            ResumeLayout(false);
        }

        internal Controls.MrngLabel lblRdpReconnectionCount;
        internal MrngCheckBox chkSingleClickOnConnectionOpensIt;
        internal MrngCheckBox chkHostnameLikeDisplayName;
        internal MrngCheckBox chkSingleClickOnOpenedConnectionSwitchesToIt;
        internal Controls.MrngLabel lblAutoSave1;
        internal Controls.MrngNumericUpDown numAutoSave;
        internal System.Windows.Forms.Panel pnlConfirmCloseConnection;
        internal Controls.MrngLabel lblClosingConnections;
        internal Controls.MrngRadioButton radCloseWarnAll;
        internal Controls.MrngRadioButton radCloseWarnMultiple;
        internal Controls.MrngRadioButton radCloseWarnExit;
        internal Controls.MrngRadioButton radCloseWarnNever;
        internal Controls.MrngNumericUpDown numRDPConTimeout;
        internal Controls.MrngLabel lblRDPConTimeout;
        internal Controls.MrngNumericUpDown numRdpReconnectionCount;
        internal MrngCheckBox chkSaveConnectionsAfterEveryEdit;
        private MrngCheckBox chkUseFilterSearch;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private MrngCheckBox chkPlaceSearchBarAboveConnectionTree;
        private MrngCheckBox chkConnectionTreeTrackActiveConnection;
        private MrngCheckBox chkDoNotTrimUsername;
        private MrngCheckBox chkSlowClickRename;
        internal System.Windows.Forms.Panel pnlOptions;
        internal System.Windows.Forms.Label lblRegistrySettingsUsedInfo;
    }
}

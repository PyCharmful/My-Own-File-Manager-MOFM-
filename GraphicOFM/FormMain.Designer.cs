namespace GraphicOFM
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonMoveDirect = new System.Windows.Forms.Button();
            listViewDirectory = new System.Windows.Forms.ListView();
            listViewFile = new System.Windows.Forms.ListView();
            textBoxInsertDirectory = new System.Windows.Forms.TextBox();
            labelCurrentDirectory = new System.Windows.Forms.Label();
            menuStripMain = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            labelFiles = new System.Windows.Forms.Label();
            labelFolders = new System.Windows.Forms.Label();
            buttonMovePrev = new System.Windows.Forms.Button();
            buttonMoveNext = new System.Windows.Forms.Button();
            comboBoxDiskSelect = new System.Windows.Forms.ComboBox();
            labelDiskSpace = new System.Windows.Forms.Label();
            labelDiskFileSystem = new System.Windows.Forms.Label();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // buttonMoveDirect
            // 
            buttonMoveDirect.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            buttonMoveDirect.Location = new System.Drawing.Point(264, 57);
            buttonMoveDirect.Name = "buttonMoveDirect";
            buttonMoveDirect.Size = new System.Drawing.Size(57, 34);
            buttonMoveDirect.TabIndex = 9;
            buttonMoveDirect.Text = "Move";
            buttonMoveDirect.UseVisualStyleBackColor = true;
            buttonMoveDirect.Click += buttonMoveDirect_Click;
            // 
            // listViewDirectory
            // 
            listViewDirectory.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            listViewDirectory.Location = new System.Drawing.Point(12, 129);
            listViewDirectory.MultiSelect = false;
            listViewDirectory.Name = "listViewDirectory";
            listViewDirectory.Size = new System.Drawing.Size(357, 521);
            listViewDirectory.TabIndex = 0;
            listViewDirectory.UseCompatibleStateImageBehavior = false;
            listViewDirectory.View = System.Windows.Forms.View.List;
            listViewDirectory.ItemActivate += listViewDirectory_ItemActivate;
            listViewDirectory.SelectedIndexChanged += listViewDirectory_SelectedIndexChanged;
            listViewDirectory.DoubleClick += listViewDirectory_DoubleClick;
            listViewDirectory.MouseDown += listViewDirectory_MouseDown;
            // 
            // listViewFile
            // 
            listViewFile.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            listViewFile.Location = new System.Drawing.Point(375, 129);
            listViewFile.Name = "listViewFile";
            listViewFile.Size = new System.Drawing.Size(357, 521);
            listViewFile.TabIndex = 1;
            listViewFile.UseCompatibleStateImageBehavior = false;
            listViewFile.View = System.Windows.Forms.View.List;
            listViewFile.ItemActivate += listViewFile_ItemActivate;
            listViewFile.DoubleClick += listViewFile_DoubleClick;
            // 
            // textBoxInsertDirectory
            // 
            textBoxInsertDirectory.Font = new System.Drawing.Font("Segoe UI Historic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            textBoxInsertDirectory.Location = new System.Drawing.Point(12, 57);
            textBoxInsertDirectory.Name = "textBoxInsertDirectory";
            textBoxInsertDirectory.Size = new System.Drawing.Size(249, 33);
            textBoxInsertDirectory.TabIndex = 2;
            textBoxInsertDirectory.Text = "C:\\";
            textBoxInsertDirectory.EnabledChanged += textBoxInsertDirectory_EnabledChanged;
            textBoxInsertDirectory.TextChanged += textBoxInsertDirectory_TextChanged;
            textBoxInsertDirectory.KeyDown += textBoxInsertDirectory_KeyDown;
            // 
            // labelCurrentDirectory
            // 
            labelCurrentDirectory.AutoSize = true;
            labelCurrentDirectory.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labelCurrentDirectory.Location = new System.Drawing.Point(12, 27);
            labelCurrentDirectory.Name = "labelCurrentDirectory";
            labelCurrentDirectory.Size = new System.Drawing.Size(193, 30);
            labelCurrentDirectory.TabIndex = 3;
            labelCurrentDirectory.Text = "Current directory";
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem, aboutToolStripMenuItem });
            menuStripMain.Location = new System.Drawing.Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new System.Drawing.Size(745, 24);
            menuStripMain.TabIndex = 4;
            menuStripMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Enabled = false;
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Enabled = false;
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // labelFiles
            // 
            labelFiles.AutoSize = true;
            labelFiles.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labelFiles.Location = new System.Drawing.Point(375, 93);
            labelFiles.Name = "labelFiles";
            labelFiles.Size = new System.Drawing.Size(69, 33);
            labelFiles.TabIndex = 5;
            labelFiles.Text = "Files";
            // 
            // labelFolders
            // 
            labelFolders.AutoSize = true;
            labelFolders.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labelFolders.Location = new System.Drawing.Point(12, 93);
            labelFolders.Name = "labelFolders";
            labelFolders.Size = new System.Drawing.Size(100, 33);
            labelFolders.TabIndex = 6;
            labelFolders.Text = "Folders";
            // 
            // buttonMovePrev
            // 
            buttonMovePrev.Image = global::GraphicOFM.Properties.Resources.ButtonMovePrev;
            buttonMovePrev.Location = new System.Drawing.Point(324, 58);
            buttonMovePrev.Name = "buttonMovePrev";
            buttonMovePrev.Size = new System.Drawing.Size(33, 33);
            buttonMovePrev.TabIndex = 7;
            buttonMovePrev.UseVisualStyleBackColor = true;
            buttonMovePrev.Click += buttonMovePrev_Click;
            // 
            // buttonMoveNext
            // 
            buttonMoveNext.Enabled = false;
            buttonMoveNext.Image = ((System.Drawing.Image)resources.GetObject("buttonMoveNext.Image"));
            buttonMoveNext.Location = new System.Drawing.Point(360, 58);
            buttonMoveNext.Name = "buttonMoveNext";
            buttonMoveNext.Size = new System.Drawing.Size(34, 33);
            buttonMoveNext.TabIndex = 8;
            buttonMoveNext.UseVisualStyleBackColor = true;
            buttonMoveNext.Click += buttonMoveNext_Click;
            // 
            // comboBoxDiskSelect
            // 
            comboBoxDiskSelect.FormattingEnabled = true;
            comboBoxDiskSelect.Location = new System.Drawing.Point(614, 27);
            comboBoxDiskSelect.Name = "comboBoxDiskSelect";
            comboBoxDiskSelect.Size = new System.Drawing.Size(118, 23);
            comboBoxDiskSelect.TabIndex = 10;
            comboBoxDiskSelect.DropDown += FormMain_Activated;
            comboBoxDiskSelect.SelectedIndexChanged += comboBoxDiskSelect_SelectedIndexChanged;
            comboBoxDiskSelect.SelectedValueChanged += comboBoxDiskSelect_SelectedValueChanged;
            // 
            // labelDiskSpace
            // 
            labelDiskSpace.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labelDiskSpace.Location = new System.Drawing.Point(554, 53);
            labelDiskSpace.Name = "labelDiskSpace";
            labelDiskSpace.Size = new System.Drawing.Size(191, 23);
            labelDiskSpace.TabIndex = 11;
            labelDiskSpace.Text = "DiskSpace";
            // 
            // labelDiskFileSystem
            // 
            labelDiskFileSystem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labelDiskFileSystem.Location = new System.Drawing.Point(554, 76);
            labelDiskFileSystem.Name = "labelDiskFileSystem";
            labelDiskFileSystem.Size = new System.Drawing.Size(191, 23);
            labelDiskFileSystem.TabIndex = 12;
            labelDiskFileSystem.Text = "DiskFileSystem";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(745, 664);
            Controls.Add(labelDiskFileSystem);
            Controls.Add(labelDiskSpace);
            Controls.Add(comboBoxDiskSelect);
            Controls.Add(buttonMoveDirect);
            Controls.Add(buttonMoveNext);
            Controls.Add(buttonMovePrev);
            Controls.Add(labelFolders);
            Controls.Add(labelFiles);
            Controls.Add(labelCurrentDirectory);
            Controls.Add(textBoxInsertDirectory);
            Controls.Add(listViewFile);
            Controls.Add(listViewDirectory);
            Controls.Add(menuStripMain);
            MainMenuStrip = menuStripMain;
            MinimumSize = new System.Drawing.Size(761, 703);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "GUI-OFM testmode";
            Activated += FormMain_Activated;
            Load += FormMain_Load;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label labelDiskFileSystem;

        private System.Windows.Forms.Label labelDiskSpace;

        #endregion

        private System.Windows.Forms.ListView listViewDirectory;
        private ListView listViewFile;
        private TextBox textBoxInsertDirectory;
        private Label labelCurrentDirectory;
        private MenuStrip menuStripMain;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private Label labelFiles;
        private Label labelFolders;
        private Button buttonMovePrev;
        private Button buttonMoveNext;
        private System.Windows.Forms.Button buttonMoveDirect;
        private System.Windows.Forms.ComboBox comboBoxDiskSelect;
    }
}
